from pathlib import Path
import re

# These additions are compiled only in the temporary source export.
PAIR = """
    private (NativeScalarValue, NativeScalarValue) PricePair(Document doc, bool recheck,
        Action<int>? hook, CancellationToken token) => Work(() =>
    {
        Check(doc);
        if (scalarOptions is null || doc.Assessment.AttributeFacts.Length != 1)
            throw new NotSupportedException("Price fixture only");
        var first = doc.Assessment.ElementFacts[0];
        var second = doc.Assessment.AttributeFacts[0];
        if (second.ExpandedName != System.Xml.Linq.XName.Get("currency"))
            throw new NotSupportedException("Expected currency");
        return runner.Run([doc.Snapshot], operation =>
        {
            NativeScalarValue Read(NativeSchemaProvider.Facts fact)
            {
                if (fact.IsListValue || fact.HasNoTypedValue || fact.IsNilled)
                    throw new NotSupportedException("Single values only");
                return NativeScalarValue.FromValue(operation.Evaluate(
                    new EvaluationContext().WithVariable("node", XdmValue.FromNode(fact.Node))));
            }
            void Confirm(NativeSchemaProvider.Facts fact)
            {
                var advisor = session.Advisor!;
                var result = fact.ReadTypedValue(token);
                if (result.Kind != SchemaResultKind.Supported ||
                    !advisor.OwnsNode(fact.Node, fact, doc.Input, fact.Origin) ||
                    !advisor.OwnsTypedValue(result.Value, doc.Input, fact.Origin))
                    throw new ArgumentException("Pair ownership withdrawn");
            }
            var amount = Read(first);
            hook?.Invoke(1);
            token.ThrowIfCancellationRequested();
            Check(doc);
            var currency = Read(second);
            hook?.Invoke(2);
            token.ThrowIfCancellationRequested();
            Check(doc);
            if (recheck)
            {
                Confirm(first);
                hook?.Invoke(3);
                Confirm(second);
            }
            token.ThrowIfCancellationRequested();
            return (amount, currency);
        }, token);
    }, token);
"""

BRIDGE = """
    internal (NativeScalarValue, NativeScalarValue) ProbePair(bool recheck, Action<int>? hook,
        CancellationToken token) => document.ProbePair(recheck, hook, token);
    internal void Withdraw(int index) => document.Withdraw(index);
"""

DOCUMENT = """
        internal (NativeScalarValue, NativeScalarValue) ProbePair(bool recheck, Action<int>? hook,
            CancellationToken token) => owner.PricePair(this, recheck, hook, token);
        internal void Withdraw(int index)
        {
            var fact = index == 0 ? Assessment.ElementFacts[0] : Assessment.AttributeFacts[0];
            NativeSchemaProvider.Withdrawn = fact.ReadTypedValue(default).Value;
        }
"""


def patch(folder, name, changes):
    file = folder / (name + ".cs")
    s = file.read_text(encoding="utf-8")
    for old, new in changes:
        if s.count(old) != 1:
            raise ValueError(f"{name}: ambiguous boundary {old}")
        s = s.replace(old, new)
    hist = list(re.finditer(r"// +\| Charles Korthout +\| 0\.(\d+) +\|.*", s))[-1]
    version = "0." + str(int(hist[1]) + 1)
    row = f"//                      | Charles Korthout | {version:<5} | 17-12-2026     | "
    row += "Probe one-operation price reads in a temporary build.".ljust(88) + " |"
    file.write_text(s[:hist.end()] + "\n" + row + s[hist.end():], encoding="utf-8")


def instrument(source):
    folder = source / "src/Bosak.Schema/Assessment"
    patch(folder, "NativeDecimalSessionCore", [
        ("    private T ReadFact<T>", PAIR + "\n    private T ReadFact<T>"),
        ("        internal int DecimalCount", DOCUMENT + "\n        internal int DecimalCount")])
    patch(folder, "NativeSchemaDocument", [
        ("    private readonly NativeDecimalSessionCore.Document document;",
         "    private readonly NativeDecimalSessionCore.Document document;\n" + BRIDGE)])
    marker = "internal sealed class NativeSchemaProvider : ISchemaAssessor, ISchemaAuthority\n{"
    patch(folder, "NativeSchemaProvider", [
        (marker, marker + "\n    [ThreadStatic] internal static ISchemaTypedValue? Withdrawn;"),
        ("value is IssuedValue issued && OwnsAssessment(issued.Origin) &&",
         "!ReferenceEquals(value, Withdrawn) && value is IssuedValue issued && OwnsAssessment(issued.Origin) &&")])
