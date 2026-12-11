namespace LdifHelper.Syntax;

using System.Runtime.CompilerServices;

using static LdifHelper.Syntax.LdifValidator;

/// <summary>
/// Represents extension members for <see cref="Exception"/> types.
/// </summary>
internal static class ExceptionExtensions
{
    /// <summary>
    /// Represents extension members for <see cref="ArgumentException"/> types.
    /// </summary>
    extension(ArgumentException)
    {
        /// <summary>
        /// Throws an <see cref="ArgumentException"/> if a distinguished name is not empty but consists only of whitespace.
        /// </summary>
        /// <param name="distinguishedName">The distinguished name to validate, which must not be <see langword="null"/>.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="distinguishedName"/> corresponds.</param>
        public static void ThrowIfInvalidDistinguishedName(
            string distinguishedName,
            [CallerArgumentExpression(nameof(distinguishedName))] string? paramName = null)
        {
            if (!IsValidDistinguishedName(distinguishedName))
            {
                throw new ArgumentException(
                    "The distinguished name cannot consist only of white-space characters.",
                    paramName);
            }
        }

        /// <summary>
        /// Throws an <see cref="ArgumentException"/> if an attribute name is neither a valid ldap-oid nor a valid attr-type.
        /// </summary>
        /// <remarks>
        /// An attribute name is valid when it is an ldap-oid (see <see cref="ThrowIfInvalidOid"/>), or when it starts with an ASCII letter
        /// followed by zero or more ASCII letters, digits or hyphens.
        /// </remarks>
        /// <param name="name">The attribute name to validate, which must not be <see langword="null"/>.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="name"/> corresponds.</param>
        public static void ThrowIfInvalidAttributeName(
            string name,
            [CallerArgumentExpression(nameof(name))] string? paramName = null)
        {
            if (name.Length > 0 &&
                char.IsAsciiDigit(name[0]))
            {
                ArgumentException.ThrowIfInvalidOid(name, paramName);

                return;
            }

            if (!IsValidAttributeName(name))
            {
                throw new ArgumentException(
                    $"The attribute name \"{name}\" must be an ldap-oid, or start with an ALPHA character followed by only ALPHA, DIGIT or \"-\" characters.",
                    paramName);
            }
        }

        /// <summary>
        /// Throws an <see cref="ArgumentException"/> if an option is empty or contains a character other than an ASCII letter, digit or hyphen.
        /// </summary>
        /// <param name="option">The attribute option to validate, which must not be <see langword="null"/>.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="option"/> corresponds.</param>
        public static void ThrowIfInvalidOption(
            string option,
            [CallerArgumentExpression(nameof(option))] string? paramName = null)
        {
            if (!IsValidOption(option))
            {
                throw new ArgumentException(
                    $"The option \"{option}\" must be non-empty and contain only ALPHA, DIGIT or \"-\" characters.",
                    paramName);
            }
        }

        /// <summary>
        /// Throws an <see cref="ArgumentException"/> if an ldap-oid is not valid.
        /// </summary>
        /// <remarks>
        /// An ldap-oid is valid when it consists of one or more groups of ASCII digits separated by single dots, per RFC 2849 as corrected by Errata ID 4377.
        /// Only the syntax is validated.
        /// </remarks>
        /// <param name="oid">The ldap-oid to validate, which must not be <see langword="null"/>.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="oid"/> corresponds.</param>
        public static void ThrowIfInvalidOid(
            string oid,
            [CallerArgumentExpression(nameof(oid))] string? paramName = null)
        {
            if (!IsValidOid(oid))
            {
                throw new ArgumentException(
                    $"The ldap-oid \"{oid}\" must consist of groups of DIGIT characters separated by single \".\" characters.",
                    paramName);
            }
        }

        /// <summary>
        /// Throws an <see cref="ArgumentException"/> if a collection contains a <see langword="null"/> element.
        /// </summary>
        /// <typeparam name="T">The type of the elements in the collection.</typeparam>
        /// <param name="items">The collection to validate, which must not be <see langword="null"/>.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="items"/> corresponds.</param>
        public static void ThrowIfAnyNull<T>(
            IReadOnlyList<T> items,
            [CallerArgumentExpression(nameof(items))] string? paramName = null)
            where T : class?
        {
            foreach (var item in items)
            {
                if (item is null)
                {
                    throw new ArgumentException("The collection cannot contain a null element.", paramName);
                }
            }
        }
    }
}