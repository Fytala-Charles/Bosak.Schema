// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 November 2026
// PURPOSE              : Compiles and assesses bounded direct all groups with physical-order facts.
// SPECIAL NOTES        : Bounded direct scalar members; preserve original physical node and declaration identity.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 23-11-2026     | Adopt qualified bounded root all groups |
//                      | Charles Korthout | 0.2   | 25-11-2026     | Recognize admitted attribute-group references before owner assertions |
//                      | Charles Korthout | 0.3   | 25-11-2026     | Admit closed scalar global references with existing compositor occurrence limits |
//                      | Charles Korthout | 0.4   | 25-11-2026     | Preserve simple nillability and actual typed-empty values |
//                      | Charles Korthout | 0.5   | 25-11-2026     | Validate scalar element constraints against provided original values |
//                      | Charles Korthout | 0.6 | 26-11-2026     | Preserve original comment and PI nodes while validating content contributions |
//                      | Charles Korthout | 0.7   | 26-11-2026     | Retain strict wildcard plans on bounded all/choice roots.                                 |
//                      | Charles Korthout | 0.8   | 27-11-2026     | Admit direct text-only anyType members with original physical-order facts.                |
//                      | Charles Korthout | 0.9  | 01-12-2026     | Track a head and its substitutes as one all particle                                     |
//                      | Charles Korthout | 0.10  | 01-12-2026     | Accept explicit block overrides on admitted atomic compositor elements                   |
//                      | Charles Korthout | 0.11  | 10-12-2026     | Reuse unordered member assessment before a disjoint lax suffix.                         |
//                      | Charles Korthout | 0.12  | 10-12-2026     | Attribute children after the required all group to the lax suffix.                      |
//                      | Charles Korthout | 0.13  | 10-12-2026     | Match named all members before lax interleave at each position.                          |
//                      | Charles Korthout | 0.14  | 12-12-2026     | Count bounded inline all members before a lax suffix.                                    |
//                      | Charles Korthout | 0.15  | 15-12-2026     | Count named occurrences before considering the interleaved lax wildcard.                 |
//                      | Charles Korthout | 0.16  | 18-12-2026     | Admit exactly two local integers in a single-member all group.                           |
//                      | Charles Korthout | 0.17  | 19-12-2026     | Compile original all members for a validated named group reference.                      |
//                      | Charles Korthout | 0.18  | 19-12-2026     | Count optional sibling-excluding wildcards separately from unordered members.            |
//                      | Charles Korthout | 0.19  | 21-12-2026     | Count optional mixed all members independently under a shared value limit.               |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml.Linq;
namespace Bosak.Schema;
internal sealed partial class NativeDecimalSchema
{
    private int? AllMinimum { get; init; }
    private bool MixedAll { get; init; }

    private static bool IsIntegerPairAll(XElement complex, XElement group, XElement member, string targetNamespace)
    {
        if (targetNamespace.Length == 0 || complex.Attribute("name") is not { } typeName ||
            complex.Parent is not { } schema || schema.Name != Xs + "schema" ||
            schema.Elements().Count() != 2 || schema.Element(Xs + "element") is not { } owner ||
            owner.HasElements || owner.Attribute("type") is null ||
            ResolveTypeName(owner) != XName.Get(Collapse(typeName.Value), targetNamespace) ||
            member.HasElements || member.Attribute("type") is null || ResolveTypeName(member) != Xs + "integer")
            return false;

        Attributes(schema, "targetNamespace");
        Attributes(owner, "name", "type");
        Attributes(complex, "name");
        Attributes(group);
        Attributes(member, "name", "type", "minOccurs", "maxOccurs");
        return true;
    }

