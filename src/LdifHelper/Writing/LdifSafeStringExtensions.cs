namespace LdifHelper.Writing;

using System.Runtime.CompilerServices;

/// <summary>
/// Represents extension members that classify characters and strings using the RFC 2849 SAFE-STRING grammar.
/// </summary>
internal static class LdifSafeStringExtensions
{
    /// <summary>
    /// Represents extension members for characters.
    /// </summary>
    /// <param name="c">The character to validate.</param>
    extension(char c)
    {
        /// <summary>
        /// Determines whether a character is a member of the SAFE-CHAR class.
        /// </summary>
        /// <remarks>
        /// The LDIF specification defines a SAFE-CHAR as:
        /// <code>
        /// SAFE-CHAR = %x01-09 / %x0B-0C / %x0E-7F
        ///             ; any value &lt;= 127 decimal except NUL, LF,
        ///             ; and CR
        /// </code>
        /// </remarks>
        /// <returns><see langword="true"/> if the character is part of the SAFE-CHAR class; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool IsSafeChar() =>
            c switch
            {
                >= '\x01' and <= '\x09' => true,  // 1-9
                '\x0B' or '\x0C' => true,         // 11-12 (excluding LF at 10)
                >= '\x0E' and <= '\x7F' => true,  // 14-127 (excluding CR at 13)
                _ => false
            };

        /// <summary>
        /// Determines whether a character is a member of the SAFE-INIT-CHAR class.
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
        /// <returns><see langword="true"/> if the character is part of the SAFE-INIT-CHAR class; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool IsSafeInitChar() =>
            c switch
            {
                >= '\x01' and <= '\x09' => true,  // 1-9
                '\x0B' or '\x0C' => true,         // 11-12 (excluding LF at 10)
                >= '\x0E' and <= '\x1F' => true,  // 14-31 (excluding CR at 13)
                >= '\x21' and <= '\x39' => true,  // 33-57 (excluding space at 32, and colon at 58)
                '\x3B' => true,                   // 59 (semicolon)
                >= '\x3D' and <= '\x7F' => true,  // 61-127 (excluding less-than at 60)
                _ => false
            };
    }

    /// <summary>
    /// Represents extension members for read-only character spans.
    /// </summary>
    /// <param name="value">The span to validate.</param>
    extension(ReadOnlySpan<char> value)
    {
        /// <summary>
        /// Determines whether a span is a member of the SAFE-STRING class.
        /// </summary>
        /// <remarks>
        /// The LDIF specification defines a SAFE-STRING as:
        /// <code>
        /// SAFE-STRING = [SAFE-INIT-CHAR *SAFE-CHAR]
        /// </code>
        /// </remarks>
        /// <returns><see langword="true"/> if the span is part of the SAFE-STRING class; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentException">Thrown when the span is empty.</exception>
        internal bool IsSafeString()
        {
            if (value.IsEmpty)
            {
                throw new ArgumentException("Value cannot be empty.", nameof(value));
            }

            // Validate the first character against the SAFE-INIT-CHAR class.
            if (!value[0].IsSafeInitChar())
            {
                return false;
            }

            // Validate the last character against RFC 2849 note 8) - Values or distinguished names that end with SPACE SHOULD be base-64 encoded.
            if (value[^1] == ' ')
            {
                return false;
            }

            // Validate remaining characters against the SAFE-CHAR class.
            for (var i = 1; i < value.Length; i++)
            {
                if (!value[i].IsSafeChar())
                {
                    return false;
                }
            }

            return true;
        }
    }
}