namespace LdifHelper;

using Common.Stubs;

using LdifHelper.Reading;

/// <summary>
/// Represents tests for the laziness, cancellation, partial result and failure behavior of
/// <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>.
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
        using var reader = new FailingStringReader(Content, 4, innerException);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifPhysicalLineReaderException>(
            async () => await LdifSerializer.DeserializeAsync(reader, TestContext.CancellationToken),
            "Expected a failing reader to throw an exception.");

        // Assert.
        Assert.AreEqual((5, null), actual.LineRange);
        Assert.AreEqual("Line 5: An error occurred while attempting to read a physical line.", actual.Message, StringComparer.Ordinal);
        Assert.AreSame(innerException, actual.InnerException);
    }

    /// <summary>
    /// Verifies that stopping the enumeration of
    /// <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> early leaves the reader open and usable.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithEnumerationStoppedEarly_ShouldLeaveReaderOpen()
    {
        // Arrange.
        using var reader = new StringReader(Content);

        // Act.
        await foreach (var record in LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken))
        {
            Assert.IsNotNull(record);

            break;
        }

        var actual = await reader.ReadLineAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsNotNull(actual);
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
    /// does not read from the reader until the sequence is enumerated, and reads only as much as each record needs.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutEnumerating_ShouldNotReadUntilEnumerated()
    {
        // Arrange.
        using var reader = new CountingStringReader(Content);

        // Act.
        var sequence = LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken);
        var linesReadBeforeEnumerating = reader.LinesRead;

        await using var enumerator = sequence.GetAsyncEnumerator(TestContext.CancellationToken);
        var hasFirst = await enumerator.MoveNextAsync();
        var linesReadAfterFirst = reader.LinesRead;

        // Assert.
        Assert.AreEqual(0, linesReadBeforeEnumerating);
        Assert.IsTrue(hasFirst);
        Assert.AreEqual("cn=a", Assert.IsInstanceOfType<LdifAttrvalRecord>(enumerator.Current).DistinguishedName, StringComparer.Ordinal);
        Assert.IsLessThan(9, linesReadAfterFirst);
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
        using var reader = new FailingStringReader(Content, 5, innerException);
        List<LdifRecord> records = [];

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifPhysicalLineReaderException>(
            async () =>
            {
                await foreach (var record in LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken))
                {
                    records.Add(record);
                }
            },
            "Expected a failing reader to throw an exception.");

        // Assert.
        Assert.AreEqual((6, null), actual.LineRange);
        Assert.AreSame(innerException, actual.InnerException);
        Assert.HasCount(1, records);

        var r0 = Assert.IsInstanceOfType<LdifAttrvalRecord>(records[0]);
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
        Assert.AreEqual((5, null), actual.LineRange);
        Assert.HasCount(1, records);

        var r0 = Assert.IsInstanceOfType<LdifAttrvalRecord>(records[0]);
        Assert.AreEqual("cn=a", r0.DistinguishedName, StringComparer.Ordinal);
    }

    /// <summary>
    /// Represents a <see cref="StringReader"/> that counts the lines that were read.
    /// </summary>
    /// <param name="value">The string to read from.</param>
    private sealed class CountingStringReader(string value) : StringReader(value)
    {
        /// <summary>
        /// Gets the number of lines that were read.
        /// </summary>
        public int LinesRead { get; private set; }

        /// <inheritdoc/>
        public override ValueTask<string?> ReadLineAsync(CancellationToken cancellationToken)
        {
            LinesRead++;

            return base.ReadLineAsync(cancellationToken);
        }
    }
}