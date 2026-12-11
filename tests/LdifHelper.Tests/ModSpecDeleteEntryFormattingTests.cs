namespace LdifHelper;

/// <summary>
/// Represents formatting tests for the <see cref="ModSpecDeleteEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecDeleteEntryFormattingTests : ModSpecEntryFormattingTestsBase<ModSpecDeleteEntry>
{
    /// <inheritdoc/>
    protected override ModSpecDeleteEntry Create(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new(name, options, attributes);
}