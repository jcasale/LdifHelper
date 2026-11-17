namespace LdifHelper.Tests.Constructor;

using System.Collections.Immutable;

/// <summary>
/// Represents the constructor tests shared by all types derived from <see cref="LdifModSpec"/>.
/// </summary>
/// <typeparam name="T">The type of the mod-spec entry under test.</typeparam>
public abstract class LdifModSpecEntryConstructorTestsBase<T>
    where T : LdifModSpec
{
    /// <summary>
    /// Verifies that calling the constructor with an attribute that has a different attribute name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndDifferentAttributeName_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => Create("description", [], [new("title", [], "Manager", false)]),
        "Expected an attribute with a different attribute name than the mod-spec to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has a different attribute name in the second position
    /// throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndDifferentAttributeNameInSecondPosition_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => Create(
            "description",
            [],
            [new("description", [], "Engineer", false), new("title", [], "Manager", false)]),
        "Expected a second attribute with a different attribute name than the mod-spec to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has different options throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndDifferentOptions_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => Create("description", ["lang-en"], [new("description", ["lang-fr"], "Ingenieur", false)]),
        "Expected an attribute with different options than the mod-spec to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has different options in the second position
    /// throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndDifferentOptionsInSecondPosition_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => Create(
            "description",
            ["lang-en"],
            [new("description", ["lang-en"], "Engineer", false), new("description", ["lang-fr"], "Ingenieur", false)]),
        "Expected a second attribute with different options than the mod-spec to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has a subset of the options throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndOptionsThatAreSubset_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => Create("description", ["lang-en", "binary"], [new("description", ["lang-en"], "Engineer", false)]),
        "Expected an attribute with a subset of the mod-spec options to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has a superset of the options throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndOptionsThatAreSuperset_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => Create("description", ["lang-en"], [new("description", ["lang-en", "binary"], "Engineer", false)]),
        "Expected an attribute with a superset of the mod-spec options to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has options with a different duplicate count
    /// throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndOptionsWithDifferentDuplicateCount_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => Create("description", ["lang-en", "lang-en"], [new("description", ["lang-en"], "Engineer", false)]),
        "Expected an attribute with a different number of duplicate options than the mod-spec to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has the same attribute name and options ignoring
    /// case and order returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndSameAttributeNameAndOptionsIgnoringCaseAndOrder_ReturnsExpectedResults()
    {
        // Arrange.
        var attribute = new LdifAttrvalSpec("DESCRIPTION", ["EN-US", "lang-en"], "Engineer", false);

        // Act.
        var actual = Create("description", ["lang-en", "en-us"], [attribute]);

        // Assert.
        Assert.AreEqual("description", actual.Name, StringComparer.Ordinal);
        Assert.HasCount(2, actual.Options);
        Assert.AreEqual("lang-en", actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("en-us", actual.Options[1], StringComparer.Ordinal);
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(attribute, actual.Attributes[0]);
    }

    /// <summary>
    /// Verifies that calling the constructor with an invalid attribute name throws an exception.
    /// </summary>
    /// <param name="name">The attribute name under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("-x")]
    [DataRow("1..2")]
    [DataRow("c_n")]
    [DataRow("cn.x")]
    public void Ctor_WithAttributeNameButInvalid_ShouldThrow(string name) => Assert.ThrowsExactly<ArgumentException>(
        () => Create(name, [], []),
        "Expected an invalid attribute name to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with a null attribute name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeNameButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => Create(null!, [], []),
        "Expected a null attribute name to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with a lazily evaluated sequence of attributes returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("description", [], "Engineer", false);
        var a1 = new LdifAttrvalSpec("description", [], "Manager", false);
        var source = new[] { a0, a1 }.Select(static a => a);

        // Act.
        var actual = Create("description", [], source);

        // Assert.
        Assert.AreEqual("description", actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.HasCount(2, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
    }

    /// <summary>
    /// Verifies that calling the constructor with multiple attributes, including a duplicate, keeps their order and
    /// returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesIncludingDuplicate_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("description", [], "Manager", false);
        var a1 = new LdifAttrvalSpec("DESCRIPTION", [], "Engineer", false);

        // Act.
        var actual = Create("description", [], [a0, a1, a0]);

        // Assert.
        Assert.AreEqual("description", actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.HasCount(3, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
        Assert.AreSame(a0, actual.Attributes[2]);
    }

    /// <summary>
    /// Verifies that calling the constructor with binary and URL attribute values returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesOfBinaryAndUrlValues_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("jpegPhoto", [], [1, 2, 3]);
        var a1 = new LdifAttrvalSpec("jpegPhoto", [], "file:///tmp/photo.jpg", true);

        // Act.
        var actual = Create("jpegPhoto", [], [a0, a1]);

        // Assert.
        Assert.AreEqual("jpegPhoto", actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.HasCount(2, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
    }

    /// <summary>
    /// Verifies that calling the constructor with an attributes collection that is modified afterwards returns the
    /// original attributes.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesThatAreModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("description", [], "Engineer", false);
        var a1 = new LdifAttrvalSpec("description", [], "Manager", false);
        List<LdifAttrvalSpec> source = [a0];

        // Act.
        var actual = Create("description", [], source);
        source.Add(a1);

        // Assert.
        Assert.AreEqual("description", actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
    }

    /// <summary>
    /// Verifies that calling the constructor with attributes that contain a null element throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesThatContainNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => Create("description", [], [null!]),
        "Expected attributes that contain a null element to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with no attributes returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithEmptyAttributes_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = Create("description", [], []);

        // Assert.
        Assert.AreEqual("description", actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.IsEmpty(actual.Attributes);
    }

    /// <summary>
    /// Verifies that calling the constructor with null attributes throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithNullAttributes_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => Create("description", [], null!),
        "Expected null attributes to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with an OID attribute name and a matching attribute returns the expected
    /// results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOidAttributeName_ReturnsExpectedResults()
    {
        // Arrange.
        var attribute = new LdifAttrvalSpec("2.5.4.3", [], "Alice", false);

        // Act.
        var actual = Create("2.5.4.3", [], [attribute]);

        // Assert.
        Assert.AreEqual("2.5.4.3", actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(attribute, actual.Attributes[0]);
    }

    /// <summary>
    /// Verifies that calling the constructor with an invalid option throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionButInvalid_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => Create("description", ["a_b"], []),
        "Expected an invalid option to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with null options throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => Create("description", null!, []),
        "Expected null options to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with a default immutable array of options returns empty options.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsFromDefaultImmutableArray_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = Create("description", default(ImmutableArray<string>), []);

        // Assert.
        Assert.AreEqual("description", actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.IsEmpty(actual.Attributes);
    }

    /// <summary>
    /// Verifies that calling the constructor with an options collection that is modified afterwards returns the
    /// original options.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsThatAreModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        List<string> source = ["lang-en"];

        // Act.
        var actual = Create("description", source, []);
        source.Add("binary");

        // Assert.
        Assert.AreEqual("description", actual.Name, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Options);
        Assert.AreEqual("lang-en", actual.Options[0], StringComparer.Ordinal);
        Assert.IsEmpty(actual.Attributes);
    }

    /// <summary>
    /// Verifies that calling the constructor with a null option throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionThatIsNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => Create("description", [null!], []),
        "Expected a null option to throw an exception.");

    /// <summary>
    /// Creates the mod-spec entry under test.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">The attribute options.</param>
    /// <param name="attributes">The attribute value specifications.</param>
    /// <returns>The new mod-spec entry.</returns>
    protected abstract T Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes);
}