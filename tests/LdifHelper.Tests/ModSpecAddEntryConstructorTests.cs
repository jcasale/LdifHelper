namespace LdifHelper;

/// <summary>
/// Represents constructor tests for the <see cref="ModSpecAddEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecAddEntryConstructorTests : ModSpecEntryConstructorTestsBase<ModSpecAddEntry>
{
    /// <inheritdoc/>
    protected override ModSpecAddEntry Create(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new(name, options, attributes);
}