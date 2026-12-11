namespace LdifHelper.Syntax;

using static LdifHelper.Syntax.LdifValidator;

/// <summary>
/// Represents tests for the <see cref="LdifValidator.IsValidOption(string)"/> method.
/// </summary>
[TestClass]
public sealed class IsValidOptionTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifValidator.IsValidOption(string)"/> with invalid data returns false.
    /// </summary>
    /// <param name="option">The option under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("lang en")]
    [DataRow("lang_en")]
    [DataRow("lang;en")]
    [DataRow("lang:en")]
    [DataRow("\u00E9")]
    [DataRow("lang.en")]

    // Trailing and leading whitespace.
    [DataRow("lang-en\n")]
    [DataRow("lang-en ")]
    [DataRow(" lang-en")]

    // Non-ASCII digits.
    [DataRow("\u0663")]
    [DataRow("lang-\u0663")]
    public void IsValidOption_WithInvalidData_ReturnsFalse(string option)
    {
        // Arrange, Act.
        var actual = IsValidOption(option);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValidator.IsValidOption(string)"/> with valid data returns true.
    /// </summary>
    /// <param name="option">The option under test.</param>
    [TestMethod]
    [DataRow("binary")]
    [DataRow("lang-en")]
    [DataRow("1")]
    [DataRow("-")]
    [DataRow("A1-b2")]
    public void IsValidOption_WithValidData_ReturnsTrue(string option)
    {
        // Arrange, Act.
        var actual = IsValidOption(option);

        // Assert.
        Assert.IsTrue(actual);
    }
}