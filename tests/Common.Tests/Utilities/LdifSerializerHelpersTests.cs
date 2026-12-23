namespace Common.Utilities;

using LdifHelper;

using static Common.Utilities.LdifSerializerHelpers;
using static Common.Utilities.StringHelpers;

/// <summary>
/// Represents tests for the <see cref="LdifSerializerHelpers"/> test utilities.
/// </summary>
[TestClass]
public sealed class LdifSerializerHelpersTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="DeserializeAsync(string, CancellationToken)"/> with several records returns every record in order.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsync_WithMultipleRecords_ReturnsRecordsInOrder()
    {
        // Arrange.
        var content = MergeLines(NewLineKind.Unix, "dn: cn=a", "changetype: delete", string.Empty, "dn: cn=b", "changetype: delete", string.Empty);

        // Act.
        var actual = await DeserializeAsync(content, TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=a", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);

        var r1 = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[1]);
        Assert.AreEqual("cn=b", r1.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r1.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="SerializeRecordAsync(LdifRecord, NewLineKind, CancellationToken)"/> with each line terminator kind
    /// writes the record without the version header.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(NewLineKind.Windows)]
    [DataRow(NewLineKind.Unix)]
    public async Task SerializeRecordAsync_WithNewLineKind_ReturnsRecordWithoutHeader(NewLineKind newLineKind)
    {
        // Arrange.
        var expected = MergeLines(newLineKind, "dn: cn=a", "changetype: delete", string.Empty);
        var record = new ChangeDeleteRecord("cn=a", []);

        // Act.
        var actual = await SerializeRecordAsync(record, newLineKind, TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }
}