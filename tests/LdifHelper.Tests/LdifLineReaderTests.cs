namespace LdifHelper;

using Common.Stubs;

/// <summary>
/// Represents tests for the construction and disposal of the <see cref="LdifLineReader"/> class.
/// </summary>
[TestClass]
public class LdifLineReaderTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that creating a <see cref="LdifLineReader"/> with the smallest buffer length accepted reads the content.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task Ctor_WithBufferLengthAtMinimum_ShouldReadContent()
    {
        // Arrange.
        const string content = "version: 1";

        using var reader = new StringReader(content);
        using var lineReader = new LdifLineReader(reader, bufferLength: 256);

        // Act.
        var actual = await lineReader.ReadAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(content, lineReader.Current.ToString(), StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that creating a <see cref="LdifLineReader"/> with a buffer length below the minimum throws an exception.
    /// </summary>
    /// <param name="bufferLength">The buffer length under test.</param>
    [TestMethod]
    [DataRow(255)]
    [DataRow(0)]
    [DataRow(-1)]
    public void Ctor_WithBufferLengthBelowMinimum_ShouldThrow(int bufferLength)
    {
        // Arrange.
        using var reader = new StringReader(string.Empty);

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new LdifLineReader(reader, bufferLength: bufferLength),
            "Expected the buffer length below the minimum to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(bufferLength), actual.ParamName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that creating a <see cref="LdifLineReader"/> with a maximum line length that is not positive throws an exception.
    /// </summary>
    /// <param name="maxLineLength">The maximum line length under test.</param>
    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(int.MinValue)]
    public void Ctor_WithMaxLineLengthNotPositive_ShouldThrow(int maxLineLength)
    {
        // Arrange.
        using var reader = new StringReader(string.Empty);

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new LdifLineReader(reader, maxLineLength: maxLineLength),
            "Expected the maximum line length that is not positive to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(maxLineLength), actual.ParamName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that creating a <see cref="LdifLineReader"/> with a null reader throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithNullReader_ShouldThrow()
    {
        // Arrange.
        TextReader? textReader = null;

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentNullException>(
            () => new LdifLineReader(textReader!),
            "Expected the null reader to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(textReader), actual.ParamName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that reading <see cref="LdifLineReader.Current"/> after the reader is disposed throws an exception.
    /// </summary>
    [TestMethod]
    public void Current_WithDisposedReader_ShouldThrow()
    {
        // Arrange.
        var lineReader = new LdifLineReader(new StringReader("version: 1"));
        lineReader.Dispose();

        // Act, Assert.
        Assert.ThrowsExactly<ObjectDisposedException>(
            () => _ = lineReader.Current.Length,
            "Expected the current line of a disposed reader to throw an exception.");
    }

    /// <summary>
    /// Verifies that reading <see cref="LdifLineReader.CurrentMemory"/> after the reader is disposed throws an exception.
    /// </summary>
    [TestMethod]
    public void CurrentMemory_WithDisposedReader_ShouldThrow()
    {
        // Arrange.
        var lineReader = new LdifLineReader(new StringReader("version: 1"));
        lineReader.Dispose();

        // Act, Assert.
        Assert.ThrowsExactly<ObjectDisposedException>(
            () => _ = lineReader.CurrentMemory,
            "Expected the current memory of a disposed reader to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.Dispose"/> more than once does not throw an exception.
    /// </summary>
    [TestMethod]
    public void Dispose_CalledMultipleTimes_ShouldNotThrow()
    {
        // Arrange.
        using var reader = new DisposeTrackingStringReader("version: 1");
        var lineReader = new LdifLineReader(reader);

        // Act.
        lineReader.Dispose();
        lineReader.Dispose();

        var actual = reader.IsDisposed;

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.Dispose"/> with leave open set to false disposes the underlying reader.
    /// </summary>
    [TestMethod]
    public void Dispose_WithLeaveOpenFalse_ShouldDisposeReader()
    {
        // Arrange.
        using var reader = new DisposeTrackingStringReader("version: 1");
        var lineReader = new LdifLineReader(reader, leaveOpen: false);

        // Act.
        lineReader.Dispose();

        var actual = reader.IsDisposed;

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.Dispose"/> with leave open set to true leaves the underlying reader open.
    /// </summary>
    [TestMethod]
    public void Dispose_WithLeaveOpenTrue_ShouldLeaveReaderOpen()
    {
        // Arrange.
        using var reader = new DisposeTrackingStringReader("version: 1");
        var lineReader = new LdifLineReader(reader, leaveOpen: true);

        // Act.
        lineReader.Dispose();

        var actual = reader.IsDisposed;

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that reading <see cref="LdifLineReader.EndLineNumber"/> after the reader is disposed throws an exception.
    /// </summary>
    [TestMethod]
    public void EndLineNumber_WithDisposedReader_ShouldThrow()
    {
        // Arrange.
        var lineReader = new LdifLineReader(new StringReader("version: 1"));
        lineReader.Dispose();

        // Act, Assert.
        Assert.ThrowsExactly<ObjectDisposedException>(
            () => _ = lineReader.EndLineNumber,
            "Expected the end line number of a disposed reader to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineReader.ReadAsync(CancellationToken)"/> after the reader is disposed returns a faulted task instead of throwing.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task ReadAsync_WithDisposedReader_ShouldThrow()
    {
        // Arrange.
        var lineReader = new LdifLineReader(new StringReader("version: 1"));
        lineReader.Dispose();

        // Act.
        var actual = lineReader.ReadAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsTrue(actual.IsFaulted);

        await Assert.ThrowsExactlyAsync<ObjectDisposedException>(
            async () => await actual,
            "Expected the read of a disposed reader to throw an exception.");
    }

    /// <summary>
    /// Verifies that reading <see cref="LdifLineReader.StartLineNumber"/> after the reader is disposed throws an exception.
    /// </summary>
    [TestMethod]
    public void StartLineNumber_WithDisposedReader_ShouldThrow()
    {
        // Arrange.
        var lineReader = new LdifLineReader(new StringReader("version: 1"));
        lineReader.Dispose();

        // Act, Assert.
        Assert.ThrowsExactly<ObjectDisposedException>(
            () => _ = lineReader.StartLineNumber,
            "Expected the start line number of a disposed reader to throw an exception.");
    }
}