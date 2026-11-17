namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality contract tests for the <see cref="LdifChangeAddRecord"/> class.
/// </summary>
[TestClass]
public sealed class LdifChangeAddRecordContractTests : EqualityContractTestsBase<LdifChangeAddRecord>
{
    /// <inheritdoc/>
    protected override bool AreEqual(LdifChangeAddRecord? left, LdifChangeAddRecord? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(LdifChangeAddRecord? left, LdifChangeAddRecord? right) => left != right;

    /// <inheritdoc/>
    protected override LdifChangeAddRecord CreateDifferent() => new("cn=Alice,dc=example,dc=com", [], [new("cn", [], "Alice", false)]);

    /// <inheritdoc/>
    protected override LdifChangeAddRecord CreateEqual() => new("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)], [new("cn", [], "Alice", false)]);

    /// <inheritdoc/>
    protected override LdifChangeAddRecord CreateLeft() => new("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)], [new("cn", [], "Alice", false)]);
}