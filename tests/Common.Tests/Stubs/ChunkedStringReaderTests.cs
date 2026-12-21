namespace Common.Stubs;

/// <summary>
/// Represents tests for the <see cref="ChunkedStringReader"/> stub.
/// </summary>
[TestClass]
public sealed class ChunkedStringReaderTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="ChunkedStringReader.ReadAsync(Memory{char}, CancellationToken)"/> with a buffer
    /// that is smaller than the chunk length fills only the buffer.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithBufferSmallerThanChunkLength_ReturnsBufferLength()
    {
        // Arrange.
        const int bufferLength = 2;
        const string content = "abc";
        var buffer = new char[bufferLength];
        using var reader = new ChunkedStringReader(content, 3);

        // Act.
        var actual = await reader.ReadAsync(buffer.AsMemory(), TestContext.CancellationToken);

        // Assert.
        Assert.AreEqual(bufferLength, actual);
        Assert.AreEqual("ab", new(buffer), StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="ChunkedStringReader.ReadAsync(Memory{char}, CancellationToken)"/> with a token that is already canceled throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithCanceledToken_ShouldThrow()
    {
        // Arrange.
        const string content = "abc";
        var buffer = new char[3];
        using var reader = new ChunkedStringReader(content, 3);
        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        // Act and Assert.
        await Assert.ThrowsExactlyAsync<OperationCanceledException>(
            async () => _ = await reader.ReadAsync(buffer.AsMemory(), source.Token),
            "Expected the read with a canceled token to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="ChunkedStringReader.ReadAsync(Memory{char}, CancellationToken)"/> until the end
    /// of the input returns the content in chunks that do not exceed the chunk length.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithContentLongerThanChunkLength_ReturnsContentInChunks()
    {
        // Arrange.
        const string content = "abcde";
        string[] expected = ["ab", "cd", "e"];
        var buffer = new char[10];
        using var reader = new ChunkedStringReader(content, 2);

        // Act.
        var actual = new List<string>();
        int charsRead;

        while ((charsRead = await reader.ReadAsync(buffer.AsMemory(), TestContext.CancellationToken)) > 0)
        {
            actual.Add(new(buffer, 0, charsRead));
        }

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }
}