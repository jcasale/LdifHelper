namespace LdifHelper;

using Common.Utilities;

/// <summary>
/// Represents tests for the <see cref="ChangeAddRecord"/> class.
/// </summary>
[TestClass]
public class ChangeAddTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attribute name and a missing colon throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttributeNameAndMissingColon_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add
            objectClass person


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a missing colon in attribute line to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-add record contains an invalid attrval-spec. An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attribute name containing an invalid character throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttributeNameContainingInvalidCharacter_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add
            objectClass: person
            attr@name: value


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an attribute name with invalid character to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-add record contains an invalid attrval-spec. An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attribute value in Base64 form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttributeValueInBase64Form_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add
            objectClass: person
            jpegPhoto:: /9j/4AAQSkZJRgABAQEAYABgAAD/2wBD


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.HasCount(2, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("person", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("jpegPhoto", r0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.AreSequenceEqual(Convert.FromBase64String("/9j/4AAQSkZJRgABAQEAYABgAAD/2wBD"), r0A1.GetBytes());
        Assert.IsFalse(r0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attribute value in Base64 form that is empty returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttributeValueInBase64FormButEmpty_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add
            objectClass: person
            jpegPhoto::

            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.HasCount(2, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("person", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("jpegPhoto", r0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.AreSequenceEqual([], r0A1.GetBytes());
        Assert.IsFalse(r0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with attribute values in Base64 form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttributeValuesInBase64Form_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add
            objectClass: person
            userCertificate;binary:: MIICVzCCAcCgAwIBAgIBADANBgkqhkiG9w0BAQUFADBLMQswCQYDVQQGEwJVUw==
            thumbnailPhoto;binary:: /9j/4AAQSkZJRgABAQEAYABgAAD/2wBD


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.HasCount(3, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("person", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("userCertificate", r0A1.Name, StringComparer.Ordinal);
        Assert.HasCount(1, r0A1.Options);
        Assert.AreEqual("binary", r0A1.Options[0], StringComparer.Ordinal);
        Assert.AreSequenceEqual(Convert.FromBase64String("MIICVzCCAcCgAwIBAgIBADANBgkqhkiG9w0BAQUFADBLMQswCQYDVQQGEwJVUw=="), r0A1.GetBytes());
        Assert.IsFalse(r0A1.IsUrl);

        var r0A2 = r0.Attributes[2];
        Assert.AreEqual("thumbnailPhoto", r0A2.Name, StringComparer.Ordinal);
        Assert.HasCount(1, r0A2.Options);
        Assert.AreEqual("binary", r0A2.Options[0], StringComparer.Ordinal);
        Assert.AreSequenceEqual(Convert.FromBase64String("/9j/4AAQSkZJRgABAQEAYABgAAD/2wBD"), r0A2.GetBytes());
        Assert.IsFalse(r0A2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with attribute values in mixed form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttributeValuesInMixedForm_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add
            objectClass: top
            objectClass: person
            cn: User
            sn: Surname
            description;lang-en: English description
            userCertificate;binary:: MIICVzCCAcCgAwIBAgIBADANBgkqhkiG9w0BAQUFADBLMQswCQYDVQQGEwJVUw==


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.HasCount(6, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("top", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("objectClass", r0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.AreEqual("person", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A1.IsUrl);

        var r0A2 = r0.Attributes[2];
        Assert.AreEqual("cn", r0A2.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A2.Options);
        Assert.AreEqual("User", r0A2.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A2.IsUrl);

        var r0A3 = r0.Attributes[3];
        Assert.AreEqual("sn", r0A3.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A3.Options);
        Assert.AreEqual("Surname", r0A3.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A3.IsUrl);

        var r0A4 = r0.Attributes[4];
        Assert.AreEqual("description", r0A4.Name, StringComparer.Ordinal);
        Assert.HasCount(1, r0A4.Options);
        Assert.AreEqual("lang-en", r0A4.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("English description", r0A4.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A4.IsUrl);

        var r0A5 = r0.Attributes[5];
        Assert.AreEqual("userCertificate", r0A5.Name, StringComparer.Ordinal);
        Assert.HasCount(1, r0A5.Options);
        Assert.AreEqual("binary", r0A5.Options[0], StringComparer.Ordinal);
        Assert.AreSequenceEqual(Convert.FromBase64String("MIICVzCCAcCgAwIBAgIBADANBgkqhkiG9w0BAQUFADBLMQswCQYDVQQGEwJVUw=="), r0A5.GetBytes());
        Assert.IsFalse(r0A5.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a changetype and an invalid type throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithChangeTypeAndInvalidType_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: create
            objectClass: person
            cn: User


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
            dn: cn=Admin User,ou=IT,dc=example,dc=com
            control: 1.2.840.113556.1.4.805 true
            control: 1.2.840.113556.1.4.473 false: test
            changetype: add
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson
            objectClass: user
            cn: Admin User
            sn: User
            givenName: Admin
            displayName: Admin User
            description;lang-en: System Administrator
            description;lang-es: Administrador del Sistema
            mail: admin@example.com
            telephoneNumber: +1 555 1234
            userCertificate;binary:: MIICVzCCAcCgAwIBAgIBADANBgkqhkiG9w0BAQUFADBLMQswCQYDVQQGEwJVUw==


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=Admin User,ou=IT,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, r0.Controls);
        Assert.HasCount(13, r0.Attributes);

        var r0C0 = r0.Controls[0];
        Assert.AreEqual("1.2.840.113556.1.4.805", r0C0.Oid, StringComparer.Ordinal);
        Assert.IsTrue(r0C0.IsCritical);
        Assert.IsFalse(r0C0.TryGetString(out _));
        Assert.IsFalse(r0C0.TryGetBytes(out _));
        Assert.IsFalse(r0C0.IsUrl);

        var r0C1 = r0.Controls[1];
        Assert.AreEqual("1.2.840.113556.1.4.473", r0C1.Oid, StringComparer.Ordinal);
        Assert.IsFalse(r0C1.IsCritical);
        Assert.AreEqual("test", r0C1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0C1.IsUrl);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("top", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("objectClass", r0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.AreEqual("person", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A1.IsUrl);

        var r0A2 = r0.Attributes[2];
        Assert.AreEqual("objectClass", r0A2.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A2.Options);
        Assert.AreEqual("organizationalPerson", r0A2.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A2.IsUrl);

        var r0A3 = r0.Attributes[3];
        Assert.AreEqual("objectClass", r0A3.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A3.Options);
        Assert.AreEqual("user", r0A3.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A3.IsUrl);

        var r0A4 = r0.Attributes[4];
        Assert.AreEqual("cn", r0A4.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A4.Options);
        Assert.AreEqual("Admin User", r0A4.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A4.IsUrl);

        var r0A5 = r0.Attributes[5];
        Assert.AreEqual("sn", r0A5.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A5.Options);
        Assert.AreEqual("User", r0A5.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A5.IsUrl);

        var r0A6 = r0.Attributes[6];
        Assert.AreEqual("givenName", r0A6.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A6.Options);
        Assert.AreEqual("Admin", r0A6.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A6.IsUrl);

        var r0A7 = r0.Attributes[7];
        Assert.AreEqual("displayName", r0A7.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A7.Options);
        Assert.AreEqual("Admin User", r0A7.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A7.IsUrl);

        var r0A8 = r0.Attributes[8];
        Assert.AreEqual("description", r0A8.Name, StringComparer.Ordinal);
        Assert.HasCount(1, r0A8.Options);
        Assert.AreEqual("lang-en", r0A8.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("System Administrator", r0A8.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A8.IsUrl);

        var r0A9 = r0.Attributes[9];
        Assert.AreEqual("description", r0A9.Name, StringComparer.Ordinal);
        Assert.HasCount(1, r0A9.Options);
        Assert.AreEqual("lang-es", r0A9.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Administrador del Sistema", r0A9.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A9.IsUrl);

        var r0A10 = r0.Attributes[10];
        Assert.AreEqual("mail", r0A10.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A10.Options);
        Assert.AreEqual("admin@example.com", r0A10.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A10.IsUrl);

        var r0A11 = r0.Attributes[11];
        Assert.AreEqual("telephoneNumber", r0A11.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A11.Options);
        Assert.AreEqual("+1 555 1234", r0A11.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A11.IsUrl);

        var r0A12 = r0.Attributes[12];
        Assert.AreEqual("userCertificate", r0A12.Name, StringComparer.Ordinal);
        Assert.HasCount(1, r0A12.Options);
        Assert.AreEqual("binary", r0A12.Options[0], StringComparer.Ordinal);
        Assert.AreSequenceEqual(Convert.FromBase64String("MIICVzCCAcCgAwIBAgIBADANBgkqhkiG9w0BAQUFADBLMQswCQYDVQQGEwJVUw=="), r0A12.GetBytes());
        Assert.IsFalse(r0A12.IsUrl);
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
            changetype: add
            objectClass: person
            cn: User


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
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a control and a missing changetype throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithControlAndMissingChangetype_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            control: 1.2.840.113556.1.4.805 true
            objectClass: person
            cn: User


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a control followed by a line other than a control or changetype to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change record requires a changetype line after the dn or control lines.", actual.Message, StringComparer.Ordinal);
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
            dn: cn=User,dc=domain,dc=com
            control: 1.2.840.113556.1.4.805
            control: 1.2.840.113556.1.4.473 true: test
            changetype: add
            objectClass: person
            cn: User


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, r0.Controls);
        Assert.HasCount(2, r0.Attributes);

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

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("person", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("cn", r0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.AreEqual("User", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A1.IsUrl);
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
            dn: cn=User,dc=domain,dc=com
            control: 1.2.840.113556.1.4.805
            changetype: add
            objectClass: person
            cn: User


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Controls);
        Assert.HasCount(2, r0.Attributes);

        var r0C0 = r0.Controls[0];
        Assert.AreEqual("1.2.840.113556.1.4.805", r0C0.Oid, StringComparer.Ordinal);
        Assert.IsNull(r0C0.IsCritical);
        Assert.IsFalse(r0C0.TryGetString(out _));
        Assert.IsFalse(r0C0.TryGetBytes(out _));
        Assert.IsFalse(r0C0.IsUrl);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("person", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("cn", r0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.AreEqual("User", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A1.IsUrl);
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
            dn:: Y249VXNlcixkYz1kb21haW4sZGM9Y29t
            changetype: add
            objectClass: person
            cn: User


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.HasCount(2, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("person", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("cn", r0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.AreEqual("User", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A1.IsUrl);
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
            dn:: Invalid-Base64
            changetype: add
            objectClass: person
            cn: User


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
    /// with a DN in Base64 form that is not valid UTF-8 in the second record throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64FormInSecondRecordButInvalidUtf8_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,dc=example,dc=com
            changetype: add
            objectClass: person
            cn: Jane Doe

            dn:: /w==
            changetype: add
            objectClass: person
            cn: User


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 dn in the second record that decodes to invalid UTF-8 to throw an exception.");

        // Assert.
        Assert.AreEqual(6, actual.StartLineNumber);
        Assert.AreEqual(6, actual.EndLineNumber);
        Assert.AreEqual("Line 6: A change record contains an invalid Base64 encoded dn value.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN in Base64 form that contains whitespace in the second record throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64FormInSecondRecordContainingWhitespace_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,dc=example,dc=com
            changetype: add
            objectClass: person
            cn: Jane Doe

            dn:: Y249SmFu ZSBEb2U=
            changetype: add
            objectClass: person
            cn: User


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 dn in the second record containing whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(6, actual.StartLineNumber);
        Assert.AreEqual(6, actual.EndLineNumber);
        Assert.AreEqual("Line 6: A change record contains an invalid Base64 encoded dn value. A value in Base64-encoded form is invalid.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN in Base64 form that decodes to whitespace in the second record throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64FormInSecondRecordDecodingToWhitespace_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,dc=example,dc=com
            changetype: add
            objectClass: person
            cn: Jane Doe

            dn:: IA==
            changetype: add
            objectClass: person
            cn: User


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 dn in the second record decoding to whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(6, actual.StartLineNumber);
        Assert.AreEqual(6, actual.EndLineNumber);
        Assert.AreEqual("Line 6: A change record contains an invalid dn value. A distinguished name cannot consist only of white-space characters.", actual.Message, StringComparer.Ordinal);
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
            changetype: add
            objectClass: person
            cn: User1

            dn: cn=User2,dc=domain,dc=com
            changetype: add
            objectClass: person
            cn: User2


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=User1,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.HasCount(2, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("person", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("cn", r0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.AreEqual("User1", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A1.IsUrl);

        var r1 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[1]);
        Assert.AreEqual("cn=User2,dc=domain,dc=com", r1.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r1.Controls);
        Assert.HasCount(2, r1.Attributes);

        var r1A0 = r1.Attributes[0];
        Assert.AreEqual("objectClass", r1A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r1A0.Options);
        Assert.AreEqual("person", r1A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r1A0.IsUrl);

        var r1A1 = r1.Attributes[1];
        Assert.AreEqual("cn", r1A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r1A1.Options);
        Assert.AreEqual("User2", r1A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r1A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with an option returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOption_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jean Dupont,ou=Sales,dc=domain,dc=com
            changetype: add
            objectClass: person
            cn;lang-fr: Jean Dupont
            description;lang-en: Sales Manager


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=Jean Dupont,ou=Sales,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.HasCount(3, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("person", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("cn", r0A1.Name, StringComparer.Ordinal);
        Assert.HasCount(1, r0A1.Options);
        Assert.AreEqual("lang-fr", r0A1.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Jean Dupont", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A1.IsUrl);

        var r0A2 = r0.Attributes[2];
        Assert.AreEqual("description", r0A2.Name, StringComparer.Ordinal);
        Assert.HasCount(1, r0A2.Options);
        Assert.AreEqual("lang-en", r0A2.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Sales Manager", r0A2.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an option containing an invalid character throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOptionAndInvalidChar_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add
            objectClass: person
            cn;lang@en: User


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an option with invalid character to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-add record contains an invalid attrval-spec. An option may only contain ALPHA, DIGIT or \"-\" characters.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with an empty option throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOptionButEmpty_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add
            objectClass: person
            cn;: User


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an empty option to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-add record contains an invalid attrval-spec. An option is empty.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with options returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add
            objectClass: person
            title;en-us;lang-en: Data Entry Clerk


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.HasCount(2, r0.Attributes);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("title", r0A1.Name, StringComparer.Ordinal);
        Assert.HasCount(2, r0A1.Options);
        Assert.AreEqual("en-us", r0A1.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("lang-en", r0A1.Options[1], StringComparer.Ordinal);
        Assert.AreEqual("Data Entry Clerk", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> without attribute values throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutAttributeValues_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an add record without attributes to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-add record requires at least one attrval-spec entry.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, LdifReaderOptions, CancellationToken)"/>
    /// without attribute values but with empty change-add records allowed returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutAttributeValuesAndAllowEmptyChangeAdd_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User0,dc=domain,dc=com
            changetype: add

            dn: cn=User1,dc=domain,dc=com
            changetype: add
            cn: User1


            """;

        var options = new LdifReaderOptions { AllowEmptyChangeAdd = true };

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, options, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = (ChangeAddRecord)actual[0];
        Assert.AreEqual("cn=User0,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.IsEmpty(r0.Attributes);

        var r1 = (ChangeAddRecord)actual[1];
        Assert.AreEqual("cn=User1,dc=domain,dc=com", r1.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r1.Controls);
        Assert.HasCount(1, r1.Attributes);

        var r1A0 = r1.Attributes[0];
        Assert.AreEqual("cn", r1A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r1A0.Options);
        Assert.AreEqual("User1", r1A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r1A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, LdifReaderOptions, CancellationToken)"/>
    /// without attribute values and with empty change-add records disallowed throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutAttributeValuesAndDisallowEmptyChangeAdd_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add


            """;

        var options = new LdifReaderOptions { AllowEmptyChangeAdd = false };

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, options, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an add record without attributes and with empty change-add records disallowed to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-add record requires at least one attrval-spec entry.", actual.Message, StringComparer.Ordinal);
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
            changetype: add
            objectClass: person
            cn: User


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
            dn: cn=User,dc=domain,dc=com
            changetype: add
            objectClass: person
            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Attributes);

        var a0 = record.Attributes[0];
        Assert.AreEqual("objectClass", a0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(a0.Options);
        Assert.AreEqual("person", a0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(a0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// without a valid attribute or OID throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutValidAttributeOrOid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=User,dc=domain,dc=com
            changetype: add
            objectClass: person
            9invalidAttr: value


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an attribute name starting with a digit to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-add record contains an invalid attrval-spec. An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character.", actual.Message, StringComparer.Ordinal);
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
            changetype: add
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson
            cn: Jane Doe


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.HasCount(4, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("top", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("objectClass", r0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.AreEqual("person", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A1.IsUrl);

        var r0A2 = r0.Attributes[2];
        Assert.AreEqual("objectClass", r0A2.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A2.Options);
        Assert.AreEqual("organizationalPerson", r0A2.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A2.IsUrl);

        var r0A3 = r0.Attributes[3];
        Assert.AreEqual("cn", r0A3.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A3.Options);
        Assert.AreEqual("Jane Doe", r0A3.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A3.IsUrl);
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
            control: 1.2.840.113556.1.4.805 true
            changetype: add
            objectClass: person
            cn: User


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<ChangeAddRecord>(actual[0]);
        Assert.AreEqual("cn=User,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Controls);
        Assert.HasCount(2, r0.Attributes);

        var r0C0 = r0.Controls[0];
        Assert.AreEqual("1.2.840.113556.1.4.805", r0C0.Oid, StringComparer.Ordinal);
        Assert.IsTrue(r0C0.IsCritical);
        Assert.IsFalse(r0C0.TryGetString(out _));
        Assert.IsFalse(r0C0.TryGetBytes(out _));
        Assert.IsFalse(r0C0.IsUrl);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.AreEqual("person", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("cn", r0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.AreEqual("User", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0A1.IsUrl);
    }
}