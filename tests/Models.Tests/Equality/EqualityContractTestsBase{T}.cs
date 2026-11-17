namespace LdifHelper.Tests.Equality;

/// <summary>
/// Represents the equality contract tests shared by all model types: the object overload, the equality operators, the
/// reference short-circuit and the hash code.
/// </summary>
/// <typeparam name="T">The type under test.</typeparam>
public abstract class EqualityContractTestsBase<T>
    where T : class, IEquatable<T>
{
    /// <summary>
    /// Verifies that calling <see cref="object.Equals(object)"/> with a boxed instance that has different values
    /// returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithObjectOfDifferentValue_ReturnsFalse()
    {
        // Arrange.
        var left = CreateLeft();
        object right = CreateDifferent();

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.Equals(object)"/> with a boxed instance that has the same values
    /// returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithObjectOfEqualValue_ReturnsTrue()
    {
        // Arrange.
        var left = CreateLeft();
        object right = CreateEqual();

        // Act.
        var actual = left.Equals(right);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.Equals(object)"/> with an object of an unrelated type returns false.
    /// </summary>
    [TestMethod]
    public void Equals_WithObjectOfUnrelatedType_ReturnsFalse()
    {
        // Arrange.
        var left = CreateLeft();

        // Act.
        var actual = left.Equals("unrelated");

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="IEquatable{T}.Equals(T)"/> with the same reference returns true.
    /// </summary>
    [TestMethod]
    public void Equals_WithSameReference_ReturnsTrue()
    {
        // Arrange.
        var left = CreateLeft();

        // Act.
        var actual = left.Equals(left);

        // Assert.
        Assert.IsTrue(actual);
        Assert.IsTrue(left.Equals((object)left));
    }

    /// <summary>
    /// Verifies that calling <see cref="object.GetHashCode"/> multiple times returns the same value.
    /// </summary>
    [TestMethod]
    public void GetHashCode_CalledMultipleTimes_ReturnsSameValue()
    {
        // Arrange.
        var left = CreateLeft();
        var expected = left.GetHashCode();

        // Act.
        var actual = left.GetHashCode();

        // Assert.
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.GetHashCode"/> on instances that have different values returns
    /// different values.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithDifferentValues_ReturnsDifferentValues()
    {
        // Arrange.
        var left = CreateLeft();
        var right = CreateDifferent();

        // Act.
        var actual = left.GetHashCode();

        // Assert.
        Assert.AreNotEqual(right.GetHashCode(), actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.GetHashCode"/> on instances that have the same values returns the
    /// same value.
    /// </summary>
    [TestMethod]
    public void GetHashCode_WithEqualValues_ReturnsSameValue()
    {
        // Arrange.
        var left = CreateLeft();
        var right = CreateEqual();

        // Act.
        var actual = left.GetHashCode();

        // Assert.
        Assert.AreEqual(right.GetHashCode(), actual);
    }

    /// <summary>
    /// Verifies that the equality operator with instances that have different values returns false.
    /// </summary>
    [TestMethod]
    public void OperatorEquality_WithDifferentValues_ReturnsFalse()
    {
        // Arrange.
        var left = CreateLeft();
        var right = CreateDifferent();

        // Act.
        var actual = AreEqual(left, right);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that the equality operator with instances that have the same values returns true.
    /// </summary>
    [TestMethod]
    public void OperatorEquality_WithEqualValues_ReturnsTrue()
    {
        // Arrange.
        var left = CreateLeft();
        var right = CreateEqual();

        // Act.
        var actual = AreEqual(left, right);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that the equality operator with two null operands returns true.
    /// </summary>
    [TestMethod]
    public void OperatorEquality_WithNullOnBothSides_ReturnsTrue()
    {
        // Arrange, Act.
        var actual = AreEqual(null, null);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that the equality operator with a null operand on either side returns false.
    /// </summary>
    [TestMethod]
    public void OperatorEquality_WithNullOnOneSide_ReturnsFalse()
    {
        // Arrange.
        var left = CreateLeft();

        // Act.
        var actual = AreEqual(left, null);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsFalse(AreEqual(null, left));
    }

    /// <summary>
    /// Verifies that the inequality operator with instances that have different values returns true.
    /// </summary>
    [TestMethod]
    public void OperatorInequality_WithDifferentValues_ReturnsTrue()
    {
        // Arrange.
        var left = CreateLeft();
        var right = CreateDifferent();

        // Act.
        var actual = AreNotEqual(left, right);

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that the inequality operator with instances that have the same values returns false.
    /// </summary>
    [TestMethod]
    public void OperatorInequality_WithEqualValues_ReturnsFalse()
    {
        // Arrange.
        var left = CreateLeft();
        var right = CreateEqual();

        // Act.
        var actual = AreNotEqual(left, right);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that the inequality operator with two null operands returns false.
    /// </summary>
    [TestMethod]
    public void OperatorInequality_WithNullOnBothSides_ReturnsFalse()
    {
        // Arrange, Act.
        var actual = AreNotEqual(null, null);

        // Assert.
        Assert.IsFalse(actual);
    }

    /// <summary>
    /// Verifies that the inequality operator with a null operand on either side returns true.
    /// </summary>
    [TestMethod]
    public void OperatorInequality_WithNullOnOneSide_ReturnsTrue()
    {
        // Arrange.
        var left = CreateLeft();

        // Act.
        var actual = AreNotEqual(left, null);

        // Assert.
        Assert.IsTrue(actual);
        Assert.IsTrue(AreNotEqual(null, left));
    }

    /// <summary>
    /// Applies the equality operator of the type under test.
    /// </summary>
    /// <param name="left">The left operand.</param>
    /// <param name="right">The right operand.</param>
    /// <returns>The result of the operator.</returns>
    protected abstract bool AreEqual(T? left, T? right);

    /// <summary>
    /// Applies the inequality operator of the type under test.
    /// </summary>
    /// <param name="left">The left operand.</param>
    /// <param name="right">The right operand.</param>
    /// <returns>The result of the operator.</returns>
    protected abstract bool AreNotEqual(T? left, T? right);

    /// <summary>
    /// Creates an instance that differs from the one returned by <see cref="CreateLeft"/>.
    /// </summary>
    /// <returns>A new instance.</returns>
    protected abstract T CreateDifferent();

    /// <summary>
    /// Creates a separate instance that is equal to the one returned by <see cref="CreateLeft"/>.
    /// </summary>
    /// <returns>A new instance.</returns>
    protected abstract T CreateEqual();

    /// <summary>
    /// Creates the instance that the others are compared with.
    /// </summary>
    /// <returns>A new instance.</returns>
    protected abstract T CreateLeft();
}