    private static NativeDecimalSchema? TryCompileAll(XElement complex, NativeDeclaration root,
        string targetNamespace, string defaultForm, string attributeForm, string assertionNamespace,
        NativeType decimalType, NativeType stringType, NativeType? booleanType, NativeType? integerType,
        Dictionary<XName, NativeType> simple, Dictionary<XElement, NativeType> anonymousSimple,
        NativeNumericLimits limits, CancellationToken token, NativeSuffixOpenContent? suffix = null,
        NativeStrictAttributeWildcard? interleave = null, bool inlineLaxOpen = false,
        XElement? namedAll = null, bool mixedAll = false)
    {
        var members = Elements(complex);
        var index = suffix is null && interleave is null ? 0 : 1;
        if (members.Count <= index) return null;
        var group = namedAll ?? members[index];
        if (group.Name != Xs + "all") return null;
        token.ThrowIfCancellationRequested();
        Attributes(group, "minOccurs", "maxOccurs");
        var minimum = Occurs(group, "minOccurs", 1);var maximum = Occurs(group, "maxOccurs", 1);
        Require(minimum is 0 or 1 && maximum == 1, "Outer all occurrence is outside the first phase.", NativeDecimalUnsupportedReason.DeclarationShape);
        if (mixedAll)
            Require(minimum == 1, "Mixed all requires a single required group.", NativeDecimalUnsupportedReason.DeclarationShape);
        var declarations = Elements(group);
        Require(declarations.Count is >= 1 and <= 16, "All source member capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var children = ImmutableArray.CreateBuilder<NativeDeclaration>();var names = new HashSet<XName>();
        foreach(var declaration in declarations)
        {
            token.ThrowIfCancellationRequested();
            Require(declaration.Name == Xs + "element", "All requires direct scalar element members.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (mixedAll)
                Attributes(declaration, "name", "minOccurs", "maxOccurs");
            if (inlineLaxOpen)
                Require(declaration.Attribute("ref") is null && IsAnyTypeElement(declaration) &&
                    Elements(declaration).Count == 0,
                    "Inline open all requires local anyType members.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (CompileElementReference(declaration, allowComplex: false) is { } reference)
            {
                Check(reference.RegisterParticleNames(names), "Competing referenced element particles.");
                Require(reference.MinOccurs is 0 or 1 && reference.MaxOccurs == 1, "Referenced member occurrence outside compositor profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                children.Add(reference); continue;
            }
            Attributes(declaration, "name", "type", "minOccurs", "maxOccurs", "form", "nillable", "default", "fixed", "block");
            var name = Name(declaration);var ns = Form(declaration, "form", defaultForm) == "qualified" ? targetNamespace : "";
            Check(names.Add(XName.Get(name, ns)), "Competing direct all element particles.");
            var min = Occurs(declaration, "minOccurs", 1);var max = SequenceMaximum(declaration, mixedAll);
            var integerPair = min == 2 && max == 2 && members.Count == 1 && declarations.Count == 1 &&
                ns.Length == 0 && IsIntegerPairAll(complex, group, declaration, targetNamespace);
            if (mixedAll)
                Require(min == 0 && (max is >= 1 and <= ScalarSequenceOccurrenceLimit || max == int.MaxValue &&
                        (string?)declaration.Attribute("maxOccurs") == "unbounded") && Elements(declaration).Count == 0,
                    "Mixed all requires optional local anyType members.", NativeDecimalUnsupportedReason.DeclarationShape);
            else Require(integerPair || (min is 0 or 1 && (max == 1 || inlineLaxOpen && max == 2)),
                "All member occurrence is outside the first phase.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (IsAnyTypeElement(declaration))
            {
                Require(!ReadNillable(declaration) && !HasValueConstraint(declaration), "AnyType member nillability/value constraints are outside this profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                children.Add(CompileAnyTypeTerminal(declaration, name, min, max, ns, limits).Root);
                continue;
            }
            var inline = Elements(declaration);NativeType type;
            if (inline.Count == 0) type = ResolveScalarType(declaration, decimalType, stringType, booleanType, integerType, simple);
            else
            {
                Require(inline.Count == 1 && declaration.Attribute("type") is null && anonymousSimple.ContainsKey(inline[0]),
                    "Only admitted anonymous scalar all members are supported.", NativeDecimalUnsupportedReason.DeclarationShape);
                type = anonymousSimple[inline[0]];
            }
            children.Add(ElementDeclaration(declaration, name, type, min, max, ns));
        }
        if (inlineLaxOpen)
        {
            Require(minimum == 1 && children.All(child => !(interleave ?? suffix!.NamespaceConstraint).AllowsName(child.ExpandedName, false)),
                "Inline open all requires a required group disjoint from the wildcard.", NativeDecimalUnsupportedReason.DeclarationShape);
            return new NativeDecimalSchema(root, children.ToImmutable(), [], limits)
                { AllMinimum = minimum, StrictSuffix = suffix, Interleave = interleave, NestedProfile = true };
        }
        if (suffix is not null || interleave is not null)
        {
            Require(minimum == 1 && children.All(child =>
                    child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Type.IsComplex: false,
                        Type.IsCompound: false, Type.IsAnyType: false } &&
                    ReferenceEquals(child, child.CanonicalDeclaration)),
                "Named open all requires required direct atomic members.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            return new NativeDecimalSchema(root, children.ToImmutable(), [], limits)
                { AllMinimum = minimum, StrictSuffix = suffix, Interleave = interleave, NestedProfile = true };
        }
        var tail = CompileContentWildcardTail(complex, targetNamespace);
        var attributes = tail.Uses;
        var assertions = tail.Assertions;
        Require(assertions.All(e => e.Name == Xs + "assert" && IsStructuralAssertion(e)), "All child-value assertion grammar is excluded.", NativeDecimalUnsupportedReason.AssertionGrammar);
        Require(assertions.Length <= 8, "All assertion capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        Require(assertions.Length == 0 || attributes.Length == 0, "Structural assertions with application attributes are excluded.", NativeDecimalUnsupportedReason.Attributes);
        return new NativeDecimalSchema(root, children.ToImmutable(), [], limits)
        {
            AllMinimum = minimum,
            MixedAll = mixedAll,
            CompiledAttributeWildcard = tail.Wildcard,
            AttributeUses = CompileAttributes(attributes, targetNamespace, attributeForm, decimalType, stringType, booleanType, integerType, simple, token),
            structuralAssertions = CompileStructuralAssertions(assertions, targetNamespace, assertionNamespace, token)
        };
    }
    private void AssessAll(XElement owner, NativeDecimalSchema plan, ImmutableArray<NativeElementState>.Builder states,
        NativePatternBudget budget, CancellationToken token)
    {
        if (!plan.MixedAll)
            foreach (var text in owner.Nodes().OfType<XText>())
                Check(IsWhitespace(text.Value), "Element-only all contains non-whitespace text.");
        Require(owner.Nodes().All(n => n is XElement or XText or XComment or XProcessingInstruction), "All container comments or processing instructions are excluded.");
        var nodes = owner.Elements().ToArray();
        if (nodes.Length == 0 && plan.AllMinimum == 0) return;
        var counts = new Dictionary<XName, int>();
        var exhausted = 0;
        var wildcardCount = 0;
        Require((plan.StrictSuffix is null && plan.Interleave is null && plan.siblingWildcard is null) ||
            nodes.Length <= ScalarSequenceOccurrenceLimit,
            "Open all child capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var position = 0;
        for (; position < nodes.Length && (plan.StrictSuffix is null || exhausted < plan.Children.Length); position++)
        {
            token.ThrowIfCancellationRequested();
            var node = nodes[position];
            var selected = plan.Children.FirstOrDefault(c => c.MatchParticleName(node.Name) is not null);
            if (selected is null && plan.siblingWildcard is { } wildcard)
            {
                Check(++wildcardCount <= wildcard.Maximum, "All wildcard occurrence exceeds its maximum.");
                AssessOpenContentChild(node, wildcard.Constraint, states, budget, token);
                continue;
            }
            if (plan.Interleave is { } interleave && (selected is null || counts.GetValueOrDefault(selected.ExpandedName) >= selected.MaxOccurs))
            {
                AssessOpenContentChild(node, interleave, states, budget, token);
                continue;
            }
            if (selected is null && plan.StrictSuffix is not null) break;
            Check(selected is not null, "No all member matches the original expanded name.");
            var count = counts.GetValueOrDefault(selected!.ExpandedName) + 1;
            Check(count <= selected.MaxOccurs, "All member exceeds its occurrence maximum.");
            if (plan.MixedAll)
                Require(position < ExtendedSequenceCapacity(plan.Root.Type),
                    "Mixed all child capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            counts[selected.ExpandedName] = count;
            if (count == selected.MaxOccurs) exhausted++;
            var actual = selected.MatchParticleName(node.Name)!;
            if (actual.Type.IsAnyType)
            {
                Require(node.Attributes().All(a => a.IsNamespaceDeclaration), "All anyType terminal attributes await separate qualification.", NativeDecimalUnsupportedReason.Attributes);
                Require(!node.HasElements, "All anyType terminal descendants await separate qualification.", NativeDecimalUnsupportedReason.DeclarationShape);
                Require(node.Nodes().All(n => n is XText or XComment or XProcessingInstruction), "AnyType terminal XML node is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                states.Add(ContainerValueState(node, actual, actual.Type));
                continue;
            }
            InstanceAttributes(node);
            Check(!node.HasElements, "Scalar all member contains elements.");
            Require(node.Nodes().All(n => n is XText or XComment or XProcessingInstruction), "Scalar all comments or processing instructions are excluded.");
            states.Add(AssessElementScalar(node, actual, budget));
        }
        foreach (var member in plan.Children)
        {
            token.ThrowIfCancellationRequested();
            Check(counts.GetValueOrDefault(member.ExpandedName) >= member.MinOccurs, "Required all member is absent.");
        }
        if (plan.StrictSuffix is not null)
            AssessStrictSuffix(nodes, ref position, plan, states, budget, token);
    }
}
