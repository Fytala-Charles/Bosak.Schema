// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Compares local price bindings and selective native reads on signed beta.12.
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
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using System.Xml.Schema;
using Bosak.Schema;
using Bosak.Schema.Example;
using Bosak.XPath.Providers.Xml;

try
{
    using var file = JsonDocument.Parse(File.ReadAllBytes(args[0]));
    var cases = file.RootElement.GetProperty("cases").EnumerateArray().ToArray();
    string Input(int i) => cases[i].GetProperty("xml").GetString()!;
    var valid = new[] { Input(0), Input(0).Replace("EUR", "USD").Replace("12.50", "3.75") };
    var invalid = cases.Skip(1).Select(c => c.GetProperty("xml").GetString()!).ToArray();
    decimal[] prices = [12.50m, 3.75m], totals = [15m, 4.50m];
    string[] currencies = ["EUR", "USD"];
    var order = args[1] == "original" ? new[] { false, true } : new[] { true, false };
    var checks = new List<object>();
    var timings = new List<object>();
    int reads = 0;
    string Literal(string name) => (string)typeof(PriceExample).GetField(name,
        BindingFlags.NonPublic | BindingFlags.Static)!.GetRawConstantValue()!;
    string schema = Literal("Schema"), stylesheet = Literal("Stylesheet");
    const string expression = "data($assessed/*)";
    Require(stylesheet.Split(expression).Length == 4, "Unexpected stylesheet");
    string bound = stylesheet.Replace(expression, "$amount")
        .Replace("<result ", "<xsl:variable name=\"amount\" select=\"data($assessed/*)\"/><result ");
    Require(bound.Split(expression).Length == 2, "Variable binding missing");

    static void Require(bool ok, string description)
    {
        if (!ok) throw new InvalidOperationException(description);
    }

    void Measure(string lane, string variant, int count, Action<int> run)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        reads = 0;
        long allocated = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        for (int i = 0; i < count; i++) run(i % 2);
        double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
        timings.Add(new { lane, variant, count, ms, allocated, nativeReads = reads });
    }

    string Transform(Func<XDocument, string> transform, string xml)
    {
        var input = XDocument.Parse(xml);
        var before = input.ToString(SaveOptions.DisableFormatting);
        try { return transform(input); }
        catch (Exception e) when (e.Message.StartsWith("XTTE1510:", StringComparison.Ordinal)) { return "XTTE1510"; }
        finally
        {
            Require(input.ToString(SaveOptions.DisableFormatting) == before && input.Root!.GetSchemaInfo() == null,
                "Caller tree changed");
        }
    }

    var expected = valid.Select(xml => Transform(PriceExample.Transform, xml)).ToArray();
    for (int j = 0; j < valid.Length; j++)
    {
        var result = XElement.Parse(expected[j]);
        Require((string?)result.Attribute("declared-type") == "true" &&
            (string?)result.Attribute("atomic-decimal") == "true" &&
            (decimal?)result.Attribute("amount") == prices[j] &&
            (decimal?)result.Attribute("total") == totals[j], "Unexpected example output");
    }
    foreach (string xml in invalid)
        Require(Transform(PriceExample.Transform, xml) == "XTTE1510", "Original did not reject input");
    foreach (bool change in order)
    {
        var compiler = SchemaAwareXslt.CreateCompiler();
        compiler.SchemaResolver = (ns, hints) =>
            ns == "urn:bosak:example:prices" && hints.SequenceEqual(new[] { "price.xsd" })
                ? new MemoryStream(Encoding.UTF8.GetBytes(schema), writable: false)
                : throw new InvalidOperationException("Unexpected schema request");
        var executable = compiler.Compile(change ? bound : stylesheet, "urn:bosak:example:prices:stylesheet");
        string Apply(XDocument input) => executable.TransformToString(new XDocumentNode(input), initialTemplate: "main");
        void Check(int j) => Require(Transform(Apply, valid[j]) == expected[j], "Changed transformation");
        foreach (int j in new[] { 0, 1, 0 }) Check(j);
        foreach (string xml in invalid) Require(Transform(Apply, xml) == "XTTE1510", "Invalid input accepted");
        var variant = change ? "bound" : "original";
        checks.Add(new { lane = "xslt", variant, outputs = expected, rejected = invalid.Length });
        Measure("xslt", variant, 100, Check);
    }

    const string uri = "https://example.test/price.xsd";
    var catalog = new Dictionary<string, string> { [uri] = schema };
    var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 1, 256, 16, 256, 1024);
    var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);

    void Probe<T>(string lane, Func<string, CancellationToken, NativeSchemaResult<T>> assess,
        Func<T, CancellationToken, NativeScalarValue> amount, Func<T, CancellationToken, NativeScalarValue> currency)
        where T : class, IDisposable
    {
        foreach (bool omit in order)
        {
            (decimal Amount, decimal Total, string? Currency) Project(string xml,
                CancellationToken token, CancellationTokenSource? interrupt = null)
            {
                token.ThrowIfCancellationRequested();
                var admission = assess(xml, token);
                using var owner = admission.Value ?? throw new InvalidOperationException("Expected valid price");
                Require(admission.Outcome == NativeSchemaOutcome.Valid, "Unexpected verdict");
                var value = amount(owner, token);
                reads++;
                interrupt?.Cancel();
                token.ThrowIfCancellationRequested();
                Require(value.Kind == NativeScalarKind.Decimal, "Expected decimal");
                var price = decimal.Parse(value.DecimalValue.ToInvariantString(1024), CultureInfo.InvariantCulture);
                string? code = null;
                if (!omit)
                {
                    code = currency(owner, token).StringValue;
                    reads++;
                }
                token.ThrowIfCancellationRequested();
                return (price, price * 1.20m, code);
            }
            void Check(int j)
            {
                var result = Project(valid[j], default);
                Require(result.Amount == prices[j] && result.Total == totals[j] &&
                    result.Currency == (omit ? null : currencies[j]), "Wrong projection");
            }
            foreach (int j in new[] { 0, 1, 0 }) Check(j);
            foreach (var xml in invalid)
            {
                var result = assess(xml, default);
                using var owner = result.Value;
                Require(result.Outcome == NativeSchemaOutcome.Invalid && owner == null, "Invalid input admitted");
            }
            foreach (bool early in new[] { true, false })
            {
                using var cancel = new CancellationTokenSource();
                if (early) cancel.Cancel();
                reads = 0;
                try
                {
                    Project(valid[0], cancel.Token, cancel);
                    throw new InvalidOperationException("Cancelled result escaped");
                }
                catch (OperationCanceledException e) when (e.CancellationToken == cancel.Token)
                {
                    Require(reads == (early ? 0 : 1), "Read after cancellation");
                }
                Check(1);
            }
            var disposed = assess(valid[0], default).Value!;
            disposed.Dispose();
            try
            {
                amount(disposed, default);
                throw new InvalidOperationException("Read after disposal");
            }
            catch (ObjectDisposedException) { }
            Check(0);
            string variant = omit ? "amountOnly" : "both";
            checks.Add(new { lane, variant, rejected = invalid.Length, cancellationChecks = 2, disposalChecked = true });
            Measure(lane, variant, 8, Check);
            Require(reads == (omit ? 8 : 16), "Unexpected public read count");
        }
    }

    using var scalar = NativeSchemaSession.Create(uri, catalog, options).Value!;
    using var node = NativeSchemaNodeDataSession.Create(uri, catalog, options).Value!;
    Probe<NativeSchemaDocument>("scalar", (xml, ct) => scalar.Assess(xml, context, ct),
        (doc, ct) => doc.ReadRootScalar(ct), (doc, ct) => doc.ReadAttribute(0, ct).Value);
    Probe<NativeSchemaNodeDataDocument>("node", (xml, ct) => node.Assess(xml, context, ct),
        (doc, ct) => doc.ReadElement([], ct), (doc, ct) => doc.ReadAttribute([], "", "currency", ct));
    File.WriteAllText(args[2], JsonSerializer.Serialize(new { runtime = Environment.Version.ToString(), checks, timings }));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
