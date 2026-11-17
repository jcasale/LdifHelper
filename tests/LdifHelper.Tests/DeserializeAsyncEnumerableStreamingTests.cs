namespace LdifHelper;

using Common.Stubs;

/// <summary>
/// Represents tests for the laziness, cancellation, partial result and failure behavior of <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>.
/// </summary>
[TestClass]
public class DeserializeAsyncEnumerableStreamingTests
{
    private const string Content =
        """
        dn: cn=a
        cn: a

        dn: cn=b
        cn: b

        dn: cn=c
        cn: c


        """;

    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsync(TextReader, CancellationToken)"/> with a reader
    /// that fails throws an exception reporting the line that could not be read.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsync_WithReaderThatFails_ShouldThrow()
    {
        // Arrange.
        var innerException = new IOException("The data could not be read.");

        // Fail after the first char of line 4, so line 4 is the line being read.
        var charsBeforeFailure = Content.IndexOf("dn: cn=b", StringComparison.Ordinal) + 1;

        using var reader = new FailingStringReader(Content, charsBeforeFailure, innerException);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifLineReaderException>(
            async () => await LdifSerializer.DeserializeAsync(reader, TestContext.CancellationToken),
            "Expected the failing reader to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: An error occurred while attempting to read from the underlying reader.", actual.Message, StringComparer.Ordinal);
        Assert.AreSame(innerException, actual.InnerException);
    }

    /// <summary>
    /// Verifies that stopping the enumeration of <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> early leaves the reader open.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithEnumerationStoppedEarly_ShouldLeaveReaderOpen()
    {
        // Arrange.
        using var reader = new DisposeTrackingStringReader(Content);

        // Act.
        await foreach (var record in LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken))
        {
            Assert.IsNotNull(record);

            break;
        }

        var actual = reader.IsDisposed;

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that enumerating <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a cancellation requested after the first record throws an exception on the next record.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMidEnumerationCancellation_ShouldThrowOnNextRecord()
    {
        // Arrange.
        using var reader = new StringReader(Content);
        using var source = new CancellationTokenSource();
        List<LdifRecord> records = [];

        // Act.
        await Assert.ThrowsAsync<OperationCanceledException>(
            async () =>
            {
                await foreach (var record in LdifSerializer.DeserializeAsyncEnumerable(reader, source.Token))
                {
                    records.Add(record);
                    await source.CancelAsync();
                }
            },
            "Expected a cancellation requested after the first record to throw an exception.");

        // Assert.
        Assert.HasCount(1, records);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// does not read from the reader until the sequence is enumerated.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutEnumerating_ShouldNotReadUntilEnumerated()
    {
        // Arrange.
        using var reader = new CountingStringReader(Content);

        // Act.
        var sequence = LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken);
        var readsBeforeEnumerating = reader.ReadCount;

        await using var enumerator = sequence.GetAsyncEnumerator(TestContext.CancellationToken);
        var hasFirst = await enumerator.MoveNextAsync();
        var readsAfterFirst = reader.ReadCount;

        // Assert.
        Assert.AreEqual(0, readsBeforeEnumerating);
        Assert.IsTrue(hasFirst);
        Assert.AreEqual("cn=a", Assert.IsInstanceOfType<AttrvalRecord>(enumerator.Current).DistinguishedName, StringComparer.Ordinal);
        Assert.IsGreaterThan(0, readsAfterFirst);
    }

    /// <summary>
    /// Verifies that enumerating <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a reader that fails returns the records read before the failure and then throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithReaderThatFailsAfterFirstRecord_ShouldReturnFirstRecordThenThrow()
    {
        // Arrange.
        var innerException = new IOException("The data could not be read.");

        // Fail after the first two chars of line 5, inside the second record.
        var charsBeforeFailure = Content.IndexOf("cn: b", StringComparison.Ordinal) + 2;

        using var reader = new FailingStringReader(Content, charsBeforeFailure, innerException);

        List<LdifRecord> records = [];

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifLineReaderException>(
            async () =>
            {
                await foreach (var record in LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken))
                {
                    records.Add(record);
                }
            },
            "Expected the failing reader to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreSame(innerException, actual.InnerException);
        Assert.HasCount(1, records);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(records[0]);
        Assert.AreEqual("cn=a", r0.DistinguishedName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that enumerating <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a reader that is canceled does not wrap the cancellation exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithReaderThatIsCanceled_ShouldNotWrapException()
    {
        // Arrange.
        var innerException = new OperationCanceledException("Canceled.");
        using var reader = new FailingStringReader(Content, 0, innerException);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<OperationCanceledException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a canceled reader to throw an exception.");

        // Assert.
        Assert.AreSame(innerException, actual);
    }

    /// <summary>
    /// Verifies that enumerating <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a syntax error after the first record returns the first record and then throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithSyntaxErrorAfterFirstRecord_ShouldReturnFirstRecordThenThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            cn: a

            dn: cn=b
            cn b


            """;

        using var reader = new StringReader(content);
        List<LdifRecord> records = [];

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () =>
            {
                await foreach (var record in LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken))
                {
                    records.Add(record);
                }
            },
            "Expected a syntax error in the second record to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.HasCount(1, records);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(records[0]);
        Assert.AreEqual("cn=a", r0.DistinguishedName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Represents a <see cref="StringReader"/> that counts the asynchronous reads that were made.
    /// </summary>
    /// <param name="value">The string to read from.</param>
    private sealed class CountingStringReader(string value) : StringReader(value)
    {
        /// <summary>
        /// Gets the number of asynchronous reads that were made.
        /// </summary>
        public int ReadCount { get; private set; }

        /// <inheritdoc/>
        public override ValueTask<int> ReadAsync(Memory<char> buffer, CancellationToken cancellationToken = default)
        {
            ReadCount++;

            return base.ReadAsync(buffer, cancellationToken);
        }
    }
}