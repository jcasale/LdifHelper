namespace LdifHelper;

using System.Buffers;
using System.Buffers.Text;

using static LdifHelper.LdifConstants;

/// <summary>
/// Provides static methods for parsing and validating components of the LDAP Data Interchange Format (LDIF).
/// </summary>
internal static class LdifReader
{
    /// <summary>
    /// Attempts to parse an LDIF attrval-spec.
    /// </summary>
    /// <param name="line">The line of text containing the LDIF attrval-spec to parse.</param>
    /// <param name="name">The attribute name extracted from the line if parsing was successful; otherwise, an undefined value.</param>
    /// <param name="options">The collection of option strings extracted from the attribute description if any; otherwise, an empty collection.</param>
    /// <param name="stringValue">The attribute value when the result is <see cref="LdifValueKind.String"/> or <see cref="LdifValueKind.Url"/>; otherwise, <see langword="null"/>.</param>
    /// <param name="bytesValue">The decoded attribute value when the result is <see cref="LdifValueKind.Bytes"/>; otherwise, <see langword="null"/>.</param>
    /// <param name="error">A message describing the parsing error when the result is <see cref="LdifValueKind.Invalid"/>; otherwise, <see langword="null"/>.</param>
    /// <returns>The kind of value that was parsed, or <see cref="LdifValueKind.Invalid"/> if the attrval-spec could not be parsed.</returns>
    public static LdifValueKind TryParseAttrvalSpec(ReadOnlySpan<char> line, out string name, IList<string> options, out string? stringValue, out byte[]? bytesValue, out string? error)
    {
        if (line.IsEmpty)
        {
            throw new ArgumentException("Value cannot be empty.", nameof(line));
        }

        name = string.Empty;
        stringValue = null;
        bytesValue = null;

        var c = line[0];
        int nameLength;

        // Determine if this is an attr-type (starts with ALPHA) or ldap-oid (starts with DIGIT).
        if (char.IsAsciiLetter(c))
        {
            if (!TryParseAttrType(line, out nameLength, out error))
            {
                return LdifValueKind.Invalid;
            }
        }
        else if (char.IsAsciiDigit(c))
        {
            if (!TryParseOid(false, line, out nameLength, out error))
            {
                return LdifValueKind.Invalid;
            }
        }
        else
        {
            error = "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid).";

            return LdifValueKind.Invalid;
        }

        // Check what follows the attribute name.
        if (nameLength >= line.Length)
        {
            error = "The value-spec separator ':' was not found.";

            return LdifValueKind.Invalid;
        }

        name = line[..nameLength].ToString();
        var index = nameLength;

        // Handle options if present.
        if (line[index] == ';')
        {
            // Skip the semicolon.
            index++;

            if (!TryParseOptions(line[index..], options, out var optionsLength, out error))
            {
                return LdifValueKind.Invalid;
            }

            index += optionsLength;
        }

        // Must be at ':' now.
        if (index >= line.Length || line[index] != ':')
        {
            error = "The value-spec separator ':' was not found.";

            return LdifValueKind.Invalid;
        }

        // Skip the colon.
        index++;

        // Check for Base64 or URL encoding.
        var kind = line[index..] switch
        {
            [':', ..] => LdifValueKind.Bytes,
            ['<', ..] => LdifValueKind.Url,
            _ => LdifValueKind.String
        };

        // Skip the Base64 or URL marker.
        if (kind is not LdifValueKind.String)
        {
            index++;
        }

        // Consume the FILL.
        while (index < line.Length && line[index] == ' ')
        {
            index++;
        }

        // Extract the value, which is empty when nothing follows the FILL.
        var valueSpan = line[index..];

        // RFC 2849 permits regular values to contain trailing spaces.
        // However, note 4/8 only states that they MAY/SHOULD be Base64-encoded.
        if (kind is not LdifValueKind.String && valueSpan.EndsWith(' '))
        {
            error = "An attribute value in Base64-encoded or URL form cannot contain trailing whitespace.";

            return LdifValueKind.Invalid;
        }

        switch (kind)
        {
            case LdifValueKind.Bytes:

                // An empty value is valid and decodes to an empty array.
                if (!TryDecodeBase64(valueSpan, out bytesValue, out error))
                {
                    return LdifValueKind.Invalid;
                }

                break;

            case LdifValueKind.Url:

                if (valueSpan.IsEmpty)
                {
                    error = "An attribute value in URL form cannot be empty.";

                    return LdifValueKind.Invalid;
                }

                stringValue = valueSpan.ToString();

                break;

            default:

                // An empty value is valid for the plain form.
                stringValue = valueSpan.ToString();

                break;
        }

        error = null;

        return kind;
    }

