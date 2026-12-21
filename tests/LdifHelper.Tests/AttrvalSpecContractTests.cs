namespace LdifHelper;

/// <summary>
/// Represents equality contract tests for the <see cref="AttrvalSpec"/> class.
/// </summary>
[TestClass]
public sealed class AttrvalSpecContractTests : EqualityContractTestsBase<AttrvalSpec>
{
    /// <inheritdoc/>
    protected override bool AreEqual(AttrvalSpec? left, AttrvalSpec? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(AttrvalSpec? left, AttrvalSpec? right) => left != right;

    /// <inheritdoc/>
    protected override AttrvalSpec CreateDifferent() => new("cn", ["lang-en"], "Bob", false);

    /// <inheritdoc/>
    protected override AttrvalSpec CreateEqual() => new("cn", ["lang-en"], "Alice", false);

    /// <inheritdoc/>
    protected override AttrvalSpec CreateLeft() => new("cn", ["lang-en"], "Alice", false);
}