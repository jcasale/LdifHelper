namespace Common.Utilities;

using LdifHelper;

/// <summary>
/// Represents extension members for reading attribute and control values in tests.
/// </summary>
public static class LdifValueExtensions
{
    /// <summary>
    /// Represents extension members for <see cref="LdifAttrvalSpec"/> instances.
    /// </summary>
    /// <param name="attribute">The <see cref="LdifAttrvalSpec"/> to get the value from.</param>
    extension(LdifAttrvalSpec attribute)
    {
        /// <summary>
        /// Gets the text value of the attribute.
        /// </summary>
        /// <returns>The text value, or <see langword="null"/> if the value is not text.</returns>
        public string? GetString()
        {
            ArgumentNullException.ThrowIfNull(attribute);

            return attribute.TryGetString(out var value) ? value : null;
        }

        /// <summary>
        /// Gets the binary value of the attribute.
        /// </summary>
        /// <returns>A copy of the binary value, or <see langword="null"/> if the value is not binary.</returns>
        public byte[]? GetBytes()
        {
            ArgumentNullException.ThrowIfNull(attribute);

            return attribute.TryGetBytes(out var value) ? [.. value] : null;
        }
    }

    /// <summary>
    /// Represents extension members for <see cref="LdapControl"/> instances.
    /// </summary>
    /// <param name="control">The <see cref="LdapControl"/> to get the value from.</param>
    extension(LdapControl control)
    {
        /// <summary>
        /// Gets the text value of the control.
        /// </summary>
        /// <returns>The text value, or <see langword="null"/> if the value is not text or the control has no value.</returns>
        public string? GetString()
        {
            ArgumentNullException.ThrowIfNull(control);

            return control.TryGetString(out var value) ? value : null;
        }

        /// <summary>
        /// Gets the binary value of the control.
        /// </summary>
        /// <returns>A copy of the binary value, or <see langword="null"/> if the value is not binary or the control has no value.</returns>
        public byte[]? GetBytes()
        {
            ArgumentNullException.ThrowIfNull(control);

            return control.TryGetBytes(out var value) ? [.. value] : null;
        }
    }
}