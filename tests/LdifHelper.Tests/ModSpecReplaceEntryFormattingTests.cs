namespace LdifHelper;

/// <summary>
/// Represents formatting tests for the <see cref="ModSpecReplaceEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecReplaceEntryFormattingTests : ModSpecEntryFormattingTestsBase<ModSpecReplaceEntry>
{
    /// <inheritdoc/>
    protected override ModSpecReplaceEntry Create(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new(name, options, attributes);
}