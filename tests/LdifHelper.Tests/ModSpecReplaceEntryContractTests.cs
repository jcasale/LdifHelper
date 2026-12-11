namespace LdifHelper;

/// <summary>
/// Represents equality contract tests for the <see cref="ModSpecReplaceEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecReplaceEntryContractTests : EqualityContractTestsBase<ModSpecReplaceEntry>
{
    /// <inheritdoc/>
    protected override bool AreEqual(ModSpecReplaceEntry? left, ModSpecReplaceEntry? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(ModSpecReplaceEntry? left, ModSpecReplaceEntry? right) => left != right;

    /// <inheritdoc/>
    protected override ModSpecReplaceEntry CreateDifferent() => new("description", [], [new("description", [], "Manager", false)]);

    /// <inheritdoc/>
    protected override ModSpecReplaceEntry CreateEqual() => new("description", [], [new("description", [], "Engineer", false)]);

    /// <inheritdoc/>
    protected override ModSpecReplaceEntry CreateLeft() => new("description", [], [new("description", [], "Engineer", false)]);
}