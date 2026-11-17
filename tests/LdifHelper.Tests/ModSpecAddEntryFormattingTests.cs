namespace LdifHelper;

/// <summary>
/// Represents formatting tests for the <see cref="ModSpecAddEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecAddEntryFormattingTests : ModSpecEntryFormattingTestsBase<ModSpecAddEntry>
{
    /// <inheritdoc/>
    protected override ModSpecAddEntry Create(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new(name, options, attributes);
}