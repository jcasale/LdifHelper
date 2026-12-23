namespace LdifHelper;

/// <summary>
/// Represents tests for how <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
/// writes combinations of record kinds, controls and mod-spec values.
/// </summary>
[TestClass]
public class SerializeAsyncRecordKindTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that serializing a change add record with several controls writes the controls in order.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithChangeAddRecordAndMultipleControls_WritesControlsInOrder()
    {
        // Arrange.
        var expected = Lines("dn: cn=a", "control: 1.2.3 true", "control: 1.2.4 false: value", "control: 1.2.5", "changetype: add", "cn: a");
        var record = new ChangeAddRecord("cn=a", [new("1.2.3", true), new("1.2.4", false, "value", false), new("1.2.5", null)], [new("cn", [], "a", false)]);

        // Act.
        var actual = await SerializeAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that serializing a change moddn record that keeps the old RDN and has a new superior returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithChangeModDnRecordAndDeleteOldRdnOfFalseAndNewSuperior_ReturnsExpectedResults()
    {
        // Arrange.
        var expected = Lines("dn: cn=a,ou=old", "changetype: moddn", "newrdn: cn=b", "deleteoldrdn: 0", "newsuperior: ou=new");
        var record = new ChangeModDnRecord("cn=a,ou=old", [], "cn=b", false, "ou=new");

        // Act.
        var actual = await SerializeAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that serializing a change modify record with several controls writes the controls in order.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithChangeModifyRecordAndMultipleControls_WritesControlsInOrder()
    {
        // Arrange.
        var expected = Lines("dn: cn=a", "control: 1.2.3 true", "control: 1.2.4", "changetype: modify", "delete: mail", "-");
        var record = new ChangeModifyRecord("cn=a", [new("1.2.3", true), new("1.2.4", null)], [new ModSpecDeleteEntry("mail", [], [])]);

        // Act.
        var actual = await SerializeAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that serializing a control with a binary value on each kind of record that can hold controls writes the value Base64-encoded.
    /// </summary>
    /// <param name="recordKind">The kind of record under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("add")]
    [DataRow("delete")]
    [DataRow("modify")]
    [DataRow("moddn")]
    public async Task SerializeAsync_WithControlBinaryValueOnEachChangeRecordKind_WritesBase64EncodedValue(string recordKind)
    {
        // Arrange.
        LdapControl[] controls = [new("1.2.3", null, [1, 2, 3])];
        LdifRecord record = recordKind switch
        {
            "add" => new ChangeAddRecord("cn=a", controls, [new("cn", [], "a", false)]),
            "delete" => new ChangeDeleteRecord("cn=a", controls),
            "modify" => new ChangeModifyRecord("cn=a", controls, []),
            _ => new ChangeModDnRecord("cn=a", controls, "cn=b", true, null)
        };

        // Act.
        var actual = await SerializeAsync(record);

        // Assert.
        Assert.StartsWith("dn: cn=a\ncontrol: 1.2.3:: AQID\nchangetype: ", actual, StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies that serializing a control with a text value that is not safe writes the value Base64-encoded.
    /// </summary>
    /// <param name="value">The control value under test.</param>
    /// <param name="expectedBase64">The expected Base64 text.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(" leading", "IGxlYWRpbmc=")]
    [DataRow("trailing ", "dHJhaWxpbmcg")]
    [DataRow(":colon", "OmNvbG9u")]
    [DataRow("<less", "PGxlc3M=")]
    [DataRow("café", "Y2Fmw6k=")]
    [DataRow("a\nb", "YQpi")]
    public async Task SerializeAsync_WithControlTextValueThatIsNotSafe_WritesBase64EncodedValue(string value, string expectedBase64)
    {
        // Arrange.
        var expected = Lines("dn: cn=a", $"control: 1.2.3 true:: {expectedBase64}", "changetype: delete");
        var record = new ChangeDeleteRecord("cn=a", [new("1.2.3", true, value, false)]);

        // Act.
        var actual = await SerializeAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that serializing a mod-spec with attributes that have different options writes each attribute with its options.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithModSpecAndAttributesWithDifferentOptions_WritesEachAttributeWithItsOptions()
    {
        // Arrange.
        var expected = Lines("dn: cn=a", "changetype: modify", "add: givenName", "givenName;lang-en: Sonia", "givenName;lang-en-in: Soniya", "-");
        var record = new ChangeModifyRecord("cn=a", [], [new ModSpecAddEntry("givenName", [], [new("givenName", ["lang-en"], "Sonia", false), new("givenName", ["lang-en-in"], "Soniya", false)])]);

        // Act.
        var actual = await SerializeAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that serializing a mod-spec with a long value folds the value and keeps the separator on its own line.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithModSpecAndLongValue_FoldsValueAndKeepsSeparatorOnItsOwnLine()
    {
        // Arrange.
        var expected = string.Join(
            '\n',
            "dn: cn=a",
            "changetype: modify",
            "add: description",
            $"description: {new string('x', 7)}",
            $" {new string('x', 19)}",
            $" {new string('x', 4)}",
            "-",
            string.Empty,
            string.Empty);
        var record = new ChangeModifyRecord("cn=a", [], [new ModSpecAddEntry("description", [], [new("description", [], new('x', 30), false)])]);

        // Act.
        await using var writer = new StringWriter();
        await LdifSerializer.SerializeAsync(writer, record, new() { IncludeHeader = false, MaximumLineLength = 20, NewLineKind = NewLineKind.Unix }, TestContext.CancellationToken);
        var actual = writer.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that serializing a mod-spec with binary and URL values writes each value in its form.
    /// </summary>
    /// <param name="modSpecType">The mod-spec type keyword under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("add")]
    [DataRow("delete")]
    [DataRow("replace")]
    public async Task SerializeAsync_WithModSpecBinaryAndUrlValues_WritesEachValueInItsForm(string modSpecType)
    {
        // Arrange.
        var expected = Lines("dn: cn=a", "changetype: modify", $"{modSpecType}: jpegPhoto;binary", "jpegPhoto;binary:: AQID", "jpegPhoto;binary:< file:///tmp/photo.jpg", "-");
        AttrvalSpec[] attributes = [new("jpegPhoto", ["binary"], [1, 2, 3]), new("jpegPhoto", ["binary"], "file:///tmp/photo.jpg", true)];
        ModSpec modSpec = modSpecType switch
        {
            "add" => new ModSpecAddEntry("jpegPhoto", ["binary"], attributes),
            "delete" => new ModSpecDeleteEntry("jpegPhoto", ["binary"], attributes),
            _ => new ModSpecReplaceEntry("jpegPhoto", ["binary"], attributes)
        };

        // Act.
        var actual = await SerializeAsync(new ChangeModifyRecord("cn=a", [], [modSpec]));

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that serializing a replace mod-spec with no attributes writes the replace line and the separator.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithReplaceModSpecWithoutAttributes_WritesReplaceLineAndSeparator()
    {
        // Arrange.
        var expected = Lines("dn: cn=a", "changetype: modify", "replace: description", "-");
        var record = new ChangeModifyRecord("cn=a", [], [new ModSpecReplaceEntry("description", [], [])]);

        // Act.
        var actual = await SerializeAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Joins lines with a newline and ends the record with an empty line.
    /// </summary>
    /// <param name="lines">The lines of the record.</param>
    /// <returns>The text of the record.</returns>
    private static string Lines(params string[] lines) => string.Join('\n', [.. lines, string.Empty, string.Empty]);

    /// <summary>
    /// Serializes a record without the version header using a Unix line terminator.
    /// </summary>
    /// <param name="record">The record to serialize.</param>
    /// <returns>
    /// A <see cref="Task{TResult}"/> representing the asynchronous operation.
    /// The result contains a string representing the serialized content.
    /// </returns>
    private async Task<string> SerializeAsync(LdifRecord record)
    {
        await using var writer = new StringWriter();

        await LdifSerializer.SerializeAsync(writer, record, new() { IncludeHeader = false, NewLineKind = NewLineKind.Unix }, TestContext.CancellationToken);

        return writer.ToString();
    }
}