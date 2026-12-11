namespace LdifHelper.Reading;

/// <summary>
/// Represents tests for the <see cref="LdifLogicalLineReader"/> class.
/// </summary>
[TestClass]
public class LdifLogicalLineReaderTests
{
    /// <summary>
    /// Verifies that creating an <see cref="LdifLogicalLineReader"/> with a null reader throws an exception.
    /// </summary>
    [TestMethod]
    public void Ctor_WithNullReader_ShouldThrow()
    {
        // Arrange.
        LdifPhysicalLineReader? reader = null;

        // Act.
        var actual = Assert.ThrowsExactly<ArgumentNullException>(
            () => new LdifLogicalLineReader(reader!),
            "Expected a null reader to throw an exception.");

        // Assert.
        Assert.AreEqual(nameof(reader), actual.ParamName, StringComparer.Ordinal);
    }
}