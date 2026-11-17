namespace LdifHelper;

/// <summary>
/// Represents equality contract tests for the <see cref="ChangeDeleteRecord"/> class.
/// </summary>
[TestClass]
public sealed class ChangeDeleteRecordContractTests : EqualityContractTestsBase<ChangeDeleteRecord>
{
    /// <inheritdoc/>
    protected override bool AreEqual(ChangeDeleteRecord? left, ChangeDeleteRecord? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(ChangeDeleteRecord? left, ChangeDeleteRecord? right) => left != right;

    /// <inheritdoc/>
    protected override ChangeDeleteRecord CreateDifferent() => new("cn=Bob,dc=example,dc=com", [new("1.2.3.4", true, "value", false)]);

    /// <inheritdoc/>
    protected override ChangeDeleteRecord CreateEqual() => new("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)]);

    /// <inheritdoc/>
    protected override ChangeDeleteRecord CreateLeft() => new("cn=Alice,dc=example,dc=com", [new("1.2.3.4", true, "value", false)]);
}