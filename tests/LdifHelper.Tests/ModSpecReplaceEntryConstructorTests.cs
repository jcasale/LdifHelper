namespace LdifHelper;

/// <summary>
/// Represents constructor tests for the <see cref="ModSpecReplaceEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecReplaceEntryConstructorTests : ModSpecEntryConstructorTestsBase<ModSpecReplaceEntry>
{
    /// <inheritdoc/>
    protected override ModSpecReplaceEntry Create(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new(name, options, attributes);
}