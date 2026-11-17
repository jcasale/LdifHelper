namespace LdifHelper;

/// <summary>
/// Represents equality contract tests for the <see cref="ModSpecAddEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecAddEntryContractTests : EqualityContractTestsBase<ModSpecAddEntry>
{
    /// <inheritdoc/>
    protected override bool AreEqual(ModSpecAddEntry? left, ModSpecAddEntry? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(ModSpecAddEntry? left, ModSpecAddEntry? right) => left != right;

    /// <inheritdoc/>
    protected override ModSpecAddEntry CreateDifferent() => new("description", [], [new("description", [], "Manager", false)]);

    /// <inheritdoc/>
    protected override ModSpecAddEntry CreateEqual() => new("description", [], [new("description", [], "Engineer", false)]);

    /// <inheritdoc/>
    protected override ModSpecAddEntry CreateLeft() => new("description", [], [new("description", [], "Engineer", false)]);
}