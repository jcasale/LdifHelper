namespace LdifHelper.Tests.Formatting;

/// <summary>
/// Represents formatting tests for the <see cref="LdapControl"/> class.
/// </summary>
[TestClass]
public sealed class LdapControlTests
{
    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with a binary value and no criticality returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithBinaryValueAndNoCriticality_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdapControl { Oid = 1.2.3.4, IsCritical = , IsUrl = False }";
        var control = new LdapControl("1.2.3.4", null, [1, 2, 3]);

        // Act.
        var actual = control.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with a criticality of false returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithCriticalityOfFalse_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdapControl { Oid = 1.2.3.4, IsCritical = False, IsUrl = False }";
        var control = new LdapControl("1.2.3.4", false);

        // Act.
        var actual = control.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with a criticality of true and a text value returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithCriticalityOfTrueAndTextValue_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdapControl { Oid = 1.2.3.4, IsCritical = True, IsUrl = False }";
        var control = new LdapControl("1.2.3.4", true, "value", false);

        // Act.
        var actual = control.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with only an OID returns the expected results.
    /// </summary>
    [TestMethod]
    public void ToString_WithOidOnly_ReturnsExpectedResults()
    {
        // Arrange.
        const string expected = "LdapControl { Oid = 1.2.3.4, IsCritical = , IsUrl = False }";
        var control = new LdapControl("1.2.3.4", null);

        // Act.
        var actual = control.ToString();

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
        const string expected = "LdapControl { Oid = 1.2.3.4, IsCritical = , IsUrl = True }";
        var control = new LdapControl("1.2.3.4", null, "file:///tmp/value", true);

        // Act.
        var actual = control.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }
}