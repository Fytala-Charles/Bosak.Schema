// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 19 December 2026
// PURPOSE              : Binds scalar keys and checks references after collecting all selected values.
// SPECIAL NOTES        : Preserve document order and exact decimal and string equality.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 19-12-2026     | Creation                                                                                |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml.Linq;
using Bosak.XPath.Core.Xdm;
namespace Bosak.Schema;
internal sealed partial class NativeDecimalSchema
{
    private sealed record ScalarPair(bool Ordered, int Maximum, XName? Key, XName? Reference);
    private ScalarPair? scalarPair;

    private static bool IsScalarPair(XElement complex)
    {
        if (Elements(complex) is not [var group] || Elements(group) is not [var first, var second] ||
            first.Name != Xs + "element" || second.Name != Xs + "element" ||
            second.Attribute("type") is null || complex.Parent?.Parent is not { } schema ||
            schema.Name != Xs + "schema" || complex.HasAttributes && complex.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
            complex.Parent.Element(Xs + "unique") is not null ||
            complex.Parent.Element(Xs + "key") is { } key && Elements(key) is not [_, _] ||
            Elements(group).Any(e => e.Attributes().Any(a => !a.IsNamespaceDeclaration &&
                a.Name != "type" && a.Name != "ref" && a.Name != "name" &&
                (group.Name != Xs + "sequence" || a.Name != "maxOccurs")))) return false;
        if (group.Name == Xs + "choice")
            return schema.Attribute("targetNamespace") is not null && first.Attribute("type") is not null &&
                ResolveTypeName(first) == Xs + "decimal" && ResolveTypeName(second) == Xs + "decimal" &&
                (IsRepeatedChoice(group) || complex.Parent.Element(Xs + "key") is not null);
        if (group.Name != Xs + "sequence" || schema.Attribute("targetNamespace") is not null ||
            first.Attribute("maxOccurs") is null || second.Attribute("maxOccurs") is null ||
            ResolveTypeName(second) != Xs + "string" ||
            (complex.Parent.Element(Xs + "key") is null &&
             !HasExtendedSequenceMaximum(first) && !HasExtendedSequenceMaximum(second))) return false;
        if (first.Attribute("ref") is null)
            return first.Attribute("type") is not null && ResolveTypeName(first) == Xs + "string";
        var name = ResolveTypeName(first, "ref");
        return schema.Elements(Xs + "element").Any(e => (string?)e.Attribute("name") == name.LocalName &&
            e.Attribute("type") is not null && ResolveTypeName(e) == Xs + "string");
    }

