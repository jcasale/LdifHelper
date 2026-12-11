namespace LdifHelper.Syntax;

using static LdifHelper.Syntax.LdifValidator;

/// <summary>
/// Represents tests for the <see cref="LdifValidator.IsValidVersion(ReadOnlySpan{char})"/> method.
/// </summary>
[TestClass]
public sealed class IsValidVersionTests
{
    /// <summary>
    /// Gets the version values that are not valid, including empty text.
    /// </summary>
    public static IEnumerable<string> VersionInvalidData =>
    [
        string.Empty,
        "0",
        "2",
        "1.0",
        "a",
        "+1",
        "01",
        " 1",
        "1 ",
        "11",
        "1\n",
        "\n1",
        "1\t",

        // Non-ASCII digits.
        "\u0661",
        "\uFF11"
    ];

    /// <summary>
    /// Verifies that calling <see cref="LdifValidator.IsValidVersion(ReadOnlySpan{char})"/> with invalid data returns false.
    /// </summary>
    /// <param name="version">The version-number under test.</param>
    [TestMethod]
    [DynamicData(nameof(VersionInvalidData))]
    public void IsValidVersion_WithInvalidData_ReturnsFalse(string version)
    {
        // Arrange, Act.
        var actual = IsValidVersion(version);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValidator.IsValidVersion(ReadOnlySpan{char})"/> with valid data returns true.
    /// </summary>
    [TestMethod]
    public void IsValidVersion_WithValidData_ReturnsTrue()
    {
        // Arrange.
        ReadOnlySpan<char> value = "1";

        // Act.
        var actual = IsValidVersion(value);

        // Assert.
        Assert.IsTrue(actual);
    }
}