namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality tests for the <see cref="LdifModSpecDeleteEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecDeleteEntryTests : LdifModSpecEntryEqualityTestsBase<LdifModSpecDeleteEntry>
{
    /// <inheritdoc/>
    protected override LdifModSpecDeleteEntry Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new(name, options, attributes);

    /// <inheritdoc/>
    protected override LdifModSpec CreateOtherType(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new LdifModSpecReplaceEntry(name, options, attributes);
}