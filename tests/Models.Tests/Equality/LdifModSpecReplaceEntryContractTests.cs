namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality contract tests for the <see cref="LdifModSpecReplaceEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecReplaceEntryContractTests : EqualityContractTestsBase<LdifModSpecReplaceEntry>
{
    /// <inheritdoc/>
    protected override bool AreEqual(LdifModSpecReplaceEntry? left, LdifModSpecReplaceEntry? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(LdifModSpecReplaceEntry? left, LdifModSpecReplaceEntry? right) => left != right;

    /// <inheritdoc/>
    protected override LdifModSpecReplaceEntry CreateDifferent() => new("description", [], [new("description", [], "Manager", false)]);

    /// <inheritdoc/>
    protected override LdifModSpecReplaceEntry CreateEqual() => new("description", [], [new("description", [], "Engineer", false)]);

    /// <inheritdoc/>
    protected override LdifModSpecReplaceEntry CreateLeft() => new("description", [], [new("description", [], "Engineer", false)]);
}