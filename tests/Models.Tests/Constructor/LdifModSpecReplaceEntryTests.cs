namespace LdifHelper.Tests.Constructor;

/// <summary>
/// Represents constructor tests for the <see cref="LdifModSpecReplaceEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecReplaceEntryTests : LdifModSpecEntryConstructorTestsBase<LdifModSpecReplaceEntry>
{
    /// <inheritdoc/>
    protected override LdifModSpecReplaceEntry Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new(name, options, attributes);
}