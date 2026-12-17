// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Tests public advisor membership changes during original-node evaluation.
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

using System.Text.Json;
using Bosak.XPath.Core.Xdm;
using static AdvisorFixtures;

try
{
    var rows = new List<object>();
    foreach (var kind in new[] { XdmNodeKind.Element, XdmNodeKind.Attribute })
    foreach (bool warm in new[] { false, true })
    {
        int last = 0;
        foreach (string mode in new[] { "control", "before", "atLast", "afterPenultimate", "afterLast" })
        {
            using var f = new Fixture("data($node)");
            f.Node.Kind = kind;
            var actual = new Handle();
            var provider = f.Provider;
            provider.Authority.Types.Add(actual);
            provider.TypedAllowed = f.Facts.TypedAllowed = true;
            var value = new Container { Governing = f.Type, Fast = true };
            value.Items = [new Bosak.XPath.Core.Schema.SchemaAtomicItem(XdmValue.FromInteger(1),
                new Provenance(value, f.Type, actual, f.Origin))];
            f.Facts.Value = value;
            provider.Values.Add(value);
            void Read()
            {
                var result = f.Evaluate();
                if (result.Kind != XdmValueKind.Integer || result.IntegerValue != 1)
                    throw new InvalidOperationException("Wrong result");
            }
            if (warm) Read();
            int checks = 0, removedAt = -1;
            void Revoke()
            {
                if (!provider.Values.Remove(value)) throw new InvalidOperationException("Missing registration");
                removedAt = checks;
            }
            if (mode == "before") Revoke();
            provider.Hook = name =>
            {
                if (name == "owns-value") checks++;
                if (removedAt >= 0) return;
                if (mode == "atLast" && name == "owns-value" && checks == last) Revoke();
                if (name == "owns-origin" && ((mode == "afterPenultimate" && checks == last - 1) ||
                    (mode == "afterLast" && checks == last))) Revoke();
            };
            bool Attempt()
            {
                try { Read(); return true; }
                catch (ArgumentException e) when (e.Message == "Unissued typed container.") { return false; }
            }
            bool delivered = Attempt();
            provider.Hook = null;
            if (mode == "control")
            {
                last = checks;
                if (!delivered || last < 2) throw new InvalidOperationException("Control failed");
            }
            else if (removedAt < 0 || provider.Values.Contains(value))
                throw new InvalidOperationException("Mutation missed");
            bool retry = Attempt();
            if (retry != (mode == "control")) throw new InvalidOperationException("Unexpected retry");
            rows.Add(new { kind = kind.ToString(), warm, mode, checks, removedAt, delivered, retry });
        }
    }
    File.WriteAllText(args[0], JsonSerializer.Serialize(new { runtime = Environment.Version.ToString(), rows }));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
