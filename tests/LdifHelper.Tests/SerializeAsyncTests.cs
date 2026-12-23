namespace LdifHelper;

using System.Text;

using static Common.Utilities.LdifSerializerHelpers;
using static Common.Utilities.StringHelpers;

/// <summary>
/// Represents tests for the <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/> method.
/// </summary>
[TestClass]
public class SerializeAsyncTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/> with attribute options returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithAttributeOptions_ReturnsExpectedResults()
    {
        // Arrange.
        var expected = MergeLines(NewLineKind.Unix, "dn: cn=Jane Doe", "description;lang-en;x-note: Engineer", string.Empty);
        var record = new AttrvalRecord("cn=Jane Doe", [new("description", ["lang-en", "x-note"], "Engineer", false)]);

        // Act.
        var actual = await SerializeRecordAsync(record, NewLineKind.Unix, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with an attribute value containing a lone surrogate throws an exception.
    /// </summary>
    /// <param name="prefix">The text preceding the surrogate.</param>
    /// <param name="surrogate">The lone surrogate code unit, which cannot be stored in an attribute argument as a string.</param>
    /// <param name="suffix">The text following the surrogate.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("a", 0xD800, "b")]
    [DataRow("a", 0xDC00, "b")]
    [DataRow("a", 0xD800, "")]
    public async Task SerializeAsync_WithAttributeValueContainingLoneSurrogate_ShouldThrow(string prefix, int surrogate, string suffix)
    {
        // Arrange.
        var value = $"{prefix}{(char)surrogate}{suffix}";
        var record = new AttrvalRecord("cn=Jane Doe", [new("description", [], value, false)]);

        // Act, Assert.
        var e = await Assert.ThrowsExactlyAsync<ArgumentException>(
            async () => await SerializeRecordAsync(record, NewLineKind.Windows, TestContext.CancellationToken),
            "Expected an attribute value containing a lone surrogate to throw an exception.");
        Assert.IsInstanceOfType<EncoderFallbackException>(e.InnerException);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with an attribute value in URL form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithAttributeValueInUrlForm_ReturnsExpectedResults()
    {
        // Arrange.
        var expected = MergeLines(NewLineKind.Unix, "dn: cn=Jane Doe", "jpegPhoto:< file:///tmp/photo.jpg", string.Empty);
        var record = new AttrvalRecord("cn=Jane Doe", [new("jpegPhoto", [], "file:///tmp/photo.jpg", true)]);

        // Act.
        var actual = await SerializeRecordAsync(record, NewLineKind.Unix, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a binary attribute value returns the Base64-encoded value.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithAttributeValueThatIsBinary_ReturnsBase64EncodedValue()
    {
        // Arrange.
        var expected = MergeLines(NewLineKind.Unix, "dn: cn=Jane Doe", "description:: RW5naW5lZXI=", string.Empty);
        var record = new AttrvalRecord("cn=Jane Doe", [new("description", [], [.. "Engineer"u8])]);

        // Act.
        var actual = await SerializeRecordAsync(record, NewLineKind.Unix, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a binary attribute value larger than the stack buffer returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithAttributeValueThatIsBinaryAndLargerThanStackBuffer_ReturnsExpectedResults()
    {
        // Arrange.
        var source = new byte[1000];

        for (var i = 0; i < source.Length; i++)
        {
            source[i] = (byte)i;
        }

        var line = $"jpegPhoto:: {Convert.ToBase64String(source)}";
        List<string> lines = ["dn: cn=Jane Doe", line[..76]];

        for (var i = 76; i < line.Length; i += 75)
        {
            lines.Add($" {line[i..Math.Min(i + 75, line.Length)]}");
        }

        lines.Add(string.Empty);

        var expected = MergeLines(NewLineKind.Unix, [.. lines]);
        var record = new AttrvalRecord("cn=Jane Doe", [new("jpegPhoto", [], source)]);

        // Act.
        var actual = await SerializeRecordAsync(record, NewLineKind.Unix, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with an empty binary attribute value returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithAttributeValueThatIsBinaryButEmpty_ReturnsExpectedResults()
    {
        // Arrange.
        var expected = MergeLines(NewLineKind.Unix, "dn: cn=Jane Doe", "jpegPhoto::", string.Empty);
        var record = new AttrvalRecord("cn=Jane Doe", [new("jpegPhoto", [], [])]);

        // Act.
        var actual = await SerializeRecordAsync(record, NewLineKind.Unix, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with an attribute value that is not safe returns the Base64-encoded value.
    /// </summary>
    /// <param name="value">The attribute value under test.</param>
    /// <param name="expectedBase64">The expected Base64-encoded value.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("Jos\u00e9", "Sm9zw6k=")]
    [DataRow("\ud83d\ude00", "8J+YgA==")]
    [DataRow(" leading space", "IGxlYWRpbmcgc3BhY2U=")]
    [DataRow("trailing space ", "dHJhaWxpbmcgc3BhY2Ug")]
    [DataRow(":leading colon", "OmxlYWRpbmcgY29sb24=")]
    [DataRow("<leading less-than", "PGxlYWRpbmcgbGVzcy10aGFu")]
    [DataRow("line one\nline two", "bGluZSBvbmUKbGluZSB0d28=")]
    public async Task SerializeAsync_WithAttributeValueThatIsNotSafe_ReturnsBase64EncodedValue(string value, string expectedBase64)
    {
        // Arrange.
        var expected = MergeLines(NewLineKind.Unix, "dn: cn=Jane Doe", $"description:: {expectedBase64}", string.Empty);
        var record = new AttrvalRecord("cn=Jane Doe", [new("description", [], value, false)]);

        // Act.
        var actual = await SerializeRecordAsync(record, NewLineKind.Unix, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a change add record and a control returns the expected results.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(NewLineKind.Windows)]
    [DataRow(NewLineKind.Unix)]
    public async Task SerializeAsync_WithChangeAddRecordAndControl_ReturnsExpectedResults(NewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(
            newLineKind,
            "dn: cn=Jane Doe",
            "control: 1.2.3.4 true:: AQID",
            "changetype: add",
            "objectClass: top",
            "cn;lang-en: Jane",
            string.Empty);

        var record = new ChangeAddRecord(
            "cn=Jane Doe",
            [new("1.2.3.4", true, [1, 2, 3])],
            [new("objectClass", [], "top", false), new("cn", ["lang-en"], "Jane", false)]);

        // Act.
        var actual = await SerializeRecordAsync(record, newLineKind, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a change delete record and controls returns the expected results.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(NewLineKind.Windows)]
    [DataRow(NewLineKind.Unix)]
    public async Task SerializeAsync_WithChangeDeleteRecordAndControls_ReturnsExpectedResults(NewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(
            newLineKind,
            "dn: cn=Jane Doe",
            "control: 1.2.3.4",
            "control: 1.2.3.5 false",
            "control: 1.2.3.6: value",
            "control: 1.2.3.7:< file:///tmp/value",
            "control: 1.2.3.8 true:",
            "changetype: delete",
            string.Empty);

        var record = new ChangeDeleteRecord(
            "cn=Jane Doe",
            [
                new("1.2.3.4", null),
                new("1.2.3.5", false),
                new("1.2.3.6", null, "value", false),
                new("1.2.3.7", null, "file:///tmp/value", true),
                new("1.2.3.8", true, string.Empty, false)
            ]);

        // Act.
        var actual = await SerializeRecordAsync(record, newLineKind, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a change delete record and a control value that is binary but empty returns the expected results.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(NewLineKind.Windows)]
    [DataRow(NewLineKind.Unix)]
    public async Task SerializeAsync_WithChangeDeleteRecordAndControlValueThatIsBinaryButEmpty_ReturnsExpectedResults(NewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=Jane Doe", "control: 1.2.3.8 true::", "changetype: delete", string.Empty);
        var record = new ChangeDeleteRecord("cn=Jane Doe", [new("1.2.3.8", true, [])]);

        // Act.
        var actual = await SerializeRecordAsync(record, newLineKind, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a change moddn record and a new superior returns the expected results.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(NewLineKind.Windows)]
    [DataRow(NewLineKind.Unix)]
    public async Task SerializeAsync_WithChangeModDnRecordAndNewSuperior_ReturnsExpectedResults(NewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(
            newLineKind,
            "dn: cn=Jane Doe,ou=Sales",
            "changetype: moddn",
            "newrdn: cn=Jane Smith",
            "deleteoldrdn: 1",
            "newsuperior: ou=Marketing",
            string.Empty);

        var record = new ChangeModDnRecord("cn=Jane Doe,ou=Sales", [], "cn=Jane Smith", true, "ou=Marketing");

        // Act.
        var actual = await SerializeRecordAsync(record, newLineKind, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a change moddn record and an empty new superior returns the expected results.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(NewLineKind.Windows)]
    [DataRow(NewLineKind.Unix)]
    public async Task SerializeAsync_WithChangeModDnRecordAndNewSuperiorButEmpty_ReturnsExpectedResults(NewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(
            newLineKind,
            "dn: cn=Jane Doe,ou=Sales",
            "changetype: moddn",
            "newrdn: cn=Jane Smith",
            "deleteoldrdn: 1",
            "newsuperior:",
            string.Empty);

        var record = new ChangeModDnRecord("cn=Jane Doe,ou=Sales", [], "cn=Jane Smith", true, string.Empty);

        // Act.
        var actual = await SerializeRecordAsync(record, newLineKind, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with change moddn record without a new superior and unsafe new RDN returns the expected results.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(NewLineKind.Windows)]
    [DataRow(NewLineKind.Unix)]
    public async Task SerializeAsync_WithChangeModDnRecordWithoutNewSuperiorAndUnsafeNewRdn_ReturnsExpectedResults(NewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(
            newLineKind,
            "dn: cn=Jane Doe",
            "changetype: moddn",
            "newrdn:: Y249Sm9zw6k=",
            "deleteoldrdn: 0",
            string.Empty);

        var record = new ChangeModDnRecord("cn=Jane Doe", [], "cn=Jos\u00e9", false, null);

        // Act.
        var actual = await SerializeRecordAsync(record, newLineKind, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a change modify record returns the expected results.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(NewLineKind.Windows)]
    [DataRow(NewLineKind.Unix)]
    public async Task SerializeAsync_WithChangeModifyRecord_ReturnsExpectedResults(NewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(
            newLineKind,
            "dn: cn=Jane Doe",
            "changetype: modify",
            "add: description;lang-en",
            "description;lang-en: Engineer",
            "-",
            "delete: telephoneNumber",
            "-",
            "replace: mail",
            "mail: jane@example.com",
            "mail: jane.doe@example.com",
            "-",
            string.Empty);

        var record = new ChangeModifyRecord(
            "cn=Jane Doe",
            [],
            [
                new ModSpecAddEntry("description", ["lang-en"], [new("description", ["lang-en"], "Engineer", false)]),
                new ModSpecDeleteEntry("telephoneNumber", [], []),
                new ModSpecReplaceEntry("mail", [], [new("mail", [], "jane@example.com", false), new("mail", [], "jane.doe@example.com", false)])
            ]);

        // Act.
        var actual = await SerializeRecordAsync(record, newLineKind, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a change modify record that has no mod specs returns the expected results.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(NewLineKind.Windows)]
    [DataRow(NewLineKind.Unix)]
    public async Task SerializeAsync_WithChangeModifyRecordWithoutModSpecs_ReturnsExpectedResults(NewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=Jane Doe", "changetype: modify", string.Empty);
        var record = new ChangeModifyRecord("cn=Jane Doe", [], []);

        // Act.
        var actual = await SerializeRecordAsync(record, newLineKind, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with an invalid control URL value throws an exception.
    /// </summary>
    /// <param name="value">The URL value under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("")]
    [DataRow("file:///tmp/a\rb")]
    [DataRow("file:///tmp/a\nb")]
    [DataRow("file:///tmp/a\0b")]
    [DataRow(" file:///tmp/a")]
    [DataRow("file:///tmp/a ")]
    public async Task SerializeAsync_WithControlUrlValueButInvalid_ShouldThrow(string value)
    {
        // Arrange.
        var record = new ChangeDeleteRecord("cn=Jane Doe", [new("1.2.3.4", null, value, true)]);

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<ArgumentException>(
            async () => await SerializeRecordAsync(record, NewLineKind.Windows, TestContext.CancellationToken),
            "Expected an invalid control URL value to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a DN containing a lone surrogate throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithDnContainingLoneSurrogate_ShouldThrow()
    {
        // Arrange.
        var record = new AttrvalRecord("cn=\uD800", [new("description", [], "value", false)]);

        // Act, Assert.
        var e = await Assert.ThrowsExactlyAsync<ArgumentException>(
            async () => await SerializeRecordAsync(record, NewLineKind.Windows, TestContext.CancellationToken),
            "Expected a DN containing a lone surrogate to throw an exception.");

        Assert.IsInstanceOfType<EncoderFallbackException>(e.InnerException);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with an empty attribute value returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithEmptyAttributeValue_ReturnsExpectedResults()
    {
        // Arrange.
        var expected = MergeLines(NewLineKind.Unix, "dn: cn=Jane Doe", "description:", string.Empty);
        var record = new AttrvalRecord("cn=Jane Doe", [new("description", [], string.Empty, false)]);

        // Act.
        var actual = await SerializeRecordAsync(record, NewLineKind.Unix, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that serializing and then deserializing a record with empty binary and empty text values returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithEmptyBinaryAndEmptyTextValues_ReturnsExpectedResults()
    {
        // Arrange.
        var record = new ChangeAddRecord(
            "cn=Jane Doe",
            [new("1.2.3.4", true, [])],
            [new("jpegPhoto", [], []), new("description", [], string.Empty, false)]);

        var content = await SerializeRecordAsync(record, NewLineKind.Windows, TestContext.CancellationToken);
        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsync(reader, TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);

        Assert.HasCount(1, r0.Controls);

        var c0 = r0.Controls[0];

        Assert.IsTrue(c0.TryGetBytes(out var c0Bytes));
        Assert.IsTrue(c0Bytes.IsEmpty);
        Assert.IsFalse(c0.TryGetString(out _));
        Assert.HasCount(2, r0.Attributes);

        var a0 = r0.Attributes[0];

        Assert.IsTrue(a0.TryGetBytes(out var a0Bytes));
        Assert.IsTrue(a0Bytes.IsEmpty);
        Assert.IsFalse(a0.TryGetString(out _));

        var a1 = r0.Attributes[1];

        Assert.IsTrue(a1.TryGetString(out var a1Text));
        Assert.AreEqual(string.Empty, a1Text, StringComparer.Ordinal);
        Assert.IsFalse(a1.TryGetBytes(out _));

        Assert.AreEqual(record, r0);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/> with an empty DN returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithEmptyDn_ReturnsExpectedResults()
    {
        // Arrange.
        var expected = MergeLines(NewLineKind.Unix, "dn:", "objectClass: top", string.Empty);
        var record = new AttrvalRecord(string.Empty, [new("objectClass", [], "top", false)]);

        // Act.
        var actual = await SerializeRecordAsync(record, NewLineKind.Unix, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/> with a long attribute value returns folded lines.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(NewLineKind.Windows)]
    [DataRow(NewLineKind.Unix)]
    public async Task SerializeAsync_WithLongAttributeValue_ReturnsFoldedLines(NewLineKind newLineKind)
    {
        // Arrange.
        var value = new string('a', 100);
        var expected = MergeLines(newLineKind, "dn: cn=Jane Doe", $"description: {new string('a', 63)}", $" {new string('a', 37)}", string.Empty);
        var record = new AttrvalRecord("cn=Jane Doe", [new("description", [], value, false)]);

        // Act.
        var actual = await SerializeRecordAsync(record, newLineKind, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a new RDN containing a lone surrogate throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithNewRdnContainingLoneSurrogate_ShouldThrow()
    {
        // Arrange.
        var record = new ChangeModDnRecord("cn=Jane Doe", [], "cn=\uD800", false, null);

        // Act, Assert.
        var e = await Assert.ThrowsExactlyAsync<ArgumentException>(
            async () => await SerializeRecordAsync(record, NewLineKind.Windows, TestContext.CancellationToken),
            "Expected a new RDN containing a lone surrogate to throw an exception.");

        Assert.IsInstanceOfType<EncoderFallbackException>(e.InnerException);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/> with non-ASCII DN returns the Base64-encoded DN.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithNonAsciiDn_ReturnsBase64EncodedDn()
    {
        // Arrange.
        var expected = MergeLines(NewLineKind.Unix, "dn:: Y249Sm9zw6k=", "objectClass: top", string.Empty);
        var record = new AttrvalRecord("cn=Jos\u00e9", [new("objectClass", [], "top", false)]);

        // Act.
        var actual = await SerializeRecordAsync(record, NewLineKind.Unix, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a URL value containing non-ASCII characters returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithUrlValueContainingNonAsciiCharacters_ReturnsExpectedResults()
    {
        // Arrange.
        var expected = MergeLines(NewLineKind.Unix, "dn: cn=Jane Doe", "jpegPhoto:< file:///C:/Users/Jos\u00e9/photo.jpg", string.Empty);
        var record = new AttrvalRecord("cn=Jane Doe", [new("jpegPhoto", [], "file:///C:/Users/Jos\u00e9/photo.jpg", true)]);

        // Act.
        var actual = await SerializeRecordAsync(record, NewLineKind.Unix, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a URL value that is empty or unsafe throws an exception.
    /// </summary>
    /// <param name="value">The attribute value under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("")]
    [DataRow("file:///tmp/a\rb")]
    [DataRow("file:///tmp/a\nb")]
    [DataRow("file:///tmp/a\0b")]
    [DataRow(" file:///tmp/a")]
    [DataRow("file:///tmp/a ")]
    public async Task SerializeAsync_WithUrlValueThatIsUnsafe_ShouldThrow(string value)
    {
        // Arrange.
        var record = new AttrvalRecord("cn=Jane Doe", [new("jpegPhoto", [], value, true)]);

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<ArgumentException>(
            async () => await SerializeRecordAsync(record, NewLineKind.Windows, TestContext.CancellationToken),
            "Expected a URL value that cannot be written safely to throw an exception.");
    }
}