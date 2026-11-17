namespace LdifHelper.Tests.Constructor;

/// <summary>
/// Represents constructor tests for the <see cref="LdifModSpecAddEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecAddEntryTests : LdifModSpecEntryConstructorTestsBase<LdifModSpecAddEntry>
{
    /// <inheritdoc/>
    protected override LdifModSpecAddEntry Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new(name, options, attributes);
}