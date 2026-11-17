namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality tests for the <see cref="LdifChangeModDnRecord"/> class.
/// </summary>
[TestClass]
public class LdifChangeModDnRecordTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModDnRecord.Equals(LdifChangeModDnRecord)"/> with controls that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "one", false)], "cn=Alicia", true, null);
        var right = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, null);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModDnRecord.Equals(LdifChangeModDnRecord)"/> with a different delete
    /// old RDN flag returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDeleteOldRdnButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, null);
        var right = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", false, null);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModDnRecord.Equals(LdifChangeModDnRecord)"/> with different
    /// distinguished names returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDnButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, null);
        var right = new LdifChangeModDnRecord("cn=Bob,dc=example,dc=com", [], "cn=Alicia", true, null);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModDnRecord.Equals(LdifChangeModDnRecord)"/> with a new RDN that
    /// differs only by case returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNewRdnAndDifferentCase_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, null);
        var right = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "CN=Alicia", true, null);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModDnRecord.Equals(LdifChangeModDnRecord)"/> with different
    /// new RDNs returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNewRdnButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, null);
        var right = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alison", true, null);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModDnRecord.Equals(LdifChangeModDnRecord)"/> with a new superior that
    /// is null on both sides returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithNewSuperiorAndNullOnBothSides_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, null);
        var right = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, null);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModDnRecord.Equals(LdifChangeModDnRecord)"/> with a new superior that
    /// is null on one side returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNewSuperiorAndNullOnOneSide_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, "ou=People,dc=example,dc=com");
        var right = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, null);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModDnRecord.Equals(LdifChangeModDnRecord)"/> with different new
    /// superiors returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNewSuperiorButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, "ou=People,dc=example,dc=com");
        var right = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, "ou=Users,dc=example,dc=com");

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModDnRecord.Equals(LdifChangeModDnRecord)"/> with null returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, null);

        // Act.
        var actual = left.Equals(null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.Equals(object)"/> with a null object returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithObjectThatIsNull_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, null);

        // Act.
        var actual = left.Equals((object?)null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModDnRecord.Equals(LdifChangeModDnRecord)"/> with identical
    /// values returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithSameValues_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifChangeModDnRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false)],
            "cn=Alicia",
            true,
            "ou=People,dc=example,dc=com");
        var right = new LdifChangeModDnRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false)],
            "cn=Alicia",
            true,
            "ou=People,dc=example,dc=com");

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }
}