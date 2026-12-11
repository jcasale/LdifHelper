using System.Text;

using LdifHelper;

var controlValue = Convert.FromBase64String("MCAEDXBvc3RhbEFkZHJlc3MED3RlbGVwaG9uZU51bWJlcg==");

LdifRecord[] records =
[
    new ChangeAddRecord(
        "CN=Ada Lovelace,OU=users,DC=company,DC=com",
        [],
        [
            new("objectclass", [], "top", false),
            new("objectclass", [], "person", false),
            new("objectclass", [], "organizationalPerson", false),
            new("title", ["lang-en"], "Mathematician and Writer", false)
        ]),
    new ChangeDeleteRecord(
        "CN=Niklaus Wirth,OU=users,DC=company,DC=com",
        [new("1.2.840.113556.1.4.805", true)]),
    new ChangeModifyRecord(
        "CN=Leonardo Pisano Bigollo,OU=users,DC=company,DC=com",
        [
            new("1.3.6.1.1.13.1", true, controlValue),
            new("1.3.6.1.1.13.2", true, controlValue)
        ],
        [
            new ModSpecAddEntry(
                "postaladdress",
                [],
                [
                    new("postaladdress", [], "2400 Fulton St, San Francisco, CA 94118, USA", false)
                ]),
            new ModSpecAddEntry(
                "telephonenumber",
                [],
                [
                    new("telephonenumber", [], "+1 415 555 1234", false),
                    new("telephonenumber", [], "+1 628 555 0000", false)
                ])
        ]),
    new ChangeModDnRecord(
        "CN=Sophie Germain,OU=users,DC=company,DC=com",
        [new("1.3.6.1.1.13.2", false)],
        "CN=Sophie Germain",
        true,
        "OU=admins,DC=company,DC=com")
];

var strictUtf8 = new UTF8Encoding(false, true);
await using var streamWriter = new StreamWriter("output.ldif", false, strictUtf8);
var options = new LdifWriterOptions { FoldLines = false };
await LdifSerializer.SerializeAsync(streamWriter, records, options);