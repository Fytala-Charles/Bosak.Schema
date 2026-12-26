// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 November 2026
// PURPOSE              : Compiles and assesses bounded direct choice models with physical-order facts.
// SPECIAL NOTES        : Bounded direct scalar alternatives; preserve original physical node and declaration identity.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 23-11-2026     | Adopt qualified bounded native choice |
//                      | Charles Korthout | 0.2   | 25-11-2026     | Recognize admitted attribute-group references before owner assertions |
//                      | Charles Korthout | 0.3   | 25-11-2026     | Admit closed scalar global references with existing compositor occurrence limits |
//                      | Charles Korthout | 0.4   | 25-11-2026     | Preserve simple nillability and actual typed-empty values |
//                      | Charles Korthout | 0.5   | 25-11-2026     | Validate scalar element constraints against provided original values |
//                      | Charles Korthout | 0.6 | 26-11-2026     | Preserve original comment and PI nodes while validating content contributions |
//                      | Charles Korthout | 0.7   | 26-11-2026     | Retain strict wildcard plans on bounded all/choice roots.                                 |
//                      | Charles Korthout | 0.8   | 27-11-2026     | Admit text-only anyType alternatives with bounded repeated physical-order values.         |
//                      | Charles Korthout | 0.9  | 01-12-2026     | Allow head and member names within one selected choice particle                          |
//                      | Charles Korthout | 0.10  | 01-12-2026     | Accept explicit block overrides on admitted atomic compositor elements                   |
//                      | Charles Korthout | 0.11  | 06-12-2026     | Assess repeated product branches in physical order.                                      |
//                      | Charles Korthout | 0.12  | 08-12-2026     | Admit a single required choice branch with a named empty complex type.                   |
//                      | Charles Korthout | 0.13  | 08-12-2026     | Preserve implicit anySimpleType and compare supplied fixed attribute text.               |
//                      | Charles Korthout | 0.14  | 08-12-2026     | Admit grouped fixed attributes and original integer references in a choice.              |
//                      | Charles Korthout | 0.15  | 08-12-2026     | Preserve implicit anySimpleType on local attributes in the grouped choice profile.       |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.16  | 08-12-2026     | Preserve owner paths for repeated occurrences of a complex choice branch.                |
//                      | Charles Korthout | 0.17  | 08-12-2026     | Enforce the unbounded NOTATION record assessment budget.                                |
//                      | Charles Korthout | 0.18  | 09-12-2026     | Prototype repeating scalar choice with a typed union self key.                            |
//                      | Charles Korthout | 0.19  | 09-12-2026     | Assess strict catalog choices using original complex declarations.                        |
//                      | Charles Korthout | 0.20  | 09-12-2026     | Assess shared bounded string declarations under a strict catalog choice.                  |
//                      | Charles Korthout | 0.21  | 15-12-2026     | Count nested sections and validate each choice occurrence independently.                 |
//                      | Charles Korthout | 0.22  | 18-12-2026     | Compile one or two occurrences of a single required local alternative.                  |
//                      | Charles Korthout | 0.23  | 19-12-2026     | Match each repeated named terminal choice independently within reference bounds.         |
//                      | Charles Korthout | 0.24  | 19-12-2026     | Reuse scalar validation and competing-name checks for nested typed choices.              |
//                      | Charles Korthout | 0.25  | 19-12-2026     | Accept one named choice child with a fixed int and two string attributes.                |
//                      | Charles Korthout | 0.26  | 20-12-2026     | Bound repeated wildcard owners independently of scalar leaf counts.                      |
//                      | Charles Korthout | 0.27  | 21-12-2026     | Resolve substitution members independently in bounded repeated scalar choices.           |
//                      | Charles Korthout | 0.28  | 23-12-2026     | Admit one optional terminal in a named qualified choice.                                 |
//                      | Charles Korthout | 0.29  | 24-12-2026     | Compile and match a bounded string sequence or singleton choice.                         |
//                      | Charles Korthout | 0.30  | 25-12-2026     | Admit one required nested sequence choice before four scalar fields.                     |
//                      | Charles Korthout | 0.31  | 25-12-2026     | Accept the buyer type bound by the direct order item selector.                           |
//                      | Charles Korthout | 0.32  | 26-12-2026     | Dispatch integer and empty attributed children in a strict catalog choice.               |
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml.Linq;
using Bosak.XPath.Core.Xdm;
namespace Bosak.Schema;
internal sealed partial class NativeDecimalSchema
{
    private int? ChoiceMinimum { get; init; }
    private bool notationChoice { get; init; }
    private int? notationChoiceRecordCapacity { get; init; }
    private int? RepeatedChoiceMaximum { get; init; }
    private int? TerminalChoiceMaximum { get; init; }

