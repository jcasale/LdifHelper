namespace LdifHelper.Reading;

/// <summary>
/// Represents tests for the <see cref="LdifPhysicalLineReader"/> class.
/// </summary>
[TestClass]
public class LdifPhysicalLineReaderTests
{
    /// <summary>
    /// Verifies that creating an <see cref="LdifPhysicalLineReader"/> with a null reader throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithNullReader_ShouldThrow()
    {
        // Arrange.
        TextReader? reader = null;

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentNullException>(
            () => new LdifPhysicalLineReader(reader!),
            "Expected a null reader to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(reader), actual.ParamName, StringComparer.Ordinal);
    }
}