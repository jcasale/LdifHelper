namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents equality contract tests for the <see cref="LdifModSpecDeleteEntry"/> class.
/// </summary>
[TestClass]
public sealed class LdifModSpecDeleteEntryContractTests : EqualityContractTestsBase<LdifModSpecDeleteEntry>
{
    /// <inheritdoc/>
    protected override bool AreEqual(LdifModSpecDeleteEntry? left, LdifModSpecDeleteEntry? right) => left == right;

    /// <inheritdoc/>
    protected override bool AreNotEqual(LdifModSpecDeleteEntry? left, LdifModSpecDeleteEntry? right) => left != right;

    /// <inheritdoc/>
    protected override LdifModSpecDeleteEntry CreateDifferent() => new("description", [], [new("description", [], "Manager", false)]);

    /// <inheritdoc/>
    protected override LdifModSpecDeleteEntry CreateEqual() => new("description", [], [new("description", [], "Engineer", false)]);

    /// <inheritdoc/>
    protected override LdifModSpecDeleteEntry CreateLeft() => new("description", [], [new("description", [], "Engineer", false)]);
}