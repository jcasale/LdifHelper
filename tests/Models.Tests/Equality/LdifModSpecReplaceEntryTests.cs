namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality tests for the <see cref="LdifModSpecReplaceEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecReplaceEntryTests : LdifModSpecEntryEqualityTestsBase<LdifModSpecReplaceEntry>
{
    /// <inheritdoc/>
    protected override LdifModSpecReplaceEntry Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new(name, options, attributes);

    /// <inheritdoc/>
    protected override LdifModSpec CreateOtherType(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new LdifModSpecAddEntry(name, options, attributes);
}