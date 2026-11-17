namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality contract tests for the <see cref="LdifChangeModDnRecord"/> class.
/// </summary>
[TestClass]
public sealed class LdifChangeModDnRecordContractTests : EqualityContractTestsBase<LdifChangeModDnRecord>
{
    /// <inheritdoc/>
    protected override bool AreEqual(LdifChangeModDnRecord? left, LdifChangeModDnRecord? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(LdifChangeModDnRecord? left, LdifChangeModDnRecord? right) => left != right;

    /// <inheritdoc/>
    protected override LdifChangeModDnRecord CreateDifferent() => new("cn=Alice,dc=example,dc=com", [], "cn=Alicia", false, "ou=People,dc=example,dc=com");

    /// <inheritdoc/>
    protected override LdifChangeModDnRecord CreateEqual() => new("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, "ou=People,dc=example,dc=com");

    /// <inheritdoc/>
    protected override LdifChangeModDnRecord CreateLeft() => new("cn=Alice,dc=example,dc=com", [], "cn=Alicia", true, "ou=People,dc=example,dc=com");
}