    private static NativeDecimalSchema CompileNamedChoice(BoundGroup binding, NativeDeclaration root,
        string targetNamespace, NativeNumericLimits limits)
    {
        var children = ImmutableArray.CreateBuilder<NativeDeclaration>(2);
        foreach (var member in Elements(binding.Particle))
        {
            var name = Name(member);
            Check(children.Count == 0 || children[0].Name != name, "Competing named choice alternatives.");
            children.Add(CompileAnyTypeTerminal(member, name, 1, 1, targetNamespace, limits).Root);
        }
        return new NativeDecimalSchema(root, children.MoveToImmutable(), [], limits)
        {
            ChoiceMinimum = binding.Minimum,
            TerminalChoiceMaximum = binding.Maximum
        };
    }

    private const int RepeatedChoiceScalarLimit = 24;
    private bool scalarChoiceUnionKey;
    private bool strictCatalogChoice;
    private bool restrictedGroupChoice;
    private int strictCatalogChoiceScalarWidth = 2;

    private static XElement? FindStrictCatalogChoice(XElement element) =>
        element.Name == Xs + "element" && element.Attribute("type") is null &&
        Elements(element) is [var complex] && complex.Name == Xs + "complexType" &&
        Elements(complex) is [var choice] && choice.Name == Xs + "choice" &&
        Collapse((string?)choice.Attribute("maxOccurs") ?? "") == "unbounded" &&
        Elements(choice) is [var any] && any.Name == Xs + "any" && Elements(any).Count == 0 &&
        Collapse((string?)any.Attribute("namespace") ?? "##any") == "##any" &&
        Collapse((string?)any.Attribute("processContents") ?? "strict") == "strict" ? choice : null;

    private static bool HasRestrictedGroupChoice(XElement schema) =>
        schema.Attribute("defaultAttributes") is null && schema.Attribute("targetNamespace") is not null &&
        schema.Elements(Xs + "attributeGroup").ToArray() is [var group] && IsFixedGroupRestriction(Elements(group)) &&
        schema.Elements(Xs + "element").ToArray() is [_, _, _, _] entries &&
        entries.Count(e => FindStrictCatalogChoice(e) is not null) == 1 &&
        entries.Count(e => e.Attribute("type") is not null && !e.HasElements) == 3 &&
        schema.Elements(Xs + "complexType").ToArray() is [_, _] owners &&
        owners.All(t => Elements(t) is [var use] && use.Name == Xs + "attributeGroup" &&
            use.Attribute("ref") is not null && ResolveTypeName(use, "ref") ==
                XName.Get(Name(group), TargetNamespace(schema, true)));

    private static bool HasBoundedStrictCatalogChoice(XElement schema) =>
        HasRestrictedGroupChoice(schema) ||
        schema.Attribute("defaultAttributes") is null &&
        schema.Elements(Xs + "element").ToArray() is [_, _, _] elements &&
        elements.Count(element => FindStrictCatalogChoice(element) is not null) == 1 &&
        elements.Count(element => element.Attribute("type") is not null && Elements(element).Count == 0) == 2;

    private static bool HasStringStrictCatalogChoice(XElement schema, string targetNamespace)
    {
        if (targetNamespace.Length == 0) return false;
        var typedElements = schema.Elements(Xs + "element").Where(element => element.Attribute("type") is not null).ToArray();
        if (typedElements is not [var first, var second]) return false;
        var name = ResolveTypeName(first);
        return name.NamespaceName == targetNamespace && name == ResolveTypeName(second) &&
            schema.Elements(Xs + "simpleType").Any(type => Name(type) == name.LocalName &&
                Elements(type) is [var restriction] && restriction.Name == Xs + "restriction" &&
                Elements(restriction) is [var original, var minimum] && original.Name == Xs + "simpleType" &&
                minimum.Name == Xs + "minLength" && Elements(original) is [var basis] &&
                basis.Name == Xs + "restriction" && basis.Attribute("base") is not null &&
                ResolveTypeName(basis, "base") == Xs + "string" && Elements(basis).Count == 0);
    }

