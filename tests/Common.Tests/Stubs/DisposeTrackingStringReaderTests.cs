namespace Common.Stubs;

/// <summary>
/// Represents tests for the <see cref="DisposeTrackingStringReader"/> stub.
/// </summary>
[TestClass]
public sealed class DisposeTrackingStringReaderTests
{
    /// <summary>
    /// Verifies that disposing an open <see cref="DisposeTrackingStringReader"/> sets <see cref="DisposeTrackingStringReader.IsDisposed"/>.
    /// </summary>
    [TestMethod]
    public void Dispose_WithOpenReader_ShouldSetIsDisposed()
    {
        // Arrange.
        const string content = "abc";
        var reader = new DisposeTrackingStringReader(content);

        // Act.
        reader.Dispose();

        // Assert.
        Assert.IsTrue(reader.IsDisposed);
    }

    /// <summary>
    /// Verifies that <see cref="DisposeTrackingStringReader.IsDisposed"/> returns false before the reader is disposed.
    /// </summary>
    [TestMethod]
    public void IsDisposed_WithOpenReader_ReturnsFalse()
    {
        // Arrange.
        const string content = "abc";
        using var reader = new DisposeTrackingStringReader(content);

        // Assert.
        Assert.IsFalse(reader.IsDisposed);
    }
}