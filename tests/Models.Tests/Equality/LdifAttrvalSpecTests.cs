namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality tests for the <see cref="LdifAttrvalSpec"/> class.
/// </summary>
[TestClass]
public class LdifAttrvalSpecTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with attribute names that differ
    /// only by case returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttributeNameAndDifferentCase_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("description", [], "Engineer", false);
        var right = new LdifAttrvalSpec("DESCRIPTION", [], "Engineer", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with different attribute
    /// names returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttributeNameAndDifferentType_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("description", [], "Engineer", false);
        var right = new LdifAttrvalSpec("title", [], "Engineer", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with byte values that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithBytesAndDifferentBytes_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("jpegPhoto", [], [1, 2, 3]);
        var right = new LdifAttrvalSpec("jpegPhoto", [], [3, 2, 1]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with identical byte
    /// values returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithBytesAndSameBytes_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("jpegPhoto", [], [1, 2, 3]);
        var right = new LdifAttrvalSpec("jpegPhoto", [], [1, 2, 3]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with a different
    /// URL flag returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDifferentIsUrl_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("jpegPhoto", [], "file:///photo.jpg", false);
        var right = new LdifAttrvalSpec("jpegPhoto", [], "file:///photo.jpg", true);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with options that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDifferentOptions_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("description", ["lang-en"], "Engineer", false);
        var right = new LdifAttrvalSpec("description", ["lang-fr"], "Engineer", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with options that differ only by the
    /// number of duplicates returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDuplicateOptionOnOneSide_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("description", ["lang-en", "lang-en"], "Engineer", false);
        var right = new LdifAttrvalSpec("description", ["lang-en"], "Engineer", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with null returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("description", [], "Engineer", false);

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
        var left = new LdifAttrvalSpec("description", [], "Engineer", false);

        // Act.
        var actual = left.Equals((object?)null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with options that differ in order
    /// and case returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithOptionsInDifferentOrderAndCase_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("description", ["lang-en", "binary"], "Engineer", false);
        var right = new LdifAttrvalSpec("description", ["BINARY", "LANG-EN"], "Engineer", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with a string value and a byte value
    /// with the same content returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithStringAndBytesWithSameContent_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("description", [], "abc", false);
        var right = new LdifAttrvalSpec("description", [], [.. "abc"u8]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with string values that differ only
    /// by case returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithStringAndDifferentCase_ReturnsFalse()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("description", [], "Engineer", false);
        var right = new LdifAttrvalSpec("description", [], "engineer", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec.Equals(LdifAttrvalSpec)"/> with identical string
    /// values returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithStringAndSameString_ReturnsTrue()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("description", [], "Engineer", false);
        var right = new LdifAttrvalSpec("description", [], "Engineer", false);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="object.GetHashCode"/> with options in a different order and case returns the
    /// same value.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithOptionsInDifferentOrderAndCase_ReturnsSameValue()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("description", ["lang-en", "binary"], "Engineer", false);
        var right = new LdifAttrvalSpec("description", ["BINARY", "Lang-EN"], "Engineer", false);

        // Act.
        var actual = left.GetHashCode();

        // Assert.
        Assert.AreEqual(right.GetHashCode(), actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.GetHashCode"/> with a string value and a binary value with the same
    /// content returns different values.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithStringAndBytesWithSameContent_ReturnsDifferentValues()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("description", [], "abc", false);
        var right = new LdifAttrvalSpec("description", [], [.. "abc"u8]);

        // Act.
        var actual = left.GetHashCode();

        // Assert.
        Assert.AreNotEqual(right.GetHashCode(), actual);
    }
}