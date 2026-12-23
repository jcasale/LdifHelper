namespace LdifHelper;

using Common.Utilities;

using static Common.Utilities.StringHelpers;

/// <summary>
/// Represents tests for the <see cref="ChangeModifyRecord"/> class.
/// </summary>
[TestClass]
public class ChangeModifyTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attrval spec containing an empty option throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttrvalSpecEmptyOption_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description
            description;: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an empty option in a value line to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-modify record contains an invalid attrval-spec. An option is empty.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attrval spec containing an invalid attribute name throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttrvalSpecInvalidAttributeName_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description
            9description: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an invalid attribute name in a value line to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-modify record contains an invalid attrval-spec. An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attrval spec whose options match in a different order and case returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttrvalSpecMatchingOptionsInDifferentOrderAndCase_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description;lang-en;x-note
            description;X-NOTE;LANG-EN: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.HasCount(1, record.Changes);

        var c0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("description", c0.Name, StringComparer.Ordinal);
        Assert.HasCount(2, c0.Options);
        Assert.AreEqual("lang-en", c0.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("x-note", c0.Options[1], StringComparer.Ordinal);
        Assert.HasCount(1, c0.Attributes);

        var c0A0 = c0.Attributes[0];
        Assert.AreEqual("description", c0A0.Name, StringComparer.Ordinal);
        Assert.HasCount(2, c0A0.Options);
        Assert.AreEqual("X-NOTE", c0A0.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("LANG-EN", c0A0.Options[1], StringComparer.Ordinal);
        Assert.AreEqual("Engineer", c0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(c0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attrval spec whose attribute name is mismatched throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttrvalSpecMismatchedAttributeName_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description
            title: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a value attribute that doesn't match mod-spec to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-modify record contains an attrval-spec with a different attribute name than the mod-spec.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attrval spec whose options are mismatched returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttrvalSpecMismatchedOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description;lang-en
            description;lang-fr: Ingenieur
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var c0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("description", c0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, c0.Options);
        Assert.AreEqual("lang-en", c0.Options[0], StringComparer.Ordinal);
        Assert.HasCount(1, c0.Attributes);

        var c0A0 = c0.Attributes[0];
        Assert.AreEqual("description", c0A0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, c0A0.Options);
        Assert.AreEqual("lang-fr", c0A0.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Ingenieur", c0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(c0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an attrval spec missing its colon throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttrvalSpecMissingColon_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description
            description Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a missing colon in an attribute value line to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: A change-modify record contains an invalid attrval-spec. An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with attrval specs that each have different options returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithAttrvalSpecsEachWithDifferentOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: givenName
            givenName;lang-en: Sonia
            givenName;lang-en-in: Soniya
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var c0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("givenName", c0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(c0.Options);
        Assert.HasCount(2, c0.Attributes);

        var c0A0 = c0.Attributes[0];
        Assert.AreEqual("givenName", c0A0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, c0A0.Options);
        Assert.AreEqual("lang-en", c0A0.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Sonia", c0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(c0A0.IsUrl);

        var c0A1 = c0.Attributes[1];
        Assert.AreEqual("givenName", c0A1.Name, StringComparer.Ordinal);
        Assert.HasCount(1, c0A1.Options);
        Assert.AreEqual("lang-en-in", c0A1.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Soniya", c0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(c0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with consecutive mod specs where only the first has options does not carry the options over to the second.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithConsecutiveModSpecsAndOptionsOnFirstOnly_ShouldNotCarryOptionsOver()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: mail;lang-en
            mail;lang-en: a
            -
            add: mail
            mail: b
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(2, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("mail", m0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0.Options);
        Assert.AreEqual("lang-en", m0.Options[0], StringComparer.Ordinal);
        Assert.HasCount(1, m0.Attributes);

        var m0A0 = m0.Attributes[0];
        Assert.AreEqual("mail", m0A0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0A0.Options);
        Assert.AreEqual("lang-en", m0A0.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("a", m0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A0.IsUrl);

        var m1 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[1]);
        Assert.AreEqual("mail", m1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m1.Options);
        Assert.HasCount(1, m1.Attributes);

        var m1A0 = m1.Attributes[0];
        Assert.AreEqual("mail", m1A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m1A0.Options);
        Assert.AreEqual("b", m1A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m1A0.IsUrl);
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
            control: 1.2.3
            control: 1.2.4 true
            changetype: modify
            add: cn
            cn: a
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(2, record.Controls);
        Assert.HasCount(1, record.Changes);

        var c0 = record.Controls[0];
        Assert.AreEqual("1.2.3", c0.Oid, StringComparer.Ordinal);
        Assert.IsNull(c0.IsCritical);
        Assert.IsFalse(c0.TryGetString(out _));
        Assert.IsFalse(c0.TryGetBytes(out _));
        Assert.IsFalse(c0.IsUrl);

        var c1 = record.Controls[1];
        Assert.AreEqual("1.2.4", c1.Oid, StringComparer.Ordinal);
        Assert.IsTrue(c1.IsCritical);
        Assert.IsFalse(c1.TryGetString(out _));
        Assert.IsFalse(c1.TryGetBytes(out _));
        Assert.IsFalse(c1.IsUrl);

        var m0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("cn", m0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0.Options);
        Assert.HasCount(1, m0.Attributes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with a double separator throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDoubleSeparator_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description
            description: Engineer
            -
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected two consecutive hyphens to throw an exception.");

        // Assert.
        Assert.AreEqual(6, actual.StartLineNumber);
        Assert.AreEqual(6, actual.EndLineNumber);
        Assert.AreEqual("Line 6: A change-modify record requires a valid mod-spec line after the changetype line. Unknown mod-spec type.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an empty record after a changetype returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithEmptyRecordAfterChangetype_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify

            dn: cn=John Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description
            description: Manager
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.IsEmpty(r0.Changes);

        var r1 = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[1]);
        Assert.AreEqual("cn=John Doe,ou=Sales,dc=domain,dc=com", r1.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r1.Controls);
        Assert.HasCount(1, r1.Changes);

        var r1C0 = Assert.IsInstanceOfType<ModSpecAddEntry>(r1.Changes[0]);
        Assert.AreEqual("description", r1C0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r1C0.Options);
        Assert.HasCount(1, r1C0.Attributes);

        var r1C0A0 = r1C0.Attributes[0];
        Assert.AreEqual("description", r1C0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r1C0A0.Options);
        Assert.AreEqual("Manager", r1C0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r1C0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with an invalid Base64-encoded DN throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithInvalidBase64EncodedDn_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn:: Invalid@Base64!!!
            changetype: modify
            add: description
            description: Engineer
            -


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
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with an invalid changetype throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithInvalidChangeType_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: update
            add: description
            description: Engineer
            -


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
    /// with an invalid mod spec type throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithInvalidModSpecType_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            update: description
            description: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an unknown mod-spec type (update) to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-modify record requires a valid mod-spec line after the changetype line. Unknown mod-spec type.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with a missing changetype throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMissingChangetype_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            add: telephoneNumber
            telephoneNumber: +1 555 1234
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a missing changetype line to throw an exception.");

        // Assert.
        Assert.AreEqual(4, actual.StartLineNumber);
        Assert.AreEqual(4, actual.EndLineNumber);
        Assert.AreEqual("Line 4: An attrval record contains an invalid attrval-spec. An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid).", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/> with a missing DN throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMissingDn_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            changetype: modify
            add: description
            description: Engineer
            -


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
    /// with a missing mod spec returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMissingModSpec_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.IsEmpty(record.Changes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a missing mod spec after a valid record returns the expected results.
    /// </summary>
    /// <remarks>
    /// This guards against the reader failing to clear its accumulated mod-specs after yielding a record (e.g., the
    /// call to <see cref="List{T}.Clear"/> is removed).
    /// The second record would then inherit the first record's mod-specs.
    /// </remarks>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMissingModSpecAfterValidRecord_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description
            description: Manager
            -

            dn: cn=John Doe,ou=Sales,dc=domain,dc=com
            changetype: modify


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(2, actual);

        var r0 = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", r0.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r0.Controls);
        Assert.HasCount(1, r0.Changes);

        var r0C0 = Assert.IsInstanceOfType<ModSpecAddEntry>(r0.Changes[0]);
        Assert.AreEqual("description", r0C0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0C0.Options);
        Assert.HasCount(1, r0C0.Attributes);

        var r0C0A0 = r0C0.Attributes[0];
        Assert.AreEqual("description", r0C0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(r0C0A0.Options);
        Assert.AreEqual("Manager", r0C0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(r0C0A0.IsUrl);

        var r1 = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[1]);
        Assert.AreEqual("cn=John Doe,ou=Sales,dc=domain,dc=com", r1.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(r1.Controls);
        Assert.IsEmpty(r1.Changes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a missing mod spec at the end of the input returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMissingModSpecAtEndOfInput_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.IsEmpty(record.Changes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a control but a missing mod spec returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMissingModSpecButControl_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            control: 1.2.3.4 true: value
            changetype: modify


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(1, record.Controls);
        Assert.IsEmpty(record.Changes);

        var c0 = record.Controls[0];
        Assert.AreEqual("1.2.3.4", c0.Oid, StringComparer.Ordinal);
        Assert.IsTrue(c0.IsCritical);
        Assert.AreEqual("value", c0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(c0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mixed mod spec and attrval spec throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMixedModSpecAndAttrvalSpec_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description
            description: Engineer
            objectClass: person
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an invalid mixing of attribute names to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: A change-modify record contains an attrval-spec with a different attribute name than the mod-spec.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec add returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecAdd_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: telephoneNumber
            telephoneNumber: +1 555 1234
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("telephoneNumber", m0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0.Options);
        Assert.HasCount(1, m0.Attributes);

        var m0A1 = m0.Attributes[0];
        Assert.AreEqual("telephoneNumber", m0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A1.Options);
        Assert.AreEqual("+1 555 1234", m0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec add and a mod spec replace that each have options returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecAddAndReplaceWithOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description;lang-fr
            description;lang-fr: Ingénieur Logiciel
            -
            replace: title;lang-en
            title;lang-en: Software Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(2, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("description", m0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0.Options);
        Assert.AreEqual("lang-fr", m0.Options[0], StringComparer.Ordinal);
        Assert.HasCount(1, m0.Attributes);

        var m0A1 = m0.Attributes[0];
        Assert.AreEqual("description", m0A1.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0A1.Options);
        Assert.AreEqual("lang-fr", m0A1.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Ingénieur Logiciel", m0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A1.IsUrl);

        var m1 = Assert.IsInstanceOfType<ModSpecReplaceEntry>(record.Changes[1]);
        Assert.AreEqual("title", m1.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m1.Options);
        Assert.AreEqual("lang-en", m1.Options[0], StringComparer.Ordinal);
        Assert.HasCount(1, m1.Attributes);

        var m1A1 = m1.Attributes[0];
        Assert.AreEqual("title", m1A1.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m1A1.Options);
        Assert.AreEqual("lang-en", m1A1.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Software Engineer", m1A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m1A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec add of multiple values returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecAddMultipleValues_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: mail
            mail: jane.doe@example.com
            mail: jdoe@example.com
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("mail", m0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0.Options);
        Assert.HasCount(2, m0.Attributes);

        var m0A1 = m0.Attributes[0];
        Assert.AreEqual("mail", m0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A1.Options);
        Assert.AreEqual("jane.doe@example.com", m0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A1.IsUrl);

        var m0A2 = m0.Attributes[1];
        Assert.AreEqual("mail", m0A2.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A2.Options);
        Assert.AreEqual("jdoe@example.com", m0A2.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec add that has a value in Base64 form that is empty returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecAddValueInBase64FormButEmpty_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: jpegPhoto
            jpegPhoto::
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("jpegPhoto", m0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0.Options);
        Assert.HasCount(1, m0.Attributes);

        var m0A0 = m0.Attributes[0];
        Assert.AreEqual("jpegPhoto", m0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A0.Options);
        Assert.AreSequenceEqual([], m0A0.GetBytes());
        Assert.IsFalse(m0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec add that has multiple options returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecAddWithMultipleOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: title;en-us;lang-en
            title;en-us;lang-en: Data Entry Clerk
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("title", m0.Name, StringComparer.Ordinal);
        Assert.HasCount(2, m0.Options);
        Assert.AreEqual("en-us", m0.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("lang-en", m0.Options[1], StringComparer.Ordinal);
        Assert.HasCount(1, m0.Attributes);

        var m0A1 = m0.Attributes[0];
        Assert.AreEqual("title", m0A1.Name, StringComparer.Ordinal);
        Assert.HasCount(2, m0A1.Options);
        Assert.AreEqual("en-us", m0A1.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("lang-en", m0A1.Options[1], StringComparer.Ordinal);
        Assert.AreEqual("Data Entry Clerk", m0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec add that has options returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecAddWithOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description;lang-en
            description;lang-en: Engineer in Sales Department
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("description", m0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0.Options);
        Assert.AreEqual("lang-en", m0.Options[0], StringComparer.Ordinal);
        Assert.HasCount(1, m0.Attributes);

        var m0A1 = m0.Attributes[0];
        Assert.AreEqual("description", m0A1.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0A1.Options);
        Assert.AreEqual("lang-en", m0A1.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Engineer in Sales Department", m0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec and no values returns a change without attributes.
    /// </summary>
    /// <param name="modSpecType">The mod-spec type keyword under test.</param>
    /// <param name="expectedType">The expected type of the change.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("add", typeof(ModSpecAddEntry))]
    [DataRow("delete", typeof(ModSpecDeleteEntry))]
    [DataRow("replace", typeof(ModSpecReplaceEntry))]
    public async Task DeserializeAsyncEnumerable_WithModSpecAndNoValues_ReturnsExpectedResults(string modSpecType, Type expectedType)
    {
        // Arrange.
        var content = MergeLines(
            NewLineKind.Unix,
            "dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com",
            "changetype: modify",
            $"{modSpecType}: description",
            "-",
            string.Empty);

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = record.Changes[0];
        Assert.IsInstanceOfType(m0, expectedType);
        Assert.AreEqual("description", m0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0.Options);
        Assert.IsEmpty(m0.Attributes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec and an OID as the attribute name returns the OID as the name.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecAndOidAttributeName_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: 2.5.4.3
            2.5.4.3: a
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("2.5.4.3", m0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0.Options);
        Assert.HasCount(1, m0.Attributes);

        var m0A0 = m0.Attributes[0];
        Assert.AreEqual("2.5.4.3", m0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A0.Options);
        Assert.AreEqual("a", m0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a case-insensitive mod spec returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecCaseInsensitive_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            DN: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            ChangeType: MODIFY
            Add: description
            description: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var c0 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[0]);
        Assert.AreEqual("description", c0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(c0.Options);
        Assert.HasCount(1, c0.Attributes);

        var c0A0 = c0.Attributes[0];
        Assert.AreEqual("description", c0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(c0A0.Options);
        Assert.AreEqual("Engineer", c0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(c0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec delete returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecDelete_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            delete: facsimileTelephoneNumber
            facsimileTelephoneNumber: +1 555 5678
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecDeleteEntry>(record.Changes[0]);
        Assert.AreEqual("facsimileTelephoneNumber", m0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0.Options);
        Assert.HasCount(1, m0.Attributes);

        var m0A1 = m0.Attributes[0];
        Assert.AreEqual("facsimileTelephoneNumber", m0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A1.Options);
        Assert.AreEqual("+1 555 5678", m0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec delete and a mod spec add that each have options returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecDeleteAndAddWithOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            delete: jpegPhoto;binary
            -
            add: thumbnailPhoto;binary
            thumbnailPhoto;binary:: /9j/4AAQSkZJRgABAQEAYABgAAD/2wBD
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(2, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecDeleteEntry>(record.Changes[0]);
        Assert.AreEqual("jpegPhoto", m0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0.Options);
        Assert.AreEqual("binary", m0.Options[0], StringComparer.Ordinal);
        Assert.IsEmpty(m0.Attributes);

        var m1 = Assert.IsInstanceOfType<ModSpecAddEntry>(record.Changes[1]);
        Assert.AreEqual("thumbnailPhoto", m1.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m1.Options);
        Assert.AreEqual("binary", m1.Options[0], StringComparer.Ordinal);
        Assert.HasCount(1, m1.Attributes);

        var m1A1 = m1.Attributes[0];
        Assert.AreEqual("thumbnailPhoto", m1A1.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m1A1.Options);
        Assert.AreEqual("binary", m1A1.Options[0], StringComparer.Ordinal);
        Assert.AreSequenceEqual(Convert.FromBase64String("/9j/4AAQSkZJRgABAQEAYABgAAD/2wBD"), m1A1.GetBytes());
        Assert.IsFalse(m1A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec delete of multiple values returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecDeleteMultipleValues_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            delete: telephoneNumber
            telephoneNumber: +1 555 1234
            telephoneNumber: +1 555 5678
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecDeleteEntry>(record.Changes[0]);
        Assert.AreEqual("telephoneNumber", m0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0.Options);
        Assert.HasCount(2, m0.Attributes);

        var m0A1 = m0.Attributes[0];
        Assert.AreEqual("telephoneNumber", m0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A1.Options);
        Assert.AreEqual("+1 555 1234", m0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A1.IsUrl);

        var m0A2 = m0.Attributes[1];
        Assert.AreEqual("telephoneNumber", m0A2.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A2.Options);
        Assert.AreEqual("+1 555 5678", m0A2.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec delete that has options returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecDeleteWithOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            delete: description;lang-fr
            description;lang-fr: Ingénieur
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecDeleteEntry>(record.Changes[0]);
        Assert.AreEqual("description", m0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0.Options);
        Assert.AreEqual("lang-fr", m0.Options[0], StringComparer.Ordinal);
        Assert.HasCount(1, m0.Attributes);

        var m0A1 = m0.Attributes[0];
        Assert.AreEqual("description", m0A1.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0A1.Options);
        Assert.AreEqual("lang-fr", m0A1.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Ingénieur", m0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec containing an empty option throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecEmptyOption_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description;
            description;: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an empty option after a semicolon to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-modify record requires a valid mod-spec line after the changetype line. An option is empty.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec containing an invalid attribute name starting with a digit throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecInvalidAttributeNameStartingWithDigit_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: 9description
            9description: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an attribute name that starts with a digit to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-modify record requires a valid mod-spec line after the changetype line. An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec containing an invalid attribute name with a special character throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecInvalidAttributeNameWithSpecialChar_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: desc@ription
            desc@ription: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an invalid character in an attribute name to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-modify record requires a valid mod-spec line after the changetype line. An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec containing an invalid option with a special character throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecInvalidOptionWithSpecialChar_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description;lang@en
            description;lang@en: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an invalid character in option to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-modify record requires a valid mod-spec line after the changetype line. An option may only contain ALPHA, DIGIT or \"-\" characters.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec that has leading whitespace throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecLeadingWhitespace_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
             add: description
            description: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a leading space before mod-spec to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Lines 2-3: A change record contains an invalid changetype. Unknown change record type.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec missing its attribute name throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecMissingAttributeName_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add:
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an empty attribute name to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-modify record requires a valid mod-spec line after the changetype line. The attribute name is empty.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec missing its separator throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecMissingSeparator_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description
            description: Engineer


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a missing hyphen after mod-spec to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: A change-modify record contains an empty line in the middle of a mod-spec.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec replace returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecReplace_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            replace: description
            description: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecReplaceEntry>(record.Changes[0]);
        Assert.AreEqual("description", m0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0.Options);
        Assert.HasCount(1, m0.Attributes);

        var m0A1 = m0.Attributes[0];
        Assert.AreEqual("description", m0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A1.Options);
        Assert.AreEqual("Engineer", m0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec replace of multiple values returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecReplaceMultipleValues_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            replace: postalAddress
            postalAddress: 123 Main St
            postalAddress: Suite 100
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecReplaceEntry>(record.Changes[0]);
        Assert.AreEqual("postalAddress", m0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0.Options);
        Assert.HasCount(2, m0.Attributes);

        var m0A1 = m0.Attributes[0];
        Assert.AreEqual("postalAddress", m0A1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A1.Options);
        Assert.AreEqual("123 Main St", m0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A1.IsUrl);

        var m0A2 = m0.Attributes[1];
        Assert.AreEqual("postalAddress", m0A2.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A2.Options);
        Assert.AreEqual("Suite 100", m0A2.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec replace that has options returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecReplaceWithOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            replace: title;lang-en
            title;lang-en: Senior Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var m0 = Assert.IsInstanceOfType<ModSpecReplaceEntry>(record.Changes[0]);
        Assert.AreEqual("title", m0.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0.Options);
        Assert.AreEqual("lang-en", m0.Options[0], StringComparer.Ordinal);
        Assert.HasCount(1, m0.Attributes);

        var m0A1 = m0.Attributes[0];
        Assert.AreEqual("title", m0A1.Name, StringComparer.Ordinal);
        Assert.HasCount(1, m0A1.Options);
        Assert.AreEqual("lang-en", m0A1.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Senior Engineer", m0A1.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A1.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec that has a trailing empty option throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecTrailingEmptyOption_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description;lang-en;
            description;lang-en;: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a trailing empty option to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-modify record requires a valid mod-spec line after the changetype line. An option is empty.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a mod spec type missing its colon throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithModSpecTypeMissingColon_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add description
            description: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a missing colon after mod-spec type to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-modify record requires a valid mod-spec line after the changetype line. Unknown mod-spec type.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with multiple mod specs but no separator between them throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithMultipleModSpecsButMissingSeparatorBetween_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: telephoneNumber
            telephoneNumber: +1 555 1234
            -
            replace: description
            description: Engineer


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a missing hyphen between two mod-specs to throw an exception.");

        // Assert.
        Assert.AreEqual(8, actual.StartLineNumber);
        Assert.AreEqual(8, actual.EndLineNumber);
        Assert.AreEqual("Line 8: A change-modify record contains an empty line in the middle of a mod-spec.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// without a trailing empty line returns the expected results.
    /// </summary>
    /// <param name="separatorTail">The text following the final mod-spec separator.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("")]
    [DataRow("\n")]
    public async Task DeserializeAsyncEnumerable_WithoutTrailingEmptyLine_ReturnsExpectedResults(string separatorTail)
    {
        // Arrange.
        var content = string.Join(
            '\n',
            "dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com",
            "changetype: modify",
            "delete: telephoneNumber",
            $"-{separatorTail}");

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(1, record.Changes);

        var c0 = Assert.IsInstanceOfType<ModSpecDeleteEntry>(record.Changes[0]);
        Assert.AreEqual("telephoneNumber", c0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(c0.Options);
        Assert.IsEmpty(c0.Attributes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a separator before a mod spec throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithSeparatorBeforeModSpec_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            -
            add: description
            description: Engineer
            -


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a hyphen before a mod-spec to throw an exception.");

        // Assert.
        Assert.AreEqual(3, actual.StartLineNumber);
        Assert.AreEqual(3, actual.EndLineNumber);
        Assert.AreEqual("Line 3: A change-modify record requires a valid mod-spec line after the changetype line. Unknown mod-spec type.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with two mod specs in each combination of kinds returns the changes in order.
    /// </summary>
    /// <param name="firstKind">The kind of the first mod spec.</param>
    /// <param name="secondKind">The kind of the second mod spec.</param>
    /// <param name="firstType">The expected type of the first change.</param>
    /// <param name="secondType">The expected type of the second change.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    [DataRow("add", "add", typeof(ModSpecAddEntry), typeof(ModSpecAddEntry))]
    [DataRow("add", "delete", typeof(ModSpecAddEntry), typeof(ModSpecDeleteEntry))]
    [DataRow("add", "replace", typeof(ModSpecAddEntry), typeof(ModSpecReplaceEntry))]
    [DataRow("delete", "add", typeof(ModSpecDeleteEntry), typeof(ModSpecAddEntry))]
    [DataRow("delete", "delete", typeof(ModSpecDeleteEntry), typeof(ModSpecDeleteEntry))]
    [DataRow("delete", "replace", typeof(ModSpecDeleteEntry), typeof(ModSpecReplaceEntry))]
    [DataRow("replace", "add", typeof(ModSpecReplaceEntry), typeof(ModSpecAddEntry))]
    [DataRow("replace", "delete", typeof(ModSpecReplaceEntry), typeof(ModSpecDeleteEntry))]
    [DataRow("replace", "replace", typeof(ModSpecReplaceEntry), typeof(ModSpecReplaceEntry))]
    public async Task DeserializeAsyncEnumerable_WithTwoModSpecs_ReturnsExpectedResults(string firstKind, string secondKind, Type firstType, Type secondType)
    {
        // Arrange.
        var content = MergeLines(
            NewLineKind.Unix,
            "dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com",
            "changetype: modify",
            $"{firstKind}: telephoneNumber",
            "telephoneNumber: +1 555 1234",
            "-",
            $"{secondKind}: mobile",
            "mobile: +1 555 8888",
            "-",
            string.Empty);

        using var reader = new StringReader(content);

        // Act.
        var actual = await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken);

        // Assert.
        Assert.HasCount(1, actual);

        var record = Assert.IsInstanceOfType<ChangeModifyRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.IsEmpty(record.Controls);
        Assert.HasCount(2, record.Changes);

        var m0 = record.Changes[0];
        Assert.IsInstanceOfType(m0, firstType);
        Assert.AreEqual("telephoneNumber", m0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0.Options);
        Assert.HasCount(1, m0.Attributes);

        var m0A0 = m0.Attributes[0];
        Assert.AreEqual("telephoneNumber", m0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A0.Options);
        Assert.AreEqual("+1 555 1234", m0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A0.IsUrl);

        var m1 = record.Changes[1];
        Assert.IsInstanceOfType(m1, secondType);
        Assert.AreEqual("mobile", m1.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m1.Options);
        Assert.HasCount(1, m1.Attributes);

        var m1A0 = m1.Attributes[0];
        Assert.AreEqual("mobile", m1A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m1A0.Options);
        Assert.AreEqual("+1 555 8888", m1A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m1A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with unexpected content after the separator throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithUnexpectedContentAfterSeparator_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            changetype: modify
            add: description
            description: Engineer
            - extra content


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected content after a hyphen to throw an exception.");

        // Assert.
        Assert.AreEqual(5, actual.StartLineNumber);
        Assert.AreEqual(5, actual.EndLineNumber);
        Assert.AreEqual("Line 5: A change-modify record contains an invalid attrval-spec. An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid).", actual.Message, StringComparer.Ordinal);
    }
}