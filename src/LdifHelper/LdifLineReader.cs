namespace LdifHelper;

using System.Buffers;
using System.Globalization;

/// <summary>
/// Reads logical lines from LDIF (LDAP Data Interchange Format) text as defined by RFC 2849, unfolding folded lines.
/// </summary>
/// <remarks>
/// <para>
/// Text is read from the underlying <see cref="TextReader"/> in buffered chunks. Line separators are located using
/// vectorized searches, and continuation segments are unfolded in place. Logical lines are exposed as views into the
/// buffer without allocating strings. Buffer compaction and resizing may require additional copying.
/// </para>
/// <para>
/// <see cref="Current"/> and <see cref="CurrentMemory"/> are views into the internal buffer. They remain valid only
/// until the next read operation begins or this instance is disposed, whichever occurs first. Materialize them if
/// they must be retained beyond that lifetime.
/// </para>
/// <para>
/// Every logical line is returned, comment lines included (unfolded, with their leading '#'), and empty lines are
/// returned as an empty <see cref="Current"/> because they separate records. As with <see cref="TextReader.ReadLine"/>,
/// a CR on its own is accepted as a line separator, although RFC 2849 only defines CRLF and LF.
/// </para>
/// <para>
/// This class is not thread-safe, read operations must not overlap.
/// </para>
/// </remarks>
internal sealed class LdifLineReader : IDisposable
{
    /// <summary>
    /// The default length of the text buffer, in chars.
    /// </summary>
    private const int DefaultBufferLength = 16 * 1024;

    /// <summary>
    /// The smallest text buffer length accepted, in chars.
    /// </summary>
    private const int MinimumBufferLength = 256;

    /// <summary>
    /// The reader that supplies decoded LDIF text.
    /// </summary>
    private readonly TextReader _textReader;

    /// <summary>
    /// A value indicating whether <see cref="_textReader"/> is left open when this instance is disposed.
    /// </summary>
    private readonly bool _leaveOpen;

    /// <summary>
    /// The longest unfolded logical line accepted, in chars.
    /// </summary>
    private readonly int _maxLineLength;

    /// <summary>
    /// The pooled buffer that holds text read from <see cref="_textReader"/>.
    /// </summary>
    private char[] _textBuffer;

    /// <summary>
    /// The index one past the last valid char in <see cref="_textBuffer"/>.
    /// </summary>
    private int _dataEndIndex;

    /// <summary>
    /// The index of the next char in <see cref="_textBuffer"/> that has not been examined.
    /// </summary>
    private int _scanIndex;

    /// <summary>
    /// A value indicating whether <see cref="_textReader"/> has reported the end of its input.
    /// </summary>
    private bool _isEndOfFile;

    /// <summary>
    /// A value indicating whether a logical line has been started but not yet completed.
    /// </summary>
    private bool _isLineInProgress;

    /// <summary>
    /// The index of the first char of the current line's unfolded text.
    /// </summary>
    private int _lineStartIndex;

    /// <summary>
    /// The index one past the last char of the current line's unfolded text; never greater than <see cref="_scanIndex"/>.
    /// </summary>
    private int _lineEndIndex;

    /// <summary>
    /// The one-based number of the last physical line fully consumed, or zero before the first.
    /// </summary>
    private long _lastPhysicalLineNumber;

    /// <summary>
    /// A value indicating whether this instance has been disposed.
    /// </summary>
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifLineReader"/> class.
    /// </summary>
    /// <param name="textReader">The reader to take LDIF text from.</param>
    /// <param name="leaveOpen"><see langword="true"/> to leave <paramref name="textReader"/> open when this instance is disposed; otherwise, <see langword="false"/>.</param>
    /// <param name="bufferLength">The initial length of the text buffer, in chars. It grows to hold longer logical lines.</param>
    /// <param name="maxLineLength">The longest unfolded logical line accepted, in UTF-16 code units.</param>
    /// <exception cref="ArgumentNullException"><paramref name="textReader"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="bufferLength"/> is less than 256, or <paramref name="maxLineLength"/> is not positive.</exception>
    public LdifLineReader(TextReader textReader, bool leaveOpen = false, int bufferLength = DefaultBufferLength, int maxLineLength = int.MaxValue)
    {
        ArgumentNullException.ThrowIfNull(textReader);
        ArgumentOutOfRangeException.ThrowIfLessThan(bufferLength, MinimumBufferLength);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxLineLength);

