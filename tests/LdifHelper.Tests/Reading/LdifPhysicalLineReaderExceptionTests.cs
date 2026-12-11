namespace LdifHelper.Reading;

/// <summary>
/// Represents tests for the <see cref="LdifPhysicalLineReaderException"/> class.
/// </summary>
[TestClass]
public sealed class LdifPhysicalLineReaderExceptionTests : LdifExceptionDerivedTestsBase<LdifPhysicalLineReaderException>
{
    /// <inheritdoc/>
    protected override LdifPhysicalLineReaderException Create(string message) => new(message);

    /// <inheritdoc/>
    protected override LdifPhysicalLineReaderException Create(string message, Exception innerException) => new(message, innerException);

    /// <inheritdoc/>
    protected override LdifPhysicalLineReaderException Create(string message, string? detail, (long Start, long? End)? lineRange) => new(message) { Detail = detail, LineRange = lineRange };
}