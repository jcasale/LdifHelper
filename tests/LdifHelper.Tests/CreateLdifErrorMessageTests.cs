namespace LdifHelper;

using static LdifHelper.ErrorMessages;

/// <summary>
/// Represents tests for the <see cref="ErrorMessages.CreateLdifErrorMessage(string, long, long)"/> and <see cref="ErrorMessages.CreateLdifErrorMessage(string, long, long, string?)"/> methods.
/// </summary>
[TestClass]
public class CreateLdifErrorMessageTests
{
    /// <summary>
    /// Verifies that calling <see cref="ErrorMessages.CreateLdifErrorMessage(string, long, long, string?)"/> with a
    /// detail that is null, empty or white space returns the message without a detail.
    /// </summary>
    /// <param name="detail">The detail under test.</param>
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("\t")]
    public void CreateLdifErrorMessage_WithDetailButBlank_ReturnsMessageWithoutDetail(string? detail)
    {
        // Arrange, Act.
        var actual = CreateLdifErrorMessage("An error occurred.", 5, 5, detail);

        // Assert.
        Assert.AreEqual("Line 5: An error occurred.", actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ErrorMessages.CreateLdifErrorMessage(string, long, long, string?)"/> with a
    /// detail returns the prefixed message followed by the detail.
    /// </summary>
    /// <param name="startLineNumber">The starting line number.</param>
    /// <param name="endLineNumber">The ending line number.</param>
    /// <param name="expected">The expected message.</param>
    [TestMethod]
    [DataRow(5L, 5L, "Line 5: An error occurred. The value is invalid.")]
    [DataRow(5L, 7L, "Lines 5-7: An error occurred. The value is invalid.")]
    public void CreateLdifErrorMessage_WithDetailInForm_ReturnsMessageFollowedByDetail(long startLineNumber, long endLineNumber, string expected)
    {
        // Arrange, Act.
        var actual = CreateLdifErrorMessage("An error occurred.", startLineNumber, endLineNumber, "The value is invalid.");

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ErrorMessages.CreateLdifErrorMessage(string, long, long)"/> with line numbers returns the message prefixed with the expected location.
    /// </summary>
    /// <param name="startLineNumber">The starting line number.</param>
    /// <param name="endLineNumber">The ending line number.</param>
    /// <param name="expected">The expected message.</param>
    [TestMethod]
    [DataRow(1L, 1L, "Line 1: An error occurred.")]
    [DataRow(5L, 5L, "Line 5: An error occurred.")]
    [DataRow(5L, 7L, "Lines 5-7: An error occurred.")]
    [DataRow(3000000000L, 3000000000L, "Line 3000000000: An error occurred.")]
    [DataRow(3000000000L, long.MaxValue, "Lines 3000000000-9223372036854775807: An error occurred.")]
    public void CreateLdifErrorMessage_WithLineNumbers_ReturnsPrefixedMessage(long startLineNumber, long endLineNumber, string expected)
    {
        // Arrange, Act.
        var actual = CreateLdifErrorMessage("An error occurred.", startLineNumber, endLineNumber);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }
}