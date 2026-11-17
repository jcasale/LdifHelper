namespace LdifHelper.Tests.Comparer;

/// <summary>
/// Represents comparer tests for the <see cref="StringMultisetComparer"/> class.
/// </summary>
[TestClass]
public sealed class StringMultisetComparerTests
{
    /// <summary>
    /// Verifies that calling <see cref="StringMultisetComparer(StringComparison)"/> with an unsupported comparison
    /// throws an exception.
    /// </summary>
    /// <param name="comparison">The unsupported comparison.</param>
    [TestMethod]
    [DataRow(StringComparison.CurrentCulture)]
    [DataRow(StringComparison.CurrentCultureIgnoreCase)]
    [DataRow(StringComparison.InvariantCulture)]
    [DataRow(StringComparison.InvariantCultureIgnoreCase)]
    public void Ctor_WithUnsupportedComparison_ShouldThrow(StringComparison comparison) => Assert.ThrowsExactly<ArgumentOutOfRangeException>(
        () => new StringMultisetComparer(comparison),
        "Expected a culture-sensitive comparison to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="StringMultisetComparer.Equals(IEnumerable{string}?, IEnumerable{string}?)"/>
    /// delegates basic scenarios to the underlying comparer in each supported comparison mode.
    /// </summary>
    /// <param name="comparison">The comparison used by the comparer.</param>
    /// <param name="first">The first collection.</param>
    /// <param name="second">The second collection.</param>
    /// <param name="expected">The expected result.</param>
    [TestMethod]
    [DataRow(StringComparison.Ordinal, null, null, true)]
    [DataRow(StringComparison.Ordinal, null, new string[0], false)]
    [DataRow(StringComparison.Ordinal, new string[0], null, false)]
    [DataRow(StringComparison.Ordinal, new string[0], new string[0], true)]
    [DataRow(StringComparison.Ordinal, new[] { "a" }, new string[0], false)]
    [DataRow(StringComparison.Ordinal, new[] { "a", "b" }, new[] { "a" }, false)]
    [DataRow(StringComparison.Ordinal, new[] { "a", "a", "b" }, new[] { "a", "b", "b" }, false)]
    [DataRow(StringComparison.Ordinal, new[] { "a", "b", "a" }, new[] { "a", "a", "b" }, true)]
    [DataRow(StringComparison.OrdinalIgnoreCase, null, null, true)]
    [DataRow(StringComparison.OrdinalIgnoreCase, null, new string[0], false)]
    [DataRow(StringComparison.OrdinalIgnoreCase, new string[0], null, false)]
    [DataRow(StringComparison.OrdinalIgnoreCase, new string[0], new string[0], true)]
    [DataRow(StringComparison.OrdinalIgnoreCase, new[] { "a" }, new string[0], false)]
    [DataRow(StringComparison.OrdinalIgnoreCase, new[] { "a", "b" }, new[] { "A" }, false)]
    [DataRow(StringComparison.OrdinalIgnoreCase, new[] { "a", "a", "b" }, new[] { "A", "B", "B" }, false)]
    [DataRow(StringComparison.OrdinalIgnoreCase, new[] { "a", "b", "A" }, new[] { "A", "a", "B" }, true)]
    public void Equals_WithBasicScenarios_DelegatesToUnderlyingComparer(StringComparison comparison, string[]? first, string[]? second, bool expected)
    {
        // Arrange.
        var comparer = new StringMultisetComparer(comparison);

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.AreEqual(expected, actual);
        Assert.AreEqual(expected, comparer.Equals(second, first));
    }

    /// <summary>
    /// Verifies that calling <see cref="StringMultisetComparer.Equals(IEnumerable{string}?, IEnumerable{string}?)"/>
    /// with collections that differ by case returns the expected results.
    /// </summary>
    /// <param name="comparison">The comparison used by the comparer.</param>
    /// <param name="first">The first collection.</param>
    /// <param name="second">The second collection.</param>
    /// <param name="expected">The expected result.</param>
    [TestMethod]
    [DataRow(StringComparison.Ordinal, new[] { "lang-en", "binary" }, new[] { "LANG-EN", "binary" }, false)]
    [DataRow(StringComparison.Ordinal, new[] { "a", "A", "b" }, new[] { "A", "b", "a" }, true)]
    [DataRow(StringComparison.Ordinal, new[] { "a", "A" }, new[] { "a", "a" }, false)]
    [DataRow(StringComparison.OrdinalIgnoreCase, new[] { "lang-en", "binary" }, new[] { "LANG-EN", "binary" }, true)]
    [DataRow(StringComparison.OrdinalIgnoreCase, new[] { "a", "A", "b" }, new[] { "A", "b", "a" }, true)]
    [DataRow(StringComparison.OrdinalIgnoreCase, new[] { "a", "A" }, new[] { "a", "a" }, true)]
    public void Equals_WithDifferentCase_ReturnsExpectedResults(StringComparison comparison, string[] first, string[] second, bool expected)
    {
        // Arrange.
        var comparer = new StringMultisetComparer(comparison);

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="StringMultisetComparer.Equals(IEnumerable{string}?, IEnumerable{string}?)"/>
    /// with collections in a different order returns <see langword="true"/>.
    /// </summary>
    /// <param name="comparison">The comparison used by the comparer.</param>
    [TestMethod]
    [DataRow(StringComparison.Ordinal)]
    [DataRow(StringComparison.OrdinalIgnoreCase)]
    public void Equals_WithDifferentOrder_ReturnsTrue(StringComparison comparison)
    {
        // Arrange.
        var comparer = new StringMultisetComparer(comparison);
        string[] first = ["a", "b", "a"];
        string[] second = ["b", "a", "a"];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="StringMultisetComparer.Equals(IEnumerable{string}?, IEnumerable{string}?)"/>
    /// with a hash set and an array of the same items returns <see langword="true"/>.
    /// </summary>
    /// <param name="comparison">The comparison used by the comparer.</param>
    [TestMethod]
    [DataRow(StringComparison.Ordinal)]
    [DataRow(StringComparison.OrdinalIgnoreCase)]
    public void Equals_WithHashSetAndArrayOfSameItems_ReturnsTrue(StringComparison comparison)
    {
        // Arrange.
        var comparer = new StringMultisetComparer(comparison);
        var first = new HashSet<string>(StringComparer.Ordinal) { "a", "b" };
        string[] second = ["b", "a"];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="StringMultisetComparer.Equals(IEnumerable{string}?, IEnumerable{string}?)"/>
    /// with lazily evaluated sequences enumerates each sequence once.
    /// </summary>
    /// <param name="comparison">The comparison used by the comparer.</param>
    [TestMethod]
    [DataRow(StringComparison.Ordinal)]
    [DataRow(StringComparison.OrdinalIgnoreCase)]
    public void Equals_WithLazySequences_EnumeratesEachSequenceOnce(StringComparison comparison)
    {
        // Arrange.
        var comparer = new StringMultisetComparer(comparison);
        var firstEnumerations = 0;
        var secondEnumerations = 0;

        IEnumerable<string> First()
        {
            firstEnumerations++;

            yield return "a";
            yield return "b";
        }

        IEnumerable<string> Second()
        {
            secondEnumerations++;

            yield return "b";
            yield return "a";
        }

        // Act.
        var actual = comparer.Equals(First(), Second());

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(1, firstEnumerations);
        Assert.AreEqual(1, secondEnumerations);
    }

    /// <summary>
    /// Verifies that calling <see cref="StringMultisetComparer.Equals(IEnumerable{string}?, IEnumerable{string}?)"/>
    /// with non-ASCII characters that differ by case returns the expected results.
    /// </summary>
    /// <param name="comparison">The comparison used by the comparer.</param>
    /// <param name="expected">The expected result.</param>
    [TestMethod]
    [DataRow(StringComparison.Ordinal, false)]
    [DataRow(StringComparison.OrdinalIgnoreCase, true)]
    public void Equals_WithNonAsciiAndDifferentCase_ReturnsExpectedResults(StringComparison comparison, bool expected)
    {
        // Arrange.
        var comparer = new StringMultisetComparer(comparison);
        string[] first = ["café"];
        string[] second = ["CAFÉ"];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="StringMultisetComparer.Equals(IEnumerable{string}?, IEnumerable{string}?)"/>
    /// with a null item and an empty string returns <see langword="false"/>.
    /// </summary>
    /// <param name="comparison">The comparison used by the comparer.</param>
    [TestMethod]
    [DataRow(StringComparison.Ordinal)]
    [DataRow(StringComparison.OrdinalIgnoreCase)]
    public void Equals_WithNullElementAndEmptyString_ReturnsFalse(StringComparison comparison)
    {
        // Arrange.
        var comparer = new StringMultisetComparer(comparison);
        string[] first = [null!];
        string[] second = [string.Empty];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="StringMultisetComparer.GetHashCode(IEnumerable{string})"/> with an ordinal
    /// ignore case comparer and collections that are equal ignoring case and order returns the same hash code.
    /// </summary>
    /// <param name="first">The first collection.</param>
    /// <param name="second">The second collection.</param>
    [TestMethod]
    [DataRow(new[] { "lang-en", "binary" }, new[] { "BINARY", "Lang-EN" })]
    [DataRow(new[] { "a", "A", "b" }, new[] { "B", "a", "A" })]
    public void GetHashCode_WithDifferentCaseAndOrdinalIgnoreCase_ReturnsSameHashCode(string[] first, string[] second)
    {
        // Arrange.
        var comparer = new StringMultisetComparer(StringComparison.OrdinalIgnoreCase);

        // Act.
        var actual = comparer.GetHashCode(first);

        // Assert.
        var expected = comparer.GetHashCode(second);
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="StringMultisetComparer.GetHashCode(IEnumerable{string})"/> with collections in
    /// a different order returns the same hash code.
    /// </summary>
    /// <param name="comparison">The comparison used by the comparer.</param>
    [TestMethod]
    [DataRow(StringComparison.Ordinal)]
    [DataRow(StringComparison.OrdinalIgnoreCase)]
    public void GetHashCode_WithDifferentOrder_ReturnsSameHashCode(StringComparison comparison)
    {
        // Arrange.
        var comparer = new StringMultisetComparer(comparison);
        string[] first = ["a", "b", "a"];
        string[] second = ["a", "a", "b"];

        // Act.
        var actual = comparer.GetHashCode(first);

        // Assert.
        var expected = comparer.GetHashCode(second);
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that using the comparer as a dictionary key comparer finds an entry for an equivalent collection.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithEquivalentCollectionAsDictionaryKey_FindsEntry()
    {
        // Arrange.
        var dictionary = new Dictionary<IEnumerable<string>, int>(StringMultisetComparer.OrdinalIgnoreCase)
        {
            [["a", "B"]] = 42
        };

        // Act.
        var actual = dictionary.TryGetValue(["b", "A"], out var value);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(42, value);
    }

    /// <summary>
    /// Verifies that calling <see cref="StringMultisetComparer.GetHashCode(IEnumerable{string})"/> with a null
    /// collection throws an exception.
    /// </summary>
    /// <param name="comparison">The comparison used by the comparer.</param>
    [TestMethod]
    [DataRow(StringComparison.Ordinal)]
    [DataRow(StringComparison.OrdinalIgnoreCase)]
    public void GetHashCode_WithNull_ShouldThrow(StringComparison comparison) => Assert.ThrowsExactly<ArgumentNullException>(
        () => new StringMultisetComparer(comparison).GetHashCode(null!),
        "Expected a null collection to throw an exception.");

    /// <summary>
    /// Verifies that reading <see cref="StringMultisetComparer.Ordinal"/> multiple times returns the same instance.
    /// </summary>
    [TestMethod]
    public void Ordinal_CalledMultipleTimes_ReturnsSameInstance()
    {
        // Arrange.
        var first = StringMultisetComparer.Ordinal;

        // Act.
        var actual = StringMultisetComparer.Ordinal;

        // Assert.
        Assert.AreSame(first, actual);
    }

    /// <summary>
    /// Verifies that reading <see cref="StringMultisetComparer.Ordinal"/> and <see cref="StringMultisetComparer.OrdinalIgnoreCase"/>
    /// returns different instances.
    /// </summary>
    [TestMethod]
    public void Ordinal_ComparedWithOrdinalIgnoreCase_ReturnsDifferentInstances()
    {
        // Arrange.
        var first = StringMultisetComparer.Ordinal;

        // Act.
        var actual = StringMultisetComparer.OrdinalIgnoreCase;

        // Assert.
        Assert.AreNotSame(first, actual);
    }

    /// <summary>
    /// Verifies that the <see cref="StringMultisetComparer.Ordinal"/> instance treats collections that differ only
    /// by case as not equal.
    /// </summary>
    [TestMethod]
    public void Ordinal_WithDifferentCase_ReturnsFalse()
    {
        // Arrange.
        string[] first = ["lang-en", "binary"];
        string[] second = ["LANG-EN", "binary"];

        // Act.
        var actual = StringMultisetComparer.Ordinal.Equals(first, second);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that reading <see cref="StringMultisetComparer.OrdinalIgnoreCase"/> multiple times returns the same instance.
    /// </summary>
    [TestMethod]
    public void OrdinalIgnoreCase_CalledMultipleTimes_ReturnsSameInstance()
    {
        // Arrange.
        var first = StringMultisetComparer.OrdinalIgnoreCase;

        // Act.
        var actual = StringMultisetComparer.OrdinalIgnoreCase;

        // Assert.
        Assert.AreSame(first, actual);
    }

    /// <summary>
    /// Verifies that the <see cref="StringMultisetComparer.OrdinalIgnoreCase"/> instance treats collections that differ
    /// only by case as equal.
    /// </summary>
    [TestMethod]
    public void OrdinalIgnoreCase_WithDifferentCase_ReturnsTrue()
    {
        // Arrange.
        string[] first = ["lang-en", "binary"];
        string[] second = ["LANG-EN", "binary"];

        // Act.
        var actual = StringMultisetComparer.OrdinalIgnoreCase.Equals(first, second);

        // Assert.
        Assert.IsTrue(actual);
    }
}