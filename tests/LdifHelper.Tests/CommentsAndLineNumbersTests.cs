namespace LdifHelper;

using System.Text;

/// <summary>
/// Represents tests for how comments, folded lines and blank lines affect the records and the error locations returned by <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>.
/// </summary>
[TestClass]
public class CommentsAndLineNumbersTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that deserializing content that has a comment in the places a comment is allowed returns the same records as the content without the comment.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("# comment\nversion: 1\ndn: cn=a\ncn: a\n\n")]
    [DataRow("version: 1\n# comment\ndn: cn=a\ncn: a\n\n")]
    [DataRow("version: 1\n\n# comment\ndn: cn=a\ncn: a\n\n")]
    [DataRow("dn: cn=a\n# comment\ncn: a\n\n")]
    [DataRow("dn: # comment\n cn=a\ncn: a\n\n")]
    [DataRow("dn: cn=a\ncn: a\n# comment\n\n")]
    [DataRow("dn: cn=a\ncn: a\n\n# comment\n")]
    [DataRow("dn: cn=a\ncn: a\n\n# comment")]
    [DataRow("dn: cn=a\ncn: a\n# comment")]
    [DataRow("dn: cn=a\ncn: a\n\n# comment\n\n")]
    [DataRow("# first comment\n# second comment\ndn: cn=a\ncn: a\n\n")]
    [DataRow("# comment\n continued comment\n  and more\ndn: cn=a\ncn: a\n\n")]
    [DataRow("dn: cn=a\n# comment\n continued comment\ncn: a\n\n")]
    public async Task DeserializeAsyncEnumerable_WithComment_ReturnsRecordWithoutComment(string content)
    {
        // Arrange.
        using var reader = new StringReader(content.Replace("dn: # comment\n cn=a", "dn: cn=a", StringComparison.Ordinal));

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=a", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, record.Attributes);

        var a0 = record.Attributes[0];
        Assert.AreEqual("cn", a0.Name, StringComparer.Ordinal);
        Assert.IsTrue(a0.TryGetString(out var value));
        Assert.AreEqual("a", value, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a change modify record with comments between the mod-specs returns the same changes as the content without the comments.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithCommentsBetweenModSpecs_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            changetype: modify
            # first
            add: mail
            # value
            mail: a@example.com
            -
            # second
            delete: phone
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.HasCount(2, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("mail", m0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0.Attributes);

        var m1 = Assert.IsInstanceOfType<ModSpecDeleteEntry>(record.Changes[1]);
        Assert.AreEqual("phone", m1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m1.Attributes);
    }

    /// <summary>
    /// Verifies that deserializing content that holds only comments returns no records.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("# comment")]
    [DataRow("# comment\n")]
    [DataRow("# one\n# two\n\n# three\n")]
    [DataRow("# comment\n continued\n")]
    public async Task DeserializeAsyncEnumerable_WithCommentsOnly_ReturnsNoRecords(string content)
    {
        // Arrange.
        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.IsEmpty(actual);
    }

    /// <summary>
    /// Verifies that deserializing a value whose continuation line starts with a hash keeps the hash in the value.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithContinuationLineStartingWithHash_KeepsHashInValue()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            description: abc
             #def


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.HasCount(1, record.Attributes);
        Assert.IsTrue(record.Attributes[0].TryGetString(out var value));
        Assert.AreEqual("abc#def", value, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a distinguished name in Base64 form that decodes to invalid UTF-8 returns an exception
    /// that carries the decoding failure as its inner exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64FormDecodingToInvalidUtf8_ReportsInnerException()
    {
        // Arrange.
        const string content =
            """
            dn:: /w==
            cn: a


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a distinguished name that decodes to invalid UTF-8 to throw an exception.");

        // Assert.
        Assert.AreEqual(1, actual.StartLineNumber);
        Assert.AreEqual(1, actual.EndLineNumber);
        Assert.IsNull(actual.Detail);
        Assert.IsInstanceOfType<DecoderFallbackException>(actual.InnerException);
        Assert.AreEqual("Line 1: A record contains an invalid Base64 encoded dn value.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing a value that contains a hash after the first character keeps the hash in the value.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithHashInsideValue_KeepsHashInValue()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            description: a # not a comment


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.IsTrue(record.Attributes[0].TryGetString(out var value));
        Assert.AreEqual("a # not a comment", value, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing an invalid attrval-spec returns an exception that carries the reason as its detail.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithInvalidAttrvalSpec_ReportsDetailAndLineRange()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            cn b


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an invalid attrval-spec to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.", actual.Detail, StringComparer.Ordinal);
        Assert.IsNull(actual.InnerException);
        Assert.AreEqual("Line 2: An attrval record contains an invalid attrval-spec. An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that deserializing content with an invalid line reports the line number of the line regardless of the
    /// comments, blank lines and folded lines that precede it.
    /// </summary>
    /// <param name="content">The LDIF content under test.</param>
    /// <param name="start">The first line number expected in the exception.</param>
    /// <param name="end">The last line number expected in the exception.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("dn: cn=a\ncn b\n\n", 2L, 2L)]
    [DataRow("# comment\ndn: cn=a\ncn b\n\n", 3L, 3L)]
    [DataRow("# one\n# two\n\n\ndn: cn=a\ncn b\n\n", 6L, 6L)]
    [DataRow("dn: cn=a\n# comment\ncn b\n\n", 3L, 3L)]
    [DataRow("dn: cn=a\ndescription: aaa\n bbb\ncn b\n\n", 4L, 4L)]
    [DataRow("dn: cn=a\n# comment\n continued\ncn b\n\n", 4L, 4L)]
    [DataRow("dn: cn=a\ncn: a\n\ndn: cn=b\ncn b\n\n", 5L, 5L)]
    [DataRow("version: 1\n\ndn: cn=a\ncn: a\n\ndn: cn=b\n\ncn b\n\n", 7L, 7L)]
    [DataRow("dn: cn=a\ncn b\n c\n d\n\n", 2L, 4L)]
    [DataRow("# comment\ndn: cn=a\ncn b\n c\n\n", 3L, 4L)]
    public async Task DeserializeAsyncEnumerable_WithInvalidLine_ReportsLineNumbers(string content, long start, long end)
    {
        // Arrange.
        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an invalid line to throw an exception.");

        // Assert.
        Assert.AreEqual(start, actual.StartLineNumber);
        Assert.AreEqual(end, actual.EndLineNumber);
    }
}