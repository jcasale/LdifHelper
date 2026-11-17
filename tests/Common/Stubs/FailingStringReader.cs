namespace Common.Stubs;

/// <summary>
/// Represents a <see cref="StringReader"/> that throws an exception when it is read after a number of chars were read successfully.
/// </summary>
/// <remarks>
/// Each read returns at most the chars that remain before the failure, so the failure occurs at an exact position in the content.
/// </remarks>
/// <param name="value">The string to read from.</param>
/// <param name="charsBeforeFailure">The number of chars that are read before the failure.</param>
/// <param name="exception">The exception to throw.</param>
public sealed class FailingStringReader(string value, int charsBeforeFailure, Exception exception) : StringReader(value)
{
    private int _charsRemaining = charsBeforeFailure;

    /// <inheritdoc/>
    public override ValueTask<int> ReadAsync(Memory<char> buffer, CancellationToken cancellationToken = default)
    {
        if (_charsRemaining <= 0)
        {
            throw exception;
        }

        var charsRead = Read(buffer.Span[..Math.Min(buffer.Length, _charsRemaining)]);
        _charsRemaining -= charsRead;

        return new(charsRead);
    }
}