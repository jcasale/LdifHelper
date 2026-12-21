namespace LdifHelper;

/// <summary>
/// Represents the tests shared by all concrete types derived from <see cref="LdifException"/>.
/// </summary>
/// <typeparam name="T">The type of the exception under test.</typeparam>
public abstract class LdifExceptionDerivedTestsBase<T>
    where T : LdifException
{
    /// <summary>
    /// Verifies that creating the exception with a message and line numbers returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithMessageAndLineNumbers_ReturnsExpectedResults()
    {
        // Arrange.
        const long startLineNumber = 3;
        const long endLineNumber = 7;

        // Act.
        var actual = Create("An error occurred.", startLineNumber, endLineNumber);

        // Assert.
        Assert.AreEqual("Lines 3-7: An error occurred.", actual.Message, StringComparer.Ordinal);
        Assert.AreEqual(startLineNumber, GetStartLineNumber(actual));
        Assert.AreEqual(endLineNumber, GetEndLineNumber(actual));
        Assert.IsNull(actual.InnerException);
    }

    /// <summary>
    /// Verifies that creating the exception with a message, line numbers and an inner exception returns the expected results.
    /// </summary>
    [TestMethod]
    public void Ctor_WithMessageAndLineNumbersAndInnerException_ReturnsExpectedResults()
    {
        // Arrange.
        const long startLineNumber = 3;
        const long endLineNumber = 7;
        var innerException = new InvalidOperationException("The inner error.");

        // Act.
        var actual = Create("An error occurred.", startLineNumber, endLineNumber, innerException);

        // Assert.
        Assert.AreEqual("Lines 3-7: An error occurred.", actual.Message, StringComparer.Ordinal);
        Assert.AreEqual(startLineNumber, GetStartLineNumber(actual));
        Assert.AreEqual(endLineNumber, GetEndLineNumber(actual));
        Assert.AreSame(innerException, actual.InnerException);
    }

    /// <summary>
    /// Verifies that reading <see cref="Exception.Message"/> with equal line numbers returns the message prefixed with a single line.
    /// </summary>
    [TestMethod]
    public void Message_WithLineNumbersEqual_ReturnsSingleLinePrefix()
    {
        // Arrange.
        var exception = Create("An error occurred.", 5, 5);

        // Act.
        var actual = exception.Message;

        // Assert.
        Assert.AreEqual("Line 5: An error occurred.", actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that reading <see cref="Exception.Message"/> with different line numbers returns the message prefixed with a line range.
    /// </summary>
    [TestMethod]
    public void Message_WithLineNumbersInRange_ReturnsLineRangePrefix()
    {
        // Arrange.
        var exception = Create("An error occurred.", 5, 9);

        // Act.
        var actual = exception.Message;

        // Assert.
        Assert.AreEqual("Lines 5-9: An error occurred.", actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="Exception.ToString"/> includes the type name and the composed message.
    /// </summary>
    [TestMethod]
    public void ToString_WithLineNumbers_ContainsTypeNameAndComposedMessage()
    {
        // Arrange.
        var expected = $"{typeof(T)}: Line 3: An error occurred.";
        var exception = Create("An error occurred.", 3, 3);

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
        var actual = Create("An error occurred.", 1, 1);

        // Assert.
        Assert.IsInstanceOfType<LdifException>(actual);
        Assert.IsInstanceOfType<Exception>(actual);
    }

    /// <summary>
    /// Creates the exception under test.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="startLineNumber">The starting line number where the error occurred.</param>
    /// <param name="endLineNumber">The ending line number where the error occurred.</param>
    /// <returns>The new exception.</returns>
    protected abstract T Create(string message, long startLineNumber, long endLineNumber);

    /// <summary>
    /// Creates the exception under test.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="startLineNumber">The starting line number where the error occurred.</param>
    /// <param name="endLineNumber">The ending line number where the error occurred.</param>
    /// <param name="innerException">The exception that is the cause of the new exception.</param>
    /// <returns>The new exception.</returns>
    protected abstract T Create(string message, long startLineNumber, long endLineNumber, Exception innerException);

    /// <summary>
    /// Gets the ending line number of the exception under test.
    /// </summary>
    /// <param name="exception">The exception to read.</param>
    /// <returns>The ending line number.</returns>
    protected abstract long GetEndLineNumber(T exception);

    /// <summary>
    /// Gets the starting line number of the exception under test.
    /// </summary>
    /// <param name="exception">The exception to read.</param>
    /// <returns>The starting line number.</returns>
    protected abstract long GetStartLineNumber(T exception);
}