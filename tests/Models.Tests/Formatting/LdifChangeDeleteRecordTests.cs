namespace LdifHelper.Tests.Formatting;

/// <summary>
/// Represents formatting tests for the <see cref="LdifChangeDeleteRecord"/> class.
/// </summary>
[TestClass]
public sealed class LdifChangeDeleteRecordTests
{
    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with a control returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithControl_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifChangeDeleteRecord { DistinguishedName = cn=Alice,dc=example,dc=com, Controls (count) = 1 }";
        var record = new LdifChangeDeleteRecord("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)]);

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
        const string expected = "LdifChangeDeleteRecord { DistinguishedName = cn=Alice,dc=example,dc=com, Controls (count) = 0 }";
        var record = new LdifChangeDeleteRecord("cn=Alice,dc=example,dc=com", []);

        // Act.
        var actual = record.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }
}