    private static XName ScalarSelector(XElement constraint)
    {
        var parts = Elements(constraint);
        Require(parts is [var selector, var field] && selector.Name == Xs + "selector" &&
            field.Name == Xs + "field" && IsRootSelfField(field), "Expected one scalar self field.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        return ReadRootStringPath(parts[0], true, out _);
    }

    private static NativeDecimalSchema CompileScalarPair(XElement complex, NativeDeclaration root,
        XElement[] constraints, HashSet<string> names, NativeType scalar, string ns, NativeNumericLimits limits)
    {
        var owner = complex.Parent!;
        var group = Elements(complex)[0];
        var ordered = group.Name == Xs + "sequence";
        Attributes(owner, "name");
        Attributes(complex);
        if (ordered) Attributes(group);
        else Attributes(group, "maxOccurs");
        var children = Elements(group).Select(p =>
        {
            if (ordered && p.Attribute("ref") is not null)
            {
                Attributes(p, "ref", "maxOccurs");
                var use = CompileElementReference(p, allowComplex: false, allowExtendedSequence: true)!;
                Require(use.SubstitutionMembers.IsEmpty && use.CanonicalDeclaration is
                    { IsNillable: false, ValueConstraint: null } && use.Type == scalar && use.NamespaceUri == "",
                    "Expected a plain global string reference.", NativeDecimalUnsupportedReason.DeclarationShape);
                return use;
            }
            if (ordered) Attributes(p, "name", "type", "maxOccurs");
            else Attributes(p, "name", "type");
            Require(Elements(p).Count == 0, "Expected a simple scalar particle.");
            return ElementDeclaration(p, Name(p), scalar, 1, ordered ? ScopedMaximum(p) : 1, ns);
        }).ToImmutableArray();
        Check(children[0].ExpandedName != children[1].ExpandedName, "Scalar particles must be distinct.");
        XName? key = null, reference = null;
        if (constraints.Length > 0)
        {
            Require(constraints[0].Name == Xs + "key" && (constraints.Length == 1 ||
                constraints.Length == 2 && constraints[1].Name == Xs + "keyref"), "Expected a key and optional reference.");
            if (constraints.Length == 2)
            {
                ValidateRootStringConstraints(owner, complex, constraints[0], constraints[1], ns, names);
                reference = ScalarSelector(constraints[1]);
            }
            else
            {
                Attributes(constraints[0], "name", "id");
                Check(names.Add(Name(constraints[0])), "Duplicate key name.");
                _ = ReadIdentityConstraintId(constraints[0]);
            }
            key = ScalarSelector(constraints[0]);
            Require(children.Any(c => c.ExpandedName == key) && (reference is null ||
                reference != key && children.Any(c => c.ExpandedName == reference)),
                "Scalar selectors must identify distinct particles.", NativeDecimalUnsupportedReason.DeclarationShape);
        }
        return new NativeDecimalSchema(root, children, [], limits)
        {
            NestedProfile = true,
            scalarPair = new(ordered, ordered ? int.MaxValue : ScopedMaximum(group), key, reference)
        };
    }

    private void AssessScalarPair(XElement element, NativeDecimalSchema plan, ScalarPair pair,
        ImmutableArray<NativeElementState>.Builder states, NativePatternBudget budget, CancellationToken token)
    {
        var nodes = element.Elements().Take(ScalarSequenceOccurrenceLimit + 1).ToArray();
        Require(nodes.Length <= ScalarSequenceOccurrenceLimit, "Scalar pair capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        Check(nodes.Length > 0 && nodes.Length <= pair.Maximum, "Scalar group occurrence violation.");
        int split = 0;
        if (pair.Ordered)
        {
            while (split < nodes.Length && nodes[split].Name == plan.Children[0].ExpandedName) split++;
            Check(split > 0 && split <= plan.Children[0].MaxOccurs && nodes.Length > split &&
                nodes.Length - split <= plan.Children[1].MaxOccurs, "String sequence occurrence violation.");
        }
        var start = states.Count;
        for (int i = 0; i < nodes.Length; i++)
        {
            token.ThrowIfCancellationRequested();
            var first = pair.Ordered ? i < split : nodes[i].Name == plan.Children[0].ExpandedName;
            var child = plan.Children[first ? 0 : 1];
            Check(child.ExpandedName == nodes[i].Name, "Unexpected scalar particle.");
            states.Add(AssessElementScalar(nodes[i], child, budget));
        }
        if (pair.Key is null) return;
        if (pair.Ordered) ValidateKeys(state => state.StringValue!, StringComparer.Ordinal);
        else ValidateKeys(state => state.TypedValue!.Value, EqualityComparer<XdmExactDecimal>.Default);

        void ValidateKeys<T>(Func<NativeElementState, T> value, IEqualityComparer<T> comparer)
        {
            var keys = new HashSet<T>(comparer);
            for (int i = 0; i < nodes.Length; i++)
                if (nodes[i].Name == pair.Key)
                    Check(keys.Add(value(states[start + i])), "Duplicate scalar key.");
            for (int i = 0; i < nodes.Length; i++)
                if (nodes[i].Name == pair.Reference)
                    Check(keys.Contains(value(states[start + i])), "Missing scalar key.");
        }
    }
}
