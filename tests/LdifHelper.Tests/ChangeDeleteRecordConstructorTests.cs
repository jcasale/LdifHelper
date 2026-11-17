namespace LdifHelper;

/// <summary>
/// Represents constructor tests for the <see cref="ChangeDeleteRecord"/> class.
/// </summary>
[TestClass]
public class ChangeDeleteRecordConstructorTests
{
    /// <summary>
    /// Verifies that calling <see cref="ChangeDeleteRecord(string, IEnumerable{LdapControl})"/> with a control returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControl_ReturnsExpectedResults()
    {
        // Arrange.
        const string distinguishedName = "cn=Alice,dc=example,dc=com";
        var control = new LdapControl("1.2.3.4", true, "value", false);

        // Act.
        var actual = new ChangeDeleteRecord(distinguishedName, [control]);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Controls);
        Assert.AreSame(control, actual.Controls[0]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeDeleteRecord(string, IEnumerable{LdapControl})"/> with controls but empty returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsButEmpty_ReturnsExpectedResults()
    {
        // Arrange.
        const string distinguishedName = "cn=Alice,dc=example,dc=com";

        // Act.
        var actual = new ChangeDeleteRecord(distinguishedName, []);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeDeleteRecord(string, IEnumerable{LdapControl})"/> with controls but null throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new ChangeDeleteRecord("cn=Alice,dc=example,dc=com", null!),
        "Expected null controls to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeDeleteRecord(string, IEnumerable{LdapControl})"/> with a lazily evaluated sequence of controls returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        const string distinguishedName = "cn=Alice,dc=example,dc=com";
        var c0 = new LdapControl("1.2.3.4", true, "one", false);
        var c1 = new LdapControl("1.2.3.5", false, "two", false);
        var source = new[] { c0, c1 }.Select(static c => c);

        // Act.
        var actual = new ChangeDeleteRecord(distinguishedName, source);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, actual.Controls);
        Assert.AreSame(c0, actual.Controls[0]);
        Assert.AreSame(c1, actual.Controls[1]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeDeleteRecord(string, IEnumerable{LdapControl})"/> with multiple
    /// controls, including a duplicate, keeps their order and returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsInMultipleOrder_ReturnsExpectedResults()
    {
        // Arrange.
        const string distinguishedName = "cn=Alice,dc=example,dc=com";
        var c0 = new LdapControl("1.2.3.4", true, "one", false);
        var c1 = new LdapControl("1.2.3.5", false, "two", false);

        // Act.
        var actual = new ChangeDeleteRecord(distinguishedName, [c1, c0, c1]);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, actual.Controls);
        Assert.AreSame(c1, actual.Controls[0]);
        Assert.AreSame(c0, actual.Controls[1]);
        Assert.AreSame(c1, actual.Controls[2]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeDeleteRecord(string, IEnumerable{LdapControl})"/> with a controls
    /// collection that is modified afterward returns the original controls.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsThatAreModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        var c0 = new LdapControl("1.2.3.4", true, "one", false);
        var c1 = new LdapControl("1.2.3.5", false, "two", false);
        List<LdapControl> source = [c0];

        // Act.
        var actual = new ChangeDeleteRecord("cn=Alice,dc=example,dc=com", source);
        source.Add(c1);

        // Assert.
        Assert.HasCount(1, actual.Controls);
        Assert.AreSame(c0, actual.Controls[0]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeDeleteRecord(string, IEnumerable{LdapControl})"/> with a control collection that contains a null element throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsThatContainNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new ChangeDeleteRecord("cn=Alice,dc=example,dc=com", [null!]),
        "Expected a control collection that contains a null element to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeDeleteRecord(string, IEnumerable{LdapControl})"/> with a whitespace distinguished name throws an exception.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name under test.</param>
    [TestMethod]
    [DataRow(" ")]
    [DataRow("  ")]
    [DataRow("\t")]
    public void Ctor_WithDnAndWhitespace_ShouldThrow(string distinguishedName) => Assert.ThrowsExactly<ArgumentException>(
        () => new ChangeDeleteRecord(distinguishedName, []),
        "Expected a whitespace distinguished name to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeDeleteRecord(string, IEnumerable{LdapControl})"/> with an empty distinguished name returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithDnButEmpty_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new ChangeDeleteRecord(string.Empty, []);

        // Assert.
        Assert.AreEqual(string.Empty, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeDeleteRecord(string, IEnumerable{LdapControl})"/> with a null distinguished name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithDnButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new ChangeDeleteRecord(null!, []),
        "Expected a null distinguished name to throw an exception.");
}