    /// <summary>
    /// Attempts to parse an LDIF change record.
    /// </summary>
    /// <param name="line">The line of text containing the LDIF change record to parse.</param>
    /// <param name="changeType">The change type.</param>
    /// <param name="error">A message describing the parsing error when the return value is <see langword="false"/>; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the change record was successfully parsed; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseChangeRecord(ReadOnlySpan<char> line, out LdifChangeType changeType, out string? error)
    {
        if (line.IsEmpty)
        {
            throw new ArgumentException("Value cannot be empty.", nameof(line));
        }

        changeType = LdifChangeType.None;
        error = null;

        if (!line.StartsWith(PrefixChangeType, StringComparison.OrdinalIgnoreCase))
        {
            error = $"The line must start with \"{PrefixChangeType}\".";

            return false;
        }

        var remaining = line[PrefixChangeType.Length..].TrimStart(' ');

        if (remaining.IsEmpty)
        {
            error = "The change type is empty.";

            return false;
        }

        changeType = char.ToLowerInvariant(remaining[0]) switch
        {
            'a' when remaining.Equals(ChangeTypeAdd, StringComparison.OrdinalIgnoreCase) => LdifChangeType.Add,
            'd' when remaining.Equals(ChangeTypeDelete, StringComparison.OrdinalIgnoreCase) => LdifChangeType.Delete,
            'm' when remaining.Equals(ChangeTypeModify, StringComparison.OrdinalIgnoreCase) => LdifChangeType.Modify,
            'm' when remaining.Equals(ChangeTypeModRdn, StringComparison.OrdinalIgnoreCase) => LdifChangeType.ModRdn,
            'm' when remaining.Equals(ChangeTypeModDn, StringComparison.OrdinalIgnoreCase) => LdifChangeType.ModDn,
            _ => LdifChangeType.None
        };

        if (changeType is LdifChangeType.None)
        {
            error = "Unknown change record type.";

            return false;
        }

        return true;
    }

