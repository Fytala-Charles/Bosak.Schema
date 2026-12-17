// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Measures checked price reads as unrelated sibling count increases.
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
using System.Reflection;
using System.Text.Json;
using Bosak.Schema;
using Bosak.Schema.Example;

try
{
    var plan = JsonDocument.Parse(File.ReadAllBytes(args[0])).RootElement;
    var xml = plan.GetProperty("cases")[0].GetProperty("xml").GetString()!;
    var schema = (string)typeof(PriceExample).GetField("Schema", BindingFlags.NonPublic | BindingFlags.Static)!
        .GetRawConstantValue()!;
    schema = schema.Replace("""<xs:element name="price" type="p:PriceType"/>""", """
        <xs:element name="order"><xs:complexType><xs:sequence>
          <xs:element name="price" type="p:PriceType"/>
          <xs:element name="extra" type="xs:decimal" minOccurs="0" maxOccurs="12"/>
        </xs:sequence></xs:complexType></xs:element>
        """);
    const string uri = "https://example.test/price.xsd";
    var catalog = new Dictionary<string, string> { [uri] = schema };
    var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 1, 256, 16, 256, 1024);
    var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
    using var process = Process.GetCurrentProcess();
    var runtime = Assembly.Load("Bosak.XPath.Runtime");
    var fields = runtime.GetType("Bosak.XPath.Runtime.Vm.ReviewCounts")?.GetFields(
        BindingFlags.NonPublic | BindingFlags.Static) ?? [];
    bool counted = args[1] == "counted";
    if (counted != (fields.Length != 0)) throw new InvalidOperationException("Runtime identity mismatch");
    int siblings = 0;
    var rows = new List<object>();

    void Measure(string lane, string action, int n, Action operation)
    {
        operation();
        foreach (var field in fields) field.SetValue(null, 0L);
        var cpu = process.TotalProcessorTime;
        var contentions = Monitor.LockContentionCount;
        var bytes = GC.GetAllocatedBytesForCurrentThread();
        var start = Stopwatch.GetTimestamp();
        for (int i = 0; i < n; i++) operation();
        var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        var allocated = GC.GetAllocatedBytesForCurrentThread() - bytes;
        var waits = Monitor.LockContentionCount - contentions;
        var cpuMs = (process.TotalProcessorTime - cpu).TotalMilliseconds;
        var counts = fields.ToDictionary(f => f.Name, f => (long)f.GetValue(null)!);
        if (counted) rows.Add(new { siblings, lane, action, n, counts });
        else rows.Add(new { siblings, lane, action, n, elapsed, cpuMs, allocated, waits });
    }

    void Probe<T>(string lane, Func<string, (NativeSchemaOutcome Status, T? Value)> assess,
        Func<T, NativeScalarValue> amount, Func<T, NativeScalarValue> currency) where T : class, IDisposable
    {
        string input = "<order xmlns='urn:bosak:example:prices'>" + xml +
            string.Concat(Enumerable.Repeat("<extra>7</extra>", siblings)) + "</order>";
        foreach (string invalid in new[] { input.Replace(" currency='EUR'", ""),
            input.Replace("</order>", "<extra>bad</extra></order>") })
        {
            var refusal = assess(invalid);
            using var unexpected = refusal.Value;
            if (refusal.Status != NativeSchemaOutcome.Invalid || unexpected != null)
                throw new InvalidOperationException("Invalid input accepted: " + refusal.Status);
        }
        T Open()
        {
            var result = assess(input);
            if (result.Status != NativeSchemaOutcome.Valid || result.Value == null)
                throw new InvalidOperationException("Assessment " + result.Status + ": " + siblings);
            return result.Value;
        }
        void Read(T owner)
        {
            var value = amount(owner);
            if (value.Kind != NativeScalarKind.Decimal ||
                decimal.Parse(value.DecimalValue.ToInvariantString(1024), System.Globalization.CultureInfo.InvariantCulture) != 12.50m ||
                currency(owner).StringValue != "EUR")
                throw new InvalidOperationException("Wrong price");
        }
        Measure(lane, "assessment", counted ? 1 : 500, () => Open().Dispose());
        Measure(lane, "full", counted ? 1 : 3, () => { using var owner = Open(); Read(owner); });
        using var retained = Open();
        Measure(lane, "retained", counted ? 1 : 3, () => Read(retained));
    }

    var s = NativeSchemaSession.Create(uri, catalog, options);
    var n = NativeSchemaNodeDataSession.Create(uri, catalog, options);
    using var scalar = s.Value;
    using var node = n.Value;
    if (scalar == null || node == null)
        throw new InvalidOperationException("Compile: " + JsonSerializer.Serialize(s.Diagnostics));
    int[][] orders = [[0, 1, 12, 4], [1, 4, 0, 12], [4, 12, 1, 0], [12, 0, 4, 1]];
    foreach (int size in orders[counted ? 0 : int.Parse(args[1])])
    {
        siblings = size;
        Probe<NativeSchemaDocument>("scalar", text => { var a = scalar.Assess(text, context); return (a.Outcome, a.Value); },
            doc => doc.ReadScalar(0), doc => doc.ReadDescendantAttribute(0).Value);
        Probe<NativeSchemaNodeDataDocument>("node", text => { var a = node.Assess(text, context); return (a.Outcome, a.Value); },
            doc => doc.ReadElement([0]), doc => doc.ReadAttribute([0], "", "currency"));
    }
    File.WriteAllText(args[2], JsonSerializer.Serialize(new { runtime = Environment.Version.ToString(), rows }));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
