namespace LdifHelper;

/// <summary>
/// Represents equality tests for the <see cref="ChangeAddRecord"/> class.
/// </summary>
[TestClass]
public class ChangeAddRecordEqualityTests
{
    /// <summary>
    /// Verifies that calling <see cref="ChangeAddRecord.Equals(ChangeAddRecord)"/> with attributes that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttributesButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeAddRecord("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alice", false)]);
        var right = new ChangeAddRecord("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alicia", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeAddRecord.Equals(ChangeAddRecord)"/> with attributes in a
    /// different order returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttributesInDifferentOrder_ReturnsTrue()
    {
        // Arrange.
        var left = new ChangeAddRecord(
            "cn=Alice,dc=example,dc=com",
            [],
            [new("cn", [], "Alice", false), new("sn", [], "Smith", false)]);
        var right = new ChangeAddRecord(
            "cn=Alice,dc=example,dc=com",
            [],
            [new("sn", [], "Smith", false), new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeAddRecord.Equals(ChangeAddRecord)"/> with controls that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeAddRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false)],
            [new("cn", [], "Alice", false)]);
        var right = new ChangeAddRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "two", false)],
            [new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeAddRecord.Equals(ChangeAddRecord)"/> with controls in a
    /// different order returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsInDifferentOrder_ReturnsTrue()
    {
        // Arrange.
        var left = new ChangeAddRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false), new("1.2.3.5", false, "two", false)],
            [new("cn", [], "Alice", false)]);
        var right = new ChangeAddRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.5", false, "two", false), new("1.2.3.4", true, "one", false)],
            [new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeAddRecord.Equals(ChangeAddRecord)"/> with a delete record that
    /// has the same distinguished name returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDeleteRecordAndSameDn_ReturnsFalse()
    {
        // Arrange.
        ChangeRecord left = new ChangeAddRecord("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alice", false)]);
        ChangeRecord right = new ChangeDeleteRecord("cn=Alice,dc=example,dc=com", []);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeAddRecord.Equals(ChangeAddRecord)"/> with different distinguished
    /// names returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDnButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeAddRecord("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alice", false)]);
        var right = new ChangeAddRecord("cn=Bob,dc=example,dc=com", [], [new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeAddRecord.Equals(ChangeAddRecord)"/> with null returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeAddRecord("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alice", false)]);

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
        var left = new ChangeAddRecord("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals((object?)null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeAddRecord.Equals(ChangeAddRecord)"/> with identical
    /// values returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithSameValues_ReturnsTrue()
    {
        // Arrange.
        var left = new ChangeAddRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false)],
            [new("cn", [], "Alice", false)]);
        var right = new ChangeAddRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false)],
            [new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }
}