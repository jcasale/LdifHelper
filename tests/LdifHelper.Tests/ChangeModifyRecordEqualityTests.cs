namespace LdifHelper;

/// <summary>
/// Represents equality tests for the <see cref="ChangeModifyRecord"/> class.
/// </summary>
[TestClass]
public class ChangeModifyRecordEqualityTests
{
    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord.Equals(ChangeModifyRecord)"/> with a different
    /// number of changes returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangesAndDifferentCount_ReturnsFalse()
    {
        // Arrange.
        var add = new ModSpecAddEntry("description", [], [new("description", [], "Engineer", false)]);
        var delete = new ModSpecDeleteEntry("title", [], []);
        var left = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add, delete]);
        var right = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord.Equals(ChangeModifyRecord)"/> with changes that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangesButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [],
            [new ModSpecAddEntry("description", [], [new("description", [], "Engineer", false)])]);
        var right = new ChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [],
            [new ModSpecAddEntry("description", [], [new("description", [], "Manager", false)])]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord.Equals(ChangeModifyRecord)"/> with changes in a
    /// different order returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangesInDifferentOrder_ReturnsFalse()
    {
        // Arrange.
        var add = new ModSpecAddEntry("description", [], [new("description", [], "Engineer", false)]);
        var delete = new ModSpecDeleteEntry("title", [], []);
        var left = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add, delete]);
        var right = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [delete, add]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord.Equals(ChangeModifyRecord)"/> with changes of a
    /// different mod-spec type that have the same values returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangesOfOtherModSpecTypeAndSameValues_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [new ModSpecAddEntry("description", [], [new("description", [], "Engineer", false)])]);
        var right = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [new ModSpecReplaceEntry("description", [], [new("description", [], "Engineer", false)])]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord.Equals(ChangeModifyRecord)"/> with controls that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false)],
            [new ModSpecDeleteEntry("title", [], [])]);
        var right = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [new ModSpecDeleteEntry("title", [], [])]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord.Equals(ChangeModifyRecord)"/> with controls in a
    /// different order returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsInDifferentOrder_ReturnsTrue()
    {
        // Arrange.
        var left = new ChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false), new("1.2.3.5", false, "two", false)],
            [new ModSpecDeleteEntry("title", [], [])]);
        var right = new ChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.5", false, "two", false), new("1.2.3.4", true, "one", false)],
            [new ModSpecDeleteEntry("title", [], [])]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord.Equals(ChangeModifyRecord)"/> with different
    /// distinguished names returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDnButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [new ModSpecDeleteEntry("title", [], [])]);
        var right = new ChangeModifyRecord("cn=Bob,dc=example,dc=com", [], [new ModSpecDeleteEntry("title", [], [])]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord.Equals(ChangeModifyRecord)"/> with no changes on
    /// both sides returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithEmptyChanges_ReturnsTrue()
    {
        // Arrange.
        var left = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], []);
        var right = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], []);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord.Equals(ChangeModifyRecord)"/> with null returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], []);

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
        var left = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], []);

        // Act.
        var actual = left.Equals((object?)null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord.Equals(ChangeModifyRecord)"/> with identical changes
    /// in the same order returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithSameChangesInSameOrder_ReturnsTrue()
    {
        // Arrange.
        var left = new ChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false)],
            [
                new ModSpecAddEntry("description", [], [new("description", [], "Engineer", false)]),
                new ModSpecDeleteEntry("title", [], [])
            ]);
        var right = new ChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false)],
            [
                new ModSpecAddEntry("description", [], [new("description", [], "Engineer", false)]),
                new ModSpecDeleteEntry("title", [], [])
            ]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }
}