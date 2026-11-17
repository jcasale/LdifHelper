namespace LdifHelper;

using System.Collections.Immutable;

/// <summary>
/// Represents constructor tests for the <see cref="AttrvalSpec"/> class.
/// </summary>
[TestClass]
public class AttrvalSpecConstructorTests
{
    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an invalid attribute name throws an exception.
    /// </summary>
    /// <param name="name">The attribute name under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("c_n")]
    [DataRow("cn.x")]
    [DataRow("cn ")]
    [DataRow("-cn")]
    [DataRow("cné")]
    [DataRow("2cn")]
    [DataRow("1..2")]
    [DataRow("1.2.")]
    [DataRow(".1.2")]
    [DataRow("1.2a")]
    public void Ctor_WithAttributeNameButInvalid_ShouldThrow(string name) => Assert.ThrowsExactly<ArgumentException>(
        () => new AttrvalSpec(name, [], "value", false),
        "Expected an invalid attribute name to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a null attribute name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeNameButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new AttrvalSpec(null!, [], "value", false),
        "Expected a null attribute name to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a valid attribute name returns the expected results.
    /// </summary>
    /// <param name="name">The attribute name under test.</param>
    [TestMethod]
    [DataRow("a")]
    [DataRow("cn")]
    [DataRow("CN")]
    [DataRow("a1")]
    [DataRow("x-y")]
    [DataRow("jpegPhoto")]
    public void Ctor_WithAttributeNameThatIsValid_ReturnsExpectedResults(string name)
    {
        // Arrange.
        const string value = "value";

        // Act.
        var actual = new AttrvalSpec(name, [], value, false);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ImmutableArray{byte})"/> with a binary value returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "jpegPhoto";
        const string option = "binary";
        ImmutableArray<byte> value = [1, 2, 3];

        // Act.
        var actual = new AttrvalSpec(name, [option], value);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Options);
        Assert.AreEqual(option, actual.Options[0], StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetString(out var text));
        Assert.IsNull(text);
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual(value, bytes.ToArray());
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ImmutableArray{byte})"/> with an invalid attribute name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueAndAttributeNameButInvalid_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new AttrvalSpec("c_n", [], [1, 2, 3]),
        "Expected an invalid attribute name with a binary value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ImmutableArray{byte})"/> with a null attribute name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueAndAttributeNameButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new AttrvalSpec(null!, [], [1, 2, 3]),
        "Expected a null attribute name with a binary value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ImmutableArray{byte})"/> with options but null throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueAndOptionsButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new AttrvalSpec("jpegPhoto", null!, [1, 2, 3]),
        "Expected null options with a binary value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ReadOnlySpan{byte})"/> with a null array returns an empty value.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueButNull_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new AttrvalSpec("jpegPhoto", [], (byte[]?)null);

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ImmutableArray{byte})"/> with a default immutable array returns an empty value.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromDefaultImmutableArray_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new AttrvalSpec("jpegPhoto", [], default);

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ImmutableArray{byte})"/> with an immutable array returns the same bytes without copying them.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromImmutableArray_ReturnsExpectedResults()
    {
        // Arrange.
        ImmutableArray<byte> source = [1, 2, 3];

        // Act.
        var actual = new AttrvalSpec("jpegPhoto", [], source);

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual(source, bytes.ToArray());
        Assert.IsTrue(bytes.Equals(source.AsMemory()));
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ImmutableArray{byte})"/> with a lazily evaluated sequence returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        ImmutableArray<byte> expected = [1, 2, 3];
        var source = expected.Select(static b => b);

        // Act.
        var actual = new AttrvalSpec("jpegPhoto", [], [.. source]);

        // Assert.
        Assert.IsFalse(actual.TryGetString(out var text));
        Assert.IsNull(text);
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual(expected, bytes.ToArray());
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ReadOnlySpan{byte})"/> with the value of another instance returns an equal instance.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromOtherInstance_ReturnsEqualInstance()
    {
        // Arrange.
        var other = new AttrvalSpec("jpegPhoto", [], [1, 2, 3]);
        Assert.IsTrue(other.TryGetBytes(out var value));

        // Act.
        var actual = new AttrvalSpec("jpegPhoto", [], value.Span);

        // Assert.
        Assert.AreEqual(other, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ReadOnlySpan{byte})"/> with a slice of an array returns only the bytes in the slice.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromSlice_ReturnsExpectedResults()
    {
        // Arrange.
        ImmutableArray<byte> expected = [1, 2, 3];
        byte[] source = [0, .. expected, 4];

        // Act.
        var actual = new AttrvalSpec("jpegPhoto", [], source.AsSpan(1, expected.Length));

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual(expected, bytes.ToArray());
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ReadOnlySpan{byte})"/> with an invalid attribute name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromSpanAndAttributeNameButInvalid_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new AttrvalSpec("c_n", [], (byte[])[1, 2, 3]),
        "Expected an invalid attribute name with a binary value from a span to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ImmutableArray{byte})"/> with an empty binary value returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueThatIsEmpty_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new AttrvalSpec("jpegPhoto", [], []);

        // Assert.
        Assert.IsFalse(actual.TryGetString(out var text));
        Assert.IsNull(text);
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, ReadOnlySpan{byte})"/> with an
    /// array that is modified afterward returns the original bytes.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueThatIsModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        ImmutableArray<byte> expected = [1, 2, 3];
        byte[] source = [.. expected];

        // Act.
        var actual = new AttrvalSpec("jpegPhoto", [], source);
        source[0] = 9;

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.AreSequenceEqual(expected, bytes.ToArray());
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an OID attribute name returns the expected results.
    /// </summary>
    /// <param name="name">The attribute name under test.</param>
    [TestMethod]
    [DataRow("1")]
    [DataRow("2.5.4.3")]
    [DataRow("0.9.2342.19200300.100.1.1")]
    public void Ctor_WithOidAttributeName_ReturnsExpectedResults(string name)
    {
        // Arrange.
        const string value = "value";

        // Act.
        var actual = new AttrvalSpec(name, [], value, false);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an option
    /// that has surrounding or inner whitespace throws an exception.
    /// </summary>
    /// <param name="option">The option under test.</param>
    [TestMethod]
    [DataRow("a ")]
    [DataRow(" a")]
    [DataRow("a\tb")]
    public void Ctor_WithOptionAndWhitespace_ShouldThrow(string option) => Assert.ThrowsExactly<ArgumentException>(
        () => new AttrvalSpec("description", [option], "value", false),
        "Expected an option with whitespace to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an invalid option throws an exception.
    /// </summary>
    /// <param name="option">The option under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("a_b")]
    [DataRow("a b")]
    [DataRow("a.b")]
    [DataRow("a;b")]
    [DataRow("a:b")]
    [DataRow("lang-é")]
    [DataRow("é")]
    [DataRow("a\u00A0b")]
    public void Ctor_WithOptionButInvalid_ShouldThrow(string option) => Assert.ThrowsExactly<ArgumentException>(
        () => new AttrvalSpec("cn", [option], "value", false),
        "Expected an invalid option to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with options but null throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new AttrvalSpec("description", null!, "value", false),
        "Expected null options to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a default immutable array of options returns empty options.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsFromDefaultImmutableArray_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new AttrvalSpec("description", default(ImmutableArray<string>), "value", false);

        // Assert.
        Assert.IsEmpty(actual.Options);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a lazily evaluated sequence of options returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        const string option0 = "lang-en";
        const string option1 = "binary";
        var source = new[] { option0, option1 }.Select(static o => o);

        // Act.
        var actual = new AttrvalSpec("description", source, "value", false);

        // Assert.
        Assert.HasCount(2, actual.Options);
        Assert.AreEqual(option0, actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual(option1, actual.Options[1], StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with options that
    /// start with a digit or a hyphen returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionStartingWithDigitOrHyphen_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "cn";
        const string option0 = "1";
        const string option1 = "-x";
        const string option2 = "1-2";
        const string value = "value";

        // Act.
        var actual = new AttrvalSpec(name, [option0, option1, option2], value, false);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.HasCount(3, actual.Options);
        Assert.AreEqual(option0, actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual(option1, actual.Options[1], StringComparer.Ordinal);
        Assert.AreEqual(option2, actual.Options[2], StringComparer.Ordinal);
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with duplicate and mixed case options preserves them as given.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsThatAreDuplicatedAndMixedCase_ReturnsExpectedResults()
    {
        // Arrange.
        const string option0 = "Lang-EN";
        const string option1 = "lang-en";

        // Act.
        var actual = new AttrvalSpec("description", [option0, option1, option0], "value", false);

        // Assert.
        Assert.HasCount(3, actual.Options);
        Assert.AreEqual(option0, actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual(option1, actual.Options[1], StringComparer.Ordinal);
        Assert.AreEqual(option0, actual.Options[2], StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an options
    /// collection that is modified afterward returns the original options.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsThatAreModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        const string option = "lang-en";
        List<string> source = [option];

        // Act.
        var actual = new AttrvalSpec("description", source, "value", false);
        source.Add("binary");

        // Assert.
        Assert.HasCount(1, actual.Options);
        Assert.AreEqual(option, actual.Options[0], StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a null option throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionThatIsNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new AttrvalSpec("cn", [null!], "value", false),
        "Expected a null option to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a null text value throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithTextValueButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new AttrvalSpec("cn", [], null!, false),
        "Expected a null text value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a text value
    /// that contains a newline or non-ASCII characters keeps it unchanged.
    /// </summary>
    /// <param name="value">The text value under test.</param>
    [TestMethod]
    [DataRow("line1\nline2")]
    [DataRow("café")]
    [DataRow("日本語")]
    public void Ctor_WithTextValueThatContainsNewlineOrNonAscii_ReturnsExpectedResults(string value)
    {
        // Arrange, Act.
        var actual = new AttrvalSpec("description", [], value, false);

        // Assert.
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an empty or whitespace text value returns the expected results.
    /// </summary>
    /// <param name="value">The text value under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("  \t ")]
    public void Ctor_WithTextValueThatIsEmptyOrWhitespace_ReturnsExpectedResults(string value)
    {
        // Arrange, Act.
        var actual = new AttrvalSpec("description", [], value, false);

        // Assert.
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="AttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a URL value returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithUrlForm_ReturnsExpectedResults()
    {
        // Arrange.
        const string name = "jpegPhoto";
        const string value = "file:///tmp/photo.jpg";

        // Act.
        var actual = new AttrvalSpec(name, [], value, true);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsTrue(bytes.IsEmpty);
        Assert.IsTrue(actual.IsUrl);
    }
}