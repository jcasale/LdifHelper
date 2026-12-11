namespace LdifHelper.Reading;

/// <summary>
/// Represents tests for the <see cref="LdifLogicalLineReaderException"/> class.
/// </summary>
[TestClass]
public sealed class LdifLogicalLineReaderExceptionTests : LdifExceptionDerivedTestsBase<LdifLogicalLineReaderException>
{
    /// <inheritdoc/>
    protected override LdifLogicalLineReaderException Create(string message) => new(message);

    /// <inheritdoc/>
    protected override LdifLogicalLineReaderException Create(string message, Exception innerException) => new(message, innerException);

    /// <inheritdoc/>
    protected override LdifLogicalLineReaderException Create(string message, string? detail, (long Start, long? End)? lineRange) => new(message) { Detail = detail, LineRange = lineRange };
}