namespace LdifHelper;

using System.Collections.Immutable;

/// <summary>
/// Represents the constructor tests shared by all types derived from <see cref="ModSpec"/>.
/// </summary>
/// <typeparam name="T">The type of the mod-spec entry under test.</typeparam>
public abstract class ModSpecEntryConstructorTestsBase<T>
    where T : ModSpec
{
    /// <summary>
    /// Verifies that calling the constructor with an attribute that has a different attribute name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndDifferentAttributeName_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => Create("description", [], [new("title", [], "Manager", false)]),
        "Expected an attribute with a different attribute name than the mod-spec to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has a different attribute name in the second position throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndDifferentAttributeNameInSecondPosition_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => Create(
            "description",
            [],
            [new("description", [], "Engineer", false), new("title", [], "Manager", false)]),
        "Expected a second attribute with a different attribute name than the mod-spec to throw an exception.");

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has different options returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndDifferentOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "description";
        const string option = "lang-en";
        var attribute = new AttrvalSpec(name, ["lang-fr"], "Ingenieur", false);

        // Act.
        var actual = Create(name, [option], [attribute]);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Options);
        Assert.AreEqual(option, actual.Options[0], StringComparer.Ordinal);
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(attribute, actual.Attributes[0]);
    }

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has different options in the second position returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndDifferentOptionsInSecondPosition_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "description";
        const string option = "lang-en";
        var a0 = new AttrvalSpec(name, [option], "Engineer", false);
        var a1 = new AttrvalSpec(name, ["lang-fr"], "Ingenieur", false);

        // Act.
        var actual = Create(name, [option], [a0, a1]);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Options);
        Assert.AreEqual(option, actual.Options[0], StringComparer.Ordinal);
        Assert.HasCount(2, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
    }

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has a subset of the options returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndOptionsThatAreSubset_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "description";
        const string option0 = "lang-en";
        const string option1 = "binary";
        var attribute = new AttrvalSpec(name, [option0], "Engineer", false);

        // Act.
        var actual = Create(name, [option0, option1], [attribute]);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.HasCount(2, actual.Options);
        Assert.AreEqual(option0, actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual(option1, actual.Options[1], StringComparer.Ordinal);
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(attribute, actual.Attributes[0]);
    }

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has a superset of the options returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndOptionsThatAreSuperset_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "description";
        const string option = "lang-en";
        var attribute = new AttrvalSpec(name, [option, "binary"], "Engineer", false);

        // Act.
        var actual = Create(name, [option], [attribute]);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Options);
        Assert.AreEqual(option, actual.Options[0], StringComparer.Ordinal);
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(attribute, actual.Attributes[0]);
    }

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has options with a different duplicate count returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndOptionsWithDifferentDuplicateCount_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "description";
        const string option = "lang-en";
        var attribute = new AttrvalSpec(name, [option], "Engineer", false);

        // Act.
        var actual = Create(name, [option, option], [attribute]);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.HasCount(2, actual.Options);
        Assert.AreEqual(option, actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual(option, actual.Options[1], StringComparer.Ordinal);
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(attribute, actual.Attributes[0]);
    }

    /// <summary>
    /// Verifies that calling the constructor with an attribute that has the same attribute name and options ignoring case and order returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndSameAttributeNameAndOptionsIgnoringCaseAndOrder_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "description";
        const string option0 = "lang-en";
        const string option1 = "en-us";
        var attribute = new AttrvalSpec("DESCRIPTION", ["EN-US", option0], "Engineer", false);

        // Act.
        var actual = Create(name, [option0, option1], [attribute]);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.HasCount(2, actual.Options);
        Assert.AreEqual(option0, actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual(option1, actual.Options[1], StringComparer.Ordinal);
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
    /// Verifies that calling the constructor with attributes that each have different options returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesAndEachWithDifferentOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "givenName";
        var a0 = new AttrvalSpec(name, ["lang-en"], "Sonia", false);
        var a1 = new AttrvalSpec(name, ["lang-en-in"], "Soniya", false);

        // Act.
        var actual = Create(name, [], [a0, a1]);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.HasCount(2, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
    }

    /// <summary>
    /// Verifies that calling the constructor with a lazily evaluated sequence of attributes returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "description";
        var a0 = new AttrvalSpec(name, [], "Engineer", false);
        var a1 = new AttrvalSpec(name, [], "Manager", false);
        var source = new[] { a0, a1 }.Select(static a => a);

        // Act.
        var actual = Create(name, [], source);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.HasCount(2, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
    }

    /// <summary>
    /// Verifies that calling the constructor with multiple attributes, including a duplicate, keeps their order and returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesIncludingDuplicate_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "description";
        var a0 = new AttrvalSpec(name, [], "Manager", false);
        var a1 = new AttrvalSpec("DESCRIPTION", [], "Engineer", false);

        // Act.
        var actual = Create(name, [], [a0, a1, a0]);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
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
        const string name = "jpegPhoto";
        var a0 = new AttrvalSpec(name, [], [1, 2, 3]);
        var a1 = new AttrvalSpec(name, [], "file:///tmp/photo.jpg", true);

        // Act.
        var actual = Create(name, [], [a0, a1]);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.HasCount(2, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
    }

    /// <summary>
    /// Verifies that calling the constructor with an attributes collection that is modified afterwards returns the original attributes.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesThatAreModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "description";
        var a0 = new AttrvalSpec(name, [], "Engineer", false);
        var a1 = new AttrvalSpec(name, [], "Manager", false);
        List<AttrvalSpec> source = [a0];

        // Act.
        var actual = Create(name, [], source);
        source.Add(a1);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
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
        // Arrange.
        const string name = "description";

        // Act.
        var actual = Create(name, [], []);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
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
    /// Verifies that calling the constructor with an OID attribute name and a matching attribute returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOidAttributeName_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "2.5.4.3";
        var attribute = new AttrvalSpec(name, [], "Alice", false);

        // Act.
        var actual = Create(name, [], [attribute]);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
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
        // Arrange.
        const string name = "description";

        // Act.
        var actual = Create(name, default(ImmutableArray<string>), []);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.IsEmpty(actual.Attributes);
    }

    /// <summary>
    /// Verifies that calling the constructor with an options collection that is modified afterwards returns the original options.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsThatAreModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "description";
        const string option = "lang-en";
        List<string> source = [option];

        // Act.
        var actual = Create(name, source, []);
        source.Add("binary");

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Options);
        Assert.AreEqual(option, actual.Options[0], StringComparer.Ordinal);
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
    protected abstract T Create(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes);
}