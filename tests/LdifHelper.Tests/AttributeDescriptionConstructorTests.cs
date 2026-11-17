namespace LdifHelper;

/// <summary>
/// Represents tests for the <see cref="AttributeDescription"/> behavior shared by its derived types, covered through <see cref="AttrvalSpec"/>.
/// </summary>
[TestClass]
public sealed class AttributeDescriptionConstructorTests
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
        var actual = new AttrvalSpec(name, [], "value", false);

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
        () => new AttrvalSpec("cn", [option], "value", false),
        "Expected an option that contains whitespace to throw an exception.");

    /// <summary>
    /// Verifies that creating a description preserves the order, the case and the duplicates of the options.
    /// </summary>
    [TestMethod]
    public void Ctor_WithOptionsInMixedOrderAndDuplicated_PreservesOrderCaseAndDuplicates()
    {
        // Arrange.
        const string option0 = "lang-en";
        const string option1 = "Binary";
        const string option2 = "BINARY";
        string[] options = [option0, option1, option0, option2];

        // Act.
        var actual = new AttrvalSpec("cn", options, "value", false);

        // Assert.
        Assert.HasCount(4, actual.Options);
        Assert.AreEqual(option0, actual.Options[0], StringComparer.Ordinal);
        Assert.AreEqual(option1, actual.Options[1], StringComparer.Ordinal);
        Assert.AreEqual(option0, actual.Options[2], StringComparer.Ordinal);
        Assert.AreEqual(option2, actual.Options[3], StringComparer.Ordinal);
    }
}