namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality contract tests for the <see cref="LdifModSpecAddEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecAddEntryContractTests : EqualityContractTestsBase<LdifModSpecAddEntry>
{
    /// <inheritdoc/>
    protected override bool AreEqual(LdifModSpecAddEntry? left, LdifModSpecAddEntry? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(LdifModSpecAddEntry? left, LdifModSpecAddEntry? right) => left != right;

    /// <inheritdoc/>
    protected override LdifModSpecAddEntry CreateDifferent() => new("description", [], [new("description", [], "Manager", false)]);

    /// <inheritdoc/>
    protected override LdifModSpecAddEntry CreateEqual() => new("description", [], [new("description", [], "Engineer", false)]);

    /// <inheritdoc/>
    protected override LdifModSpecAddEntry CreateLeft() => new("description", [], [new("description", [], "Engineer", false)]);
}