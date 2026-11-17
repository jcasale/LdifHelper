namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality tests for the <see cref="LdapControl"/> class.
/// </summary>
[TestClass]
public class LdapControlTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with byte values that differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithBytesAndDifferentBytes_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, [1, 2, 3]);
        var right = new LdapControl("1.2.3.4", true, [1, 2, 4]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with identical byte values returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithBytesAndSameBytes_ReturnsTrue()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, [1, 2, 3]);
        var right = new LdapControl("1.2.3.4", true, [1, 2, 3]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with a critical and a non-critical
    /// control returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDifferentIsCritical_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, "value", false);
        var right = new LdapControl("1.2.3.4", false, "value", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with a different URL flag returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDifferentIsUrl_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, "value", false);
        var right = new LdapControl("1.2.3.4", true, "value", true);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with a different OID returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDifferentOid_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, "value", false);
        var right = new LdapControl("1.2.3.5", true, "value", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with an empty string value and an empty byte
    /// value returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithEmptyBytesAndEmptyString_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, string.Empty, false);
        var right = new LdapControl("1.2.3.4", true, []);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with no value and an empty byte
    /// value returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNoValueAndEmptyBytes_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true);
        var right = new LdapControl("1.2.3.4", true, []);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with no value and an empty string
    /// value returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNoValueAndEmptyString_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true);
        var right = new LdapControl("1.2.3.4", true, string.Empty, false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with no value on both sides returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithNoValueOnBothSides_ReturnsTrue()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", null);
        var right = new LdapControl("1.2.3.4", null);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with null returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, "value", false);

        // Act.
        var actual = left.Equals(null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with an unspecified criticality and a
    /// non-critical control returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNullIsCriticalAndFalse_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", null, "value", false);
        var right = new LdapControl("1.2.3.4", false, "value", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.Equals(object)"/> with a null object returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithObjectThatIsNull_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, "value", false);

        // Act.
        var actual = left.Equals((object?)null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with a string value and a byte value with
    /// the same content returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithStringAndBytesWithSameContent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, "abc", false);
        var right = new LdapControl("1.2.3.4", true, [.. "abc"u8]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with string values that differ only
    /// by case returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithStringAndDifferentCase_ReturnsFalse()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, "Value", false);
        var right = new LdapControl("1.2.3.4", true, "value", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl.Equals(LdapControl)"/> with identical string values returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithStringAndSameString_ReturnsTrue()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, "value", false);
        var right = new LdapControl("1.2.3.4", true, "value", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="object.GetHashCode"/> with an unspecified criticality and a non-critical
    /// control returns different values.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithNullIsCriticalAndFalse_ReturnsDifferentValues()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", null);
        var right = new LdapControl("1.2.3.4", false);

        // Act.
        var actual = left.GetHashCode();

        // Assert.
        Assert.AreNotEqual(right.GetHashCode(), actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.GetHashCode"/> with a string value and a binary value with the same
    /// content returns different values.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithStringAndBytesWithSameContent_ReturnsDifferentValues()
    {
        // Arrange.
        var left = new LdapControl("1.2.3.4", true, "abc", false);
        var right = new LdapControl("1.2.3.4", true, [.. "abc"u8]);

        // Act.
        var actual = left.GetHashCode();

        // Assert.
        Assert.AreNotEqual(right.GetHashCode(), actual);
    }
}