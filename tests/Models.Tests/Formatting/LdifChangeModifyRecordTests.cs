namespace LdifHelper.Tests.Formatting;

/// <summary>
/// Represents formatting tests for the <see cref="LdifChangeModifyRecord"/> class.
/// </summary>
[TestClass]
public sealed class LdifChangeModifyRecordTests
{
    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with changes and controls returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithChangesAndControls_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifChangeModifyRecord { DistinguishedName = cn=Alice,dc=example,dc=com, Controls (count) = 1, Changes (count) = 2 }";
        var record = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)], [new LdifModSpecAddEntry("cn", [], [new("cn", [], "Alicia", false)]), new LdifModSpecDeleteEntry("sn", [], [])]);

        // Act.
        var actual = record.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with no changes returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithNoChanges_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifChangeModifyRecord { DistinguishedName = cn=Alice,dc=example,dc=com, Controls (count) = 0, Changes (count) = 0 }";
        var record = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], []);

        // Act.
        var actual = record.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }
}