namespace LdifHelper;

/// <summary>
/// Represents tests for the <see cref="ArgumentException"/> extension members in <see cref="ExceptionExtensions"/>.
/// </summary>
[TestClass]
public sealed class ArgumentExceptionExtensionsTests
{
    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfAnyNull"/> with a collection that contains a null element throws an exception.
    /// </summary>
    [TestMethod]
    public void ThrowIfAnyNull_WithNullElement_ShouldThrow()
    {
        // Arrange.
        string?[] items = ["a", null, "b"];
        const string expected = $"The collection cannot contain a null element. (Parameter '{nameof(items)}')";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentException>(
            () => ArgumentException.ThrowIfAnyNull(items),
            "Expected a collection that contains a null element to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(items), actual.ParamName, StringComparer.Ordinal);
        Assert.AreEqual(expected, actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfAnyNull"/> with a parameter name reports that name instead of the argument expression.
    /// </summary>
    [TestMethod]
    public void ThrowIfAnyNull_WithNullElementAndParameterName_ShouldReportParameterName()
    {
        // Arrange.
        const string parameterName = "attributes";
        const string expected = $"The collection cannot contain a null element. (Parameter '{parameterName}')";
        string?[] items = ["a", null];

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentException>(
            () => ArgumentException.ThrowIfAnyNull(items, parameterName),
            "Expected a collection that contains a null element to throw an exception.");

        // Assert.
        Assert.AreEqual(parameterName, actual.ParamName, StringComparer.Ordinal);
        Assert.AreEqual(expected, actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfAnyNull"/> with a collection that contains no null elements does not throw.
    /// </summary>
    [TestMethod]
    public void ThrowIfAnyNull_WithoutNullElements_ReturnsNormally()
    {
        // Arrange.
        string[] items = ["a", "b"];

        // Act.
        ArgumentException.ThrowIfAnyNull(items);
        ArgumentException.ThrowIfAnyNull<string>([], nameof(items));

        // Assert.
        Assert.HasCount(2, items);
        Assert.AreAllNotNull(items);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidAttributeName"/> with an invalid attribute name that starts with a digit throws the ldap-oid exception.
    /// </summary>
    /// <param name="name">The attribute name under test.</param>
    [TestMethod]
    [DataRow("1a")]
    [DataRow("1.")]
    [DataRow("1..2")]
    public void ThrowIfInvalidAttributeName_WithDigitFirstButInvalidOid_ShouldThrowOidMessage(string name)
    {
        // Arrange.
        var expected = $"The ldap-oid \"{name}\" must consist of groups of DIGIT characters";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentException>(
            () => ArgumentException.ThrowIfInvalidAttributeName(name),
            "Expected an attribute name that starts with a digit and is not an ldap-oid to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(name), actual.ParamName, StringComparer.Ordinal);
        Assert.StartsWith(expected, actual.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidAttributeName"/> with an invalid attribute name throws an exception.
    /// </summary>
    /// <param name="name">The attribute name under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("a b")]
    [DataRow("a_b")]
    [DataRow("-a")]
    [DataRow("a;b")]
    [DataRow("é")]
    public void ThrowIfInvalidAttributeName_WithInvalidName_ShouldThrow(string name)
    {
        // Arrange.
        var expected = $"The attribute name \"{name}\" must be an ldap-oid, or start with an ALPHA character";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentException>(
            () => ArgumentException.ThrowIfInvalidAttributeName(name),
            "Expected an invalid attribute name to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(name), actual.ParamName, StringComparer.Ordinal);
        Assert.StartsWith(expected, actual.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidAttributeName"/> without a parameter name reports the name of the argument expression.
    /// </summary>
    [TestMethod]
    public void ThrowIfInvalidAttributeName_WithNoParameterName_ShouldReportArgumentExpression()
    {
        // Arrange.
        const string attributeName = "a b";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentException>(
            () => ArgumentException.ThrowIfInvalidAttributeName(attributeName),
            "Expected an invalid attribute name to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(attributeName), actual.ParamName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidAttributeName"/> with a valid attribute name does not throw.
    /// </summary>
    /// <param name="name">The attribute name under test.</param>
    [TestMethod]
    [DataRow("a")]
    [DataRow("cn")]
    [DataRow("a-1")]
    [DataRow("A1-b")]
    [DataRow("0")]
    [DataRow("1.2.3.4")]
    public void ThrowIfInvalidAttributeName_WithValidName_ReturnsNormally(string name)
    {
        // Arrange, Act.
        ArgumentException.ThrowIfInvalidAttributeName(name);

        // Assert.
        Assert.IsNotEmpty(name);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidDistinguishedName"/> without a parameter name reports the name of the argument expression.
    /// </summary>
    [TestMethod]
    public void ThrowIfInvalidDistinguishedName_WithNoParameterName_ShouldReportArgumentExpression()
    {
        // Arrange.
        const string dn = " ";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentException>(
            () => ArgumentException.ThrowIfInvalidDistinguishedName(dn),
            "Expected a whitespace distinguished name to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(dn), actual.ParamName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidDistinguishedName"/> with a valid name does not throw.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow("cn=Alice,dc=example,dc=com")]
    [DataRow(" cn=Alice ")]
    public void ThrowIfInvalidDistinguishedName_WithValidName_ReturnsNormally(string distinguishedName)
    {
        // Arrange, Act.
        ArgumentException.ThrowIfInvalidDistinguishedName(distinguishedName);

        // Assert.
        Assert.IsNotNull(distinguishedName);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidDistinguishedName"/> with a name that consists only of whitespace throws an exception.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name under test.</param>
    [TestMethod]
    [DataRow(" ")]
    [DataRow("  ")]
    [DataRow("\t")]
    [DataRow(" \t ")]
    public void ThrowIfInvalidDistinguishedName_WithWhitespaceName_ShouldThrow(string distinguishedName)
    {
        // Arrange.
        var expected = $"The distinguished name cannot consist only of white-space characters. (Parameter '{nameof(distinguishedName)}')";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentException>(
            () => ArgumentException.ThrowIfInvalidDistinguishedName(distinguishedName),
            "Expected a whitespace distinguished name to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(distinguishedName), actual.ParamName, StringComparer.Ordinal);
        Assert.AreEqual(expected, actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidOid"/> with an invalid ldap-oid throws an exception.
    /// </summary>
    /// <param name="oid">The ldap-oid under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("a")]
    [DataRow("1.")]
    [DataRow(".1")]
    [DataRow("1..2")]
    [DataRow("1.a")]
    [DataRow(" 1.2")]
    [DataRow("1.2 ")]
    [DataRow("1.2\n")]
    public void ThrowIfInvalidOid_WithInvalidOid_ShouldThrow(string oid)
    {
        // Arrange.
        var expected = $"The ldap-oid \"{oid}\" must consist of groups of DIGIT characters";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentException>(
            () => ArgumentException.ThrowIfInvalidOid(oid),
            "Expected an invalid ldap-oid to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(oid), actual.ParamName, StringComparer.Ordinal);
        Assert.StartsWith(expected, actual.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidOid"/> without a parameter name reports the name of the argument expression.
    /// </summary>
    [TestMethod]
    public void ThrowIfInvalidOid_WithNoParameterName_ShouldReportArgumentExpression()
    {
        // Arrange.
        const string controlType = "abc";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentException>(
            () => ArgumentException.ThrowIfInvalidOid(controlType),
            "Expected an invalid ldap-oid to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(controlType), actual.ParamName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidOid"/> with a valid ldap-oid does not throw.
    /// </summary>
    /// <param name="oid">The ldap-oid under test.</param>
    [TestMethod]
    [DataRow("0")]
    [DataRow("1")]
    [DataRow("01.2")]
    [DataRow("1.2.840.113556.1.4.805")]
    public void ThrowIfInvalidOid_WithValidOid_ReturnsNormally(string oid)
    {
        // Arrange, Act.
        ArgumentException.ThrowIfInvalidOid(oid);

        // Assert.
        Assert.IsNotEmpty(oid);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidOption"/> with an invalid option throws an exception.
    /// </summary>
    /// <param name="option">The option under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("a b")]
    [DataRow("a_b")]
    [DataRow("a;b")]
    [DataRow("é")]
    public void ThrowIfInvalidOption_WithInvalidOption_ShouldThrow(string option)
    {
        // Arrange.
        var expected = $"The option \"{option}\" must be non-empty and contain only ALPHA, DIGIT or \"-\" characters. (Parameter '{nameof(option)}')";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentException>(
            () => ArgumentException.ThrowIfInvalidOption(option),
            "Expected an invalid option to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(option), actual.ParamName, StringComparer.Ordinal);
        Assert.AreEqual(expected, actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidOption"/> without a parameter name reports the name of the argument expression.
    /// </summary>
    [TestMethod]
    public void ThrowIfInvalidOption_WithNoParameterName_ShouldReportArgumentExpression()
    {
        // Arrange.
        const string languageTag = "a b";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentException>(
            () => ArgumentException.ThrowIfInvalidOption(languageTag),
            "Expected an invalid option to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(languageTag), actual.ParamName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ExceptionExtensions.ThrowIfInvalidOption"/> with a valid option does not throw.
    /// </summary>
    /// <param name="option">The option under test.</param>
    [TestMethod]
    [DataRow("a")]
    [DataRow("1")]
    [DataRow("lang-en")]
    [DataRow("-")]
    public void ThrowIfInvalidOption_WithValidOption_ReturnsNormally(string option)
    {
        // Arrange, Act.
        ArgumentException.ThrowIfInvalidOption(option);

        // Assert.
        Assert.IsNotEmpty(option);
    }
}