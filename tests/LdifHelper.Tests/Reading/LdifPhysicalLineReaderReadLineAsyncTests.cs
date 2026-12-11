namespace LdifHelper.Reading;

using Common.Stubs;

/// <summary>
/// Represents tests for the <see cref="LdifPhysicalLineReader.ReadLineAsync(CancellationToken)"/> method.
/// </summary>
[TestClass]
public class LdifPhysicalLineReaderReadLineAsyncTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.ReadLineAsync(CancellationToken)"/> when canceled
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
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson
            """;

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        using var cts = new CancellationTokenSource();

        // Act, Assert.
        var firstLine = await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await physicalLineReader.ReadLineAsync(cts.Token),
            "Expected a canceled physical line reader to throw an exception.");

        Assert.AreEqual("version: 1", firstLine.Text, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.ReadLineAsync(CancellationToken)"/> returns the same
    /// lines for each kind of line terminator and for a trailing terminator.
    /// </summary>
    /// <param name="content">The content under test.</param>
    /// <param name="expectedCount">The expected number of lines.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("a\nb\nc", 3)]
    [DataRow("a\nb\nc\n", 3)]
    [DataRow("a\r\nb\r\nc", 3)]
    [DataRow("a\r\nb\r\nc\r\n", 3)]
    [DataRow("a\rb\rc", 3)]
    [DataRow("a\rb\rc\r", 3)]
    [DataRow("a\r\nb\nc\r", 3)]
    [DataRow("a\n\nb\n\n", 4)]
    [DataRow("\n", 1)]
    [DataRow("", 0)]
    public async Task ReadLineAsync_WithLineTerminatorsAndTrailingTerminator_ReturnsExpectedLineCount(string content, int expectedCount)
    {
        // Arrange.
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);
        List<LdifPhysicalLine> lines = [];

        // Act.
        while (await physicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            lines.Add(line);
        }

        // Assert.
        Assert.HasCount(expectedCount, lines);

        for (var i = 0; i < lines.Count; i++)
        {
            Assert.AreEqual(i + 1, lines[i].LineNumber);
        }

        Assert.AreEqual(expectedCount, physicalLineReader.LineNumber);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.ReadLineAsync(CancellationToken)"/> with a reader that
    /// fails throws an exception reporting the line that could not be read.
    /// </summary>
    /// <param name="linesBeforeFailure">The number of lines read before the failure.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    public async Task ReadLineAsync_WithReaderThatFails_ShouldThrow(int linesBeforeFailure)
    {
        // Arrange.
        const string content = "version: 1\ndn: cn=a\ncn: a\n";

        var innerException = new IOException("The data could not be read.");
        using var reader = new FailingStringReader(content, linesBeforeFailure, innerException);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        for (var i = 0; i < linesBeforeFailure; i++)
        {
            await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);
        }

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifPhysicalLineReaderException>(
            async () => await physicalLineReader.ReadLineAsync(TestContext.CancellationToken),
            "Expected a failing reader to throw an exception.");

        // Assert.
        var line = linesBeforeFailure + 1;
        Assert.AreEqual((line, null), actual.LineRange);
        Assert.AreSame(innerException, actual.InnerException);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.ReadLineAsync(CancellationToken)"/> with a reader that
    /// throws a cancellation exception does not wrap the exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithReaderThatIsCanceled_ShouldNotWrapException()
    {
        // Arrange.
        const string content = "version: 1\ndn: cn=a\ncn: a\n";

        var innerException = new OperationCanceledException("Canceled.");
        using var reader = new FailingStringReader(content, 0, innerException);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<OperationCanceledException>(
            async () => await physicalLineReader.ReadLineAsync(TestContext.CancellationToken),
            "Expected a canceled reader to throw an exception.");

        // Assert.
        Assert.AreSame(innerException, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.ReadLineAsync(CancellationToken)"/> with a line that
    /// starts with a tab returns the tab as part of the text.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithTabPrefixedLine_KeepsTab()
    {
        // Arrange.
        const string content = "\tindented";
        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        var actual = await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual("\tindented", actual.Text, StringComparer.Ordinal);
        Assert.AreEqual(1, actual.LineNumber);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifPhysicalLineReader.ReadLineAsync(CancellationToken)"/> with valid
    /// input reads all lines and then returns the end of the input without advancing the line number.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadLineAsync_WithValidInput_ReturnsExpectedResults()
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

        LdifPhysicalLine[] expected =
        [
            new(1, "version: 1"),
            new(2, string.Empty),
            new(3, "dn: cn=Jane Doe,dc=example,dc=com"),
            new(4, "objectClass: top"),
            new(5, "objectClass: person"),
            new(6, "objectClass: organizationalPerson"),
            new(7, "cn: Jane Doe"),
            new(8, "givenName: Jane"),
            new(9, "sn: Doe"),
            new(10, "uid: jane.doe")
        ];

        using var reader = new StringReader(content);
        var physicalLineReader = new LdifPhysicalLineReader(reader);

        // Act.
        List<LdifPhysicalLine> lines = [];
        while (await physicalLineReader.ReadLineAsync(TestContext.CancellationToken) is { Text: not null } line)
        {
            lines.Add(line);
        }

        var extraLine = await physicalLineReader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.AreSequenceEqual(expected, lines);
        Assert.AreEqual(new(10, null), extraLine);
    }
}