    /// <summary>
    /// Attempts to parse an LDAP control.
    /// </summary>
    /// <param name="line">The line of text containing the LDAP control to parse.</param>
    /// <param name="controlType">The control type (OID).</param>
    /// <param name="criticality">The optional criticality of the control type.</param>
    /// <param name="stringValue">The control value when the result is <see cref="LdifControlKind.String"/> or <see cref="LdifControlKind.Url"/>; otherwise, <see langword="null"/>.</param>
    /// <param name="bytesValue">The decoded control value when the result is <see cref="LdifControlKind.Bytes"/>; otherwise, <see langword="null"/>.</param>
    /// <param name="error">A message describing the parsing error when the result is <see cref="LdifControlKind.Invalid"/>; otherwise, <see langword="null"/>.</param>
    /// <returns>The kind of value that was parsed, <see cref="LdifControlKind.NoValue"/> if the control has no value, or <see cref="LdifControlKind.Invalid"/> if the control could not be parsed.</returns>
    public static LdifControlKind TryParseControl(ReadOnlySpan<char> line, out string controlType, out bool? criticality, out string? stringValue, out byte[]? bytesValue, out string? error)
    {
        if (line.IsEmpty)
        {
            throw new ArgumentException("Value cannot be empty.", nameof(line));
        }

        controlType = string.Empty;
        criticality = null;
        stringValue = null;
        bytesValue = null;

        if (!line.StartsWith(PrefixControl, StringComparison.OrdinalIgnoreCase))
        {
            error = $"The line must start with \"{PrefixControl}\".";

            return LdifControlKind.Invalid;
        }

        var remaining = line[PrefixControl.Length..].TrimStart(' ');

        if (remaining.IsEmpty)
        {
            error = "The control type is empty.";

            return LdifControlKind.Invalid;
        }

        // Parse the mandatory control type.
        if (!TryParseOid(true, remaining, out var oidLength, out error))
        {
            return LdifControlKind.Invalid;
        }

        controlType = remaining[..oidLength].ToString();

        // Advance past the OID.
        remaining = remaining[oidLength..];

        // If there is nothing past the control type, parsing is complete.
        if (remaining.IsEmpty)
        {
            return LdifControlKind.NoValue;
        }

        // If the control type is followed by a space, there must be a criticality.
        if (remaining.StartsWith(' '))
        {
            // Consume the FILL.
            remaining = remaining.TrimStart(' ');

            if (remaining.StartsWith("true", StringComparison.OrdinalIgnoreCase))
            {
                criticality = true;
                remaining = remaining[4..];
            }
            else if (remaining.StartsWith("false", StringComparison.OrdinalIgnoreCase))
            {
                criticality = false;
                remaining = remaining[5..];
            }
            else
            {
                error = "A control value with trailing whitespace must be followed by a criticality.";

                return LdifControlKind.Invalid;
            }
        }

        // If there is nothing past the criticality, parsing is complete.
        if (remaining.IsEmpty)
        {
            return LdifControlKind.NoValue;
        }

        // If the control type or criticality was not terminated by the end of the line, a value-spec containing a control value must follow.
        var kind = remaining switch
        {
            [':', ':', ..] => LdifControlKind.Bytes,
            [':', '<', ..] => LdifControlKind.Url,
            [':', ..] => LdifControlKind.String,
            _ => LdifControlKind.Invalid
        };

        if (kind is LdifControlKind.Invalid)
        {
            error = "Unexpected characters after control type or criticality.";

            return LdifControlKind.Invalid;
        }

        // Skip the value-spec marker, which is "::" or ":<" for the Base64 and URL forms and ":" for the plain form, and then the FILL.
        var value = remaining[(kind is LdifControlKind.String ? 1 : 2)..].TrimStart(' ');

        // RFC 2849 permits regular control values to contain trailing spaces.
        // However, note 4/8 only states that they MAY/SHOULD be Base64-encoded.
        if (kind is not LdifControlKind.String && value.EndsWith(' '))
        {
            error = "A control value in Base64-encoded or URL form cannot contain trailing whitespace.";

            return LdifControlKind.Invalid;
        }

        switch (kind)
        {
            case LdifControlKind.Bytes:

                // An empty value is valid and decodes to an empty array.
                if (!TryDecodeBase64(value, out bytesValue, out error))
                {
                    return LdifControlKind.Invalid;
                }

                break;

            case LdifControlKind.Url:

                if (value.IsEmpty)
                {
                    error = "The control value in URL form cannot be empty.";

                    return LdifControlKind.Invalid;
                }

                stringValue = value.ToString();

                break;

            default:

                // An empty value is valid for the plain form.
                stringValue = value.ToString();

                break;
        }

        return kind;
    }

    /// <summary>
    /// Attempts to parse an LDIF dn-spec.
    /// </summary>
    /// <param name="line">The line of text containing the LDIF dn-spec to parse.</param>
    /// <param name="distinguishedName">The distinguished name extracted from the line if parsing was successful; otherwise, an undefined value.</param>
    /// <param name="isEncoded"><see langword="true"/> if the dn-spec value is Base64-encoded; otherwise, <see langword="false"/>.</param>
    /// <param name="error">A message describing the parsing error when the return value is <see langword="false"/>; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the dn-spec was successfully parsed; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseDnSpec(ReadOnlySpan<char> line, out string distinguishedName, out bool isEncoded, out string? error)
    {
        if (line.IsEmpty)
        {
            throw new ArgumentException("Value cannot be empty.", nameof(line));
        }

        distinguishedName = string.Empty;
        isEncoded = false;
        error = null;

        if (!line.StartsWith(PrefixDnSpec, StringComparison.OrdinalIgnoreCase))
        {
            error = $"The line must start with \"{PrefixDnSpec}\".";

            return false;
        }

        var remaining = line[PrefixDnSpec.Length..];

        // Check if the distinguished name is Base64 encoded.
        if (remaining.Length > 0 && remaining[0] == ':')
        {
            isEncoded = true;
            remaining = remaining[1..];
        }

        // Consume the FILL.
        remaining = remaining.TrimStart(' ');

        // An empty distinguished name (such as the root DSE) is valid and is returned as an empty string.
        if (remaining.IsEmpty)
        {
            return true;
        }

        // RFC 2849 permits distinguished names to contain trailing spaces.
        // However, note 4/8 only states that they MAY/SHOULD be Base64-encoded.
        if (isEncoded && remaining.EndsWith(' '))
        {
            error = "A distinguished name in Base64-encoded form cannot contain trailing whitespace.";

            return false;
        }

        distinguishedName = remaining.ToString();

        return true;
    }

