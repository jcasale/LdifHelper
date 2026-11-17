namespace LdifHelper.Tests;

/// <summary>
/// Represents tests for folded lines in each field of each kind of record read by
/// <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>.
/// </summary>
[TestClass]
public class FoldedLineTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that deserializing a folded attribute value in Base64 form returns the decoded value.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithFoldedBase64Value_ReturnsDecodedValue()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            jpegPhoto:: AQ
             ID


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifAttrvalRecord>(actual[0]);
        Assert.IsTrue(record.Attributes[0].TryGetBytes(out var bytes));
        Assert.AreSequenceEqual((byte[])[1, 2, 3], bytes);
    }

    /// <summary>
    /// Verifies that deserializing a folded changetype line returns the record of the unfolded change type.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithFoldedChangetype_ReturnsRecordOfUnfoldedChangeType()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            changetype: del
             ete


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);
        Assert.IsInstanceOfType<LdifChangeDeleteRecord>(actual[0]);
    }

    /// <summary>
    /// Verifies that deserializing a folded control line returns the unfolded control.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithFoldedControl_ReturnsUnfoldedControl()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            control: 1.2.840.113556
             .1.4.805 true: some
              value
            changetype: delete


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifChangeDeleteRecord>(actual[0]);
        Assert.HasCount(1, record.Controls);

        var c0 = record.Controls[0];
        Assert.AreEqual("1.2.840.113556.1.4.805", c0.Oid, StringComparer.Ordinal);
        Assert.IsTrue(c0.IsCritical);
        Assert.IsTrue(c0.TryGetString(out var value));
        Assert.AreEqual("some value", value, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a folded distinguished name in each form returns the unfolded distinguished name.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("dn: cn=Jane\n  Doe,dc=example,dc=com\ncn: a\n\n")]
    [DataRow("dn: cn=Jane \n Doe,dc=example,dc=com\ncn: a\n\n")]
    [DataRow("dn: cn=Jane Doe,\n dc=example,\n dc=com\ncn: a\n\n")]
    public async Task DeserializeAsyncEnumerable_WithFoldedDn_ReturnsUnfoldedDn(string content)
    {
        // Arrange, Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifAttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", record.DistinguishedName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a folded Base64 distinguished name returns the decoded distinguished name.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithFoldedDnInBase64Form_ReturnsDecodedDn()
    {
        // Arrange.
        const string content =
            """
            dn:: Y249SmFuZSBEb2Us
             b3U9VXNlcnM=
            cn: a


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifAttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Users", record.DistinguishedName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a change modify record with a folded mod-spec type line returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithFoldedModSpecLine_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            changetype: modify
            add: tele
             phoneNumber
            telephoneNumber: 1
            -


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifChangeModifyRecord>(actual[0]);
        Assert.HasCount(1, record.Changes);
        Assert.AreEqual("telephoneNumber", record.Changes[0].Name, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing folded newrdn and newsuperior lines returns the unfolded values.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithFoldedNewRdnAndNewSuperior_ReturnsUnfoldedValues()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            changetype: moddn
            newrdn: cn=Jane
              Doe
            deleteoldrdn: 1
            newsuperior: ou=Peo
             ple,dc=example


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe", record.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(record.DeleteOldRdn);
        Assert.AreEqual("ou=People,dc=example", record.NewSuperior, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a long chain of continuation lines returns the unfolded value.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithLongChainOfContinuationLines_ReturnsUnfoldedValue()
    {
        // Arrange.
        List<string> lines = ["dn: cn=a", "description: 0"];

        for (var i = 1; i < 200; i++)
        {
            lines.Add(" " + i.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        lines.Add(string.Empty);
        lines.Add(string.Empty);
        var expected = string.Concat(Enumerable.Range(0, 200).Select(static i => i.ToString(System.Globalization.CultureInfo.InvariantCulture)));

        // Act.
        var actual = await DeserializeAsync(string.Join('\n', lines));

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifAttrvalRecord>(actual[0]);
        Assert.IsTrue(record.Attributes[0].TryGetString(out var value));
        Assert.AreEqual(expected, value, StringComparer.Ordinal);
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