    private static bool AdmitsStrictCatalogChoiceMember(NativeDecimalSchema plan) =>
        plan.Root is { IsNillable: false, ValueConstraint: null, Type:
            { Name: not null, ContentType: null, MixedContent: false, IsComplexRestriction: false } } &&
        plan.NestedProfile && !plan.HasRootIdentityConstraint && plan.globalBooleanAlternative is null &&
        plan.AttributeUses.IsEmpty && plan.AttributeWildcard is null && plan.StrictSuffix is null && plan.Interleave is null &&
        plan.ChoiceMinimum is null && plan.AllMinimum is null &&
        plan.structuralAssertions.IsEmpty && !plan.assertEvenIntegerChild &&
        plan.Children.Length == 2 && plan.Children.All(child =>
            child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Container: null } &&
            child.Type.NamespaceUri == Xs.NamespaceName && child.SubstitutionMembers.IsEmpty &&
            child.LocalTypeAlternatives.IsEmpty && ReferenceEquals(child, child.CanonicalDeclaration)) &&
        plan.Children.Count(child => child.Type.Name == "int") == 1 &&
        plan.Children.Count(child => child.Type.Name == "boolean") == 1;

    private void AssessStrictCatalogChoice(XElement[] nodes, NativeDecimalSchema plan,
        ImmutableArray<NativeElementState>.Builder states, ImmutableArray<NativeElementState>.Builder attributes,
        NativePatternBudget budget, CancellationToken token)
    {
        Check(nodes.Length != 0, "Required strict choice is empty.");
        Require(nodes.Length <= ScalarSequenceOccurrenceLimit / plan.strictCatalogChoiceScalarWidth, "Strict choice scalar capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        for (var index = 0; index < nodes.Length; index++)
        {
            token.ThrowIfCancellationRequested();
            var node = nodes[index];
            Check(roots.TryGetValue(node.Name, out var global), "Strict choice has no original global declaration.");
            Require(!global!.strictCatalogChoice && node.Attribute(Xsi + "type") is null,
                "Recursive or overridden strict choice assessment is outside the profile.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            if (plan.strictCatalogChoiceScalarWidth == 1 && !global.Root.Type.IsComplex)
            {
                InstanceAttributes(node);
                Check(!node.HasElements, "Atomic wildcard child cannot contain elements.");
                states.Add(AssessElementScalar(node, global.Root, budget));
            }
            else AssessContainer(node, global.Root, global, states, attributes, [index], token, budget);
        }
    }

    private static XElement? FindScalarChoiceUnionKey(XElement complex, XElement constraint, string targetNamespace) =>
        targetNamespace.Length != 0 && constraint.Name == Xs + "key" &&
        Elements(complex) is [var choice] && choice.Name == Xs + "choice" &&
        Collapse((string?)choice.Attribute("maxOccurs") ?? "") == "unbounded" &&
        Elements(choice) is [var first, var second] && IsUnboundedGlobalReference(first) && IsUnboundedGlobalReference(second) &&
        Elements(constraint) is [var selector, var field] && selector.Name == Xs + "selector" &&
        field.Name == Xs + "field" && IsRootSelfField(field) ? choice : null;

    private static XName[] ReadScalarChoiceUnionSelector(XElement constraint)
    {
        var selector = Elements(constraint)[0];
        Attributes(selector, "xpath");
        Require(Elements(selector).Count == 0 && selector.Attribute("xpath") is { Value.Length: <= 256 },
            "Expected one bounded scalar choice selector.", NativeDecimalUnsupportedReason.DeclarationShape);
        var steps = selector.Attribute("xpath")!.Value.Split('|');
        Require(steps.Length == 2, "Scalar choice selector requires exactly two union operands.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        return steps.Select(step => ResolveIdentityConstraintName(selector, allowDescendantSelector: true, unionStep: step)).ToArray();
    }

    private static NativeDecimalSchema CompileScalarChoiceUnionKey(XElement complex, NativeDeclaration root, XElement choice,
        XElement constraint, string targetNamespace, NativeNumericLimits limits)
    {
        Attributes(complex);
        Attributes(choice, "maxOccurs");
        var names = ReadScalarChoiceUnionSelector(constraint).ToHashSet();
        var children = Elements(choice).Select(branch =>
            CompileElementReference(branch, allowComplex: false, allowExtendedSequence: true)!).ToImmutableArray();
        Require(names.Count == 2 && names.SetEquals(children.Select(branch => branch.ExpandedName)) &&
            children.All(branch => branch is { MinOccurs: 1, MaxOccurs: int.MaxValue, SubstitutionMembers.IsEmpty: true } &&
                branch.CanonicalDeclaration is { IsNillable: false, ValueConstraint: null } &&
                branch.NamespaceUri == targetNamespace && branch.Type.NamespaceUri == Xs.NamespaceName) &&
            children.Count(branch => branch.Type.Name == "string") == 1 &&
            children.Count(branch => branch.Type.Name == "decimal") == 1,
            "Scalar choice key requires the two qualified non-nillable string and decimal references.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        return new NativeDecimalSchema(root, children, [], limits)
        {
            NestedProfile = true, ChoiceMinimum = 1, scalarChoiceUnionKey = true
        };
    }

    private void AssessScalarChoiceUnionKey(XElement[] nodes, NativeDecimalSchema plan,
        ImmutableArray<NativeElementState>.Builder states, NativePatternBudget budget, CancellationToken token)
    {
        Check(nodes.Length != 0, "Required choice is empty.");
        Require(nodes.Length <= ScalarSequenceOccurrenceLimit, "Repeated choice scalar capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        var strings = new HashSet<string>(StringComparer.Ordinal);
        var decimals = new HashSet<XdmExactDecimal>();
        foreach (var node in nodes)
        {
            token.ThrowIfCancellationRequested();
            var branch = plan.Children.FirstOrDefault(child => child.ExpandedName == node.Name);
            Check(branch is not null, "No choice alternative matches the original expanded name.");
            var value = AssessElementScalar(node, branch!, budget);
            if (value.StringValue is { } text)
                Check(strings.Add(text), "Key constraint has a duplicate value.");
            else
            {
                Check(value.TypedValue.HasValue, "Key requires every selected field.");
                Check(decimals.Add(value.TypedValue.GetValueOrDefault()), "Key constraint has a duplicate value.");
            }
            states.Add(value);
        }
    }

    private void AssessRepeatedChoice(XElement[] nodes, NativeDecimalSchema plan,
        ImmutableArray<NativeElementState>.Builder states, ImmutableArray<NativeElementState>.Builder attributes,
        NativePatternBudget budget, CancellationToken token)
    {
        Check(nodes.Length >= plan.ChoiceMinimum && nodes.Length <= plan.RepeatedChoiceMaximum,
            "Repeated choice occurrence violation.");
        if (plan.childAttributeWildcards)
            Require(nodes.Length <= ScalarSequenceOccurrenceLimit, "Wildcard choice owner capacity exceeded.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
        var scalars = 0;
        for (var index = 0; index < nodes.Length; index++)
        {
            token.ThrowIfCancellationRequested();
            var node = nodes[index];
            var branch = plan.Children.FirstOrDefault(child => child.ExpandedName == node.Name);
            Check(branch is not null, "No choice alternative matches the original expanded name.");
            var start = attributes.Count;
            scalars += plan.scopedChoice ? node.Elements().Take(ScalarSequenceOccurrenceLimit + 1).Count()
                : branch!.Container!.Children.Length;
            Require(scalars <= (plan.scopedChoice ? ScalarSequenceOccurrenceLimit : RepeatedChoiceScalarLimit), "Repeated choice scalar capacity exceeded.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            AssessContainer(node, branch!, branch!.Container!, states, attributes, [index], token, budget);
            if (plan.scopedKey is { } key) CheckScopedReferences(attributes, start, key);
        }
    }
    internal static bool WithinTerminalChoiceBounds(int count, int minimum, int maximum) =>
        count >= minimum && count <= maximum;

    private static NativeDeclaration? MatchChoiceParticle(NativeDecimalSchema plan, XName name)
    {
        foreach (var child in plan.Children)
            if (child.MatchParticleName(name) is { } actual) return actual;
        return null;
    }

    private static bool IsRepeatedSingletonChoice(XElement complex, XElement group)
    {
        if (group.Attribute("minOccurs") is null || complex.Attribute("name") is not { } typeName ||
            complex.Parent is not { } schema || schema.Name != Xs + "schema" ||
            schema.Elements().Count() != 2 || schema.Element(Xs + "element") is not { } owner ||
            owner.HasElements || owner.Attribute("type") is null ||
            ResolveTypeName(owner) != XName.Get(Collapse(typeName.Value)) ||
            Elements(group) is not [var member] || member.Name != Xs + "element" ||
            member.Attribute("name") is null || Elements(member).Count != 0)
            return false;

        Attributes(schema);
        Attributes(owner, "name", "type");
        Attributes(complex, "name");
        Attributes(member, "name");
        return true;
    }

    // Store sequence declarations in order followed by the single alternative.
    private bool hasSequenceBranch { get; init; }

    private static bool IsNestedSequenceChoice(XElement schema, XElement choice)
    {
        if (schema.Elements(Xs + "complexType").ToArray() is not [var first, var second] ||
            schema.Elements().Any(e => e.Name != Xs + "complexType" && e.Name != Xs + "simpleType" &&
                e.Name != Xs + "element") || schema.Elements(Xs + "element").ToArray() is not [var entry] ||
            entry.Attribute("type") is null || entry.HasElements) return false;
        var owner = first == choice ? second : first;
        if (ResolveTypeName(entry) != XName.Get(Name(owner)) ||
            Elements(owner) is not [var sequence, ..] || sequence.Name != Xs + "sequence" ||
            Elements(sequence) is not [var local, _, _, _, _] ||
            sequence.Attributes().Any(a => !a.IsNamespaceDeclaration)) return false;
        var members = Elements(owner);
        if (members.Count > 1)
        {
            if (members is not [_, var attribute] || attribute.Name != Xs + "attribute" ||
                (string?)attribute.Attribute("use") != "required" || attribute.Attribute("type") is null ||
                ResolveTypeName(attribute) != Xs + "string" || attribute.HasElements) return false;
            Attributes(attribute, "name", "type", "use");
        }
        Attributes(owner, "name");
        foreach (var field in Elements(sequence))
        {
            if (field.Name != Xs + "element" || field.HasElements || field.Attribute("type") is null ||
                field.Attribute("name") is null) return false;
            Attributes(field, "name", "type");
            var type = ResolveTypeName(field);
            if (field == local)
            {
                if (type != XName.Get(Name(choice))) return false;
            }
            else if (type.NamespaceName != Xs.NamespaceName || type.LocalName == "anyType")
            {
                if (!schema.Elements(Xs + "simpleType").Any(t => type == XName.Get(Name(t)))) return false;
            }
        }
        return true;
    }

    private static NativeDecimalSchema CompileSequenceChoice(XElement complex, XElement group,
        NativeDeclaration root, NativeType stringType, NativeNumericLimits limits, bool orderBuyer)
    {
        var schema = complex.Parent;
        Require(schema?.Name == Xs + "schema" && schema.Attributes().All(a => a.IsNamespaceDeclaration) &&
            (Elements(schema).Count == 2 || orderBuyer || IsNestedSequenceChoice(schema, complex)) &&
            schema.Elements(Xs + "element").SingleOrDefault() is { } owner &&
            owner.Attribute("type") is not null && !owner.HasElements &&
            owner.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "type") &&
            complex.Attribute("name") is not null && Elements(complex).Count == 1,
            "Sequence choice requires one named type and one root.", NativeDecimalUnsupportedReason.DeclarationShape);
        Attributes(complex, "name");
        var branches = Elements(group);
        Require(branches.Count == 2 && branches.Count(b => b.Name == Xs + "sequence") == 1 &&
            branches.Count(b => b.Name == Xs + "element") == 1,
            "Expected one sequence and one scalar alternative.", NativeDecimalUnsupportedReason.DeclarationShape);
        var sequence = group.Element(Xs + "sequence")!;
        Attributes(sequence);
        var fields = Elements(sequence);
        Require(fields.Count is >= 2 and <= 8, "Sequence choice requires two to eight fields.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        var children = ImmutableArray.CreateBuilder<NativeDeclaration>();
        var names = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i <= fields.Count; i++)
        {
            var field = i == fields.Count ? group.Element(Xs + "element")! : fields[i];
            Attributes(field, "name", "type", "minOccurs", "maxOccurs");
            Require(field.Name == Xs + "element" && Elements(field).Count == 0 &&
                field.Attribute("type") is not null && ResolveTypeName(field) == Xs + "string",
                "Sequence choice requires local string elements.", NativeDecimalUnsupportedReason.DeclarationShape);
            var min = Occurs(field, "minOccurs", 1);
            Require((min == 1 || min == 0 && i > 0 && i < fields.Count - 1) && Occurs(field, "maxOccurs", 1) == 1,
                "Only interior sequence fields may be optional.", NativeDecimalUnsupportedReason.DeclarationShape);
            var name = Name(field);
            Require(names.Add(name), "Sequence choice requires distinct names.", NativeDecimalUnsupportedReason.DeclarationShape);
            children.Add(ElementDeclaration(field, name, stringType, min, 1, ""));
        }
        return new NativeDecimalSchema(root, children.ToImmutable(), [], limits)
            { ChoiceMinimum = 1, hasSequenceBranch = true };
    }

    private void AssessSequenceChoice(XElement[] nodes, NativeDecimalSchema plan,
        ImmutableArray<NativeElementState>.Builder states, NativePatternBudget budget, CancellationToken token)
    {
        var children = plan.Children;
        var single = nodes.Length > 0 && nodes[0].Name == children[^1].ExpandedName;
        var index = 0;
        var end = single ? children.Length : children.Length - 1;
        for (var i = single ? end - 1 : 0; i < end; i++)
        {
            token.ThrowIfCancellationRequested();
            var field = children[i];
            if (index == nodes.Length || nodes[index].Name != field.ExpandedName)
            {
                Check(field.MinOccurs == 0, "Missing or out-of-order choice field.");
                continue;
            }
            var node = nodes[index++];
            InstanceAttributes(node);
            Check(!node.HasElements, "Scalar choice field contains elements.");
            states.Add(AssessElementScalar(node, field, budget));
        }
        Check(index == nodes.Length, "Unexpected child after choice branch.");
    }

    private static NativeDecimalSchema? TryCompileChoice(XElement complex, NativeDeclaration root,
        string targetNamespace, string defaultForm, string attributeForm, string assertionNamespace,
        NativeType decimalType, NativeType stringType, NativeType? booleanType, NativeType? integerType,
        Dictionary<XName, NativeType> simple, Dictionary<XElement, NativeType> anonymousSimple,
        NativeNumericLimits limits, CancellationToken token, Func<XName, NativeDecimalSchema?>? resolveComplex = null,
        List<XElement>? typedAlternatives = null, bool orderBuyer = false)
    {
        var members = Elements(complex);
        if (members.Count == 0 || typedAlternatives is null && members[0].Name != Xs + "choice") return null;
        token.ThrowIfCancellationRequested();
        var group = members[0];
        if (typedAlternatives is null) Attributes(group, "minOccurs", "maxOccurs");
        var minimum = Occurs(group, "minOccurs", 1);var maximum = Occurs(group, "maxOccurs", 1);
        var repeatedSingleton = maximum == 2 && minimum == 1 && targetNamespace.Length == 0 &&
            members.Count == 1 && IsRepeatedSingletonChoice(complex, group);
        var repeatedScalar = typedAlternatives is null && minimum == 1 && maximum is >= 2 and <= 1000 &&
            members.Count == 1 && targetNamespace.Length != 0 && !root.Type.MixedContent &&
            Elements(group) is [var first, var second] &&
            (first.Attribute("ref") is null) != (second.Attribute("ref") is null);
        Require(repeatedScalar || repeatedSingleton || (minimum is 0 or 1 && maximum == 1),
            "Outer choice occurrence is outside the first phase.", NativeDecimalUnsupportedReason.DeclarationShape);
        if (typedAlternatives is null && targetNamespace.Length == 0 && minimum == 1 && maximum == 1 &&
            complex.Attribute("name") is not null && group.Element(Xs + "sequence") is not null)
            return CompileSequenceChoice(complex, group, root, stringType, limits, orderBuyer);
        var declarations = typedAlternatives ?? Elements(group);
        Require(declarations.Count is >= 1 and <= 16, "Choice source alternative capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var children = ImmutableArray.CreateBuilder<NativeDeclaration>();var names = new HashSet<XName>();
        // A single optional alternative admits empty content. A nonempty match
        // still consumes exactly one child from one of the two branches.
        var nullablePair = typedAlternatives is null && minimum == 1 && maximum == 1 &&
            members.Count == 1 && declarations.Count == 2 && !root.Type.MixedContent &&
            complex.Attribute("name") is not null && complex.Parent?.Name == Xs + "schema" &&
            targetNamespace.Length != 0 && defaultForm == "qualified" &&
            declarations.All(e => e.Name == Xs + "element" && e.Attribute("name") is not null &&
                !e.HasElements && e.Attributes().All(a => a.IsNamespaceDeclaration ||
                    a.Name == "name" || a.Name == "minOccurs" || a.Name == "maxOccurs") &&
                Occurs(e, "maxOccurs", 1) == 1) &&
            declarations.Count(e => Occurs(e, "minOccurs", 1) == 0) == 1;
        var groupedBranch = false;
        foreach(var declaration in declarations)
        {
            token.ThrowIfCancellationRequested();
            Require(declaration.Name == Xs + "element", "Choice requires direct scalar element alternatives.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (CompileElementReference(declaration, allowComplex: false) is { } reference)
            {
                Check(reference.RegisterParticleNames(names), "Competing referenced element particles.");
                Require(reference.MinOccurs == 1 && reference.MaxOccurs is >= 1 and <= 16, "Referenced member occurrence outside compositor profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                children.Add(reference); continue;
            }
            Attributes(declaration, "name", "type", "minOccurs", "maxOccurs", "form", "nillable", "default", "fixed", "block");
            var name = Name(declaration);var ns = Form(declaration, "form", defaultForm) == "qualified" ? targetNamespace : "";
            Check(names.Add(XName.Get(name, ns)), "Competing direct choice element particles.");
            var min = Occurs(declaration, "minOccurs", 1);var max = Occurs(declaration, "maxOccurs", 1);
            Require((min == 1 || nullablePair && min == 0) && max >= 1, "Nullable alternatives are outside the first phase.", NativeDecimalUnsupportedReason.DeclarationShape);
            Require(max <= 16, "Choice branch capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            if (IsAnyTypeElement(declaration))
            {
                Require(!ReadNillable(declaration) && !HasValueConstraint(declaration), "AnyType alternative nillability/value constraints are outside this profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                // Each occurrence of this singleton group consumes exactly one copy of the same declaration.
                children.Add(CompileAnyTypeTerminal(declaration, name, min, repeatedSingleton ? maximum : max, ns, limits).Root);
                continue;
            }
            var inline = Elements(declaration);NativeType type;
            if (minimum == 1 && max == 1 && declarations.Count == 1 &&
                (members.Count == 1 || members is [_, var rootAttribute] && rootAttribute.Name == Xs + "attribute" &&
                    rootAttribute.Attribute("ref") is not null) &&
                !root.Type.MixedContent && complex.Parent is { } owner && owner.Name == Xs + "element" &&
                owner.Parent is { } schema && schema.Name == Xs + "schema" && schema.Attribute("defaultAttributes") is null &&
                inline.Count == 0 && declaration.Attribute("type") is not null &&
                !ReadNillable(declaration) && !HasValueConstraint(declaration) && declaration.Attribute("block") is null &&
                resolveComplex?.Invoke(ResolveTypeName(declaration)) is { } nested)
            {
                groupedBranch = AdmitsGroupedComplexChoiceBranch(nested);
                if (groupedBranch || members.Count == 1 &&
                    (AdmitsSingleComplexChoiceBranch(nested) || AdmitsFixedIntegerGroup(nested)))
                {
                    children.Add(ElementDeclaration(declaration, name, nested.Root.Type, min, max, ns, nested));
                    continue;
                }
            }

            if (inline.Count == 0) type = ResolveScalarType(declaration, decimalType, stringType, booleanType, integerType, simple);
            else
            {
                Require(inline.Count == 1 && declaration.Attribute("type") is null && anonymousSimple.ContainsKey(inline[0]),
                    "Only admitted anonymous scalar choice alternatives are supported.", NativeDecimalUnsupportedReason.DeclarationShape);
                type = anonymousSimple[inline[0]];
            }
            children.Add(ElementDeclaration(declaration, name, type, min, max, ns));
        }
        if (repeatedScalar)
        {
            static bool IsScalar(NativeDeclaration item) =>
                item.Container is null && !item.IsNillable && item.ValueConstraint is null &&
                item.Type.NamespaceUri == Xs.NamespaceName && item.Type.Name is "boolean" or "int";

            var head = children[0].NamespaceUri.Length == 0 ? children[1] : children[0];
            var local = ReferenceEquals(head, children[0]) ? children[1] : children[0];
            Require(children.All(item => item.MaxOccurs == 1 && IsScalar(item)) &&
                head.NamespaceUri == targetNamespace && !head.SubstitutionMembers.IsEmpty &&
                head.SubstitutionMembers.Values.All(IsScalar) && local.NamespaceUri.Length == 0 &&
                ReferenceEquals(local, local.CanonicalDeclaration),
                "Repeated scalar choice requires a substitution head and a local scalar.",
                NativeDecimalUnsupportedReason.DeclarationShape);
        }
        var tail = CompileContentWildcardTail(complex, targetNamespace);
        var attributes = tail.Uses;
        var assertions = tail.Assertions;
        Require(assertions.All(e => e.Name == Xs + "assert" && IsStructuralAssertion(e)), "Choice child-value assertion grammar is excluded.", NativeDecimalUnsupportedReason.AssertionGrammar);
        Require(assertions.Length <= 8, "Choice assertion capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        Require(assertions.Length == 0 || attributes.Length == 0, "Structural assertions with application attributes are excluded.", NativeDecimalUnsupportedReason.Attributes);
        var uses = CompileAttributes(attributes, targetNamespace, attributeForm, decimalType, stringType,
            booleanType, integerType, simple, token);
        Require(!groupedBranch || uses.IsEmpty || uses is [var rootUse] && IsChoiceIntegerReference(rootUse),
            "Grouped choice root attributes require an optional global integer reference.", NativeDecimalUnsupportedReason.Attributes);
        return new NativeDecimalSchema(root, children.ToImmutable(), [], limits)
        {
            ChoiceMinimum = nullablePair ? 0 : minimum,
            TerminalChoiceMaximum = repeatedScalar ? maximum : null,
            CompiledAttributeWildcard = tail.Wildcard,
            AttributeUses = uses,
            structuralAssertions = CompileStructuralAssertions(assertions, targetNamespace, assertionNamespace, token)
        };
    }
    private static bool AdmitsFixedIntegerGroup(NativeDecimalSchema plan) =>
        plan.Root.Type is { Name: not null, EmptyContent: true } && plan.AttributeWildcard is null &&
        plan.Children.IsEmpty && plan.structuralAssertions.IsEmpty && plan.AttributeUses.Length == 3 &&
        plan.AttributeUses.All(use => use.MinOccurs == 0 && use.NamespaceUri.Length == 0 &&
            ReferenceEquals(use, use.CanonicalDeclaration) && use.Type.NamespaceUri == Xs.NamespaceName &&
            (use.ValueConstraint is null ? use.Type.Name == "string" :
                use.ValueConstraint.IsFixed && use.Type.Name == "int")) &&
        plan.AttributeUses.Count(use => use.ValueConstraint is not null) == 1;

    private static bool AdmitsSingleComplexChoiceBranch(NativeDecimalSchema plan) =>
        plan.Root.Type is { Name: not null, EmptyContent: true } && plan.AttributeWildcard is null &&
        plan.Children.IsEmpty && plan.structuralAssertions.IsEmpty &&
        plan.AttributeUses is [{ ValueConstraint.IsFixed: true,
            Type: { Name: "string" or "anySimpleType", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } attribute] &&
        ReferenceEquals(attribute, attribute.CanonicalDeclaration);

    private static bool AdmitsGroupedComplexChoiceBranch(NativeDecimalSchema plan)
    {
        if (plan.Root.Type is not { Name: not null, EmptyContent: true } || plan.AttributeWildcard is not null ||
            !plan.Children.IsEmpty || !plan.structuralAssertions.IsEmpty || plan.AttributeUses.Length is not (4 or 5))
            return false;

        var localUses = plan.AttributeUses.Where(attribute => ReferenceEquals(attribute, attribute.CanonicalDeclaration)).ToArray();
        return localUses.Length == 4 && localUses.All(attribute => attribute is
                { MinOccurs: 0, Type: { Name: "string" or "anySimpleType", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } }) &&
            localUses.Count(attribute => attribute.ValueConstraint is not null) == 1 &&
            localUses.Any(attribute => attribute.NamespaceUri.Length != 0 && attribute.ValueConstraint is { IsFixed: true }) &&
            plan.AttributeUses.Where(attribute => !ReferenceEquals(attribute, attribute.CanonicalDeclaration))
                .All(IsChoiceIntegerReference);
    }

    private static bool IsChoiceIntegerReference(NativeDeclaration use) =>
        !ReferenceEquals(use, use.CanonicalDeclaration) && use is
            { MinOccurs: 0, ValueConstraint: null, Type: { Name: "integer", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } &&
        use.CanonicalDeclaration.ValueConstraint is null;

    private void AssessChoice(XElement owner, NativeDecimalSchema plan, ImmutableArray<NativeElementState>.Builder states,
        ImmutableArray<NativeElementState>.Builder attributes, NativePatternBudget budget, CancellationToken token)
    {
        foreach(var text in owner.Nodes().OfType<XText>()) Check(IsWhitespace(text.Value), "Element-only choice contains non-whitespace text.");
        Require(owner.Nodes().All(n => n is XElement or XText or XComment or XProcessingInstruction), "Choice container comments or processing instructions are excluded.");
        var nodes = owner.Elements().ToArray();
        if (plan.hasSequenceBranch)
        {
            AssessSequenceChoice(nodes, plan, states, budget, token);
            return;
        }
        if (plan.strictCatalogChoice)
        {
            AssessStrictCatalogChoice(nodes, plan, states, attributes, budget, token);
            return;
        }
        if (plan.scalarChoiceUnionKey)
        {
            AssessScalarChoiceUnionKey(nodes, plan, states, budget, token);
            return;
        }
        if (plan.RepeatedChoiceMaximum is not null)
        {
            AssessRepeatedChoice(nodes, plan, states, attributes, budget, token);
            return;
        }
        if (nodes.Length == 0) { Check(plan.ChoiceMinimum == 0, "Required choice is empty.");return; }
        NativeDeclaration? selected = null;
        if (plan.TerminalChoiceMaximum is { } maximum)
            Check(WithinTerminalChoiceBounds(nodes.Length, plan.ChoiceMinimum!.Value, maximum), "Terminal choice occurrence violation.");
        else
        {
            selected = plan.Children.FirstOrDefault(c => c.MatchParticleName(nodes[0].Name) is not null);
            Check(selected is not null, "No choice alternative matches the original expanded name.");
            Check(nodes.Length >= selected!.MinOccurs && nodes.Length <= selected.MaxOccurs, "Choice selected occurrence violation.");
        }
        for (var index = 0; index < nodes.Length; index++)
        {
            var node = nodes[index];
            token.ThrowIfCancellationRequested();
            var actual = selected is null
                ? MatchChoiceParticle(plan, node.Name)
                : selected.MatchParticleName(node.Name);
            Check(actual is not null, "Choice mixes alternatives.");
            if (actual!.Type.IsAnyType)
            {
                Require(node.Attributes().All(a => a.IsNamespaceDeclaration), "Choice anyType terminal attributes await separate qualification.", NativeDecimalUnsupportedReason.Attributes);
                Require(!node.HasElements, "Choice anyType terminal descendants await separate qualification.", NativeDecimalUnsupportedReason.DeclarationShape);
                Require(node.Nodes().All(n => n is XText or XComment or XProcessingInstruction), "AnyType alternative XML node is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                states.Add(ContainerValueState(node, actual, actual.Type));
                continue;
            }
            if (actual.Container is { } nested)
            {
                if (plan.notationChoiceRecordCapacity is { } capacity)
                    Require(index < capacity, "NOTATION choice record capacity exceeded.",
                        NativeDecimalUnsupportedReason.RepresentationCapacity);
                if (plan.notationChoice)
                    Require(node.Elements().All(child => !child.HasElements && child.Attributes().All(IsNamespaceOrLocationHint)),
                        "NOTATION choice record children must be text-only leaves.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                AssessContainer(node, actual, nested, states, attributes, [index], token, budget, allowDeclarationAbsent: false);
                continue;
            }
            InstanceAttributes(node);Check(!node.HasElements, "Scalar choice alternative contains elements.");
            Require(node.Nodes().All(n => n is XText or XComment or XProcessingInstruction), "Scalar choice comments or processing instructions are excluded.");
            states.Add(AssessElementScalar(node, actual, budget));
        }
    }
}
