namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality tests for the <see cref="LdifChangeDeleteRecord"/> class.
/// </summary>
[TestClass]
public class LdifChangeDeleteRecordTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifChangeDeleteRecord.Equals(LdifChangeDeleteRecord)"/> with controls that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeDeleteRecord("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "one", false)]);
        var right = new LdifChangeDeleteRecord("cn=Alice,dc=example,dc=com", [new("1.2.3.4", false, "one", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeDeleteRecord.Equals(LdifChangeDeleteRecord)"/> with controls in a
    /// different order returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsInDifferentOrder_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifChangeDeleteRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false), new("1.2.3.5", false, "two", false)]);
        var right = new LdifChangeDeleteRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.5", false, "two", false), new("1.2.3.4", true, "one", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeDeleteRecord.Equals(LdifChangeDeleteRecord)"/> with different
    /// distinguished names returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDnButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeDeleteRecord("cn=Alice,dc=example,dc=com", []);
        var right = new LdifChangeDeleteRecord("cn=Bob,dc=example,dc=com", []);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeDeleteRecord.Equals(LdifChangeDeleteRecord)"/> with no controls on
    /// both sides returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithEmptyControls_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifChangeDeleteRecord("cn=Alice,dc=example,dc=com", []);
        var right = new LdifChangeDeleteRecord("cn=Alice,dc=example,dc=com", []);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeDeleteRecord.Equals(LdifChangeDeleteRecord)"/> with null returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeDeleteRecord("cn=Alice,dc=example,dc=com", []);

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
        var left = new LdifChangeDeleteRecord("cn=Alice,dc=example,dc=com", []);

        // Act.
        var actual = left.Equals((object?)null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeDeleteRecord.Equals(LdifChangeDeleteRecord)"/> with identical
    /// values returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithSameValues_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifChangeDeleteRecord("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "one", false)]);
        var right = new LdifChangeDeleteRecord("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "one", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }
}