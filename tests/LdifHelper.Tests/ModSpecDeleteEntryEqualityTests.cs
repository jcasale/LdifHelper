namespace LdifHelper;

/// <summary>
/// Represents equality tests for the <see cref="ModSpecDeleteEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecDeleteEntryEqualityTests : ModSpecEntryEqualityTestsBase<ModSpecDeleteEntry>
{
    /// <inheritdoc/>
    protected override ModSpecDeleteEntry Create(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new(name, options, attributes);

    /// <inheritdoc/>
    protected override ModSpec CreateOtherType(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new ModSpecReplaceEntry(name, options, attributes);
}