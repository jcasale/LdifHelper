namespace LdifHelper;

/// <summary>
/// Represents constructor tests for the <see cref="ChangeModDnRecord"/> class.
/// </summary>
[TestClass]
public class ChangeModDnRecordConstructorTests
{
    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/> with all values returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAllValues_ReturnsExpectedResults()
    {
        // Arrange.
        const string distinguishedName = "cn=Alice,dc=example,dc=com";
        const string newRdn = "cn=Alicia";
        const string newSuperior = "ou=People,dc=example,dc=com";
        var control = new LdapControl("1.2.3.4", true, "value", false);

        // Act.
        var actual = new ChangeModDnRecord(distinguishedName, [control], newRdn, true, newSuperior);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Controls);
        Assert.AreSame(control, actual.Controls[0]);
        Assert.AreEqual(newRdn, actual.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(actual.DeleteOldRdn);
        Assert.AreEqual(newSuperior, actual.NewSuperior, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/> with controls but null throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new ChangeModDnRecord("cn=Alice,dc=example,dc=com", null!, "cn=Alicia", true, null),
        "Expected null controls to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/>
    /// with a lazily evaluated sequence of controls returns the expected results.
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
        var actual = new ChangeModDnRecord(distinguishedName, source, "cn=Alicia", true, null);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, actual.Controls);
        Assert.AreSame(c0, actual.Controls[0]);
        Assert.AreSame(c1, actual.Controls[1]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/>
    /// with multiple controls, including a duplicate, keeps their order and returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsInMultipleOrder_ReturnsExpectedResults()
    {
        // Arrange.
        const string distinguishedName = "cn=Alice,dc=example,dc=com";
        var c0 = new LdapControl("1.2.3.4", true, "one", false);
        var c1 = new LdapControl("1.2.3.5", false, "two", false);

        // Act.
        var actual = new ChangeModDnRecord(distinguishedName, [c1, c0, c1], "cn=Alicia", true, null);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, actual.Controls);
        Assert.AreSame(c1, actual.Controls[0]);
        Assert.AreSame(c0, actual.Controls[1]);
        Assert.AreSame(c1, actual.Controls[2]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/>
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
        var actual = new ChangeModDnRecord("cn=Alice,dc=example,dc=com", source, "cn=Alicia", true, null);
        source.Add(c1);

        // Assert.
        Assert.HasCount(1, actual.Controls);
        Assert.AreSame(c0, actual.Controls[0]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/> with a control collection that contains a null element throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsThatContainNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new ChangeModDnRecord("cn=Alice,dc=example,dc=com", [null!], "cn=Alicia", true, null),
        "Expected a control collection that contains a null element to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/>
    /// with a delete old RDN flag returns the expected results.
    /// </summary>
    /// <param name="deleteOldRdn">The delete old RDN flag under test.</param>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void Ctor_WithDeleteOldRdn_ReturnsExpectedResults(bool deleteOldRdn)
    {
        // Arrange.
        const string newRdn = "cn=Alicia";

        // Act.
        var actual = new ChangeModDnRecord("cn=Alice,dc=example,dc=com", [], newRdn, deleteOldRdn, null);

        // Assert.
        Assert.AreEqual(newRdn, actual.NewRdn, StringComparer.Ordinal);
        Assert.AreEqual(deleteOldRdn, actual.DeleteOldRdn);
        Assert.IsNull(actual.NewSuperior);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/> with a whitespace distinguished name throws an exception.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name under test.</param>
    [TestMethod]
    [DataRow(" ")]
    [DataRow("  ")]
    [DataRow("\t")]
    public void Ctor_WithDnAndWhitespace_ShouldThrow(string distinguishedName) => Assert.ThrowsExactly<ArgumentException>(
        () => new ChangeModDnRecord(distinguishedName, [], "cn=Alicia", true, null),
        "Expected a whitespace distinguished name to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/>
    /// with an empty distinguished name returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithDnButEmpty_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new ChangeModDnRecord(string.Empty, [], "cn=Alicia", true, null);

        // Assert.
        Assert.AreEqual(string.Empty, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/> with a null distinguished name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithDnButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new ChangeModDnRecord(null!, [], "cn=Alicia", true, null),
        "Expected a null distinguished name to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/>
    /// with a new RDN that is empty or whitespace throws an exception.
    /// </summary>
    /// <param name="newRdn">The new RDN under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("\t")]
    public void Ctor_WithNewRdnAndEmptyOrWhitespace_ShouldThrow(string newRdn) => Assert.ThrowsExactly<ArgumentException>(
        () => new ChangeModDnRecord("cn=Alice,dc=example,dc=com", [], newRdn, true, null),
        "Expected an empty or whitespace new RDN to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/>
    /// with a new RDN that contains non-ASCII characters returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithNewRdnAndNonAscii_ReturnsExpectedResults()
    {
        // Arrange.
        const string distinguishedName = "cn=Alice,dc=example,dc=com";
        const string newRdn = "cn=José";

        // Act.
        var actual = new ChangeModDnRecord(distinguishedName, [], newRdn, true, null);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Controls);
        Assert.AreEqual(newRdn, actual.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(actual.DeleteOldRdn);
        Assert.IsNull(actual.NewSuperior);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/>
    /// with a new RDN that has surrounding whitespace keeps it unchanged.
    /// </summary>
    [TestMethod]
    public void Ctor_WithNewRdnAndSurroundingWhitespace_ReturnsExpectedResults()
    {
        // Arrange.
        const string distinguishedName = "cn=Alice,dc=example,dc=com";
        const string newRdn = " cn=Alicia ";

        // Act.
        var actual = new ChangeModDnRecord(distinguishedName, [], newRdn, true, null);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Controls);
        Assert.AreEqual(newRdn, actual.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(actual.DeleteOldRdn);
        Assert.IsNull(actual.NewSuperior);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/> with a null new RDN throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithNewRdnButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new ChangeModDnRecord("cn=Alice,dc=example,dc=com", [], null!, true, null),
        "Expected a null new RDN to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/> with a new superior returns the expected results.
    /// </summary>
    /// <param name="newSuperior">The new superior under test.</param>
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("ou=People,dc=example,dc=com")]
    public void Ctor_WithNewSuperior_ReturnsExpectedResults(string? newSuperior)
    {
        // Arrange.
        const string distinguishedName = "cn=Alice,dc=example,dc=com";
        const string newRdn = "cn=Alicia";

        // Act.
        var actual = new ChangeModDnRecord(distinguishedName, [], newRdn, false, newSuperior);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Controls);
        Assert.AreEqual(newRdn, actual.NewRdn, StringComparer.Ordinal);
        Assert.IsFalse(actual.DeleteOldRdn);
        Assert.AreEqual(newSuperior, actual.NewSuperior, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModDnRecord(string, IEnumerable{LdapControl}, string, bool, string)"/> with a whitespace new superior throws an exception.
    /// </summary>
    /// <param name="newSuperior">The new superior under test.</param>
    [TestMethod]
    [DataRow(" ")]
    [DataRow("  ")]
    [DataRow("\t")]
    public void Ctor_WithNewSuperiorAndWhitespace_ShouldThrow(string newSuperior) => Assert.ThrowsExactly<ArgumentException>(
        () => new ChangeModDnRecord("cn=Alice,dc=example,dc=com", [], "cn=Alicia", false, newSuperior),
        "Expected a whitespace new superior to throw an exception.");
}