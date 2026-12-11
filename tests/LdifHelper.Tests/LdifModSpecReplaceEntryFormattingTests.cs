namespace LdifHelper;

/// <summary>
/// Represents formatting tests for the <see cref="LdifModSpecReplaceEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecReplaceEntryFormattingTests : LdifModSpecEntryFormattingTestsBase<LdifModSpecReplaceEntry>
{
    /// <inheritdoc/>
    protected override LdifModSpecReplaceEntry Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new(name, options, attributes);
}