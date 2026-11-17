namespace LdifHelper.Tests;

using LdifHelper.Tests.Stubs;

/// <summary>
/// Represents tests for the <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> method.
/// </summary>
[TestClass]
public class NextLineStartsWithSpaceAsyncTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> after
    /// all lines have been read returns false.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_AfterAllLinesRead_ShouldReturnFalse()
    {
        // Arrange.
        const string content = "version: 1";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        while (await physicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null })
        {
            // Consume all lines.
        }

        var actual = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> after
    /// a line has been read returns true for a continuation line.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_AfterReadLineAsync_ShouldReturnTrueForContinuationLine()
    {
        // Arrange.
        const string content = "dn: cn=Test,\n dc=domain,dc=com";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        _ = await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);
        var actual = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/>
    /// multiple times returns the same result.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_CalledMultipleTimes_ShouldReturnSameResult()
    {
        // Arrange.
        const string content = " continuation";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        var actual0 = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);
        var actual1 = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);
        var actual2 = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsTrue(actual0);
        Assert.IsTrue(actual1);
        Assert.IsTrue(actual2);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> does
    /// not affect the line number.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_ShouldNotAffectLineNumber()
    {
        // Arrange.
        const string content = "version: 1";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        var expected = physicalLineReader.LineNumber;

        // Act.
        _ = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);
        _ = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);
        var actual = physicalLineReader.LineNumber;

        // Assert.
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> does
    /// not affect a subsequent <see cref="LdifPhysicalLineReader.ReadLineAsync(CancellationToken)"/> call.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_ShouldNotAffectSubsequentReadLineAsync()
    {
        // Arrange.
        const string content = "version: 1";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        _ = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);
        var actual = await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(1, actual.LineNumber);
        Assert.AreEqual(content, actual.Text, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> with a
    /// canceled token throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_WithCanceledToken_ShouldThrow()
    {
        // Arrange.
        const string content = "a";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        // Act, Assert.
        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await physicalLineReader.NextLineStartsWithSpaceAsync(source.Token),
            "Expected a canceled token to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> with
    /// content returns false.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_WithContent_ShouldReturnFalse()
    {
        // Arrange.
        const string content = "version: 1";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        var actual = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> with
    /// empty content returns false.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_WithEmptyContent_ShouldReturnFalse()
    {
        // Arrange.
        using var reader = new StringReader(string.Empty);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        var actual = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> with
    /// an empty line returns false.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_WithEmptyLine_ShouldReturnFalse()
    {
        // Arrange.
        const string content = "\nversion: 1";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        var actual = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.ReadLineAsync(CancellationToken)"/> after
    /// <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> reached the end of the input
    /// returns the end of the input without advancing the line number.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_WithEndOfInputThenReadLine_ReturnsEndWithoutAdvancingLineNumber()
    {
        // Arrange.
        const string content = "a";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Act.
        var startsWithSpace = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);
        var actual = await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsFalse(startsWithSpace);
        Assert.IsNull(actual.Text);
        Assert.AreEqual(1, actual.LineNumber);
        Assert.AreEqual(1, physicalLineReader.LineNumber);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> does
    /// not advance the line number until the buffered line is read.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_WithLookaheadBeforeReadLine_AdvancesLineNumberOnlyWhenLineIsRead()
    {
        // Arrange.
        const string content = "a\n b\nc";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Act.
        var startsWithSpace = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);
        var lineNumberAfterLookahead = physicalLineReader.LineNumber;
        var actual = await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsTrue(startsWithSpace);
        Assert.AreEqual(1, lineNumberAfterLookahead);
        Assert.AreEqual(" b", actual.Text, StringComparer.Ordinal);
        Assert.AreEqual(2, actual.LineNumber);
        Assert.AreEqual(2, physicalLineReader.LineNumber);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> with a
    /// reader that fails throws an exception reporting the line that could not be read.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_WithReaderThatFails_ShouldThrow()
    {
        // Arrange.
        const string content = "version: 1\ndn: cn=a\ncn: a\n";

        var innerException = new IOException("The data could not be read.");
        using var reader = new FailingStringReader(content, 1, innerException);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifPhysicalLineReaderException>(
            async () => await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken),
            "Expected a failing reader to throw an exception.");

        // Assert.
        Assert.AreEqual((2, null), actual.LineRange);
        Assert.AreEqual("Line 2: An error occurred while attempting to read a physical line.", actual.Message, StringComparer.Ordinal);
        Assert.AreSame(innerException, actual.InnerException);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/>
    /// returns true for a continuation line when the underlying reader's <see cref="TextReader.Peek"/> method returns -1.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_WithReaderThatPeeksNegativeOne_ShouldReturnTrueForContinuationLine()
    {
        // Arrange.
        using var reader = new NonPeekableStringReader("version: 1\n continued");
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        _ = await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);
        var actual = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.NextLineStartsWithSpaceAsync(CancellationToken)"/> when
    /// the next line starts with a tab returns false.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task NextLineStartsWithSpaceAsync_WithTabPrefixedLine_ReturnsFalse()
    {
        // Arrange.
        const string content = "\tindented";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        var actual = await physicalLineReader.NextLineStartsWithSpaceAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsFalse(actual);
    }
}