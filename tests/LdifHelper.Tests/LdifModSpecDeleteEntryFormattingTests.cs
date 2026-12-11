namespace LdifHelper;

/// <summary>
/// Represents formatting tests for the <see cref="LdifModSpecDeleteEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecDeleteEntryFormattingTests : LdifModSpecEntryFormattingTestsBase<LdifModSpecDeleteEntry>
{
    /// <inheritdoc/>
    protected override LdifModSpecDeleteEntry Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new(name, options, attributes);
}