        _textReader = textReader;
        _leaveOpen = leaveOpen;
        _maxLineLength = maxLineLength;

        _textBuffer = ArrayPool<char>.Shared.Rent(bufferLength);
    }

    /// <summary>
    /// Gets the unfolded text of the current logical line.
    /// </summary>
    /// <remarks>
    /// The span is valid only until the next read or this instance is disposed, whichever occurs first.
    /// </remarks>
    public ReadOnlySpan<char> Current
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            return _textBuffer.AsSpan(_lineStartIndex, _lineEndIndex - _lineStartIndex);
        }
    }

    /// <summary>
    /// Gets the unfolded text of the current logical line as memory.
    /// </summary>
    /// <remarks>
    /// The memory is valid only until the next read or this instance is disposed, whichever occurs first.
    /// </remarks>
    public ReadOnlyMemory<char> CurrentMemory
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            return _textBuffer.AsMemory(_lineStartIndex, _lineEndIndex - _lineStartIndex);
        }
    }

    /// <summary>
    /// Gets the one-based physical line number on which the current logical line starts.
    /// </summary>
    public long StartLineNumber
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            return field;
        }

        private set;
    }

    /// <summary>
    /// Gets the one-based physical line number on which the current logical line ends.
    /// </summary>
    public long EndLineNumber
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            return field;
        }

        private set;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        var textBuffer = _textBuffer;
        _textBuffer = [];

        ArrayPool<char>.Shared.Return(textBuffer, clearArray: true);

        if (!_leaveOpen)
        {
            _textReader.Dispose();
        }
    }

    /// <summary>
    /// Advances to the next logical line.
    /// </summary>
    /// <returns><see langword="true"/> if a line was read; <see langword="false"/> at the end of the input.</returns>
    /// <exception cref="LdifLineReaderException">The text is malformed, a line is too long, or the underlying reader failed.</exception>
    public bool Read()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        // Each pass either completes a line from buffered text or refills the buffer once.
        while (true)
        {
            if (TryAdvance() is { } isLineRead)
            {
                return isLineRead;
            }

            // Not enough buffered text: make room and read the next chunk.
            var freeSpace = PrepareForRead();
            int charsRead;
            try
            {
                charsRead = _textReader.Read(freeSpace.Span);
            }
            catch (Exception e)
            {
                var (start, end) = GetPendingLineRange();

                throw new LdifLineReaderException("An error occurred while attempting to read from the underlying reader.", start, end, e);
            }

            CommitRead(charsRead);
        }
    }

    /// <summary>
    /// Asynchronously advances to the next logical line.
    /// </summary>
    /// <remarks>
    /// Completes synchronously, without an async state machine, whenever the line is already buffered;
    /// the reader is only awaited once per buffer refill. Cancellation and errors are always reported
    /// through the returned task, never thrown from this call.
    /// </remarks>
    /// <param name="cancellationToken">A token to cancel the read.</param>
    /// <returns>
    /// A <see cref="ValueTask{TResult}"/> representing the asynchronous operation. The result is <see langword="true"/>
    /// if a line was read; <see langword="false"/> at the end of the input.
    /// </returns>
    public ValueTask<bool> ReadAsync(CancellationToken cancellationToken = default)
    {
        // Report fast-path failures through the task, as an async method would.
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (cancellationToken.IsCancellationRequested)
            {
                return ValueTask.FromCanceled<bool>(cancellationToken);
            }

            // Complete synchronously when the line is buffered; otherwise asynchronously to refill.
            if (TryAdvance() is { } isLineRead)
            {
                return new(isLineRead);
            }

            return ReadSlowAsync(cancellationToken);
        }
        catch (Exception e)
        {
            return ValueTask.FromException<bool>(e);
        }
    }

    /// <summary>
    /// Moves the text from <see cref="_scanIndex"/> up to <paramref name="segmentEndIndex"/> to the end of the unfolded text.
    /// </summary>
    /// <param name="segmentEndIndex">The index one past the last char of the segment to append.</param>
    /// <exception cref="LdifLineReaderException">The unfolded line exceeds the length limit.</exception>
    private void Append(int segmentEndIndex)
    {
        var segmentLength = segmentEndIndex - _scanIndex;
        var lineLength = _lineEndIndex - _lineStartIndex;

        if (segmentLength > _maxLineLength - lineLength)
        {
            var (start, end) = GetPendingLineRange();

            throw new LdifLineReaderException(string.Create(CultureInfo.InvariantCulture, $"The logical line is longer than the limit of {_maxLineLength} chars."), start, end);
        }

        // Move the segment left to close any gap created by unfolding.
        if (segmentLength > 0 && _lineEndIndex != _scanIndex)
        {
            _textBuffer
                .AsSpan(_scanIndex, segmentLength)
                .CopyTo(_textBuffer.AsSpan(_lineEndIndex));
        }

        _lineEndIndex += segmentLength;
        _scanIndex = segmentEndIndex;
    }

    /// <summary>
    /// Records the result of a read from the underlying reader.
    /// </summary>
    /// <param name="charsRead">The number of chars read into the free space, or zero at the end of input.</param>
    private void CommitRead(int charsRead)
    {
        // A zero-length read is the reader's end-of-input signal.
        if (charsRead == 0)
        {
            _isEndOfFile = true;
        }
        else
        {
            // Make the new chars part of the buffered data.
            _dataEndIndex += charsRead;
        }
    }

    /// <summary>
    /// Completes the current logical line.
    /// </summary>
    private void Finish()
    {
        // The next step starts a new line; the last physical line consumed is where this one ends.
        _isLineInProgress = false;
        EndLineNumber = _lastPhysicalLineNumber;
    }

    /// <summary>
    /// Gets the physical line range of the logical line being read.
    /// </summary>
    /// <returns>The physical line range of the pending logical line.</returns>
    private (long Start, long End) GetPendingLineRange()
    {
        var end = _lastPhysicalLineNumber + 1;
        var start = _isLineInProgress ? StartLineNumber : end;

        return (start, end);
    }

    /// <summary>
    /// Increases the capacity of the text buffer while preserving the buffered text.
    /// </summary>
    /// <exception cref="LdifLineReaderException">The text buffer cannot grow further.</exception>
    private void GrowBuffer()
    {
        var newLength = (int)Math.Min((long)_textBuffer.Length * 2, Array.MaxLength);

        // Ensure the replacement buffer provides additional capacity.
        if (newLength <= _textBuffer.Length)
        {
            var (start, end) = GetPendingLineRange();

            throw new LdifLineReaderException("The logical line is too long to buffer.", start, end);
        }

        // Preserve the buffered text before returning the original buffer.
        var newTextBuffer = ArrayPool<char>.Shared.Rent(newLength);
        _textBuffer.AsSpan(0, _dataEndIndex).CopyTo(newTextBuffer);
        ArrayPool<char>.Shared.Return(_textBuffer, clearArray: true);

        _textBuffer = newTextBuffer;
    }

    /// <summary>
    /// Makes room at the end of the buffer for the next read.
    /// </summary>
    /// <returns>The free space after the retained text, to read into.</returns>
    /// <exception cref="LdifLineReaderException">
    /// The line in progress is too long to buffer.
    /// </exception>
    private Memory<char> PrepareForRead()
    {
        var lineLength = _isLineInProgress
            ? _lineEndIndex - _lineStartIndex
            : 0;

        var unexaminedLength = _dataEndIndex - _scanIndex;

        // Move the pending logical line to the beginning of the buffer.
        if (lineLength > 0 && _lineStartIndex > 0)
        {
            _textBuffer
                .AsSpan(_lineStartIndex, lineLength)
                .CopyTo(_textBuffer);
        }

        // Place unexamined text immediately after the logical line.
        if (unexaminedLength > 0 && _scanIndex != lineLength)
        {
            _textBuffer
                .AsSpan(_scanIndex, unexaminedLength)
                .CopyTo(_textBuffer.AsSpan(lineLength));
        }

        _lineStartIndex = 0;
        _lineEndIndex = _scanIndex = lineLength;
        _dataEndIndex = lineLength + unexaminedLength;

        if (_dataEndIndex == _textBuffer.Length)
        {
            GrowBuffer();
        }

        return _textBuffer.AsMemory(_dataEndIndex);
    }

    /// <summary>
    /// Asynchronously refills the buffer until a logical line or the end of input is available.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the read.</param>
    /// <returns>
    /// A <see cref="ValueTask{TResult}"/> representing the asynchronous operation. The result is <see langword="true"/>
    /// if a line was read; <see langword="false"/> at the end of the input.
    /// </returns>
    private async ValueTask<bool> ReadSlowAsync(CancellationToken cancellationToken)
    {
        // Each pass reads one chunk, then tries again to complete the line.
        while (true)
        {
            // Make room for the chunk.
            var freeSpace = PrepareForRead();
            int charsRead;
            try
            {
                charsRead = await _textReader.ReadAsync(freeSpace, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                var (start, end) = GetPendingLineRange();

                throw new LdifLineReaderException("An error occurred while attempting to read from the underlying reader.", start, end, e);
            }

            CommitRead(charsRead);

            // Stop as soon as a line or the end of input is available.
            if (TryAdvance() is { } isLineRead)
            {
                return isLineRead;
            }
        }
    }

    /// <summary>
    /// Attempts to produce the next logical line from buffered text.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> if a line was produced; <see langword="false"/> at the end of the input; <see langword="null"/> when more text must be read first.
    /// </returns>
    /// <exception cref="LdifLineReaderException">A new line starts with a space, or a line exceeds the length limit.</exception>
    private bool? TryAdvance()
    {
        var textBuffer = _textBuffer;

        if (!_isLineInProgress)
        {
            if (_scanIndex == _dataEndIndex)
            {
                if (!_isEndOfFile)
                {
                    return null;
                }

                // Clear the current line while preserving the last physical line number.
                _lineStartIndex = _lineEndIndex = _scanIndex;
                StartLineNumber = EndLineNumber = _lastPhysicalLineNumber;

                return false;
            }

            // A continuation marker is invalid without a preceding logical line.
            if (textBuffer[_scanIndex] == ' ')
            {
                var (start, end) = GetPendingLineRange();

                throw new LdifLineReaderException("Unexpected whitespace at the start of a new line.", start, end);
            }

            _isLineInProgress = true;
            _lineStartIndex = _lineEndIndex = _scanIndex;
            StartLineNumber = _lastPhysicalLineNumber + 1;
        }

        while (true)
        {
            var separatorOffset = textBuffer.AsSpan(_scanIndex, _dataEndIndex - _scanIndex).IndexOfAny('\r', '\n');

            // Retain the examined text so subsequent searches do not revisit it.
            var segmentEndIndex = separatorOffset < 0
                ? _dataEndIndex
                : _scanIndex + separatorOffset;

            Append(segmentEndIndex);

            if (separatorOffset < 0)
            {
                if (!_isEndOfFile)
                {
                    return null;
                }

                // Accept an unterminated final physical line.
                _lastPhysicalLineNumber++;

                Finish();

                return true;
            }

            var nextLineIndex = _scanIndex + 1;

            if (textBuffer[_scanIndex] == '\r')
            {
                // Resolve a potential CRLF separator before consuming it.
                if (nextLineIndex == _dataEndIndex && !_isEndOfFile)
                {
                    return null;
                }

                if (nextLineIndex < _dataEndIndex &&
                    textBuffer[nextLineIndex] == '\n')
                {
                    nextLineIndex++;
                }
            }

            var canFold = _lineEndIndex > _lineStartIndex;

            // Only non-empty logical lines require lookahead to detect folding.
            if (canFold && nextLineIndex == _dataEndIndex && !_isEndOfFile)
            {
                return null;
            }

            // Count the physical line only after resolving its separator and continuation.
            _lastPhysicalLineNumber++;

            if (canFold && nextLineIndex < _dataEndIndex && textBuffer[nextLineIndex] == ' ')
            {
                // Discard the separator and the single continuation marker.
                _scanIndex = nextLineIndex + 1;

                continue;
            }

            _scanIndex = nextLineIndex;

            Finish();

            return true;
        }
    }
}