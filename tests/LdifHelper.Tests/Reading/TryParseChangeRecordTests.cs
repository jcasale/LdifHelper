namespace LdifHelper.Reading;

using static LdifHelper.Reading.LineParser;

/// <summary>
/// Represents tests for the <see cref="LineParser.TryParseChangeRecord(ReadOnlySpan{char}, out ChangeType, out string?)"/> method.
/// </summary>
[TestClass]
internal sealed class TryParseChangeRecordTests
{
    /// <summary>
    /// Gets the lines that are not valid changerecord specifications paired with their expected error messages.
    /// </summary>
    public static IEnumerable<(string Line, string Error)> ChangeRecordInvalidData =>
    [
        ("changetype:", "The change type is empty."),
        ("changetype: ", "The change type is empty."),
        ("changetype: xyz", "Unknown change record type."),
        ("changetype add", "The line must start with \"changetype:\"."),
        ("changetype : add", "The line must start with \"changetype:\"."),
        (" changetype: add", "The line must start with \"changetype:\"."),
        ("changetype: add x", "Unknown change record type."),
        ("changetype: add ", "Unknown change record type."),
        ("changetype: modify trailing", "Unknown change record type."),
        ("changetype: adds", "Unknown change record type."),
        ("changetype:\tadd", "Unknown change record type.")
    ];

    /// <summary>
    /// Gets the valid changerecord lines paired with their expected change types.
    /// </summary>
    public static IEnumerable<(string Line, ChangeType Expected)> ChangeRecordValidData =>
    [
        ("changetype: add", ChangeType.Add),
        ("changetype:add", ChangeType.Add),
        ("changetype:  add", ChangeType.Add),
        ("changetype: delete", ChangeType.Delete),
        ("changetype:delete", ChangeType.Delete),
        ("changetype:  delete", ChangeType.Delete),
        ("changetype: modrdn", ChangeType.ModRdn),
        ("changetype:modrdn", ChangeType.ModRdn),
        ("changetype:  modrdn", ChangeType.ModRdn),
        ("changetype: moddn", ChangeType.ModDn),
        ("changetype:moddn", ChangeType.ModDn),
        ("changetype:  moddn", ChangeType.ModDn),
        ("changetype: modify", ChangeType.Modify),
        ("changetype:modify", ChangeType.Modify),
        ("changetype:  modify", ChangeType.Modify),
        ("changetype: Add", ChangeType.Add),
        ("changetype:ADD", ChangeType.Add),
        ("changetype: Delete", ChangeType.Delete),
        ("changetype:DELETE", ChangeType.Delete),
        ("changetype: Modrdn", ChangeType.ModRdn),
        ("changetype:MODRDN", ChangeType.ModRdn),
        ("changetype: Moddn", ChangeType.ModDn),
        ("changetype:MODDN", ChangeType.ModDn),
        ("changetype: Modify", ChangeType.Modify),
        ("changetype:MODIFY", ChangeType.Modify),
        ("ChangeType: ADD", ChangeType.Add)
    ];

    /// <summary>
    /// Verifies that calling <see cref="LineParser.TryParseChangeRecord(ReadOnlySpan{char}, out ChangeType, out string?)"/>
    /// with an empty or null line throws an exception.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    public void TryParseChangeRecord_WithEmptyOrNullLine_ShouldThrow(string? line) =>
        Assert.ThrowsExactly<ArgumentException>(
            () => TryParseChangeRecord(line, out _, out _),
            "Expected an empty or null line to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LineParser.TryParseChangeRecord(ReadOnlySpan{char}, out ChangeType, out string?)"/>
    /// with invalid data returns false.
    /// </summary>
    /// <param name="line">The LDIF line under test.</param>
    /// <param name="expected">The expected error message.</param>
    [TestMethod]
    [DynamicData(nameof(ChangeRecordInvalidData))]
    public void TryParseChangeRecord_WithInvalidData_ReturnsFalse(string line, string expected)
    {
        // Arrange, Act.
        var actual = TryParseChangeRecord(line, out _, out var error);

        // Assert.
        Assert.IsFalse(actual);
        Assert.AreEqual(expected, error, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LineParser.TryParseChangeRecord(ReadOnlySpan{char}, out ChangeType, out string?)"/>
    /// with valid data returns the expected results.
    /// </summary>
    /// <param name="line">The original line of text representing the changerecord.</param>
    /// <param name="expected">The expected changerecord type.</param>
    [TestMethod]
    [DynamicData(nameof(ChangeRecordValidData))]
    public void TryParseChangeRecord_WithValidData_ReturnsExpectedResults(string line, ChangeType expected)
    {
        // Arrange, Act.
        var actual = TryParseChangeRecord(line, out var changeType, out var error);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(expected, changeType);
        Assert.IsNull(error);
    }
}