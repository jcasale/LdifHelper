namespace LdifHelper;

using Common.Utilities;

/// <summary>
/// Represents tests for the <see cref="ChangeDeleteRecord"/> class.
/// </summary>
[TestClass]
public class ChangeDeleteTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with content after a changetype throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithContentAfterChangetype_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: delete
            cn: Jane Doe


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a delete record with content after changetype to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-delete record cannot contain any content.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a control and an invalid OID throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithControlAndInvalidOid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            control: invalid.oid
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a delete record with invalid control OID to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: A change record contains an invalid control. An ldap-oid must start with a DIGIT character.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a control that specifies a value but no criticality throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithControlAndMissingCriticalityWhenValueSpecified_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            control: 1.2.840.113556.1.4.473 : value
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a delete record with control value but missing criticality to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: A change record contains an invalid control. A control value with trailing whitespace must be followed by a criticality.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a control and a missing OID throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithControlAndMissingOid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            control:
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a delete record with control missing OID to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: A change record contains an invalid control. The control type is empty.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with controls returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithControls_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            control: 1.2.840.113556.1.4.805 true
            control: 1.2.840.113556.1.4.473 false: test
            control: 1.2.840.113556.1.4.801
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, record.Controls);

        var c0 = record.Controls[0];
        Assert.AreEqual("1.2.840.113556.1.4.805", c0.Oid, StringComparer.Ordinal);
        Assert.IsTrue(c0.IsCritical);
        Assert.IsFalse(c0.TryGetString(out _));
        Assert.IsFalse(c0.TryGetBytes(out _));
        Assert.IsFalse(c0.IsUrl);

        var c1 = record.Controls[1];
        Assert.AreEqual("1.2.840.113556.1.4.473", c1.Oid, StringComparer.Ordinal);
        Assert.IsFalse(c1.IsCritical);
        Assert.AreEqual("test", c1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(c1.IsUrl);

        var c2 = record.Controls[2];
        Assert.AreEqual("1.2.840.113556.1.4.801", c2.Oid, StringComparer.Ordinal);
        Assert.IsNull(c2.IsCritical);
        Assert.IsFalse(c2.TryGetString(out _));
        Assert.IsFalse(c2.TryGetBytes(out _));
        Assert.IsFalse(c2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a control value in Base64 form that has trailing whitespace throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithControlValueInBase64FormAndTrailingWhitespace_ShouldThrow()
    {
        // Arrange.
        const string space = " ";
        const string content =
            $"""
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            control: 1.2.840.113556.1.4.473 false:: dmFsdWU={space}
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a delete record with a Base64-encoded control value having trailing whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: A change record contains an invalid control. A control value in Base64-encoded or URL form cannot contain trailing whitespace.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a control value in Base64 form that is not valid throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithControlValueInBase64FormButInvalid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            control: 1.2.840.113556.1.4.473 false:: InvalidBase64!!!
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a control value that is not valid Base64 to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: A change record contains an invalid control. A value in Base64-encoded form is invalid.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a control that has no criticality or value returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithControlWithoutCriticalityOrValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            control: 1.2.840.113556.1.4.805
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, record.Controls);

        var c0 = record.Controls[0];
        Assert.AreEqual("1.2.840.113556.1.4.805", c0.Oid, StringComparer.Ordinal);
        Assert.IsNull(c0.IsCritical);
        Assert.IsFalse(c0.TryGetString(out _));
        Assert.IsFalse(c0.TryGetBytes(out _));
        Assert.IsFalse(c0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN and a missing changetype throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnAndMissingChangetype_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a delete record without changetype to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: An attrval record requires at least one attrval-spec entry.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN but no value returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnButMissingValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn:
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual(string.Empty, record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN in Base64 form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64Form_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn:: Y249SmFuZSBEb2Usb3U9U2FsZXMsZGM9ZG9tYWluLGRjPWNvbQ==
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN in Base64 form and multiple controls returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64FormAndMultipleControls_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn:: Y249VXNlciwgSm9obiwgSm9obiBEb2Usb3U9UGVvcGxlLGRjPWV4YW1wbGUsZGM9Y29t
            control: 1.2.840.113556.1.4.805 true
            control: 1.2.840.113556.1.4.473 false:: AQIDBA==
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=User, John, John Doe,ou=People,dc=example,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, record.Controls);

        var c0 = record.Controls[0];
        Assert.AreEqual("1.2.840.113556.1.4.805", c0.Oid, StringComparer.Ordinal);
        Assert.IsTrue(c0.IsCritical);
        Assert.IsFalse(c0.TryGetString(out _));
        Assert.IsFalse(c0.TryGetBytes(out _));
        Assert.IsFalse(c0.IsUrl);

        var c1 = record.Controls[1];
        Assert.AreEqual("1.2.840.113556.1.4.473", c1.Oid, StringComparer.Ordinal);
        Assert.IsFalse(c1.IsCritical);
        Assert.AreSequenceEqual(Convert.FromBase64String("AQIDBA=="), c1.GetBytes());
        Assert.IsFalse(c1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an invalid DN in Base64 form throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64FormButInvalid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn:: InvalidBase64!!!
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a delete record with invalid Base64 encoded DN to throw an exception.");

        // Assert.
        Assert.AreEqual(1, actual.StartLineNumber);
        Assert.AreEqual(1, actual.EndLineNumber);
        Assert.AreEqual("Line 1: A record contains an invalid Base64 encoded dn value. A value in Base64-encoded form is invalid.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN in Base64 form containing special characters returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64FormContainingSpecialCharacters_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn:: Y249SsOjbmUgRG9lLG91PVBlb3BsZSxkYz1leGFtcGxlLGRjPWNvbQ==
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=Jãne Doe,ou=People,dc=example,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with multiple empty lines between records returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMultipleEmptyLinesBetweenRecords_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User1,ou=People,dc=example,dc=com
            changetype: delete



            dn: cn=User2,ou=People,dc=example,dc=com
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=User1,ou=People,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);

        var r1 = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[1]);
        Assert.AreEqual("cn=User2,ou=People,dc=example,dc=com", r1.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r1.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with multiple records returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMultipleRecords_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User1,ou=People,dc=example,dc=com
            changetype: delete

            dn: cn=User2,ou=People,dc=example,dc=com
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=User1,ou=People,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);

        var r1 = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[1]);
        Assert.AreEqual("cn=User2,ou=People,dc=example,dc=com", r1.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r1.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// without a trailing empty line returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutTrailingEmptyLine_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: delete
            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> without a version number returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutVersionNumber_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a second record and an invalid dn-spec throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithSecondRecordAndInvalidDnSpec_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User1,ou=People,dc=example,dc=com
            changetype: delete

            cn: User2
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a second change record with an invalid dn-spec to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change record contains an invalid dn-spec. The line must start with \"dn:\".", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with a version number returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithVersionNumber_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a version number and a control returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithVersionNumberAndControl_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=User,dc=domain,dc=com
            control: 1.2.840.113556.1.4.473 false: test
            changetype: delete


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeDeleteRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, record.Controls);

        var c0 = record.Controls[0];
        Assert.AreEqual("1.2.840.113556.1.4.473", c0.Oid, StringComparer.Ordinal);
        Assert.IsFalse(c0.IsCritical);
        Assert.AreEqual("test", c0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(c0.IsUrl);
    }
}