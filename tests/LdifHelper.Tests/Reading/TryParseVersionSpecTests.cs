namespace LdifHelper.Reading;

using static LdifHelper.Reading.LdifLineParser;

/// <summary>
/// Represents tests for the <see cref="LdifLineParser.TryParseVersionSpec(ReadOnlySpan{char}, out ReadOnlySpan{char}, out string?)"/> method.
/// </summary>
[TestClass]
public sealed class TryParseVersionSpecTests
{
    /// <summary>
    /// Gets the lines that are not valid version specifications paired with their expected error messages.
    /// </summary>
    public static IEnumerable<(string Line, string Error)> VersionSpecInvalidData =>
    [
        ("version:", "The value is empty."),
        ("version: ", "The value is empty."),
        ("version 1", "The line must start with \"version:\"."),
        ("version : 1", "The line must start with \"version:\"."),
        (" version: 1", "The line must start with \"version:\".")
    ];

    /// <summary>
    /// Gets the valid version specification lines paired with their expected version text.
    /// </summary>
    public static IEnumerable<(string Line, string Version)> VersionSpecValidData =>
    [
        ("version: 1", "1"),
        ("version:1", "1"),
        ("version:  1", "1"),
        ("Version: 1", "1"),
        ("VERSION: 1", "1"),
        ("version: 2", "2")
    ];

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseVersionSpec(ReadOnlySpan{char}, out ReadOnlySpan{char}, out string?)"/>
    /// with an empty line throws an exception.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    public void TryParseVersionSpec_WithEmptyLine_ShouldThrow(string? line) => Assert.ThrowsExactly<ArgumentException>(
        () => TryParseVersionSpec(line, out _, out _),
        "Expected an empty or null line to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseVersionSpec(ReadOnlySpan{char}, out ReadOnlySpan{char}, out string?)"/>
    /// with invalid data returns false.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    /// <param name="expected">The expected error message.</param>
    [TestMethod]
    [DynamicData(nameof(VersionSpecInvalidData))]
    public void TryParseVersionSpec_WithInvalidData_ReturnsFalse(string line, string expected)
    {
        // Arrange, Act.
        var actual = TryParseVersionSpec(line, out _, out var error);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreEqual(expected, error, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseVersionSpec(ReadOnlySpan{char}, out ReadOnlySpan{char}, out string?)"/>
    /// with valid data returns the expected results.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    /// <param name="expected">The expected version text.</param>
    [TestMethod]
    [DynamicData(nameof(VersionSpecValidData))]
    public void TryParseVersionSpec_WithValidData_ReturnsExpectedResults(string line, string expected)
    {
        // Arrange, Act.
        var actual = TryParseVersionSpec(line, out var version, out var error);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(expected, version.ToString(), StringComparer.Ordinal);
        Assert.IsNull(error);
    }
}