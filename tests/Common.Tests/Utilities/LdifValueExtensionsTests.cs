namespace Common.Utilities;

using LdifHelper;

/// <summary>
/// Represents tests for the <see cref="LdifValueExtensions"/> test utilities.
/// </summary>
[TestClass]
public sealed class LdifValueExtensionsTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifValueExtensions.GetBytes(AttrvalSpec)"/> with an attribute that has a binary value returns the value.
    /// </summary>
    [TestMethod]
    public void GetBytes_WithAttributeBinaryValue_ReturnsValue()
    {
        // Arrange.
        byte[] expected = [1, 2, 3];
        var attribute = new AttrvalSpec("jpegPhoto", [], expected);

        // Act.
        var actual = attribute.GetBytes();

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValueExtensions.GetBytes(AttrvalSpec)"/> with an attribute that has a text value returns null.
    /// </summary>
    [TestMethod]
    public void GetBytes_WithAttributeTextValue_ReturnsNull()
    {
        // Arrange.
        var attribute = new AttrvalSpec("cn", [], "Alice", false);

        // Act.
        var actual = attribute.GetBytes();

        // Assert.
        Assert.IsNull(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValueExtensions.GetBytes(LdapControl)"/> with a control that has a binary value returns the value.
    /// </summary>
    [TestMethod]
    public void GetBytes_WithControlBinaryValue_ReturnsValue()
    {
        // Arrange.
        byte[] expected = [1, 2, 3];
        var control = new LdapControl("1.2.3", true, expected);

        // Act.
        var actual = control.GetBytes();

        // Assert.
        Assert.AreSequenceEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValueExtensions.GetBytes(LdapControl)"/> with a control that has no value returns null.
    /// </summary>
    [TestMethod]
    public void GetBytes_WithControlWithoutValue_ReturnsNull()
    {
        // Arrange.
        var control = new LdapControl("1.2.3", true);

        // Act.
        var actual = control.GetBytes();

        // Assert.
        Assert.IsNull(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValueExtensions.GetString(AttrvalSpec)"/> with an attribute that has a binary value returns null.
    /// </summary>
    [TestMethod]
    public void GetString_WithAttributeBinaryValue_ReturnsNull()
    {
        // Arrange.
        var attribute = new AttrvalSpec("jpegPhoto", [], [1, 2, 3]);

        // Act.
        var actual = attribute.GetString();

        // Assert.
        Assert.IsNull(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValueExtensions.GetString(AttrvalSpec)"/> with an attribute that has a text value returns the value.
    /// </summary>
    [TestMethod]
    public void GetString_WithAttributeTextValue_ReturnsValue()
    {
        // Arrange.
        const string expected = "Alice";
        var attribute = new AttrvalSpec("cn", [], expected, false);

        // Act.
        var actual = attribute.GetString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValueExtensions.GetString(LdapControl)"/> with a control that has a text value returns the value.
    /// </summary>
    [TestMethod]
    public void GetString_WithControlTextValue_ReturnsValue()
    {
        // Arrange.
        const string expected = "Alice";
        var control = new LdapControl("1.2.3", true, expected, false);

        // Act.
        var actual = control.GetString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifValueExtensions.GetString(LdapControl)"/> with a control that has no value returns null.
    /// </summary>
    [TestMethod]
    public void GetString_WithControlWithoutValue_ReturnsNull()
    {
        // Arrange.
        var control = new LdapControl("1.2.3", true);

        // Act.
        var actual = control.GetString();

        // Assert.
        Assert.IsNull(actual);
    }
}