    /// <summary>
    /// Attempts to parse an LDIF mod-spec.
    /// </summary>
    /// <param name="line">The line of text containing the LDIF mod-spec to parse.</param>
    /// <param name="modSpecType">The mod-spec type.</param>
    /// <param name="name">The attribute name extracted from the line if parsing was successful; otherwise, an undefined value.</param>
    /// <param name="options">The collection of option strings extracted from the attribute description if any; otherwise, an empty collection.</param>
    /// <param name="error">A message describing the parsing error when the return value is <see langword="false"/>; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the mod-spec was successfully parsed; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseModSpec(ReadOnlySpan<char> line, out LdifModSpecType modSpecType, out string name, IList<string> options, out string? error)
    {
        if (line.IsEmpty)
        {
            throw new ArgumentException("Value cannot be empty.", nameof(line));
        }

        modSpecType = LdifModSpecType.None;
        name = string.Empty;
        ReadOnlySpan<char> remaining;

        switch (char.ToLowerInvariant(line[0]))
        {
            case 'a':

                if (line.StartsWith(PrefixModSpecAdd, StringComparison.OrdinalIgnoreCase))
                {
                    modSpecType = LdifModSpecType.Add;
                    remaining = line[PrefixModSpecAdd.Length..].TrimStart(' ');

                    break;
                }

                goto default;

            case 'd':

                if (line.StartsWith(PrefixModSpecDelete, StringComparison.OrdinalIgnoreCase))
                {
                    modSpecType = LdifModSpecType.Delete;
                    remaining = line[PrefixModSpecDelete.Length..].TrimStart(' ');

                    break;
                }

                goto default;

            case 'r':

                if (line.StartsWith(PrefixModSpecReplace, StringComparison.OrdinalIgnoreCase))
                {
                    modSpecType = LdifModSpecType.Replace;
                    remaining = line[PrefixModSpecReplace.Length..].TrimStart(' ');

                    break;
                }

                goto default;

            default:

                error = "Unknown mod-spec type.";

                return false;
        }

        if (remaining.IsEmpty)
        {
            error = "The attribute name is empty.";

            return false;
        }

        int attrTypeLength;

        // Determine if this is an attr-type (starts with ALPHA) or ldap-oid (starts with DIGIT).
        if (char.IsAsciiLetter(remaining[0]))
        {
            if (!TryParseAttrType(remaining, out attrTypeLength, out error))
            {
                return false;
            }
        }
        else if (char.IsAsciiDigit(remaining[0]))
        {
            if (!TryParseOid(false, remaining, out attrTypeLength, out error))
            {
                return false;
            }
        }
        else
        {
            error = "An attribute name must start with an ALPHA character (if attr-type) or a DIGIT character (if ldap-oid).";

            return false;
        }

        name = remaining[..attrTypeLength].ToString();
        var index = attrTypeLength;

        // Handle options if present.
        if (index < remaining.Length && remaining[index] == ';')
        {
            // Skip the semicolon.
            index++;

            if (!TryParseOptions(remaining[index..], options, out var optionsLength, out error))
            {
                return false;
            }

            index += optionsLength;
        }

        // Verify the entire line has been consumed.
        if (index != remaining.Length)
        {
            error = "The attribute description contains invalid characters.";

            return false;
        }

        error = null;

        return true;
    }

