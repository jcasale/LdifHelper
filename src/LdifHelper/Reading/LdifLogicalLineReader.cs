namespace LdifHelper.Reading;

using System.Buffers;

/// <summary>
/// Reads logical lines from an LDIF (LDAP Data Interchange Format) file.
/// </summary>
internal sealed class LdifLogicalLineReader
{
    private readonly ArrayBufferWriter<char> _buffer = new();

    private readonly LdifPhysicalLineReader _reader;

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifLogicalLineReader"/> class.
    /// </summary>
    /// <param name="reader">The <see cref="LdifPhysicalLineReader"/> instance to read physical lines from.</param>
    public LdifLogicalLineReader(LdifPhysicalLineReader reader) => _reader = reader ?? throw new ArgumentNullException(nameof(reader));

    /// <summary>
    /// Asynchronously reads the next logical line from the underlying LDIF input, unfolding folded lines and excluding comment lines as specified by the LDIF format.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous read operation.</param>
    /// <returns>
    /// A <see cref="ValueTask{TResult}"/> representing the asynchronous operation.
    /// The result contains the next logical line from the underlying LDIF input.
    /// </returns>
    public async ValueTask<LdifLogicalLine> ReadLineAsync(CancellationToken cancellationToken = default)
    {
        while (true)
        {
            var line = await _reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);

            var startLineNumber = line.LineNumber;
            var endLineNumber = line.LineNumber;

            // Return the original physical line if it's null (end of file) or empty.
            if (line.Text is null or "")
            {
                return new(startLineNumber, endLineNumber, line.Text);
            }

            // Raise an exception if the line is a continuation line of an unfinished unfolding.
            if (line.Text.StartsWith(' ', StringComparison.Ordinal))
            {
                throw new LdifLogicalLineReaderException("Unexpected whitespace at the start of a new line.")
                {
                    LineRange = (line.LineNumber, null)
                };
            }

            var isComment = line.Text.StartsWith('#', StringComparison.Ordinal);

            // Bypass the unfolding logic if the line is not folded.
            if (!await _reader.NextLineStartsWithSpaceAsync(cancellationToken).ConfigureAwait(false))
            {
                // Ignore the comment and restart the loop.
                if (isComment)
                {
                    continue;
                }

                // Return the original physical line if it's not a comment and does not require folding.
                return new(startLineNumber, endLineNumber, line.Text);
            }

            _buffer.Clear();

            AppendToBuffer(line.Text.AsSpan());

            while (await _reader.NextLineStartsWithSpaceAsync(cancellationToken).ConfigureAwait(false))
            {
                line = await _reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
                endLineNumber = line.LineNumber;
                AppendToBuffer(line.Text.AsSpan(1));
            }

            if (isComment)
            {
                continue;
            }

            return new(startLineNumber, endLineNumber, _buffer.WrittenSpan.ToString());
        }

        void AppendToBuffer(ReadOnlySpan<char> span)
        {
            var destination = _buffer.GetSpan(span.Length);
            span.CopyTo(destination);
            _buffer.Advance(span.Length);
        }
    }
}