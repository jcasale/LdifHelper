namespace LdifHelper.Tests.Comparer;

/// <summary>
/// Represents comparer tests for the <see cref="MultisetComparer{T}"/> class.
/// </summary>
[TestClass]
public sealed class MultisetComparerTests
{
    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}(IEqualityComparer{T})"/> with a null element comparer
    /// throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithElementComparerButNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new MultisetComparer<string>(null!),
        "Expected a null element comparer to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with two null
    /// collections returns <see langword="true"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithBothNull_ReturnsTrue()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);

        // Act.
        var actual = comparer.Equals(null, null);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with collections
    /// of different counts returns <see langword="false"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithCollectionsOfDifferentCount_ReturnsFalse()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] first = ["a", "b"];
        string[] second = ["a", "b", "c"];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with different
    /// duplicate counts returns <see langword="false"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithDifferentDuplicateCounts_ReturnsFalse()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] first = ["a", "a", "b"];
        string[] second = ["a", "b", "b"];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with the same
    /// items in a different order returns <see langword="true"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithDifferentOrder_ReturnsTrue()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] first = ["a", "b", "a"];
        string[] second = ["b", "a", "a"];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with an empty and
    /// a non-empty collection returns <see langword="false"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithEmptyAndNonEmptyCollection_ReturnsFalse()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] first = [];
        string[] second = ["a"];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with empty
    /// collections returns <see langword="true"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithEmptyCollections_ReturnsTrue()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] first = [];
        List<string> second = [];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with a null first
    /// collection returns <see langword="false"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithFirstNull_ReturnsFalse()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] second = [];

        // Act.
        var actual = comparer.Equals(null, second);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with an ordinal
    /// ignore case element comparer applies that comparer to the items.
    /// </summary>
    /// <param name="first">The first collection.</param>
    /// <param name="second">The second collection.</param>
    /// <param name="expected">The expected result.</param>
    [TestMethod]
    [DataRow(new[] { "lang-en", "binary" }, new[] { "BINARY", "Lang-EN" }, true)]
    [DataRow(new[] { "a", "A", "b" }, new[] { "B", "a", "A" }, true)]
    [DataRow(new[] { "a", "A" }, new[] { "a", "b" }, false)]
    public void Equals_WithIgnoreCaseElementComparer_ReturnsExpectedResults(string[] first, string[] second, bool expected)
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.OrdinalIgnoreCase);

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with lazily
    /// evaluated sequences in a different order returns <see langword="true"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithLazySequencesInDifferentOrder_ReturnsTrue()
    {
        // Arrange.
        var comparer = new MultisetComparer<int>(EqualityComparer<int>.Default);
        var first = Enumerable.Range(0, 3).Select(static i => i);
        var second = Enumerable.Range(0, 3).Reverse().Select(static i => i);

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with lazily
    /// evaluated sequences of different counts returns <see langword="false"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithLazySequencesOfDifferentCount_ReturnsFalse()
    {
        // Arrange.
        var comparer = new MultisetComparer<int>(EqualityComparer<int>.Default);
        var first = Enumerable.Range(0, 3).Select(static i => i);
        var second = Enumerable.Range(0, 4).Select(static i => i);

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with a read-only
    /// list and a lazily evaluated sequence of the same items returns <see langword="true"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithListAndLazySequenceOfSameItems_ReturnsTrue()
    {
        // Arrange.
        var comparer = new MultisetComparer<int>(EqualityComparer<int>.Default);
        List<int> first = [1, 2, 3];
        var second = Enumerable.Range(1, 3).Reverse().Select(static i => i);

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with null items
    /// on both sides returns <see langword="true"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithNullElements_ReturnsTrue()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] first = [null!, "a"];
        string[] second = ["a", null!];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with the same
    /// instance returns <see langword="true"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithSameInstance_ReturnsTrue()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] collection = ["a", "b"];

        // Act.
        var actual = comparer.Equals(collection, collection);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with a null
    /// second collection returns <see langword="false"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithSecondNull_ReturnsFalse()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] first = [];

        // Act.
        var actual = comparer.Equals(first, null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with the
    /// arguments swapped returns the same result.
    /// </summary>
    /// <param name="first">The first collection.</param>
    /// <param name="second">The second collection.</param>
    /// <param name="expected">The expected result.</param>
    [TestMethod]
    [DataRow(new[] { "a", "a", "b" }, new[] { "a", "b", "b" }, false)]
    [DataRow(new[] { "a", "b" }, new[] { "b", "a" }, true)]
    [DataRow(new[] { "a" }, new[] { "a", "a" }, false)]
    public void Equals_WithSwappedArguments_ReturnsSameResult(string[] first, string[] second, bool expected)
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.AreEqual(expected, actual);
        Assert.AreEqual(expected, comparer.Equals(second, first));
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.GetHashCode(IEnumerable{T})"/> with the same items in a
    /// different order returns the same hash code.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithDifferentOrder_ReturnsSameHashCode()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] first = ["a", "b", "a"];
        string[] second = ["a", "a", "b"];

        // Act.
        var actual = comparer.GetHashCode(first);

        // Assert.
        var expected = comparer.GetHashCode(second);
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.GetHashCode(IEnumerable{T})"/> with empty collections
    /// returns the same hash code.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithEmptyCollections_ReturnsSameHashCode()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] first = [];
        List<string> second = [];

        // Act.
        var actual = comparer.GetHashCode(first);

        // Assert.
        var expected = comparer.GetHashCode(second);
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.GetHashCode(IEnumerable{T})"/> with an ordinal ignore case
    /// element comparer returns the same hash code for items that differ only by case.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithIgnoreCaseElementComparer_ReturnsSameHashCode()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.OrdinalIgnoreCase);
        string[] first = ["lang-en", "binary"];
        string[] second = ["BINARY", "Lang-EN"];

        // Act.
        var actual = comparer.GetHashCode(first);

        // Assert.
        var expected = comparer.GetHashCode(second);
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.GetHashCode(IEnumerable{T})"/> with a null collection
    /// throws an exception.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithNull_ShouldThrow() => Assert.ThrowsExactly<ArgumentNullException>(
        () => new MultisetComparer<string>(StringComparer.Ordinal).GetHashCode(null!),
        "Expected a null collection to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.GetHashCode(IEnumerable{T})"/> with null items returns the
    /// same hash code regardless of order.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithNullElements_ReturnsSameHashCode()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] first = [null!, "a"];
        string[] second = ["a", null!];

        // Act.
        var actual = comparer.GetHashCode(first);

        // Assert.
        var expected = comparer.GetHashCode(second);
        Assert.AreEqual(expected, actual);
    }
}