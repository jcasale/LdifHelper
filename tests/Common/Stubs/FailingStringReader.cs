namespace LdifHelper.Tests.Stubs;

/// <summary>
/// Represents a <see cref="StringReader"/> that throws an exception when a line is read after a number of lines were read successfully.
/// </summary>
/// <param name="value">The string to read from.</param>
/// <param name="linesBeforeFailure">The number of lines that are read before the failure.</param>
/// <param name="exception">The exception to throw.</param>
public sealed class FailingStringReader(string value, int linesBeforeFailure, Exception exception) : StringReader(value)
{
    private int _linesRead;

    /// <inheritdoc/>
    public override ValueTask<string?> ReadLineAsync(CancellationToken cancellationToken)
    {
        if (_linesRead++ >= linesBeforeFailure)
        {
            throw exception;
        }

        return base.ReadLineAsync(cancellationToken);
    }
}