namespace LdifHelper.Reading;

using static LdifHelper.Reading.LdifLineParser;

/// <summary>
/// Represents tests for the <see cref="LdifLineParser.TryParseControl(ReadOnlySpan{char}, out string, out bool?, out string?, out byte[], out string?)"/> method.
/// </summary>
[TestClass]
public sealed class TryParseControlTests
{
    /// <summary>
    /// Gets the invalid control lines paired with their expected error messages.
    /// </summary>
    public static IEnumerable<(string Line, string Error)> ControlInvalidData =>
    [
        ("notcontrol: 1.2.3.4.5", "The line must start with \"control:\"."),
        ("control:", "The control type is empty."),
        ("control: ", "The control type is empty."),
        ("control:  ", "The control type is empty."),
        ("control: a.b.c", "An ldap-oid must start with a DIGIT character."),
        ("control: .1.2.3", "An ldap-oid must start with a DIGIT character."),
        ("control: abc", "An ldap-oid must start with a DIGIT character."),
        ("control: 1.2.3.4 invalid", "A control value with trailing whitespace must be followed by a criticality."),
        ("control: 1.2.3.4 yes", "A control value with trailing whitespace must be followed by a criticality."),
        ("control: 1.2.3.4 no", "A control value with trailing whitespace must be followed by a criticality."),
        ("control: 1.2.3.4 1", "A control value with trailing whitespace must be followed by a criticality."),
        ("control: 1.2.3.4 0", "A control value with trailing whitespace must be followed by a criticality."),
        ("control: 1.2.3.4 truex", "Unexpected characters after control type or criticality."),
        ("control: 1.2.3.4 true x", "Unexpected characters after control type or criticality."),
        ("control: 1.2.3.4 true<", "Unexpected characters after control type or criticality."),
        ("control: 1.2.3.4 true:<", "The control value in URL form cannot be empty."),
        ("control: 1.2.3.4 true:< ", "The control value in URL form cannot be empty."),
        ("control: 1.2.3.4 true:: dmFsdWU= ", "A control value in Base64-encoded or URL form cannot contain trailing whitespace."),
        ("control: 1.2.3.4 true:: dmFsdWU", "A value in Base64-encoded form is invalid."),
        ("control: 1.2.3.4 true:: dmF!dWU=", "A value in Base64-encoded form is invalid."),
        ("control: 1.2.3.4 true:: dm FsdWU=", "A value in Base64-encoded form is invalid."),
        ("control: 1.2.3.4 true:< file:///path ", "A control value in Base64-encoded or URL form cannot contain trailing whitespace."),
        ("control: 1.2.3.4true", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("control: 1.2.3.4abc", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("control: 1.2.3.4!", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("control: 1.2.3.4@", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("control: 1.2.3.4#", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("control: 1a.2.3", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("control: 1..2.3", "An ldap-oid cannot contain consecutive dots."),
        ("control: 1.2..3.4", "An ldap-oid cannot contain consecutive dots."),
        ("control: 1.2.3.", "An ldap-oid cannot end with a dot."),
        ("control: 1.2.3;x", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("control: 1.2_3", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("dn: cn=Jane Doe,dc=domain,dc=com", "The line must start with \"control:\"."),
        ("control: 1.2.3a.4", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("control: abc.def.ghi", "An ldap-oid must start with a DIGIT character."),
        ("control: 1.2.3.4.5 invalid", "A control value with trailing whitespace must be followed by a criticality."),
        ("control: 1.2.3.4.5xyz", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("control: 1.2.3.4.5 trueextra", "Unexpected characters after control type or criticality."),
        ("control:\t1.2.3", "An ldap-oid must start with a DIGIT character."),
        ("control: 1.2.3\ttrue", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("control: 1.2.3  true  ", "Unexpected characters after control type or criticality."),
        ("control: 1.2.3 true:::", "A value in Base64-encoded form is invalid."),
        ("control: 1.2.3:::", "A value in Base64-encoded form is invalid."),
        ("control: 1.2.3 false :x", "Unexpected characters after control type or criticality."),
        ("control: 1.2.3 :", "A control value with trailing whitespace must be followed by a criticality."),
        ("control: 1.2.3 true::x y", "A value in Base64-encoded form is invalid.")
    ];

    /// <summary>
    /// Gets the valid control lines paired with their expected parsed values.
    /// </summary>
    internal static IEnumerable<(string Line, string ControlType, bool? Criticality, string? StringValue, byte[]? BytesValue, LdifControlKind Kind)> ControlValidData =>
    [
        // Control with OID only.
        ("control: 1.2.3.4.5", "1.2.3.4.5", null, null, null, LdifControlKind.NoValue),
        ("control:1.2.3.4.5", "1.2.3.4.5", null, null, null, LdifControlKind.NoValue),
        ("control:  1.2.3.4.5", "1.2.3.4.5", null, null, null, LdifControlKind.NoValue),
        ("control:   1.2.3.4.5", "1.2.3.4.5", null, null, null, LdifControlKind.NoValue),

        // Control with a different case for the prefix and criticality.
        ("Control: 1.2.3.4", "1.2.3.4", null, null, null, LdifControlKind.NoValue),
        ("CONTROL: 1.2.3.4", "1.2.3.4", null, null, null, LdifControlKind.NoValue),
        ("control: 1.2.3.4 TRUE", "1.2.3.4", true, null, null, LdifControlKind.NoValue),
        ("control: 1.2.3.4 True", "1.2.3.4", true, null, null, LdifControlKind.NoValue),
        ("control: 1.2.3.4 FALSE", "1.2.3.4", false, null, null, LdifControlKind.NoValue),
        ("control: 1.2.3.4 False", "1.2.3.4", false, null, null, LdifControlKind.NoValue),

        // Control with simple OID.
        ("control: 1", "1", null, null, null, LdifControlKind.NoValue),
        ("control: 123", "123", null, null, null, LdifControlKind.NoValue),
        ("control: 1.2", "1.2", null, null, null, LdifControlKind.NoValue),

        // Control with complex OID.
        ("control: 1.2.840.113556.1.4.805", "1.2.840.113556.1.4.805", null, null, null, LdifControlKind.NoValue),
        ("control: 2.16.840.1.113730.3.4.18", "2.16.840.1.113730.3.4.18", null, null, null, LdifControlKind.NoValue),

        // Control with OID and criticality true.
        ("control: 1.2.3.4.5 true", "1.2.3.4.5", true, null, null, LdifControlKind.NoValue),
        ("control:1.2.3.4.5 true", "1.2.3.4.5", true, null, null, LdifControlKind.NoValue),
        ("control:  1.2.3.4.5 true", "1.2.3.4.5", true, null, null, LdifControlKind.NoValue),
        ("control: 1.2.3.4.5  true", "1.2.3.4.5", true, null, null, LdifControlKind.NoValue),
        ("control: 1.2.3.4.5   true", "1.2.3.4.5", true, null, null, LdifControlKind.NoValue),

        // Control with OID and criticality false.
        ("control: 1.2.3.4.5 false", "1.2.3.4.5", false, null, null, LdifControlKind.NoValue),
        ("control:1.2.3.4.5 false", "1.2.3.4.5", false, null, null, LdifControlKind.NoValue),
        ("control:  1.2.3.4.5 false", "1.2.3.4.5", false, null, null, LdifControlKind.NoValue),
        ("control: 1.2.3.4.5  false", "1.2.3.4.5", false, null, null, LdifControlKind.NoValue),
        ("control: 1.2.3.4.5   false", "1.2.3.4.5", false, null, null, LdifControlKind.NoValue),

        // Control with OID, criticality, and plain value.
        ("control: 1.2.3.4.5 true: value", "1.2.3.4.5", true, "value", null, LdifControlKind.String),
        ("control: 1.2.3.4.5 true:value", "1.2.3.4.5", true, "value", null, LdifControlKind.String),
        ("control: 1.2.3.4.5 true:  value", "1.2.3.4.5", true, "value", null, LdifControlKind.String),
        ("control: 1.2.3.4.5 true:   value", "1.2.3.4.5", true, "value", null, LdifControlKind.String),
        ("control: 1.2.3.4.5 false: value", "1.2.3.4.5", false, "value", null, LdifControlKind.String),
        ("control: 1.2.3.4.5 false:value", "1.2.3.4.5", false, "value", null, LdifControlKind.String),
        ("control: 1.2.3.4.5 true: some longer value with spaces", "1.2.3.4.5", true, "some longer value with spaces", null, LdifControlKind.String),

        // Control with OID, criticality, and Base64-encoded value.
        ("control: 1.2.3.4.5 true:: dmFsdWU=", "1.2.3.4.5", true, null, Convert.FromBase64String("dmFsdWU="), LdifControlKind.Bytes),
        ("control: 1.2.3.4.5 true::dmFsdWU=", "1.2.3.4.5", true, null, Convert.FromBase64String("dmFsdWU="), LdifControlKind.Bytes),
        ("control: 1.2.3.4.5 true::  dmFsdWU=", "1.2.3.4.5", true, null, Convert.FromBase64String("dmFsdWU="), LdifControlKind.Bytes),
        ("control: 1.2.3.4.5 true::   dmFsdWU=", "1.2.3.4.5", true, null, Convert.FromBase64String("dmFsdWU="), LdifControlKind.Bytes),
        ("control: 1.2.3.4.5 false:: dmFsdWU=", "1.2.3.4.5", false, null, Convert.FromBase64String("dmFsdWU="), LdifControlKind.Bytes),
        ("control: 1.2.3.4.5 false::dmFsdWU=", "1.2.3.4.5", false, null, Convert.FromBase64String("dmFsdWU="), LdifControlKind.Bytes),

        // Control with OID, criticality, and an empty Base64-encoded value.
        ("control: 1.2.3.4.5 true::", "1.2.3.4.5", true, null, [], LdifControlKind.Bytes),
        ("control: 1.2.3.4.5 true:: ", "1.2.3.4.5", true, null, [], LdifControlKind.Bytes),
        ("control: 1.2.3.4.5 false::", "1.2.3.4.5", false, null, [], LdifControlKind.Bytes),

        // Control with OID and an empty Base64-encoded value (no criticality).
        ("control: 1.2.3.4.5::", "1.2.3.4.5", null, null, [], LdifControlKind.Bytes),

        // Control with OID, criticality, and URL value.
        ("control: 1.2.3.4.5 true:< file:///path/to/file", "1.2.3.4.5", true, "file:///path/to/file", null, LdifControlKind.Url),
        ("control: 1.2.3.4.5 true:<file:///path/to/file", "1.2.3.4.5", true, "file:///path/to/file", null, LdifControlKind.Url),
        ("control: 1.2.3.4.5 true:<  file:///path/to/file", "1.2.3.4.5", true, "file:///path/to/file", null, LdifControlKind.Url),
        ("control: 1.2.3.4.5 true:<   file:///path/to/file", "1.2.3.4.5", true, "file:///path/to/file", null, LdifControlKind.Url),
        ("control: 1.2.3.4.5 false:< file:///path/to/file", "1.2.3.4.5", false, "file:///path/to/file", null, LdifControlKind.Url),
        ("control: 1.2.3.4.5 false:<file:///path/to/file", "1.2.3.4.5", false, "file:///path/to/file", null, LdifControlKind.Url),
        ("control: 1.2.3.4.5 true:< https://example.com/control", "1.2.3.4.5", true, "https://example.com/control", null, LdifControlKind.Url),

        // Control with OID and plain value (no criticality).
        ("control: 1.2.3.4.5: value", "1.2.3.4.5", null, "value", null, LdifControlKind.String),
        ("control: 1.2.3.4.5:value", "1.2.3.4.5", null, "value", null, LdifControlKind.String),
        ("control: 1.2.3.4.5:  value", "1.2.3.4.5", null, "value", null, LdifControlKind.String),
        ("control: 1.2.3.4.5:   value", "1.2.3.4.5", null, "value", null, LdifControlKind.String),
        ("control: 1.2.3.4.5: some longer value with spaces", "1.2.3.4.5", null, "some longer value with spaces", null, LdifControlKind.String),

        // Control with plain values and trailing spaces.
        ("control: 1.2.3.4.5 true: value ", "1.2.3.4.5", true, "value ", null, LdifControlKind.String),
        ("control: 1.2.3.4.5 true: value  ", "1.2.3.4.5", true, "value  ", null, LdifControlKind.String),
        ("control: 1.2.3.4.5 true:value ", "1.2.3.4.5", true, "value ", null, LdifControlKind.String),
        ("control: 1.2.3.4.5: value ", "1.2.3.4.5", null, "value ", null, LdifControlKind.String),

        // Control with OID and Base64-encoded value (no criticality).
        ("control: 1.2.3.4.5:: dmFsdWU=", "1.2.3.4.5", null, null, Convert.FromBase64String("dmFsdWU="), LdifControlKind.Bytes),
        ("control: 1.2.3.4.5::dmFsdWU=", "1.2.3.4.5", null, null, Convert.FromBase64String("dmFsdWU="), LdifControlKind.Bytes),
        ("control: 1.2.3.4.5::  dmFsdWU=", "1.2.3.4.5", null, null, Convert.FromBase64String("dmFsdWU="), LdifControlKind.Bytes),
        ("control: 1.2.3.4.5::   dmFsdWU=", "1.2.3.4.5", null, null, Convert.FromBase64String("dmFsdWU="), LdifControlKind.Bytes),

        // Control with OID and URL value (no criticality).
        ("control: 1.2.3.4.5:< file:///path/to/file", "1.2.3.4.5", null, "file:///path/to/file", null, LdifControlKind.Url),
        ("control: 1.2.3.4.5:<file:///path/to/file", "1.2.3.4.5", null, "file:///path/to/file", null, LdifControlKind.Url),
        ("control: 1.2.3.4.5:<  file:///path/to/file", "1.2.3.4.5", null, "file:///path/to/file", null, LdifControlKind.Url),
        ("control: 1.2.3.4.5:<   file:///path/to/file", "1.2.3.4.5", null, "file:///path/to/file", null, LdifControlKind.Url),
        ("control: 1.2.3.4.5:< https://example.com/control", "1.2.3.4.5", null, "https://example.com/control", null, LdifControlKind.Url),

        // Control with variations in FILL and plain values.
        ("control:    1.2.3.4.5", "1.2.3.4.5", null, null, null, LdifControlKind.NoValue),
        ("control: 1.2.3.4.5    true", "1.2.3.4.5", true, null, null, LdifControlKind.NoValue),
        ("control: 1.2.3.4.5 true:    value", "1.2.3.4.5", true, "value", null, LdifControlKind.String),
        ("control:1.2.3.4.5 true: value", "1.2.3.4.5", true, "value", null, LdifControlKind.String),
        ("control: 1.2.3.4.5 true: value:with:colons", "1.2.3.4.5", true, "value:with:colons", null, LdifControlKind.String),
        ("control: 1.2.3.4.5 true: value with spaces", "1.2.3.4.5", true, "value with spaces", null, LdifControlKind.String),

        // Control with an empty plain value.
        ("control: 1.2.3.4.5:", "1.2.3.4.5", null, string.Empty, null, LdifControlKind.String),
        ("control: 1.2.3.4.5 true:", "1.2.3.4.5", true, string.Empty, null, LdifControlKind.String),
        ("control: 1.2.3.4.5 true: ", "1.2.3.4.5", true, string.Empty, null, LdifControlKind.String),

        // Real-world LDAP control OIDs.
        ("control: 1.2.840.113556.1.4.805 true", "1.2.840.113556.1.4.805", true, null, null, LdifControlKind.NoValue),
        ("control: 2.16.840.1.113730.3.4.18 false", "2.16.840.1.113730.3.4.18", false, null, null, LdifControlKind.NoValue),
        ("control: 1.3.6.1.4.1.42.2.27.9.5.8 true: somevalue", "1.3.6.1.4.1.42.2.27.9.5.8", true, "somevalue", null, LdifControlKind.String),
        ("control: 1.2.840.113556.1.4.319 false:: MIQAAAADAgEK", "1.2.840.113556.1.4.319", false, null, Convert.FromBase64String("MIQAAAADAgEK"), LdifControlKind.Bytes),
        ("control: 2.16.840.1.113730.3.4.18 true: dn:cn=admin,dc=example,dc=com", "2.16.840.1.113730.3.4.18", true, "dn:cn=admin,dc=example,dc=com", null, LdifControlKind.String),

        // Control with unusual but valid layouts.
        ("CONTROL: 1.2.3.4 TRUE", "1.2.3.4", true, null, null, LdifControlKind.NoValue),
        ("control: 01.2.3", "01.2.3", null, null, null, LdifControlKind.NoValue),
        ("control: 1.2.3 true: \tx", "1.2.3", true, "\tx", null, LdifControlKind.String),
        ("control: 1.2.3 true:<<a", "1.2.3", true, "<a", null, LdifControlKind.Url)
    ];

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseControl(ReadOnlySpan{char}, out string, out bool?, out string?, out byte[], out string?)"/>
    /// with an empty line throws an exception.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    public void TryParseControl_WithEmptyLine_ShouldThrow(string? line) => Assert.ThrowsExactly<ArgumentException>(
        () => TryParseControl(line, out _, out _, out _, out _, out _),
        "Expected an empty or null line to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseControl(ReadOnlySpan{char}, out string, out bool?, out string?, out byte[], out string?)"/>
    /// with invalid data fails.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    /// <param name="expected">The expected error message.</param>
    [TestMethod]
    [DynamicData(nameof(ControlInvalidData))]
    public void TryParseControl_WithInvalidData_ReturnsFalse(string line, string expected)
    {
        // Arrange, Act.
        var actual = TryParseControl(line, out _, out _, out _, out _, out var error);

        // Assert.
        Assert.AreEqual(LdifControlKind.Invalid, actual);
        Assert.AreEqual(expected, error, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryParseControl(ReadOnlySpan{char}, out string, out bool?, out string?, out byte[], out string?)"/>
    /// with valid data returns the expected results.
    /// </summary>
    /// <param name="line">The original line of text representing the control.</param>
    /// <param name="controlType">The expected control type, which is an object identifier.</param>
    /// <param name="criticality">The expected criticality, or <see langword="null"/> if not specified.</param>
    /// <param name="stringValue">The expected text value, or <see langword="null"/> if the value is binary or not specified.</param>
    /// <param name="bytesValue">The expected decoded value, or <see langword="null"/> if the value is text or not specified.</param>
    /// <param name="kind">The expected <see cref="LdifControlKind"/>, which is boxed because the type is not public.</param>
    [TestMethod]
    [DynamicData(nameof(ControlValidData))]
    public void TryParseControl_WithValidData_ReturnsExpectedResults(string line, string controlType, bool? criticality, string? stringValue, byte[]? bytesValue, object kind)
    {
        // Act.
        var actual = TryParseControl(line, out var actualControlType, out var actualCriticality, out var actualStringValue, out var actualBytesValue, out var error);

        // Assert.
        Assert.AreEqual((LdifControlKind)kind, actual);
        Assert.IsNull(error);
        Assert.AreEqual(controlType, actualControlType, StringComparer.Ordinal);
        Assert.AreEqual(criticality, actualCriticality);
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