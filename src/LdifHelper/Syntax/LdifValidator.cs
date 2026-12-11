namespace LdifHelper.Syntax;

using System.Buffers;

/// <summary>
/// Provides static methods for validating components of the LDAP Data Interchange Format (LDIF).
/// </summary>
internal static class LdifValidator
{
    /// <summary>
    /// Represents the characters permitted in an ldap-oid.
    /// </summary>
    private static readonly SearchValues<char> OidCharacters = SearchValues.Create("0123456789.");

    /// <summary>
    /// Represents the characters permitted in an attr-type after the first ALPHA character and in an option.
    /// </summary>
    private static readonly SearchValues<char> AttrTypeCharacters = SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-");

    /// <summary>
    /// Determines whether the specified character span represents a valid version number equal to <c>1</c>.
    /// </summary>
    /// <param name="span">The version number to validate.</param>
    /// <returns><see langword="true"/> if the span contains the integer value <c>1</c>; otherwise, <see langword="false"/>.</returns>
    public static bool IsValidVersion(ReadOnlySpan<char> span) => span is "1";

    /// <summary>
    /// Determines whether the specified string is a valid distinguished name.
    /// </summary>
    /// <remarks>
    /// An empty distinguished name, such as the root DSE, is valid, but a non-empty distinguished name cannot consist only of white-space characters.
    /// </remarks>
    /// <param name="distinguishedName">The distinguished name to validate.</param>
    /// <returns><see langword="true"/> if the distinguished name is valid; otherwise, <see langword="false"/>.</returns>
    public static bool IsValidDistinguishedName(string distinguishedName) => distinguishedName.Length == 0 || !string.IsNullOrWhiteSpace(distinguishedName);

    /// <summary>
    /// Determines whether the specified string is a valid attribute name.
    /// </summary>
    /// <remarks>
    /// An attribute name is valid when it is an ldap-oid (see <see cref="IsValidOid"/>), or when it starts with an ASCII letter
    /// followed by zero or more ASCII letters, digits or hyphens.
    /// </remarks>
    /// <param name="name">The attribute name to validate.</param>
    /// <returns><see langword="true"/> if the attribute name is valid; otherwise, <see langword="false"/>.</returns>
    public static bool IsValidAttributeName(string name)
    {
        if (name.Length == 0)
        {
            return false;
        }

        if (char.IsAsciiDigit(name[0]))
        {
            return IsValidOid(name);
        }

        return char.IsAsciiLetter(name[0]) &&
            !name.AsSpan(1).ContainsAnyExcept(AttrTypeCharacters);
    }

    /// <summary>
    /// Determines whether the specified string is a valid attribute option.
    /// </summary>
    /// <remarks>
    /// An option is valid when it is not empty and contains only ASCII letters, digits or hyphens.
    /// </remarks>
    /// <param name="option">The attribute option to validate.</param>
    /// <returns><see langword="true"/> if the option is valid; otherwise, <see langword="false"/>.</returns>
    public static bool IsValidOption(string option) => option.Length > 0 && !option.AsSpan().ContainsAnyExcept(AttrTypeCharacters);

    /// <summary>
    /// Determines whether the specified string is a valid ldap-oid.
    /// </summary>
    /// <remarks>
    /// An ldap-oid is valid when it consists of one or more groups of ASCII digits separated by single dots, per RFC 2849 as corrected by Errata ID 4377.
    /// Only the syntax is validated.
    /// </remarks>
    /// <param name="oid">The ldap-oid to validate.</param>
    /// <returns><see langword="true"/> if the ldap-oid is valid; otherwise, <see langword="false"/>.</returns>
    public static bool IsValidOid(string oid) =>
        oid.Length > 0 &&
        char.IsAsciiDigit(oid[0]) &&
        oid[^1] != '.' &&
        !oid.Contains("..", StringComparison.Ordinal) &&
        !oid.AsSpan().ContainsAnyExcept(OidCharacters);
}