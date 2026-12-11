namespace LdifHelper.Writing;

/// <summary>
/// Represents tests for the <see cref="LdifSafeStringExtensions.IsSafeChar"/> extension member.
/// </summary>
[TestClass]
public sealed class IsSafeCharTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifSafeStringExtensions.IsSafeChar"/> with every character returns the expected result for the SAFE-CHAR class of RFC 2849.
    /// </summary>
    /// <remarks>
    /// The LDIF specification defines a SAFE-CHAR as:
    /// <code>
    /// SAFE-CHAR = %x01-09 / %x0B-0C / %x0E-7F
    ///             ; any value &lt;= 127 decimal except NUL, LF,
    ///             ; and CR
    /// </code>
    /// </remarks>
    [TestMethod]
    public void IsSafeChar_WithEveryCharacter_ReturnsExpectedResults()
    {
        // Arrange.
        List<int> mismatches = [];

        // Act.
        for (var i = 0; i <= char.MaxValue; i++)
        {
            var c = (char)i;
            var expected = i is (>= 0x01 and <= 0x09) or 0x0B or 0x0C or (>= 0x0E and <= 0x7F);

            if (c.IsSafeChar() != expected)
            {
                mismatches.Add(i);
            }
        }

        // Assert.
        Assert.IsEmpty(mismatches);
    }
}