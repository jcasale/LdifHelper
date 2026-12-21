namespace LdifHelper;

/// <summary>
/// Represents equality contract tests for the <see cref="ChangeModDnRecord"/> class.
/// </summary>
[TestClass]
public sealed class ChangeModDnRecordContractTests : EqualityContractTestsBase<ChangeModDnRecord>
{
    /// <inheritdoc/>
    protected override bool AreEqual(ChangeModDnRecord? left, ChangeModDnRecord? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(ChangeModDnRecord? left, ChangeModDnRecord? right) => left != right;

    /// <inheritdoc/>
    protected override ChangeModDnRecord CreateDifferent() => new("cn=Alice,dc=example,dc=com", [], "cn=Alicia", false, "ou=People,dc=example,dc=com");

    /// <inheritdoc/>
    protected override ChangeModDnRecord CreateEqual() => new("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, "ou=People,dc=example,dc=com");

    /// <inheritdoc/>
    protected override ChangeModDnRecord CreateLeft() => new("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, "ou=People,dc=example,dc=com");
}