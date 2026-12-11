namespace LdifHelper.Reading;

using static LdifHelper.Reading.LdifLineParser;

/// <summary>
/// Represents tests for the <see cref="LdifLineParser.TryParseDnSpec(ReadOnlySpan{char}, out string, out bool, out string?)"/> method.
/// </summary>
[TestClass]
public sealed class TryParseDnSpecTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseDnSpec(ReadOnlySpan{char}, out string, out bool, out string?)"/>
    /// with a DN and an empty value returns an empty string.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    /// <param name="expectedIsEncoded">A value indicating whether the DN is expected to be Base64-encoded.</param>
    [TestMethod]
    [DataRow("dn:", false)]
    [DataRow("dn: ", false)]
    [DataRow("dn:  ", false)]
    [DataRow("dn::", true)]
    [DataRow("dn:: ", true)]
    [DataRow("dn::  ", true)]
    public void TryParseDnSpec_WithDnAndEmptyValue_ReturnsEmptyString(string line, bool expectedIsEncoded)
    {
        // Act.
        var actual = TryParseDnSpec(line, out var distinguishedName, out var isEncoded, out var error);

        // Assert.
        Assert.IsTrue(actual);
        Assert.IsNull(error);
        Assert.AreEqual(string.Empty, distinguishedName, StringComparer.Ordinal);
        Assert.AreEqual(expectedIsEncoded, isEncoded);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseDnSpec(ReadOnlySpan{char}, out string, out bool, out string?)"/>
    /// with a DN in Base64 form returns the expected results.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    /// <param name="expected">The expected parsed value.</param>
    [TestMethod]
    [DataRow("dn::Y249SmFuZSBEb2Usb3U9VXNlcnMsZGM9ZXhhbXBsZSxkYz1jb20=", "Y249SmFuZSBEb2Usb3U9VXNlcnMsZGM9ZXhhbXBsZSxkYz1jb20=")]
    [DataRow("dn:: Y249SmFuZSBEb2Usb3U9VXNlcnMsZGM9ZXhhbXBsZSxkYz1jb20=", "Y249SmFuZSBEb2Usb3U9VXNlcnMsZGM9ZXhhbXBsZSxkYz1jb20=")]
    [DataRow("dn::  Y249SmFuZSBEb2Usb3U9VXNlcnMsZGM9ZXhhbXBsZSxkYz1jb20=", "Y249SmFuZSBEb2Usb3U9VXNlcnMsZGM9ZXhhbXBsZSxkYz1jb20=")]
    [DataRow("dn::  \t", "\t")]
    [DataRow("DN:: AQID", "AQID")]
    [DataRow("dn::: AQID", ": AQID")]
    public void TryParseDnSpec_WithDnInBase64Form_ReturnsExpectedResults(string line, string expected)
    {
        // Act.
        var actual = TryParseDnSpec(line, out var distinguishedName, out var isEncoded, out var error);

        // Assert.
        Assert.IsTrue(actual);
        Assert.IsNull(error);
        Assert.AreEqual(expected, distinguishedName, StringComparer.Ordinal);
        Assert.IsTrue(isEncoded);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseDnSpec(ReadOnlySpan{char}, out string, out bool, out string?)"/>
    /// with a DN in standard form, including special characters and trailing spaces, returns the expected results.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    /// <param name="expected">The expected parsed value.</param>
    [TestMethod]
    [DataRow("dn:cn=Jane Doe,ou=Users,dc=example,dc=com", "cn=Jane Doe,ou=Users,dc=example,dc=com")]
    [DataRow("dn: cn=Jane Doe,ou=Users,dc=example,dc=com", "cn=Jane Doe,ou=Users,dc=example,dc=com")]
    [DataRow("dn:  cn=Jane Doe,ou=Users,dc=example,dc=com", "cn=Jane Doe,ou=Users,dc=example,dc=com")]
    [DataRow("Dn: cn=Jane Doe,ou=Users,dc=example,dc=com", "cn=Jane Doe,ou=Users,dc=example,dc=com")]
    [DataRow("DN: cn=Jane Doe,ou=Users,dc=example,dc=com", "cn=Jane Doe,ou=Users,dc=example,dc=com")]
    [DataRow("dn: dc=com", "dc=com")]
    [DataRow("dn:cn=Jane:Doe,ou=Users,dc=example,dc=com", "cn=Jane:Doe,ou=Users,dc=example,dc=com")]
    [DataRow(@"dn:cn=Jane\+Doe,ou=Users,dc=example,dc=com", @"cn=Jane\+Doe,ou=Users,dc=example,dc=com")]
    [DataRow(@"dn: cn=Doe\, Jane,ou=Users,dc=example,dc=com", @"cn=Doe\, Jane,ou=Users,dc=example,dc=com")]
    [DataRow("dn: cn=\\\"Jane Doe\\\",ou=Users,dc=example,dc=com", "cn=\\\"Jane Doe\\\",ou=Users,dc=example,dc=com")]
    [DataRow("dn: cn=Jane Doe,dc=example,dc=com ", "cn=Jane Doe,dc=example,dc=com ")]
    [DataRow("dn: cn=Jane Doe,dc=example,dc=com  ", "cn=Jane Doe,dc=example,dc=com  ")]
    [DataRow("dn:cn=Jane Doe,dc=example,dc=com ", "cn=Jane Doe,dc=example,dc=com ")]
    [DataRow("dn:\tcn=a", "\tcn=a")]
    [DataRow("dn: cn=a\t", "cn=a\t")]
    [DataRow("dn:  \t cn=a", "\t cn=a")]
    public void TryParseDnSpec_WithDnInStandardForm_ReturnsExpectedResults(string line, string expected)
    {
        // Act.
        var actual = TryParseDnSpec(line, out var distinguishedName, out var isEncoded, out var error);

        // Assert.
        Assert.IsTrue(actual);
        Assert.IsNull(error);
        Assert.AreEqual(expected, distinguishedName, StringComparer.Ordinal);
        Assert.IsFalse(isEncoded);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseDnSpec(ReadOnlySpan{char}, out string, out bool, out string?)"/>
    /// with an empty or null line throws an exception.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    public void TryParseDnSpec_WithEmptyOrNullLine_ShouldThrow(string? line) => Assert.ThrowsExactly<ArgumentException>(
        () => TryParseDnSpec(line, out _, out _, out _),
        "Expected an empty or null line to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseDnSpec(ReadOnlySpan{char}, out string, out bool, out string?)"/>
    /// with invalid data returns false.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    /// <param name="expected">The expected error message.</param>
    [TestMethod]
    [DataRow(" dn: cn=John Doe,dc=example,dc=com", "The line must start with \"dn:\".")]
    [DataRow("dn : cn=John Doe,dc=example,dc=com", "The line must start with \"dn:\".")]
    [DataRow("cn=John Doe,dc=example,dc=com", "The line must start with \"dn:\".")]
    [DataRow("dn:: Y249SmFuZSBEb2Usb3U9VXNlcnMsZGM9ZXhhbXBsZSxkYz1jb20= ", "A distinguished name in Base64-encoded form cannot contain trailing whitespace.")]
    public void TryParseDnSpec_WithInvalidData_ReturnsFalse(string line, string expected)
    {
        // Arrange, Act.
        var actual = TryParseDnSpec(line, out _, out _, out var error);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreEqual(expected, error, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseDnSpec(ReadOnlySpan{char}, out string, out bool, out string?)"/>
    /// with a very long distinguished name returns the whole name.
    /// </summary>
    [TestMethod]
    public void TryParseDnSpec_WithVeryLongDn_ReturnsWholeDn()
    {
        // Arrange.
        var expected = new string('a', 5000);

        // Act.
        var actual = TryParseDnSpec("dn: " + expected, out var distinguishedName, out _, out var error);

        // Assert.
        Assert.IsTrue(actual);
        Assert.IsNull(error);
        Assert.AreEqual(expected, distinguishedName, StringComparer.Ordinal);
    }
}