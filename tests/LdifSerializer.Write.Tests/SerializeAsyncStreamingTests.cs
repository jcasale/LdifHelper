namespace LdifHelper.Tests;

using System.Text;

using static LdifHelper.Tests.Utilities.StringHelpers;

/// <summary>
/// Represents tests for the header, option, cancellation and failure behavior shared by the single record,
/// collection and asynchronous sequence overloads of <see cref="LdifSerializer"/>.
/// </summary>
[TestClass]
public class SerializeAsyncStreamingTests
{
    private const string FirstDn = "cn=Jane Doe,dc=domain,dc=com";
    private const string SecondDn = "cn=John Doe,dc=domain,dc=com";

    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, CancellationToken)"/>
    /// with a canceled token throws an exception and writes nothing.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithCanceledTokenAndSingleRecord_ShouldThrowAndWriteNothing()
    {
        // Arrange.
        await using var writer = new StringWriter();
        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<OperationCanceledException>(
            async () => await LdifSerializer.SerializeAsync(writer, CreateRecord(FirstDn), source.Token),
            "Expected a canceled token to throw an exception.");
        Assert.IsEmpty(writer.ToString());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a writer that fails propagates the failure.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithFailingWriterAndRecords_ShouldPropagateFailure()
    {
        // Arrange.
        await using var writer = new FailingTextWriter();

        // Act, Assert.
        var actual = await Assert.ThrowsExactlyAsync<IOException>(
            async () => await LdifSerializer.SerializeAsync(writer, [CreateRecord(FirstDn)], TestContext.CancellationToken),
            "Expected a failing text writer to throw an exception.");

        Assert.AreEqual("The writer failed.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, CancellationToken)"/>
    /// with a writer that fails propagates the failure.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithFailingWriterAndSingleRecord_ShouldPropagateFailure()
    {
        // Arrange.
        await using var writer = new FailingTextWriter();

        // Act, Assert.
        var actual = await Assert.ThrowsExactlyAsync<IOException>(
            async () => await LdifSerializer.SerializeAsync(writer, CreateRecord(FirstDn), TestContext.CancellationToken),
            "Expected a failing text writer to throw an exception.");

        Assert.AreEqual("The writer failed.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with the cancellation requested between records throws an exception after the first record was written.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithMidStreamCancellation_ShouldThrowAfterFirstRecord()
    {
        // Arrange.
        var expected = MergeLines(LdifWriterNewLineKind.Unix, "dn: " + FirstDn, "changetype: delete", string.Empty);
        await using var writer = new StringWriter();
        using var source = new CancellationTokenSource();

        // Act, Assert.
        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await LdifSerializer.SerializeAsync(writer, CancelAfterFirstRecord(source), new() { IncludeHeader = false, NewLineKind = LdifWriterNewLineKind.Unix }, source.Token),
            "Expected a cancellation requested between records to throw an exception.");
        Assert.AreEqual(expected, writer.ToString(), StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, CancellationToken)"/>
    /// with the default options writes the header before the record.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithSingleRecordAndDefaultOptions_WritesHeaderBeforeRecord()
    {
        // Arrange.
        var expectedDn = "dn: " + FirstDn;
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsync(writer, CreateRecord(FirstDn), TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.StartsWith("version: 1", actual, StringComparison.Ordinal);
        Assert.Contains(expectedDn, actual, StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a single record and the header enabled writes the header before the record.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsync_WithSingleRecordAndHeader_WritesHeaderBeforeRecord(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "version: 1", string.Empty, "dn: " + FirstDn, "changetype: delete", string.Empty);
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsync(writer, CreateRecord(FirstDn), new() { IncludeHeader = true, NewLineKind = newLineKind }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, CancellationToken)"/>
    /// with a null writer throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithSingleRecordAndNullWriter_ShouldThrow() =>
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.SerializeAsync(null!, CreateRecord(FirstDn), TestContext.CancellationToken),
            "Expected a null writer to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a sequence that fails propagates the failure after the preceding record was written.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithSourceThatFails_ShouldPropagateFailureAfterFirstRecord()
    {
        // Arrange.
        var expected = MergeLines(LdifWriterNewLineKind.Unix, "dn: " + FirstDn, "changetype: delete", string.Empty);
        await using var writer = new StringWriter();

        // Act, Assert.
        var actual = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            async () => await LdifSerializer.SerializeAsync(writer, FailAfterFirstRecord(), new() { IncludeHeader = false, NewLineKind = LdifWriterNewLineKind.Unix }, TestContext.CancellationToken),
            "Expected a failing source sequence to throw an exception.");

        Assert.AreEqual("The source failed.", actual.Message, StringComparer.Ordinal);
        Assert.AreEqual(expected, writer.ToString(), StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a writer that fails propagates the failure.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsyncEnumerable_WithFailingWriter_ShouldPropagateFailure()
    {
        // Arrange.
        await using var writer = new FailingTextWriter();

        // Act, Assert.
        var actual = await Assert.ThrowsExactlyAsync<IOException>(
            async () => await LdifSerializer.SerializeAsyncEnumerable(writer, ToAsyncEnumerable(CreateRecord(FirstDn)), TestContext.CancellationToken),
            "Expected a failing text writer to throw an exception.");

        Assert.AreEqual("The writer failed.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with the folding disabled writes a long line unfolded.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsyncEnumerable_WithFoldingDisabled_WritesLongLineUnfolded()
    {
        // Arrange.
        var value = new string('a', 200);
        var expected = MergeLines(LdifWriterNewLineKind.Unix, "dn: cn=Jane Doe", "description: " + value, string.Empty);
        await using var writer = new StringWriter();
        var record = new LdifAttrvalRecord("cn=Jane Doe", [new("description", [], value, false)]);

        // Act.
        await LdifSerializer.SerializeAsyncEnumerable(writer, ToAsyncEnumerable(record), new() { IncludeHeader = false, FoldLines = false, NewLineKind = LdifWriterNewLineKind.Unix }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with the default options writes the header before the first record.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsyncEnumerable_WithHeader_WritesHeaderBeforeFirstRecord(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "version: 1", string.Empty, "dn: " + FirstDn, "changetype: delete", string.Empty, "dn: " + SecondDn, "changetype: delete", string.Empty);
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsyncEnumerable(writer, ToAsyncEnumerable(CreateRecord(FirstDn), CreateRecord(SecondDn)), new() { IncludeHeader = true, NewLineKind = newLineKind }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a maximum line length folds at the maximum length.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsyncEnumerable_WithMaximumLineLength_FoldsAtMaximumLength()
    {
        // Arrange.
        var value = new string('a', 30);
        var expected = MergeLines(LdifWriterNewLineKind.Unix, "dn: cn=Jane Doe", "description: " + new string('a', 7), " " + new string('a', 19), " " + new string('a', 4), string.Empty);
        await using var writer = new StringWriter();
        var record = new LdifAttrvalRecord("cn=Jane Doe", [new("description", [], value, false)]);

        // Act.
        await LdifSerializer.SerializeAsyncEnumerable(writer, ToAsyncEnumerable(record), new() { IncludeHeader = false, MaximumLineLength = 20, NewLineKind = LdifWriterNewLineKind.Unix }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with the cancellation requested between records throws an exception after the first record was written.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsyncEnumerable_WithMidStreamCancellation_ShouldThrowAfterFirstRecord()
    {
        // Arrange.
        var expected = MergeLines(LdifWriterNewLineKind.Unix, "dn: " + FirstDn, "changetype: delete", string.Empty);
        await using var writer = new StringWriter();
        using var source = new CancellationTokenSource();

        // Act, Assert.
        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await LdifSerializer.SerializeAsyncEnumerable(writer, CancelAfterFirstRecordAsync(source), new() { IncludeHeader = false, NewLineKind = LdifWriterNewLineKind.Unix }, source.Token),
            "Expected a cancellation requested between records to throw an exception.");
        Assert.AreEqual(expected, writer.ToString(), StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a null record in the sequence throws an exception after the preceding record was written.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsyncEnumerable_WithNullRecordInSequence_ShouldThrow()
    {
        // Arrange.
        var expected = MergeLines(LdifWriterNewLineKind.Unix, "dn: " + FirstDn, "changetype: delete", string.Empty);
        await using var writer = new StringWriter();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.SerializeAsyncEnumerable(writer, ToAsyncEnumerable(CreateRecord(FirstDn), null!), new() { IncludeHeader = false, NewLineKind = LdifWriterNewLineKind.Unix }, TestContext.CancellationToken),
            "Expected a null record in the sequence to throw an exception.");
        Assert.AreEqual(expected, writer.ToString(), StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a sequence that fails propagates the failure after the preceding record was written.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsyncEnumerable_WithSourceThatFails_ShouldPropagateFailureAfterFirstRecord()
    {
        // Arrange.
        var expected = MergeLines(LdifWriterNewLineKind.Unix, "dn: " + FirstDn, "changetype: delete", string.Empty);
        await using var writer = new StringWriter();

        // Act, Assert.
        var actual = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            async () => await LdifSerializer.SerializeAsyncEnumerable(writer, FailAfterFirstRecordAsync(), new() { IncludeHeader = false, NewLineKind = LdifWriterNewLineKind.Unix }, TestContext.CancellationToken),
            "Expected a failing source sequence to throw an exception.");

        Assert.AreEqual("The source failed.", actual.Message, StringComparer.Ordinal);
        Assert.AreEqual(expected, writer.ToString(), StringComparer.Ordinal);
    }

    /// <summary>
    /// Creates a change delete record for the specified distinguished name.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the record.</param>
    /// <returns>The new record.</returns>
    private static LdifChangeDeleteRecord CreateRecord(string distinguishedName) => new(distinguishedName, []);

    /// <summary>
    /// Creates a sequence that yields a record, requests cancellation, and then yields a second record.
    /// </summary>
    /// <param name="source">The cancellation token source to cancel.</param>
    /// <returns>The sequence of records.</returns>
    private static IEnumerable<LdifRecord> CancelAfterFirstRecord(CancellationTokenSource source)
    {
        yield return CreateRecord(FirstDn);

        source.Cancel();

        yield return CreateRecord(SecondDn);
    }

    /// <summary>
    /// Creates a sequence that yields a record, requests cancellation, and then yields a second record.
    /// </summary>
    /// <param name="source">The cancellation token source to cancel.</param>
    /// <returns>The asynchronous sequence of records.</returns>
    private static async IAsyncEnumerable<LdifRecord> CancelAfterFirstRecordAsync(CancellationTokenSource source)
    {
        await Task.Yield();

        yield return CreateRecord(FirstDn);

        await source.CancelAsync();

        yield return CreateRecord(SecondDn);
    }

    /// <summary>
    /// Creates a sequence that yields a record and then fails.
    /// </summary>
    /// <returns>The sequence of records.</returns>
    private static IEnumerable<LdifRecord> FailAfterFirstRecord()
    {
        yield return CreateRecord(FirstDn);

        throw new InvalidOperationException("The source failed.");
    }

    /// <summary>
    /// Creates a sequence that yields a record and then fails.
    /// </summary>
    /// <returns>The asynchronous sequence of records.</returns>
    private static async IAsyncEnumerable<LdifRecord> FailAfterFirstRecordAsync()
    {
        await Task.Yield();

        yield return CreateRecord(FirstDn);

        throw new InvalidOperationException("The source failed.");
    }

    /// <summary>
    /// Creates an asynchronous sequence of the specified records.
    /// </summary>
    /// <param name="records">The records to return.</param>
    /// <returns>An asynchronous sequence of the records.</returns>
    private static async IAsyncEnumerable<LdifRecord> ToAsyncEnumerable(params LdifRecord[] records)
    {
        foreach (var record in records)
        {
            await Task.Yield();

            yield return record;
        }
    }

    /// <summary>
    /// Represents a text writer that fails every time it is written to.
    /// </summary>
    private sealed class FailingTextWriter : TextWriter
    {
        /// <inheritdoc/>
        public override Encoding Encoding => Encoding.UTF8;

        /// <inheritdoc/>
        public override Task WriteAsync(ReadOnlyMemory<char> buffer, CancellationToken cancellationToken = default) =>
            throw new IOException("The writer failed.");

        /// <inheritdoc/>
        public override Task WriteAsync(string? value) => throw new IOException("The writer failed.");

        /// <inheritdoc/>
        public override Task WriteAsync(char[] buffer, int index, int count) => throw new IOException("The writer failed.");

        /// <inheritdoc/>
        public override void Write(char value) => throw new IOException("The writer failed.");
    }
}