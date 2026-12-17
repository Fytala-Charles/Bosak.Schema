// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 17 December 2026
// PURPOSE              : Compares initial and repeated reads with the same signed-package consumer.
// SPECIAL NOTES        : Local performance diagnostic for native ownership scans.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 17-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Bosak.Schema;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;

internal static class SharedRead
{
    private sealed record Observation(long Ticks, long Bytes, int Collections, int Value);
    private sealed record Input(string Id, string Member, string Xml, string Invalid, int Expected, ImmutableArray<int> Path);

    private static void Check(bool ok, string id)
    {
        if (!ok) throw new InvalidOperationException(id);
    }

    private static int Main(string[] args)
    {
        try
        {
            string schemaHash = Convert.ToHexStringLower(SHA256.HashData(
                File.ReadAllBytes(typeof(NativeSchemaSession).Assembly.Location)));
            Check(schemaHash == args[3], "Schema identity mismatch");
            using var plan = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(args[0], "xslt-beta12", "plan.json")));
            const string choice = """
                <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
                  <xs:complexType name="Quantity"><xs:choice minOccurs="0" maxOccurs="1">
                    <xs:element name="bundle" type="xs:int"/>
                    <xs:element name="item" type="xs:int"/>
                  </xs:choice></xs:complexType>
                </xs:schema>
                """;
            const string branch = "<quantity><bundle>2</bundle></quantity>";
            var integer = plan.RootElement.GetProperty("cases").EnumerateArray().Single(
                row => row.GetProperty("id").GetString() == "valid").GetProperty("xml").GetString()!;
            Input[] inputs = [
                new("root", plan.RootElement.GetProperty("members").GetProperty("int").GetString()!,
                    integer, "<quantity>0</quantity>", 17, []),
                new("item", choice, "<quantity><item>1</item></quantity>",
                    "<quantity><item>bad</item></quantity>", 1, [0])
            ];
            if (args[2] == "reverse") Array.Reverse(inputs);
            const string root = "https://example.test/main.xsd";
            var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
            var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 16, 256, 16, 256, 1024);
            var catalog = new Dictionary<string, string> { [root] = plan.RootElement.GetProperty("root").GetString()! };
            object results = args[1] == "scalar"
                ? Run<NativeSchemaSession, NativeSchemaDocument>(inputs, catalog, branch,
                    () => NativeSchemaSession.Create(root, catalog, options).Value!,
                    (s, x) => s.Assess(x, context), (doc, path) => path.IsEmpty ? doc.ReadRootScalar() : doc.ReadScalar(0))
                : Run<NativeSchemaNodeDataSession, NativeSchemaNodeDataDocument>(inputs, catalog, branch,
                    () => NativeSchemaNodeDataSession.Create(root, catalog, options).Value!,
                    (s, x) => s.Assess(x, context), (doc, path) => doc.ReadElement(path));
            Console.WriteLine(JsonSerializer.Serialize(new { lane = args[1], schemaHash, results,
                runtime = RuntimeInformation.FrameworkDescription, cpu = RuntimeInformation.ProcessArchitecture.ToString(),
                frequency = Stopwatch.Frequency }));
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    private static object Run<S,D>(Input[] inputs, Dictionary<string,string> catalog, string branch,
        Func<S> create, Func<S,string,NativeSchemaResult<D>> assess, Func<D,ImmutableArray<int>,NativeScalarValue> read)
        where S : class, IDisposable where D : class, IDisposable
    {
        S Open(Input input)
        {
            catalog["https://example.test/items.xsd"] = input.Member;
            return create() ?? throw new InvalidOperationException(input.Id + " compile");
        }
        var preflight = new Dictionary<string,string>();
        foreach (var input in inputs)
        {
            using var session = Open(input);
            var bad = assess(session, input.Invalid);
            Check(bad.Outcome == NativeSchemaOutcome.Invalid && bad.Value is null, input.Id + " negative");
            preflight[input.Id + "-negative"] = bad.Outcome.ToString();
            void Verify(string name, string x, int number)
            {
                using var owner = assess(session, x).Value ?? throw new InvalidOperationException(name);
                var value = read(owner, input.Path);
                Check(value.IntegerValue == number, name);
                preflight[name] = value.IntegerValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            Verify(input.Id, input.Xml, input.Expected);
            if (input.Id == "item") Verify("branch", branch, 2);
        }

        var rows = new List<object>();
        foreach (var input in inputs)
        {
            using var session = Open(input);
            Observation Measure(D doc)
            {
                int gc = GC.CollectionCount(0);
                long before = GC.GetAllocatedBytesForCurrentThread();
                long start = Stopwatch.GetTimestamp();
                var result = read(doc, input.Path);
                long elapsed = Stopwatch.GetTimestamp() - start;
                long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
                int collections = GC.CollectionCount(0) - gc;
                Check(result.IntegerValue == input.Expected, input.Id + " timed read");
                return new(elapsed, bytes, collections, (int)result.IntegerValue);
            }
            var samples = new List<object>();
            for (int i = -2; i < 7; i++)
            {
                using var owner = assess(session, input.Xml).Value ?? throw new InvalidOperationException(input.Id);
                var initial = Measure(owner);
                var repeat = Measure(owner);
                if (i >= 0) samples.Add(new { initial, repeat });
            }
            rows.Add(new { input.Id, samples });
        }
        return new { preflight, rows };
    }
}