    /// <summary>
    /// Attempts to parse an LDIF version-spec.
    /// </summary>
    /// <param name="line">The line of text containing the LDIF version-spec to parse.</param>
    /// <param name="version">The version extracted from the line if parsing was successful; otherwise, an undefined value.</param>
    /// <param name="error">A message describing the parsing error when the return value is <see langword="false"/>; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the version-spec was successfully parsed; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseVersionSpec(ReadOnlySpan<char> line, out ReadOnlySpan<char> version, out string? error)
    {
        if (line.IsEmpty)
        {
            throw new ArgumentException("Value cannot be empty.", nameof(line));
        }

        version = default;
        error = null;

        if (!line.StartsWith(PrefixVersionSpec, StringComparison.OrdinalIgnoreCase))
        {
            error = $"The line must start with \"{PrefixVersionSpec}\".";

            return false;
        }

        version = line[PrefixVersionSpec.Length..].TrimStart(' ');

        if (version.IsEmpty)
        {
            error = "The value is empty.";

            return false;
        }

        return true;
    }

    /// <summary>
    /// Attempts to strictly decode a padded Base64 value.
    /// </summary>
    /// <param name="span">The Base64 text to decode.</param>
    /// <param name="bytes">The decoded bytes if decoding was successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">A message describing the decoding error when the return value is <see langword="false"/>; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the value was valid Base64; otherwise, <see langword="false"/>.</returns>
    internal static bool TryDecodeBase64(ReadOnlySpan<char> span, out byte[]? bytes, out string? error)
    {
        bytes = null;

        // Padded Base64 is always a multiple of four characters.
        if (span.Length % 4 != 0)
        {
            error = "A value in Base64-encoded form is invalid.";

            return false;
        }

        var padding = 0;

        if (span.EndsWith("=="))
        {
            padding = 2;
        }
        else if (span.EndsWith("="))
        {
            padding = 1;
        }

        var decoded = new byte[(span.Length / 4 * 3) - padding];

        if (Base64.DecodeFromChars(span, decoded, out _, out var written) != OperationStatus.Done || written != decoded.Length)
        {
            error = "A value in Base64-encoded form is invalid.";

            return false;
        }

        bytes = decoded;
        error = null;

        return true;
    }

    /// <summary>
    /// Attempts to parse and validate an attr-type from the start of the specified span.
    /// </summary>
    /// <remarks>
    /// Validates that the attr-type:
    /// <list type="bullet">
    ///   <item>Starts with an ASCII letter.</item>
    ///   <item>Contains only ASCII letters, digits, or hyphens.</item>
    /// </list>
    /// Parsing stops at the first ':' or ';' character, or at the end of the span. Any other character is an error.
    /// </remarks>
    /// <param name="span">The span containing the attr-type to parse, starting at position <c>0</c>.</param>
    /// <param name="endIndex">Contains the index immediately after the last character of the attr-type (i.e., the length of the attr-type) when the method returns <see langword="true"/>; otherwise, undefined when <see langword="false"/>.</param>
    /// <param name="error">A message describing the parsing error when the return value is <see langword="false"/>; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the attr-type is valid; otherwise, <see langword="false"/>.</returns>
    private static bool TryParseAttrType(ReadOnlySpan<char> span, out int endIndex, out string? error)
    {
        endIndex = 0;

        if (span.IsEmpty)
        {
            error = "The attr-type is empty.";

            return false;
        }

        // First character must be an ASCII letter.
        if (!char.IsAsciiLetter(span[0]))
        {
            error = "An attr-type must start with an ALPHA character.";

            return false;
        }

        var i = 1;

        while (i < span.Length)
        {
            var c = span[i];

            if (c is ':' or ';')
            {
                // The attr-type has ended, parsing is complete.
                break;
            }

            if (!char.IsAsciiLetterOrDigit(c) && c != '-')
            {
                error = "An attr-type may only contain ALPHA, DIGIT or \"-\" characters after the first initial ALPHA character.";

                return false;
            }

            i++;
        }

        endIndex = i;
        error = null;

        return true;
    }

