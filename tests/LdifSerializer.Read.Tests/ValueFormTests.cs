namespace LdifHelper.Tests;

/// <summary>
/// Represents tests for the URL and Base64 value forms in each kind of record read by
/// <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>.
/// </summary>
[TestClass]
public class ValueFormTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that deserializing an attrval record with a URL value and options returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttrvalRecordAndUrlValueAndOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            jpegPhoto;binary:< file:///tmp/photo.jpg


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifAttrvalRecord>(actual[0]);
        Assert.HasCount(1, record.Attributes);

        var a0 = record.Attributes[0];
        Assert.AreEqual("jpegPhoto", a0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, a0.Options);
        Assert.AreEqual("binary", a0.Options[0], StringComparer.Ordinal);
        Assert.IsTrue(a0.IsUrl);
        Assert.IsTrue(a0.TryGetString(out var value));
        Assert.AreEqual("file:///tmp/photo.jpg", value, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a change add record with a non-empty Base64 value and options returns the expected
    /// results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithChangeAddRecordAndBase64ValueAndOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            changetype: add
            jpegPhoto;binary:: AQID


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifChangeAddRecord>(actual[0]);
        Assert.HasCount(1, record.Attributes);

        var a0 = record.Attributes[0];
        Assert.AreEqual("jpegPhoto", a0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, a0.Options);
        Assert.AreEqual("binary", a0.Options[0], StringComparer.Ordinal);
        Assert.IsFalse(a0.IsUrl);
        Assert.IsTrue(a0.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual((byte[])[1, 2, 3], bytes);
    }

    /// <summary>
    /// Verifies that deserializing a change add record with a URL value returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithChangeAddRecordAndUrlValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            changetype: add
            jpegPhoto:< file:///tmp/photo.jpg


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifChangeAddRecord>(actual[0]);
        Assert.HasCount(1, record.Attributes);

        var a0 = record.Attributes[0];
        Assert.AreEqual("jpegPhoto", a0.Name, StringComparer.Ordinal);
        Assert.IsTrue(a0.IsUrl);
        Assert.IsTrue(a0.TryGetString(out var value));
        Assert.AreEqual("file:///tmp/photo.jpg", value, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a change delete record with a control that has a URL value returns the expected
    /// results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithControlAndUrlValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            control: 1.2.3.4 true:< file:///tmp/control.bin
            changetype: delete


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifChangeDeleteRecord>(actual[0]);
        Assert.HasCount(1, record.Controls);

        var c0 = record.Controls[0];
        Assert.AreEqual("1.2.3.4", c0.Oid, StringComparer.Ordinal);
        Assert.IsTrue(c0.IsCritical);
        Assert.IsTrue(c0.IsUrl);
        Assert.IsTrue(c0.TryGetString(out var value));
        Assert.AreEqual("file:///tmp/control.bin", value, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a distinguished name that starts with a less-than sign returns the text as the
    /// distinguished name because the distinguished name has no URL form.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInUrlForm_ReturnsTextAsDistinguishedName()
    {
        // Arrange.
        const string content =
            """
            dn:< file:///tmp/dn.txt
            cn: a


            """;

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifAttrvalRecord>(actual[0]);
        Assert.AreEqual("< file:///tmp/dn.txt", record.DistinguishedName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a change modify record with a mod-spec value in each value form returns the expected
    /// results.
    /// </summary>
    /// <param name="modSpecType">The mod-spec type keyword under test.</param>
    /// <param name="expectedType">The expected type of the change.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("add", typeof(LdifModSpecAddEntry))]
    [DataRow("delete", typeof(LdifModSpecDeleteEntry))]
    [DataRow("replace", typeof(LdifModSpecReplaceEntry))]
    public async Task DeserializeAsyncEnumerable_WithModSpecAndBase64ValueAndUrlValue_ReturnsExpectedResults(string modSpecType, Type expectedType)
    {
        // Arrange.
        var content = string.Join(
            '\n',
            "dn: cn=a",
            "changetype: modify",
            modSpecType + ": jpegPhoto;binary",
            "jpegPhoto;binary:: AQID",
            "jpegPhoto;binary:< file:///tmp/photo.jpg",
            "-",
            string.Empty,
            string.Empty);

        // Act.
        var actual = await DeserializeAsync(content);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifChangeModifyRecord>(actual[0]);
        Assert.HasCount(1, record.Changes);

        var m0 = record.Changes[0];
        Assert.IsInstanceOfType(m0, expectedType);
        Assert.AreEqual("jpegPhoto", m0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0.Options);
        Assert.AreEqual("binary", m0.Options[0], StringComparer.Ordinal);
        Assert.HasCount(2, m0.Attributes);

        var m0A0 = m0.Attributes[0];
        Assert.IsFalse(m0A0.IsUrl);
        Assert.IsTrue(m0A0.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual((byte[])[1, 2, 3], bytes);

        var m0A1 = m0.Attributes[1];
        Assert.IsTrue(m0A1.IsUrl);
        Assert.IsTrue(m0A1.TryGetString(out var value));
        Assert.AreEqual("file:///tmp/photo.jpg", value, StringComparer.Ordinal);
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