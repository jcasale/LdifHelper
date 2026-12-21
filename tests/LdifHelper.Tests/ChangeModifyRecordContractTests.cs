namespace LdifHelper;

/// <summary>
/// Represents equality contract tests for the <see cref="ChangeModifyRecord"/> class.
/// </summary>
[TestClass]
public sealed class ChangeModifyRecordContractTests : EqualityContractTestsBase<ChangeModifyRecord>
{
    /// <inheritdoc/>
    protected override bool AreEqual(ChangeModifyRecord? left, ChangeModifyRecord? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(ChangeModifyRecord? left, ChangeModifyRecord? right) => left != right;

    /// <inheritdoc/>
    protected override ChangeModifyRecord CreateDifferent() => new("cn=Alice,dc=example,dc=com", [], [new ModSpecAddEntry("cn", [], [new("cn", [], "Bob", false)])]);

    /// <inheritdoc/>
    protected override ChangeModifyRecord CreateEqual() => new("cn=Alice,dc=example,dc=com", [], [new ModSpecAddEntry("cn", [], [new("cn", [], "Alicia", false)])]);

    /// <inheritdoc/>
    protected override ChangeModifyRecord CreateLeft() => new("cn=Alice,dc=example,dc=com", [], [new ModSpecAddEntry("cn", [], [new("cn", [], "Alicia", false)])]);
}