namespace LdifHelper;

/// <summary>
/// Represents constructor tests for the <see cref="LdifModSpecReplaceEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecReplaceEntryConstructorTests : LdifModSpecEntryConstructorTestsBase<LdifModSpecReplaceEntry>
{
    /// <inheritdoc/>
    protected override LdifModSpecReplaceEntry Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new(name, options, attributes);
}