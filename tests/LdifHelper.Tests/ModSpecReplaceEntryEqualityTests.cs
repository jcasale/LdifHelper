namespace LdifHelper;

/// <summary>
/// Represents equality tests for the <see cref="ModSpecReplaceEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecReplaceEntryEqualityTests : ModSpecEntryEqualityTestsBase<ModSpecReplaceEntry>
{
    /// <inheritdoc/>
    protected override ModSpecReplaceEntry Create(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new(name, options, attributes);

    /// <inheritdoc/>
    protected override ModSpec CreateOtherType(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new ModSpecAddEntry(name, options, attributes);
}