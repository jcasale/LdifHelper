namespace LdifHelper.Tests.Constructor;

/// <summary>
/// Represents tests for the <see cref="LdifAttributeDescription"/> behavior shared by its derived types, covered
/// through <see cref="LdifAttrvalSpec"/>.
/// </summary>
[TestClass]
public sealed class LdifAttributeDescriptionTests
{
    /// <summary>
    /// Verifies that creating a description preserves the case of the name.
    /// </summary>
    /// <param name="name">The attribute name under test.</param>
    [TestMethod]
    [DataRow("cn")]
    [DataRow("CN")]
    [DataRow("jpegPhoto")]
    [DataRow("JPEGPHOTO")]
    public void Ctor_WithName_PreservesCase(string name)
    {
        // Arrange, Act.
        var actual = new LdifAttrvalSpec(name, [], "value", false);

        // Assert.
        Assert.AreEqual(name, actual.Name, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that creating a description with an option that contains whitespace throws an exception.
    /// </summary>
    /// <param name="option">The option under test.</param>
    [TestMethod]
    [DataRow("lang en")]
    [DataRow(" lang-en")]
    [DataRow("lang-en ")]
    [DataRow("lang\ten")]
    [DataRow("lang\nen")]
    public void Ctor_WithOptionContainingWhitespace_ShouldThrow(string option) => Assert.ThrowsExactly<ArgumentException>(
        () => new LdifAttrvalSpec("cn", [option], "value", false),
        "Expected an option that contains whitespace to throw an exception.");

    /// <summary>
    /// Verifies that creating a description preserves the order, the case and the duplicates of the options.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsInMixedOrderAndDuplicated_PreservesOrderCaseAndDuplicates()
    {
        // Arrange.
        string[] options = ["lang-en", "Binary", "lang-en", "BINARY"];

        // Act.
        var actual = new LdifAttrvalSpec("cn", options, "value", false);

        // Assert.
        Assert.HasCount(4, actual.Options);
        Assert.AreEqual("lang-en", actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual("Binary", actual.Options[1], StringComparer.Ordinal);
        Assert.AreEqual("lang-en", actual.Options[2], StringComparer.Ordinal);
        Assert.AreEqual("BINARY", actual.Options[3], StringComparer.Ordinal);
    }
}