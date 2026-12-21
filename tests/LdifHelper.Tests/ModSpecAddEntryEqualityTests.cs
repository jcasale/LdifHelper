namespace LdifHelper;

/// <summary>
/// Represents equality tests for the <see cref="ModSpecAddEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecAddEntryEqualityTests : ModSpecEntryEqualityTestsBase<ModSpecAddEntry>
{
    /// <inheritdoc/>
    protected override ModSpecAddEntry Create(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new(name, options, attributes);

    /// <inheritdoc/>
    protected override ModSpec CreateOtherType(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new ModSpecDeleteEntry(name, options, attributes);
}