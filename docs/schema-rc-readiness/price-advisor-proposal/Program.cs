// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Checks proposed withdrawal rules across evaluations within and across operations.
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
        foreach (string mode in new[] { "control", "before", "atLast", "afterPenultimate", "afterLast", "between", "cancel", "origin" })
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
            var context = new Bosak.XPath.Runtime.Vm.EvaluationContext().WithVariable("node", XdmValue.FromNode(f.Node));
            using var stop = new CancellationTokenSource();
            int releases = f.Input.Releases;
            int atMutation = -1;
            string initial = "unobserved", same = "skipped", later = "skipped";
            string Attempt(Func<XdmValue> evaluate)
            {
                try
                {
                    var valueRead = evaluate();
                    if (valueRead.Kind != XdmValueKind.Integer || valueRead.IntegerValue != 1)
                        throw new InvalidOperationException("Wrong typed value");
                    return "value";
                }
                catch (ArgumentException error) when (removedAt >= 0 &&
                    error.Message == (mode == "origin" ? "Foreign original assessment." : "Unissued typed container."))
                {
                    return "refused";
                }
                catch (OperationCanceledException) when (stop.IsCancellationRequested) { return "cancelled"; }
            }
            provider.Hook = name =>
            {
                if (name == "owns-value") checks++;
                if (removedAt >= 0 || atMutation >= 0) return;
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
            rows.Add(new { kind = kind.ToString(), warm, mode, checks, removedAt, initial, same, later, released, drained });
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
