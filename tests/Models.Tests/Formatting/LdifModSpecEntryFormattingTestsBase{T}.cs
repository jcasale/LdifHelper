namespace LdifHelper.Tests.Formatting;

/// <summary>
/// Represents the formatting tests shared by all types derived from <see cref="LdifModSpec"/>.
/// </summary>
/// <typeparam name="T">The type of the mod-spec entry under test.</typeparam>
public abstract class LdifModSpecEntryFormattingTestsBase<T>
    where T : LdifModSpec
{
    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with multiple attributes and options returns the expected
    /// results.
    /// </summary>
    [TestMethod]
    public void ToString_WithAttributesAndOptions_ReturnsExpectedResults()
    {
        // Arrange.
        var expected = typeof(T).Name + " { Name = description, Options (count) = 1, Attributes (count) = 2 }";
        var entry = Create("description", ["lang-en"], [new("description", ["lang-en"], "Engineer", false), new("description", ["lang-en"], "Manager", false)]);

        // Act.
        var actual = entry.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="object.ToString"/> with no attributes and no options returns the expected
    /// results.
    /// </summary>
    [TestMethod]
    public void ToString_WithoutAttributesAndOptions_ReturnsExpectedResults()
    {
        // Arrange.
        var expected = typeof(T).Name + " { Name = description, Options (count) = 0, Attributes (count) = 0 }";
        var entry = Create("description", [], []);

        // Act.
        var actual = entry.ToString();

        // Assert.
        Assert.AreEqual(expected, actual, StringComparer.Ordinal);
    }

    /// <summary>
    /// Creates the mod-spec entry under test.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">The attribute options.</param>
    /// <param name="attributes">The attribute-value specifications.</param>
    /// <returns>The new mod-spec entry.</returns>
    protected abstract T Create(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes);
}