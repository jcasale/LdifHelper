namespace LdifHelper.Tests.Formatting;

/// <summary>
/// Represents formatting tests for the <see cref="LdifChangeModDnRecord"/> class.
/// </summary>
[TestClass]
public sealed class LdifChangeModDnRecordTests
{
    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with all values returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithAllValues_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifChangeModDnRecord { DistinguishedName = cn=Alice,dc=example,dc=com, Controls (count) = 1, NewRdn = cn=Alicia, DeleteOldRdn = True, NewSuperior = ou=People,dc=example,dc=com }";
        var record = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)], "cn=Alicia", true, "ou=People,dc=example,dc=com");

        // Act.
        var actual = record.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with a delete old RDN of false and no new superior returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithDeleteOldRdnOfFalseAndNoNewSuperior_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifChangeModDnRecord { DistinguishedName = cn=Alice,dc=example,dc=com, Controls (count) = 0, NewRdn = cn=Alicia, DeleteOldRdn = False, NewSuperior =  }";
        var record = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", false, null);

        // Act.
        var actual = record.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with an empty new superior returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithEmptyNewSuperior_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifChangeModDnRecord { DistinguishedName = cn=Alice,dc=example,dc=com, Controls (count) = 0, NewRdn = cn=Alicia, DeleteOldRdn = True, NewSuperior =  }";
        var record = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, string.Empty);

        // Act.
        var actual = record.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }
}