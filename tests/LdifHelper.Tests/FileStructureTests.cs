namespace LdifHelper;

/// <summary>
/// Represents tests for the structure of an LDIF file read by
/// <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>: line endings, the version line,
/// blank lines, the root DSE and mixed record kinds.
/// </summary>
[TestClass]
public class FileStructureTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that deserializing content with an attrval record followed by a record with a changetype line returns
    /// attrval records because the changetype line is read as an attribute.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttrvalRecordFollowedByChangetypeLine_ReturnsAttrvalRecords()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            cn: a

            dn: cn=b
            changetype: delete


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(2, actual);

        var r1 = Assert.IsInstanceOfType<AttrvalRecord>(actual[1]);
        Assert.AreEqual("changetype", r1.Attributes[0].Name, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing content with blank lines before the first record and between records returns the records for each kind of record.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <param name="expectedCount">The expected number of records.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("\n\ndn: cn=a\ncn: a\n\n", 1)]
    [DataRow("\n\ndn: cn=a\nchangetype: delete\n\n", 1)]
    [DataRow("dn: cn=a\ncn: a\n\n\n\ndn: cn=b\ncn: b\n\n", 2)]
    [DataRow("dn: cn=a\nchangetype: delete\n\n\n\ndn: cn=b\nchangetype: delete\n\n", 2)]
    [DataRow("dn: cn=a\nchangetype: add\ncn: a\n\n\n\ndn: cn=b\nchangetype: add\ncn: b\n\n", 2)]
    [DataRow("dn: cn=a\nchangetype: modify\nadd: cn\ncn: a\n-\n\n\n\ndn: cn=b\nchangetype: delete\n\n", 2)]
    [DataRow("dn: cn=a\nchangetype: moddn\nnewrdn: cn=b\ndeleteoldrdn: 1\n\n\n\ndn: cn=c\nchangetype: delete\n\n", 2)]
    public async Task DeserializeAsyncEnumerable_WithBlankLinesBetweenRecords_ReturnsExpectedResults(string content, int expectedCount)
    {
        // Arrange, Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(expectedCount, actual);
    }

    /// <summary>
    /// Verifies that deserializing content with a change record followed by an attrval record throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithChangeRecordFollowedByAttrvalRecord_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            changetype: delete

            dn: cn=b
            cn: b


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an attrval record after a change record to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: A change record requires a changetype line after the dn or control lines.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing content with each kind of line ending returns the same records.
    /// </summary>
    /// <param name="newLine">The line terminator used for every line of the content.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [DataRow("\r")]
    public async Task DeserializeAsyncEnumerable_WithEachLineEnding_ReturnsExpectedResults(string newLine)
    {
        // Arrange.
        var content = string.Join(newLine, "version: 1", "dn: cn=a", "cn: a", "description: abc", " def", string.Empty, "dn: cn=b", "cn: b", string.Empty, string.Empty);

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=a", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, r0.Attributes);
        Assert.IsTrue(r0.Attributes[1].TryGetString(out var value));
        Assert.AreEqual("abcdef", value, StringComparer.Ordinal);

        var r1 = Assert.IsInstanceOfType<AttrvalRecord>(actual[1]);
        Assert.AreEqual("cn=b", r1.DistinguishedName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing content that mixes line endings returns the same records.
    /// </summary>
    /// <remarks>
    /// The RFC does not allow CR newlines, but the text reader accepts them.
    /// </remarks>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMixedLineEndings_ReturnsExpectedResults()
    {
        // Arrange.
        const string content = "dn: cn=a\r\n"
            + "cn: a\n"
            + "description: abc\r"
            + " def\n"
            + "\r\n"
            + "dn: cn=b\r"
            + "cn: b\r\n"
            + "\n";

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.HasCount(2, r0.Attributes);
        Assert.IsTrue(r0.Attributes[1].TryGetString(out var value));
        Assert.AreEqual("abcdef", value, StringComparer.Ordinal);

        var r1 = Assert.IsInstanceOfType<AttrvalRecord>(actual[1]);
        Assert.AreEqual("cn=b", r1.DistinguishedName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing content with a repeated version line throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithRepeatedVersionLine_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            version: 1
            dn: cn=a
            cn: a


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a repeated version line to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: Invalid dn-spec. The line must start with \"dn:\".", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a change record whose distinguished name is empty returns a record for the root DSE.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <param name="expectedType">The expected type of the record.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("dn:\nchangetype: delete\n\n", typeof(ChangeDeleteRecord))]
    [DataRow("dn:\nchangetype: add\ncn: a\n\n", typeof(ChangeAddRecord))]
    [DataRow("dn:\nchangetype: modify\nadd: cn\ncn: a\n-\n\n", typeof(ChangeModifyRecord))]
    [DataRow("dn:\nchangetype: moddn\nnewrdn: cn=b\ndeleteoldrdn: 1\n\n", typeof(ChangeModDnRecord))]
    [DataRow("dn:\ncn: a\n\n", typeof(AttrvalRecord))]
    public async Task DeserializeAsyncEnumerable_WithRootDse_ReturnsRecordWithEmptyDn(string content, Type expectedType)
    {
        // Arrange, Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);
        Assert.IsInstanceOfType(actual[0], expectedType);
        Assert.AreEqual(string.Empty, actual[0].DistinguishedName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing content with a version line after the first record throws an exception.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("dn: cn=a\ncn: a\n\nversion: 1\n\ndn: cn=b\ncn: b\n\n")]
    [DataRow("dn: cn=a\ncn: a\n\nversion: 1\ndn: cn=b\ncn: b\n\n")]
    public async Task DeserializeAsyncEnumerable_WithVersionLineAfterFirstRecord_ShouldThrow(string content)
    {
        // Arrange.
        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a version line after the first record to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: An attrval record contains an invalid dn-spec. The line must start with \"dn:\".", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing content with a version line that differs only in case or fill returns the record.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("Version: 1\ndn: cn=a\ncn: a\n\n")]
    [DataRow("VERSION:1\ndn: cn=a\ncn: a\n\n")]
    [DataRow("version:1\ndn: cn=a\ncn: a\n\n")]
    [DataRow("version:   1\ndn: cn=a\ncn: a\n\n")]
    public async Task DeserializeAsyncEnumerable_WithVersionLineInOtherCaseOrFill_ReturnsRecord(string content)
    {
        // Arrange, Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);
        Assert.AreEqual("cn=a", actual[0].DistinguishedName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing content with a version line inside a record returns the line as an attribute.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithVersionLineInsideRecord_ReturnsLineAsAttribute()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            version: 1
            cn: a


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.HasCount(2, record.Attributes);
        Assert.AreEqual("version", record.Attributes[0].Name, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing content that holds only a version line returns no records.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("version: 1")]
    [DataRow("version: 1\n")]
    [DataRow("version: 1\n\n")]
    public async Task DeserializeAsyncEnumerable_WithVersionOnly_ReturnsNoRecords(string content)
    {
        // Arrange, Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.IsEmpty(actual);
    }

    /// <summary>
    /// Verifies that deserializing content with a version line that is not exactly the number one throws an exception.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("version: 2\ndn: cn=a\ncn: a\n\n")]
    [DataRow("version: 01\ndn: cn=a\ncn: a\n\n")]
    [DataRow("version: 1 \ndn: cn=a\ncn: a\n\n")]
    public async Task DeserializeAsyncEnumerable_WithVersionOtherThanOne_ShouldThrow(string content)
    {
        // Arrange.
        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a version other than one to throw an exception.");

        // Assert.
        Assert.AreEqual(1, actual.StartLineNumber);
        Assert.AreEqual(1, actual.EndLineNumber);
        Assert.AreEqual("Line 1: The version-number value must be \"1\".", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Deserializes the specified content.
    /// </summary>
    /// <param name="content">The LDIF content to deserialize.</param>
    /// <returns>
    /// A <see cref="Task{TResult}"/> representing the asynchronous operation.
    /// The result contains the records read from the content.
    /// </returns>
    private async Task<List<LdifRecord>> DeserializeAsync(string content)
    {
        using var reader = new StringReader(content);

        return await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);
    }
}