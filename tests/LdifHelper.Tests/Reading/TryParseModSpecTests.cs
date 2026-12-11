namespace LdifHelper.Reading;

using static LdifHelper.Reading.LineParser;

/// <summary>
/// Represents tests for the <see cref="LineParser.TryParseModSpec(ReadOnlySpan{char}, out ModSpecType, out string, IList{string}, out string?)"/> method.
/// </summary>
[TestClass]
internal sealed class TryParseModSpecTests
{
    /// <summary>
    /// Gets the invalid mod-spec lines paired with their expected error messages.
    /// </summary>
    public static IEnumerable<(string ValueSpec, string Message, string Error)> ModSpecInvalidData =>
    [
        ("add: 0test", "Expected an invalid attribute name to fail.", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("add: @name", "Expected an invalid attribute name to fail.", "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid)."),
        ("add: n@me", "Expected an invalid attribute name to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character."),
        ("add: description;;", "Expected an empty option to fail.", "An option is empty."),
        ("add: description;", "Expected an empty option to fail.", "An option is empty."),
        ("add: description;lang-en;", "Expected an empty option to fail.", "An option is empty."),
        ("add: description; lang-en", "Expected an invalid option to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("add: description;@lang-en", "Expected an invalid option to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("addx: description", "Expected an invalid mod-spec type to fail.", "Unknown mod-spec type."),
        ("deletex: description", "Expected an invalid mod-spec type to fail.", "Unknown mod-spec type."),
        ("replacex: description", "Expected an invalid mod-spec type to fail.", "Unknown mod-spec type."),
        ("unknown: description", "Expected an invalid mod-spec type to fail.", "Unknown mod-spec type."),
        (" add: description", "Expected a mod-spec type with a leading space to fail.", "Unknown mod-spec type."),
        ("add : description", "Expected a mod-spec type with a trailing space to fail.", "Unknown mod-spec type."),
        ("add: 1..2.3", "Expected an OID attribute name with consecutive dots to fail.", "An ldap-oid cannot contain consecutive dots."),
        ("add: 1.2..3.4", "Expected an OID attribute name with consecutive dots to fail.", "An ldap-oid cannot contain consecutive dots."),
        ("add: 1.2.3.", "Expected an OID attribute name with a trailing dot to fail.", "An ldap-oid cannot end with a dot."),
        ("add: c_n", "Expected an attribute name with an underscore to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character."),
        ("add: 1.2a", "Expected an OID attribute name with a letter to fail.", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("add: 1.2.3 ", "Expected an OID attribute name with a trailing space to fail.", "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character."),
        ("add: cn;a_b", "Expected an option with an underscore to fail.", "An option may only contain ALPHA, DIGIT or \"-\" characters."),
        ("add: cn;a;", "Expected an empty trailing option to fail.", "An option is empty."),
        ("add: cn:", "Expected an attribute name followed by a colon to fail.", "The attribute description contains invalid characters."),
        ("add:", "Expected a missing attribute name to fail.", "The attribute name is empty."),
        ("add: ", "Expected a white-space attribute name to fail.", "The attribute name is empty."),
        ("add", "Expected a mod-spec type without a colon to fail.", "Unknown mod-spec type."),
        ("-", "Expected a mod-spec separator to fail.", "Unknown mod-spec type."),
        ("modify: cn", "Expected an unsupported mod-spec type to fail.", "Unknown mod-spec type."),
        ("add:\tcn", "Expected an attribute name that starts with a tab to fail.", "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid)."),
        ("add: ;en", "Expected an empty attribute name with an option to fail.", "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid)."),
        ("add: cn extra", "Expected an attribute name followed by text to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character."),
        ("add: cn ", "Expected an attribute name with a trailing space to fail.", "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.")
    ];

    /// <summary>
    /// Gets the valid mod-spec lines paired with their expected parsed values.
    /// </summary>
    public static IEnumerable<(string Line, ModSpecType ModSpecType, string Name, ICollection<string> Options)> ModSpecValidData =>
    [
        ("add: description", ModSpecType.Add, "description", []),
        ("delete: description", ModSpecType.Delete, "description", []),
        ("replace: description", ModSpecType.Replace, "description", []),
        ("Add: description", ModSpecType.Add, "description", []),
        ("DELETE: description", ModSpecType.Delete, "description", []),
        ("Replace: description", ModSpecType.Replace, "description", []),
        ("add: description;lang-en", ModSpecType.Add, "description", ["lang-en"]),
        ("delete: description;lang-en", ModSpecType.Delete, "description", ["lang-en"]),
        ("replace: description;lang-en", ModSpecType.Replace, "description", ["lang-en"]),
        ("add: description;lang-en;en-us", ModSpecType.Add, "description", ["lang-en", "en-us"]),
        ("delete: description;lang-en;en-us", ModSpecType.Delete, "description", ["lang-en", "en-us"]),
        ("replace: description;lang-en;en-us", ModSpecType.Replace, "description", ["lang-en", "en-us"]),
        ("add: 2.5.4.3", ModSpecType.Add, "2.5.4.3", []),
        ("delete: 2.5.4.3", ModSpecType.Delete, "2.5.4.3", []),
        ("replace: 2.5.4.3", ModSpecType.Replace, "2.5.4.3", []),
        ("add: 2.5.4.3;lang-en", ModSpecType.Add, "2.5.4.3", ["lang-en"]),
        ("add: 0.9.2342.19200300.100.1.1", ModSpecType.Add, "0.9.2342.19200300.100.1.1", []),
        ("add: cn;1", ModSpecType.Add, "cn", ["1"]),
        ("add: cn;-x;1-2", ModSpecType.Add, "cn", ["-x", "1-2"]),
        ("add:cn", ModSpecType.Add, "cn", []),
        ("add:  cn", ModSpecType.Add, "cn", []),
        ("replace:cn;lang-en", ModSpecType.Replace, "cn", ["lang-en"])
    ];

    /// <summary>
    /// Verifies that calling <see cref="LineParser.TryParseModSpec(ReadOnlySpan{char}, out ModSpecType, out string, IList{string}, out string?)"/>
    /// with an empty or null line throws an exception.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    public void TryParseModSpec_WithEmptyOrNullLine_ShouldThrow(string? line)
    {
        // Arrange.
        IList<string> options = [];

        // Act, Assert.
        Assert.ThrowsExactly<ArgumentException>(
            () => TryParseModSpec(line, out _, out _, options, out _),
            "Expected an empty or null line to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LineParser.TryParseModSpec(ReadOnlySpan{char}, out ModSpecType, out string, IList{string}, out string?)"/>
    /// with invalid data returns false.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    /// <param name="message">The message reported when the assertion fails.</param>
    /// <param name="expected">The expected error message.</param>
    [TestMethod]
    [DynamicData(nameof(ModSpecInvalidData))]
    public void TryParseModSpec_WithInvalidData_ReturnsFalse(string line, string message, string expected)
    {
        // Arrange.
        IList<string> options = [];

        // Act.
        var actual = TryParseModSpec(line, out _, out _, options, out var error);

        // Assert.
        Assert.IsFalse(actual, message);
        Assert.AreEqual(expected, error, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LineParser.TryParseModSpec(ReadOnlySpan{char}, out ModSpecType, out string, IList{string}, out string?)"/>
    /// with valid data returns the expected results.
    /// </summary>
    /// <param name="line">The original line of text representing the mod-spec.</param>
    /// <param name="modSpecType">The expected type of mod-spec.</param>
    /// <param name="name">The expected attribute name.</param>
    /// <param name="options">The expected collection of zero or more attribute options.</param>
    [TestMethod]
    [DynamicData(nameof(ModSpecValidData))]
    public void TryParseModSpec_WithValidData_ReturnsExpectedResults(string line, ModSpecType modSpecType, string name, ICollection<string> options)
    {
        // Arrange.
        IList<string> actualOptions = [];

        // Act.
        var actual = TryParseModSpec(line, out var actualModSpecType, out var actualName, actualOptions, out var actualError);

        // Assert.
        Assert.IsTrue(actual);
        Assert.IsNull(actualError);
        Assert.AreEqual(modSpecType, actualModSpecType);
        Assert.AreEqual(name, actualName, StringComparer.Ordinal);
        Assert.AreSequenceEqual(options, actualOptions, StringComparer.Ordinal);
    }
}