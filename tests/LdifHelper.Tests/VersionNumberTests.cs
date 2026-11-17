namespace LdifHelper;

using Common.Utilities;

/// <summary>
/// Represents tests for validating the version number logic in an LDIF file.
/// </summary>
[TestClass]
public class VersionNumberTests
{
    /// <summary>
    /// Gets the unit test context.
    /// </summary>
    public required TestContext TestContext { get; init; }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a duplicate version number and an attrval record throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithDuplicateVersionNumberAndAttrvalRecord_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 1
            version: 1
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected a duplicate version-number line to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: Invalid dn-spec. The line must start with \"dn:\".", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an empty line and a version number throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithEmptyLineAndVersionNumber_ShouldThrow()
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
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an empty line before the version-number line to throw an exception.");

        // Assert.
        Assert.AreEqual(2, actual.StartLineNumber);
        Assert.AreEqual(2, actual.EndLineNumber);
        Assert.AreEqual("Line 2: Invalid dn-spec. The line must start with \"dn:\".", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an empty version number and an attrval record throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithEmptyVersionNumberAndAttrvalRecord_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version:
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an empty version number to throw an exception.");

        // Assert.
        Assert.AreEqual(1, actual.StartLineNumber);
        Assert.AreEqual(1, actual.EndLineNumber);
        Assert.AreEqual("Line 1: Invalid version-number. The value is empty.", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with an invalid version number and an attrval record throws an exception.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithInvalidVersionNumberAndAttrvalRecord_ShouldThrow()
    {
        // Arrange.
        const string content =
            """
            version: 0
            dn: cn=Jane Doe,ou=Sales,dc=domain,dc=com
            objectClass: top
            objectClass: person
            objectClass: organizationalPerson


            """;

        using var reader = new StringReader(content);

        // Act.
        var actual = await Assert.ThrowsExactlyAsync<LdifSyntaxException>(
            async () => await LdifSerializer.DeserializeAsyncEnumerable(reader, TestContext.CancellationToken).ToListAsync(TestContext.CancellationToken),
            "Expected an invalid version number to throw an exception.");

        // Assert.
        Assert.AreEqual(1, actual.StartLineNumber);
        Assert.AreEqual(1, actual.EndLineNumber);
        Assert.AreEqual("Line 1: The version-number value must be \"1\".", actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// without a version number and with an attrval record returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithoutVersionNumberAndAttrvalRecord_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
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

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, record.Attributes);

        var attr0 = record.Attributes[0];
        Assert.AreEqual("objectClass", attr0.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", attr0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(attr0.Options);
        Assert.IsFalse(attr0.IsUrl);

        var attr1 = record.Attributes[1];
        Assert.AreEqual("objectClass", attr1.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", attr1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(attr1.Options);
        Assert.IsFalse(attr1.IsUrl);

        var attr2 = record.Attributes[2];
        Assert.AreEqual("objectClass", attr2.Name, StringComparer.Ordinal);
        Assert.AreEqual("organizationalPerson", attr2.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(attr2.Options);
        Assert.IsFalse(attr2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a version number and an attrval record returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithVersionNumberAndAttrvalRecord_ReturnsExpectedResults()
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

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, record.Attributes);

        var attr0 = record.Attributes[0];
        Assert.AreEqual("objectClass", attr0.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", attr0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(attr0.Options);
        Assert.IsFalse(attr0.IsUrl);

        var attr1 = record.Attributes[1];
        Assert.AreEqual("objectClass", attr1.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", attr1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(attr1.Options);
        Assert.IsFalse(attr1.IsUrl);

        var attr2 = record.Attributes[2];
        Assert.AreEqual("objectClass", attr2.Name, StringComparer.Ordinal);
        Assert.AreEqual("organizationalPerson", attr2.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(attr2.Options);
        Assert.IsFalse(attr2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a version number, empty lines and an attrval record returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithVersionNumberAndEmptyLinesAndAttrvalRecord_ReturnsExpectedResults()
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

        var record = Assert.IsInstanceOfType<AttrvalRecord>(actual[0]);
        Assert.AreEqual("cn=Jane Doe,ou=Sales,dc=domain,dc=com", record.DistinguishedName, StringComparer.Ordinal);
        Assert.HasCount(3, record.Attributes);

        var attr0 = record.Attributes[0];
        Assert.AreEqual("objectClass", attr0.Name, StringComparer.Ordinal);
        Assert.AreEqual("top", attr0.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(attr0.Options);
        Assert.IsFalse(attr0.IsUrl);

        var attr1 = record.Attributes[1];
        Assert.AreEqual("objectClass", attr1.Name, StringComparer.Ordinal);
        Assert.AreEqual("person", attr1.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(attr1.Options);
        Assert.IsFalse(attr1.IsUrl);

        var attr2 = record.Attributes[2];
        Assert.AreEqual("objectClass", attr2.Name, StringComparer.Ordinal);
        Assert.AreEqual("organizationalPerson", attr2.GetString(), StringComparer.Ordinal);
        Assert.IsEmpty(attr2.Options);
        Assert.IsFalse(attr2.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a version number, empty lines and a mod spec add returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithVersionNumberAndEmptyLinesAndModSpecAdd_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1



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

        var m0A0 = m0.Attributes[0];
        Assert.AreEqual("telephoneNumber", m0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A0.Options);
        Assert.AreEqual("+1 555 1234", m0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A0.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSerializer.DeserializeAsyncEnumerable(TextReader, CancellationToken)"/>
    /// with a version number and a mod spec add returns the expected results.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [TestMethod]
    public async Task DeserializeAsyncEnumerable_WithVersionNumberAndModSpecAdd_ReturnsExpectedResults()
    {
        // Arrange.
        const string content =
            """
            version: 1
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

        var m0A0 = m0.Attributes[0];
        Assert.AreEqual("telephoneNumber", m0A0.Name, StringComparer.Ordinal);
        Assert.IsEmpty(m0A0.Options);
        Assert.AreEqual("+1 555 1234", m0A0.GetString(), StringComparer.Ordinal);
        Assert.IsFalse(m0A0.IsUrl);
    }
}