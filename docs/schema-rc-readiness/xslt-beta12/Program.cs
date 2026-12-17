// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Compares native catalog assessment with strict XSLT validation on signed beta.12.
// SPECIAL NOTES        : Diagnostic workload tool; local measurements do not establish beta or performance acceptance.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 16-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Diagnostics;
using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;
using Bosak.XPath.Providers.Xml;

try
{
    var plan = JsonDocument.Parse(File.ReadAllBytes(args[0])).RootElement;
    var lane = args[1];
    var profile = plan.GetProperty("profile");
    var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536,
        profile.GetProperty("openDocuments").GetInt32(), 256, 16, 256, 1024);
    var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
    var results = new List<object>();
    var measures = new List<object>();
    var repeat = profile.GetProperty("repetitions").GetInt32();
    const string root = "https://example.test/main.xsd";

    T Measure<T>(string phase, Func<T> operation)
    {
        GC.Collect();
        long before = GC.GetTotalMemory(true);
        long allocated = GC.GetTotalAllocatedBytes(true);
        long start = Stopwatch.GetTimestamp();
        T value = operation();
        double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        long bytes = GC.GetTotalAllocatedBytes(true) - allocated;
        long live = GC.GetTotalMemory(true);
        measures.Add(new { phase, ms, bytes, before, live });
        GC.KeepAlive(value);
        return value;
    }

    foreach (var trial in plan.GetProperty("cases").EnumerateArray())
    {
        string Field(string key) => trial.GetProperty(key).GetString()!;
        string id = Field("id"), xml = Field("xml");
        var catalog = new Dictionary<string, string> { [root] = plan.GetProperty("root").GetString()! };
        if (plan.GetProperty("members").TryGetProperty(Field("member"), out var member))
            catalog.Add("https://example.test/items.xsd", member.GetString()!);

        void Record(string phase, string actual, object details)
        {
            string expected = Field(lane == "xslt" ? "xslt" : "native");
            results.Add(new { id, phase, actual, expected, match = actual == expected, details });
        }

        void Native<T, U>(Func<NativeSchemaResult<T>> create, Func<T, NativeSchemaResult<U>> assess)
            where T : class, IDisposable where U : class, IDisposable
        {
            var compiled = id == "valid" ? Measure("compile", create) : create();
            using var session = compiled.Value;
            if (session is null)
            {
                Record("compile", "Compile" + compiled.Outcome, compiled.Diagnostics);
                return;
            }
            var assessment = assess(session);
            Record("assess", assessment.Outcome.ToString(), assessment.Diagnostics);
            assessment.Value?.Dispose();
            if (id != "valid" || assessment.Outcome != NativeSchemaOutcome.Valid) return;
            Measure("reuse", () =>
            {
                for (int i = 0; i < repeat; i++)
                {
                    using var value = assess(session).Value ?? throw new InvalidOperationException("Reuse failed");
                }
                return repeat;
            });
            var held = Measure("retain", () => assess(session).Value!);
            ArgumentNullException.ThrowIfNull(held);
            void Check(string key)
            {
                NativeSchemaResult<U> response;
                try { response = assess(session); }
                catch (InvalidOperationException error) when (key == "heldSecond")
                {
                    results.Add(new { id = key, phase = "assess", expected = profile.GetProperty(key).GetString(),
                        actual = error.GetType().Name, match = false, details = error.Message });
                    return;
                }
                using var owner = response.Value;
                string expected = profile.GetProperty(key).GetString()!;
                string actual = response.Outcome.ToString();
                results.Add(new { id = key, phase = "assess", expected, actual, match = expected == actual,
                    details = response.Diagnostics });
            }
            try { Check("heldSecond"); }
            finally { Measure("dispose", () => { held.Dispose(); return true; }); }
            Check("afterDispose");
        }

        if (lane == "scalar")
            Native<NativeSchemaSession, NativeSchemaDocument>(() => NativeSchemaSession.Create(root, catalog, options),
                s => s.Assess(xml, context));
        else if (lane == "node")
            Native<NativeSchemaNodeDataSession, NativeSchemaNodeDataDocument>(() => NativeSchemaNodeDataSession.Create(root, catalog, options),
                s => s.Assess(xml, context));
        else if (lane == "xslt")
        {
            var folder = Directory.CreateTempSubdirectory("schema-review-");
            try
            {
                foreach (var pair in catalog)
                    File.WriteAllText(Path.Combine(folder.FullName, Path.GetFileName(pair.Key)), pair.Value);
                var compiler = SchemaAwareXslt.CreateRestrictedCompiler(folder.FullName, trial.GetProperty("limit").GetInt32());
                var policy = compiler.ResourcePolicy!;
                object Trace() => policy.Receipts.Select(r => new { file = Path.GetFileName(r.RequestedUri),
                    outcome = r.Outcome.ToString() }).ToArray();
                var phase = "compile";
                var input = XDocumentNode.Wrap(XDocument.Parse(xml));
                try
                {
                    var uri = new Uri(Path.Combine(folder.FullName, "main.xsl")).AbsoluteUri;
                    var style = plan.GetProperty("stylesheet").GetString()!;
                    var executable = id == "valid" ? Measure("compile", () => compiler.Compile(style, uri)) : compiler.Compile(style, uri);
                    phase = "transform";
                    string Copy() => executable.TransformToString(input);
                    var output = Copy();
                    Record(phase, XNode.DeepEquals(XDocument.Parse(output), XDocument.Parse(xml)) ? "Valid" : "Changed",
                        new { trace = Trace(), output });
                    if (id == "valid")
                        Measure("reuse", () => Enumerable.Range(0, repeat).All(_ => Copy() == output)
                            ? repeat : throw new InvalidOperationException("Output changed"));
                }
                catch (Exception e)
                {
                    var denied = policy.Receipts.Any(r => r.Outcome.ToString() == "Denied" && Path.GetFileName(r.RequestedUri) == "items.xsd");
                    var overLimit = catalog.Values.Any(text => System.Text.Encoding.UTF8.GetByteCount(text) > trial.GetProperty("limit").GetInt32());
                    Record(phase, denied && overLimit ? "Denied" : phase == "compile" ? "CompileError" : "TransformError",
                        new { trace = Trace(), type = e.GetType().Name, message = e.Message.Replace(folder.FullName, "[catalog]").Replace(new Uri(folder.FullName).AbsoluteUri, "[catalog]") });
                }
            }
            finally { folder.Delete(true); }
        }
        else throw new ArgumentException("Expected scalar, node or xslt");
    }
    File.WriteAllText(args[2], JsonSerializer.Serialize(new { lane, results, measures },
        new JsonSerializerOptions { WriteIndented = true, Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() } }));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
