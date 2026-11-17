namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality tests for the <see cref="LdifChangeModifyRecord"/> class.
/// </summary>
[TestClass]
public class LdifChangeModifyRecordTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModifyRecord.Equals(LdifChangeModifyRecord)"/> with a different
    /// number of changes returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangesAndDifferentCount_ReturnsFalse()
    {
        // Arrange.
        var add = new LdifModSpecAddEntry("description", [], [new("description", [], "Engineer", false)]);
        var delete = new LdifModSpecDeleteEntry("title", [], []);
        var left = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add, delete]);
        var right = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModifyRecord.Equals(LdifChangeModifyRecord)"/> with changes that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangesButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [],
            [new LdifModSpecAddEntry("description", [], [new("description", [], "Engineer", false)])]);
        var right = new LdifChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [],
            [new LdifModSpecAddEntry("description", [], [new("description", [], "Manager", false)])]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModifyRecord.Equals(LdifChangeModifyRecord)"/> with changes in a
    /// different order returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangesInDifferentOrder_ReturnsFalse()
    {
        // Arrange.
        var add = new LdifModSpecAddEntry("description", [], [new("description", [], "Engineer", false)]);
        var delete = new LdifModSpecDeleteEntry("title", [], []);
        var left = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add, delete]);
        var right = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [delete, add]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModifyRecord.Equals(LdifChangeModifyRecord)"/> with changes of a
    /// different mod-spec type that have the same values returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangesOfOtherModSpecTypeAndSameValues_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [new LdifModSpecAddEntry("description", [], [new("description", [], "Engineer", false)])]);
        var right = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [new LdifModSpecReplaceEntry("description", [], [new("description", [], "Engineer", false)])]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModifyRecord.Equals(LdifChangeModifyRecord)"/> with controls that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false)],
            [new LdifModSpecDeleteEntry("title", [], [])]);
        var right = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [new LdifModSpecDeleteEntry("title", [], [])]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModifyRecord.Equals(LdifChangeModifyRecord)"/> with controls in a
    /// different order returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsInDifferentOrder_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false), new("1.2.3.5", false, "two", false)],
            [new LdifModSpecDeleteEntry("title", [], [])]);
        var right = new LdifChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.5", false, "two", false), new("1.2.3.4", true, "one", false)],
            [new LdifModSpecDeleteEntry("title", [], [])]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModifyRecord.Equals(LdifChangeModifyRecord)"/> with different
    /// distinguished names returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDnButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [new LdifModSpecDeleteEntry("title", [], [])]);
        var right = new LdifChangeModifyRecord("cn=Bob,dc=example,dc=com", [], [new LdifModSpecDeleteEntry("title", [], [])]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModifyRecord.Equals(LdifChangeModifyRecord)"/> with no changes on
    /// both sides returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithEmptyChanges_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], []);
        var right = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], []);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModifyRecord.Equals(LdifChangeModifyRecord)"/> with null returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], []);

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
        var left = new LdifChangeModifyRecord("cn=Alice,dc=example,dc=com", [], []);

        // Act.
        var actual = left.Equals((object?)null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeModifyRecord.Equals(LdifChangeModifyRecord)"/> with identical changes
    /// in the same order returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithSameChangesInSameOrder_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false)],
            [
                new LdifModSpecAddEntry("description", [], [new("description", [], "Engineer", false)]),
                new LdifModSpecDeleteEntry("title", [], [])
            ]);
        var right = new LdifChangeModifyRecord(
            "cn=Alice,dc=example,dc=com",
            [new("1.2.3.4", true, "one", false)],
            [
                new LdifModSpecAddEntry("description", [], [new("description", [], "Engineer", false)]),
                new LdifModSpecDeleteEntry("title", [], [])
            ]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }
}