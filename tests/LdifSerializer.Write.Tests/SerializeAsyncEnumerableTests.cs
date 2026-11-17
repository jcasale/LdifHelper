namespace LdifHelper.Tests;

using static LdifHelper.Tests.Utilities.StringHelpers;

/// <summary>
/// Represents tests for the <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/> method.
/// </summary>
[TestClass]
public class SerializeAsyncEnumerableTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with an attrval record followed by a change record throws an exception and does not write the change record.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsyncEnumerable_WithAttrvalRecordFollowedByChangeRecord_ShouldThrow(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=Jane Doe,dc=domain,dc=com", "cn: Jane Doe", string.Empty);
        var records = ToAsyncEnumerable(
            new LdifAttrvalRecord("cn=Jane Doe,dc=domain,dc=com", [new("cn", [], "Jane Doe", false)]),
            new LdifChangeDeleteRecord("cn=John Doe,dc=domain,dc=com", []));
        await using var writer = new StringWriter();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            async () => await LdifSerializer.SerializeAsyncEnumerable(writer, records, new() { IncludeHeader = false, NewLineKind = newLineKind }, TestContext.CancellationToken),
            "Expected a change record following an attrval record to throw an exception.");
        Assert.AreEqual(expected, writer.ToString(), StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a canceled token does not enumerate the records.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsyncEnumerable_WithCanceledToken_ShouldNotEnumerateRecords()
    {
        // Arrange.
        var enumerated = false;
        var records = TrackEnumeration(() => enumerated = true);
        await using var writer = new StringWriter();
        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<OperationCanceledException>(
            async () => await LdifSerializer.SerializeAsyncEnumerable(writer, records, source.Token),
            "Expected a canceled token to throw an exception.");

        Assert.IsFalse(enumerated, "Expected a canceled token to prevent the records from being enumerated.");
        Assert.IsEmpty(writer.ToString());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a change record followed by an attrval record throws an exception and does not write the attrval record.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsyncEnumerable_WithChangeRecordFollowedByAttrvalRecord_ShouldThrow(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=Jane Doe,dc=domain,dc=com", "changetype: delete", string.Empty);
        var records = ToAsyncEnumerable(
            new LdifChangeDeleteRecord("cn=Jane Doe,dc=domain,dc=com", []),
            new LdifAttrvalRecord("cn=John Doe,dc=domain,dc=com", [new("cn", [], "John Doe", false)]));
        await using var writer = new StringWriter();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            async () => await LdifSerializer.SerializeAsyncEnumerable(writer, records, new() { IncludeHeader = false, NewLineKind = newLineKind }, TestContext.CancellationToken),
            "Expected an attrval record following a change record to throw an exception.");

        Assert.AreEqual(expected, writer.ToString(), StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with no records and a header writes nothing, not even the header.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsyncEnumerable_WithEmptyRecordsAndHeader_WritesNothing(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsyncEnumerable(writer, ToAsyncEnumerable(), new() { NewLineKind = newLineKind }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.IsEmpty(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with multiple records separates the records with a single empty line.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsyncEnumerable_WithMultipleRecords_SeparatesRecordsWithSingleEmptyLine(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=Jane Doe,dc=domain,dc=com", "cn: Jane Doe", string.Empty, "dn: cn=John Doe,dc=domain,dc=com", "cn: John Doe", string.Empty);
        var records = ToAsyncEnumerable(
            new LdifAttrvalRecord("cn=Jane Doe,dc=domain,dc=com", [new("cn", [], "Jane Doe", false)]),
            new LdifAttrvalRecord("cn=John Doe,dc=domain,dc=com", [new("cn", [], "John Doe", false)]));
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsyncEnumerable(writer, records, new() { IncludeHeader = false, NewLineKind = newLineKind }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with null options throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsyncEnumerable_WithNullOptions_ShouldThrow()
    {
        // Arrange.
        await using var writer = new StringWriter();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.SerializeAsyncEnumerable(writer, ToAsyncEnumerable(), null!, TestContext.CancellationToken),
            "Expected null options to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, CancellationToken)"/>
    /// with null records throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsyncEnumerable_WithNullRecords_ShouldThrow()
    {
        // Arrange.
        await using var writer = new StringWriter();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.SerializeAsyncEnumerable(writer, null!, TestContext.CancellationToken),
            "Expected null records to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsyncEnumerable(TextWriter, IAsyncEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a null writer throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsyncEnumerable_WithNullWriter_ShouldThrow() =>
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.SerializeAsyncEnumerable(null!, ToAsyncEnumerable(), TestContext.CancellationToken),
            "Expected a null writer to throw an exception.");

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
    /// Creates an asynchronous sequence of a single record that reports when it is enumerated.
    /// </summary>
    /// <param name="onEnumerated">The action to invoke when the enumeration starts.</param>
    /// <returns>An asynchronous sequence of a single record.</returns>
    private static async IAsyncEnumerable<LdifRecord> TrackEnumeration(Action onEnumerated)
    {
        onEnumerated();

        await Task.Yield();

        yield return new LdifChangeDeleteRecord("cn=Jane Doe,dc=domain,dc=com", []);
    }
}