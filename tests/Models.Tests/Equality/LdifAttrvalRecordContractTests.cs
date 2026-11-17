namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality contract tests for the <see cref="LdifAttrvalRecord"/> class.
/// </summary>
[TestClass]
public sealed class LdifAttrvalRecordContractTests : EqualityContractTestsBase<LdifAttrvalRecord>
{
    /// <inheritdoc/>
    protected override bool AreEqual(LdifAttrvalRecord? left, LdifAttrvalRecord? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(LdifAttrvalRecord? left, LdifAttrvalRecord? right) => left != right;

    /// <inheritdoc/>
    protected override LdifAttrvalRecord CreateDifferent() => new("cn=Bob,dc=example,dc=com", [new("cn", [], "Alice", false)]);

    /// <inheritdoc/>
    protected override LdifAttrvalRecord CreateEqual() => new("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);

    /// <inheritdoc/>
    protected override LdifAttrvalRecord CreateLeft() => new("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);
}