namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents tests for the <see cref="LdifAttributeDescription"/> equality behavior shared by its derived types,
/// covered through <see cref="LdifAttrvalSpec"/>.
/// </summary>
[TestClass]
public sealed class LdifAttributeDescriptionTests
{
    /// <summary>
    /// Verifies that two descriptions with a different number of duplicated options do not have the same hash code.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithDifferentOptionMultiplicity_ReturnsDifferentValues()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("cn", ["binary", "binary"], "value", false);
        var right = new LdifAttrvalSpec("cn", ["binary"], "value", false);

        // Act.
        var actual = left.GetHashCode();

        // Assert.
        Assert.AreNotEqual(right.GetHashCode(), actual);
    }

    /// <summary>
    /// Verifies that two descriptions whose names differ only in case have the same hash code.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithNamesDifferingByCase_ReturnsSameValue()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("givenName", [], "value", false);
        var right = new LdifAttrvalSpec("GIVENNAME", [], "value", false);

        // Act.
        var actual = left.GetHashCode();

        // Assert.
        Assert.AreEqual(right.GetHashCode(), actual);
    }

    /// <summary>
    /// Verifies that two descriptions whose options differ only in order have the same hash code.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithOptionsInDifferentOrder_ReturnsSameValue()
    {
        // Arrange.
        var left = new LdifAttrvalSpec("cn", ["lang-en", "binary", "x-note"], "value", false);
        var right = new LdifAttrvalSpec("cn", ["x-note", "lang-en", "binary"], "value", false);

        // Act.
        var actual = left.GetHashCode();

        // Assert.
        Assert.AreEqual(right.GetHashCode(), actual);
        Assert.AreEqual(left, right);
    }
}