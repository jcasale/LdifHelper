namespace LdifHelper.Tests.Comparer;

/// <summary>
/// Represents edge case tests for the <see cref="MultisetComparer{T}"/> class.
/// </summary>
[TestClass]
public sealed class MultisetComparerEdgeCaseTests
{
    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with a custom
    /// element comparer applies that comparer to the elements and hashes consistently with it.
    /// </summary>
    [TestMethod]
    public void Equals_WithCustomElementComparer_AppliesComparerToElements()
    {
        // Arrange.
        var comparer = new MultisetComparer<int>(new LastDigitComparer());
        int[] first = [1, 2, 2];
        int[] second = [12, 11, 22];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(comparer.GetHashCode(first), comparer.GetHashCode(second));
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with a custom
    /// element comparer treats collections with different multiplicities as different.
    /// </summary>
    [TestMethod]
    public void Equals_WithCustomElementComparerAndDifferentMultiplicities_ReturnsFalse()
    {
        // Arrange.
        var comparer = new MultisetComparer<int>(new LastDigitComparer());
        int[] first = [1, 2, 2];
        int[] second = [11, 11, 12];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with a hash set and
    /// an array of the same items returns <see langword="true"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithHashSetAndArrayOfSameItems_ReturnsTrue()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        var first = new HashSet<string>(StringComparer.Ordinal) { "a", "b" };
        string[] second = ["b", "a"];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with iterator
    /// sequences of different counts, whose counts cannot be determined without enumerating, returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithIteratorSequencesOfDifferentCount_ReturnsFalse()
    {
        // Arrange.
        var comparer = new MultisetComparer<int>(EqualityComparer<int>.Default);

        static IEnumerable<int> Iterate(int count)
        {
            for (var i = 0; i < count; i++)
            {
                yield return i;
            }
        }

        // Act.
        var actual = comparer.Equals(Iterate(3), Iterate(4));

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsFalse(comparer.Equals(Iterate(4), Iterate(3)));
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with large
    /// collections that differ in one element returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithLargeCollectionsDifferingInOneElement_ReturnsFalse()
    {
        // Arrange.
        var comparer = new MultisetComparer<int>(EqualityComparer<int>.Default);
        int[] first = [.. Enumerable.Range(0, 3000)];
        int[] second = [.. Enumerable.Range(0, 3000).Reverse()];
        second[1500] = -1;

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with large
    /// collections in a different order returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithLargeCollectionsInDifferentOrder_ReturnsTrue()
    {
        // Arrange.
        var comparer = new MultisetComparer<int>(EqualityComparer<int>.Default);
        int[] first = [.. Enumerable.Range(0, 3000).Select(static i => i % 1000)];
        int[] second = [.. first.Reverse()];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsTrue(actual);
        Assert.AreEqual(comparer.GetHashCode(first), comparer.GetHashCode(second));
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with lazily
    /// evaluated sequences enumerates each sequence once.
    /// </summary>
    [TestMethod]
    public void Equals_WithLazySequences_EnumeratesEachSequenceOnce()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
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
    /// Verifies that calling <see cref="MultisetComparer{T}.Equals(IEnumerable{T}, IEnumerable{T})"/> with a null item
    /// and an empty string returns <see langword="false"/>.
    /// </summary>
    [TestMethod]
    public void Equals_WithNullElementAndEmptyString_ReturnsFalse()
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);
        string[] first = [null!];
        string[] second = [string.Empty];

        // Act.
        var actual = comparer.Equals(first, second);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.GetHashCode(IEnumerable{T})"/> with collections that hold the
    /// same elements a different number of times returns different values.
    /// </summary>
    /// <param name="first">The first collection.</param>
    /// <param name="second">The second collection.</param>
    [TestMethod]
    [DataRow(new[] { "a" }, new[] { "a", "a" })]
    [DataRow(new[] { "a", "a", "b" }, new[] { "a", "b", "b" })]
    [DataRow(new[] { "a", "a" }, new string[0])]
    public void GetHashCode_WithDifferentMultiplicity_ReturnsDifferentValues(string[] first, string[] second)
    {
        // Arrange.
        var comparer = new MultisetComparer<string>(StringComparer.Ordinal);

        // Act.
        var actual = comparer.GetHashCode(first);

        // Assert.
        Assert.AreNotEqual(comparer.GetHashCode(second), actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="MultisetComparer{T}.GetHashCode(IEnumerable{T})"/> with a value type returns the
    /// same value for the same elements in any order.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithValueTypeElementsInDifferentOrder_ReturnsSameValue()
    {
        // Arrange.
        var comparer = new MultisetComparer<int>(EqualityComparer<int>.Default);
        int[] first = [3, 1, 2, 1];
        int[] second = [1, 1, 2, 3];

        // Act.
        var actual = comparer.GetHashCode(first);

        // Assert.
        Assert.AreEqual(comparer.GetHashCode(second), actual);
    }

    /// <summary>
    /// Represents a comparer that treats two integers as equal when they have the same last decimal digit.
    /// </summary>
    private sealed class LastDigitComparer : IEqualityComparer<int>
    {
        /// <inheritdoc/>
        public bool Equals(int x, int y) => x % 10 == y % 10;

        /// <inheritdoc/>
        public int GetHashCode(int obj) => obj % 10;
    }
}