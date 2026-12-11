namespace LdifHelper.Reading;

using Common.Stubs;

/// <summary>
/// Represents tests for the <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> method.
/// </summary>
[TestClass]
public class LdifLogicalLineReaderReadLineAsyncTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> at the end of the
    /// file returns null text.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_AtEndOfFile_ShouldReturnNullText()
    {
        // Arrange.
        const string content = "version: 1";

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        var firstLine = await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);
        var eofLine = await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual("version: 1", firstLine.Text, StringComparer.Ordinal);
        Assert.IsNull(eofLine.Text);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> when all lines are
    /// comments returns no lines.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WhenAllLinesAreComments_ShouldReturnNoLines()
    {
        // Arrange.
        const string content =
            """
            # Comment 1
            # Comment 2
            # Comment 3
            """;

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        List<LdifLogicalLine> actual = [];
        while (await logicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            actual.Add(line);
        }

        // Assert.
        Assert.IsEmpty(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> when canceled
    /// throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WhenCanceled_ShouldThrowException()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            """;

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);
        using var cts = new CancellationTokenSource();

        // Act, Assert.
        var firstLine = await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);
        await cts.CancelAsync();
        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await logicalLineReader.ReadLineAsync(cts.Token),
            "Expected a canceled logical line reader to throw an exception.");

        Assert.AreEqual("version: 1", firstLine.Text, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> when the first line
    /// is a comment skips it.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WhenFirstLineIsComment_ShouldSkipIt()
    {
        // Arrange.
        const string content =
            """
            # Comment
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            """;

        LdifLogicalLine[] expected =
        [
            new(2, 2, "version: 1"),
            new(3, 3, "dn: cn=Jane Doe,dc=example,dc=com")
        ];

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        List<LdifLogicalLine> actual = [];
        while (await logicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            actual.Add(line);
        }

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a comment at the
    /// end of the input, with or without a line terminator, returns the preceding line and then the end of the input.
    /// </summary>
    /// <param name="content">The content under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("a\n# comment")]
    [DataRow("a\n# comment\n")]
    [DataRow("a\n# comment\n continued")]
    public async Task ReadLineAsync_WithCommentAtEndOfInput_ReturnsPrecedingLineThenEnd(string content)
    {
        // Arrange.
        using var reader = new StringReader(content);
        var logicalLineReader = new LdifLogicalLineReader(new(reader));

        // Act.
        var first = await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);
        var second = await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual("a", first.Text, StringComparer.Ordinal);
        Assert.IsNull(second.Text);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with consecutive
    /// empty lines returns each empty line.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithConsecutiveEmptyLines_ShouldReturnEachEmptyLine()
    {
        // Arrange.
        const string content =
            """
            version: 1


            dn: cn=Jane Doe,dc=example,dc=com
            """;

        LdifLogicalLine[] expected =
        [
            new(1, 1, "version: 1"),
            new(2, 2, string.Empty),
            new(3, 3, string.Empty),
            new(4, 4, "dn: cn=Jane Doe,dc=example,dc=com")
        ];

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        List<LdifLogicalLine> actual = [];
        while (await logicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            actual.Add(line);
        }

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a continuation
    /// line containing only a space returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithContinuationLineContainingOnlySpace_ReturnsExpectedResults()
    {
        // Arrange.
        const string content = "version: 1\n\ndescription: Line one\n \nobjectClass: top";

        LdifLogicalLine[] expected =
        [
            new(1, 1, "version: 1"),
            new(2, 2, string.Empty),
            new(3, 4, "description: Line one"),
            new(5, 5, "objectClass: top")
        ];

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        List<LdifLogicalLine> actual = [];
        while (await logicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            actual.Add(line);
        }

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a comment that is
    /// folded skips the comment and the lines that continue it.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithFoldedComment_SkipsCommentAndContinuation()
    {
        // Arrange.
        const string content = "# comment\n more\n  and more\nnext";
        using var reader = new StringReader(content);
        var logicalLineReader = new LdifLogicalLineReader(new(reader));

        // Act.
        var actual = await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual("next", actual.Text, StringComparer.Ordinal);
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a folded
    /// line reads all lines.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithFoldedLine_ShouldReadAllLines()
    {
        // Arrange.
        const string content =
            """
            version: 1

            dn: cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchi
             tecture,ou=InformationSecurity,ou=EnterpriseTechnology,ou=GlobalITServices,ou
             =CorporateOperations,ou=HeadOffice,ou=NorthAmerica,ou=United States of Americ
             a,ou=Employees,ou=People,dc=example,dc=corp,dc=internal
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson
            cn: Jane Doe
            givenName: Jane
            sn: Doe
            uid: jane.doe
            """;

        LdifLogicalLine[] expected =
        [
            new(1, 1, "version: 1"),
            new(2, 2, string.Empty),
            new(3, 6, "dn: cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchitecture,ou=InformationSecurity,ou=EnterpriseTechnology,ou=GlobalITServices,ou=CorporateOperations,ou=HeadOffice,ou=NorthAmerica,ou=United States of America,ou=Employees,ou=People,dc=example,dc=corp,dc=internal"),
            new(7, 7, "objectClass: top"),
            new(8, 8, "objectClass: person"),
            new(9, 9, "objectClass: organizationalPerson"),
            new(10, 10, "cn: Jane Doe"),
            new(11, 11, "givenName: Jane"),
            new(12, 12, "sn: Doe"),
            new(13, 13, "uid: jane.doe")
        ];

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        List<LdifLogicalLine> actual = [];
        while (await logicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            actual.Add(line);
        }

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a folded line
    /// unfolds the line when the underlying reader's <see cref="TextReader.Peek"/> method returns -1.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithFoldedLineAndReaderThatPeeksNegativeOne_ShouldUnfoldLine()
    {
        // Arrange.
        var expected = new LdifLogicalLine(1, 2, "dn: cn=Jane Doe,dc=example,dc=com");

        using var reader = new NonPeekableStringReader("dn: cn=Jane\n  Doe,dc=example,dc=com\n");
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        var actual = await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with folded
    /// lines skips comments.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithFoldedLines_ShouldSkipComments()
    {
        // Arrange.
        const string content =
            """
            # Comment
            version: 1
            # Lorem ipsum dolor sit amet, consectetur adipiscing elit. Morbi massa ipsum,
             imperdiet viverra arcu ut, semper pulvinar diam. Proin imperdiet tortor purus
             , eget commodo urna varius at. Pellentesque sodales quam ac risus euismod viv
             erra.

            # Comment
            dn: cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchi
             tecture,ou=InformationSecurity,ou=EnterpriseTechnology,ou=GlobalITServices,ou
             =CorporateOperations,ou=HeadOffice,ou=NorthAmerica,ou=United States of Americ
             a,ou=Employees,ou=People,dc=example,dc=corp,dc=internal
            # Comment
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson
            cn: Jane Doe
            givenName: Jane
            sn: Doe
            uid: jane.doe
            # Comment
            """;

        LdifLogicalLine[] expected =
        [
            new(2, 2, "version: 1"),
            new(7, 7, string.Empty),
            new(9, 12, "dn: cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchitecture,ou=InformationSecurity,ou=EnterpriseTechnology,ou=GlobalITServices,ou=CorporateOperations,ou=HeadOffice,ou=NorthAmerica,ou=United States of America,ou=Employees,ou=People,dc=example,dc=corp,dc=internal"),
            new(14, 14, "objectClass: top"),
            new(15, 15, "objectClass: person"),
            new(16, 16, "objectClass: organizationalPerson"),
            new(17, 17, "cn: Jane Doe"),
            new(18, 18, "givenName: Jane"),
            new(19, 19, "sn: Doe"),
            new(20, 20, "uid: jane.doe")
        ];

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        List<LdifLogicalLine> actual = [];
        while (await logicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            actual.Add(line);
        }

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a hash that is not
    /// at the start of a line keeps the hash in the line.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithHashInsideLine_KeepsHash()
    {
        // Arrange.
        const string content = "value # not a comment\n #folded";
        using var reader = new StringReader(content);
        var logicalLineReader = new LdifLogicalLineReader(new(reader));

        // Act.
        var actual = await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual("value # not a comment#folded", actual.Text, StringComparer.Ordinal);
        Assert.AreEqual(1, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a long chain of
    /// continuation lines returns one logical line spanning all of the physical lines.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithLongChainOfContinuationLines_ReturnsOneLogicalLine()
    {
        // Arrange.
        var expected = "start" + new string('x', 999);
        List<string> lines =
        [
            "start",
            .. Enumerable.Repeat(" x", 999)
        ];
        using var reader = new StringReader(string.Join('\n', lines));
        var logicalLineReader = new LdifLogicalLineReader(new(reader));

        // Act.
        var actual = await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual.Text, StringComparer.Ordinal);
        Assert.AreEqual(1, actual.StartLineNumber);
        Assert.AreEqual(1000, actual.EndLineNumber);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with multiple
    /// sequential folded lines unfolds each line correctly.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithMultipleSequentialFoldedLines_ShouldUnfoldEachCorrectly()
    {
        // Arrange.
        const string content =
            """
            version: 1

            dn: cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchi
             tecture,ou=InformationSecurity,dc=example,dc=com
            description: This is a very long description that spans multiple lines and co
             ntains important information about the user account
            objectClass: top
            """;

        LdifLogicalLine[] expected =
        [
            new(1, 1, "version: 1"),
            new(2, 2, string.Empty),
            new(3, 4, "dn: cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchitecture,ou=InformationSecurity,dc=example,dc=com"),
            new(5, 6, "description: This is a very long description that spans multiple lines and contains important information about the user account"),
            new(7, 7, "objectClass: top")
        ];

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        List<LdifLogicalLine> actual = [];
        while (await logicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            actual.Add(line);
        }

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a line that
    /// starts with a space after a blank line, a comment or the start of the input throws an exception.
    /// </summary>
    /// <param name="content">The content under test.</param>
    /// <param name="skippedReads">The number of logical lines to read before the failing read.</param>
    /// <param name="line">The line number expected in the exception.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(" x", 0, 1L)]
    [DataRow("\n x", 1, 2L)]
    [DataRow("a\n\n x", 2, 3L)]
    public async Task ReadLineAsync_WithOrphanedContinuationLine_ShouldThrowWithLineNumber(string content, int skippedReads, long line)
    {
        // Arrange.
        using var reader = new StringReader(content);
        var logicalLineReader = new LdifLogicalLineReader(new(reader));

        for (var i = 0; i < skippedReads; i++)
        {
            await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);
        }

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifLogicalLineReaderException>(
            async () => await logicalLineReader.ReadLineAsync(TestContext.CancellationToken),
            "Expected an orphaned continuation line to throw an exception.");

        // Assert.
        Assert.AreEqual((line, null), actual.LineRange);
        Assert.AreEqual(
            string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Line {line}: Unexpected whitespace at the start of a new line."),
            actual.Message,
            StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> without folded
    /// lines reads all lines.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithoutFoldedLines_ShouldReadAllLines()
    {
        // Arrange.
        const string content =
            """
            version: 1

            dn: cn=Jane Doe,dc=example,dc=com
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson
            cn: Jane Doe
            givenName: Jane
            sn: Doe
            uid: jane.doe
            """;

        LdifLogicalLine[] expected =
        [
            new(1, 1, "version: 1"),
            new(2, 2, string.Empty),
            new(3, 3, "dn: cn=Jane Doe,dc=example,dc=com"),
            new(4, 4, "objectClass: top"),
            new(5, 5, "objectClass: person"),
            new(6, 6, "objectClass: organizationalPerson"),
            new(7, 7, "cn: Jane Doe"),
            new(8, 8, "givenName: Jane"),
            new(9, 9, "sn: Doe"),
            new(10, 10, "uid: jane.doe")
        ];

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        List<LdifLogicalLine> actual = [];
        while (await logicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            actual.Add(line);
        }

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> without folded
    /// lines skips comments.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithoutFoldedLines_ShouldSkipComments()
    {
        // Arrange.
        const string content =
            """
            # Comment
            version: 1
            # Comment

            # Comment
            dn: cn=Jane Doe,dc=example,dc=com
            # Comment
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson
            cn: Jane Doe
            givenName: Jane
            sn: Doe
            uid: jane.doe
            # Comment
            """;

        LdifLogicalLine[] expected =
        [
            new(2, 2, "version: 1"),
            new(4, 4, string.Empty),
            new(6, 6, "dn: cn=Jane Doe,dc=example,dc=com"),
            new(8, 8, "objectClass: top"),
            new(9, 9, "objectClass: person"),
            new(10, 10, "objectClass: organizationalPerson"),
            new(11, 11, "cn: Jane Doe"),
            new(12, 12, "givenName: Jane"),
            new(13, 13, "sn: Doe"),
            new(14, 14, "uid: jane.doe")
        ];

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        List<LdifLogicalLine> actual = [];
        while (await logicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            actual.Add(line);
        }

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a text reader that
    /// fails on the first line throws the physical line reader exception unchanged.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithReaderThatFailsOnFirstLine_ShouldThrowPhysicalLineReaderException()
    {
        // Arrange.
        var innerException = new IOException("The data could not be read.");
        using var reader = new FailingStringReader("dn: cn=a\n", 0, innerException);
        var logicalLineReader = new LdifLogicalLineReader(new(reader));

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifPhysicalLineReaderException>(
            async () => await logicalLineReader.ReadLineAsync(TestContext.CancellationToken),
            "Expected a failing text reader to throw an exception.");

        // Assert.
        Assert.AreEqual((1, null), actual.LineRange);
        Assert.AreEqual("Line 1: An error occurred while attempting to read a physical line.", actual.Message, StringComparer.Ordinal);
        Assert.AreSame(innerException, actual.InnerException);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a text reader that
    /// fails while the next line is inspected for a continuation throws the physical line reader exception unchanged.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithReaderThatFailsWhileLookingForContinuation_ShouldThrowPhysicalLineReaderException()
    {
        // Arrange.
        var innerException = new IOException("The data could not be read.");
        using var reader = new FailingStringReader("dn: cn=a\ncn: a\n", 1, innerException);
        var logicalLineReader = new LdifLogicalLineReader(new(reader));

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifPhysicalLineReaderException>(
            async () => await logicalLineReader.ReadLineAsync(TestContext.CancellationToken),
            "Expected a failing text reader to throw an exception.");

        // Assert.
        Assert.AreEqual((2, null), actual.LineRange);
        Assert.AreSame(innerException, actual.InnerException);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a single
    /// line returns the line.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithSingleLine_ShouldReturnLine()
    {
        // Arrange.
        const string content = "version: 1";

        LdifLogicalLine[] expected = [new(1, 1, "version: 1")];

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        var logicalLineReader = new LdifLogicalLineReader(physicalLineReader);

        // Act.
        List<LdifLogicalLine> actual = [];
        while (await logicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            actual.Add(line);
        }

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLogicalLineReader.ReadLineAsync(CancellationToken)"/> with a line that
    /// starts with a tab does not treat the line as a continuation.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithTabPrefixedLine_DoesNotTreatLineAsContinuation()
    {
        // Arrange.
        const string content = "a\n\tb";
        using var reader = new StringReader(content);
        var logicalLineReader = new LdifLogicalLineReader(new(reader));

        // Act.
        var first = await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);
        var second = await logicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual("a", first.Text, StringComparer.Ordinal);
        Assert.AreEqual("\tb", second.Text, StringComparer.Ordinal);
        Assert.AreEqual(2, second.StartLineNumber);
    }
}