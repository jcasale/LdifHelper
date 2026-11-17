namespace LdifHelper.Tests;

/// <summary>
/// Represents tests for the <see cref="LdifWriterOptions"/> record.
/// </summary>
[TestClass]
public class LdifWriterOptionsTests
{
    /// <summary>
    /// Verifies that creating <see cref="LdifWriterOptions"/> without setting any property returns the expected defaults.
    /// </summary>
    [TestMethod]
    public void Ctor_WithDefaultValues_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdifWriterOptions();

        // Assert.
        Assert.IsTrue(actual.FoldLines);
        Assert.IsTrue(actual.IncludeHeader);
        Assert.AreEqual(76, actual.MaximumLineLength);
        Assert.AreEqual(LdifWriterNewLineKind.Windows, actual.NewLineKind);
    }

    /// <summary>
    /// Verifies that setting <see cref="LdifWriterOptions.MaximumLineLength"/> to a value less than three throws an
    /// exception, whether folding is enabled.
    /// </summary>
    /// <param name="foldLines">A value indicating whether folding is enabled.</param>
    /// <param name="value">The maximum line length under test.</param>
    [TestMethod]
    [DataRow(true, -1)]
    [DataRow(true, 0)]
    [DataRow(true, 2)]
    [DataRow(false, -1)]
    [DataRow(false, 0)]
    [DataRow(false, 2)]
    public void MaximumLineLength_WithValueLessThanThree_ShouldThrow(bool foldLines, int value) =>
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => _ = new LdifWriterOptions { FoldLines = foldLines, MaximumLineLength = value },
            "Expected a maximum line length less than three to throw an exception.");

    /// <summary>
    /// Verifies that setting <see cref="LdifWriterOptions.NewLineKind"/> to an undefined value throws an exception.
    /// </summary>
    /// <param name="value">The undefined newline kind value under test.</param>
    [TestMethod]
    [DataRow(-1)]
    [DataRow(2)]
    public void NewLineKind_WithUndefinedValue_ShouldThrow(int value) =>
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => _ = new LdifWriterOptions { NewLineKind = (LdifWriterNewLineKind)value },
            "Expected an undefined newline kind to throw an exception.");
}