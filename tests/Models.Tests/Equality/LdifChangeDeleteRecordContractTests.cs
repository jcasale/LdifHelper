namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality contract tests for the <see cref="LdifChangeDeleteRecord"/> class.
/// </summary>
[TestClass]
public sealed class LdifChangeDeleteRecordContractTests : EqualityContractTestsBase<LdifChangeDeleteRecord>
{
    /// <inheritdoc/>
    protected override bool AreEqual(LdifChangeDeleteRecord? left, LdifChangeDeleteRecord? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(LdifChangeDeleteRecord? left, LdifChangeDeleteRecord? right) => left != right;

    /// <inheritdoc/>
    protected override LdifChangeDeleteRecord CreateDifferent() => new("cn=Bob,dc=example,dc=com", [new("1.2.3.4", true, "value", false)]);

    /// <inheritdoc/>
    protected override LdifChangeDeleteRecord CreateEqual() => new("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)]);

    /// <inheritdoc/>
    protected override LdifChangeDeleteRecord CreateLeft() => new("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)]);
}