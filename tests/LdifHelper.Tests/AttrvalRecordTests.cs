namespace LdifHelper;

using Common.Utilities;

/// <summary>
/// Represents tests for the <see cref="AttrvalRecord"/> class.
/// </summary>
[TestClass]
public class AttrvalRecordTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attribute name and an empty value returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttributeNameAndEmptyValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            description:


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("description", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual(string.Empty, r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attribute name containing hyphens returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttributeNameContainingHyphens_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            employee-number: 12345
            job-title: Senior Engineer


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("employee-number", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("12345", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("job-title", r0A1.Name, StringComparer.Ordinal);
        Assert.AreEqual("Senior Engineer", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.IsFalse(r0A1.IsUrl);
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
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            invalid_attr: Value


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken).AsTask(),
            "Expected an attribute name containing an underscore to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: An attrval record contains an invalid attrval-spec. An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attribute name containing numbers returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttributeNameContainingNumbers_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            attr123: Value


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("attr123", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("Value", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);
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
            version: 1
            dn: dc=domain,dc=com
            objectSid:: AQQAAAAAAAUVAAAAfyZ62bAfCynMnR+n


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectSid", r0A0.Name, StringComparer.Ordinal);
        Assert.AreSequenceEqual(Convert.FromBase64String("AQQAAAAAAAUVAAAAfyZ62bAfCynMnR+n"), r0A0.GetBytes());
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);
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
            version: 1
            dn: dc=domain,dc=com
            objectSid::

            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectSid", r0A0.Name, StringComparer.Ordinal);
        Assert.AreSequenceEqual([], r0A0.GetBytes());
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attribute value in Base64 form that is not valid throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttributeValueInBase64FormButInvalid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: dc=domain,dc=com
            objectSid:: InvalidBase64!!!


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken).AsTask(),
            "Expected an attribute value that is not valid Base64 to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: An attrval record contains an invalid attrval-spec. A value in Base64-encoded form is invalid.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attribute value in URL form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttributeValueInUrlForm_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            photo:< file:///usr/local/directory/photos/jane-doe.jpg


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("photo", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("file:///usr/local/directory/photos/jane-doe.jpg", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsTrue(r0A0.IsUrl);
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
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            cn: Jane Doe
            sn: Doe
            objectSid:: AQQAAAAAAAUVAAAAfyZ62bAfCynMnR+n
            photo:< file:///photos/jane.jpg
            description;lang-en: English description
            mail:: amFuZS5kb2VAZXhhbXBsZS5jb20=


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(6, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("cn", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("Jane Doe", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("sn", r0A1.Name, StringComparer.Ordinal);
        Assert.AreEqual("Doe", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.IsFalse(r0A1.IsUrl);

        var r0A2 = r0.Attributes[2];
        Assert.AreEqual("objectSid", r0A2.Name, StringComparer.Ordinal);
        Assert.AreSequenceEqual(Convert.FromBase64String("AQQAAAAAAAUVAAAAfyZ62bAfCynMnR+n"), r0A2.GetBytes());
        Assert.IsEmpty(r0A2.Options);
        Assert.IsFalse(r0A2.IsUrl);

        var r0A3 = r0.Attributes[3];
        Assert.AreEqual("photo", r0A3.Name, StringComparer.Ordinal);
        Assert.AreEqual("file:///photos/jane.jpg", r0A3.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A3.Options);
        Assert.IsTrue(r0A3.IsUrl);

        var r0A4 = r0.Attributes[4];
        Assert.AreEqual("description", r0A4.Name, StringComparer.Ordinal);
        Assert.AreEqual("English description", r0A4.GetString(), StringComparer.Ordinal);
        Assert.HasCount(1, r0A4.Options);
        Assert.AreEqual("lang-en", r0A4.Options[0], StringComparer.Ordinal);
        Assert.IsFalse(r0A4.IsUrl);

        var r0A5 = r0.Attributes[5];
        Assert.AreEqual("mail", r0A5.Name, StringComparer.Ordinal);
        Assert.AreSequenceEqual(Convert.FromBase64String("amFuZS5kb2VAZXhhbXBsZS5jb20="), r0A5.GetBytes());
        Assert.IsEmpty(r0A5.Options);
        Assert.IsFalse(r0A5.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a changetype attribute after the first attribute returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithChangeTypeAttributeAfterFirstAttribute_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            cn: Jane Doe
            changeType: add
            sn: Doe


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, record.Attributes);

        var a0 = record.Attributes[0];
        Assert.AreEqual("cn", a0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(a0.Options);
        Assert.AreEqual("Jane Doe", a0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(a0.IsUrl);

        var a1 = record.Attributes[1];
        Assert.AreEqual("changeType", a1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(a1.Options);
        Assert.AreEqual("add", a1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(a1.IsUrl);

        var a2 = record.Attributes[2];
        Assert.AreEqual("sn", a2.Name, StringComparer.Ordinal);
        Assert.IsEmpty(a2.Options);
        Assert.AreEqual("Doe", a2.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(a2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a complex mix of all features returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithComplexMixOfAllFeatures_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1

            dn:: Y249SmFuZSDDnMOkw7YsZGM9ZXhhbXBsZSxkYz1jb20=
            cn;lang-en: Jane Doe
            cn;lang-de:: SmFuZSDDnMOkw7Y=
            sn: Doe
            mail:: amFuZUBleGFtcGxlLmNvbQ==
            jpegPhoto:< file:///photos/jane.jpg
            description: Regular string value
            title;lang-en;format-text: Software Engineer
            employeeNumber: 12345
            objectClass: top
            objectClass: person
            objectClass: inetOrgPerson


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Üäö,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(11, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("cn", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("Jane Doe", r0A0.GetString(), StringComparer.Ordinal);
        Assert.HasCount(1, r0A0.Options);
        Assert.AreEqual("lang-en", r0A0.Options[0], StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("cn", r0A1.Name, StringComparer.Ordinal);
        Assert.AreSequenceEqual(Convert.FromBase64String("SmFuZSDDnMOkw7Y="), r0A1.GetBytes());
        Assert.HasCount(1, r0A1.Options);
        Assert.AreEqual("lang-de", r0A1.Options[0], StringComparer.Ordinal);
        Assert.IsFalse(r0A1.IsUrl);

        var r0A2 = r0.Attributes[2];
        Assert.AreEqual("sn", r0A2.Name, StringComparer.Ordinal);
        Assert.AreEqual("Doe", r0A2.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A2.Options);
        Assert.IsFalse(r0A2.IsUrl);

        var r0A3 = r0.Attributes[3];
        Assert.AreEqual("mail", r0A3.Name, StringComparer.Ordinal);
        Assert.AreSequenceEqual(Convert.FromBase64String("amFuZUBleGFtcGxlLmNvbQ=="), r0A3.GetBytes());
        Assert.IsEmpty(r0A3.Options);
        Assert.IsFalse(r0A3.IsUrl);

        var r0A4 = r0.Attributes[4];
        Assert.AreEqual("jpegPhoto", r0A4.Name, StringComparer.Ordinal);
        Assert.AreEqual("file:///photos/jane.jpg", r0A4.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A4.Options);
        Assert.IsTrue(r0A4.IsUrl);

        var r0A5 = r0.Attributes[5];
        Assert.AreEqual("description", r0A5.Name, StringComparer.Ordinal);
        Assert.AreEqual("Regular string value", r0A5.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A5.Options);
        Assert.IsFalse(r0A5.IsUrl);

        var r0A6 = r0.Attributes[6];
        Assert.AreEqual("title", r0A6.Name, StringComparer.Ordinal);
        Assert.AreEqual("Software Engineer", r0A6.GetString(), StringComparer.Ordinal);
        Assert.HasCount(2, r0A6.Options);
        Assert.AreEqual("lang-en", r0A6.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("format-text", r0A6.Options[1], StringComparer.Ordinal);
        Assert.IsFalse(r0A6.IsUrl);

        var r0A7 = r0.Attributes[7];
        Assert.AreEqual("employeeNumber", r0A7.Name, StringComparer.Ordinal);
        Assert.AreEqual("12345", r0A7.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A7.Options);
        Assert.IsFalse(r0A7.IsUrl);

        var r0A8 = r0.Attributes[8];
        Assert.AreEqual("objectClass", r0A8.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", r0A8.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A8.Options);
        Assert.IsFalse(r0A8.IsUrl);

        var r0A9 = r0.Attributes[9];
        Assert.AreEqual("objectClass", r0A9.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", r0A9.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A9.Options);
        Assert.IsFalse(r0A9.IsUrl);

        var r0A10 = r0.Attributes[10];
        Assert.AreEqual("objectClass", r0A10.Name, StringComparer.Ordinal);
        Assert.AreEqual("inetOrgPerson", r0A10.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A10.Options);
        Assert.IsFalse(r0A10.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with an empty DN returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnButEmpty_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn:
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual(string.Empty, record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, record.Attributes);

        var a0 = record.Attributes[0];
        Assert.AreEqual("objectClass", a0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(a0.Options);
        Assert.AreEqual("top", a0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(a0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN that consists only of whitespace throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnButWhitespace_ShouldThrow()
    {
        // Arrange.
        const string tab = "\t";
        const string content =
            $"""
            version: 1
            dn:{tab}
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a dn consisting only of whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: A record contains an invalid dn value. A distinguished name cannot consist only of white-space characters.", actual.Message, StringComparer.Ordinal);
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
            version: 1
            dn:: Y249SGVsbG8gV29ybGQsZGM9ZXhhbXBsZSxkYz1jb20=
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Hello World,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);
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
            version: 1
            dn:: InvalidBase64!!!
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken).AsTask(),
            "Expected a dn that is not valid Base64 to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: A record contains an invalid Base64 encoded dn value. A value in Base64-encoded form is invalid.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN in Base64 form that is not valid UTF-8 throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64FormButInvalidUtf8_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn:: /w==
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act, Assert.
        var e = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 dn that decodes to invalid UTF-8 to throw an exception.");

        Assert.IsInstanceOfType<System.Text.DecoderFallbackException>(e.InnerException);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN in Base64 form containing non-ASCII characters returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64FormContainingNonAsciiCharacters_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn:: Y249TcO8bGxlcixkYz1leGFtcGxlLGRjPWNvbQ==
            cn: Mueller
            objectClass: person


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Müller,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("cn", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("Mueller", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("objectClass", r0A1.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.IsFalse(r0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN in Base64 form that contains whitespace throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64FormContainingWhitespace_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn:: Y249SmFu ZSBEb2U=
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 dn containing whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: A record contains an invalid Base64 encoded dn value. A value in Base64-encoded form is invalid.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN in Base64 form that decodes to whitespace throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInBase64FormDecodingToWhitespace_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn:: IA==
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 dn decoding to whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: A record contains an invalid dn value. A distinguished name cannot consist only of white-space characters.", actual.Message, StringComparer.Ordinal);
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
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            objectClass: top

            dn:: /w==
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 dn in the second record that decodes to invalid UTF-8 to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: An attrval record contains an invalid Base64 encoded dn value.", actual.Message, StringComparer.Ordinal);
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
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            objectClass: top

            dn:: Y249SmFu ZSBEb2U=
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 dn in the second record containing whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: An attrval record contains an invalid Base64 encoded dn value. A value in Base64-encoded form is invalid.", actual.Message, StringComparer.Ordinal);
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
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            objectClass: top

            dn:: IA==
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a Base64 dn in the second record decoding to whitespace to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: An attrval record contains an invalid dn value. A distinguished name cannot consist only of white-space characters.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a DN in standard form and trailing spaces returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDnInStandardFormAndTrailingSpaces_ReturnsExpectedResults()
    {
        // Arrange.
        const string space = " ";
        const string content =
            $"""
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com{space}
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com ", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, record.Attributes);

        var a0 = record.Attributes[0];
        Assert.AreEqual("objectClass", a0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(a0.Options);
        Assert.AreEqual("top", a0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(a0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with an empty option throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithEmptyOption_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            cn;: Jane Doe


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken).AsTask(),
            "Expected an empty option to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: An attrval record contains an invalid attrval-spec. An option is empty.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with folded lines returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithFoldedLines_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchi
             tecture,ou=InformationSecurity,ou=EnterpriseTechnology,ou=GlobalITServices,ou
             =CorporateOperations,ou=HeadOffice,ou=NorthAmerica,ou=United States of Americ
             a,ou=Employees,ou=People,dc=example,dc=corp,dc=internal
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson
            memberOf: cn=Admins,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityA
             rchitecture,ou=InformationSecurity,ou=EnterpriseTechnology,ou=GlobalITService
             s,ou=CorporateOperations,ou=HeadOffice,ou=NorthAmerica,ou=United States of Am
             erica,ou=Employees,ou=People,dc=example,dc=corp,dc=internal


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchitecture,ou=InformationSecurity,ou=EnterpriseTechnology,ou=GlobalITServices,ou=CorporateOperations,ou=HeadOffice,ou=NorthAmerica,ou=United States of America,ou=Employees,ou=People,dc=example,dc=corp,dc=internal", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(4, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("objectClass", r0A1.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.IsFalse(r0A1.IsUrl);

        var r0A2 = r0.Attributes[2];
        Assert.AreEqual("objectClass", r0A2.Name, StringComparer.Ordinal);
        Assert.AreEqual("organizationalPerson", r0A2.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A2.Options);
        Assert.IsFalse(r0A2.IsUrl);

        var r0A3 = r0.Attributes[3];
        Assert.AreEqual("memberOf", r0A3.Name, StringComparer.Ordinal);
        Assert.AreEqual("cn=Admins,ou=Engineering,ou=IdentityAndAccessManagement,ou=SecurityArchitecture,ou=InformationSecurity,ou=EnterpriseTechnology,ou=GlobalITServices,ou=CorporateOperations,ou=HeadOffice,ou=NorthAmerica,ou=United States of America,ou=Employees,ou=People,dc=example,dc=corp,dc=internal", r0A3.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A3.Options);
        Assert.IsFalse(r0A3.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a missing value spec separator throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMissingValueSpecSeparator_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            cn Jane Doe


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken).AsTask(),
            "Expected an attribute line without a colon separator to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: An attrval record contains an invalid attrval-spec. An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.", actual.Message, StringComparer.Ordinal);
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
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            objectClass: top



            dn: cn=John Doe,ou=Sales,dc=domain,dc=com
            objectClass: person


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);

        var r1 = Assert.IsInstanceOfType<AttrvalRecord>(actual[1]);
        Assert.AreEqual("cn=John Doe,ou=Sales,dc=domain,dc=com", r1.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r1.Attributes);

        var r1A0 = r1.Attributes[0];
        Assert.AreEqual("objectClass", r1A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", r1A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r1A0.Options);
        Assert.IsFalse(r1A0.IsUrl);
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
            version: 1

            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson

            dn: cn=John Doe,ou=Sales,dc=domain,dc=com
            objectClass: top
            objectClass: person
            objectClass: inetOrgPerson

            dn: cn=Anne Doe,ou=Sales,dc=domain,dc=com
            objectClass: top
            objectClass: person
            objectClass: posixAccount


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(3, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("objectClass", r0A1.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.IsFalse(r0A1.IsUrl);

        var r0A2 = r0.Attributes[2];
        Assert.AreEqual("objectClass", r0A2.Name, StringComparer.Ordinal);
        Assert.AreEqual("organizationalPerson", r0A2.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A2.Options);
        Assert.IsFalse(r0A2.IsUrl);

        var r1 = Assert.IsInstanceOfType<AttrvalRecord>(actual[1]);
        Assert.AreEqual("cn=John Doe,ou=Sales,dc=domain,dc=com", r1.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, r1.Attributes);

        var r1A0 = r1.Attributes[0];
        Assert.AreEqual("objectClass", r1A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", r1A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r1A0.Options);
        Assert.IsFalse(r1A0.IsUrl);

        var r1A1 = r1.Attributes[1];
        Assert.AreEqual("objectClass", r1A1.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", r1A1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r1A1.Options);
        Assert.IsFalse(r1A1.IsUrl);

        var r1A2 = r1.Attributes[2];
        Assert.AreEqual("objectClass", r1A2.Name, StringComparer.Ordinal);
        Assert.AreEqual("inetOrgPerson", r1A2.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r1A2.Options);
        Assert.IsFalse(r1A2.IsUrl);

        var r2 = Assert.IsInstanceOfType<AttrvalRecord>(actual[2]);
        Assert.AreEqual("cn=Anne Doe,ou=Sales,dc=domain,dc=com", r2.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, r2.Attributes);

        var r2A0 = r2.Attributes[0];
        Assert.AreEqual("objectClass", r2A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", r2A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r2A0.Options);
        Assert.IsFalse(r2A0.IsUrl);

        var r2A1 = r2.Attributes[1];
        Assert.AreEqual("objectClass", r2A1.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", r2A1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r2A1.Options);
        Assert.IsFalse(r2A1.IsUrl);

        var r2A2 = r2.Attributes[2];
        Assert.AreEqual("objectClass", r2A2.Name, StringComparer.Ordinal);
        Assert.AreEqual("posixAccount", r2A2.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r2A2.Options);
        Assert.IsFalse(r2A2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with multiple records and a DN in Base64 form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMultipleRecordsAndDnInBase64Form_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1

            dn:: Y249SmFuZSBEb2UsZGM9ZXhhbXBsZSxkYz1jb20=
            cn: Jane Doe
            sn: Doe

            dn:: Y249Sm9obiBEb2UsZGM9ZXhhbXBsZSxkYz1jb20=
            cn: John Doe
            sn: Doe


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("cn", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("Jane Doe", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("sn", r0A1.Name, StringComparer.Ordinal);
        Assert.AreEqual("Doe", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.IsFalse(r0A1.IsUrl);

        var a1 = Assert.IsInstanceOfType<AttrvalRecord>(actual[1]);
        Assert.AreEqual("cn=John Doe,dc=example,dc=com", a1.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, a1.Attributes);

        var r1A0 = a1.Attributes[0];
        Assert.AreEqual("cn", r1A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("John Doe", r1A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r1A0.Options);
        Assert.IsFalse(r1A0.IsUrl);

        var r1A1 = a1.Attributes[1];
        Assert.AreEqual("sn", r1A1.Name, StringComparer.Ordinal);
        Assert.AreEqual("Doe", r1A1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r1A1.Options);
        Assert.IsFalse(r1A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with an invalid OID throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOidButInvalid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            0.9.2342.19200x00.100.1.1: invalid


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken).AsTask(),
            "Expected an OID containing alphabetic characters to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: An attrval record contains an invalid attrval-spec. An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an OID under the ISO root returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOidFromIso_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            1.3.6.1.4.1.42.2.27.4.1.11: sunPreferredDomain


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("1.3.6.1.4.1.42.2.27.4.1.11", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("sunPreferredDomain", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an OID under the ITU-T root returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOidFromItut_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            0.9.2342.19200300.100.1.1: uid


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("0.9.2342.19200300.100.1.1", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("uid", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an OID under the joint root returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOidFromJoint_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            2.5.4.3: cn


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("2.5.4.3", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("cn", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);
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
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            cn;lang-en: Jane Doe


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("cn", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("Jane Doe", r0A0.GetString(), StringComparer.Ordinal);
        Assert.HasCount(1, r0A0.Options);
        Assert.AreEqual("lang-en", r0A0.Options[0], StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an option and an attribute value in Base64 form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOptionAndAttributeValueInBase64Form_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            description;lang-en;lang-us:: RW5nbGlzaCBkZXNjcmlwdGlvbg==


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("description", r0A0.Name, StringComparer.Ordinal);
        Assert.AreSequenceEqual(Convert.FromBase64String("RW5nbGlzaCBkZXNjcmlwdGlvbg=="), r0A0.GetBytes());
        Assert.HasCount(2, r0A0.Options);
        Assert.AreEqual("lang-en", r0A0.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("lang-us", r0A0.Options[1], StringComparer.Ordinal);
        Assert.IsFalse(r0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an option and an attribute value in URL form returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOptionAndAttributeValueInUrlForm_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            jpegPhoto;binary:< file:///usr/local/photos/jane.jpg


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,dc=example,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("jpegPhoto", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("file:///usr/local/photos/jane.jpg", r0A0.GetString(), StringComparer.Ordinal);
        Assert.HasCount(1, r0A0.Options);
        Assert.AreEqual("binary", r0A0.Options[0], StringComparer.Ordinal);
        Assert.IsTrue(r0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an option and consecutive semicolons throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOptionAndConsecutiveSemicolons_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            cn;lang-en;;lang-us: Jane Doe


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken).AsTask(),
            "Expected an empty option between consecutive semicolons to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: An attrval record contains an invalid attrval-spec. An option is empty.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with an invalid option throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithOptionButInvalid_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com
            cn;lang_en: Jane Doe


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken).AsTask(),
            "Expected an option containing an underscore to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: An attrval record contains an invalid attrval-spec. An option may only contain ALPHA, DIGIT or \"-\" characters.", actual.Message, StringComparer.Ordinal);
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
            version: 1
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson
            givenName;lang-en;en-us: Jane


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(4, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("objectClass", r0A1.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.IsFalse(r0A1.IsUrl);

        var r0A2 = r0.Attributes[2];
        Assert.AreEqual("objectClass", r0A2.Name, StringComparer.Ordinal);
        Assert.AreEqual("organizationalPerson", r0A2.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A2.Options);
        Assert.IsFalse(r0A2.IsUrl);

        var r0A3 = r0.Attributes[3];
        Assert.AreEqual("givenName", r0A3.Name, StringComparer.Ordinal);
        Assert.AreEqual("Jane", r0A3.GetString(), StringComparer.Ordinal);
        Assert.HasCount(2, r0A3.Options);
        Assert.AreEqual("lang-en", r0A3.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("en-us", r0A3.Options[1], StringComparer.Ordinal);
        Assert.IsFalse(r0A3.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// without an attribute name or values throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutAttributeNameAndValues_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            dn: cn=Jane Doe,dc=example,dc=com


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken).AsTask(),
            "Expected a record without an attribute value to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: An attrval record requires at least one attrval-spec entry.", actual.Message, StringComparer.Ordinal);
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
            version: 1
            objectClass: top


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            () => LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken).AsTask(),
            "Expected a record that does not start with a dn specification to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: Invalid dn-spec. The line must start with \"dn:\".", actual.Message, StringComparer.Ordinal);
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
            objectClass: top
            cn: Jane Doe
            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, record.Attributes);

        var a0 = record.Attributes[0];
        Assert.AreEqual("objectClass", a0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(a0.Options);
        Assert.AreEqual("top", a0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(a0.IsUrl);

        var a1 = record.Attributes[1];
        Assert.AreEqual("cn", a1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(a1.Options);
        Assert.AreEqual("Jane Doe", a1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(a1.IsUrl);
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
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            objectClass: top

            cn: John Doe
            objectClass: person


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a second attrval record with an invalid dn-spec to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: An attrval record contains an invalid dn-spec. The line must start with \"dn:\".", actual.Message, StringComparer.Ordinal);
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
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var r0 = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, r0.Attributes);

        var r0A0 = r0.Attributes[0];
        Assert.AreEqual("objectClass", r0A0.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", r0A0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A0.Options);
        Assert.IsFalse(r0A0.IsUrl);

        var r0A1 = r0.Attributes[1];
        Assert.AreEqual("objectClass", r0A1.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", r0A1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A1.Options);
        Assert.IsFalse(r0A1.IsUrl);

        var r0A2 = r0.Attributes[2];
        Assert.AreEqual("objectClass", r0A2.Name, StringComparer.Ordinal);
        Assert.AreEqual("organizationalPerson", r0A2.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(r0A2.Options);
        Assert.IsFalse(r0A2.IsUrl);
    }
}