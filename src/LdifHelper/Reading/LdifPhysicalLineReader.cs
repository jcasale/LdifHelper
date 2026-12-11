namespace LdifHelper.Reading;

/// <summary>
/// Represents a physical line reader for an LDIF (LDAP Data Interchange Format) file.
/// </summary>
internal sealed class LdifPhysicalLineReader
{
    private readonly TextReader _reader;

    private string? _bufferedText;
    private bool _hasBufferedLine;

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifPhysicalLineReader"/> class.
    /// </summary>
    /// <param name="reader">The <see cref="TextReader"/> instance to read LDIF physical lines from.</param>
    public LdifPhysicalLineReader(TextReader reader) => _reader = reader ?? throw new ArgumentNullException(nameof(reader));

    /// <summary>
    /// Gets the current physical line number.
    /// </summary>
    public long LineNumber { get; private set; }

    /// <summary>
    /// Asynchronously determines whether the next physical line starts with a space, without advancing the reader position.
    /// </summary>
    /// <remarks>
    /// The next line is read and buffered instead of using <see cref="TextReader.Peek"/>, which returns <c>-1</c>
    /// for non-seekable sources whenever their internal buffer is empty, even though more data may follow.
    /// </remarks>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous read operation.</param>
    /// <returns>
    /// A <see cref="ValueTask{TResult}"/> representing the asynchronous operation. The result is <see langword="true"/>
    /// if the next physical line starts with a space; otherwise, <see langword="false"/>.
    /// </returns>
    public async ValueTask<bool> NextLineStartsWithSpaceAsync(CancellationToken cancellationToken = default)
    {
        if (!_hasBufferedLine)
        {
            _bufferedText = await ReadLineCoreAsync(cancellationToken).ConfigureAwait(false);
            _hasBufferedLine = true;
        }

        return _bufferedText is { Length: > 0 } && _bufferedText[0] == ' ';
    }

    /// <summary>
    /// Asynchronously reads the next physical line from the underlying text source.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous read operation.</param>
    /// <returns>
    /// A <see cref="ValueTask{TResult}"/> representing the asynchronous operation. The result contains the previously
    /// buffered or next line of text from the underlying <see cref="TextReader"/>, along with its line number. If no
    /// more lines are available, the text is <see langword="null"/> and the line number indicates the last line read.
    /// </returns>
    public async ValueTask<LdifPhysicalLine> ReadLineAsync(CancellationToken cancellationToken = default)
    {
        string? line;
        if (_hasBufferedLine)
        {
            line = _bufferedText;
            _bufferedText = null;
            _hasBufferedLine = false;
        }
        else
        {
            line = await ReadLineCoreAsync(cancellationToken).ConfigureAwait(false);
        }

        // Avoid incrementing the line number after the end of the file has been reached.
        var lineNumber = line is null ? LineNumber : ++LineNumber;

        return new(lineNumber, line);
    }

    /// <summary>
    /// Reads the next line of text asynchronously from the underlying <see cref="TextReader"/>.
    /// </summary>
    /// <param name="cancellationToken">
    /// A <see cref="CancellationToken"/> to observe while waiting for the operation to complete. Defaults to <see cref="CancellationToken.None"/>.
    /// </param>
    /// <returns>
    /// A <see cref="ValueTask{TResult}"/> representing the asynchronous operation. The result contains the next line
    /// of text from the underlying <see cref="TextReader"/>, or <see langword="null"/> if no more lines are available.
    /// </returns>
    private async ValueTask<string?> ReadLineCoreAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await _reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            throw new LdifPhysicalLineReaderException("An error occurred while attempting to read a physical line.", e)
            {
                LineRange = (LineNumber + 1, null)
            };
        }
    }
}