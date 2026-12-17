// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Checks complete scalar and sequence delivery under advisor withdrawal.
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
    foreach (string expression in new[] { "data($node)", "fn:data($node)" })
    foreach (bool list in new[] { false, true })
    foreach (var kind in new[] { XdmNodeKind.Element, XdmNodeKind.Attribute })
    foreach (bool warm in new[] { false, true })
    {
        int last = 0;
        foreach (string mode in new[] { "control", "before", "atLast", "afterPenultimate", "afterLast", "between", "cancel", "origin",
            "fill1", "fill2", "fill3", "current2" })
        {
            int slot = mode.StartsWith("fill", StringComparison.Ordinal) ? mode[^1] - '0' : 0;
            if (slot > 0 && !list || mode == "current2" && (!list || warm)) continue;
            using var f = new Fixture(expression);
            f.Node.Kind = kind;
            var actual = new Handle();
            var provider = f.Provider;
            provider.Authority.Types.Add(actual);
            provider.TypedAllowed = f.Facts.TypedAllowed = true;
            var other = new Handle();
            provider.Authority.Types.Add(other);
            var value = new Container { Governing = f.Type, Fast = !list, List = list };
            Bosak.XPath.Core.Schema.SchemaAtomicItem Cell(XdmValue payload, Handle type) =>
                new(payload, new Provenance(value, f.Type, type, f.Origin));
            value.Items = list
                ? [Cell(XdmValue.FromInteger(7), actual), Cell(XdmValue.FromString("member"), other),
                    Cell(XdmValue.FromInteger(7), actual)]
                : [Cell(XdmValue.FromInteger(1), actual)];
            f.Facts.Value = value;
            provider.Values.Add(value);
            XdmValue? saved = null;
            void Verify(XdmValue result)
            {
                if (!list)
                {
                    if (result.Kind != XdmValueKind.Integer || result.IntegerValue != 1)
                        throw new InvalidOperationException("Wrong scalar");
                    return;
                }
                if (result.Kind != XdmValueKind.Sequence) throw new InvalidOperationException("Expected sequence");
                var calls = (provider.Calls, value.Reads.Count, f.Facts.Reads.Count, f.Node.Reads.Count);
                var cursor = result.SequenceValue!.GetEnumerator();
                for (int i = 0; i < 3; i++)
                {
                    if (!cursor.MoveNext()) throw new InvalidOperationException("Sequence truncated");
                    var item = cursor.Current;
                    if (i == 1 ? item.Kind != XdmValueKind.String || item.StringValue != "member"
                               : item.Kind != XdmValueKind.Integer || item.IntegerValue != 7)
                        throw new InvalidOperationException("Sequence order or payload changed");
                }
                if (cursor.MoveNext()) throw new InvalidOperationException("Extra item");
                if (calls != (provider.Calls, value.Reads.Count, f.Facts.Reads.Count, f.Node.Reads.Count))
                    throw new InvalidOperationException("Provider observation during traversal");
            }
            if (warm) Verify(f.Evaluate());
            int checks = 0, removedAt = -1;
            void Revoke()
            {
                if (!provider.Values.Remove(value)) throw new InvalidOperationException("Missing registration");
                removedAt = checks;
            }
            if (mode == "before") Revoke();
            if (mode == "current2")
                value.OnRead = stage => { if (stage == "current" && value.Currents == 2) Revoke(); };
            var context = new Bosak.XPath.Runtime.Vm.EvaluationContext().WithVariable("node", XdmValue.FromNode(f.Node));
            using var stop = new CancellationTokenSource();
            int releases = f.Input.Releases;
            int atMutation = -1;
            string initial = "unobserved", same = "skipped", later = "skipped";
            string Attempt(Func<XdmValue> evaluate)
            {
                XdmValue result;
                try { result = evaluate(); }
                catch (ArgumentException error) when (removedAt >= 0 &&
                    error.Message == (mode == "origin" ? "Foreign original assessment." : "Unissued typed container."))
                {
                    return "refused";
                }
                catch (OperationCanceledException) when (stop.IsCancellationRequested) { return "cancelled"; }
                Verify(result);
                saved ??= result;
                return "value";
            }
            provider.Hook = name =>
            {
                if (name == "owns-value") checks++;
                if (removedAt >= 0 || atMutation >= 0) return;
                // Each remaining GetTransport and the final check validate the entire three-cell group.
                if (slot > 0 && name == "owns-value" && checks == last - (4 - slot) * 19 + 1) Revoke();
                if (mode == "atLast" && name == "owns-value" && checks == last) Revoke();
                if (name != "owns-origin") return;
                if (mode == "afterPenultimate" && checks == last - 1) Revoke();
                if (checks != last || mode is not ("afterLast" or "cancel" or "origin")) return;
                atMutation = f.Input.Releases;
                if (mode == "cancel") stop.Cancel();
                else if (mode == "origin") { removedAt = checks; provider.OriginOwned = false; }
                else Revoke();
            };
            bool interrupted = mode is "cancel" or "origin";
            try
            {
                f.Session.Run([f.Snapshot!], op =>
                {
                    initial = Attempt(() => op.Evaluate(context));
                    provider.Hook = null;
                    if (mode == "between") Revoke();
                    if (!interrupted) same = Attempt(() => op.Evaluate(context));
                    if (f.Input.Releases != releases) throw new InvalidOperationException("Early release");
                    return 0;
                }, stop.Token);
            }
            catch (OperationCanceledException) when (mode == "cancel" && stop.IsCancellationRequested)
            {
                if (initial == "unobserved") throw;
            }
            int released = f.Input.Releases - releases;
            if (released != 0 || (atMutation >= 0 && atMutation != releases))
                throw new InvalidOperationException($"Unexpected lease state {kind} {warm} {mode} prior {releases} delta {released} callback {atMutation}");
            if (mode == "control")
            {
                last = checks;
                if (last < 2) throw new InvalidOperationException("Insufficient calibration");
            }
            else if (mode is "origin" or "cancel")
            {
                if (atMutation < 0 || checks != last) throw new InvalidOperationException("Interruption missed");
            }
            else if (removedAt < 0 || provider.Values.Contains(value))
                throw new InvalidOperationException("Withdrawal missed");
            if (!interrupted) later = Attempt(() => f.Evaluate());
            if (f.Input.Releases != releases) throw new InvalidOperationException("Released before closure");
            f.Session.Dispose();
            await f.Session.DrainAsync().WaitAsync(TimeSpan.FromSeconds(5));
            int drained = f.Input.Releases - releases;
            if (drained != 1) throw new InvalidOperationException("Admission was not released exactly once");
            if (saved.HasValue) Verify(saved.Value);
            rows.Add(new { expression, list, currents = value.Currents, disposals = value.Disposals,
                replayed = saved.HasValue, kind = kind.ToString(), warm, mode, checks, removedAt, initial, same, later, released, drained });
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
