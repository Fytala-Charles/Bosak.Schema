// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Observes delivery after ownership changes during the last registered check.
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
    var issuer = Assembly.Load("Bosak.XPath.Runtime").GetType("Bosak.XPath.Runtime.Vm.ReviewIssuer");
    if ((args[1] == "wrapped") != (issuer != null)) throw new InvalidOperationException("Runtime identity mismatch");
    var rows = new List<object>();

    void Probe<T>(string lane, Func<string, (NativeSchemaOutcome Status, T? Value)> assess,
        Func<T, NativeScalarValue> amount, Func<T, NativeScalarValue> currency) where T : class, IDisposable
    {
        string input = "<order xmlns='urn:bosak:example:prices'>" + xml + "</order>";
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
                throw new InvalidOperationException("Assessment " + result.Status);
            return result.Value;
        }
        void Read(T owner, char key)
        {
            if (key == 'A')
            {
                var value = amount(owner);
                if (value.Kind != NativeScalarKind.Decimal ||
                    decimal.Parse(value.DecimalValue.ToInvariantString(1024),
                        System.Globalization.CultureInfo.InvariantCulture) != 12.50m)
                    throw new InvalidOperationException("Wrong amount");
            }
            else if (key != 'B' || currency(owner).StringValue != "EUR")
                throw new InvalidOperationException("Wrong currency");
        }
        void Reset(int target = 0, bool late = false)
        {
            if (issuer != null)
                issuer.GetMethod("Reset", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [target, late]);
        }
        foreach (char key in "AB")
        foreach (bool repeat in new[] { false, true })
        foreach (var (target, late) in new[] { (0, false), (5, true), (6, false), (6, true) })
        {
            if (issuer == null && target != 0) continue;
            Reset();
            bool revoked = false;
            bool delivered = false;
            bool recovered = false;
            string? refusal = null;
            string? trace = null;
            using (var owner = Open())
            {
                if (repeat) Read(owner, key);
                Reset(target, late);
                try
                {
                    Read(owner, key);
                    delivered = true;
                }
                catch (Exception error) when (target != 0)
                {
                    refusal = error.GetType().Name + " " + error.Message;
                }
                trace = (string?)issuer?.GetField("Events", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null);
                revoked = (bool?)issuer?.GetField("revoked", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null) ?? false;
                Reset();
            }
            if (target != 0)
            {
                using var fresh = Open();
                Read(fresh, key);
                recovered = true;
                Reset();
            }
            rows.Add(new { lane, key, repeat, target, late, revoked, delivered, refusal, trace = trace?.Trim(), recovered });
        }
    }

    var s = NativeSchemaSession.Create(uri, catalog, options);
    var n = NativeSchemaNodeDataSession.Create(uri, catalog, options);
    using var scalar = s.Value;
    using var node = n.Value;
    if (scalar == null || node == null)
        throw new InvalidOperationException("Compile: " + JsonSerializer.Serialize(s.Diagnostics));
    Probe<NativeSchemaDocument>("scalar", text => { var a = scalar.Assess(text, context); return (a.Outcome, a.Value); },
        doc => doc.ReadScalar(0), doc => doc.ReadDescendantAttribute(0).Value);
    Probe<NativeSchemaNodeDataDocument>("node", text => { var a = node.Assess(text, context); return (a.Outcome, a.Value); },
        doc => doc.ReadElement([0]), doc => doc.ReadAttribute([0], "", "currency"));
    File.WriteAllText(args[2], JsonSerializer.Serialize(new { runtime = Environment.Version.ToString(), rows }));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
