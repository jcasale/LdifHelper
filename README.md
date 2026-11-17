# LdifHelper

[![NuGet](https://img.shields.io/nuget/v/LdifHelper.svg)](https://www.nuget.org/packages/LdifHelper/) [![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

A library for reading and writing RFC 2849 LDIF files.

## Usage

### Reading

LDIF content is read by passing a `TextReader` to the deserializer, which returns each record as an `LdifRecord`, the abstract base class shared by all record classes.
The deserializer optionally accepts an `LdifReaderOptions` instance to control its behavior.

```csharp
using LdifHelper;

const string content =
    """
    version: 1

    dn: CN=Ada Lovelace,OU=users,DC=company,DC=com
    changetype: add
    objectclass: top
    objectclass: person
    objectclass: organizationalPerson
    title;lang-en: Mathematician and Writer

    dn: CN=Niklaus Wirth,OU=users,DC=company,DC=com
    control: 1.2.840.113556.1.4.805 true
    changetype: delete

    dn: CN=Leonardo Pisano Bigollo,OU=users,DC=company,DC=com
    control: 1.3.6.1.1.13.1 true:: MCAEDXBvc3RhbEFkZHJlc3MED3RlbGVwaG9uZU51bWJlcg==
    control: 1.3.6.1.1.13.2 true:: MCAEDXBvc3RhbEFkZHJlc3MED3RlbGVwaG9uZU51bWJlcg==
    changetype: modify
    add: postaladdress
    postaladdress: 2400 Fulton St, San Francisco, CA 94118, USA
    -
    add: telephonenumber
    telephonenumber: +1 415 555 1234
    telephonenumber: +1 628 555 0000
    -

    dn: CN=Sophie Germain,OU=users,DC=company,DC=com
    control: 1.3.6.1.1.13.2 false
    changetype: modrdn
    newrdn: CN=Sophie Germain
    deleteoldrdn: 1
    newsuperior: OU=admins,DC=company,DC=com

    """;

using var reader = new StringReader(content);

await foreach (var record in LdifSerializer.DeserializeAsyncEnumerable(reader))
{
    Console.WriteLine(record);
}
```

### Writing

LDIF content is written by passing a `TextWriter` and a collection of `LdifRecord` instances to the serializer.
The serializer optionally accepts an `LdifWriterOptions` instance to control its output, such as line folding.

```csharp
using LdifHelper;

using System.Text;

var controlValue = Convert.FromBase64String("MCAEDXBvc3RhbEFkZHJlc3MED3RlbGVwaG9uZU51bWJlcg==");

LdifRecord[] records =
[
    new LdifChangeAddRecord(
        "CN=Ada Lovelace,OU=users,DC=company,DC=com",
        [],
        [
            new LdifAttrvalSpec("objectclass", [], "top", false),
            new LdifAttrvalSpec("objectclass", [], "person", false),
            new LdifAttrvalSpec("objectclass", [], "organizationalPerson", false),
            new LdifAttrvalSpec("title", ["lang-en"], "Mathematician and Writer", false)
        ]),
    new LdifChangeDeleteRecord(
        "CN=Niklaus Wirth,OU=users,DC=company,DC=com",
        [new LdapControl("1.2.840.113556.1.4.805", true)]),
    new LdifChangeModifyRecord(
        "CN=Leonardo Pisano Bigollo,OU=users,DC=company,DC=com",
        [
            new LdapControl("1.3.6.1.1.13.1", true, controlValue),
            new LdapControl("1.3.6.1.1.13.2", true, controlValue)
        ],
        [
            new LdifModSpecAddEntry(
                "postaladdress",
                [],
                [
                    new LdifAttrvalSpec("postaladdress", [], "2400 Fulton St, San Francisco, CA 94118, USA", false)
                ]),
            new LdifModSpecAddEntry(
                "telephonenumber",
                [],
                [
                    new LdifAttrvalSpec("telephonenumber", [], "+1 415 555 1234", false),
                    new LdifAttrvalSpec("telephonenumber", [], "+1 628 555 0000", false)
                ])
        ]),
    new LdifChangeModDnRecord(
        "CN=Sophie Germain,OU=users,DC=company,DC=com",
        [new LdapControl("1.3.6.1.1.13.2", false)],
        "CN=Sophie Germain",
        true,
        "OU=admins,DC=company,DC=com")
];

var strictUtf8 = new UTF8Encoding(false, true);
await using var streamWriter = new StreamWriter("output.ldif", false, strictUtf8);
var options = new LdifWriterOptions { FoldLines = false };
await LdifSerializer.SerializeAsync(streamWriter, records, options);
```

## Notes

* The deserializer optionally accepts `change-add` records without any `attrval-spec` entries, contrary to RFC 2849. This accommodates output from Active Directory's `ldifde.exe` utility when the caller has permission to enumerate an object but lacks permission to read its attributes.
* The deserializer accepts unsafe plain-text values that the serializer encodes as Base64 when written.
* The deserializer treats a bare CR as a line break, which is less restrictive than RFC 2849, where `SEP` permits only CRLF or LF.
* The deserializer identifies values represented as URLs but does not attempt to retrieve their contents.
* The deserializer accepts unsafe URLs due to ambiguities in RFC 2849 regarding URL syntax.
* The deserializer silently interprets an `ldif-change-record` in an `ldif-content` file as an `ldif-attrval-record`. RFC 2849 specifies that a file contains either entries or changes, "but not both." If the first record does not contain `changetype:`, the file is interpreted as `ldif-content`. Subsequent `changetype:` lines are treated as attributes named `changetype`, with values such as `add`, `delete`, `modify`, or `moddn`. The reverse combination produces an error, resulting in asymmetric validation. Neither RFC 2849 nor RFC 4512 prohibits an LDAP directory server from defining an attribute named `changetype`. Consequently, the deserializer must make an assumption when parsing begins.
* The serializer does not preserve round-trip fidelity for `modrdn` and `moddn` records. Both deserialize into the same record type and are subsequently serialized as `moddn`.
* The API accepts only `TextReader` and `TextWriter`, relying on the caller to enforce strict UTF-8 decoding. It cannot detect when invalid UTF-8 sequences have been silently replaced with `U+FFFD`.
* The change-modify record requires attribute-value lines to match the attribute name and options specified by the corresponding mod-spec, which is more restrictive than RFC 2849.
