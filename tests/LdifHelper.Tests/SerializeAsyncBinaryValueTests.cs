namespace LdifHelper;

using static Common.Utilities.StringHelpers;

/// <summary>
/// Represents tests for the binary value paths of the <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/> method.
/// </summary>
[TestClass]
public class SerializeAsyncBinaryValueTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a binary attribute value whose length is around the stack buffer boundary returns the expected results.
    /// </summary>
    /// <remarks>
    /// The stack buffer holds 256 characters, which is the Base64 encoding of 192 bytes.
    /// </remarks>
    /// <param name="length">The number of bytes in the value under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(189)]
    [DataRow(190)]
    [DataRow(191)]
    [DataRow(192)]
    [DataRow(193)]
    [DataRow(194)]
    [DataRow(195)]
    [DataRow(196)]
    [DataRow(1000)]
    [DataRow(100000)]
    public async Task SerializeAsync_WithBinaryAttributeValueAroundStackBufferBoundary_ReturnsExpectedResults(int length)
    {
        // Arrange.
        var value = new byte[length];

        // Fill the value with a varied, deterministic pattern; 7 is odd, so it cycles through all 256 byte values.
        for (var i = 0; i < value.Length; i++)
        {
            value[i] = (byte)(i * 7);
        }

        // Base64 output exceeds the 256 character stack buffer once the value is longer than 192 bytes.
        var expected = MergeLines(NewLineKind.Unix, "dn: cn=Jane Doe", $"jpegPhoto:: {Convert.ToBase64String(value)}", string.Empty);
        var record = new AttrvalRecord("cn=Jane Doe", [new("jpegPhoto", [], value)]);

        // Act.
        var actual = await SerializeRecordAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a binary control value whose length is around the stack buffer boundary returns the expected results.
    /// </summary>
    /// <param name="length">The number of bytes in the value under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(192)]
    [DataRow(193)]
    public async Task SerializeAsync_WithBinaryControlValueAroundStackBufferBoundary_ReturnsExpectedResults(int length)
    {
        // Arrange.
        var value = new byte[length];

        for (var i = 0; i < value.Length; i++)
        {
            value[i] = (byte)(i * 11);
        }

        var expected = MergeLines(NewLineKind.Unix, "dn: cn=Jane Doe", $"control: 1.2.3.4 true:: {Convert.ToBase64String(value)}", "changetype: delete", string.Empty);
        var record = new ChangeDeleteRecord("cn=Jane Doe", [new("1.2.3.4", true, value)]);

        // Act.
        var actual = await SerializeRecordAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.SerializeAsync(TextWriter, LdifRecord, LdifWriterOptions, CancellationToken)"/>
    /// with a binary value that holds every byte value returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task SerializeAsync_WithBinaryValueOfEveryByte_ReturnsExpectedResults()
    {
        // Arrange.
        byte[] value = [.. Enumerable.Range(0, 256).Select(static i => (byte)i)];
        var expected = MergeLines(NewLineKind.Unix, "dn: cn=Jane Doe", $"jpegPhoto:: {Convert.ToBase64String(value)}", string.Empty);
        var record = new AttrvalRecord("cn=Jane Doe", [new("jpegPhoto", [], value)]);

        // Act.
        var actual = await SerializeRecordAsync(record);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Serializes a record without the version header and without folding.
    /// </summary>
    /// <param name="record">The record to serialize.</param>
    /// <returns>
    /// A <see cref="Task{TResult}"/> representing the asynchronous operation.
    /// The result contains a string representing the serialized content.
    /// </returns>
    private async Task<string> SerializeRecordAsync(LdifRecord record)
    {
        await using var writer = new StringWriter();

        await LdifSerializer.SerializeAsync(writer, record, new() { IncludeHeader = false, FoldLines = false, NewLineKind = NewLineKind.Unix }, TestContext.CancellationToken);

        return writer.ToString();
    }
}