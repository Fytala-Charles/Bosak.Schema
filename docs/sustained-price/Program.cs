// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 17 December 2026
// PURPOSE              : Measures sustained price processing and per-field costs on the pinned Schema build.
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
    var hash = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(
        File.ReadAllBytes(typeof(NativeSchemaSession).Assembly.Location)));
    if (hash != args[3]) throw new InvalidOperationException("Schema drift");
    var outcomes = new List<string>();
    var batches = new List<object>();
    var sizes = plan.GetProperty("padding").Deserialize<int[]>()!;
    var inputs = sizes.Select(n => n == 0 ? valid : "<!--" + new string('x', n) + "-->" + valid).ToArray();
    long setup = 0;
    long first = 0;
    static long Now() => Stopwatch.GetTimestamp();

    void Exercise(Func<string, string> preflight, Func<string, Sample> measure)
    {
        foreach (var item in cases)
        {
            var start = Now();
            var actual = preflight(item.GetProperty("xml").GetString()!);
            if (outcomes.Count == 0) first = Now() - start;
            var expected = item.GetProperty("expected").GetString();
            if (lane == "xslt" && expected == "Invalid") expected = "XTTE1510";
            if (actual != expected) throw new InvalidOperationException(item.GetProperty("id").GetString());
            outcomes.Add(actual);
        }
        for (int i = 0; i < 16; i++) measure(inputs[i % 2]);
        foreach (var index in args[4] == "reverse" ? new[] {1, 0, 0, 1} : new[] {0, 1, 1, 0})
        {
            var xml = inputs[index];
            var samples = new Sample[32];
            int gc = GC.CollectionCount(0);
            long start = Now();
            for (int i = 0; i < samples.Length; i++) samples[i] = measure(xml);
            long elapsed = Now() - start;
            batches.Add(new { padding = sizes[index], elapsed, collections = GC.CollectionCount(0) - gc, samples });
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
        long start = Now();
        using var session = create().Value ?? throw new InvalidOperationException("Session creation failed");
        setup = Now() - start;
        void Verify(NativeScalarValue price, NativeScalarValue currency)
        {
            if (price.Kind != NativeScalarKind.Decimal || currency.Kind != NativeScalarKind.String ||
                decimal.Parse(price.DecimalValue.ToInvariantString(1024), CultureInfo.InvariantCulture) != amount ||
                currency.StringValue != "EUR") throw new InvalidOperationException("Native value mismatch");
        }
        string Preflight(string xml)
        {
            var result = assess(session, xml);
            using var doc = result.Value;
            if (doc != null) Verify(readPrice(doc), readCurrency(doc));
            else if (result.Outcome.ToString() != "Invalid") throw new InvalidOperationException("Missing document");
            if (doc != null && result.Outcome.ToString() != "Valid") throw new InvalidOperationException("Unexpected document");
            return result.Outcome.ToString();
        }
        Sample Measure(string xml)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            long a = Now();
            long b, c, d;
            using (var doc = assess(session, xml).Value ?? throw new InvalidOperationException("Admission failed"))
            {
                b = Now();
                var price = readPrice(doc);
                c = Now();
                var currency = readCurrency(doc);
                d = Now();
                Verify(price, currency);
            }
            return new(Now() - a, GC.GetAllocatedBytesForCurrentThread() - before, b - a, c - b, d - c);
        }
        Exercise(Preflight, Measure);
    }

    switch (lane)
    {
        case "xslt":
            Exercise(Transform, xml =>
            {
                long before = GC.GetAllocatedBytesForCurrentThread();
                long start = Now();
                if (Transform(xml) != "Valid") throw new InvalidOperationException("Transform failed");
                return new(Now() - start, GC.GetAllocatedBytesForCurrentThread() - before, 0, 0, 0);
            });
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
    File.WriteAllText(args[2], JsonSerializer.Serialize(new { lane, hash, setup, first, outcomes, batches,
        frequency = Stopwatch.Frequency, runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
        arch = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString() }));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

internal readonly record struct Sample(long Ticks, long Bytes, long Assess, long Amount, long Currency);
