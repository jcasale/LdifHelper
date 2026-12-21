namespace LdifHelper;

using System.Globalization;

using Common.Stubs;

/// <summary>
/// Represents tests for the <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> method.
/// </summary>
[TestClass]
public class LdifLineReaderReadAsyncTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> after the end of the input keeps
    /// returning false, an empty line and the number of the last physical line.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_AfterEndOfInput_ShouldReturnFalseWithLastLineNumber()
    {
        // Arrange.
        const string content = "a\nb\n";

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        await ReadAllAsync(lineReader, TestContext.CancellationToken);

        // Act.
        var actual = await lineReader.ReadAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsTrue(lineReader.Current.IsEmpty);
        Assert.AreEqual(2, lineReader.StartLineNumber);
        Assert.AreEqual(2, lineReader.EndLineNumber);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with a token that is already canceled returns a canceled task instead of throwing.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithCanceledToken_ShouldReturnCanceledTask()
    {
        // Arrange.
        const string content = "version: 1";

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        // Act.
        var actual = lineReader.ReadAsync(source.Token);

        // Assert.
        Assert.IsTrue(actual.IsCanceled);

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await actual,
            "Expected the read with a canceled token to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with a reader that returns the
    /// content in small chunks returns the same lines as a reader that returns it at once.
    /// </summary>
    /// <param name="chunkLength">The largest number of chars returned by each read of the underlying reader.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(7)]
    [DataRow(int.MaxValue)]
    public async Task ReadAsync_WithChunkedReader_ReturnsExpectedResults(int chunkLength)
    {
        // Arrange.
        const string content = "# comment\r\n folded\r\nversion: 1\r\n\r\ndn: cn=a\r\n b\rcn: a\n\ndescription: x\n y\n z";

        (long Start, long End, string Text)[] expected =
        [
            (1, 2, "# commentfolded"),
            (3, 3, "version: 1"),
            (4, 4, string.Empty),
            (5, 6, "dn: cn=ab"),
            (7, 7, "cn: a"),
            (8, 8, string.Empty),
            (9, 11, "description: xyz")
        ];

        using var reader = new ChunkedStringReader(content, chunkLength);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await ReadAllAsync(lineReader, TestContext.CancellationToken);

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with comment lines returns the comments, including folded ones, as logical lines.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithCommentLines_ReturnsComments()
    {
        // Arrange.
        const string content = "# Comment\nversion: 1\n# Folded\n  comment\n#\n";

        (long Start, long End, string Text)[] expected =
        [
            (1, 1, "# Comment"),
            (2, 2, "version: 1"),
            (3, 4, "# Folded comment"),
            (5, 5, "#")
        ];

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await ReadAllAsync(lineReader, TestContext.CancellationToken);

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with a continuation line that contains only a space returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithContinuationLineContainingOnlySpace_ReturnsExpectedResults()
    {
        // Arrange.
        const string content = "version: 1\n\ndescription: Line one\n \nobjectClass: top";

        (long Start, long End, string Text)[] expected =
        [
            (1, 1, "version: 1"),
            (2, 2, string.Empty),
            (3, 4, "description: Line one"),
            (5, 5, "objectClass: top")
        ];

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await ReadAllAsync(lineReader, TestContext.CancellationToken);

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> exposes the same text through <see cref="LdifLineReader.CurrentMemory"/> as through <see cref="LdifLineReader.Current"/>.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithCurrentMemory_ReturnsSameTextAsCurrent()
    {
        // Arrange.
        const string content = "dn: cn=Jane\n  Doe,dc=example,dc=com\n";

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await lineReader.ReadAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual("dn: cn=Jane Doe,dc=example,dc=com", lineReader.CurrentMemory.ToString(), StringComparer.Ordinal);
        Assert.IsTrue(lineReader.CurrentMemory.Span.SequenceEqual(lineReader.Current));
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with empty content returns false
    /// with an empty line and line numbers of zero.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithEmptyContent_ShouldReturnFalse()
    {
        // Arrange.
        using var reader = new StringReader(string.Empty);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await lineReader.ReadAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsTrue(lineReader.Current.IsEmpty);
        Assert.AreEqual(0, lineReader.StartLineNumber);
        Assert.AreEqual(0, lineReader.EndLineNumber);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with consecutive empty lines returns each empty line.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithEmptyLines_ReturnsEachEmptyLine()
    {
        // Arrange.
        const string content = "version: 1\n\n\ndn: cn=Jane Doe,dc=example,dc=com";

        (long Start, long End, string Text)[] expected =
        [
            (1, 1, "version: 1"),
            (2, 2, string.Empty),
            (3, 3, string.Empty),
            (4, 4, "dn: cn=Jane Doe,dc=example,dc=com")
        ];

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await ReadAllAsync(lineReader, TestContext.CancellationToken);

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with folded lines returns the unfolded lines and the physical lines they span.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithFoldedLines_ReturnsUnfoldedLines()
    {
        // Arrange.
        const string content =
            "version: 1\n" +
            "\n" +
            "dn: cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchi\n" +
            " tecture,ou=InformationSecurity,dc=example,dc=com\n" +
            "description: This is a very long description that spans multiple lines and co\n" +
            " ntains important information about the user account\n" +
            "objectClass: top\n";

        (long Start, long End, string Text)[] expected =
        [
            (1, 1, "version: 1"),
            (2, 2, string.Empty),
            (3, 4, "dn: cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchitecture,ou=InformationSecurity,dc=example,dc=com"),
            (5, 6, "description: This is a very long description that spans multiple lines and contains important information about the user account"),
            (7, 7, "objectClass: top")
        ];

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await ReadAllAsync(lineReader, TestContext.CancellationToken);

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with a hash that is not at the
    /// start of a line keeps the hash in the line.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithHashInsideLine_KeepsHash()
    {
        // Arrange.
        const string content = "value # not a comment\n #folded";

        (long Start, long End, string Text)[] expected = [(1, 2, "value # not a comment#folded")];

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await ReadAllAsync(lineReader, TestContext.CancellationToken);

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with a line longer than the
    /// initial buffer grows the buffer and returns the whole line.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithLineLongerThanBuffer_ReturnsWholeLine()
    {
        // Arrange.
        var value = new string('x', 1000);
        var content = $"description: {value[..500]}\n {value[500..]}\ncn: a";

        (long Start, long End, string Text)[] expected =
        [
            (1, 2, $"description: {value}"),
            (3, 3, "cn: a")
        ];

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader, bufferLength: 256);

        // Act.
        var actual = await ReadAllAsync(lineReader, TestContext.CancellationToken);

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with a line longer than the
    /// maximum line length throws an exception that reports the lines of the logical line.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <param name="start">The first line number expected in the exception.</param>
    /// <param name="end">The last line number expected in the exception.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("abcdefghijk\n", 1L, 1L)]
    [DataRow("dn: cn=abc\n def\n", 1L, 2L)]
    [DataRow("a\n\nbcde\n fghi\n jkl\n", 3L, 5L)]
    public async Task ReadAsync_WithLineLongerThanMaxLineLength_ShouldThrow(string content, long start, long end)
    {
        // Arrange.
        var expected = start == end
            ? string.Create(CultureInfo.InvariantCulture, $"Line {start}: The logical line is longer than the limit of 10 chars.")
            : string.Create(CultureInfo.InvariantCulture, $"Lines {start}-{end}: The logical line is longer than the limit of 10 chars.");

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader, maxLineLength: 10);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifLineReaderException>(
            async () => await ReadAllAsync(lineReader, TestContext.CancellationToken),
            "Expected the line longer than the maximum line length to throw an exception.");

        // Assert.
        Assert.AreEqual(expected, actual.Message, StringComparer.Ordinal);
        Assert.AreEqual(start, actual.StartLineNumber);
        Assert.AreEqual(end, actual.EndLineNumber);
        Assert.IsNull(actual.InnerException);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with each kind of line separator returns the expected lines without separators.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <param name="joined">The expected lines joined with a vertical bar.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("a\nb\nc", "a|b|c")]
    [DataRow("a\nb\nc\n", "a|b|c")]
    [DataRow("a\r\nb\r\nc", "a|b|c")]
    [DataRow("a\r\nb\r\nc\r\n", "a|b|c")]
    [DataRow("a\rb\rc", "a|b|c")]
    [DataRow("a\rb\rc\r", "a|b|c")]
    [DataRow("a\r\nb\nc\r", "a|b|c")]
    [DataRow("a\n\nb\n\n", "a||b|")]
    [DataRow("a\r\rb", "a||b")]
    [DataRow("\n", "")]
    public async Task ReadAsync_WithLineSeparators_ReturnsExpectedResults(string content, string joined)
    {
        // Arrange.
        var expected = joined
            .Split('|')
            .Select((text, index) => (Start: (long)index + 1, End: (long)index + 1, Text: text))
            .ToArray();

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await ReadAllAsync(lineReader, TestContext.CancellationToken);

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with a long chain of
    /// continuation lines returns one logical line spanning all of the physical lines.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithLongChainOfContinuationLines_ReturnsOneLogicalLine()
    {
        // Arrange.
        var content = string.Join('\n', ["start", .. Enumerable.Repeat(" x", 999)]);

        (long Start, long End, string Text)[] expected = [(1, 1000, $"start{new string('x', 999)}")];

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await ReadAllAsync(lineReader, TestContext.CancellationToken);

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with a line that starts with a
    /// space at the start of the input or after an empty line throws an exception.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <param name="line">The line number expected in the exception.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(" x", 1L)]
    [DataRow("\n x", 2L)]
    [DataRow("a\n\n x", 3L)]
    [DataRow("a\r\n\r\n x", 3L)]
    public async Task ReadAsync_WithOrphanedContinuationLine_ShouldThrow(string content, long line)
    {
        // Arrange.
        var expected = string.Create(CultureInfo.InvariantCulture, $"Line {line}: Unexpected whitespace at the start of a new line.");

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifLineReaderException>(
            async () => await ReadAllAsync(lineReader, TestContext.CancellationToken),
            "Expected the orphaned continuation line to throw an exception.");

        // Assert.
        Assert.AreEqual(expected, actual.Message, StringComparer.Ordinal);
        Assert.AreEqual(line, actual.StartLineNumber);
        Assert.AreEqual(line, actual.EndLineNumber);
        Assert.IsNull(actual.InnerException);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with a reader that fails throws
    /// an exception that reports the lines of the logical line being read.
    /// </summary>
    /// <param name="charsBeforeFailure">The number of chars read before the failure.</param>
    /// <param name="start">The first line number expected in the exception.</param>
    /// <param name="end">The last line number expected in the exception.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(0, 1L, 1L)]
    [DataRow(5, 1L, 1L)]
    [DataRow(9, 1L, 1L)]
    [DataRow(10, 2L, 2L)]
    [DataRow(24, 2L, 2L)]
    [DataRow(25, 2L, 3L)]
    [DataRow(27, 2L, 3L)]
    public async Task ReadAsync_WithReaderThatFails_ShouldThrow(int charsBeforeFailure, long start, long end)
    {
        // Arrange.
        const string content = "dn: cn=a\ndescription: x\n y\n";

        var expected = start == end
            ? string.Create(CultureInfo.InvariantCulture, $"Line {start}: An error occurred while attempting to read from the underlying reader.")
            : string.Create(CultureInfo.InvariantCulture, $"Lines {start}-{end}: An error occurred while attempting to read from the underlying reader.");

        var innerException = new IOException("The data could not be read.");

        using var reader = new FailingStringReader(content, charsBeforeFailure, innerException);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifLineReaderException>(
            async () => await ReadAllAsync(lineReader, TestContext.CancellationToken),
            "Expected the failing reader to throw an exception.");

        // Assert.
        Assert.AreEqual(expected, actual.Message, StringComparer.Ordinal);
        Assert.AreEqual(start, actual.StartLineNumber);
        Assert.AreEqual(end, actual.EndLineNumber);
        Assert.AreSame(innerException, actual.InnerException);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with a reader that throws a cancellation exception does not wrap the exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithReaderThatIsCanceled_ShouldNotWrapException()
    {
        // Arrange.
        const string content = "version: 1\n";

        var innerException = new OperationCanceledException("Canceled.");

        using var reader = new FailingStringReader(content, 0, innerException);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<OperationCanceledException>(
            async () => await lineReader.ReadAsync(TestContext.CancellationToken),
            "Expected the canceled reader to throw an exception.");

        // Assert.
        Assert.AreSame(innerException, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> with a line that starts with a
    /// tab does not treat the line as a continuation.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithTabPrefixedLine_DoesNotTreatLineAsContinuation()
    {
        // Arrange.
        const string content = "a\n\tb";

        (long Start, long End, string Text)[] expected =
        [
            (1, 1, "a"),
            (2, 2, "\tb")
        ];

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader);

        // Act.
        var actual = await ReadAllAsync(lineReader, TestContext.CancellationToken);

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Reads every remaining logical line from the reader.
    /// </summary>
    /// <param name="lineReader">The reader to read from.</param>
    /// <param name="cancellationToken">A token to cancel the reads.</param>
    /// <returns>A <see cref="Task{TResult}"/> whose result contains the line numbers and text of each logical line.</returns>
    private static async Task<List<(long Start, long End, string Text)>> ReadAllAsync(LdifLineReader lineReader, CancellationToken cancellationToken)
    {
        List<(long Start, long End, string Text)> lines = [];

        while (await lineReader.ReadAsync(cancellationToken))
        {
            lines.Add((lineReader.StartLineNumber, lineReader.EndLineNumber, lineReader.Current.ToString()));
        }

        return lines;
    }
}