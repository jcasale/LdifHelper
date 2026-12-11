namespace LdifHelper;

/// <summary>
/// Represents tests for equality edge cases across the model types.
/// </summary>
[TestClass]
public sealed class EqualityEdgeCaseTests
{
    /// <summary>
    /// Verifies that an <see cref="AttrvalRecord"/> is not equal to a <see cref="ChangeAddRecord"/> with the
    /// same distinguished name and attributes.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttrvalRecordAndChangeAddRecordOfSameContent_ReturnsFalse()
    {
        // Arrange.
        var attrval = new AttrvalRecord("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);
        var add = new ChangeAddRecord("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alice", false)]);

        // Act.
        var actual = attrval.Equals((object)add);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsFalse(add.Equals((object)attrval));
    }

    /// <summary>
    /// Verifies that two <see cref="AttrvalSpec"/> instances with binary values of different lengths are not equal.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttrvalSpecsAndBytesOfDifferentLength_ReturnsFalse()
    {
        // Arrange.
        var left = new AttrvalSpec("jpegPhoto", [], [1, 2, 3]);
        var right = new AttrvalSpec("jpegPhoto", [], [1, 2, 3, 4]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsTrue(left != right);
    }

    /// <summary>
    /// Verifies that two <see cref="AttrvalSpec"/> instances with a binary value on the left and a string value on
    /// the right are not equal.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttrvalSpecsAndBytesOnLeftAndStringOnRight_ReturnsFalse()
    {
        // Arrange.
        var left = new AttrvalSpec("jpegPhoto", [], [.. "abc"u8]);
        var right = new AttrvalSpec("jpegPhoto", [], "abc", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsFalse(right.Equals(left));
    }

    /// <summary>
    /// Verifies that two <see cref="AttrvalSpec"/> instances with an empty string value and an empty binary value
    /// are not equal.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttrvalSpecsAndEmptyStringAndEmptyBytes_ReturnsFalse()
    {
        // Arrange.
        var left = new AttrvalSpec("jpegPhoto", [], string.Empty, false);
        var right = new AttrvalSpec("jpegPhoto", [], []);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsTrue(left != right);
    }

    /// <summary>
    /// Verifies that two <see cref="ChangeAddRecord"/> instances whose distinguished names differ only by case are
    /// not equal.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangeAddRecordsAndDnDifferingByCase_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeAddRecord("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alice", false)]);
        var right = new ChangeAddRecord("CN=ALICE,DC=EXAMPLE,DC=COM", [], [new("cn", [], "Alice", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsTrue(left != right);
    }

    /// <summary>
    /// Verifies that two <see cref="ChangeDeleteRecord"/> instances whose distinguished names differ only by case are
    /// not equal.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangeDeleteRecordsAndDnDifferingByCase_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeDeleteRecord("cn=Alice,dc=example,dc=com", []);
        var right = new ChangeDeleteRecord("CN=ALICE,DC=EXAMPLE,DC=COM", []);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsTrue(left != right);
    }

    /// <summary>
    /// Verifies that two <see cref="ChangeModDnRecord"/> instances with an empty and a null new superior are not
    /// equal.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangeModDnRecordsAndEmptyAndNullNewSuperior_ReturnsFalse()
    {
        // Arrange.
        var left = new ChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, string.Empty);
        var right = new ChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, null);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsTrue(left != right);
    }

    /// <summary>
    /// Verifies that two <see cref="ChangeModifyRecord"/> instances with the same changes in a different order are
    /// not equal.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangeModifyRecordsAndChangesInDifferentOrder_ReturnsFalse()
    {
        // Arrange.
        var add = new ModSpecAddEntry("mail", [], [new("mail", [], "a@example.com", false)]);
        var delete = new ModSpecDeleteEntry("phone", [], []);
        var left = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add, delete]);
        var right = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [delete, add]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsTrue(left != right);
    }

    /// <summary>
    /// Verifies that two <see cref="ChangeModifyRecord"/> instances with the same controls in a different order are
    /// equal.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangeModifyRecordsAndControlsInDifferentOrder_ReturnsTrue()
    {
        // Arrange.
        LdapControl[] first = [new("1.2.3", true), new("1.2.4", null)];
        LdapControl[] second = [new("1.2.4", null), new("1.2.3", true)];
        var left = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", first, []);
        var right = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", second, []);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that a <see cref="ChangeModifyRecord"/> with a duplicated change is not equal to one with the change
    /// once, and is equal to another with the change twice.
    /// </summary>
    [TestMethod]
    public void Equals_WithChangeModifyRecordsAndDuplicatedChange_ComparesChangeCounts()
    {
        // Arrange.
        var add = new ModSpecAddEntry("mail", [], [new("mail", [], "a@example.com", false)]);
        var twice = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add, add]);
        var alsoTwice = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add, add]);
        var once = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add]);

        // Act.
        var actual = twice.Equals(alsoTwice);

        // Assert.
        Assert.IsTrue(actual);
        Assert.IsFalse(twice.Equals(once));
        Assert.IsFalse(once.Equals(twice));
    }

    /// <summary>
    /// Verifies that two <see cref="LdapControl"/> instances with a binary value on the left and a string value on the
    /// right are not equal.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsAndBytesOnLeftAndStringOnRight_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3", true, [.. "abc"u8]);
        var right = new LdapControl("1.2.3", true, "abc", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsFalse(right.Equals(left));
    }

    /// <summary>
    /// Verifies that two <see cref="LdapControl"/> instances with an unspecified and a true criticality are not equal.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsAndNullAndTrueIsCritical_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3", null);
        var right = new LdapControl("1.2.3", true);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(right.GetHashCode(), left.GetHashCode());
    }

    /// <summary>
    /// Verifies that two <see cref="LdapControl"/> instances whose OIDs differ by a leading zero are not equal.
    /// </summary>
    [TestMethod]
    public void Equals_WithControlsAndOidDifferingByLeadingZero_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("01.2", true);
        var right = new LdapControl("1.2", true);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsTrue(left != right);
    }

    /// <summary>
    /// Verifies that two <see cref="ChangeModifyRecord"/> instances with the same changes in the same order have
    /// the same hash code and that a different order gives a different hash code.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithChangeModifyRecordsAndChangesInDifferentOrder_ReturnsDifferentValues()
    {
        // Arrange.
        var add = new ModSpecAddEntry("mail", [], [new("mail", [], "a@example.com", false)]);
        var delete = new ModSpecDeleteEntry("phone", [], []);
        var left = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add, delete]);
        var same = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [add, delete]);
        var reversed = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [delete, add]);

        // Act.
        var actual = left.GetHashCode();

        // Assert.
        Assert.AreEqual(same.GetHashCode(), actual);
        Assert.AreNotEqual(reversed.GetHashCode(), actual);
    }
}