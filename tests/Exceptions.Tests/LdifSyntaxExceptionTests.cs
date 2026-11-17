namespace LdifHelper.Tests;

/// <summary>
/// Represents tests for the <see cref="LdifSyntaxException"/> class.
/// </summary>
[TestClass]
public sealed class LdifSyntaxExceptionTests : LdifExceptionDerivedTestsBase<LdifSyntaxException>
{
    /// <inheritdoc/>
    protected override LdifSyntaxException Create(string message) => new(message);

    /// <inheritdoc/>
    protected override LdifSyntaxException Create(string message, Exception innerException) => new(message, innerException);

    /// <inheritdoc/>
    protected override LdifSyntaxException Create(string message, string? detail, (long Start, long? End)? lineRange) => new(message) { Detail = detail, LineRange = lineRange };
}