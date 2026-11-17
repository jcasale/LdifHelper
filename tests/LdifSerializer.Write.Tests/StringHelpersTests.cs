namespace LdifHelper.Tests;

using static LdifHelper.Tests.Utilities.StringHelpers;

/// <summary>
/// Represents tests for the <see cref="Utilities.StringHelpers"/> test utilities.
/// </summary>
[TestClass]
public sealed class StringHelpersTests
{
    /// <summary>
    /// Verifies that calling <see cref="Utilities.StringHelpers.MergeLines(LdifWriterNewLineKind, string[])"/> terminates
    /// every line, including the last and empty lines.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <param name="newLine">The expected line terminator.</param>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows, "\r\n")]
    [DataRow(LdifWriterNewLineKind.Unix, "\n")]
    public void MergeLines_WithLinesIncludingEmptyLine_TerminatesEveryLine(LdifWriterNewLineKind newLineKind, string newLine)
    {
        // Arrange.
        var expected = "a" + newLine + newLine + "b" + newLine;

        // Act.
        var actual = MergeLines(newLineKind, "a", string.Empty, "b");

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="Utilities.StringHelpers.MergeLines(LdifWriterNewLineKind, string[])"/> with an
    /// undefined line terminator kind throws an exception.
    /// </summary>
    [TestMethod]
    public void MergeLines_WithUndefinedNewLineKind_ShouldThrow() => Assert.ThrowsExactly<ArgumentOutOfRangeException>(
        () => MergeLines((LdifWriterNewLineKind)99, "a"),
        "Expected an undefined line terminator kind to throw an exception.");
}