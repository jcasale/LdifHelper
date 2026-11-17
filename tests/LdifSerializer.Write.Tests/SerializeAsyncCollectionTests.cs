namespace LdifHelper.Tests;

using static LdifHelper.Tests.Utilities.StringHelpers;

/// <summary>
/// Represents tests for the <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
/// and <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/> methods.
/// </summary>
[TestClass]
public class SerializeAsyncCollectionTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with an attrval record followed by a change record throws an exception and does not write the change record.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsync_WithAttrvalRecordFollowedByChangeRecord_ShouldThrow(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=Jane Doe,dc=domain,dc=com", "cn: Jane Doe", string.Empty);
        LdifRecord[] records =
        [
            new LdifAttrvalRecord("cn=Jane Doe,dc=domain,dc=com", [new("cn", [], "Jane Doe", false)]),
            new LdifChangeDeleteRecord("cn=John Doe,dc=domain,dc=com", [])
        ];
        await using var writer = new StringWriter();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            async () => await LdifSerializer.SerializeAsync(writer, records, new() { IncludeHeader = false, NewLineKind = newLineKind }, TestContext.CancellationToken),
            "Expected a change record following an attrval record to throw an exception.");
        Assert.AreEqual(expected, writer.ToString(), StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a canceled token does not enumerate the records.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithCanceledToken_ShouldNotEnumerateRecords()
    {
        // Arrange.
        var enumerated = false;
        var records = TrackEnumeration(() => enumerated = true);
        await using var writer = new StringWriter();
        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<OperationCanceledException>(
            async () => await LdifSerializer.SerializeAsync(writer, records, source.Token),
            "Expected a canceled token to throw an exception.");
        Assert.IsFalse(enumerated, "Expected a canceled token to prevent the records from being enumerated.");
        Assert.IsEmpty(writer.ToString());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with change-add records that have no attributes writes them without any attrval-spec lines.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsync_WithChangeAddRecordsWithoutAttributes_ReturnsExpectedResults(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=Jane Doe,dc=domain,dc=com", "changetype: add", string.Empty, "dn: cn=John Doe,dc=domain,dc=com", "control: 1.2.840.113556.1.4.805 true", "changetype: add", string.Empty);
        LdifRecord[] records =
        [
            new LdifChangeAddRecord("cn=Jane Doe,dc=domain,dc=com", [], [], true),
            new LdifChangeAddRecord("cn=John Doe,dc=domain,dc=com", [new("1.2.840.113556.1.4.805", true)], [], true)
        ];
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsync(writer, records, new() { IncludeHeader = false, NewLineKind = newLineKind }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a change record followed by an attrval record throws an exception and does not write the attrval record.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsync_WithChangeRecordFollowedByAttrvalRecord_ShouldThrow(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=Jane Doe,dc=domain,dc=com", "changetype: delete", string.Empty);
        LdifRecord[] records =
        [
            new LdifChangeDeleteRecord("cn=Jane Doe,dc=domain,dc=com", []),
            new LdifAttrvalRecord("cn=John Doe,dc=domain,dc=com", [new("cn", [], "John Doe", false)])
        ];
        await using var writer = new StringWriter();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            async () => await LdifSerializer.SerializeAsync(writer, records, new() { IncludeHeader = false, NewLineKind = newLineKind }, TestContext.CancellationToken),
            "Expected an attrval record following a change record to throw an exception.");
        Assert.AreEqual(expected, writer.ToString(), StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with change records of different types writes all of them.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsync_WithChangeRecordsOfDifferentTypes_ReturnsExpectedResults(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=Jane Doe,dc=domain,dc=com", "changetype: add", "cn: Jane Doe", string.Empty, "dn: cn=John Doe,dc=domain,dc=com", "changetype: delete", string.Empty);
        LdifRecord[] records =
        [
            new LdifChangeAddRecord("cn=Jane Doe,dc=domain,dc=com", [], [new("cn", [], "Jane Doe", false)]),
            new LdifChangeDeleteRecord("cn=John Doe,dc=domain,dc=com", [])
        ];
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsync(writer, records, new() { IncludeHeader = false, NewLineKind = newLineKind }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with the default options writes the header before the first record.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsync_WithDefaultOptions_WritesHeaderBeforeFirstRecord(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "version: 1", string.Empty, "dn: cn=Jane Doe,dc=domain,dc=com", "changetype: delete", string.Empty);
        LdifRecord[] records = [new LdifChangeDeleteRecord("cn=Jane Doe,dc=domain,dc=com", [])];
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsync(writer, records, new() { NewLineKind = newLineKind }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with no records and a header writes nothing, not even the header.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsync_WithEmptyRecordsAndHeader_WritesNothing(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsync(writer, [], new() { IncludeHeader = true, NewLineKind = newLineKind }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.IsEmpty(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with no records and no header writes nothing.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithEmptyRecordsAndNoHeader_WritesNothing()
    {
        // Arrange.
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsync(writer, [], new() { IncludeHeader = false }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.IsEmpty(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with folding disabled writes a long line unfolded.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsync_WithFoldingDisabled_WritesLongLineUnfolded(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var distinguishedName = "cn=" + new string('a', 100);
        var expected = MergeLines(newLineKind, "dn: " + distinguishedName, "changetype: delete", string.Empty);
        LdifRecord[] records = [new LdifChangeDeleteRecord(distinguishedName, [])];
        var options = new LdifWriterOptions { FoldLines = false, IncludeHeader = false, NewLineKind = newLineKind };
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsync(writer, records, options, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a custom maximum line length folds at that length.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsync_WithMaximumLineLength_FoldsAtMaximumLength(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=" + new string('a', 13), " " + new string('a', 17), "changetype: delete", string.Empty);
        LdifRecord[] records = [new LdifChangeDeleteRecord("cn=" + new string('a', 30), [])];
        var options = new LdifWriterOptions { IncludeHeader = false, MaximumLineLength = 20, NewLineKind = newLineKind };
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsync(writer, records, options, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with multiple records separates the records with a single empty line.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsync_WithMultipleRecords_SeparatesRecordsWithSingleEmptyLine(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "version: 1", string.Empty, "dn: cn=Jane Doe,dc=domain,dc=com", "cn: Jane Doe", string.Empty, "dn: cn=John Doe,dc=domain,dc=com", "cn: John Doe", string.Empty, "dn: cn=Jack Doe,dc=domain,dc=com", "cn: Jack Doe", string.Empty);
        LdifRecord[] records =
        [
            new LdifAttrvalRecord("cn=Jane Doe,dc=domain,dc=com", [new("cn", [], "Jane Doe", false)]),
            new LdifAttrvalRecord("cn=John Doe,dc=domain,dc=com", [new("cn", [], "John Doe", false)]),
            new LdifAttrvalRecord("cn=Jack Doe,dc=domain,dc=com", [new("cn", [], "Jack Doe", false)])
        ];
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsync(writer, records, new() { NewLineKind = newLineKind }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with null options throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithNullOptions_ShouldThrow()
    {
        // Arrange.
        await using var writer = new StringWriter();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.SerializeAsync(writer, [new LdifChangeDeleteRecord("cn=Jane Doe,dc=domain,dc=com", [])], null!, TestContext.CancellationToken),
            "Expected null options to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, CancellationToken)"/>
    /// with a null record in the sequence throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithNullRecordInSequence_ShouldThrow()
    {
        // Arrange.
        LdifRecord[] records = [null!];
        await using var writer = new StringWriter();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.SerializeAsync(writer, records, TestContext.CancellationToken),
            "Expected a null record in the sequence to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with null records throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithNullRecords_ShouldThrow()
    {
        // Arrange.
        await using var writer = new StringWriter();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.SerializeAsync(writer, (IEnumerable<LdifRecord>)null!, TestContext.CancellationToken),
            "Expected null records to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, IEnumerable{LdifRecord}, LdifWriterOptions, CancellationToken)"/>
    /// with a null writer throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithNullWriter_ShouldThrow() =>
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.SerializeAsync(null!, [new LdifChangeDeleteRecord("cn=Jane Doe,dc=domain,dc=com", [])], TestContext.CancellationToken),
            "Expected a null writer to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with null options throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithSingleRecordAndNullOptions_ShouldThrow()
    {
        // Arrange.
        await using var writer = new StringWriter();
        var record = new LdifChangeDeleteRecord("cn=Jane Doe,dc=domain,dc=com", []);

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.SerializeAsync(writer, record, null!, TestContext.CancellationToken),
            "Expected null options to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, CancellationToken)"/>
    /// with a null record throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithSingleRecordButNull_ShouldThrow()
    {
        // Arrange.
        await using var writer = new StringWriter();

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.SerializeAsync(writer, (LdifRecord)null!, TestContext.CancellationToken),
            "Expected a null record to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a single record and no header writes only the record.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task SerializeAsync_WithSingleRecordWithoutHeader_WritesRecordOnly(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=Jane Doe,dc=domain,dc=com", "cn: Jane Doe", string.Empty);
        var record = new LdifAttrvalRecord("cn=Jane Doe,dc=domain,dc=com", [new("cn", [], "Jane Doe", false)]);
        await using var writer = new StringWriter();

        // Act.
        await LdifSerializer.SerializeAsync(writer, record, new() { IncludeHeader = false, NewLineKind = newLineKind }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Creates a sequence of a single record that reports when it is enumerated.
    /// </summary>
    /// <param name="onEnumerated">The action to invoke when the enumeration starts.</param>
    /// <returns>A sequence of a single record.</returns>
    private static IEnumerable<LdifRecord> TrackEnumeration(Action onEnumerated)
    {
        onEnumerated();

        yield return new LdifChangeDeleteRecord("cn=Jane Doe,dc=domain,dc=com", []);
    }
}