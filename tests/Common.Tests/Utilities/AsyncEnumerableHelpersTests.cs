namespace Common.Utilities;

using LdifHelper;

using static Common.Utilities.AsyncEnumerableHelpers;

/// <summary>
/// Represents tests for the <see cref="AsyncEnumerableHelpers"/> test utilities.
/// </summary>
[TestClass]
public sealed class AsyncEnumerableHelpersTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="ToAsyncEnumerable(LdifRecord[])"/> with several records returns the same records in order.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ToAsyncEnumerable_WithMultipleRecords_ReturnsRecordsInOrder()
    {
        // Arrange.
        var first = new ChangeDeleteRecord("cn=a", []);
        var second = new ChangeDeleteRecord("cn=b", []);

        // Act.
        var actual = await ToAsyncEnumerable(first, second).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);
        Assert.AreSame(first, actual[0]);
        Assert.AreSame(second, actual[1]);
    }
}