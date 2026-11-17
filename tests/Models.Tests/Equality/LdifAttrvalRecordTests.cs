namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality tests for the <see cref="LdifAttrvalRecord"/> class.
/// </summary>
[TestClass]
public class LdifAttrvalRecordTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord.Equals(LdifAttrvalRecord)"/> with attributes in a
    /// different order returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttributesInDifferentOrder_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifAttrvalRecord(
            "cn=Alice,dc=example,dc=com",
            [new("cn", [], "Alice", false), new("sn", [], "Smith", false)]);
        var right = new LdifAttrvalRecord(
            "cn=Alice,dc=example,dc=com",
            [new("sn", [], "Smith", false), new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord.Equals(LdifAttrvalRecord)"/> with an attribute value that
    /// differs returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttributeValueButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);
        var right = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alicia", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord.Equals(LdifAttrvalRecord)"/> with distinguished names that
    /// differ only by case returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDnAndDifferentCase_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);
        var right = new LdifAttrvalRecord("CN=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord.Equals(LdifAttrvalRecord)"/> with different distinguished
    /// names returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDnAndDifferentName_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);
        var right = new LdifAttrvalRecord("cn=Bob,dc=example,dc=com", [new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord.Equals(LdifAttrvalRecord)"/> with a duplicate attribute on
    /// one side returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDuplicateAttributeOnOneSide_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalRecord(
            "cn=Alice,dc=example,dc=com",
            [new("cn", [], "Alice", false), new("cn", [], "Alice", false)]);
        var right = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord.Equals(LdifAttrvalRecord)"/> with null returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);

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
        var left = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals((object?)null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord.Equals(LdifAttrvalRecord)"/> with identical
    /// values returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithSameValues_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);
        var right = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }
}