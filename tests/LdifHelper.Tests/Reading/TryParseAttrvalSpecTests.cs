namespace LdifHelper.Reading;

using static LdifHelper.Reading.LdifLineParser;

/// <summary>
/// Represents tests for the <see cref="LdifLineParser.TryParseAttrvalSpec(ReadOnlySpan{char}, out string, IList{string}, out string?, out byte[], out string?)"/> method.
/// </summary>
[TestClass]
public sealed class TryParseAttrvalSpecTests
{
    /// <summary>
    /// Gets the invalid attribute value specification lines paired with their expected error messages.
    /// </summary>
    public static IEnumerable<(string ValueSpec, string Message, string Error)> AttrvalSpecInvalidData =>
    [
        ("sn : Smith", "Expected an attribute name with a trailing space to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character."),
        (" givenName;lang-fr: Jean", "Expected an attribute name with a leading space to fail.", "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid)."),
        ("1givenName;lang-fr: Jean", "Expected an attribute name with a leading non ALPHA character to fail.", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        (" ;lang-fr: Jean", "Expected a whitespace attribute name to fail.", "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid)."),
        (";lang-fr: Jean", "Expected an empty attribute name to fail.", "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid)."),
        ("cn;lang-en ;en-us: John Doe", "Expected an option with a trailing space to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("cn; lang-en;en-us: John Doe", "Expected an option with a leading space to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("givenName;;lang-fr: Jean", "Expected an empty option to fail.", "An option is empty."),
        ("givenName; ;lang-fr: Jean", "Expected a whitespace option to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("givenName;lang-fr Jean", "Expected an unterminated option to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("givenName;lang-fr", "Expected an unterminated attribute description to fail.", "The value-spec separator ':' was not found."),
        ("1title: Analyst", "Expected an invalid attribute name to fail.", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("-title: Analyst", "Expected an invalid attribute name to fail.", "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid)."),
        ("_title: Analyst", "Expected an invalid attribute name to fail.", "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid)."),
        ("title_: Analyst", "Expected an invalid attribute name to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character."),
        ("@title: Analyst", "Expected an invalid attribute name to fail.", "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid)."),
        ("title@: Analyst", "Expected an invalid attribute name to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character."),
        ("given Name: Jane", "Expected an invalid attribute name to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character."),
        ("sn : Doe", "Expected an invalid attribute name to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character."),
        (" sn: Doe", "Expected an invalid attribute name to fail.", "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid)."),
        ("givenName;_en-us: Jean", "Expected an invalid option to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("givenName;en-us_: Jean", "Expected an invalid option to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("givenName;@en-us: Jean", "Expected an invalid option to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("givenName;en-us@: Jean", "Expected an invalid option to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("givenName;lang en: Jean", "Expected an invalid option to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("givenName;en-us : Jean", "Expected an invalid option to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("givenName; en-us: Jean", "Expected an invalid option to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("photo:<", "Expected an empty URL value to fail.", "An attribute value in URL form cannot be empty."),
        ("photo:< ", "Expected an empty URL value with trailing fill to fail.", "An attribute value in URL form cannot be empty."),
        ("photo;binary:<", "Expected an empty URL value with options to fail.", "An attribute value in URL form cannot be empty."),
        ("cn:: SmFuZQ== ", "Expected a Base64-encoded value with trailing whitespace to fail.", "An attribute value in Base64-encoded or URL form cannot contain trailing whitespace."),
        ("cn:: SmFuZQ", "Expected a Base64-encoded value without padding to fail.", "A value in Base64-encoded form is invalid."),
        ("cn:: SmFu=", "Expected a Base64-encoded value with an invalid length to fail.", "A value in Base64-encoded form is invalid."),
        ("cn:: SmF!ZQ==", "Expected a Base64-encoded value with an invalid character to fail.", "A value in Base64-encoded form is invalid."),
        ("cn:: Sm FuZQ==", "Expected a Base64-encoded value with embedded whitespace to fail.", "A value in Base64-encoded form is invalid."),
        ("cn:: SmFuZQ=A", "Expected a Base64-encoded value with misplaced padding to fail.", "A value in Base64-encoded form is invalid."),
        ("cn:: ====", "Expected a Base64-encoded value made only of padding to fail.", "A value in Base64-encoded form is invalid."),
        ("photo:< file:///path/photo.jpg ", "Expected a URL value with trailing whitespace to fail.", "An attribute value in Base64-encoded or URL form cannot contain trailing whitespace."),
        ("1..2.3: value", "Expected an OID attribute name with consecutive dots to fail.", "An ldap-oid cannot contain consecutive dots."),
        ("1.2.3.: value", "Expected an OID attribute name with a trailing dot to fail.", "An ldap-oid cannot end with a dot."),
        ("1.2..3.4: value", "Expected an OID attribute name with consecutive dots in the middle to fail.", "An ldap-oid cannot contain consecutive dots."),
        ("c_n: v", "Expected an attribute name with an underscore to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character."),
        ("cn.x: v", "Expected an attribute name with a dot to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character."),
        ("cné: v", "Expected an attribute name with a non-ASCII character to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character."),
        ("1.2a: v", "Expected an OID attribute name with a letter to fail.", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("1.2_3: v", "Expected an OID attribute name with an underscore to fail.", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("1.2.3 : v", "Expected an OID attribute name with a trailing space to fail.", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("2cn: v", "Expected an attribute name with a leading digit that is not an OID to fail.", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("cn;a_b: v", "Expected an option with an underscore to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("cn;a b: v", "Expected an option with a space to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("cn;a.b: v", "Expected an option with a dot to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("cn;a;: v", "Expected an empty trailing option to fail.", "An option is empty."),
        ("cn;;a: v", "Expected an empty leading option to fail.", "An option is empty."),
        ("cn:::", "Expected a Base64-encoded value with an extra colon to fail.", "A value in Base64-encoded form is invalid."),
        ("cn::::", "Expected a Base64-encoded value with two extra colons to fail.", "A value in Base64-encoded form is invalid."),
        ("cn:::AQID", "Expected a Base64-encoded value that starts with a colon to fail.", "A value in Base64-encoded form is invalid."),
        ("cn\t: a", "Expected an attribute name with a trailing tab to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.")
    ];

    /// <summary>
    /// Gets the valid attribute value specification lines paired with their expected parsed values.
    /// </summary>
    internal static IEnumerable<(string Line, string Name, ICollection<string> Options, string? StringValue, byte[]? BytesValue, LdifValueKind Kind)> AttrvalSpecValidData =>
    [
        ("cn;lang-en;en-us: Jane Doe", "cn", ["lang-en", "en-us"], "Jane Doe", null, LdifValueKind.String),
        ("cn;lang-en;en-us:Jane Doe", "cn", ["lang-en", "en-us"], "Jane Doe", null, LdifValueKind.String),
        ("cn;lang-en;en-us:  Jane Doe", "cn", ["lang-en", "en-us"], "Jane Doe", null, LdifValueKind.String),
        ("cn;lang-en;en-us: ", "cn", ["lang-en", "en-us"], string.Empty, null, LdifValueKind.String),
        ("cn;lang-en;en-us:", "cn", ["lang-en", "en-us"], string.Empty, null, LdifValueKind.String),
        ("sn: Jane", "sn", [], "Jane", null, LdifValueKind.String),
        ("sn: Jane ", "sn", [], "Jane ", null, LdifValueKind.String),
        ("sn:Jane", "sn", [], "Jane", null, LdifValueKind.String),
        ("sn:Jane ", "sn", [], "Jane ", null, LdifValueKind.String),
        ("sn:  Jane", "sn", [], "Jane", null, LdifValueKind.String),
        ("sn: ", "sn", [], string.Empty, null, LdifValueKind.String),
        ("sn:", "sn", [], string.Empty, null, LdifValueKind.String),
        ("givenName;lang-fr: Doe", "givenName", ["lang-fr"], "Doe", null, LdifValueKind.String),
        ("cn;lang-en;en-us:: SmFuZSBEb2U=", "cn", ["lang-en", "en-us"], null, [.. "Jane Doe"u8], LdifValueKind.Bytes),
        ("cn;lang-en;en-us::SmFuZSBEb2U=", "cn", ["lang-en", "en-us"], null, [.. "Jane Doe"u8], LdifValueKind.Bytes),
        ("cn;lang-en;en-us::  SmFuZSBEb2U=", "cn", ["lang-en", "en-us"], null, [.. "Jane Doe"u8], LdifValueKind.Bytes),
        ("cn::", "cn", [], null, [], LdifValueKind.Bytes),
        ("cn:: ", "cn", [], null, [], LdifValueKind.Bytes),
        ("cn;lang-en::", "cn", ["lang-en"], null, [], LdifValueKind.Bytes),
        ("photo:< file:///usr/local/directory/photos/photo.jpg", "photo", [], "file:///usr/local/directory/photos/photo.jpg", null, LdifValueKind.Url),
        ("photo:<file:///usr/local/directory/photos/photo.jpg", "photo", [], "file:///usr/local/directory/photos/photo.jpg", null, LdifValueKind.Url),
        ("photo:<  file:///usr/local/directory/photos/photo.jpg", "photo", [], "file:///usr/local/directory/photos/photo.jpg", null, LdifValueKind.Url),
        ("cn;1: Jane", "cn", ["1"], "Jane", null, LdifValueKind.String),
        ("cn;-x: Jane", "cn", ["-x"], "Jane", null, LdifValueKind.String),
        ("cn;1-2;3: Jane", "cn", ["1-2", "3"], "Jane", null, LdifValueKind.String),
        ("2.5.4.3: cn", "2.5.4.3", [], "cn", null, LdifValueKind.String),
        ("0.9.2342.19200300.100.1.1: uid", "0.9.2342.19200300.100.1.1", [], "uid", null, LdifValueKind.String),
        ("1.3.6.1.4.1.42.2.27.4.1.11: sunPreferredDomain", "1.3.6.1.4.1.42.2.27.4.1.11", [], "sunPreferredDomain", null, LdifValueKind.String),
        ("cn:<<", "cn", [], "<", null, LdifValueKind.Url),
        ("cn:< <", "cn", [], "<", null, LdifValueKind.Url),
        ("cn:<<a", "cn", [], "<a", null, LdifValueKind.Url),
        ("cn:\tvalue", "cn", [], "\tvalue", null, LdifValueKind.String),
        ("cn:\t", "cn", [], "\t", null, LdifValueKind.String),
        ("cn:  \t a", "cn", [], "\t a", null, LdifValueKind.String)
    ];

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseAttrvalSpec(ReadOnlySpan{char}, out string, IList{string}, out string?, out byte[], out string?)"/>
    /// with an empty line throws an exception.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    public void TryParseAttrvalSpec_WithEmptyLine_ShouldThrow(string? line)
    {
        // Arrange.
        IList<string> options = [];

        // Act, Assert.
        Assert.ThrowsExactly<ArgumentException>(
            () => TryParseAttrvalSpec(line, out _, options, out _, out _, out _),
            "Expected an empty or null line to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseAttrvalSpec(ReadOnlySpan{char}, out string, IList{string}, out string?, out byte[], out string?)"/>
    /// with invalid data returns false.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    /// <param name="message">The message reported when the assertion fails.</param>
    /// <param name="expected">The expected error message.</param>
    [TestMethod]
    [DynamicData(nameof(AttrvalSpecInvalidData))]
    public void TryParseAttrvalSpec_WithInvalidData_ReturnsFalse(string line, string message, string expected)
    {
        // Arrange.
        IList<string> options = [];

        // Act.
        var actual = TryParseAttrvalSpec(line, out _, options, out var stringValue, out var bytesValue, out var error);

        // Assert.
        Assert.AreEqual(LdifValueKind.Invalid, actual, message);
        Assert.IsNull(stringValue);
        Assert.IsNull(bytesValue);
        Assert.AreEqual(expected, error, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseAttrvalSpec(ReadOnlySpan{char}, out string, IList{string}, out string?, out byte[], out string?)"/>
    /// with an options list that already holds options appends the parsed options and keeps duplicates.
    /// </summary>
    [TestMethod]
    public void TryParseAttrvalSpec_WithPopulatedOptionsList_AppendsOptions()
    {
        // Arrange.
        List<string> options = ["existing"];

        // Act.
        var actual = TryParseAttrvalSpec("cn;binary;BINARY: a", out var name, options, out var stringValue, out _, out var error);

        // Assert.
        Assert.AreEqual(LdifValueKind.String, actual);
        Assert.IsNull(error);
        Assert.AreEqual("cn", name, StringComparer.Ordinal);
        Assert.AreEqual("a", stringValue, StringComparer.Ordinal);
        Assert.AreSequenceEqual(["existing", "binary", "BINARY"], options, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseAttrvalSpec(ReadOnlySpan{char}, out string, IList{string}, out string?, out byte[], out string?)"/>
    /// with valid data returns the expected results.
    /// </summary>
    /// <param name="line">The original line of text representing the attribute value specification.</param>
    /// <param name="name">The expected attribute name.</param>
    /// <param name="options">The expected collection of zero or more attribute options.</param>
    /// <param name="stringValue">The expected text value, or <see langword="null"/> if the value is binary.</param>
    /// <param name="bytesValue">The expected decoded value, or <see langword="null"/> if the value is text.</param>
    /// <param name="kind">The expected <see cref="LdifValueKind"/>, which is boxed because the type is not public.</param>
    [TestMethod]
    [DynamicData(nameof(AttrvalSpecValidData))]
    public void TryParseAttrvalSpec_WithValidData_ReturnsExpectedResults(
        string line,
        string name,
        ICollection<string> options,
        string? stringValue,
        byte[]? bytesValue,
        object kind)
    {
        // Arrange.
        IList<string> actualOptions = [];

        // Act.
        var actual = TryParseAttrvalSpec(line, out var actualAttributeName, actualOptions, out var actualStringValue, out var actualBytesValue, out var error);

        // Assert.
        Assert.AreEqual((LdifValueKind)kind, actual);
        Assert.IsNull(error);
        Assert.AreEqual(name, actualAttributeName, StringComparer.Ordinal);
        Assert.AreSequenceEqual(options, actualOptions, StringComparer.Ordinal);
        Assert.AreEqual(stringValue, actualStringValue, StringComparer.Ordinal);

        if (bytesValue is null)
        {
            Assert.IsNull(actualBytesValue);
        }
        else
        {
            Assert.IsNotNull(actualBytesValue);
            Assert.AreSequenceEqual(bytesValue, actualBytesValue);
        }
    }
}