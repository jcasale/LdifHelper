namespace LdifHelper;

/// <summary>
/// Represents equality contract tests for the <see cref="ChangeAddRecord"/> class.
/// </summary>
[TestClass]
public sealed class ChangeAddRecordContractTests : EqualityContractTestsBase<ChangeAddRecord>
{
    /// <inheritdoc/>
    protected override bool AreEqual(ChangeAddRecord? left, ChangeAddRecord? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(ChangeAddRecord? left, ChangeAddRecord? right) => left != right;

    /// <inheritdoc/>
    protected override ChangeAddRecord CreateDifferent() => new("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alice", false)]);

    /// <inheritdoc/>
    protected override ChangeAddRecord CreateEqual() => new("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)], [new("cn", [], "Alice", false)]);

    /// <inheritdoc/>
    protected override ChangeAddRecord CreateLeft() => new("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)], [new("cn", [], "Alice", false)]);
}