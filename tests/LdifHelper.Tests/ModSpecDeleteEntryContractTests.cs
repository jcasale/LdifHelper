namespace LdifHelper;

/// <summary>
/// Represents equality contract tests for the <see cref="ModSpecDeleteEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecDeleteEntryContractTests : EqualityContractTestsBase<ModSpecDeleteEntry>
{
    /// <inheritdoc/>
    protected override bool AreEqual(ModSpecDeleteEntry? left, ModSpecDeleteEntry? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(ModSpecDeleteEntry? left, ModSpecDeleteEntry? right) => left != right;

    /// <inheritdoc/>
    protected override ModSpecDeleteEntry CreateDifferent() => new("description", [], [new("description", [], "Manager", false)]);

    /// <inheritdoc/>
    protected override ModSpecDeleteEntry CreateEqual() => new("description", [], [new("description", [], "Engineer", false)]);

    /// <inheritdoc/>
    protected override ModSpecDeleteEntry CreateLeft() => new("description", [], [new("description", [], "Engineer", false)]);
}