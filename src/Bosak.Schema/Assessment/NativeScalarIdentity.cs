// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Binds string self keys and validates year-month duration references by typed value.
// SPECIAL NOTES        : Part of the bounded native XSD 1.1 assessment engine.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 15-12-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 19-12-2026     | Match homogeneous duration pairs and compare exact duration values.                      |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private XName? scalarReferenceTarget;
    private bool durationReferences;

    private static bool HasTypedSelfConstraint(XElement element) =>
        element.Name == Xs + "element" && element.Attribute("type") is not null &&
        Elements(element) is [var constraint] && (constraint.Name == Xs + "key" || constraint.Name == Xs + "keyref");

    private static NativeDecimalSchema CompileStringSelfConstraint(XElement element, string ns, NativeType stringType,
        NativeNumericLimits limits, HashSet<string> names)
    {
        Attributes(element, "name", "type");
        Require(ResolveTypeName(element) == Xs + "string", "Self keys require built-in string roots.",
            NativeDecimalUnsupportedReason.ValueType);
        var constraint = Elements(element)[0];
        var name = BindSelfField(constraint, names, null);
        var plan = new NativeDecimalSchema(new NativeDeclaration(Name(element), stringType, 1, 1, ns), [], [], limits);
        plan.selfIdentityConstraint = XName.Get(name, ns);
        if (constraint.Name == Xs + "keyref") plan.scalarReferenceTarget = ResolveTypeName(constraint, "refer");
        return plan;
    }

    private static bool IsDurationPair(XElement complex, bool dayTimeOnly = false) =>
        Elements(complex) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var target, var references] &&
        target.Name == Xs + "element" && references.Name == Xs + "element" &&
        (string?)references.Attribute("maxOccurs") == "unbounded" &&
        target.Attribute("type") is not null && references.Attribute("type") is not null &&
        ResolveTypeName(target) is { } type &&
        (type == Xs + "dayTimeDuration" || !dayTimeOnly && type == Xs + "yearMonthDuration") &&
        ResolveTypeName(references) == type;

    private void BindDurationKeys(XElement key, XElement reference, HashSet<string> names)
    {
        var name = BindSelfField(key, names, Children[0].Name);
        BindSelfField(reference, names, Children[1].Name);
        Check(ResolveTypeName(reference, "refer") == XName.Get(name), "Duration reference requires the declared key.");
    }

    private static string BindSelfField(XElement constraint, HashSet<string> names, string? selector)
    {
        Attributes(constraint, constraint.Name == Xs + "keyref" ? ["name", "refer"] : ["name"]);
        var name = Name(constraint);
        Check(names.Add(name), "Duplicate identity-constraint name.");
        var parts = Elements(constraint);
        Require(parts.Count == 2 && parts[0].Name == Xs + "selector" && parts[1].Name == Xs + "field",
            "Expected one selector and one self field.", NativeDecimalUnsupportedReason.DeclarationShape);
        foreach (var part in parts)
        {
            Attributes(part, "xpath");
            Require(Elements(part).Count == 0 && part.Attribute("xpath") is { Value.Length: <= 256 },
                "Identity path outside capacity.", NativeDecimalUnsupportedReason.DeclarationShape);
        }
        Require(Collapse(parts[0].Attribute("xpath")!.Value) == (selector ?? ".") &&
            Collapse(parts[1].Attribute("xpath")!.Value) == ".", "Expected the original selector and self field.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        return name;
    }

    private static void CheckDurationReferences(ImmutableArray<NativeElementState>.Builder states, int count)
    {
        var first = states.Count - count;
        var target = states[first].DurationValue;
        Require(target.HasValue, "Expected a typed duration target.", NativeDecimalUnsupportedReason.ValueType);
        for (var index = first + 1; index < states.Count; index++)
            Check(states[index].DurationValue is { } value && value.SameValue(target.GetValueOrDefault()),
                "Unresolved duration reference.");
    }
}
