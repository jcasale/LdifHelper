namespace LdifHelper.Tests.Constructor;

using System.Collections.Immutable;

/// <summary>
/// Represents constructor tests for the <see cref="LdifAttrvalSpec"/> class.
/// </summary>
[TestClass]
public class LdifAttrvalSpecTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an invalid
    /// attribute name throws an exception.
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
        () => new LdifAttrvalSpec(name, [], "value", false),
        "Expected an invalid attribute name to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a null
    /// attribute name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithAttributeNameButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifAttrvalSpec(null!, [], "value", false),
        "Expected a null attribute name to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a valid
    /// attribute name returns the expected results.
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
        // Arrange, Act.
        var actual = new LdifAttrvalSpec(name, [], "value", false);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual("value", text, StringComparer.Ordinal);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, IEnumerable{byte})"/> with a
    /// binary value returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValue_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdifAttrvalSpec("jpegPhoto", ["binary"], [1, 2, 3]);

        // Assert.
        Assert.AreEqual("jpegPhoto", actual.Name, StringComparer.Ordinal);
        Assert.HasCount(1, actual.Options);
        Assert.AreEqual("binary", actual.Options[0], StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetString(out var text));
        Assert.IsNull(text);
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsNotNull(bytes);
        Assert.AreSequenceEqual((byte[])[1, 2, 3], bytes);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, IEnumerable{byte})"/> with an
    /// invalid attribute name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueAndAttributeNameButInvalid_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => new LdifAttrvalSpec("c_n", [], [1, 2, 3]),
        "Expected an invalid attribute name with a binary value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, IEnumerable{byte})"/> with a null
    /// attribute name throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueAndAttributeNameButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifAttrvalSpec(null!, [], [1, 2, 3]),
        "Expected a null attribute name with a binary value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, IEnumerable{byte})"/> with options
    /// but null throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueAndOptionsButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifAttrvalSpec("jpegPhoto", null!, [1, 2, 3]),
        "Expected null options with a binary value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, IEnumerable{byte})"/> with a null
    /// binary value throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifAttrvalSpec("jpegPhoto", [], null!),
        "Expected a null binary value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, IEnumerable{byte})"/> with a
    /// default immutable array returns an empty value.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromDefaultImmutableArray_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdifAttrvalSpec("jpegPhoto", [], default(ImmutableArray<byte>));

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsNotNull(bytes);
        Assert.IsEmpty(bytes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, IEnumerable{byte})"/> with an
    /// immutable array returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromImmutableArray_ReturnsExpectedResults()
    {
        // Arrange.
        ImmutableArray<byte> source = [1, 2, 3];

        // Act.
        var actual = new LdifAttrvalSpec("jpegPhoto", [], source);

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsNotNull(bytes);
        Assert.AreSequenceEqual((byte[])[1, 2, 3], bytes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, IEnumerable{byte})"/> with a
    /// lazily evaluated sequence returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        var source = Enumerable.Range(1, 3).Select(static i => (byte)i);

        // Act.
        var actual = new LdifAttrvalSpec("jpegPhoto", [], source);

        // Assert.
        Assert.IsFalse(actual.TryGetString(out var text));
        Assert.IsNull(text);
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsNotNull(bytes);
        Assert.AreSequenceEqual((byte[])[1, 2, 3], bytes);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, IEnumerable{byte})"/> with an
    /// empty binary value returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueThatIsEmpty_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdifAttrvalSpec("jpegPhoto", [], []);

        // Assert.
        Assert.IsFalse(actual.TryGetString(out var text));
        Assert.IsNull(text);
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsNotNull(bytes);
        Assert.IsEmpty(bytes);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, IEnumerable{byte})"/> with an
    /// array that is modified afterward returns the original bytes.
    /// </summary>
    [TestMethod]
    public void Ctor_WithBinaryValueThatIsModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        byte[] source = [1, 2, 3];

        // Act.
        var actual = new LdifAttrvalSpec("jpegPhoto", [], source);
        source[0] = 9;

        // Assert.
        Assert.IsTrue(actual.TryGetBytes(out var bytes));
        Assert.IsNotNull(bytes);
        Assert.AreSequenceEqual((byte[])[1, 2, 3], bytes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an OID
    /// attribute name returns the expected results.
    /// </summary>
    /// <param name="name">The attribute name under test.</param>
    [TestMethod]
    [DataRow("1")]
    [DataRow("2.5.4.3")]
    [DataRow("0.9.2342.19200300.100.1.1")]
    public void Ctor_WithOidAttributeName_ReturnsExpectedResults(string name)
    {
        // Arrange, Act.
        var actual = new LdifAttrvalSpec(name, [], "value", false);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual("value", text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsNull(bytes);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an option
    /// that has surrounding or inner whitespace throws an exception.
    /// </summary>
    /// <param name="option">The option under test.</param>
    [TestMethod]
    [DataRow("a ")]
    [DataRow(" a")]
    [DataRow("a\tb")]
    public void Ctor_WithOptionAndWhitespace_ShouldThrow(string option) => Assert.ThrowsExactly<ArgumentException>(
        () => new LdifAttrvalSpec("description", [option], "value", false),
        "Expected an option with whitespace to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an invalid
    /// option throws an exception.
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
        () => new LdifAttrvalSpec("cn", [option], "value", false),
        "Expected an invalid option to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with options but
    /// null throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifAttrvalSpec("description", null!, "value", false),
        "Expected null options to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a default
    /// immutable array of options returns empty options.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsFromDefaultImmutableArray_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdifAttrvalSpec("description", default(ImmutableArray<string>), "value", false);

        // Assert.
        Assert.IsEmpty(actual.Options);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a lazily
    /// evaluated sequence of options returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsFromLazySequence_ReturnsExpectedResults()
    {
        // Arrange.
        var source = new[] { "lang-en", "binary" }.Select(static o => o);

        // Act.
        var actual = new LdifAttrvalSpec("description", source, "value", false);

        // Assert.
        Assert.HasCount(2, actual.Options);
        Assert.AreEqual("lang-en", actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("binary", actual.Options[1], StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with options that
    /// start with a digit or a hyphen returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionStartingWithDigitOrHyphen_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdifAttrvalSpec("cn", ["1", "-x", "1-2"], "value", false);

        // Assert.
        Assert.AreEqual("cn", actual.Name, StringComparer.Ordinal);
        Assert.HasCount(3, actual.Options);
        Assert.AreEqual("1", actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("-x", actual.Options[1], StringComparer.Ordinal);
        Assert.AreEqual("1-2", actual.Options[2], StringComparer.Ordinal);
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual("value", text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsNull(bytes);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with duplicate
    /// and mixed case options preserves them as given.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsThatAreDuplicatedAndMixedCase_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdifAttrvalSpec("description", ["Lang-EN", "lang-en", "Lang-EN"], "value", false);

        // Assert.
        Assert.HasCount(3, actual.Options);
        Assert.AreEqual("Lang-EN", actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("lang-en", actual.Options[1], StringComparer.Ordinal);
        Assert.AreEqual("Lang-EN", actual.Options[2], StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an options
    /// collection that is modified afterward returns the original options.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsThatAreModifiedAfterwards_ReturnsExpectedResults()
    {
        // Arrange.
        List<string> source = ["lang-en"];

        // Act.
        var actual = new LdifAttrvalSpec("description", source, "value", false);
        source.Add("binary");

        // Assert.
        Assert.HasCount(1, actual.Options);
        Assert.AreEqual("lang-en", actual.Options[0], StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a null
    /// option throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionThatIsNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifAttrvalSpec("cn", [null!], "value", false),
        "Expected a null option to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a null text
    /// value throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithTextValueButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new LdifAttrvalSpec("cn", [], null!, false),
        "Expected a null text value to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a text value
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
        var actual = new LdifAttrvalSpec("description", [], value, false);

        // Assert.
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with an empty or
    /// whitespace text value returns the expected results.
    /// </summary>
    /// <param name="value">The text value under test.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("  \t ")]
    public void Ctor_WithTextValueThatIsEmptyOrWhitespace_ReturnsExpectedResults(string value)
    {
        // Arrange, Act.
        var actual = new LdifAttrvalSpec("description", [], value, false);

        // Assert.
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual(value, text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsNull(bytes);
        Assert.IsFalse(actual.IsUrl);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifAttrvalSpec(string, IEnumerable{string}, string, bool)"/> with a URL value
    /// returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithUrlForm_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = new LdifAttrvalSpec("jpegPhoto", [], "file:///tmp/photo.jpg", true);

        // Assert.
        Assert.AreEqual("jpegPhoto", actual.Name, StringComparer.Ordinal);
        Assert.IsEmpty(actual.Options);
        Assert.IsTrue(actual.TryGetString(out var text));
        Assert.AreEqual("file:///tmp/photo.jpg", text, StringComparer.Ordinal);
        Assert.IsFalse(actual.TryGetBytes(out var bytes));
        Assert.IsNull(bytes);
        Assert.IsTrue(actual.IsUrl);
    }
}