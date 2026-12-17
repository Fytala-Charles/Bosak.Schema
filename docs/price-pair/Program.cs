// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 17 December 2026
// PURPOSE              : Checks operation-scoped amount and currency reads against separate public reads.
// SPECIAL NOTES        : Diagnostic workload tool; local measurements do not establish beta or performance acceptance.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 17-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Xml.Linq;
using System.Xml.Schema;
using Bosak.Schema;
using Bosak.Schema.Example;

try
{
    using var file = JsonDocument.Parse(File.ReadAllBytes(args[0]));
    var plan = file.RootElement;
    int block = int.Parse(args[1], CultureInfo.InvariantCulture);
    var cases = plan.GetProperty("cases").EnumerateArray().ToArray();
    var valid = cases[0].GetProperty("xml").GetString()!;
    var limit = plan.GetProperty("openDocuments").GetInt32();
    var amount = decimal.Parse(plan.GetProperty("amount").GetString()!, CultureInfo.InvariantCulture);
    var options = new NativeSchemaSessionOptions(256, 256, plan.GetProperty("maxStringCharacters").GetInt32(),
        65536, limit, 256, 16, 256, 1024);
    var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
    const string uri = "https://example.test/price.xsd";
    var schema = (string)typeof(PriceExample).GetField("Schema",
        BindingFlags.NonPublic | BindingFlags.Static)!.GetRawConstantValue()!;
    var catalog = new Dictionary<string, string> { [uri] = schema };
    var hash = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(
        File.ReadAllBytes(typeof(NativeSchemaSession).Assembly.Location)));
    if (hash != args[3]) throw new InvalidOperationException("Schema drift");
    using var session = NativeSchemaSession.Create(uri, catalog, options).Value!;
    NativeSchemaDocument Open() => session.Assess(valid, context).Value ?? throw new Exception("Invalid fixture");
    void Verify((NativeScalarValue price, NativeScalarValue currency) pair)
    {
        if (pair.price.Kind != NativeScalarKind.Decimal || pair.currency.Kind != NativeScalarKind.String ||
            decimal.Parse(pair.price.DecimalValue.ToInvariantString(1024), CultureInfo.InvariantCulture) != amount ||
            pair.currency.StringValue != "EUR") throw new Exception("Wrong price");
    }
    foreach (var item in cases.Skip(1))
    {
        var result = session.Assess(item.GetProperty("xml").GetString()!, context);
        using var rejected = result.Value;
        if (rejected != null || result.Outcome.ToString() != "Invalid") throw new Exception("Bad preflight");
    }

    var checks = new List<object>();
    if (block == 0)
    foreach (bool warmed in new[] { false, true })
    foreach (bool recheck in new[] { false, true })
    foreach (int phase in recheck ? new[] { 1, 2, 3 } : new[] { 1, 2 })
    foreach (string kind in new[] { "amount", "currency", "cancel", "dispose" })
    {
        using var owner = Open();
        using var cts = new CancellationTokenSource();
        if (warmed) Verify(owner.ProbePair(recheck, null, default));
        int fired = 0;
        void Hook(int point)
        {
            if (point != phase) return;
            fired++;
            switch (kind)
            {
                case "cancel": cts.Cancel(); break;
                case "dispose": owner.Dispose(); break;
                default: owner.Withdraw(kind == "amount" ? 0 : 1); break;
            }
        }
        string outcome;
        bool retryRefused = false;
        try
        {
            Verify(owner.ProbePair(recheck, Hook, cts.Token));
            outcome = "delivered";
            if (NativeSchemaProvider.Withdrawn != null)
            {
                try { owner.ProbePair(recheck, null, default); }
                catch (ArgumentException e) when (e.Message == "Unissued typed container.")
                { retryRefused = true; }
                if (!retryRefused) throw new Exception("Retry accepted withdrawn container");
            }
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested) { outcome = "cancel"; }
        catch (ObjectDisposedException) when (kind == "dispose") { outcome = "dispose"; }
        catch (ArgumentException e) when (kind is "amount" or "currency") { outcome = e.Message; }
        finally { NativeSchemaProvider.Withdrawn = null; }
        if (fired != 1) throw new Exception("Missed interruption");
        using var fresh = Open();
        Verify(fresh.ProbePair(recheck, null, default));
        checks.Add(new { warmed, recheck, phase, kind, outcome, retryRefused });
    }

    var samples = new List<object>();
    string[] orders = ["012", "120", "201", "210", "102", "021"];
    for (int i = -6; block != 0 && i < 36; i++)
    {
        foreach (var mode in orders[(i + 6 + block) % 6])
        {
            using var owner = Open();
            long before = GC.GetAllocatedBytesForCurrentThread();
            long start = Stopwatch.GetTimestamp();
            var value = mode == '0' ? (owner.ReadRootScalar(), owner.ReadAttribute(0).Value)
                                   : owner.ProbePair(mode == '2', null, default);
            long ticks = Stopwatch.GetTimestamp() - start;
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            Verify(value);
            if (i >= 0) samples.Add(new { i, mode, ticks, bytes });
        }
    }
    File.WriteAllText(args[2], JsonSerializer.Serialize(new { block, hash, checks, samples,
        frequency = Stopwatch.Frequency, runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription }));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
