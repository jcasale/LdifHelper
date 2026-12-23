namespace LdifHelper;

using Common.Utilities;

using static Common.Utilities.StringHelpers;

/// <summary>
/// Represents tests for the <see cref="ChangeModDnRecord"/> class.
/// </summary>
[TestClass]
public class ChangeModDnTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a changetype and an invalid value throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithChangetypeAndInvalidValid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: rename
            newrdn: cn=New User
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an unknown changetype value to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: A change record contains an invalid changetype. Unknown change record type.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a change moddn or modrdn record, with and without a version number, returns the expected results.
    /// </summary>
    /// <param name="changetype">The changetype keyword under test.</param>
    /// <param name="hasVersion">A value indicating whether the content starts with a version number.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("moddn", false)]
    [DataRow("moddn", true)]
    [DataRow("modrdn", false)]
    [DataRow("modrdn", true)]
    public async Task DeserializeAsyncEnumerable_WithChangetypeAndVersionNumber_ReturnsExpectedResults(string changetype, bool hasVersion)
    {
        // Arrange.
        List<string> lines = [];

        if (hasVersion)
        {
            lines.Add("version: 1");
        }

        lines.AddRange(
        [
            "dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com",
            $"changetype: {changetype}",
            "newrdn: cn=Mary Doe",
            "deleteoldrdn: 1",
            "newsuperior: ou=Marketing,dc=domain,dc=com",
            string.Empty
        ]);

        using var reader = new StringReader(MergeLines(NewLineKind.Unix, [.. lines]));

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.AreEqual("cn=Mary Doe", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(r0.DeleteOldRdn);
        Assert.AreEqual("ou=Marketing,dc=domain,dc=com", r0.NewSuperior, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with a complex combination returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithComplexCombination_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn:: Y249VXNlcixvdT1UZXN0LGRjPWRvbWFpbixkYz1jb20=
            control: 1.2.840.113556.1.4.805 true
            control: 1.2.840.113556.1.4.473 false:: VGVzdERhdGE=
            changetype: moddn
            newrdn:: Y249TmV3IFVzZXIgTmFtZQ==
            deleteoldrdn: 1
            newsuperior:: b3U9UHJvZHVjdGlvbixkYz1kb21haW4sZGM9Y29t


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=User,ou=Test,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, r0.Controls);
        Assert.AreEqual("cn=New User Name", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(r0.DeleteOldRdn);
        Assert.AreEqual("ou=Production,dc=domain,dc=com", r0.NewSuperior, StringComparer.Ordinal);

        var r0C0 = r0.Controls[0];
        Assert.AreEqual("1.2.840.113556.1.4.805", r0C0.Oid, StringComparer.Ordinal);
        Assert.IsTrue(r0C0.IsCritical);
        Assert.IsFalse(r0C0.TryGetString(out _));
        Assert.IsFalse(r0C0.TryGetBytes(out _));
        Assert.IsFalse(r0C0.IsUrl);

        var r0C1 = r0.Controls[1];
        Assert.AreEqual("1.2.840.113556.1.4.473", r0C1.Oid, StringComparer.Ordinal);
        Assert.IsFalse(r0C1.IsCritical);
        Assert.AreSequenceEqual(Convert.FromBase64String("VGVzdERhdGE="), r0C1.GetBytes());
        Assert.IsFalse(r0C1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with a control returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithControl_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            control: 1.2.840.113556.1.4.805
            changetype: moddn
            newrdn: cn=Renamed User
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Controls);
        Assert.AreEqual("cn=Renamed User", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(r0.DeleteOldRdn);
        Assert.IsNull(r0.NewSuperior);

        var r0C0 = r0.Controls[0];
        Assert.AreEqual("1.2.840.113556.1.4.805", r0C0.Oid, StringComparer.Ordinal);
        Assert.IsNull(r0C0.IsCritical);
        Assert.IsFalse(r0C0.TryGetString(out _));
        Assert.IsFalse(r0C0.TryGetBytes(out _));
        Assert.IsFalse(r0C0.IsUrl);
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
            dn: cn=User,dc=domain,dc=com
            control: invalid-oid
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an invalid control OID to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: A change record contains an invalid control. An ldap-oid must start with a DIGIT character.", actual.Message, StringComparer.Ordinal);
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
            dn: cn=Admin,dc=domain,dc=com
            control: 1.2.840.113556.1.4.805
            control: 1.2.840.113556.1.4.473 true: test
            control: 2.16.840.1.113730.3.4.2 false
            changetype: moddn
            newrdn: cn=Administrator
            deleteoldrdn: 1
            newsuperior: ou=Admins,dc=domain,dc=com


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=Admin,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, r0.Controls);
        Assert.AreEqual("cn=Administrator", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(r0.DeleteOldRdn);
        Assert.AreEqual("ou=Admins,dc=domain,dc=com", r0.NewSuperior, StringComparer.Ordinal);

        var r0C0 = r0.Controls[0];
        Assert.AreEqual("1.2.840.113556.1.4.805", r0C0.Oid, StringComparer.Ordinal);
        Assert.IsNull(r0C0.IsCritical);
        Assert.IsFalse(r0C0.TryGetString(out _));
        Assert.IsFalse(r0C0.TryGetBytes(out _));
        Assert.IsFalse(r0C0.IsUrl);

        var r0C1 = r0.Controls[1];
        Assert.AreEqual("1.2.840.113556.1.4.473", r0C1.Oid, StringComparer.Ordinal);
        Assert.IsTrue(r0C1.IsCritical);
        Assert.AreEqual("test", r0C1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0C1.IsUrl);

        var r0C2 = r0.Controls[2];
        Assert.AreEqual("2.16.840.1.113730.3.4.2", r0C2.Oid, StringComparer.Ordinal);
        Assert.IsFalse(r0C2.IsCritical);
        Assert.IsFalse(r0C2.TryGetString(out _));
        Assert.IsFalse(r0C2.TryGetBytes(out _));
        Assert.IsFalse(r0C2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a delete old RDN value in Base64 form that contains invalid characters throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDeleteOldRdnAndInvalidBase64Characters_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn:: !!!!


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a deleteoldrdn line with invalid Base64 characters to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-moddn record contains an invalid deleteoldrdn value. A value in Base64-encoded form is invalid.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a delete old RDN and an invalid value throws an exception.
    /// </summary>
    /// <param name="value">The invalid delete old RDN value under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("2")]
    [DataRow("-1")]
    [DataRow("01")]
    [DataRow("10")]
    [DataRow("1 1")]
    [DataRow("true")]
    [DataRow("false")]
    [DataRow("TRUE")]
    [DataRow("yes")]
    [DataRow("no")]
    [DataRow("abc")]
    [DataRow("")]
    [DataRow("   ")]
    public async Task DeserializeAsyncEnumerable_WithDeleteOldRdnAndInvalidValue_ShouldThrow(string value)
    {
        // Arrange.
        var content =
            $"""
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: {value}


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a deleteoldrdn line with an invalid value to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-moddn record requires a deleteoldrdn value of \"0\" or \"1\".", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a delete old RDN of false returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDeleteOldRdnFalse_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=John Smith,ou=IT,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=John A. Smith
            deleteoldrdn: 0
            newsuperior: ou=Engineering,dc=domain,dc=com


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=John Smith,ou=IT,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.AreEqual("cn=John A. Smith", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsFalse(r0.DeleteOldRdn);
        Assert.AreEqual("ou=Engineering,dc=domain,dc=com", r0.NewSuperior, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a delete old RDN in Base64 form throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDeleteOldRdnInBase64Form_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn:: MQ==


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected Base64-encoded deleteoldrdn to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-moddn record cannot specify the deleteoldrdn value in Base64-encoded form.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN and an invalid value in Base64 form throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnAndValueInBase64FormButInvalid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn:: Invalid-Base64
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a malformed Base64 dn to throw an exception.");

        // Assert.
        Assert.AreEqual(1, actual.StartLineNumber);
        Assert.AreEqual(1, actual.EndLineNumber);
        Assert.AreEqual("Line 1: A record contains an invalid Base64 encoded dn value. A value in Base64-encoded form is invalid.", actual.Message, StringComparer.Ordinal);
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
            changetype: moddn
            newrdn: cn=Mary Doe
            deleteoldrdn: 1
            newsuperior: ou=Marketing,dc=domain,dc=com


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.AreEqual("cn=Mary Doe", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(r0.DeleteOldRdn);
        Assert.AreEqual("ou=Marketing,dc=domain,dc=com", r0.NewSuperior, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a duplicate delete old RDN throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDuplicateDeleteOldRdn_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=Mary Doe
            deleteoldrdn: 1
            deleteoldrdn: 1
            newsuperior: ou=Marketing,dc=domain,dc=com


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a duplicate deleteoldrdn to throw an exception.");

        // Assert.
        Assert.AreEqual(6, actual.StartLineNumber);
        Assert.AreEqual(6, actual.EndLineNumber);
        Assert.AreEqual("Line 6: A change-moddn record contains an unexpected line after the deleteoldrdn line.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with a duplicate new RDN throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDuplicateNewRdn_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=Mary Doe
            newrdn: cn=Mary Doe
            deleteoldrdn: 1
            newsuperior: ou=Marketing,dc=domain,dc=com


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a duplicate newrdn to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: A change-moddn record requires a deleteoldrdn line after the newrdn line.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with a duplicate new superior throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDuplicateNewSuperior_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=Mary Doe
            deleteoldrdn: 1
            newsuperior: ou=Marketing,dc=domain,dc=com
            newsuperior: ou=Marketing,dc=domain,dc=com


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a duplicate newsuperior to throw an exception.");

        // Assert.
        Assert.AreEqual(7, actual.StartLineNumber);
        Assert.AreEqual(7, actual.EndLineNumber);
        Assert.AreEqual("Line 7: A change-moddn record contains an unexpected line after the newsuperior line.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with the deleteoldrdn line before the newrdn line throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithFieldsInWrongOrder_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            changetype: moddn
            deleteoldrdn: 1
            newrdn: cn=b


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected the fields of a moddn record in the wrong order to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-moddn record requires a newrdn line after the changetype line.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with keywords in mixed case returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithKeywordsInMixedCase_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=a
            ChangeType: ModDN
            NewRDN: cn=b
            DeleteOldRDN: 1
            NewSuperior: dc=x


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=a", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.AreEqual("cn=b", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(r0.DeleteOldRdn);
        Assert.AreEqual("dc=x", r0.NewSuperior, StringComparer.Ordinal);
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
            dn: cn=User1,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=Renamed User1
            deleteoldrdn: 1

            dn: cn=User2,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=Renamed User2
            deleteoldrdn: 0
            newsuperior: ou=NewOU,dc=domain,dc=com


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=User1,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.AreEqual("cn=Renamed User1", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(r0.DeleteOldRdn);
        Assert.IsNull(r0.NewSuperior);

        var r1 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[1]);
        Assert.AreEqual("cn=User2,dc=domain,dc=com", r1.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r1.Controls);
        Assert.AreEqual("cn=Renamed User2", r1.NewRdn, StringComparer.Ordinal);
        Assert.IsFalse(r1.DeleteOldRdn);
        Assert.AreEqual("ou=NewOU,dc=domain,dc=com", r1.NewSuperior, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new RDN and an empty value throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewRdnAndEmptyValue_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn:
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an empty newrdn value to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-moddn record requires a newrdn value.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new RDN and an empty value in Base64 form throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewRdnAndValueInBase64FormButEmpty_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn::
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an empty Base64 newrdn value to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-moddn record requires a newrdn value.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new RDN and an invalid value in Base64 form throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewRdnAndValueInBase64FormButInvalid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn:: Invalid-Base64
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a malformed Base64 newrdn to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-moddn record contains an invalid newrdn value. A value in Base64-encoded form is invalid.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new RDN and a value in Base64 form that is not valid UTF-8 throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewRdnAndValueInBase64FormButInvalidUtf8_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn:: /w==
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 newrdn that decodes to invalid UTF-8 to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-moddn contains an invalid Base64 encoded newrdn value.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new RDN and a value in Base64 form that decodes to whitespace throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewRdnAndValueInBase64FormDecodingToWhitespace_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn:: IA==
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 newrdn decoding to whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-moddn record requires a newrdn value.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new RDN and a value that consists only of whitespace throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewRdnAndWhitespaceValue_ShouldThrow()
    {
        // Arrange.
        const string tab = "\t";
        const string content =
            $"""
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn:{tab}
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a newrdn consisting only of whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-moddn record requires a newrdn value.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new RDN in Base64 form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewRdnInBase64Form_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn:: Y249TmV3IFVzZXI=
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.AreEqual("cn=New User", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(r0.DeleteOldRdn);
        Assert.IsNull(r0.NewSuperior);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new superior and an empty value in Base64 form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewSuperiorAndValueInBase64FormButEmpty_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: 1
            newsuperior::


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.AreEqual("cn=New User", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(r0.DeleteOldRdn);
        Assert.AreEqual(string.Empty, r0.NewSuperior, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new superior and an invalid value in Base64 form throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewSuperiorAndValueInBase64FormButInvalid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: 1
            newsuperior:: Invalid-Base64


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a malformed Base64 newsuperior to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: A change-moddn record contains an invalid newsuperior value. A value in Base64-encoded form is invalid.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new superior and a value in Base64 form that is not valid UTF-8 throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewSuperiorAndValueInBase64FormButInvalidUtf8_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: 1
            newsuperior:: /w==


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 newsuperior that decodes to invalid UTF-8 to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: A change-moddn contains an invalid Base64 encoded newsuperior value.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new superior and a value in Base64 form that decodes to whitespace throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewSuperiorAndValueInBase64FormDecodingToWhitespace_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: 1
            newsuperior:: IA==


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 newsuperior decoding to whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: A change-moddn record contains an invalid newsuperior value. A distinguished name cannot consist only of white-space characters.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new superior and a value in URL form throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewSuperiorAndValueInUrlForm_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: 1
            newsuperior:< file:///path/to/newsuperior


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected URL-form newsuperior to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: A change-moddn record cannot specify the newsuperior value in URL form.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new superior and a value that consists only of whitespace throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewSuperiorAndWhitespaceValue_ShouldThrow()
    {
        // Arrange.
        const string tab = "\t";
        const string content =
            $"""
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: 1
            newsuperior:{tab}


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a newsuperior consisting only of whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: A change-moddn record contains an invalid newsuperior value. A distinguished name cannot consist only of white-space characters.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new superior but an empty value returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewSuperiorButEmpty_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: 1
            newsuperior:


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.AreEqual("cn=New User", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(r0.DeleteOldRdn);
        Assert.AreEqual(string.Empty, r0.NewSuperior, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new superior in Base64 form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithNewSuperiorInBase64Form_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,ou=OldDept,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=User
            deleteoldrdn: 0
            newsuperior:: b3U9TmV3RGVwdCxkYz1kb21haW4sZGM9Y29t


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=User,ou=OldDept,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.AreEqual("cn=User", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsFalse(r0.DeleteOldRdn);
        Assert.AreEqual("ou=NewDept,dc=domain,dc=com", r0.NewSuperior, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> without a delete old RDN throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutDeleteOldRdn_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a moddn record without deleteoldrdn to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-moddn record requires a deleteoldrdn line after the newrdn line.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> without a DN throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutDn_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a missing dn to throw an exception.");

        // Assert.
        Assert.AreEqual(1, actual.StartLineNumber);
        Assert.AreEqual(1, actual.EndLineNumber);
        Assert.AreEqual("Line 1: Invalid dn-spec. The line must start with \"dn:\".", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> without a new RDN throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutNewRdn_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a moddn record without newrdn to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-moddn record requires a newrdn line after the changetype line.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> without a new superior returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutNewSuperior_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,ou=People,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=Renamed User
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=User,ou=People,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.AreEqual("cn=Renamed User", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(r0.DeleteOldRdn);
        Assert.IsNull(r0.NewSuperior);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// without a new superior at the end of the input returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutNewSuperiorAndAtEndOfInput_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,ou=People,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=Renamed User
            deleteoldrdn: 0
            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=User,ou=People,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.AreEqual("cn=Renamed User", r0.NewRdn, StringComparer.Ordinal);
        Assert.IsFalse(r0.DeleteOldRdn);
        Assert.IsNull(r0.NewSuperior);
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
            changetype: moddn
            newrdn: cn=Jane Smith
            deleteoldrdn: 1
            newsuperior: ou=Marketing,dc=domain,dc=com
            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModDnRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.AreEqual("cn=Jane Smith", record.NewRdn, StringComparer.Ordinal);
        Assert.IsTrue(record.DeleteOldRdn);
        Assert.AreEqual("ou=Marketing,dc=domain,dc=com", record.NewSuperior, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an unexpected line after newsuperior throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithUnexpectedLineAfterNewsuperior_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn: 1
            newsuperior: ou=NewOU,dc=domain,dc=com
            unexpectedline: value


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an unexpected line after newsuperior to throw an exception.");

        // Assert.
        Assert.AreEqual(6, actual.StartLineNumber);
        Assert.AreEqual(6, actual.EndLineNumber);
        Assert.AreEqual("Line 6: A change-moddn record contains an unexpected line after the newsuperior line.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a delete old RDN in URL form throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithUrlFormDeleteOldRdn_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn: cn=New User
            deleteoldrdn:< file:///path/to/value


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected URL-form deleteoldrdn to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-moddn record cannot specify the deleteoldrdn value in URL form.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a new RDN in URL form throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithUrlFormNewRdn_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: moddn
            newrdn:< file:///path/to/newrdn
            deleteoldrdn: 1


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected URL-form newrdn to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-moddn record cannot specify the newrdn value in URL form.", actual.Message, StringComparer.Ordinal);
    }
}