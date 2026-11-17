namespace LdifHelper.Tests.Constructor;

/// <summary>
/// Represents tests for the internal constructor of <see cref="LdifChangeAddRecord"/> that can allow empty attributes.
/// </summary>
[TestClass]
public sealed class LdifChangeAddRecordInternalConstructorTests
{
    /// <summary>
    /// Verifies that creating a record with attributes when empty attributes are allowed returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAllowEmptyAttributesAndAttributes_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alice", false)], true);

        // Assert.
        Assert.IsEmpty(actual.Controls);
        Assert.HasCount(1, actual.Attributes);
    }

    /// <summary>
    /// Verifies that creating a record with no attributes when empty attributes are allowed returns the expected
    /// results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAllowEmptyAttributesAndNoAttributes_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [new("1.2.3", null)], [], true);

        // Assert.
        Assert.AreEqual("cn=Alice,dc=example,dc=com", actual.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Controls);
        Assert.IsEmpty(actual.Attributes);
    }

    /// <summary>
    /// Verifies that creating a record with a null attribute when empty attributes are allowed throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAllowEmptyAttributesAndNullAttribute_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], [null!], true),
        "Expected a null attribute to throw an exception.");

    /// <summary>
    /// Verifies that creating a record with null attributes when empty attributes are allowed throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAllowEmptyAttributesAndNullAttributes_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], null!, true),
        "Expected null attributes to throw an exception.");

    /// <summary>
    /// Verifies that creating a record with no attributes when empty attributes are not allowed throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithoutAllowEmptyAttributesAndNoAttributes_ShouldThrow() => Assert.ThrowsExactly<ArgumentOutOfRangeException>(
        () => new LdifChangeAddRecord("cn=Alice,dc=example,dc=com", [], [], false),
        "Expected no attributes without the allowance for empty attributes to throw an exception.");
}