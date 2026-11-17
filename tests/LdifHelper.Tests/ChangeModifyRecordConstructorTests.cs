namespace LdifHelper;

/// <summary>
/// Represents constructor tests for the <see cref="ChangeModifyRecord"/> class.
/// </summary>
[TestClass]
public class ChangeModifyRecordConstructorTests
{
    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/> with changes but empty returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithChangesButEmpty_ReturnsExpectedResults()
    {
        // Arrange.
        const string distinguishedName = "cn=Alice,dc=example,dc=com";

        // Act.
        var actual = new ChangeModifyRecord(distinguishedName, [], []);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Controls);
        Assert.IsEmpty(actual.Changes);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/> with changes but null throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithChangesButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], null!),
        "Expected null changes to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/>
    /// with a lazily evaluated sequence of changes returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithChangesFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        var ch0 = new ModSpecAddEntry("description", [], [new("description", [], "Engineer", false)]);
        var ch1 = new ModSpecDeleteEntry("title", [], []);
        var source = new ModSpec[] { ch0, ch1 }.Select(static c => c);

        // Act.
        var actual = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], source);

        // Assert.
        Assert.HasCount(2, actual.Changes);
        Assert.AreSame(ch0, actual.Changes[0]);
        Assert.AreSame(ch1, actual.Changes[1]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/>
    /// with mixed add, delete and replace changes keeps their order and returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithChangesInMultipleOrder_ReturnsExpectedResults()
    {
        // Arrange.
        var ch0 = new ModSpecReplaceEntry("mail", [], [new("mail", [], "alice@example.com", false)]);
        var ch1 = new ModSpecAddEntry("description", [], [new("description", [], "Engineer", false)]);
        var ch2 = new ModSpecDeleteEntry("title", [], []);

        // Act.
        var actual = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [ch0, ch1, ch2]);

        // Assert.
        Assert.HasCount(3, actual.Changes);
        Assert.AreSame(ch0, actual.Changes[0]);
        Assert.AreSame(ch1, actual.Changes[1]);
        Assert.AreSame(ch2, actual.Changes[2]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/>
    /// with duplicate changes keeps both and returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithChangesThatAreDuplicated_ReturnsExpectedResults()
    {
        // Arrange.
        var change = new ModSpecDeleteEntry("title", [], []);

        // Act.
        var actual = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [change, change]);

        // Assert.
        Assert.HasCount(2, actual.Changes);
        Assert.AreSame(change, actual.Changes[0]);
        Assert.AreSame(change, actual.Changes[1]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/>
    /// with a changes collection that is modified afterward returns the original changes.
    /// </summary>
    [TestMethod]
    public void Ctor_WithChangesThatAreModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        var ch0 = new ModSpecDeleteEntry("title", [], []);
        var ch1 = new ModSpecDeleteEntry("mail", [], []);
        List<ModSpec> source = [ch0];

        // Act.
        var actual = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], source);
        source.Add(ch1);

        // Assert.
        Assert.HasCount(1, actual.Changes);
        Assert.AreSame(ch0, actual.Changes[0]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/> with a change collection that contains a null element throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithChangesThatContainNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [], [null!]),
        "Expected a change collection that contains a null element to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/>
    /// with a control and a change returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlAndChange_ReturnsExpectedResults()
    {
        // Arrange.
        const string distinguishedName = "cn=Alice,dc=example,dc=com";
        var control = new LdapControl("1.2.3.4", true, "value", false);
        var change = new ModSpecAddEntry("description", [], [new("description", [], "Engineer", false)]);

        // Act.
        var actual = new ChangeModifyRecord(distinguishedName, [control], [change]);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Controls);
        Assert.AreSame(control, actual.Controls[0]);
        Assert.HasCount(1, actual.Changes);
        Assert.AreSame(change, actual.Changes[0]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/> with controls but null throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new ChangeModifyRecord("cn=Alice,dc=example,dc=com", null!, []),
        "Expected null controls to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/>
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
        var actual = new ChangeModifyRecord(distinguishedName, source, []);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, actual.Controls);
        Assert.AreSame(c0, actual.Controls[0]);
        Assert.AreSame(c1, actual.Controls[1]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/>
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
        var actual = new ChangeModifyRecord(distinguishedName, [c1, c0, c1], []);

        // Assert.
        Assert.AreEqual(distinguishedName, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, actual.Controls);
        Assert.AreSame(c1, actual.Controls[0]);
        Assert.AreSame(c0, actual.Controls[1]);
        Assert.AreSame(c1, actual.Controls[2]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/>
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
        var actual = new ChangeModifyRecord("cn=Alice,dc=example,dc=com", source, []);
        source.Add(c1);

        // Assert.
        Assert.HasCount(1, actual.Controls);
        Assert.AreSame(c0, actual.Controls[0]);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/> with a control collection that contains a null element throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithControlsThatContainNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new ChangeModifyRecord("cn=Alice,dc=example,dc=com", [null!], []),
        "Expected a control collection that contains a null element to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/> with a whitespace distinguished name throws an exception.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name under test.</param>
    [TestMethod]
    [DataRow(" ")]
    [DataRow("  ")]
    [DataRow("\t")]
    public void Ctor_WithDnAndWhitespace_ShouldThrow(string distinguishedName) => Assert.ThrowsExactly<ArgumentException>(
        () => new ChangeModifyRecord(distinguishedName, [], []),
        "Expected a whitespace distinguished name to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/>
    /// with an empty distinguished name returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithDnButEmpty_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new ChangeModifyRecord(string.Empty, [], []);

        // Assert.
        Assert.AreEqual(string.Empty, actual.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChangeModifyRecord(string, IEnumerable{LdapControl}, IEnumerable{ModSpec})"/> with a null distinguished name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithDnButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new ChangeModifyRecord(null!, [], []),
        "Expected a null distinguished name to throw an exception.");
}