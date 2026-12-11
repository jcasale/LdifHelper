namespace LdifHelper.Reading;

/// <summary>
/// Represents tests for the <see cref="PhysicalLineReader"/> class.
/// </summary>
[TestClass]
public class PhysicalLineReaderTests
{
    /// <summary>
    /// Verifies that creating a <see cref="PhysicalLineReader"/> with a null reader throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithNullReader_ShouldThrow()
    {
        // Arrange.
        TextReader? reader = null;

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentNullException>(
            () => new PhysicalLineReader(reader!),
            "Expected a null reader to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(reader), actual.ParamName, StringComparer.Ordinal);
    }
}