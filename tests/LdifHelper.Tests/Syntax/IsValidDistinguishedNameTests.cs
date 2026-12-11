namespace LdifHelper.Syntax;

using static LdifHelper.Syntax.LdifValidator;

/// <summary>
/// Represents tests for the <see cref="LdifValidator.IsValidDistinguishedName(string)"/> method.
/// </summary>
[TestClass]
public sealed class IsValidDistinguishedNameTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifValidator.IsValidDistinguishedName(string)"/> with invalid data returns false.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name under test.</param>
    [TestMethod]
    [DataRow(" ")]
    [DataRow("  ")]
    [DataRow("\t")]
    [DataRow(" \t ")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [DataRow(" \t\n ")]

    // Non-ASCII whitespace.
    [DataRow("\u00A0")]
    [DataRow("\u2003")]
    public void IsValidDistinguishedName_WithInvalidData_ReturnsFalse(string distinguishedName)
    {
        // Arrange, Act.
        var actual = IsValidDistinguishedName(distinguishedName);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValidator.IsValidDistinguishedName(string)"/> with valid data returns true.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow("cn=Alice,dc=example,dc=com")]
    [DataRow(" cn=Alice ")]
    [DataRow("cn=Jos\u00E9")]
    [DataRow("cn=a ")]
    [DataRow("cn=a\n")]
    [DataRow("\u00A0cn=a")]
    public void IsValidDistinguishedName_WithValidData_ReturnsTrue(string distinguishedName)
    {
        // Arrange, Act.
        var actual = IsValidDistinguishedName(distinguishedName);

        // Assert.
        Assert.IsTrue(actual);
    }
}