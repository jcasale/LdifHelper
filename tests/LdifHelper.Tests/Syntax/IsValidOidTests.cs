namespace LdifHelper.Syntax;

using static LdifHelper.Syntax.LdifValidator;

/// <summary>
/// Represents tests for the <see cref="LdifValidator.IsValidOid(string)"/> method.
/// </summary>
[TestClass]
public sealed class IsValidOidTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifValidator.IsValidOid(string)"/> with invalid data returns false.
    /// </summary>
    /// <param name="oid">The ldap-oid under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(".")]
    [DataRow(".1")]
    [DataRow("1.")]
    [DataRow("1..2")]
    [DataRow("1.2.")]
    [DataRow("a")]
    [DataRow("1.a")]
    [DataRow("1 2")]
    [DataRow("1.2:3")]
    [DataRow("-1")]
    [DataRow("1.2.3.")]
    [DataRow("1,2")]

    // Trailing and leading whitespace.
    [DataRow("1.2\n")]
    [DataRow("1.2 ")]
    [DataRow(" 1.2")]
    [DataRow("1.2\t")]

    // Non-ASCII digits.
    [DataRow("\u0661.\u0662")]
    [DataRow("1.\u0662")]
    public void IsValidOid_WithInvalidData_ReturnsFalse(string oid)
    {
        // Arrange, Act.
        var actual = IsValidOid(oid);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValidator.IsValidOid(string)"/> with valid data returns true.
    /// </summary>
    /// <param name="oid">The ldap-oid under test.</param>
    [TestMethod]
    [DataRow("0")]
    [DataRow("1")]
    [DataRow("2.5")]
    [DataRow("2.5.4.3")]
    [DataRow("1.3.6.1.4.1.4203.1.5.1")]
    [DataRow("01.002")]
    public void IsValidOid_WithValidData_ReturnsTrue(string oid)
    {
        // Arrange, Act.
        var actual = IsValidOid(oid);

        // Assert.
        Assert.IsTrue(actual);
    }
}