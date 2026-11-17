namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents the equality tests shared by all types derived from <see cref="LdifModSpec"/>.
/// </summary>
/// <typeparam name="T">The type of the mod-spec entry under test.</typeparam>
public abstract class LdifModSpecEntryEqualityTestsBase<T>
    where T : LdifModSpec
{
    /// <summary>
    /// Verifies that calling <see cref="LdifModSpec.Equals(LdifModSpec)"/> with attribute names that
    /// differ only by case returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttributeNameAndDifferentCase_ReturnsTrue()
    {
        // Arrange.
        var left = Create("description", [], [new("description", [], "Engineer", false)]);
        var right = Create("DESCRIPTION", [], [new("DESCRIPTION", [], "Engineer", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifModSpec.Equals(LdifModSpec)"/> with different attribute
    /// names returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttributeNameButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = Create("description", [], [new("description", [], "Engineer", false)]);
        var right = Create("title", [], [new("title", [], "Engineer", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifModSpec.Equals(LdifModSpec)"/> with attributes in a
    /// different order returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttributesInDifferentOrder_ReturnsTrue()
    {
        // Arrange.
        var left = Create(
            "description",
            [],
            [new("description", [], "Engineer", false), new("description", [], "Manager", false)]);
        var right = Create(
            "description",
            [],
            [new("description", [], "Manager", false), new("description", [], "Engineer", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifModSpec.Equals(LdifModSpec)"/> with attribute values that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithAttributeValuesButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = Create("description", [], [new("description", [], "Engineer", false)]);
        var right = Create("description", [], [new("description", [], "Manager", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifModSpec.Equals(LdifModSpec)"/> with a duplicate attribute
    /// on one side returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithDuplicateAttributeOnOneSide_ReturnsFalse()
    {
        // Arrange.
        var left = Create(
            "description",
            [],
            [new("description", [], "Engineer", false), new("description", [], "Engineer", false)]);
        var right = Create("description", [], [new("description", [], "Engineer", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifModSpec.Equals(LdifModSpec)"/> with no attributes on
    /// both sides returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithEmptyAttributes_ReturnsTrue()
    {
        // Arrange.
        var left = Create("description", [], []);
        var right = Create("description", [], []);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifModSpec.Equals(LdifModSpec)"/> with null returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange.
        var left = Create("description", [], []);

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
        var left = Create("description", [], []);

        // Act.
        var actual = left.Equals((object?)null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifModSpec.Equals(LdifModSpec)"/> with options that
    /// differ returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithOptionsButDifferent_ReturnsFalse()
    {
        // Arrange.
        var left = Create("description", ["lang-en"], [new("description", ["lang-en"], "Engineer", false)]);
        var right = Create("description", ["lang-fr"], [new("description", ["lang-fr"], "Engineer", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifModSpec.Equals(LdifModSpec)"/> with options that differ in
    /// order and case returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithOptionsInDifferentOrderAndCase_ReturnsTrue()
    {
        // Arrange.
        var left = Create("description", ["lang-en", "binary"], [new("description", ["lang-en", "binary"], "Engineer", false)]);
        var right = Create("description", ["BINARY", "LANG-EN"], [new("description", ["LANG-EN", "BINARY"], "Engineer", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifModSpec.Equals(LdifModSpec)"/> with another mod-spec type that has the same
    /// values returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithOtherModSpecTypeAndSameValues_ReturnsFalse()
    {
        // Arrange.
        var left = Create("description", [], [new("description", [], "Engineer", false)]);
        var right = CreateOtherType("description", [], [new("description", [], "Engineer", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreNotEqual(left, right);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifModSpec.Equals(LdifModSpec)"/> with identical
    /// values returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithSameValues_ReturnsTrue()
    {
        // Arrange.
        var left = Create("description", ["lang-en"], [new("description", ["lang-en"], "Engineer", false)]);
        var right = Create("description", ["lang-en"], [new("description", ["lang-en"], "Engineer", false)]);

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(left, right);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    /// <summary>
    /// Creates the mod-spec entry under test.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">The attribute options.</param>
    /// <param name="attributes">The attribute value specifications.</param>
    /// <returns>The new mod-spec entry.</returns>
    protected abstract T Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes);

    /// <summary>
    /// Creates a mod-spec entry of a different type than the one under test.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">The attribute options.</param>
    /// <param name="attributes">The attribute value specifications.</param>
    /// <returns>The new mod-spec entry of the other type.</returns>
    protected abstract LdifModSpec CreateOtherType(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes);
}