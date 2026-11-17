namespace LdifHelper.Tests.Constructor;

/// <summary>
/// Represents constructor tests for the <see cref="LdifModSpecDeleteEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecDeleteEntryTests : LdifModSpecEntryConstructorTestsBase<LdifModSpecDeleteEntry>
{
    /// <inheritdoc/>
    protected override LdifModSpecDeleteEntry Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes) =>
        new(name, options, attributes);
}