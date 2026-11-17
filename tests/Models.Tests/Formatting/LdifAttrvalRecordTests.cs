namespace LdifHelper.Tests.Formatting;

/// <summary>
/// Represents formatting tests for the <see cref="LdifAttrvalRecord"/> class.
/// </summary>
[TestClass]
public sealed class LdifAttrvalRecordTests
{
    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with multiple attributes returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithMultipleAttributes_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifAttrvalRecord { DistinguishedName = cn=Alice,dc=example,dc=com, Attributes (count) = 2 }";
        var record = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false), new("sn", [], "Smith", false)]);

        // Act.
        var actual = record.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with a single attribute returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithSingleAttribute_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifAttrvalRecord { DistinguishedName = cn=Alice,dc=example,dc=com, Attributes (count) = 1 }";
        var record = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);

        // Act.
        var actual = record.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }
}