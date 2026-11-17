using System.Text;

using LdifHelper;

var strictUtf8 = new UTF8Encoding(false, true);
using var streamReader = new StreamReader("input.ldif", strictUtf8, false);

await foreach (var record in LdifSerializer.DeserializeAsyncEnumerable(streamReader))
{
    Console.WriteLine(record);
}