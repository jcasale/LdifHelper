namespace LdifHelper;

/// <summary>
/// Represents tests for the <see cref="LdifLineReaderException"/> class.
/// </summary>
[TestClass]
public sealed class LdifLineReaderExceptionTests : LdifExceptionDerivedTestsBase<LdifLineReaderException>
{
    /// <inheritdoc/>
    protected override LdifLineReaderException Create(string message, long startLineNumber, long endLineNumber) => new(message, startLineNumber, endLineNumber);

    /// <inheritdoc/>
    protected override LdifLineReaderException Create(string message, long startLineNumber, long endLineNumber, Exception innerException) => new(message, startLineNumber, endLineNumber, innerException);

    /// <inheritdoc/>
    protected override long GetEndLineNumber(LdifLineReaderException exception) => exception.EndLineNumber;

    /// <inheritdoc/>
    protected override long GetStartLineNumber(LdifLineReaderException exception) => exception.StartLineNumber;
}