    /// <summary>
    /// Attempts to parse and validate an ldap-oid from the start of the specified span.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The ldap-oid syntax follows RFC 2849 as corrected by Errata ID 4377:
    /// <code>
    /// ldap-oid = 1*DIGIT 0*("." 1*DIGIT)
    /// </code>
    /// Only the syntax is validated. No attempt is made to verify that the value is a valid OID, such as
    /// constraints on the first two arcs or the size of each arc.
    /// </para>
    /// <para>
    /// Parsing stops at the end of the span or at a terminating character. The terminating characters are ':' or
    /// ';' for an attribute name, and ':' or a space for a control. Any other character is an error.
    /// </para>
    /// </remarks>
    /// <param name="isControl"><see langword="true"/> if parsing a control, which is terminated by a space or ':'; otherwise, <see langword="false"/> for an attribute name, which is terminated by ';' or ':'.</param>
    /// <param name="span">The span containing the ldap-oid to parse, starting at position <c>0</c>.</param>
    /// <param name="endIndex">Contains the index immediately after the last character of the ldap-oid (i.e., the length of the ldap-oid) when the method returns <see langword="true"/>; otherwise, undefined when <see langword="false"/>.</param>
    /// <param name="error">A message describing the parsing error when the return value is <see langword="false"/>; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the ldap-oid is valid; otherwise, <see langword="false"/>.</returns>
    private static bool TryParseOid(bool isControl, ReadOnlySpan<char> span, out int endIndex, out string? error)
    {
        endIndex = 0;

        if (span.IsEmpty)
        {
            error = "The ldap-oid is empty.";

            return false;
        }

        // First character must be a digit.
        if (!char.IsAsciiDigit(span[0]))
        {
            error = "An ldap-oid must start with a DIGIT character.";

            return false;
        }

        var previousWasDot = false;
        var i = 1;

        while (i < span.Length)
        {
            var c = span[i];

            if (c == ':' || (isControl ? c == ' ' : c == ';'))
            {
                // The ldap-oid has ended, parsing is complete.
                break;
            }

            if (c == '.')
            {
                if (previousWasDot)
                {
                    error = "An ldap-oid cannot contain consecutive dots.";

                    return false;
                }

                previousWasDot = true;
            }
            else if (char.IsAsciiDigit(c))
            {
                previousWasDot = false;
            }
            else
            {
                error = "An ldap-oid may only contain DIGIT or \".\" characters after the first initial DIGIT character.";

                return false;
            }

            i++;
        }

        // Check for a trailing dot.
        if (previousWasDot)
        {
            error = "An ldap-oid cannot end with a dot.";

            return false;
        }

        endIndex = i;
        error = null;

        return true;
    }

    /// <summary>
    /// Attempts to parse options from the start of the specified span.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The span should start immediately after a semicolon that begins the options section.
    /// Options are semicolon-separated and contain only ASCII letters, digits, or hyphens.
    /// </para>
    /// <para>
    /// Parsing stops at the first ':' character, or at the end of the span. Any other character that is not
    /// valid for an option is an error. The caller is responsible for validating the terminating character.
    /// </para>
    /// </remarks>
    /// <param name="span">The span containing the options to parse, starting at position <c>0</c> (immediately after the leading semicolon).</param>
    /// <param name="options">The collection to which parsed options are added.</param>
    /// <param name="endIndex">Contains the index of the first non-option character, or the length of the span if parsing reached the end.</param>
    /// <param name="error">A message describing the parsing error when the return value is <see langword="false"/>; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the options were successfully parsed; otherwise, <see langword="false"/>.</returns>
    private static bool TryParseOptions(ReadOnlySpan<char> span, IList<string> options, out int endIndex, out string? error)
    {
        endIndex = 0;
        var optionStart = 0;

        for (var i = 0; i < span.Length; i++)
        {
            var c = span[i];

            if (c is ';' or ':')
            {
                // End of the current option.
                if (i == optionStart)
                {
                    error = "An option is empty.";

                    return false;
                }

                options.Add(span[optionStart..i].ToString());

                if (c == ':')
                {
                    // The options have ended, parsing is complete.
                    endIndex = i;
                    error = null;

                    return true;
                }

                optionStart = i + 1;
            }
            else if (!char.IsAsciiLetterOrDigit(c) && c != '-')
            {
                error = "An option may only contain ALPHA, DIGIT or \"-\" characters.";

                return false;
            }
        }

        // Reached end of span, validate and add the final option.
        if (span.Length == optionStart)
        {
            error = "An option is empty.";

            return false;
        }

        options.Add(span[optionStart..].ToString());
        endIndex = span.Length;
        error = null;

        return true;
    }
}