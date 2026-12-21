namespace LdifHelper;

/// <summary>
/// Represents tests for the <see cref="LdifSyntaxException"/> class.
/// </summary>
[TestClass]
public sealed class LdifSyntaxExceptionTests : LdifExceptionDerivedTestsBase<LdifSyntaxException>
{
    /// <summary>
    /// Verifies that setting <see cref="LdifSyntaxException.Detail"/> returns the value that was set.
    /// </summary>
    [TestMethod]
    public void Detail_WithValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string detail = "Some detail.";
        var exception = new LdifSyntaxException("An error occurred.", 3, 3) { Detail = detail };

        // Act.
        var actual = exception.Detail;

        // Assert.
        Assert.AreEqual(detail, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that creating the exception without a detail leaves <see cref="LdifSyntaxException.Detail"/> null.
    /// </summary>
    [TestMethod]
    public void Detail_WithoutValue_ReturnsNull()
    {
        // Arrange.
        var exception = new LdifSyntaxException("An error occurred.", 3, 3);

        // Act.
        var actual = exception.Detail;

        // Assert.
        Assert.IsNull(actual);
    }

    /// <summary>
    /// Verifies that reading <see cref="Exception.Message"/> with a detail that is empty or white space returns the prefixed message without the detail.
    /// </summary>
    /// <param name="detail">The detail under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("\t")]
    public void Message_WithDetailButBlank_ReturnsPrefixedMessageWithoutDetail(string detail)
    {
        // Arrange.
        var exception = new LdifSyntaxException("An error occurred.", 3, 3) { Detail = detail };

        // Act.
        var actual = exception.Message;

        // Assert.
        Assert.AreEqual("Line 3: An error occurred.", actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that reading <see cref="Exception.Message"/> with line numbers and a detail returns the prefixed message followed by the detail.
    /// </summary>
    [TestMethod]
    public void Message_WithLineNumbersAndDetail_ReturnsPrefixedMessageFollowedByDetail()
    {
        // Arrange.
        var exception = new LdifSyntaxException("An error occurred.", 3, 7) { Detail = "Some detail." };

        // Act.
        var actual = exception.Message;

        // Assert.
        Assert.AreEqual("Lines 3-7: An error occurred. Some detail.", actual, StringComparer.Ordinal);
    }

    /// <inheritdoc/>
    protected override LdifSyntaxException Create(string message, long startLineNumber, long endLineNumber) => new(message, startLineNumber, endLineNumber);

    /// <inheritdoc/>
    protected override LdifSyntaxException Create(string message, long startLineNumber, long endLineNumber, Exception innerException) => new(message, startLineNumber, endLineNumber, innerException);

    /// <inheritdoc/>
    protected override long GetEndLineNumber(LdifSyntaxException exception) => exception.EndLineNumber;

    /// <inheritdoc/>
    protected override long GetStartLineNumber(LdifSyntaxException exception) => exception.StartLineNumber;
}