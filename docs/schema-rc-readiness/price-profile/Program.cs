// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Measures retained price reads and diagnostic runtime method counts.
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
    const string uri = "https://example.test/price.xsd";
    var catalog = new Dictionary<string, string> { [uri] = schema };
    var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 8, 256, 16, 256, 1024);
    var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
    using var process = Process.GetCurrentProcess();
    var runtime = Assembly.Load("Bosak.XPath.Runtime");
    var fields = runtime.GetType("Bosak.XPath.Runtime.Vm.ReviewCounts")?.GetFields(
        BindingFlags.NonPublic | BindingFlags.Static) ?? [];
    bool counted = args[1] == "counted";
    if (counted != (fields.Length != 0)) throw new InvalidOperationException("Runtime identity mismatch");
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
        if (counted) rows.Add(new { lane, action, n, counts });
        else rows.Add(new { lane, action, n, elapsed, cpuMs, allocated, waits });
    }

    void Probe<T>(string lane, Func<T> open, Func<T, NativeScalarValue> amount, Func<T, NativeScalarValue> currency)
        where T : IDisposable
    {
        Measure(lane, "assessment", counted ? 1 : 1000, () => open().Dispose());
        using var held = open();
        Measure(lane, "amount", counted ? 1 : 12, () =>
        {
            var value = amount(held);
            if (value.Kind != NativeScalarKind.Decimal ||
                decimal.Parse(value.DecimalValue.ToInvariantString(1024), System.Globalization.CultureInfo.InvariantCulture) != 12.50m)
                throw new InvalidOperationException("Price changed");
        });
        Measure(lane, "currency", counted ? 1 : 12, () =>
        {
            if (currency(held).StringValue != "EUR") throw new InvalidOperationException("Currency changed");
        });
    }

    if (!counted)
    {
        var gate = new object();
        int entered = 0;
        Measure("control", "monitor", 1_000_000, () => { lock (gate) entered++; });
        if (entered != 1_000_001) throw new InvalidOperationException("Control mismatch");
    }
    using var scalar = NativeSchemaSession.Create(uri, catalog, options).Value!;
    using var node = NativeSchemaNodeDataSession.Create(uri, catalog, options).Value!;
    Probe("scalar", () => scalar.Assess(xml, context).Value!, doc => doc.ReadRootScalar(), doc => doc.ReadAttribute(0).Value);
    Probe("node", () => node.Assess(xml, context).Value!, doc => doc.ReadElement([]), doc => doc.ReadAttribute([], "", "currency"));
    File.WriteAllText(args[2], JsonSerializer.Serialize(new { runtime = Environment.Version.ToString(), rows }));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
