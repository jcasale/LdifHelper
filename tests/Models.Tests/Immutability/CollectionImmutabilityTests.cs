namespace LdifHelper.Tests.Immutability;

/// <summary>
/// Represents tests that verify the collections exposed by the model types cannot be used to modify them.
/// </summary>
[TestClass]
public sealed class CollectionImmutabilityTests
{
    /// <summary>
    /// Verifies that the attributes of an attrval record cannot be modified through the exposed collection.
    /// </summary>
    [TestMethod]
    public void Attributes_WithAttrvalRecord_CannotBeModified()
    {
        // Arrange.
        var record = new LdifAttrvalRecord("cn=a", [new("cn", [], "a", false)]);

        // Act, Assert.
        AssertCannotBeModified(record.Attributes, new("sn", [], "b", false));
    }

    /// <summary>
    /// Verifies that the attributes of a change add record cannot be modified through the exposed collection.
    /// </summary>
    [TestMethod]
    public void Attributes_WithChangeAddRecord_CannotBeModified()
    {
        // Arrange.
        var record = new LdifChangeAddRecord("cn=a", [], [new("cn", [], "a", false)]);

        // Act, Assert.
        AssertCannotBeModified(record.Attributes, new("sn", [], "b", false));
    }

    /// <summary>
    /// Verifies that the attributes of a mod-spec cannot be modified through the exposed collection.
    /// </summary>
    [TestMethod]
    public void Attributes_WithModSpec_CannotBeModified()
    {
        // Arrange.
        var modSpec = new LdifModSpecAddEntry("cn", [], [new("cn", [], "a", false)]);

        // Act, Assert.
        AssertCannotBeModified(modSpec.Attributes, new("cn", [], "b", false));
    }

    /// <summary>
    /// Verifies that the changes of a change modify record cannot be modified through the exposed collection.
    /// </summary>
    [TestMethod]
    public void Changes_WithChangeModifyRecord_CannotBeModified()
    {
        // Arrange.
        var record = new LdifChangeModifyRecord("cn=a", [], [new LdifModSpecAddEntry("cn", [], [])]);

        // Act, Assert.
        AssertCannotBeModified(record.Changes, new LdifModSpecDeleteEntry("sn", [], []));
    }

    /// <summary>
    /// Verifies that the controls of a change record cannot be modified through the exposed collection.
    /// </summary>
    [TestMethod]
    public void Controls_WithChangeDeleteRecord_CannotBeModified()
    {
        // Arrange.
        var record = new LdifChangeDeleteRecord("cn=a", [new("1.2.3", null)]);

        // Act, Assert.
        AssertCannotBeModified(record.Controls, new("1.2.4", null));
    }

    /// <summary>
    /// Verifies that the options of an attribute description cannot be modified through the exposed collection.
    /// </summary>
    [TestMethod]
    public void Options_WithAttrvalSpec_CannotBeModified()
    {
        // Arrange.
        var spec = new LdifAttrvalSpec("cn", ["lang-en"], "a", false);

        // Act, Assert.
        AssertCannotBeModified(spec.Options, "binary");
    }

    /// <summary>
    /// Verifies that a collection returned by a model type is neither an array nor a list, and that modifying it through
    /// the collection interfaces is not possible.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the collection.</typeparam>
    /// <param name="collection">The collection under test.</param>
    /// <param name="item">An item that is not in the collection.</param>
    private static void AssertCannotBeModified<T>(IReadOnlyList<T> collection, T item)
    {
        Assert.IsNotInstanceOfType<T[]>(collection);
        Assert.IsNotInstanceOfType<List<T>>(collection);

        var list = (IList<T>)collection;

        Assert.IsTrue(list.IsReadOnly);
        Assert.ThrowsExactly<NotSupportedException>(() => list.Add(item), "Expected adding to the collection to throw an exception.");
        Assert.ThrowsExactly<NotSupportedException>(list.Clear, "Expected clearing the collection to throw an exception.");
        Assert.ThrowsExactly<NotSupportedException>(() => list[0] = item, "Expected replacing an item in the collection to throw an exception.");
    }
}