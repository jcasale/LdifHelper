namespace LdifHelper.Writing;

using System.Buffers;

/// <summary>
/// Represents folding tests for the <see cref="LdifWriter"/> class that cover the character and span write methods.
/// </summary>
[TestClass]
public sealed class LdifWriterFoldingTests
{
    /// <summary>
    /// Gets the character counts paired with the expected output when writing characters one at a time.
    /// </summary>
    public static IEnumerable<(int Count, string Expected)> CharacterFoldData =>
    [
        (75, new string('x', 75) + "\n"),
        (76, new string('x', 76) + "\n"),
        (77, new string('x', 76) + "\n x\n"),
        (151, new string('x', 76) + "\n " + new string('x', 75) + "\n"),
        (152, new string('x', 76) + "\n " + new string('x', 75) + "\n x\n")
    ];

    /// <summary>
    /// Gets the span lengths paired with the expected output when writing a span.
    /// </summary>
    public static IEnumerable<(int Length, string Expected)> SpanFoldData =>
    [
        (76, new string('x', 76) + "\n"),
        (77, new string('x', 76) + "\n x\n"),
        (151, new string('x', 76) + "\n " + new string('x', 75) + "\n"),
        (152, new string('x', 76) + "\n " + new string('x', 75) + "\n x\n"),
        (226, new string('x', 76) + "\n " + new string('x', 75) + "\n " + new string('x', 75) + "\n"),
        (227, new string('x', 76) + "\n " + new string('x', 75) + "\n " + new string('x', 75) + "\n x\n")
    ];

    /// <summary>
    /// Verifies that ending a line resets the column so the next line can hold a full line of characters.
    /// </summary>
    [TestMethod]
    public void EndLine_WithFullLine_ShouldResetColumn()
    {
        // Arrange.
        var expected = new string('a', 76) + "\n" + new string('b', 76) + "\n";
        var buffer = new ArrayBufferWriter<char>();
        var writer = new LdifWriter(buffer, true, 76, LdifWriterNewLineKind.Unix);

        // Act.
        writer.Write(new string('a', 76));
        writer.EndLine();
        writer.Write(new string('b', 76));
        writer.EndLine();
        var actual = new string(buffer.WrittenSpan);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that writing characters one at a time folds when the line is full.
    /// </summary>
    /// <param name="count">The number of characters written.</param>
    /// <param name="expected">The expected output.</param>
    [TestMethod]
    [DynamicData(nameof(CharacterFoldData))]
    public void Write_WithCharacters_ShouldFoldWhenLineIsFull(int count, string expected)
    {
        // Arrange.
        var buffer = new ArrayBufferWriter<char>();
        var writer = new LdifWriter(buffer, true, 76, LdifWriterNewLineKind.Unix);

        // Act.
        for (var i = 0; i < count; i++)
        {
            writer.Write('x');
        }

        writer.EndLine();
        var actual = new string(buffer.WrittenSpan);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that writing characters when folding is disabled never folds.
    /// </summary>
    [TestMethod]
    public void Write_WithCharactersAndFoldingDisabled_ShouldNotFold()
    {
        // Arrange.
        var expected = new string('x', 200) + "\n";
        var buffer = new ArrayBufferWriter<char>();
        var writer = new LdifWriter(buffer, false, 76, LdifWriterNewLineKind.Unix);

        // Act.
        for (var i = 0; i < 200; i++)
        {
            writer.Write('x');
        }

        writer.EndLine();
        var actual = new string(buffer.WrittenSpan);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that writing a span after a character counts the character already on the line.
    /// </summary>
    [TestMethod]
    public void Write_WithCharacterThenSpan_ShouldCountCharacterInColumn()
    {
        // Arrange.
        var expected = "a" + new string('b', 75) + "\n b\n";
        var buffer = new ArrayBufferWriter<char>();
        var writer = new LdifWriter(buffer, true, 76, LdifWriterNewLineKind.Unix);

        // Act.
        writer.Write('a');
        writer.Write(new string('b', 76));
        writer.EndLine();
        var actual = new string(buffer.WrittenSpan);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that writing with the smallest supported maximum line length folds every two characters after the
    /// first line.
    /// </summary>
    [TestMethod]
    public void Write_WithMaximumLineLengthOfThree_ShouldFoldEveryTwoCharacters()
    {
        // Arrange.
        var expected = "abc\n de\n fg\n h\n";
        var buffer = new ArrayBufferWriter<char>();
        var writer = new LdifWriter(buffer, true, 3, LdifWriterNewLineKind.Unix);

        // Act.
        writer.Write("abcdefgh");
        writer.EndLine();
        var actual = new string(buffer.WrittenSpan);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that writing a surrogate pair with the smallest supported maximum line length moves the pair to the
    /// next line when only one column remains.
    /// </summary>
    [TestMethod]
    public void Write_WithMaximumLineLengthOfThreeAndSurrogatePair_ShouldMovePairToNextLine()
    {
        // Arrange.
        var expected = "ab\n \U0001F600\n c\n";
        var buffer = new ArrayBufferWriter<char>();
        var writer = new LdifWriter(buffer, true, 3, LdifWriterNewLineKind.Unix);

        // Act.
        writer.Write("ab\U0001F600c");
        writer.EndLine();
        var actual = new string(buffer.WrittenSpan);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that writing a span of a length around the fold boundaries folds minimally.
    /// </summary>
    /// <param name="length">The number of characters written.</param>
    /// <param name="expected">The expected output.</param>
    [TestMethod]
    [DynamicData(nameof(SpanFoldData))]
    public void Write_WithSpanAroundFoldBoundaries_ShouldFoldMinimally(int length, string expected)
    {
        // Arrange.
        var buffer = new ArrayBufferWriter<char>();
        var writer = new LdifWriter(buffer, true, 76, LdifWriterNewLineKind.Unix);

        // Act.
        writer.Write(new string('x', length));
        writer.EndLine();
        var actual = new string(buffer.WrittenSpan);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that writing a surrogate pair that ends exactly on the fold boundary keeps the pair on the line.
    /// </summary>
    [TestMethod]
    public void Write_WithSurrogatePairEndingOnFoldBoundary_ShouldKeepPairOnLine()
    {
        // Arrange.
        var expected = new string('a', 74) + "\U0001F600\n b\n";
        var buffer = new ArrayBufferWriter<char>();
        var writer = new LdifWriter(buffer, true, 76, LdifWriterNewLineKind.Unix);

        // Act.
        writer.Write(new string('a', 74) + "\U0001F600b");
        writer.EndLine();
        var actual = new string(buffer.WrittenSpan);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that writing a surrogate pair that straddles the fold boundary moves the pair to the next line.
    /// </summary>
    [TestMethod]
    public void Write_WithSurrogatePairStraddlingFoldBoundary_ShouldMovePairToNextLine()
    {
        // Arrange.
        var expected = new string('a', 75) + "\n \U0001F600b\n";
        var buffer = new ArrayBufferWriter<char>();
        var writer = new LdifWriter(buffer, true, 76, LdifWriterNewLineKind.Unix);

        // Act.
        writer.Write(new string('a', 75) + "\U0001F600b");
        writer.EndLine();
        var actual = new string(buffer.WrittenSpan);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }
}