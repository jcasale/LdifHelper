namespace LdifHelper;

using System.Collections.Immutable;

/// <summary>
/// Represents constructor tests for the <see cref="LdapControl"/> class.
/// </summary>
[TestClass]
public class LdapControlConstructorTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ImmutableArray{byte})"/> with a binary value returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string oid = "1.2.3.4";
        ImmutableArray<byte> value = [1, 2, 3];

        // Act.
        var actual = new LdapControl(oid, true, value);

        // Assert.
        Assert.AreEqual(oid, actual.Oid, StringComparer.Ordinal);
        Assert.IsTrue(actual.IsCritical);
        Assert.IsFalse(actual.TryGetString(out var text));
        Assert.IsNull(text);
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual(value, bytes.ToArray());
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ImmutableArray{byte})"/> with a non-critical control returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueAndIsCriticalFalse_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdapControl("1.2.3.4", false, [1, 2, 3]);

        // Assert.
        Assert.IsNotNull(actual.IsCritical);
        Assert.IsFalse(actual.IsCritical.Value);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ImmutableArray{byte})"/> with an invalid OID throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueAndOidButInvalid_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new LdapControl("abc", null, [1, 2, 3]),
        "Expected an invalid OID with a binary value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ImmutableArray{byte})"/> with a null OID throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueAndOidButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdapControl(null!, null, [1, 2, 3]),
        "Expected a null OID with a binary value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ReadOnlySpan{byte})"/> with a null array returns an empty value.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueButNull_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdapControl("1.2.3.4", null, (byte[]?)null);

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ImmutableArray{byte})"/> with a default immutable array returns an empty value.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromDefaultImmutableArray_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdapControl("1.2.3.4", null, default);

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ImmutableArray{byte})"/> with an immutable array returns the same bytes without copying them.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromImmutableArray_ReturnsExpectedResults()
    {
        // Arrange.
        ImmutableArray<byte> source = [1, 2, 3];

        // Act.
        var actual = new LdapControl("1.2.3.4", null, source);

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual(source, bytes.ToArray());
        Assert.IsTrue(bytes.Equals(source.AsMemory()));
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ImmutableArray{byte})"/> with a lazily evaluated sequence returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        ImmutableArray<byte> expected = [1, 2, 3];
        var source = expected.Select(static b => b);

        // Act.
        var actual = new LdapControl("1.2.3.4", null, [.. source]);

        // Assert.
        Assert.IsFalse(actual.TryGetString(out var text));
        Assert.IsNull(text);
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual(expected, bytes.ToArray());
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ReadOnlySpan{byte})"/> with the value of another instance returns an equal instance.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromOtherInstance_ReturnsEqualInstance()
    {
        // Arrange.
        var other = new LdapControl("1.2.3.4", null, [1, 2, 3]);
        Assert.IsTrue(other.TryGetBytes(out var value));

        // Act.
        var actual = new LdapControl("1.2.3.4", null, value.Span);

        // Assert.
        Assert.AreEqual(other, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ReadOnlySpan{byte})"/> with a slice of an array returns only the bytes in the slice.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromSlice_ReturnsExpectedResults()
    {
        // Arrange.
        ImmutableArray<byte> expected = [1, 2, 3];
        byte[] source = [0, .. expected, 4];

        // Act.
        var actual = new LdapControl("1.2.3.4", null, source.AsSpan(1, expected.Length));

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual(expected, bytes.ToArray());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ReadOnlySpan{byte})"/> with an invalid OID throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromSpanAndOidButInvalid_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new LdapControl("abc", null, (byte[])[1, 2, 3]),
        "Expected an invalid OID with a binary value from a span to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ImmutableArray{byte})"/> with an empty binary value returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueThatIsEmpty_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdapControl("1.2.3.4", null, []);

        // Assert.
        Assert.IsFalse(actual.TryGetString(out var text));
        Assert.IsNull(text);
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, ReadOnlySpan{byte})"/> with an array that is modified afterward returns the original bytes.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueThatIsModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        ImmutableArray<byte> expected = [1, 2, 3];
        byte[] source = [.. expected];

        // Act.
        var actual = new LdapControl("1.2.3.4", null, source);
        source[0] = 9;

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual(expected, bytes.ToArray());
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?)"/> with a non-critical control returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithIsCriticalAndFalse_ReturnsExpectedResults()
    {
        // Arrange.
        const string oid = "1.2.3.4";

        // Act.
        var actual = new LdapControl(oid, false);

        // Assert.
        Assert.AreEqual(oid, actual.Oid, StringComparer.Ordinal);
        Assert.IsNotNull(actual.IsCritical);
        Assert.IsFalse(actual.IsCritical.Value);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?)"/> with an OID that is an edge case but invalid throws an exception.
    /// </summary>
    /// <param name="oid">The OID under test.</param>
    [TestMethod]
    [DataRow("1.2 ")]
    [DataRow(" 1.2")]
    [DataRow("-1.2")]
    [DataRow("١.2")]
    public void Ctor_WithOidAndEdgeCaseButInvalid_ShouldThrow(string oid) => Assert.ThrowsExactly<ArgumentException>(
        () => new LdapControl(oid, null),
        "Expected an invalid edge case OID to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?)"/> with an OID that is an edge case but valid returns the expected results.
    /// </summary>
    /// <param name="oid">The OID under test.</param>
    [TestMethod]
    [DataRow("0")]
    [DataRow("01.2")]
    [DataRow("0.0.0")]
    public void Ctor_WithOidAndEdgeCaseThatIsValid_ReturnsExpectedResults(string oid)
    {
        // Arrange, Act.
        var actual = new LdapControl(oid, null);

        // Assert.
        Assert.AreEqual(oid, actual.Oid, StringComparer.Ordinal);
        Assert.IsNull(actual.IsCritical);
        Assert.IsFalse(actual.TryGetString(out var text));
        Assert.IsNull(text);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?)"/> with an invalid OID throws an exception.
    /// </summary>
    /// <param name="oid">The OID under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("abc")]
    [DataRow("1.2a")]
    [DataRow("1..2")]
    [DataRow("1.2.")]
    [DataRow(".1.2")]
    [DataRow("1.2 3")]
    [DataRow("1.2;3")]
    [DataRow("1.2:3")]
    public void Ctor_WithOidButInvalid_ShouldThrow(string oid) => Assert.ThrowsExactly<ArgumentException>(
        () => new LdapControl(oid, null),
        "Expected an invalid OID to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?)"/> with a null OID throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOidButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdapControl(null!, null),
        "Expected a null OID to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, string, bool)"/> with an invalid OID throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOidThatIsInvalidAndTextValue_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new LdapControl("abc", null, "value", false),
        "Expected an invalid OID with a text value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?)"/> with valid OIDs returns the expected results.
    /// </summary>
    /// <param name="oid">The OID under test.</param>
    [TestMethod]
    [DataRow("1")]
    [DataRow("1.2")]
    [DataRow("1.2.840.113556.1.4.319")]
    public void Ctor_WithOidThatIsValid_ReturnsExpectedResults(string oid)
    {
        // Arrange, Act.
        var actual = new LdapControl(oid, null);

        // Assert.
        Assert.AreEqual(oid, actual.Oid, StringComparer.Ordinal);
        Assert.IsNull(actual.IsCritical);
        Assert.IsFalse(actual.TryGetString(out var text));
        Assert.IsNull(text);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, string, bool)"/> with a text value returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithTextValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string oid = "1.2.3.4";
        const string value = "value";

        // Act.
        var actual = new LdapControl(oid, true, value, false);

        // Assert.
        Assert.AreEqual(oid, actual.Oid, StringComparer.Ordinal);
        Assert.IsTrue(actual.IsCritical);
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, string, bool)"/> with a null OID throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithTextValueAndOidButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdapControl(null!, null, "value", false),
        "Expected a null OID with a text value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, string, bool)"/> with a null text value throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithTextValueButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdapControl("1.2.3.4", true, null!, false),
        "Expected a null text value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, string, bool)"/> with a text value that contains control characters keeps it unchanged.
    /// </summary>
    [TestMethod]
    public void Ctor_WithTextValueThatContainsControlCharacters_ReturnsExpectedResults()
    {
        // Arrange.
        const string value = "line1\r\nline2\t\u0001";

        // Act.
        var actual = new LdapControl("1.2.3.4", true, value, false);

        // Assert.
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, string, bool)"/> with an empty or whitespace text value returns the expected results.
    /// </summary>
    /// <param name="value">The text value under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("  \t ")]
    public void Ctor_WithTextValueThatIsEmptyOrWhitespace_ReturnsExpectedResults(string value)
    {
        // Arrange, Act.
        var actual = new LdapControl("1.2.3.4", false, value, false);

        // Assert.
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, string, bool)"/> with a URL value returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithUrlForm_ReturnsExpectedResults()
    {
        // Arrange.
        const string oid = "1.2.3.4";
        const string value = "file:///tmp/value";

        // Act.
        var actual = new LdapControl(oid, null, value, true);

        // Assert.
        Assert.AreEqual(oid, actual.Oid, StringComparer.Ordinal);
        Assert.IsNull(actual.IsCritical);
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsTrue(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdapControl(string, bool?, string, bool)"/> with the URL flag set and a value that is not a URL keeps it unchanged.
    /// </summary>
    /// <param name="value">The text value under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow("not a url")]
    public void Ctor_WithUrlFormButNotUrl_ReturnsExpectedResults(string value)
    {
        // Arrange.
        const string oid = "1.2.3.4";

        // Act.
        var actual = new LdapControl(oid, null, value, true);

        // Assert.
        Assert.AreEqual(oid, actual.Oid, StringComparer.Ordinal);
        Assert.IsNull(actual.IsCritical);
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsTrue(actual.IsUrl);
    }
}