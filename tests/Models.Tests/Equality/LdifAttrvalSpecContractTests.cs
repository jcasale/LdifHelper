namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality contract tests for the <see cref="LdifAttrvalSpec"/> class.
/// </summary>
[TestClass]
public sealed class LdifAttrvalSpecContractTests : EqualityContractTestsBase<LdifAttrvalSpec>
{
    /// <inheritdoc/>
    protected override bool AreEqual(LdifAttrvalSpec? left, LdifAttrvalSpec? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(LdifAttrvalSpec? left, LdifAttrvalSpec? right) => left != right;

    /// <inheritdoc/>
    protected override LdifAttrvalSpec CreateDifferent() => new("cn", ["lang-en"], "Bob", false);

    /// <inheritdoc/>
    protected override LdifAttrvalSpec CreateEqual() => new("cn", ["lang-en"], "Alice", false);

    /// <inheritdoc/>
    protected override LdifAttrvalSpec CreateLeft() => new("cn", ["lang-en"], "Alice", false);
}