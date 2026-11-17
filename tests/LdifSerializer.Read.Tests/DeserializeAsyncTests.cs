namespace LdifHelper.Tests;

using System.Globalization;

using static LdifHelper.Tests.Utilities.StringHelpers;

/// <summary>
/// Represents tests for the <see cref="LdifSerializer.DeserializeAsync(TextReader, CancellationToken)"/> and
/// <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> methods.
/// </summary>
[TestClass]
public class DeserializeAsyncTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsync(TextReader, CancellationToken)"/> with a
    /// canceled token throws an exception.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task DeserializeAsync_WithCanceledToken_ShouldThrow(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var content = MergeLines(newLineKind, "dn: cn=a", "cn: a");
        using var reader = new StringReader(content);
        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        // Act, Assert.
        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await LdifSerializer.DeserializeAsync(reader, source.Token),
            "Expected a canceled token to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsync(TextReader, CancellationToken)"/> with empty
    /// content returns an empty list.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsync_WithEmptyContent_ReturnsEmptyList()
    {
        // Arrange.
        using var reader = new StringReader(string.Empty);

        // Act.
        var actual = await LdifSerializer.DeserializeAsync(reader, TestContext.CancellationToken);

        // Assert.
        Assert.IsEmpty(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsync(TextReader, CancellationToken)"/> with input
    /// that ends while a record that requires more data is open throws an exception.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <param name="line">The line number expected in the exception.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("dn: cn=a\n", 1)]
    [DataRow("dn: cn=a\ncontrol: 1.2.840.113556.1.4.805\n", 2)]
    [DataRow("dn: cn=a\nchangetype: moddn\n", 2)]
    [DataRow("dn: cn=a\nchangetype: moddn\nnewrdn: cn=b\n", 3)]
    [DataRow("dn: cn=a\nchangetype: modify\nadd: cn\n", 3)]
    public async Task DeserializeAsync_WithInputEndingInOpenRecord_ShouldThrow(string content, long line)
    {
        // Arrange.
        var expected = string.Create(CultureInfo.InvariantCulture, $"Line {line}: The LDIF input has ended with an open record.");
        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsync(reader, TestContext.CancellationToken),
            "Expected input ending in an open record to throw an exception.");

        // Assert.
        Assert.AreEqual((line, null), actual.LineRange);
        Assert.AreEqual(expected, actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsync(TextReader, CancellationToken)"/> with multiple
    /// records returns all records in order.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task DeserializeAsync_WithMultipleRecords_ReturnsAllRecordsInOrder(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var content = MergeLines(newLineKind, "version: 1", "dn: cn=a", "cn: a", string.Empty, "dn: cn=b", "cn: b");
        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsync(reader, TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<LdifAttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=a", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("cn", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsTrue(r0A0.TryGetString(out var r0A0Value));
        Assert.AreEqual("a", r0A0Value, StringComparer.Ordinal);

        var r1 = Assert.IsInstanceOfType<LdifAttrvalRecord>(actual[1]);
        Assert.AreEqual("cn=b", r1.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r1.Attributes);

        var r1A0 = r1.Attributes[0];
        Assert.AreEqual("cn", r1A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r1A0.Options);
        Assert.IsTrue(r1A0.TryGetString(out var r1A0Value));
        Assert.AreEqual("b", r1A0Value, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsync(TextReader, LdifReaderOptions, CancellationToken)"/>
    /// with null options throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsync_WithNullOptions_ShouldThrow()
    {
        // Arrange.
        using var reader = new StringReader(string.Empty);

        // Act, Assert.
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.DeserializeAsync(reader, null!, TestContext.CancellationToken),
            "Expected null options to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsync(TextReader, CancellationToken)"/> with a null
    /// reader throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsync_WithNullReader_ShouldThrow() =>
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            async () => await LdifSerializer.DeserializeAsync(null!, TestContext.CancellationToken),
            "Expected a null reader to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsync(TextReader, LdifReaderOptions, CancellationToken)"/>
    /// without attribute values but with empty change-add records allowed returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsync_WithoutAttributeValuesAndAllowEmptyChangeAdd_ReturnsExpectedResults()
    {
        // Arrange.
        var content = MergeLines(LdifWriterNewLineKind.Unix, "dn: cn=a", "changetype: add", string.Empty);
        var options = new LdifReaderOptions { AllowEmptyChangeAdd = true };
        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsync(reader, options, TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<LdifChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=a", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.IsEmpty(record.Attributes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsync(TextReader, CancellationToken)"/> without
    /// attribute values throws an exception because empty change-add records are disallowed by default.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsync_WithoutAttributeValuesAndDefaultOptions_ShouldThrow()
    {
        // Arrange.
        var content = MergeLines(LdifWriterNewLineKind.Unix, "dn: cn=a", "changetype: add", string.Empty);
        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsync(reader, TestContext.CancellationToken),
            "Expected an add record without attributes and with the default options to throw an exception.");

        // Assert.
        Assert.AreEqual((3, null), actual.LineRange);
        Assert.AreEqual("Line 3: A change-add record requires at least one attrval-spec entry.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsync(TextReader, CancellationToken)"/> with a syntax
    /// error in a later record throws an exception.
    /// </summary>
    /// <param name="newLineKind">The kind of line terminator under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow(LdifWriterNewLineKind.Windows)]
    [DataRow(LdifWriterNewLineKind.Unix)]
    public async Task DeserializeAsync_WithSyntaxErrorInLaterRecord_ShouldThrow(LdifWriterNewLineKind newLineKind)
    {
        // Arrange.
        var content = MergeLines(newLineKind, "dn: cn=a", "cn: a", string.Empty, "dn: cn=b", "cn b");
        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsync(reader, TestContext.CancellationToken),
            "Expected a syntax error in a later record to throw an exception.");

        // Assert.
        Assert.AreEqual((5, null), actual.LineRange);
        Assert.AreEqual("Line 5: An attrval record contains an invalid attrval-spec. An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, LdifReaderOptions, CancellationToken)"/>
    /// with null options throws an exception.
    /// </summary>
    [TestMethod]
    public void DeserializeAsyncEnumerable_WithNullOptions_ShouldThrow()
    {
        // Arrange.
        using var reader = new StringReader(string.Empty);

        // Act, Assert.
        Assert.ThrowsExactly<ArgumentNullException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(reader, null!, TestContext.CancellationToken),
            "Expected null options to throw an exception.");
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a null reader throws an exception.
    /// </summary>
    [TestMethod]
    public void DeserializeAsyncEnumerable_WithNullReader_ShouldThrow() =>
        Assert.ThrowsExactly<ArgumentNullException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(null!, TestContext.CancellationToken),
            "Expected a null reader to throw an exception.");
}