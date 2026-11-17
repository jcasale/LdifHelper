namespace LdifHelper.Tests.Constructor;

/// <summary>
/// Represents constructor tests for the <see cref="LdifChangeAddRecord"/> class.
/// </summary>
[TestClass]
public class LdifChangeAddRecordTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with an attribute and a control returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeAndControl_ReturnsExpectedResults()
    {
        // Arrange.
        var control = new LdapControl("1.2.3.4", true, "value", false);
        var attribute = new LdifAttrvalSpec("cn", [], "Alice", false);

        // Act.
        var actual = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [control], [attribute]);

        // Assert.
        Assert.AreEqual("cn=Alice,dc=example,dc=com", actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Controls);
        Assert.AreSame(control, actual.Controls[0]);
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(attribute, actual.Attributes[0]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with attributes but empty throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesButEmpty_ShouldThrow() => Assert.ThrowsExactly<ArgumentOutOfRangeException>(
        () => new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], []),
        "Expected empty attributes to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with attributes but null throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], null!),
        "Expected null attributes to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with a lazily evaluated sequence of attributes returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("cn", [], "Alice", false);
        var a1 = new LdifAttrvalSpec("sn", [], "Smith", false);
        var source = new[] { a0, a1 }.Select(static a => a);

        // Act.
        var actual = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], source);

        // Assert.
        Assert.HasCount(2, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with multiple attributes keeps their order and returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesInMultipleOrder_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("sn", [], "Smith", false);
        var a1 = new LdifAttrvalSpec("cn", [], "Alice", false);
        var a2 = new LdifAttrvalSpec("jpegPhoto", [], [1, 2, 3]);

        // Act.
        var actual = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], [a0, a1, a2, a0]);

        // Assert.
        Assert.HasCount(4, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
        Assert.AreSame(a2, actual.Attributes[2]);
        Assert.AreSame(a0, actual.Attributes[3]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with text, URL and binary attribute values returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesOfTextUrlAndBinaryValues_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("description", [], "Engineer", false);
        var a1 = new LdifAttrvalSpec("jpegPhoto", [], "file:///tmp/photo.jpg", true);
        var a2 = new LdifAttrvalSpec("jpegPhoto", [], [1, 2, 3]);

        // Act.
        var actual = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], [a0, a1, a2]);

        // Assert.
        Assert.HasCount(3, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
        Assert.AreSame(a2, actual.Attributes[2]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with an attributes collection that is modified afterward returns the original attributes.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesThatAreModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("cn", [], "Alice", false);
        var a1 = new LdifAttrvalSpec("sn", [], "Smith", false);
        List<LdifAttrvalSpec> source = [a0];

        // Act.
        var actual = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], source);
        source.Add(a1);

        // Assert.
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/> with an attribute collection that contains a null element throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesThatContainNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], [null!]),
        "Expected an attribute collection that contains a null element to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with controls but null throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", null!, [new("cn", [], "Alice", false)]),
        "Expected null controls to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with a lazily evaluated sequence of controls returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        var c0 = new LdapControl("1.2.3.4", true, "one", false);
        var c1 = new LdapControl("1.2.3.5", false, "two", false);
        var source = new[] { c0, c1 }.Select(static c => c);

        // Act.
        var actual = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", source, [new("cn", [], "Alice", false)]);

        // Assert.
        Assert.AreEqual("cn=Alice,dc=example,dc=com", actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, actual.Controls);
        Assert.AreSame(c0, actual.Controls[0]);
        Assert.AreSame(c1, actual.Controls[1]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with multiple controls, including a duplicate, keeps their order and returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsInMultipleOrder_ReturnsExpectedResults()
    {
        // Arrange.
        var c0 = new LdapControl("1.2.3.4", true, "one", false);
        var c1 = new LdapControl("1.2.3.5", false, "two", false);

        // Act.
        var actual = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [c1, c0, c1], [new("cn", [], "Alice", false)]);

        // Assert.
        Assert.AreEqual("cn=Alice,dc=example,dc=com", actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, actual.Controls);
        Assert.AreSame(c1, actual.Controls[0]);
        Assert.AreSame(c0, actual.Controls[1]);
        Assert.AreSame(c1, actual.Controls[2]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with a controls collection that is modified afterward returns the original controls.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsThatAreModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        var c0 = new LdapControl("1.2.3.4", true, "one", false);
        var c1 = new LdapControl("1.2.3.5", false, "two", false);
        List<LdapControl> source = [c0];

        // Act.
        var actual = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", source, [new("cn", [], "Alice", false)]);
        source.Add(c1);

        // Assert.
        Assert.HasCount(1, actual.Controls);
        Assert.AreSame(c0, actual.Controls[0]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/> with a control collection that contains a null element throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsThatContainNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [null!], [new("cn", [], "Alice", false)]),
        "Expected a control collection that contains a null element to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with a whitespace distinguished name throws an exception.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name under test.</param>
    [TestMethod]
    [DataRow(" ")]
    [DataRow("  ")]
    [DataRow("\t")]
    public void Ctor_WithDnAndWhitespace_ShouldThrow(string distinguishedName) => Assert.ThrowsExactly<ArgumentException>(
        () => new LdifChangeAddRecord(distinguishedName, [], [new("cn", [], "Alice", false)]),
        "Expected a whitespace distinguished name to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with an empty distinguished name returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithDnButEmpty_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdifChangeAddRecord(string.Empty, [], [new("cn", [], "Alice", false)]);

        // Assert.
        Assert.AreEqual(string.Empty, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifChangeAddRecord(string, IEnumerable{LdapControl}, IEnumerable{LdifAttrvalSpec})"/>
    /// with a null distinguished name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithDnButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifChangeAddRecord(null!, [], [new("cn", [], "Alice", false)]),
        "Expected a null distinguished name to throw an exception.");
}