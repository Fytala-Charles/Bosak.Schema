// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Measures the public price example and both native sessions on signed beta.12.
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
    var lane = args[1];
    var cases = plan.GetProperty("cases").EnumerateArray().ToArray();
    var valid = cases[0].GetProperty("xml").GetString()!;
    var limit = plan.GetProperty("openDocuments").GetInt32();
    var amount = decimal.Parse(plan.GetProperty("amount").GetString()!, CultureInfo.InvariantCulture);
    var total = decimal.Parse(plan.GetProperty("total").GetString()!, CultureInfo.InvariantCulture);
    var options = new NativeSchemaSessionOptions(256, 256, plan.GetProperty("maxStringCharacters").GetInt32(),
        65536, limit, 256, 16, 256, 1024);
    var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
    const string uri = "https://example.test/price.xsd";
    var schema = (string)typeof(PriceExample).GetField("Schema",
        BindingFlags.NonPublic | BindingFlags.Static)!.GetRawConstantValue()!;
    var catalog = new Dictionary<string, string> { [uri] = schema };
    var outcomes = new List<object>();
    var measures = new List<object>();

    void Measure(string stage, int count, int padding, Action action)
    {
        long before = GC.GetTotalMemory(true);
        long startBytes = GC.GetTotalAllocatedBytes(true);
        long start = Stopwatch.GetTimestamp();
        action();
        double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        long allocated = GC.GetTotalAllocatedBytes(true) - startBytes;
        long live = GC.GetTotalMemory(true);
        measures.Add(new { stage, count, padding, ms, allocated, before, live });
    }

    void Exercise(Func<string, string> run)
    {
        foreach (var item in cases)
        {
            string id = item.GetProperty("id").GetString()!;
            string xml = item.GetProperty("xml").GetString()!;
            string actual = run(xml);
            outcomes.Add(new { id, actual, expected = item.GetProperty("expected").GetString() });
        }
        foreach (int padding in plan.GetProperty("padding").Deserialize<int[]>()!)
        {
            var xml = padding == 0 ? valid : "<!--" + new string('x', padding) + "-->" + valid;
            foreach (int n in plan.GetProperty("counts").Deserialize<int[]>()!)
            {
                Measure("batch", n, padding, () =>
                {
                    for (int i = 0; i < n; i++)
                        if (run(xml) != "Valid") throw new InvalidOperationException("Batch validation failed");
                });
            }
        }
    }

    string Transform(string xml)
    {
        var input = XDocument.Parse(xml);
        var original = input.ToString(SaveOptions.DisableFormatting);
        try
        {
            var output = XElement.Parse(PriceExample.Transform(input));
            if ((string?)output.Attribute("declared-type") != "true" ||
                (string?)output.Attribute("atomic-decimal") != "true" ||
                (decimal?)output.Attribute("amount") != amount || (decimal?)output.Attribute("total") != total)
                throw new InvalidOperationException("Typed result mismatch");
            return "Valid";
        }
        catch (Exception e) when (e.Message.StartsWith("XTTE1510:", StringComparison.Ordinal))
        {
            return "XTTE1510";
        }
        finally
        {
            if (input.ToString(SaveOptions.DisableFormatting) != original || input.Root!.GetSchemaInfo() != null)
                throw new InvalidOperationException("Caller tree changed");
        }
    }

    void Native<T, U>(Func<NativeSchemaResult<T>> create, Func<T, string, NativeSchemaResult<U>> assess,
        Func<U, NativeScalarValue> readPrice, Func<U, NativeScalarValue> readCurrency)
        where T : class, IDisposable where U : class, IDisposable
    {
        NativeSchemaResult<T>? compiled = null;
        T? session = null;
        string Run(string xml)
        {
            var result = assess(session!, xml);
            using var document = result.Value;
            if (document is null) return result.Outcome.ToString();
            var price = readPrice(document);
            var currency = readCurrency(document);
            if (price.Kind != NativeScalarKind.Decimal || currency.Kind != NativeScalarKind.String ||
                decimal.Parse(price.DecimalValue.ToInvariantString(1024), CultureInfo.InvariantCulture) != amount ||
                currency.StringValue != "EUR") throw new InvalidOperationException("Native value mismatch");
            return result.Outcome.ToString();
        }

        try
        {
            Measure("first", 1, 0, () =>
            {
                compiled = create();
                session = compiled.Value;
                if (session != null && Run(valid) != "Valid") throw new InvalidOperationException("First assessment failed");
            });
            outcomes.Add(new { id = "compile", actual = compiled!.Outcome.ToString(), compiled.Diagnostics });
            if (session == null) return;
            Exercise(Run);
            // Isolate typed reads on one retained document from admission and disposal.
            Measure("assessOnly", 8, 0, () =>
            {
                for (int i = 0; i < 8; i++)
                {
                    using var value = assess(session, valid).Value ?? throw new InvalidOperationException("Admission failed");
                }
            });
            using (var heldValue = assess(session, valid).Value ?? throw new InvalidOperationException("Admission failed"))
            {
                Measure("priceRead", 8, 0, () =>
                {
                    for (int i = 0; i < 8; i++)
                        if (readPrice(heldValue).Kind != NativeScalarKind.Decimal) throw new InvalidOperationException("Price type changed");
                });
                Measure("currencyRead", 8, 0, () =>
                {
                    for (int i = 0; i < 8; i++)
                        if (readCurrency(heldValue).StringValue != "EUR") throw new InvalidOperationException("Currency changed");
                });
            }
            foreach (int padding in plan.GetProperty("padding").Deserialize<int[]>()!)
            {
                var xml = padding == 0 ? valid : "<!--" + new string('x', padding) + "-->" + valid;
                var held = new List<U>(limit);
                try
                {
                    Measure("retain", limit, padding, () =>
                    {
                        for (int i = 0; i < limit; i++)
                            held.Add(assess(session, xml).Value ?? throw new InvalidOperationException("Early refusal"));
                    });
                    string boundary;
                    try { boundary = Run(xml); }
                    catch (InvalidOperationException e) when (e.Message == "Snapshot admission limit reached.")
                    {
                        boundary = nameof(InvalidOperationException);
                    }
                    outcomes.Add(new { id = "capacity", padding, actual = boundary });
                }
                finally
                {
                    Measure("release", held.Count, padding, () =>
                    {
                        foreach (var value in held) value.Dispose();
                        held.Clear();
                    });
                }
                outcomes.Add(new { id = "recovery", padding, actual = Run(xml) });
            }
        }
        finally { session?.Dispose(); }
    }

    switch (lane)
    {
        case "xslt":
            Measure("first", 1, 0, () =>
            {
                if (Transform(valid) != "Valid") throw new InvalidOperationException("First transform failed");
            });
            Exercise(Transform);
            break;
        case "scalar":
            Native<NativeSchemaSession, NativeSchemaDocument>(() => NativeSchemaSession.Create(uri, catalog, options),
                (s, xml) => s.Assess(xml, context), doc => doc.ReadRootScalar(), doc => doc.ReadAttribute(0).Value);
            break;
        case "node":
            Native<NativeSchemaNodeDataSession, NativeSchemaNodeDataDocument>(() => NativeSchemaNodeDataSession.Create(uri, catalog, options),
                (s, xml) => s.Assess(xml, context), doc => doc.ReadElement([]), doc => doc.ReadAttribute([], "", "currency"));
            break;
        default: throw new ArgumentException("Expected xslt, scalar or node");
    }
    File.WriteAllText(args[2], JsonSerializer.Serialize(new { lane, outcomes, measures }));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
