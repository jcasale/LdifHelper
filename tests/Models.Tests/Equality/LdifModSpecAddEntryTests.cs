namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality tests for the <see cref="LdifModSpecAddEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecAddEntryTests : LdifModSpecEntryEqualityTestsBase<LdifModSpecAddEntry>
{
    /// <inheritdoc/>
    protected override LdifModSpecAddEntry Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new(name, options, attributes);

    /// <inheritdoc/>
    protected override LdifModSpec CreateOtherType(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new LdifModSpecDeleteEntry(name, options, attributes);
}