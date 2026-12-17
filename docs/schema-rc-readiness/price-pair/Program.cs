// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Checks ownership and timing for a bounded element and attribute pair.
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
    var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
    string other = xml.Replace("EUR", "USD").Replace("12.50", "3.75");
    bool instrument = args[1] == "instrument";
    int runs = 0;
    if (instrument) AppContext.SetData("Pair.Run", (Action)(() => runs++));
    NativeSchemaNodeDataSession Create(int cache = 2, int atoms = 2) =>
        NativeSchemaNodeDataSession.Create(uri, catalog,
            new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, cache, atoms, 256, 1024)).Value!;
    void Require(bool ok, string check)
    {
        if (!ok) throw new InvalidOperationException(check);
    }
    void Reject<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new InvalidOperationException("Expected " + typeof(T).Name);
    }
    void Verify((NativeScalarValue Element, NativeScalarValue Attribute) pair, bool usd = false)
    {
        Require(pair.Element.Kind == NativeScalarKind.Decimal &&
            decimal.Parse(pair.Element.DecimalValue.ToInvariantString(1024),
                System.Globalization.CultureInfo.InvariantCulture) == (usd ? 3.75m : 12.50m) &&
            pair.Attribute.StringValue == (usd ? "USD" : "EUR"), "Wrong owner or value");
    }
    using var session = Create();
    foreach (var item in plan.GetProperty("cases").EnumerateArray().Skip(1))
    {
        var result = session.Assess(item.GetProperty("xml").GetString()!, context);
        Require(result.Outcome == NativeSchemaOutcome.Invalid && result.Value == null, "Invalid owner");
    }
    using var doc = session.Assess(xml, context).Value!;
    using var neighbor = session.Assess(other, context).Value!;
    runs = 0;
    Verify((doc.ReadElement([]), doc.ReadAttribute([], "", "currency")));
    int separate = runs;
    runs = 0;
    var detached = neighbor.ReadElementWithAttribute([], "", "currency");
    Verify(detached, true);
    int paired = runs;
    Require(separate == (instrument ? 2 : 0) && paired == (instrument ? 1 : 0), "Run counts");
    runs = 0;
    Reject<ArgumentException>(() => doc.ReadElementWithAttribute([], "", "missing"));
    Reject<ArgumentException>(() => doc.ReadElementWithAttribute([], "urn:other", "currency"));
    Reject<ArgumentException>(() => doc.ReadElementWithAttribute([], "", "bad:name"));
    Reject<ArgumentException>(() => doc.ReadElementWithAttribute(default, "", "currency"));
    Reject<ArgumentOutOfRangeException>(() => doc.ReadElementWithAttribute([0], "", "currency"));
    Reject<OperationCanceledException>(() => doc.ReadElementWithAttribute([], "", "currency", new(true)));
    Require(runs == 0, "Early rejection");
    if (instrument)
    {
        using var stop = new CancellationTokenSource();
        AppContext.SetData("Pair.Between", (Action)(() =>
        {
            Reject<NotSupportedException>(() => doc.ReadElement([]));
            stop.Cancel();
        }));
        try { Reject<OperationCanceledException>(() => doc.ReadElementWithAttribute([], "", "currency", stop.Token)); }
        finally { AppContext.SetData("Pair.Between", null); }
        Require(stop.IsCancellationRequested && runs == 1, "Between reads");
    }
    Verify(doc.ReadElementWithAttribute([], "", "currency"));
    neighbor.Dispose();
    Reject<ObjectDisposedException>(() => neighbor.ReadElementWithAttribute([], "", "currency"));
    Verify(doc.ReadElementWithAttribute([], "", "currency"));
    session.Dispose();
    Reject<ObjectDisposedException>(() => doc.ReadElementWithAttribute([], "", "currency"));
    Verify(detached, true);
    using (var limited = Create(atoms: 1))
    using (var one = limited.Assess(xml, context).Value!)
    {
        runs = 0;
        Reject<NotSupportedException>(() => one.ReadElementWithAttribute([], "", "currency"));
        Require(runs == 0, "Result budget");
        Verify((one.ReadElement([]), one.ReadAttribute([], "", "currency")));
    }
    using (var limited = Create(cache: 1))
    using (var one = limited.Assess(xml, context).Value!)
    {
        Reject<NotSupportedException>(() => one.ReadElementWithAttribute([], "", "currency"));
        Require(one.ReadElement([]).Kind == NativeScalarKind.Decimal, "First cache slot");
        Reject<NotSupportedException>(() => one.ReadAttribute([], "", "currency"));
    }

    var rows = new List<object>();
    if (!instrument)
    {
        using var timing = Create();
        void Run(bool pair, int n)
        {
            for (int i = 0; i < n; i++)
            {
                bool usd = i % 2 == 1;
                using var owner = timing.Assess(usd ? other : xml, context).Value!;
                Verify(pair ? owner.ReadElementWithAttribute([], "", "currency")
                    : (owner.ReadElement([]), owner.ReadAttribute([], "", "currency")), usd);
            }
        }
        bool first = args[1] == "pair";
        Run(first, 2);
        Run(!first, 2);
        foreach (bool pair in new[] { first, !first })
        {
            long start = Stopwatch.GetTimestamp();
            long before = GC.GetAllocatedBytesForCurrentThread();
            Run(pair, 8);
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            rows.Add(new { pair, bytes, ms });
        }
    }
    Console.WriteLine(JsonSerializer.Serialize(new { instrument, separate, paired, rows }));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
