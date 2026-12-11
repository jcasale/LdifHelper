namespace LdifHelper.Writing;

/// <summary>
/// Represents tests for the <see cref="LdifSafeStringExtensions.IsSafeString"/> extension member.
/// </summary>
[TestClass]
public sealed class IsSafeStringTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifSafeStringExtensions.IsSafeString"/> with an empty span throws an exception.
    /// </summary>
    [TestMethod]
    public void IsSafeString_WithEmptySpan_ShouldThrow() => Assert.ThrowsExactly<ArgumentException>(
        () => _ = ReadOnlySpan<char>.Empty.IsSafeString(),
        "Expected an empty span to throw an exception.");

    /// <summary>
    /// Verifies that calling <see cref="LdifSafeStringExtensions.IsSafeString"/> with a value in the SAFE-STRING class returns <see langword="true"/>.
    /// </summary>
    /// <param name="value">The value under test.</param>
    [TestMethod]
    [DataRow("a")]
    [DataRow("cn=Jane Doe,dc=example,dc=com")]
    [DataRow("embedded : colon and < less-than")]
    [DataRow("a\t")]
    [DataRow("\ta")]
    [DataRow("a:")]
    [DataRow("a<")]
    [DataRow("\u0001")]
    [DataRow("\u007F")]
    [DataRow("a\u007F")]
    public void IsSafeString_WithValueInClass_ReturnsTrue(string value)
    {
        // Arrange, Act.
        var actual = value.AsSpan().IsSafeString();

        // Assert.
        Assert.IsTrue(actual);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifSafeStringExtensions.IsSafeString"/> with a value that is not in the SAFE-STRING class returns <see langword="false"/>.
    /// </summary>
    /// <param name="value">The value under test.</param>
    [TestMethod]
    [DataRow(" leading space")]
    [DataRow("trailing space ")]
    [DataRow(":leading colon")]
    [DataRow("<leading less-than")]
    [DataRow("embedded\0nul")]
    [DataRow("embedded\nline feed")]
    [DataRow("embedded\rcarriage return")]
    [DataRow("non-ASCII \u00E9")]
    [DataRow(" ")]
    [DataRow("a ")]
    [DataRow("a\n")]
    [DataRow("a\r")]
    [DataRow("a\0")]
    [DataRow("a\u0080")]
    [DataRow("a\U0001F600")]
    [DataRow(":")]
    [DataRow("<")]
    public void IsSafeString_WithValueNotInClass_ReturnsFalse(string value)
    {
        // Arrange, Act.
        var actual = value.AsSpan().IsSafeString();

        // Assert.
        Assert.IsFalse(actual);
    }
}