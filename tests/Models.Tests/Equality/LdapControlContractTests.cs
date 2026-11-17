namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality contract tests for the <see cref="LdapControl"/> class.
/// </summary>
[TestClass]
public sealed class LdapControlContractTests : EqualityContractTestsBase<LdapControl>
{
    /// <inheritdoc/>
    protected override bool AreEqual(LdapControl? left, LdapControl? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(LdapControl? left, LdapControl? right) => left != right;

    /// <inheritdoc/>
    protected override LdapControl CreateDifferent() => new("1.2.3.5", true, "value", false);

    /// <inheritdoc/>
    protected override LdapControl CreateEqual() => new("1.2.3.4", true, "value", false);

    /// <inheritdoc/>
    protected override LdapControl CreateLeft() => new("1.2.3.4", true, "value", false);
}