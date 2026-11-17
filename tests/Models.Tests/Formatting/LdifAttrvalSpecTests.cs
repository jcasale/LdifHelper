namespace LdifHelper.Tests.Formatting;

/// <summary>
/// Represents formatting tests for the <see cref="LdifAttrvalSpec"/> class.
/// </summary>
[TestClass]
public sealed class LdifAttrvalSpecTests
{
    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with a binary value returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithBinaryValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifAttrvalSpec { Name = jpegPhoto, Options (count) = 0, IsUrl = False }";
        var spec = new LdifAttrvalSpec("jpegPhoto", [], [1, 2, 3]);

        // Act.
        var actual = spec.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with multiple options returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithMultipleOptions_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifAttrvalSpec { Name = cn, Options (count) = 2, IsUrl = False }";
        var spec = new LdifAttrvalSpec("cn", ["lang-en", "binary"], "Alice", false);

        // Act.
        var actual = spec.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with no options and a text value returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithNoOptionsAndTextValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifAttrvalSpec { Name = cn, Options (count) = 0, IsUrl = False }";
        var spec = new LdifAttrvalSpec("cn", [], "Alice", false);

        // Act.
        var actual = spec.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with a URL value returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithUrlValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdifAttrvalSpec { Name = jpegPhoto, Options (count) = 0, IsUrl = True }";
        var spec = new LdifAttrvalSpec("jpegPhoto", [], "file:///tmp/photo.jpg", true);

        // Act.
        var actual = spec.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }
}