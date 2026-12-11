namespace LdifHelper.Writing;

/// <summary>
/// Represents tests for the <see cref="LdifSafeStringExtensions.IsSafeInitChar"/> extension member.
/// </summary>
[TestClass]
public sealed class IsSafeInitCharTests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifSafeStringExtensions.IsSafeInitChar"/> with every character returns the expected result for the SAFE-INIT-CHAR class of RFC 2849.
    /// </summary>
    /// <remarks>
    /// The LDIF specification defines a SAFE-INIT-CHAR as:
    /// <code>
    /// SAFE-INIT-CHAR = %x01-09 / %x0B-0C / %x0E-1F / %x21-39 / %x3B / %x3D-7F
    ///                  ; any value &lt;= 127 except NUL, LF, CR,
    ///                  ; SPACE, colon (":", ASCII 58 decimal)
    ///                  ; and less-than ("&lt;" , ASCII 60 decimal)
    /// </code>
    /// </remarks>
    [TestMethod]
    public void IsSafeInitChar_WithEveryCharacter_ReturnsExpectedResults()
    {
        // Arrange.
        List<int> mismatches = [];

        // Act.
        for (var i = 0; i <= char.MaxValue; i++)
        {
            var c = (char)i;
            var expected = i is (>= 0x01 and <= 0x09) or 0x0B or 0x0C or (>= 0x0E and <= 0x1F) or (>= 0x21 and <= 0x39) or 0x3B or (>= 0x3D and <= 0x7F);

            if (c.IsSafeInitChar() != expected)
            {
                mismatches.Add(i);
            }
        }

        // Assert.
        Assert.IsEmpty(mismatches);
    }
}