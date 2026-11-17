namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality contract tests for the <see cref="LdifChangeModifyRecord"/> class.
/// </summary>
[TestClass]
public sealed class LdifChangeModifyRecordContractTests : EqualityContractTestsBase<LdifChangeModifyRecord>
{
    /// <inheritdoc/>
    protected override bool AreEqual(LdifChangeModifyRecord? left, LdifChangeModifyRecord? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(LdifChangeModifyRecord? left, LdifChangeModifyRecord? right) => left != right;

    /// <inheritdoc/>
    protected override LdifChangeModifyRecord CreateDifferent() => new("cn=Alice,dc=example,dc=com", [], [new LdifModSpecAddEntry("cn", [], [new("cn", [], "Bob", false)])]);

    /// <inheritdoc/>
    protected override LdifChangeModifyRecord CreateEqual() => new("cn=Alice,dc=example,dc=com", [], [new LdifModSpecAddEntry("cn", [], [new("cn", [], "Alicia", false)])]);

    /// <inheritdoc/>
    protected override LdifChangeModifyRecord CreateLeft() => new("cn=Alice,dc=example,dc=com", [], [new LdifModSpecAddEntry("cn", [], [new("cn", [], "Alicia", false)])]);
}