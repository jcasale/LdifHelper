namespace Common.Stubs;

/// <summary>
/// Represents tests for the <see cref="FailingStringReader"/> stub.
/// </summary>
[TestClass]
public sealed class FailingStringReaderTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="FailingStringReader.ReadAsync(Memory{char}, CancellationToken)"/> with a buffer
    /// that is larger than the number of chars before the failure returns only those chars.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithCharsRemainingBeforeFailure_ReturnsOnlyRemainingChars()
    {
        // Arrange.
        const int charsBeforeFailure = 2;
        const string content = "abc";
        var buffer = new char[3];
        using var reader = new FailingStringReader(content, charsBeforeFailure, new IOException("The read failed."));

        // Act.
        var actual = await reader.ReadAsync(buffer.AsMemory(), TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(charsBeforeFailure, actual);
        Assert.AreEqual("ab", new(buffer, 0, actual), StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="FailingStringReader.ReadAsync(Memory{char}, CancellationToken)"/>
    /// with no chars left before the failure throws the supplied exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithNoCharsRemainingBeforeFailure_ShouldThrow()
    {
        // Arrange.
        const int charsBeforeFailure = 2;
        const string content = "abc";
        var expected = new IOException("The read failed.");
        var buffer = new char[2];
        using var reader = new FailingStringReader(content, charsBeforeFailure, expected);
        var charsRead = await reader.ReadAsync(buffer.AsMemory(), TestContext.CancellationToken);

        Assert.AreEqual(charsBeforeFailure, charsRead);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<IOException>(
            async () => _ = await reader.ReadAsync(buffer.AsMemory(), TestContext.CancellationToken),
            "Expected the read after the permitted chars to throw an exception.");

        // Assert.
        Assert.AreSame(expected, actual);
    }
}