namespace LdifHelper.Tests;

/// <summary>
/// Represents the tests shared by all concrete types derived from <see cref="LdifException"/>.
/// </summary>
/// <typeparam name="T">The type of the exception under test.</typeparam>
public abstract class LdifExceptionDerivedTestsBase<T>
    where T : LdifException
{
    /// <summary>
    /// Verifies that creating the exception with a message returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithMessage_ReturnsExpectedResults()
    {
        // Arrange, Act.
        var actual = Create("An error occurred.");

        // Assert.
        Assert.AreEqual("An error occurred.", actual.Message, StringComparer.Ordinal);
        Assert.IsNull(actual.InnerException);
        Assert.IsNull(actual.Detail);
        Assert.IsNull(actual.LineRange);
    }

    /// <summary>
    /// Verifies that creating the exception with a message and an inner exception returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithMessageAndInnerException_ReturnsExpectedResults()
    {
        // Arrange.
        var innerException = new InvalidOperationException("The inner error.");

        // Act.
        var actual = Create("An error occurred.", innerException);

        // Assert.
        Assert.AreEqual("An error occurred.", actual.Message, StringComparer.Ordinal);
        Assert.AreSame(innerException, actual.InnerException);
        Assert.IsNull(actual.Detail);
        Assert.IsNull(actual.LineRange);
    }

    /// <summary>
    /// Verifies that setting <see cref="LdifException.Detail"/> returns the value that was set.
    /// </summary>
    [TestMethod]
    public void Detail_WithValue_ReturnsExpectedResults()
    {
        // Arrange.
        var exception = Create("An error occurred.", "Some detail.", null);

        // Act.
        var actual = exception.Detail;

        // Assert.
        Assert.AreEqual("Some detail.", actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that setting <see cref="LdifException.LineRange"/> to a range whose end precedes its start throws an
    /// exception.
    /// </summary>
    /// <param name="start">The first line number of the range.</param>
    /// <param name="end">The last line number of the range.</param>
    [TestMethod]
    [DataRow(2L, 1L)]
    [DataRow(10L, 9L)]
    [DataRow(long.MaxValue, 1L)]
    public void LineRange_WithRangeEndingBeforeStart_ShouldThrow(long start, long end)
    {
        // Arrange.
        var expected = $"The end line number cannot precede the start line number. (Parameter '{nameof(LdifException.LineRange)}')";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => Create("An error occurred.", null, (start, end)),
            "Expected a line range ending before it starts to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(LdifException.LineRange), actual.ParamName, StringComparer.Ordinal);
        Assert.AreEqual(expected, actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that setting <see cref="LdifException.LineRange"/> to a range whose start is less than one throws an
    /// exception.
    /// </summary>
    /// <param name="start">The first line number of the range.</param>
    /// <param name="end">The last line number of the range, or null for a single line.</param>
    [TestMethod]
    [DataRow(0L, null)]
    [DataRow(-1L, null)]
    [DataRow(long.MinValue, null)]
    [DataRow(0L, 5L)]
    [DataRow(-3L, 5L)]
    public void LineRange_WithStartLessThanOne_ShouldThrow(long start, long? end)
    {
        // Arrange.
        var expected = $"The start line number cannot be less than 1. (Parameter '{nameof(LdifException.LineRange)}')";

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => Create("An error occurred.", null, (start, end)),
            "Expected a line range starting before line one to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(LdifException.LineRange), actual.ParamName, StringComparer.Ordinal);
        Assert.AreEqual(expected, actual.Message, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that setting <see cref="LdifException.LineRange"/> to a valid range returns the value that was set.
    /// </summary>
    /// <param name="start">The first line number of the range.</param>
    /// <param name="end">The last line number of the range, or null for a single line.</param>
    [TestMethod]
    [DataRow(1L, null)]
    [DataRow(3L, null)]
    [DataRow(1L, 1L)]
    [DataRow(5L, 5L)]
    [DataRow(3L, 7L)]
    [DataRow(long.MaxValue, null)]
    [DataRow(long.MaxValue, long.MaxValue)]
    public void LineRange_WithValidRange_ReturnsExpectedResults(long start, long? end)
    {
        // Arrange.
        var exception = Create("An error occurred.", null, (start, end));

        // Act.
        var actual = exception.LineRange;

        // Assert.
        Assert.AreEqual((start, end), actual);
    }

    /// <summary>
    /// Verifies that reading <see cref="Exception.Message"/> with an empty message throws an exception.
    /// </summary>
    [TestMethod]
    public void Message_WithEmptyMessage_ShouldThrow()
    {
        // Arrange.
        var exception = Create(string.Empty);

        // Act, Assert.
        Assert.ThrowsExactly<ArgumentException>(
            () => _ = exception.Message,
            "Expected an empty message to throw an exception.");
    }

    /// <summary>
    /// Verifies that reading <see cref="Exception.Message"/> with a line range and a detail returns the prefixed
    /// message followed by the detail.
    /// </summary>
    [TestMethod]
    public void Message_WithLineRangeAndDetail_ReturnsPrefixedMessageFollowedByDetail()
    {
        // Arrange.
        var exception = Create("An error occurred.", "Some detail.", (3, 7));

        // Act.
        var actual = exception.Message;

        // Assert.
        Assert.AreEqual("Lines 3-7: An error occurred. Some detail.", actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="Exception.ToString"/> includes the type name and the composed message.
    /// </summary>
    [TestMethod]
    public void ToString_WithLineRangeAndDetail_ContainsTypeNameAndComposedMessage()
    {
        // Arrange.
        var expected = $"{typeof(T)}: Line 3: An error occurred. Some detail.";
        var exception = Create("An error occurred.", "Some detail.", (3, null));

        // Act.
        var actual = exception.ToString();

        // Assert.
        Assert.StartsWith(expected, actual, StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies that the exception derives from <see cref="LdifException"/>.
    /// </summary>
    [TestMethod]
    public void Type_WithExceptionCreated_DerivesFromLdifException()
    {
        // Arrange, Act.
        var actual = Create("An error occurred.");

        // Assert.
        Assert.IsInstanceOfType<LdifException>(actual);
        Assert.IsInstanceOfType<Exception>(actual);
    }

    /// <summary>
    /// Creates the exception under test.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <returns>The new exception.</returns>
    protected abstract T Create(string message);

    /// <summary>
    /// Creates the exception under test.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The exception that is the cause of the new exception.</param>
    /// <returns>The new exception.</returns>
    protected abstract T Create(string message, Exception innerException);

    /// <summary>
    /// Creates the exception under test.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="detail">The additional diagnostic information, or <see langword="null"/>.</param>
    /// <param name="lineRange">The line range where the error occurred, or <see langword="null"/>.</param>
    /// <returns>The new exception.</returns>
    protected abstract T Create(string message, string? detail, (long Start, long? End)? lineRange);
}