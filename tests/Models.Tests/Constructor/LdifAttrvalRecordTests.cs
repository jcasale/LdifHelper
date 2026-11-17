namespace LdifHelper.Tests.Constructor;

/// <summary>
/// Represents constructor tests for the <see cref="LdifAttrvalRecord"/> class.
/// </summary>
[TestClass]
public class LdifAttrvalRecordTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord(string, IEnumerable{LdifAttrvalSpec})"/> with attributes but
    /// empty throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesButEmpty_ShouldThrow() => Assert.ThrowsExactly<ArgumentOutOfRangeException>(
        () => new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", []),
        "Expected empty attributes to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord(string, IEnumerable{LdifAttrvalSpec})"/> with attributes but
    /// null throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", null!),
        "Expected null attributes to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord(string, IEnumerable{LdifAttrvalSpec})"/> with a lazily
    /// evaluated sequence of attributes enumerates it once and returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("cn", [], "Alice", false);
        var a1 = new LdifAttrvalSpec("sn", [], "Smith", false);
        var enumerations = 0;

        IEnumerable<LdifAttrvalSpec> Source()
        {
            enumerations++;
            yield return a0;
            yield return a1;
        }

        // Act.
        var actual = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", Source());

        // Assert.
        Assert.AreEqual(1, enumerations);
        Assert.HasCount(2, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord(string, IEnumerable{LdifAttrvalSpec})"/> with multiple
    /// attributes, including a duplicate, keeps their order and returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesInMultipleOrder_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("sn", [], "Smith", false);
        var a1 = new LdifAttrvalSpec("cn", [], "Alice", false);

        // Act.
        var actual = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [a0, a1, a0]);

        // Assert.
        Assert.AreEqual("cn=Alice,dc=example,dc=com", actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
        Assert.AreSame(a0, actual.Attributes[2]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord(string, IEnumerable{LdifAttrvalSpec})"/> with text, URL and
    /// binary attribute values returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesOfTextUrlAndBinaryValues_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("description", [], "Engineer", false);
        var a1 = new LdifAttrvalSpec("jpegPhoto", [], "file:///tmp/photo.jpg", true);
        var a2 = new LdifAttrvalSpec("jpegPhoto", [], [1, 2, 3]);

        // Act.
        var actual = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [a0, a1, a2]);

        // Assert.
        Assert.HasCount(3, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
        Assert.AreSame(a1, actual.Attributes[1]);
        Assert.AreSame(a2, actual.Attributes[2]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord(string, IEnumerable{LdifAttrvalSpec})"/> with an attributes
    /// collection that is modified afterward returns the original attributes.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesThatAreModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        var a0 = new LdifAttrvalSpec("cn", [], "Alice", false);
        var a1 = new LdifAttrvalSpec("sn", [], "Smith", false);
        List<LdifAttrvalSpec> source = [a0];

        // Act.
        var actual = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", source);
        source.Add(a1);

        // Assert.
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(a0, actual.Attributes[0]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord(string, IEnumerable{LdifAttrvalSpec})"/> with an attribute collection that contains a null element throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributesThatContainNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [null!]),
        "Expected an attribute collection that contains a null element to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord(string, IEnumerable{LdifAttrvalSpec})"/> with a whitespace
    /// distinguished name throws an exception.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name under test.</param>
    [TestMethod]
    [DataRow(" ")]
    [DataRow("  ")]
    [DataRow("\t")]
    public void Ctor_WithDnAndWhitespace_ShouldThrow(string distinguishedName) => Assert.ThrowsExactly<ArgumentException>(
        () => new LdifAttrvalRecord(distinguishedName, [new("cn", [], "Alice", false)]),
        "Expected a whitespace distinguished name to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord(string, IEnumerable{LdifAttrvalSpec})"/> with an empty
    /// distinguished name returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithDnButEmpty_ReturnsExpectedResults()
    {
        // Arrange.
        var attribute = new LdifAttrvalSpec("cn", [], "Alice", false);

        // Act.
        var actual = new LdifAttrvalRecord(string.Empty, [attribute]);

        // Assert.
        Assert.AreEqual(string.Empty, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(attribute, actual.Attributes[0]);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord(string, IEnumerable{LdifAttrvalSpec})"/> with a null
    /// distinguished name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithDnButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifAttrvalRecord(null!, [new("cn", [], "Alice", false)]),
        "Expected a null distinguished name to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalRecord(string, IEnumerable{LdifAttrvalSpec})"/> with a single
    /// attribute returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithSingleAttribute_ReturnsExpectedResults()
    {
        // Arrange.
        var attribute = new LdifAttrvalSpec("cn", [], "Alice", false);

        // Act.
        var actual = new LdifAttrvalRecord("cn=Alice,dc=example,dc=com", [attribute]);

        // Assert.
        Assert.AreEqual("cn=Alice,dc=example,dc=com", actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Attributes);
        Assert.AreSame(attribute, actual.Attributes[0]);
    }
}