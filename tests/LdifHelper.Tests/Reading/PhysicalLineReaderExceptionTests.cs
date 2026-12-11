namespace LdifHelper.Reading;

/// <summary>
/// Represents tests for the <see cref="PhysicalLineReaderException"/> class.
/// </summary>
[TestClass]
public sealed class PhysicalLineReaderExceptionTests : LdifExceptionDerivedTestsBase<PhysicalLineReaderException>
{
    /// <inheritdoc/>
    protected override PhysicalLineReaderException Create(string message) => new(message);

    /// <inheritdoc/>
    protected override PhysicalLineReaderException Create(string message, Exception innerException) => new(message, innerException);

    /// <inheritdoc/>
    protected override PhysicalLineReaderException Create(string message, string? detail, (long Start, long? End)? lineRange) => new(message) { Detail = detail, LineRange = lineRange };
}