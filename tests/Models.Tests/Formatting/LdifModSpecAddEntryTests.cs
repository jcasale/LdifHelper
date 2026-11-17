namespace LdifHelper.Tests.Formatting;

/// <summary>
/// Represents formatting tests for the <see cref="LdifModSpecAddEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecAddEntryTests : LdifModSpecEntryFormattingTestsBase<LdifModSpecAddEntry>
{
    /// <inheritdoc/>
    protected override LdifModSpecAddEntry Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new(name, options, attributes);
}