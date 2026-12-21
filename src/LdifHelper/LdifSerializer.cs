namespace LdifHelper;

using System.Text;

/// <summary>
/// Represents an RFC 2849 LDIF (LDAP Data Interchange Format) serializer that reads and writes LDIF records.
/// </summary>
public static partial class LdifSerializer
{
    /// <summary>
    /// Represents the strict UTF-8 encoding shared by the read and write members.
    /// </summary>
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
}