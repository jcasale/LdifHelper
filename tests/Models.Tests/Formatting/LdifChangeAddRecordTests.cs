namespace LdifHelper.Tests.Formatting;

/// <summary>
/// Represents formatting tests for the <see cref="LdifChangeAddRecord"/> class.
/// </summary>
[TestClass]
public sealed class LdifChangeAddRecordTests
{
    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with controls and attributes returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithControlsAndAttributes_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifChangeAddRecord { DistinguishedName = cn=Alice,dc=example,dc=com, Controls (count) = 1, Attributes (count) = 1 }";
        var record = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)], [new("cn", [], "Alice", false)]);

        // Act.
        var actual = record.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with no controls returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithNoControls_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifChangeAddRecord { DistinguishedName = cn=Alice,dc=example,dc=com, Controls (count) = 0, Attributes (count) = 2 }";
        var record = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alice", false), new("sn", [], "Smith", false)]);

        // Act.
        var actual = record.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }
}