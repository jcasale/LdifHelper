namespace LdifHelper;

/// <summary>
/// Represents equality contract tests for the <see cref="AttrvalRecord"/> class.
/// </summary>
[TestClass]
public sealed class AttrvalRecordContractTests : EqualityContractTestsBase<AttrvalRecord>
{
    /// <inheritdoc/>
    protected override bool AreEqual(AttrvalRecord? left, AttrvalRecord? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(AttrvalRecord? left, AttrvalRecord? right) => left != right;

    /// <inheritdoc/>
    protected override AttrvalRecord CreateDifferent() => new("cn=Bob,dc=example,dc=com", [new("cn", [], "Alice", false)]);

    /// <inheritdoc/>
    protected override AttrvalRecord CreateEqual() => new("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);

    /// <inheritdoc/>
    protected override AttrvalRecord CreateLeft() => new("cn=Alice,dc=example,dc=com", [new("cn", [], "Alice", false)]);
}