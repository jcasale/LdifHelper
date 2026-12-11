namespace LdifHelper.Syntax;

/// <summary>
/// Represents LDIF (LDAP Data Interchange Format) related constants.
/// </summary>
internal static class LdifConstants
{
    /// <summary>
    /// Represents the changetype value <i>add</i>.
    /// </summary>
    public const string ChangeTypeAdd = "add";

    /// <summary>
    /// Represents the changetype value <i>delete</i>.
    /// </summary>
    public const string ChangeTypeDelete = "delete";

    /// <summary>
    /// Represents the changetype value <i>moddn</i>.
    /// </summary>
    public const string ChangeTypeModDn = "moddn";

    /// <summary>
    /// Represents the changetype value <i>modify</i>.
    /// </summary>
    public const string ChangeTypeModify = "modify";

    /// <summary>
    /// Represents the changetype value <i>modrdn</i>.
    /// </summary>
    public const string ChangeTypeModRdn = "modrdn";

    /// <summary>
    /// Represents the keyword of a <i>dn-spec</i> line.
    /// </summary>
    public const string KeywordDn = "dn";

    /// <summary>
    /// Represents the keyword of a <i>newrdn</i> line.
    /// </summary>
    public const string KeywordNewRdn = "newrdn";

    /// <summary>
    /// Represents the name of a <i>newsuperior</i> line.
    /// </summary>
    public const string KeywordNewSuperior = "newsuperior";

    /// <summary>
    /// Represents the prefix for a <i>changetype</i> line.
    /// </summary>
    public const string PrefixChangeType = "changetype:";

    /// <summary>
    /// Represents the prefix for a <i>control</i> line.
    /// </summary>
    public const string PrefixControl = "control:";

    /// <summary>
    /// Represents the prefix for a <i>deleteoldrdn</i> line.
    /// </summary>
    public const string PrefixDeleteOldRdn = "deleteoldrdn:";

    /// <summary>
    /// Represents the prefix for a <i>dn-spec</i> line.
    /// </summary>
    public const string PrefixDnSpec = KeywordDn + ":";

    /// <summary>
    /// Represents the prefix for a <i>mod-spec add</i> line.
    /// </summary>
    public const string PrefixModSpecAdd = "add:";

    /// <summary>
    /// Represents the prefix for a <i>mod-spec delete</i> line.
    /// </summary>
    public const string PrefixModSpecDelete = "delete:";

    /// <summary>
    /// Represents the prefix for a <i>mod-spec replace</i> line.
    /// </summary>
    public const string PrefixModSpecReplace = "replace:";

    /// <summary>
    /// Represents the prefix for a <i>newrdn</i> line.
    /// </summary>
    public const string PrefixNewRdn = KeywordNewRdn + ":";

    /// <summary>
    /// Represents the prefix for a <i>newsuperior</i> line.
    /// </summary>
    public const string PrefixNewSuperior = KeywordNewSuperior + ":";

    /// <summary>
    /// Represents the prefix for a <i>version-spec</i> line.
    /// </summary>
    public const string PrefixVersionSpec = "version:";
}