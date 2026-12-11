namespace LdifHelper.Syntax;

using static LdifHelper.Syntax.LdifValidator;

/// <summary>
/// Represents tests for the <see cref="LdifValidator.IsValidAttributeName(string)"/> method.
/// </summary>
[TestClass]
public sealed class IsValidAttributeNameTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifValidator.IsValidAttributeName(string)"/> with invalid data returns false.
    /// </summary>
    /// <param name="name">The attribute name under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow("-cn")]
    [DataRow("c n")]
    [DataRow("c_n")]
    [DataRow("cn:")]
    [DataRow("cn;lang-en")]
    [DataRow("\u00E9mail")]
    [DataRow("1.")]
    [DataRow("1..2")]
    [DataRow("1.a")]
    [DataRow("a.b")]
    [DataRow("1a")]
    [DataRow("1.2.")]

    // Trailing and leading whitespace.
    [DataRow("cn ")]
    [DataRow(" cn")]
    [DataRow("cn\n")]
    [DataRow("cn\t")]

    // Non-ASCII digits.
    [DataRow("\u0663cn")]
    [DataRow("cn\u0663")]
    [DataRow("\u0663")]
    [DataRow("\u0661.\u0662")]
    public void IsValidAttributeName_WithInvalidData_ReturnsFalse(string name)
    {
        // Arrange, Act.
        var actual = IsValidAttributeName(name);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValidator.IsValidAttributeName(string)"/> with valid data returns true.
    /// </summary>
    /// <param name="name">The attribute name under test.</param>
    [TestMethod]
    [DataRow("c")]
    [DataRow("cn")]
    [DataRow("objectClass")]
    [DataRow("x-custom-1")]
    [DataRow("2")]
    [DataRow("2.5.4.3")]
    public void IsValidAttributeName_WithValidData_ReturnsTrue(string name)
    {
        // Arrange, Act.
        var actual = IsValidAttributeName(name);

        // Assert.
        Assert.IsTrue(actual);
    }
}