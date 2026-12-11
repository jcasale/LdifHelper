namespace LdifHelper.Reading;

/// <summary>
/// Represents tests for the <see cref="LogicalLineReader"/> class.
/// </summary>
[TestClass]
public class LogicalLineReaderTests
{
    /// <summary>
    /// Verifies that creating a <see cref="LogicalLineReader"/> with a null reader throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithNullReader_ShouldThrow()
    {
        // Arrange.
        PhysicalLineReader? reader = null;

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentNullException>(
            () => new LogicalLineReader(reader!),
            "Expected a null reader to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(reader), actual.ParamName, StringComparer.Ordinal);
    }
}