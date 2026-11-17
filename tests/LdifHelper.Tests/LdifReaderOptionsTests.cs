namespace LdifHelper;

/// <summary>
/// Represents tests for logical line length limits during deserialization.
/// </summary>
[TestClass]
public class LdifReaderOptionsTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that enumeration reports the physical lines containing an oversized logical line.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("dn: cn=a\r\ncn: abc\r\n \U0001F600")]
    [DataRow("dn: cn=a\r\n#123456\r\n 78")]
    public async Task DeserializeAsyncEnumerable_WithFoldedLineOneUnitOverLimit_ShouldThrow(string content)
    {
        // Arrange.
        var options = new LdifReaderOptions { MaxLogicalLineLength = 8 };
        using var reader = new StringReader(content);
        await using var enumerator = LdifSerializer.DeserializeAsyncEnumerable(reader, options, TestContext.CancellationToken).GetAsyncEnumerator(TestContext.CancellationToken);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifLineReaderException>(
            async () => await enumerator.MoveNextAsync(),
            "Expected the folded line exceeding the configured limit to throw an exception.");

        // Assert.
        Assert.AreEqual(2L, actual.StartLineNumber);
        Assert.AreEqual(3L, actual.EndLineNumber);
        Assert.AreEqual("Lines 2-3: The logical line is longer than the limit of 8 chars.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that a folded attribute at the exact limit retains its value.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsync_WithFoldedLineAtLimit_ReturnsExpectedResults()
    {
        // Arrange.
        const string content = "dn: cn=a\r\ncn: ab\r\n \U0001F600";
        var options = new LdifReaderOptions { MaxLogicalLineLength = 8 };
        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsync(reader, options, TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=a", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, record.Attributes);

        var a0 = record.Attributes[0];
        Assert.AreEqual("cn", a0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(a0.Options);
        Assert.IsTrue(a0.TryGetString(out var value));
        Assert.AreEqual("ab\U0001F600", value, StringComparer.Ordinal);
        Assert.IsFalse(a0.IsUrl);
    }

    /// <summary>
    /// Verifies that a large binary attribute round-trips with default reader options.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsync_WithLargeBinaryAttribute_ReturnsExpectedResults()
    {
        // Arrange.
        const string distinguishedName = "cn=a";
        const string name = "photo";
        var bytes = new byte[12 * 1024 * 1024];
        new Random(1).NextBytes(bytes);
        var original = new AttrvalRecord(distinguishedName, [new(name, [], bytes)]);
        await using var writer = new StringWriter();
        await LdifSerializer.SerializeAsync(writer, original, new() { FoldLines = false }, TestContext.CancellationToken);
        var content = writer.ToString();
        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsync(reader, TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual(distinguishedName, record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, record.Attributes);

        var a0 = record.Attributes[0];
        Assert.AreEqual(name, a0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(a0.Options);
        Assert.IsTrue(a0.TryGetBytes(out var value));
        Assert.IsTrue(value.Span.SequenceEqual(bytes));
    }

    /// <summary>
    /// Verifies that the default options impose no configured line limit.
    /// </summary>
    [TestMethod]
    public void MaxLogicalLineLength_WithDefaultOptions_ReturnsMaxValue()
    {
        // Arrange.
        var options = new LdifReaderOptions();

        // Act.
        var actual = options.MaxLogicalLineLength;

        // Assert.
        Assert.AreEqual(int.MaxValue, actual);
    }

    /// <summary>
    /// Verifies that a nonpositive line length is rejected during initialization.
    /// </summary>
    /// <param name="length">The length under test.</param>
    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void MaxLogicalLineLength_WithNonpositiveValue_ShouldThrow(int length) =>
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new LdifReaderOptions { MaxLogicalLineLength = length });
}