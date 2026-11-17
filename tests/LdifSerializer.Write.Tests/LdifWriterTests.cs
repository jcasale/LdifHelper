namespace LdifHelper.Tests;

using System.Buffers;

using static LdifHelper.Tests.Utilities.StringHelpers;

/// <summary>
/// Represents tests for the <see cref="LdifWriter.Write(ReadOnlySpan{char})"/> method.
/// </summary>
[TestClass]
public sealed class LdifWriterTests
{
    /// <summary>
    /// Verifies that creating an <see cref="LdifWriter"/> with a maximum line length less than three throws an
    /// exception, whether folding is enabled.
    /// </summary>
    /// <param name="fold">A value indicating whether folding is enabled.</param>
    /// <param name="maxLineLength">The maximum line length under test.</param>
    [TestMethod]
    [DataRow(true, -1)]
    [DataRow(true, 2)]
    [DataRow(false, 0)]
    [DataRow(false, 2)]
    public void Ctor_WithMaximumLineLengthLessThanThree_ShouldThrow(bool fold, int maxLineLength) =>
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => _ = new LdifWriter(new(), fold, maxLineLength, LdifWriterNewLineKind.Windows),
            "Expected a maximum line length less than three to throw an exception.");

    /// <summary>
    /// Verifies that creating an <see cref="LdifWriter"/> with a null buffer throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithNullBuffer_ShouldThrow() =>
        Assert.ThrowsExactly<ArgumentNullException>(
            () => _ = new LdifWriter(null!, true, 76, LdifWriterNewLineKind.Windows),
            "Expected a null buffer to throw an exception.");

    /// <summary>
    /// Verifies that creating an <see cref="LdifWriter"/> with an undefined newline kind throws an exception.
    /// </summary>
    /// <param name="value">The undefined newline kind value under test.</param>
    [TestMethod]
    [DataRow(-1)]
    [DataRow(2)]
    public void Ctor_WithUndefinedNewLineKind_ShouldThrow(int value) =>
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => _ = new LdifWriter(new(), true, 76, (LdifWriterNewLineKind)value),
            "Expected an undefined newline kind to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifWriter.Write(ReadOnlySpan{char})"/> with data spanning three
    /// lines folds correctly.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public void Write_WithDataSpanningThreeLines_ShouldFoldCorrectly(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        const string content = "dn: 1234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901";
        var expected = MergeLines(
            newLineKind,
            "dn: 123456789012345678901234567890123456789012345678901234567890123456789012",
            " 345678901234567890123456789012345678901234567890123456789012345678901234567",
            " 8901");

        var buffer = new ArrayBufferWriter<char>();

        // Act.
        var actual = WriteLine(buffer, newLineKind, content);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifWriter.Write(ReadOnlySpan{char})"/> with empty data returns a single newline.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public void Write_WithEmptyData_ShouldReturnSingleNewline(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        const string content = "";
        var expected = MergeLines(newLineKind, string.Empty);
        var buffer = new ArrayBufferWriter<char>();

        // Act.
        var actual = WriteLine(buffer, newLineKind, content);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifWriter.Write(ReadOnlySpan{char})"/> with exactly 76 characters does not fold.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public void Write_WithExactly76Characters_ShouldNotFold(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        const string content = "dn: 123456789012345678901234567890123456789012345678901234567890123456789012";
        var expected = MergeLines(newLineKind, "dn: 123456789012345678901234567890123456789012345678901234567890123456789012");
        var buffer = new ArrayBufferWriter<char>();

        // Act.
        var actual = WriteLine(buffer, newLineKind, content);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifWriter.Write(ReadOnlySpan{char})"/> with exactly 77 characters folds minimally.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public void Write_WithExactly77Characters_ShouldFoldMinimally(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        const string content = "dn: 1234567890123456789012345678901234567890123456789012345678901234567890123";
        var expected = MergeLines(
            newLineKind,
            "dn: 123456789012345678901234567890123456789012345678901234567890123456789012",
            " 3");

        var buffer = new ArrayBufferWriter<char>();

        // Act.
        var actual = WriteLine(buffer, newLineKind, content);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifWriter.Write(ReadOnlySpan{char})"/> with folding disabled
    /// does not fold long data.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public void Write_WithFoldingDisabled_ShouldNotFold(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var content = new string('a', 200);
        var expected = MergeLines(newLineKind, content);
        var buffer = new ArrayBufferWriter<char>();

        // Act.
        var actual = WriteLine(buffer, newLineKind, content, false, 76);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifWriter.Write(ReadOnlySpan{char})"/> with a lone high surrogate at the fold
    /// boundary folds at the boundary.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public void Write_WithLoneHighSurrogateAtFoldBoundary_ShouldFoldAtTheBoundary(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var content = string.Concat(new('a', 75), "\uD83D", "b");
        var expected = MergeLines(newLineKind, new string('a', 75) + "\uD83D", " b");
        var buffer = new ArrayBufferWriter<char>();

        // Act.
        var actual = WriteLine(buffer, newLineKind, content);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifWriter.Write(ReadOnlySpan{char})"/> with long data folds correctly.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public void Write_WithLongData_ShouldFoldCorrectly(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        const string line = "dn: cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchitecture,ou=InformationSecurity,ou=EnterpriseTechnology,ou=GlobalITServices,ou=CorporateOperations,ou=HeadOffice,ou=NorthAmerica,ou=United States of America,ou=Employees,ou=People,dc=example,dc=corp,dc=internal";
        var expected = MergeLines(
            newLineKind,
            "dn: cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArc",
            " hitecture,ou=InformationSecurity,ou=EnterpriseTechnology,ou=GlobalITService",
            " s,ou=CorporateOperations,ou=HeadOffice,ou=NorthAmerica,ou=United States of ",
            " America,ou=Employees,ou=People,dc=example,dc=corp,dc=internal");

        var buffer = new ArrayBufferWriter<char>();

        // Act.
        var actual = WriteLine(buffer, newLineKind, line);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifWriter.Write(ReadOnlySpan{char})"/> with a maximum line length of ten
    /// folds at ten characters.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public void Write_WithMaximumLineLengthOfTen_ShouldFoldAtTen(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        const string content = "abcdefghijklmnopqrstuvwxyz";
        var expected = MergeLines(
            newLineKind,
            "abcdefghij",
            " klmnopqrs",
            " tuvwxyz");

        var buffer = new ArrayBufferWriter<char>();

        // Act.
        var actual = WriteLine(buffer, newLineKind, content, true, 10);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifWriter.Write(ReadOnlySpan{char})"/> with short data does not fold.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public void Write_WithShortData_ShouldNotFold(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        const string content = "dn: cn=John Doe,dc=example,dc=com";
        var expected = MergeLines(newLineKind, "dn: cn=John Doe,dc=example,dc=com");
        var buffer = new ArrayBufferWriter<char>();

        // Act.
        var actual = WriteLine(buffer, newLineKind, content);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifWriter.Write(ReadOnlySpan{char})"/> with a surrogate pair at the fold
    /// boundary does not split the pair.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public void Write_WithSurrogatePairAtFoldBoundary_ShouldNotSplitThePair(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var content = string.Concat(new('a', 75), "\U0001F600", "b");
        var expected = MergeLines(newLineKind, new string('a', 75), " \U0001F600b");
        var buffer = new ArrayBufferWriter<char>();

        // Act.
        var actual = WriteLine(buffer, newLineKind, content);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Writes a value followed by a line terminator using an <see cref="LdifWriter"/>.
    /// </summary>
    /// <param name="buffer">The buffer to write to.</param>
    /// <param name="newLineKind">The kind of line terminator to write.</param>
    /// <param name="value">The value to write.</param>
    /// <param name="fold">A value indicating whether lines are folded.</param>
    /// <param name="maxLineLength">The maximum line length when folding.</param>
    /// <returns>The content of the buffer.</returns>
    private static string WriteLine(ArrayBufferWriter<char> buffer, LdifWriterNewLineKind newLineKind, string value, bool fold = true, int maxLineLength = 76)
    {
        var writer = new LdifWriter(buffer, fold, maxLineLength, newLineKind);

        writer.Write(value);
        writer.EndLine();

        return new(buffer.WrittenSpan);
    }
}