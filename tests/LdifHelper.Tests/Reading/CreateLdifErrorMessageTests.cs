namespace LdifHelper.Reading;

using static LdifHelper.Reading.LdifErrorMessages;

/// <summary>
/// Represents tests for the <see cref="LdifErrorMessages.CreateLdifErrorMessage(string, ValueTuple{long, long?}?, string?)"/> method.
/// </summary>
[TestClass]
public class CreateLdifErrorMessageTests
{
    /// <summary>
    /// Gets the messages, optional line ranges and optional details paired with their expected results and failure messages.
    /// </summary>
    public static IEnumerable<(string Message, (long Start, long? End)? LineRange, string? Detail, string Expected, string Failure)> MessageData =>
    [
        ("An error occurred.", null, null, "An error occurred.", "Expected a message without a line range or detail to be returned unchanged."),
        ("An error occurred.", null, "The value is invalid.", "An error occurred. The value is invalid.", "Expected a detail to follow the message."),
        ("An error occurred.", null, string.Empty, "An error occurred.", "Expected an empty detail to be ignored."),
        ("An error occurred.", null, " ", "An error occurred.", "Expected a white-space detail to be ignored."),
        ("An error occurred.", null, "\t", "An error occurred.", "Expected a tab detail to be ignored."),
        ("An error occurred.", (5, null), null, "Line 5: An error occurred.", "Expected a single-line range to produce a \"Line\" prefix."),
        ("An error occurred.", (5, 5), null, "Lines 5-5: An error occurred.", "Expected a range with equal bounds to produce a \"Lines\" prefix."),
        ("An error occurred.", (5, 7), null, "Lines 5-7: An error occurred.", "Expected a multi-line range to produce a \"Lines\" prefix."),
        ("An error occurred.", (3000000000, null), null, "Line 3000000000: An error occurred.", "Expected a start above Int32.MaxValue to be formatted in full."),
        ("An error occurred.", (3000000000, long.MaxValue), null, "Lines 3000000000-9223372036854775807: An error occurred.", "Expected an end of Int64.MaxValue to be formatted in full."),
        ("An error occurred.", (5, null), "The value is invalid.", "Line 5: An error occurred. The value is invalid.", "Expected the line prefix and the detail to both be applied."),
        ("An error occurred.", new LdifLogicalLine(5, 7, "text"), null, "Lines 5-7: An error occurred.", "Expected a folded logical line to produce a \"Lines\" prefix.")
    ];

    /// <summary>
    /// Verifies that calling <see cref="LdifErrorMessages.CreateLdifErrorMessage(string, ValueTuple{long, long?}?, string?)"/>
    /// with an empty or white-space message throws an exception.
    /// </summary>
    /// <param name="message">The message under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("\t")]
    public void CreateLdifErrorMessage_WithBlankMessage_ShouldThrow(string message) =>
        Assert.ThrowsExactly<ArgumentException>(() => CreateLdifErrorMessage(message), "Expected a blank message to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifErrorMessages.CreateLdifErrorMessage(string, ValueTuple{long, long?}?, string?)"/>
    /// with a message, an optional line range and an optional detail returns the expected message.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="lineRange">The line range where the error occurred, or <see langword="null"/>.</param>
    /// <param name="detail">The additional diagnostic information, or <see langword="null"/>.</param>
    /// <param name="expected">The expected message.</param>
    /// <param name="failure">The message to report when the assertion fails.</param>
    [TestMethod]
    [DynamicData(nameof(MessageData))]
    public void CreateLdifErrorMessage_WithLineRangeAndDetail_ReturnsExpectedMessage(string message, (long Start, long? End)? lineRange, string? detail, string expected, string failure)
    {
        // Arrange, Act.
        var actual = CreateLdifErrorMessage(message, lineRange, detail);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal, failure);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifErrorMessages.CreateLdifErrorMessage(string, ValueTuple{long, long?}?, string?)"/>
    /// with a null message throws an exception.
    /// </summary>
    [TestMethod]
    public void CreateLdifErrorMessage_WithNullMessage_ShouldThrow() =>
        Assert.ThrowsExactly<ArgumentNullException>(() => CreateLdifErrorMessage(null!), "Expected a null message to throw an exception.");
}