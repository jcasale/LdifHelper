namespace LdifHelper.Reading;

/// <summary>
/// Represents tests for the <see cref="LogicalLineReaderException"/> class.
/// </summary>
[TestClass]
public sealed class LogicalLineReaderExceptionTests : LdifExceptionDerivedTestsBase<LogicalLineReaderException>
{
    /// <inheritdoc/>
    protected override LogicalLineReaderException Create(string message) => new(message);

    /// <inheritdoc/>
    protected override LogicalLineReaderException Create(string message, Exception innerException) => new(message, innerException);

    /// <inheritdoc/>
    protected override LogicalLineReaderException Create(string message, string? detail, (long Start, long? End)? lineRange) => new(message) { Detail = detail, LineRange = lineRange };
}