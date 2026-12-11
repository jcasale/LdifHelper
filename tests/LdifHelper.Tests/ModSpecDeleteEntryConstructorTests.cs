namespace LdifHelper;

/// <summary>
/// Represents constructor tests for the <see cref="ModSpecDeleteEntry"/> class.
/// </summary>
[TestClass]
public sealed class ModSpecDeleteEntryConstructorTests : ModSpecEntryConstructorTestsBase<ModSpecDeleteEntry>
{
    /// <inheritdoc/>
    protected override ModSpecDeleteEntry Create(string name, IEnumerable<string> options, IEnumerable<AttrvalSpec> attributes) =>
        new(name, options, attributes);
}