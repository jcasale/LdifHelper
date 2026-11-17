namespace LdifHelper.Tests;

using System.Text;

/// <summary>
/// Represents tests for the plain text and Base64 value encoding boundaries of the
/// <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/> method.
/// </summary>
[TestClass]
public class SerializeAsyncValueEncodingTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with an attribute value at an encoding boundary returns the expected results.
    /// </summary>
    /// <param name="value">The attribute value under test.</param>
    /// <param name="isBase64">A value indicating whether the value is expected to be written Base64-encoded.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("abc", false)]
    [DataRow("a b", false)]
    [DataRow("a:b", false)]
    [DataRow("a<b", false)]
    [DataRow("a\tb", false)]
    [DataRow("abc\t", false)]
    [DataRow("\u0001abc", false)]
    [DataRow("abc\u0001", false)]
    [DataRow("a\vb", false)]
    [DataRow("a\fb", false)]
    [DataRow("a\u001Fb", false)]
    [DataRow("a\u007Fb", false)]
    [DataRow("\u007F", false)]
    [DataRow("\0", true)]
    [DataRow("a\0b", true)]
    [DataRow("abc\0", true)]
    [DataRow("a\rb", true)]
    [DataRow("\rabc", true)]
    [DataRow("a\nb", true)]
    [DataRow("abc\n", true)]
    [DataRow("a\r\nb", true)]
    [DataRow(" ", true)]
    [DataRow(" abc", true)]
    [DataRow("abc ", true)]
    [DataRow(":", true)]
    [DataRow(":abc", true)]
    [DataRow("<", true)]
    [DataRow("<abc", true)]
    [DataRow("\u0080", true)]
    [DataRow("é", true)]
    [DataRow("abcé", true)]
    [DataRow("\U0001F600", true)]
    public async Task SerializeAsync_WithAttributeValueAtEncodingBoundary_ReturnsExpectedResults(string value, bool isBase64)
    {
        // Arrange.
        var expectedValue = isBase64
            ? ":: " + Convert.ToBase64String(Encoding.UTF8.GetBytes(value))
            : ": " + value;
        var expected = string.Join('\n', "dn: cn=Jane Doe", "description" + expectedValue, string.Empty, string.Empty);
        var record = new LdifAttrvalRecord("cn=Jane Doe", [new("description", [], value, false)]);

        // Act.
        var actual = await SerializeRecordAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a distinguished name at an encoding boundary returns the expected results.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name under test.</param>
    /// <param name="isBase64">A value indicating whether the distinguished name is expected to be written Base64-encoded.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("cn=Jane Doe", false)]
    [DataRow("cn=Jane Doe,dc=example,dc=com", false)]
    [DataRow("cn=a:b", false)]
    [DataRow("cn=a<b", false)]
    [DataRow("cn=a\t", false)]
    [DataRow(" cn=a", true)]
    [DataRow("cn=a ", true)]
    [DataRow(":cn=a", true)]
    [DataRow("<cn=a", true)]
    [DataRow("cn=a\nb", true)]
    [DataRow("cn=a\rb", true)]
    [DataRow("cn=a\0b", true)]
    [DataRow("cn=José", true)]
    [DataRow("cn=\U0001F600", true)]
    public async Task SerializeAsync_WithDistinguishedNameAtEncodingBoundary_ReturnsExpectedResults(string distinguishedName, bool isBase64)
    {
        // Arrange.
        var expectedValue = isBase64
            ? ":: " + Convert.ToBase64String(Encoding.UTF8.GetBytes(distinguishedName))
            : ": " + distinguishedName;
        var expected = string.Join('\n', "dn" + expectedValue, "description: value", string.Empty, string.Empty);
        var record = new LdifAttrvalRecord(distinguishedName, [new("description", [], "value", false)]);

        // Act.
        var actual = await SerializeRecordAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with an empty distinguished name returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithEmptyDistinguishedName_ReturnsBareColon()
    {
        // Arrange.
        var expected = string.Join('\n', "dn:", "description: value", string.Empty, string.Empty);
        var record = new LdifAttrvalRecord(string.Empty, [new("description", [], "value", false)]);

        // Act.
        var actual = await SerializeRecordAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a long URL value returns folded lines.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithLongUrlValue_ReturnsFoldedLines()
    {
        // Arrange.
        var url = "file:///" + new string('a', 92);
        var expected = string.Join('\n', "dn: cn=Jane Doe", "jpegPhoto:< " + url[..64], " " + url[64..], string.Empty, string.Empty);
        var record = new LdifAttrvalRecord("cn=Jane Doe", [new("jpegPhoto", [], url, true)]);

        // Act.
        var actual = await SerializeRecordAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Serializes a record without the version header.
    /// </summary>
    /// <param name="record">The record to serialize.</param>
    /// <returns>
    /// A <see cref="Task{TResult}"/> representing the asynchronous operation.
    /// The result contains a string representing the serialized content.
    /// </returns>
    private async Task<string> SerializeRecordAsync(LdifRecord record)
    {
        await using var writer = new StringWriter();

        await LdifSerializer.SerializeAsync(writer, record, new() { IncludeHeader = false, NewLineKind = LdifWriterNewLineKind.Unix }, TestContext.CancellationToken);

        return writer.ToString();
    }
}