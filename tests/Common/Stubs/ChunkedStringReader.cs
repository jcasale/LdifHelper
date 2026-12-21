namespace Common.Stubs;

/// <summary>
/// Represents a <see cref="StringReader"/> that returns at most a fixed number of chars from each asynchronous read.
/// </summary>
/// <param name="value">The string to read from.</param>
/// <param name="chunkLength">The largest number of chars returned by each read.</param>
public sealed class ChunkedStringReader(string value, int chunkLength) : StringReader(value)
{
    /// <inheritdoc/>
    public override ValueTask<int> ReadAsync(Memory<char> buffer, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return new(Read(buffer.Span[..Math.Min(buffer.Length, chunkLength)]));
    }
}