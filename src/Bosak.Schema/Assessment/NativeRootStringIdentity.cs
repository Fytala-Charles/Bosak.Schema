// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 09 December 2026
// PURPOSE              : Bind and assess a bounded single-field root identity-constraint pair.
// SPECIAL NOTES        : Part of the native document-assessment profile.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 09-12-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 09-12-2026     | Assess ordered string tuples with an equivalent same-root keyref.                        |
//                      | Charles Korthout | 0.3   | 09-12-2026     | Bind a scalar self-key to direct or descendant table row references.                     |
//                      | Charles Korthout | 0.4   | 09-12-2026     | Assess a standalone local key or unique with existing field cardinality rules.           |
//                      | Charles Korthout | 0.5   | 09-12-2026     | Bind a local standalone key to an explicit repeated string self field.                   |
//                      | Charles Korthout | 0.6   | 09-12-2026     | Bind and compare boolean and exact decimal values in a local self-unique.                |
//                      | Charles Korthout | 0.7   | 09-12-2026     | Bind one local attribute key over the original empty owner.                              |
//                      | Charles Korthout | 0.8   | 09-12-2026     | Experiment with a qualified named table unique.                                           |
//                      | Charles Korthout | 0.9   | 09-12-2026     | Bind standalone table uniqueness to ordered child and attribute tuples.                   |
//                      | Charles Korthout | 0.10  | 09-12-2026     | Bind unqualified rows in the bounded empty foreign-selector route.                        |
//                      | Charles Korthout | 0.11  | 09-12-2026     | Recognize the scoped integer simple-content unique shape.                                 |
//                      | Charles Korthout | 0.12  | 15-12-2026     | Bind string content keys, optional attribute references and closed table wildcard fields. |
//                      | Charles Korthout | 0.13  | 15-12-2026     | Bind ordered pairs of local string attributes on empty rows.                             |
//                      | Charles Korthout | 0.14  | 15-12-2026     | Resolve child-axis and namespace wildcards against the single closed row declaration.    |
//                      | Charles Korthout | 0.15  | 15-12-2026     | Bind paired string fields by selector in either particle order.                          |
//                      | Charles Korthout | 0.16  | 15-12-2026     | Bind a required terminal on repeated named rows without attributes.                     |
//                      | Charles Korthout | 0.17  | 16-12-2026     | Bind repeated string-content keys and compare assessed singleton references.            |
//                      | Charles Korthout | 0.18  | 16-12-2026     | Allow finite and mixed maxima on the bounded paired identity plan.                      |
//                      | Charles Korthout | 0.19  | 16-12-2026     | Bind a member selector to the row shape while preserving its expanded name.             |
//                      | Charles Korthout | 0.20  | 16-12-2026     | Check selected child field types and bind optional string attributes by name.           |
//                      | Charles Korthout | 0.21  | 16-12-2026     | Bind and assess a nested attribute keyref against the whole row key set.                |
//                      | Charles Korthout | 0.22  | 16-12-2026     | Check nested attribute fields against the assessed string leaf and its extension.       |
//                      | Charles Korthout | 0.23  | 18-12-2026     | Bind unique and key self fields on repeated global strings.                              |
//                      | Charles Korthout | 0.24  | 18-12-2026     | Bind optional local string attributes for both key and unique constraints.               |
//                      | Charles Korthout | 0.25  | 18-12-2026     | Bind a wildcard key field to the single qualified string row.                            |
//                      | Charles Korthout | 0.26  | 19-12-2026     | Bind namespace wildcards and named child or descendant fields on qualified rows.         |
//                      | Charles Korthout | 0.27  | 19-12-2026     | Preserve no-namespace descendant selectors over named qualified string tables.           |
//                      | Charles Korthout | 0.28  | 19-12-2026     | Bind foreign fields for empty local selections on qualified anonymous tables.            |
//                      | Charles Korthout | 0.29  | 19-12-2026     | Bind optional string attributes by name and resolve fixed reference values.              |
//                      | Charles Korthout | 0.30  | 20-12-2026     | Resolve explicit child names in scalar self-key reference fields.                        |
//                      | Charles Korthout | 0.31  | 20-12-2026     | Bind qualified two-field keys and require complete keys on selected descendants.         |
//                      | Charles Korthout | 0.32  | 20-12-2026     | Bind one qualified child attribute per source row against a global attribute key.        |
//                      | Charles Korthout | 0.33  | 20-12-2026     | Recognize a prefixed unique field backed by a supplied foreign declaration.              |
//                      | Charles Korthout | 0.34  | 20-12-2026     | Bind a nested key on a required mixed child across all selected table rows.              |
//                      | Charles Korthout | 0.35  | 23-12-2026     | Bind a direct self field and compare instance-selected local strings.                    |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Numerics;
using System.Xml;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private sealed record RootStringField(XName Selector, XName Name, bool IsAttribute, bool IsSelf = false, bool EmptyComplex = false, XName? SelectorChild = null, string? FixedValue = null);
    private sealed record RootStringIdentity(RootStringField Key, RootStringField? Reference, bool IsKey);
    private RootStringIdentity? rootStringIdentity;
    private bool typedSelfUnique;

    private static bool IsLocalStringFieldConstraint(XElement complex, XElement constraint) =>
        (constraint.Name == Xs + "key" || constraint.Name == Xs + "unique") &&
        Elements(complex) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var owner] && IsUnboundedGlobalReference(owner) &&
        Elements(constraint) is [var selector, var field] &&
        selector.Name == Xs + "selector" && field.Name == Xs + "field" &&
        Collapse((string?)selector.Attribute("xpath") ?? "") is var selectorPath &&
        selectorPath.StartsWith(".//", StringComparison.Ordinal) && IsLocalIdentityName(selectorPath[3..]) &&
        (IsLocalIdentityName(Collapse((string?)field.Attribute("xpath") ?? "")) ||
         constraint.Name == Xs + "unique" && complex.Parent?.Parent is { } schema &&
         schema.Elements(Xs + "element").Any(e => e.Annotation<NativeImportedTypeNamespace>() is not null) &&
         ((string?)field.Attribute("xpath"))?.Contains(':') == true);

    private static XElement? FindLocalAttributeIdentityParticle(XElement complex, XElement constraint)
    {
        if ((constraint.Name != Xs + "key" && constraint.Name != Xs + "unique") ||
            Elements(complex) is not [var sequence] ||
            sequence.Name != Xs + "sequence" || Elements(sequence) is not [var owner] ||
            !IsUnboundedGlobalReference(owner) || Elements(constraint) is not [var selector, var field] ||
            selector.Name != Xs + "selector" || field.Name != Xs + "field")
            return null;

        var selectorPath = Collapse((string?)selector.Attribute("xpath") ?? "");
        var fieldPath = Collapse((string?)field.Attribute("xpath") ?? "");
        return selectorPath.StartsWith(".//", StringComparison.Ordinal) && IsLocalIdentityName(selectorPath[3..]) &&
            fieldPath.StartsWith('@') && IsLocalIdentityName(fieldPath[1..]) ? owner : null;
    }

    private static bool AdmitsLocalAttributeIdentityOwner(NativeDecimalSchema owner) =>
        owner.Root is { NamespaceUri: "", ValueConstraint: null, Type: { Name: null, EmptyContent: true, MixedContent: false } } &&
        owner.Children.IsEmpty && owner.AttributeWildcard is null && owner.structuralAssertions.IsEmpty &&
        owner.AttributeUses is [{ NamespaceUri: "", MinOccurs: 0, ValueConstraint: null,
            Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } attribute] &&
        ReferenceEquals(attribute, attribute.CanonicalDeclaration);

    private static bool IsEmptyStringOwner(NativeDecimalSchema owner) =>
        owner.Root is { NamespaceUri: "", IsNillable: false, ValueConstraint: null,
            Type: { Name: null, EmptyContent: true, MixedContent: false } } &&
        owner.Children.IsEmpty && owner.AttributeWildcard is null && owner.structuralAssertions.IsEmpty &&
        owner.AttributeUses.Length is 1 or 2 && owner.AttributeUses.All(use =>
            use is { NamespaceUri: "", MinOccurs: 0,
                Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } &&
            ReferenceEquals(use, use.CanonicalDeclaration));

    private static bool HasTwoOptionalStrings(NativeDecimalSchema owner) =>
        IsEmptyStringOwner(owner) && owner.AttributeUses.Length == 2 &&
        owner.AttributeUses.All(use => use.ValueConstraint is null);

    private static bool IsAttributeReferencePair(XElement complex) =>
        complex.Parent?.Parent is { } schema && schema.Name == Xs + "schema" &&
        schema.Attribute("targetNamespace") is null && schema.Attribute("defaultAttributes") is null &&
        RootIdentityConstraints(complex.Parent) is [var target, var reference] &&
        reference.Name == Xs + "keyref" && (target.Name == Xs + "key" || target.Name == Xs + "unique") &&
        Elements(complex) is [var sequence] && Elements(sequence) is [var first, var second] &&
        IsUnboundedGlobalReference(first) && IsUnboundedGlobalReference(second);

    private static bool IsFixedStringOwner(NativeDecimalSchema owner) =>
        IsEmptyStringOwner(owner) && owner.AttributeUses is [{ ValueConstraint: { IsFixed: true, LexicalForm: not null } }];

    private static void CompileLocalAttributeIdentity(XElement element, XElement complex, XElement constraint,
        NativeDecimalSchema plan, HashSet<string> identityNames)
    {
        Attributes(element, "name");
        Attributes(complex);
        Attributes(constraint, "name", "id");
        Check(identityNames.Add(Name(constraint)), "Duplicate identity-constraint name.");
        _ = ReadIdentityConstraintId(constraint);
        var members = Elements(constraint);
        var selector = ReadRootStringPath(members[0], allowDescendant: true, out _);
        var field = ReadRootStringPath(members[1], allowDescendant: false, out var isAttribute);
        Require(complex.Parent?.Parent?.Attribute("xpathDefaultNamespace") is null &&
            plan.Children is [{ MaxOccurs: int.MaxValue, Container: { } container } owner] &&
            (AdmitsLocalAttributeIdentityOwner(container) || constraint.Name == Xs + "key" && HasTwoOptionalStrings(container)) &&
            selector == owner.ExpandedName &&
            (constraint.Name == Xs + "key" || !container.Root.IsNillable) &&
            isAttribute && container.AttributeUses.Any(use => field == use.ExpandedName) && owner.SubstitutionMembers.IsEmpty,
            constraint.Name == Xs + "key"
                ? "The local attribute key requires its original repeated empty owner and unqualified string attribute."
                : "Local uniqueness requires a non-nillable empty owner and its optional string attribute.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        plan.rootStringIdentity = new(new(selector, field, true), null, IsKey: constraint.Name == Xs + "key");
    }

    private static bool IsLocalIdentityName(string lexical)
    {
        if (lexical.Length == 0) return false;
        try { return XmlConvert.VerifyNCName(lexical) == lexical; }
        catch (XmlException) { return false; }
    }

    private static bool IsLocalStringSelfConstraint(XElement complex, XElement constraint) =>
        (constraint.Name == Xs + "key" || constraint.Name == Xs + "unique") &&
        IsLocalSelfConstraint(complex, constraint, Xs + "string");

    private bool localStringUnique;

    private static XElement? LocalStringUniqueChild(XElement element, XElement constraint)
    {
        if (element.Parent is not { } schema || schema.Name != Xs + "schema" ||
            schema.Elements().Take(2).Count() != 1 || schema.Attribute("xpathDefaultNamespace") is not null ||
            schema.Attribute("defaultAttributes") is not null || schema.Attribute("blockDefault") is not null ||
            constraint.Name != Xs + "unique" || Elements(element) is not [var complex, var unique] ||
            unique != constraint || complex.Name != Xs + "complexType" ||
            Elements(complex) is not [var sequence] || sequence.Name != Xs + "sequence" ||
            Collapse((string?)sequence.Attribute("maxOccurs") ?? "") != "unbounded" ||
            Elements(sequence) is not [var child] || child.Name != Xs + "element" ||
            child.Attribute("type") is null || ResolveTypeName(child) != Xs + "anySimpleType" ||
            child.Attribute("name") is null || Elements(child).Count != 0 ||
            Form(child, "form", Form(schema, "elementFormDefault", "unqualified")) != "unqualified" ||
            Elements(constraint) is not [var selector, var field] || selector.Name != Xs + "selector" ||
            field.Name != Xs + "field" || !IsRootSelfField(field) || Elements(selector).Count != 0 ||
            selector.Attribute("xpath") is not { Value.Length: <= 256 } path)
            return null;

        var step = Collapse(path.Value);
        if (step.StartsWith("./", StringComparison.Ordinal)) step = step[2..];
        if (!IsLocalIdentityName(step) || step != Name(child)) return null;
        Attributes(element, "name");
        Attributes(complex);
        Attributes(sequence, "maxOccurs");
        Attributes(child, "name", "type", "form");
        Attributes(constraint, "name");
        Attributes(selector, "xpath");
        return child;
    }

    private static NativeType SelectUniqueString(XElement node, NativeDeclaration declaration, NativeType stringType)
    {
        var request = node.Attribute(Xsi + "type");
        Require(request is not null && node.Attribute(Xsi + "nil") is null &&
            ReadInstanceTypeName(node, request) == Xs + "string",
            "Local self-field uniqueness requires an explicit string type without nil.",
            NativeDecimalUnsupportedReason.ValueType);
        CheckInstanceRestrictionAllowed(declaration);
        return stringType;
    }

    private static void CheckUniqueStrings(ImmutableArray<NativeElementState>.Builder states, int start)
    {
        var values = new HashSet<string>(StringComparer.Ordinal);
        for (var index = start; index < states.Count; index++)
        {
            var text = states[index].StringValue;
            Require(text is not null, "Unique requires an assessed string.", NativeDecimalUnsupportedReason.ValueType);
            Check(values.Add(text!), "Duplicate string identity-constraint value.");
        }
    }

    private static bool IsLocalTypedSelfUnique(XElement complex, XElement constraint) =>
        constraint.Name == Xs + "unique" && IsLocalSelfConstraint(complex, constraint, Xs + "anyType");

    private static bool IsLocalSelfConstraint(XElement complex, XElement constraint, XName fieldType)
    {
        if (Elements(complex) is not [var sequence] ||
            sequence.Name != Xs + "sequence" || Elements(sequence) is not [var owner] ||
            !IsUnboundedGlobalReference(owner) || Elements(constraint) is not [var selector, var field] ||
            selector.Name != Xs + "selector" || field.Name != Xs + "field" ||
            Collapse((string?)field.Attribute("xpath") ?? "") != "." ||
            complex.Parent?.Parent is not { } schema)
            return false;

        var path = Collapse((string?)selector.Attribute("xpath") ?? "");
        if (!path.StartsWith(".//", StringComparison.Ordinal) || !IsLocalIdentityName(path[3..]))
            return false;

        var reference = ResolveTypeName(owner, "ref");
        return reference.NamespaceName.Length == 0 && schema.Elements(Xs + "element").Any(declaration =>
            declaration.Attribute("name") is { } name && Collapse(name.Value) == reference.LocalName &&
            declaration.Attribute("type") is not null && ResolveTypeName(declaration) == fieldType);
    }

    private static void CompileLocalTypedSelfUnique(XElement element, XElement complex, XElement constraint,
        NativeDecimalSchema plan, HashSet<string> identityNames)
    {
        Attributes(element, "name");
        Attributes(complex);
        Attributes(constraint, "name", "id");
        Check(identityNames.Add(Name(constraint)), "Duplicate identity-constraint name.");
        _ = ReadIdentityConstraintId(constraint);
        var members = Elements(constraint);
        var selector = ReadRootStringPath(members[0], allowDescendant: true, out _);
        Require(IsRootSelfField(members[1]) && complex.Parent?.Parent?.Attribute("xpathDefaultNamespace") is null &&
            plan.Children is [{ MaxOccurs: int.MaxValue, IsNillable: false, ValueConstraint: null, Type.IsAnyType: true } owner] &&
            owner.ExpandedName == selector && owner.SubstitutionMembers.IsEmpty,
            "The typed self-unique requires the original repeated anyType declaration and local XPath defaults.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        plan.typedSelfUnique = true;
    }

    private NativeElementState AssessTypedSelfUniqueValue(XElement node, NativeDeclaration declaration,
        NativePatternBudget patternBudget, HashSet<(bool? Boolean, BigInteger Coefficient, int Scale)> values)
    {
        Require(node.Attribute(Xsi + "type") is not null && node.Attribute(Xsi + "nil") is null,
            "The typed self-unique requires an explicit atomic type without xsi:nil.",
            NativeDecimalUnsupportedReason.ValueType);
        var type = ResolveInstanceType(node, declaration, allowAnyTypeRootOverride: true);
        Require(ReferenceEquals(type, BooleanType) || ReferenceEquals(type, DecimalType),
            "The typed self-unique supports built-in boolean and decimal values.",
            NativeDecimalUnsupportedReason.ValueType);
        Check(node.Attributes().All(IsAdmittedInstanceAttribute), "A simple type cannot govern application attributes.");
        Check(!node.HasElements, "A simple type cannot govern child elements.");
        var state = AssessElementScalar(node, declaration, patternBudget, type);
        var identity = state.BooleanValue is { } boolean
            ? ((bool?)boolean, BigInteger.Zero, 0)
            : ((bool?)null, state.TypedValue!.Value.Coefficient, state.TypedValue.Value.Scale);
        Check(values.Add(identity), "Duplicate typed identity-constraint value.");
        return state with { NormalizedStringValue = NormalizedScalarText(state, node.Value) };
    }

    private static void CompileLocalStringSelfConstraint(XElement element, XElement complex, XElement constraint,
        NativeDecimalSchema plan, HashSet<string> identityNames)
    {
        Attributes(element, "name");
        Attributes(complex);
        Attributes(constraint, "name", "id");
        Check(identityNames.Add(Name(constraint)), "Duplicate identity-constraint name.");
        _ = ReadIdentityConstraintId(constraint);
        var members = Elements(constraint);
        var selector = ReadRootStringPath(members[0], allowDescendant: true, out _);
        Require(IsRootSelfField(members[1]) && complex.Parent?.Parent?.Attribute("xpathDefaultNamespace") is null &&
            plan.Children is [{ MaxOccurs: int.MaxValue, IsNillable: false, Container: null, ValueConstraint: null,
                Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } owner] &&
            owner.ExpandedName == selector && owner.SubstitutionMembers.IsEmpty &&
            (constraint.Name == Xs + "key" ||
                owner.CanonicalDeclaration is { IsNillable: false, ValueConstraint: null }),
            constraint.Name == Xs + "key"
                ? "The local self-key requires the original repeated string declaration and local XPath defaults."
                : "Local uniqueness requires the original repeated string declaration and local XPath defaults.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        plan.rootStringIdentity = new(new(selector, selector, false, IsSelf: true), null, IsKey: constraint.Name == Xs + "key");
    }

    private static void CompileLocalStringFieldConstraint(XElement element, XElement complex, XElement constraint,
        NativeDecimalSchema plan, HashSet<string> identityNames)
    {
        Attributes(element, "name");
        Attributes(complex);
        Attributes(constraint, "name", "id");
        Check(identityNames.Add(Name(constraint)), "Duplicate identity-constraint name.");
        _ = ReadIdentityConstraintId(constraint);
        Require(plan.boundedStringTable && complex.Parent?.Parent?.Attribute("xpathDefaultNamespace") is null,
            "The local key or unique requires a bounded string table and local XPath defaults.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var members = Elements(constraint);
        var selector = ReadRootStringPath(members[0], allowDescendant: true, out _);
        var field = ReadRootStringPath(members[1], allowDescendant: false, out _);
        var owner = plan.Children[0];
        Require(selector == owner.ExpandedName && field == owner.Container!.Children[0].ExpandedName &&
            selector != field, "The local key or unique must select only the table owner and its string child.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        plan.rootStringIdentity = new(new(selector, field, false), null, constraint.Name == Xs + "key");
    }

    internal NativeDecimalSchema? AttributeExtension { get; private set; }

    private static bool AdmitsNestedAttributeRow(NativeDecimalSchema row) =>
        row.Root is { NamespaceUri: "", IsNillable: false, ValueConstraint: null, Type.MixedContent: false } &&
        row.AttributeUses.IsEmpty && row.AttributeWildcard is null && row.Interleave is null &&
        row.ChoiceMinimum is null && row.AllMinimum is null &&
        row.Children is [
            { NamespaceUri: "", MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null,
              Container: { AttributeWildcard: null, Root.Type: { EmptyContent: true } or { MixedContent: true } } child } owner,
            { NamespaceUri: "", MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Container: null,
              Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } key] &&
        owner.SubstitutionMembers.IsEmpty && key.SubstitutionMembers.IsEmpty &&
        row.Root.ExpandedName != owner.ExpandedName && row.Root.ExpandedName != key.ExpandedName &&
        child.Children.IsEmpty && child.AttributeUses.Length is 1 or 2 &&
        child.AttributeUses.All(use => use is { NamespaceUri: "", MinOccurs: 0, ValueConstraint: null,
            Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } &&
            ReferenceEquals(use, use.CanonicalDeclaration));

    private static bool AdmitsMixedKeyRow(NativeDecimalSchema row) =>
        row.Root is { NamespaceUri: "", IsNillable: false, ValueConstraint: null,
            Type: { Name: not null, MixedContent: false, IsComplexRestriction: false } } &&
        row.AttributeUses.IsEmpty && row.AttributeWildcard is null && row.Interleave is null &&
        row.StrictSuffix is null && row.OptionalElementWildcard is null && row.structuralAssertions.IsEmpty &&
        row.ChoiceMinimum is null && row.AllMinimum is null &&
        row.Children is [
            { Container: null, Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } },
            { Container: { Root.Type: { Name: null, MixedContent: true }, AttributeWildcard: null } leaf }] &&
        leaf.Children.IsEmpty && leaf.AttributeUses is [{ NamespaceUri: "", MinOccurs: 0, ValueConstraint: null,
            Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } }] &&
        row.Children.All(c => c is { NamespaceUri: "", MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null } &&
            ReferenceEquals(c, c.CanonicalDeclaration) && c.LocalTypeAlternatives.IsEmpty && c.SubstitutionMembers.IsEmpty);

    private static bool IsNestedMixedKey(XElement complex, XElement key) =>
        key.Name == Xs + "key" && IsNestedAttributeReference(key) &&
        Elements(complex) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var row] && row.Name == Xs + "element" && row.Attribute("ref") is not null;

    private static void CompileNestedMixedKey(XElement element, XElement complex, XElement key,
        NativeDecimalSchema plan, HashSet<string> names)
    {
        Attributes(element, "name");
        Attributes(complex);
        Attributes(key, "name", "id");
        Check(names.Add(Name(key)), "Duplicate identity-constraint name.");
        _ = ReadIdentityConstraintId(key);
        Require(element.Parent?.Attribute("xpathDefaultNamespace") is null &&
            plan.Children is [{ Container: { } row } particle] && particle.SubstitutionMembers.IsEmpty &&
            AdmitsMixedKeyRow(row), "Expected a mixed row with a required string prefix.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var owner = plan.Children[0];
        var child = owner.Container!.Children[1];
        var steps = Elements(key);
        Attributes(steps[0], "xpath");
        var name = ReadRootStringPath(steps[1], false, out var attribute);
        Require(Elements(steps[0]).Count == 0 && attribute && name == child.Container!.AttributeUses[0].ExpandedName &&
            Collapse(steps[0].Attribute("xpath")!.Value) == $".//{owner.ExpandedName}/{child.ExpandedName}",
            "Expected the selected mixed child's local attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
        plan.rootStringIdentity = new(new(owner.ExpandedName, name, true, SelectorChild: child.ExpandedName), null, true);
    }

    private static bool IsNestedAttributeReference(XElement reference) =>
        Elements(reference) is [var selector, var field] && selector.Name == Xs + "selector" &&
        field.Name == Xs + "field" && selector.Attribute("xpath") is { Value.Length: <= 256 } path &&
        Collapse(path.Value) is var token && token.StartsWith(".//", StringComparison.Ordinal) &&
        token[3..].Split('/') is [var row, var child] && IsLocalIdentityName(row) && IsLocalIdentityName(child);

    private static void CompileNestedAttributeReference(XElement element, XElement complex, XElement key,
        XElement reference, NativeDecimalSchema plan, HashSet<string> identityNames)
    {
        ValidateRootStringConstraints(element, complex, key, reference, "", identityNames);
        Require(element.Parent?.Attribute("xpathDefaultNamespace") is null &&
            Elements(key) is [var selector, var field] && selector.Name == Xs + "selector" && field.Name == Xs + "field" &&
            plan.Children is [{ Container: { } row, IsNillable: false } particle] &&
            particle.SubstitutionMembers.IsEmpty && AdmitsNestedAttributeRow(row),
            "Expected one local row with an attributed child and a string key.", NativeDecimalUnsupportedReason.DeclarationShape);

        var table = plan.Children[0];
        var children = table.Container!.Children;
        var keySteps = Elements(key);
        var rowName = ReadRootStringPath(keySteps[0], true, out _);
        var keyName = ReadRootStringPath(keySteps[1], false, out var keyAttribute);
        var steps = Elements(reference);
        Attributes(steps[0], "xpath");
        var attribute = ReadRootStringPath(steps[1], false, out var isAttribute);
        Require(rowName == table.ExpandedName && !keyAttribute && keyName == children[1].ExpandedName &&
            Elements(steps[0]).Count == 0 && Collapse(steps[0].Attribute("xpath")!.Value) == $".//{rowName}/{children[0].ExpandedName}" &&
            isAttribute && children[0].Container is { } leaf &&
            (leaf.AttributeExtension ?? leaf).AttributeUses.Any(use => use.ExpandedName == attribute),
            "The nested selector must address the declared child and a local string attribute.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        plan.rootStringIdentity = new(new(rowName, keyName, false),
            new(rowName, attribute, true, SelectorChild: children[0].ExpandedName), IsKey: true);
    }

    private static bool IsQualifiedNestedPair(XElement complex) =>
        complex.Parent?.Parent is { } schema && schema.Name == Xs + "schema" &&
        schema.Attribute("targetNamespace") is not null && schema.Attribute("defaultAttributes") is null &&
        schema.Attribute("xpathDefaultNamespace") is null &&
        RootIdentityConstraints(complex.Parent) is [var key, var reference] &&
        key.Name == Xs + "key" && reference.Name == Xs + "keyref" &&
        Elements(complex) is [var sequence] && Elements(sequence) is [var row, var target] &&
        IsRepeatedNamedRow(row) && IsUnboundedGlobalReference(target);

    private static bool AdmitsQualifiedAttributeOwner(NativeDecimalSchema owner, string ns) =>
        ns.Length != 0 && owner.Root.NamespaceUri == ns && owner.Root.LocalTypeAlternatives.IsEmpty &&
        owner.globalBooleanAlternative is null && owner.Interleave is null && owner.StrictSuffix is null &&
        owner.OptionalElementWildcard is null &&
        owner.Root is { IsNillable: false, ValueConstraint: null, Type: { Name: null, EmptyContent: true, MixedContent: false } } &&
        owner.Children.IsEmpty && owner.AttributeWildcard is null && owner.structuralAssertions.IsEmpty &&
        owner.AttributeUses is [{ MinOccurs: 0, ValueConstraint: null,
            Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } use] &&
        use.NamespaceUri == ns && ReferenceEquals(use, use.CanonicalDeclaration);

    private static bool AdmitsQualifiedReferenceRow(NativeDecimalSchema row, string ns) =>
        row.Root.Type is { Name: not null, MixedContent: false, IsComplexRestriction: false } &&
        row.Root.Type.NamespaceUri == ns && row.AttributeUses.IsEmpty && row.AttributeWildcard is null &&
        row.Interleave is null && row.StrictSuffix is null && row.OptionalElementWildcard is null &&
        row.AllMinimum is null && row.ChoiceMinimum is null && row.structuralAssertions.IsEmpty &&
        row.Children is [{ MinOccurs: 1, MaxOccurs: 1, Container: { } leaf, IsNillable: false, ValueConstraint: null } child] &&
        child.NamespaceUri == ns && child.LocalTypeAlternatives.IsEmpty && child.SubstitutionMembers.IsEmpty &&
        ReferenceEquals(child, child.CanonicalDeclaration) && AdmitsQualifiedAttributeOwner(leaf, ns);

    private static RootStringField ReadQualifiedAttributePath(XElement constraint, bool nested)
    {
        var parts = Elements(constraint);
        Require(parts is [_, _] && parts[0].Name == Xs + "selector" && parts[1].Name == Xs + "field",
            "Expected one selector and one field.", NativeDecimalUnsupportedReason.DeclarationShape);
        foreach (var part in parts)
        {
            Attributes(part, "xpath");
            Require(Elements(part).Count == 0 && part.Attribute("xpath") is { Value.Length: <= 256 },
                "Expected a bounded attribute path.", NativeDecimalUnsupportedReason.DeclarationShape);
        }
        var selector = ResolveIdentityConstraintName(parts[0], allowDescendantSelector: true);
        var field = parts[1];
        var steps = Collapse(field.Attribute("xpath")!.Value).Split('/');
        Require(steps.Length == (nested ? 2 : 1) && steps[^1].StartsWith('@'),
            "Expected a qualified attribute field.", NativeDecimalUnsupportedReason.DeclarationShape);
        var child = nested ? ResolveIdentityConstraintName(field, unionStep: steps[0]) : null;
        var attribute = ResolveIdentityConstraintName(field, unionStep: steps[^1][1..]);
        return new(selector, attribute, true, SelectorChild: child);
    }

    private static void CompileRootStringIdentityPair(XElement element, XElement complex, XElement key,
        XElement reference, NativeDecimalSchema plan, string targetNamespace, HashSet<string> identityNames)
    {
        Require(plan.extendedComplexCapacity is not null && plan.Children is [{ Container: not null }, { Container: not null }] &&
            complex.Parent?.Parent?.Attribute("xpathDefaultNamespace") is null,
            "The root string identity pair requires the bounded two-reference sequence and local XPath defaults.",
            NativeDecimalUnsupportedReason.DeclarationShape);

        ValidateRootStringConstraints(element, complex, key, reference, targetNamespace, identityNames);
        if (IsQualifiedNestedPair(complex))
        {
            var sourceRow = plan.Children[0];
            var keyOwner = plan.Children[1];
            var leaf = sourceRow.Container!.Children.Single();
            var targetPath = ReadQualifiedAttributePath(key, false);
            var sourcePath = ReadQualifiedAttributePath(reference, true);
            Require(sourceRow.NamespaceUri == targetNamespace && keyOwner.NamespaceUri == targetNamespace &&
                keyOwner.SubstitutionMembers.IsEmpty && sourceRow.ExpandedName != keyOwner.ExpandedName &&
                leaf.ExpandedName != sourceRow.ExpandedName && leaf.ExpandedName != keyOwner.ExpandedName &&
                targetPath.Selector == keyOwner.ExpandedName && targetPath.Name == keyOwner.Container!.AttributeUses.Single().ExpandedName &&
                sourcePath.Selector == sourceRow.ExpandedName && sourcePath.SelectorChild == leaf.ExpandedName &&
                sourcePath.Name == leaf.Container!.AttributeUses.Single().ExpandedName,
                "Qualified key paths must match distinct declared elements and attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
            plan.rootStringIdentity = new(targetPath, sourcePath, IsKey: true);
            return;
        }
        // An unprefixed local XPath step can select no rows in a qualified sequence.
        // Match the declared local names to verify field shape even when the selector's namespace selects nothing.
        var keyField = BindRootStringField(key, plan.Children);
        var referenceField = BindRootStringField(reference, plan.Children);
        Require(keyField.Selector.LocalName != referenceField.Selector.LocalName,
            "The paired selectors must address distinct particles.", NativeDecimalUnsupportedReason.DeclarationShape);
        if (plan.Children.Any(child => HasTwoOptionalStrings(child.Container!) || IsFixedStringOwner(child.Container!)))
        {
            var source = plan.Children[0];
            var target = plan.Children[1];
            Require(IsAttributeReferencePair(complex) && source.SubstitutionMembers.IsEmpty &&
                target.SubstitutionMembers.IsEmpty && referenceField.IsAttribute && keyField.IsAttribute &&
                referenceField.Selector == source.ExpandedName && keyField.Selector == target.ExpandedName &&
                (AdmitsLocalAttributeIdentityOwner(source.Container!) && HasTwoOptionalStrings(target.Container!) ||
                 IsFixedStringOwner(source.Container!) && AdmitsLocalAttributeIdentityOwner(target.Container!) &&
                 key.Name == Xs + "key"),
                "Expected a local attribute reference followed by its string target.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            referenceField = referenceField with { FixedValue = source.Container!.AttributeUses[0].ValueConstraint?.LexicalForm };
        }
        plan.rootStringIdentity = new(keyField, referenceField, key.Name == Xs + "key");
    }

    private static XElement? RepeatedStringContent(XElement complex)
    {
        if (Elements(complex) is not [var group] || group.Name != Xs + "sequence" ||
            Elements(group) is not [var item] || item.Name != Xs + "element" ||
            Elements(item) is not [var type] || type.Name != Xs + "complexType" ||
            Elements(type) is not [var content] || content.Name != Xs + "simpleContent" ||
            Elements(content) is not [var extension] || extension.Name != Xs + "extension" ||
            extension.Attribute("base") is null || ResolveTypeName(extension, "base") != Xs + "string" ||
            Elements(extension) is not [var attribute] || attribute.Name != Xs + "attribute" ||
            attribute.Attribute("type") is null || ResolveTypeName(attribute) != Xs + "string" ||
            Elements(attribute).Count != 0 || Collapse((string?)attribute.Attribute("use") ?? "optional") != "optional")
            return null;

        var groupMax = Collapse((string?)group.Attribute("maxOccurs") ?? "1");
        var itemMax = Collapse((string?)item.Attribute("maxOccurs") ?? "1");
        return (groupMax, itemMax) is ("unbounded", "1") or ("1", "unbounded") ? item : null;
    }

    private static void CompileStringContentReference(XElement element, XElement complex, XElement key,
        XElement reference, NativeDecimalSchema plan, string targetNamespace, HashSet<string> identityNames)
    {
        Require(complex.Parent?.Parent?.Attribute("xpathDefaultNamespace") is null,
            "Simple content keys require local XPath defaults.", NativeDecimalUnsupportedReason.DeclarationShape);
        ValidateRootStringConstraints(element, complex, key, reference, targetNamespace, identityNames);
        var owner = plan.Children.Single();
        var attribute = owner.Container!.AttributeUses.Single();
        foreach (var constraint in new[] { key, reference })
        {
            var members = Elements(constraint);
            Require(members is [var selector, var field] && selector.Name == Xs + "selector" &&
                field.Name == Xs + "field" && ReadRootStringPath(selector, true, out _) == owner.ExpandedName &&
                (constraint == key ? IsRootSelfField(field) :
                    ReadRootStringPath(field, false, out var isAttribute) == attribute.ExpandedName && isAttribute),
                "Expected a self key and optional attribute reference on the same records.",
                NativeDecimalUnsupportedReason.DeclarationShape);
        }
        plan.rootStringIdentity = new(new(owner.ExpandedName, owner.ExpandedName, false, IsSelf: true),
            new(owner.ExpandedName, attribute.ExpandedName, true), IsKey: true);
    }

    private static bool IsWildcardStringField(XElement field, out XNamespace? requiredNamespace)
    {
        requiredNamespace = null;
        if (field.Attribute("xpath") is not { Value.Length: <= 256 } path) return false;
        var step = Collapse(path.Value);
        if (step.StartsWith("child::", StringComparison.Ordinal)) step = step[7..].TrimStart(' ');
        if (step != "*")
        {
            if (!step.EndsWith(":*", StringComparison.Ordinal)) return false;
            var prefix = step[..^2];
            Require(prefix != "xmlns" && IsLocalIdentityName(prefix), "Expected a namespace prefix.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            requiredNamespace = field.GetNamespaceOfPrefix(prefix);
            Require(requiredNamespace is not null, "Unknown wildcard namespace prefix.",
                NativeDecimalUnsupportedReason.DeclarationShape);
        }
        Attributes(field, "xpath");
        return Elements(field).Count == 0;
    }

    private static void CompileScalarSelfKey(XElement element, XElement complex, XElement key, XElement reference,
        NativeDecimalSchema plan, string targetNamespace, HashSet<string> identityNames)
    {
        Require(complex.Parent?.Parent?.Attribute("xpathDefaultNamespace") is null,
            "The scalar self-key requires local XPath defaults.", NativeDecimalUnsupportedReason.DeclarationShape);
        ValidateRootStringConstraints(element, complex, key, reference, targetNamespace, identityNames);
        var keyMembers = Elements(key);
        var referenceMembers = Elements(reference);
        Require(keyMembers is [_, _] && referenceMembers is [_, _] &&
            keyMembers[0].Name == Xs + "selector" && referenceMembers[0].Name == Xs + "selector" &&
            keyMembers[1].Name == Xs + "field" && referenceMembers[1].Name == Xs + "field",
            "The scalar self-key requires one selector and one field per constraint.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var keySelector = ReadRootStringPath(keyMembers[0], allowDescendant: true, out _);
        var ownerSelector = ReadRootStringPath(referenceMembers[0], allowDescendant: true, out _);
        var owner = plan.Children[0];
        // AdmitsUnboundedStringTable guarantees a closed model with a single possible child name.
        var rowName = IsWildcardStringField(referenceMembers[1], out var requiredNamespace)
            ? owner.Container!.Children.Single().ExpandedName
            : ReadRootStringPath(referenceMembers[1], allowDescendant: true, out _, allowNamedChild: true);
        var scalar = plan.Children[1];
        Require(IsRootSelfField(keyMembers[1]) && keySelector == scalar.ExpandedName &&
            ownerSelector == owner.ExpandedName && rowName == owner.Container!.Children[0].ExpandedName &&
            rowName != scalar.ExpandedName && rowName != owner.ExpandedName,
            "The scalar key must select itself and the reference must select only the table row.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        plan.rootStringIdentity = new(new(keySelector, keySelector, false, IsSelf: true),
            requiredNamespace is null || requiredNamespace == rowName.Namespace
                ? new(ownerSelector, rowName, false) : null, IsKey: true);
    }

    private static bool IsRootSelfField(XElement field)
    {
        Attributes(field, "xpath");
        return Elements(field).Count == 0 && field.Attribute("xpath") is { Value.Length: <= 256 } path &&
            Collapse(path.Value) == ".";
    }

    private static void ValidateRootStringConstraints(XElement element, XElement complex, XElement key,
        XElement reference, string targetNamespace, HashSet<string> identityNames)
    {
        Attributes(element, "name");
        Attributes(complex);
        Attributes(key, "name", "id");
        Attributes(reference, "name", "id", "refer");
        var keyName = Name(key);
        Check(identityNames.Add(keyName) && identityNames.Add(Name(reference)), "Duplicate identity-constraint name.");
        Check(ResolveTypeName(reference, "refer") == XName.Get(keyName, targetNamespace),
            "Key reference must name the key or unique constraint on the root.");
        var keyId = ReadIdentityConstraintId(key);
        var referenceId = ReadIdentityConstraintId(reference);
        Check(keyId is null || keyId != referenceId, "Duplicate identity-constraint ID.");
    }

    private static string? ReadIdentityConstraintId(XElement constraint)
    {
        if (constraint.Attribute("id") is not { } id) return null;
        var idValue = Collapse(id.Value);
        Check(IsLocalIdentityName(idValue), "Invalid identity-constraint ID.");
        return idValue;
    }

    private static bool IsLocalTableTupleUnique(XElement complex, XElement constraint) =>
        constraint.Name == Xs + "unique" &&
        Elements(complex) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var owner] && IsUnboundedGlobalReference(owner) &&
        Elements(constraint) is [var selector, var child, var attribute] &&
        selector.Name == Xs + "selector" && child.Name == Xs + "field" && attribute.Name == Xs + "field";

    private sealed record AttributeRowKey(XName Key, XName? Reference);
    private AttributeRowKey? attributeRowKey;

    private static XElement? StringAttributeParticle(XElement complex)
    {
        if (complex.Parent?.Parent is not { } schema || schema.Name != Xs + "schema" ||
            schema.Attribute("targetNamespace") is not null || schema.Attribute("defaultAttributes") is not null ||
            schema.Attribute("xpathDefaultNamespace") is not null ||
            Elements(complex) is not [var sequence] || sequence.Name != Xs + "sequence" ||
            Elements(sequence) is not [var use] || use.Name != Xs + "element" || use.Attribute("maxOccurs") is null)
            return null;

        var row = use;
        if (use.Attribute("ref") is not null)
        {
            if (Elements(use).Count != 0 || schema.Elements(Xs + "element").Where(e => e != complex.Parent)
                .ToArray() is not [var global] || (string?)global.Attribute("name") != Collapse(use.Attribute("ref")!.Value))
                return null;
            row = global;
        }
        if (Elements(row) is not [var body] || body.Name != Xs + "complexType" ||
            Elements(body) is not [var content] || content.Name != Xs + "simpleContent" ||
            Elements(content) is not [var extension] || extension.Name != Xs + "extension" ||
            extension.Attribute("base") is null || ResolveTypeName(extension, "base") != Xs + "string" ||
            Elements(extension) is not [var key, var reference] ||
            key.Name != Xs + "attribute" || reference.Name != Xs + "attribute" ||
            key.Attribute("type") is null || reference.Attribute("type") is null ||
            Collapse((string?)key.Attribute("use") ?? "") != "required" ||
            Collapse((string?)reference.Attribute("use") ?? "optional") != "optional")
            return null;
        var keyType = ResolveTypeName(key);
        if (keyType != Xs + "string" && keyType != Xs + "Name") return null;
        var referenceType = ResolveTypeName(reference);
        if (referenceType != keyType && !schema.Elements(Xs + "simpleType").Any(type =>
            referenceType.NamespaceName.Length == 0 && (string?)type.Attribute("name") == referenceType.LocalName &&
            Elements(type) is [var list] && list.Name == Xs + "list" && list.Attribute("itemType") is not null &&
            ResolveTypeName(list, "itemType") == keyType)) return null;
        return schema.Elements().All(e => e == complex.Parent || e == row || e.Name == Xs + "simpleType") ? use : null;
    }

    private void BindAttributeRowKey(XElement element, XElement complex, XElement[] constraints, HashSet<string> names)
    {
        var key = constraints[0];
        Require(key.Name == Xs + "key" && constraints.Length is 1 or 2,
            "Expected one attribute key and an optional reference.", NativeDecimalUnsupportedReason.DeclarationShape);
        if (constraints.Length == 2)
            ValidateRootStringConstraints(element, complex, key, constraints[1], "", names);
        else
        {
            Attributes(key, "name", "id");
            Check(names.Add(Name(key)), "Duplicate identity-constraint name.");
            _ = ReadIdentityConstraintId(key);
        }
        var particle = Children.Single();
        var uses = particle.Container!.AttributeUses;
        for (var i = 0; i < constraints.Length; i++)
        {
            Require(Elements(constraints[i]) is [var selector, var field] && selector.Name == Xs + "selector" &&
                field.Name == Xs + "field" && ReadRootStringPath(selector, true, out _) == particle.ExpandedName &&
                ReadRootStringPath(field, false, out var attribute) == uses[i].ExpandedName && attribute,
                "Expected a row selector and its declared attribute field.", NativeDecimalUnsupportedReason.DeclarationShape);
        }
        attributeRowKey = new(uses[0].ExpandedName, constraints.Length == 2 ? uses[1].ExpandedName : null);
    }

    private void AssessAttributeRowKey(ImmutableArray<NativeElementState>.Builder attributes, CancellationToken token)
    {
        if (attributeRowKey is not { } fields) return;
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var state in attributes)
        {
            token.ThrowIfCancellationRequested();
            if (state.ExpandedName == fields.Key)
                Check(keys.Add(state.StringValue!), "Duplicate attribute key.");
        }
        if (fields.Reference is null) return;
        foreach (var state in attributes)
        {
            token.ThrowIfCancellationRequested();
            if (state.ExpandedName != fields.Reference) continue;
            // A present list can equal an atomic key only when it contains exactly one item.
            Check(!state.IsListValue || state.Items.Length == 1, "The reference must identify one atomic key.");
            var value = state.IsListValue ? state.Items[0].StringValue : state.StringValue;
            Check(value is not null && keys.Contains(value), "Unresolved attribute key reference.");
        }
    }

    private static bool IsAttributeRowSequence(XElement complex) =>
        complex.Parent?.Parent is { } schema && schema.Name == Xs + "schema" &&
        schema.Attribute("targetNamespace") is null && schema.Attribute("defaultAttributes") is null &&
        Elements(schema).Count == 2 && Elements(complex) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var particle] && particle.Name == Xs + "element" && particle.Attribute("ref") is not null &&
        particle.Attribute("maxOccurs") is not null && Elements(particle).Count == 0 &&
        schema.Elements(Xs + "element").Any(row => row != complex.Parent &&
            Collapse(particle.Attribute("ref")!.Value) == (string?)row.Attribute("name") &&
            row.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
            Elements(row) is [var type] && type.Name == Xs + "complexType" &&
            type.Attributes().All(a => a.IsNamespaceDeclaration) && Elements(type).Count == 2 &&
            Elements(type).All(a => a.Name == Xs + "attribute" && a.Attribute("name") is not null &&
                a.Attribute("type") is not null && ResolveTypeName(a) == Xs + "string" &&
                a.Attributes().All(x => x.IsNamespaceDeclaration || x.Name == "name" || x.Name == "type" ||
                    x.Name == "use" && x.Value == "optional")));

    private sealed record RootStringTuple(XName First, XName Attribute, bool IsKey = true, bool FirstIsAttribute = false,
        bool SelectsChildren = false, bool AllAttributes = false);
    private RootStringTuple? rootStringTuple;

    private static void CompileRootStringTuple(XElement element, XElement complex, XElement key, XElement reference,
        NativeDecimalSchema plan, HashSet<string> identityNames)
    {
        Require(complex.Parent?.Parent?.Attribute("xpathDefaultNamespace") is null,
            "The root string tuple requires local XPath defaults.", NativeDecimalUnsupportedReason.DeclarationShape);
        ValidateRootStringConstraints(element, complex, key, reference, "", identityNames);
        var owner = plan.Children[0];
        var keyTuple = BindRootStringTuple(key, owner, owner.Container!);
        Require(BindRootStringTuple(reference, owner, owner.Container!) == keyTuple,
            "The keyref must match the key's ordered tuple.", NativeDecimalUnsupportedReason.DeclarationShape);
        plan.rootStringTuple = keyTuple;
    }

    private static void CompileLocalTableTupleUnique(XElement element, XElement complex, XElement constraint,
        NativeDecimalSchema plan, HashSet<string> identityNames)
    {
        Attributes(element, "name");
        Attributes(complex);
        Attributes(constraint, "name", "id");
        Check(identityNames.Add(Name(constraint)), "Duplicate identity-constraint name.");
        _ = ReadIdentityConstraintId(constraint);
        Require(complex.Parent?.Parent?.Attribute("xpathDefaultNamespace") is null &&
            plan.boundedStringTable && plan.Children is [{ Container: { } table }] &&
            AdmitsUnboundedStringTable(table),
            "Tuple unique requires the admitted local string table and local XPath defaults.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var owner = plan.Children[0];
        plan.rootStringTuple = BindRootStringTuple(constraint, owner, owner.Container!) with { IsKey = false };
    }

    private static RootStringTuple BindRootStringTuple(XElement constraint, NativeDeclaration owner,
        NativeDecimalSchema container)
    {
        var members = Elements(constraint);
        Require(members is [_, _, _] && members[0].Name == Xs + "selector" &&
            members[1].Name == Xs + "field" && members[2].Name == Xs + "field",
            "The root string tuple requires one selector and two fields.", NativeDecimalUnsupportedReason.DeclarationShape);
        var selector = ReadRootStringPath(members[0], allowDescendant: true, out _);
        var child = ReadRootStringPath(members[1], allowDescendant: false, out var firstAttribute);
        var attribute = ReadRootStringPath(members[2], allowDescendant: false, out var secondAttribute);
        if (container.Children.IsEmpty)
        {
            Require(selector == owner.ExpandedName && firstAttribute && secondAttribute && child != attribute &&
                container.AttributeUses.Any(a => a.ExpandedName == child) &&
                container.AttributeUses.Any(a => a.ExpandedName == attribute),
                "Expected both declared attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
            return new(child, attribute, FirstIsAttribute: true);
        }
        Require(selector == owner.ExpandedName && selector != child && !firstAttribute && secondAttribute &&
            child == container.Children[0].ExpandedName && attribute == container.AttributeUses[0].ExpandedName,
            "The root string tuple requires the direct owner's string child and attribute in order.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        return new(child, attribute);
    }

    private void AssessRootStringTuple(XElement[] nodes, CancellationToken token)
    {
        if (rootStringTuple is not { } tuple) return;
        var keys = new HashSet<(string First, string Attribute)>();
        foreach (var owner in nodes)
        {
            token.ThrowIfCancellationRequested();
            if (tuple.FirstIsAttribute)
            {
                Require(owner.Attribute(Xsi + "type") is null, "Row type overrides are outside the profile.",
                    NativeDecimalUnsupportedReason.ValueType);
                var first = owner.Attribute(tuple.First);
                var second = owner.Attribute(tuple.Attribute);
                Check(first is not null && second is not null, "A selected key requires both attributes.");
                Check(keys.Add((first!.Value, second!.Value)), "Duplicate identity-constraint tuple.");
                continue;
            }
            var children = owner.Elements(tuple.First).Take(2).ToArray();
            // The closed string leaf cannot itself supply the required child field.
            Check(!tuple.SelectsChildren || children.Length == 0, "A selected descendant has no complete key.");
            if (tuple.AllAttributes)
                Require(owner.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == tuple.Attribute),
                    "Additional wildcard attribute values are outside the table profile.", NativeDecimalUnsupportedReason.ValueType);
            var attribute = owner.Attribute(tuple.Attribute);
            if (tuple.IsKey)
                Check(children.Length == 1 && attribute is not null, "A selected key node requires exactly one value for each field.");
            else
                Check(children.Length <= 1, "An identity-constraint field selects more than one node.");
            if (children.Length == 0 || attribute is null) continue;
            Require(owner.Attribute(Xsi + "type") is null && children[0].Attribute(Xsi + "type") is null,
                "Instance type overrides on selected identity fields are outside the profile.",
                NativeDecimalUnsupportedReason.ValueType);
            Check(keys.Add((children[0].Value, attribute.Value)), "Duplicate identity-constraint tuple.");
        }
        // The keyref binds the identical selector and ordered fields, so every key row is a matching reference row.
    }

    private static RootStringField BindRootStringField(XElement constraint,
        ImmutableArray<NativeDeclaration> owners)
    {
        var members = Elements(constraint);
        Require(members is [_, _] && members[0].Name == Xs + "selector" && members[1].Name == Xs + "field",
            "The root string identity pair requires one selector and one field.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var selector = members[0];
        var field = members[1];
        var selectorName = ReadRootStringPath(selector, allowDescendant: true, out _);
        var fieldName = ReadRootStringPath(field, allowDescendant: false, out var isAttribute);
        var owner = owners[0].Name == selectorName.LocalName || owners[0].SubstitutionMembers.ContainsKey(selectorName)
            ? owners[0] : owners[1];
        var container = owner.Container!;
        Require((selectorName.LocalName == owner.Name || owner.SubstitutionMembers.ContainsKey(selectorName)) &&
            owners.All(candidate => ReferenceEquals(candidate, owner) || candidate.ExpandedName != selectorName) &&
            owners.All(candidate => candidate.Container!.Children.All(child => child.ExpandedName != selectorName)),
            "The selector must select only its direct owner particle or an empty node set.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        Require(isAttribute
                ? container.AttributeUses.Any(use => use.ExpandedName == fieldName)
                : container.Children is [.., var terminal] && terminal.ExpandedName == fieldName,
            "The field must name the admitted string attribute or child.", NativeDecimalUnsupportedReason.DeclarationShape);
        return new(selectorName, fieldName, isAttribute,
            EmptyComplex: !isAttribute && container.Children[^1].Type.EmptyContent);
    }

    private static bool IsQualifiedTableIdentity(XElement complex, XElement constraint, string targetNamespace) =>
        targetNamespace.Length != 0 && (constraint.Name == Xs + "unique" || constraint.Name == Xs + "key") &&
        Elements(complex) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var particle] && IsUnboundedGlobalReference(particle) &&
        (constraint.Name == Xs + "key" && Elements(constraint).Count == 3 ||
        Elements(constraint) is [var selector, var field] &&
        selector.Name == Xs + "selector" && field.Name == Xs + "field" &&
        (constraint.Name == Xs + "unique" ||
            field.Attribute("xpath") is { Value.Length: <= 256 } path && IsQualifiedRowKeyPath(Collapse(path.Value)) &&
            selector.Attribute("xpath") is { Value.Length: <= 256 } step &&
            Collapse(step.Value).StartsWith(".//", StringComparison.Ordinal)));

    private sealed record RowKeyStep(XName? Name, XNamespace? Namespace)
    {
        internal bool Matches(XName actual) => Name is not null ? actual == Name : Namespace is null || actual.Namespace == Namespace;
    }

    private static (RowKeyStep Selector, RowKeyStep Attribute, XName Child) ReadQualifiedRowKey(XElement constraint)
    {
        var parts = Elements(constraint);
        Require(parts is [_, _, _] && parts[0].Name == Xs + "selector" && parts[1].Name == Xs + "field" &&
            parts[2].Name == Xs + "field", "Expected one selector and two fields.", NativeDecimalUnsupportedReason.DeclarationShape);
        foreach (var part in parts)
        {
            Attributes(part, "xpath");
            Require(Elements(part).Count == 0 && part.Attribute("xpath") is { Value.Length: <= 256 },
                "Expected a bounded key path.", NativeDecimalUnsupportedReason.DeclarationShape);
        }
        return (Step(parts[0], ".//"), Step(parts[1], "@"), ResolveIdentityConstraintName(parts[2]));

        static RowKeyStep Step(XElement part, string axis)
        {
            var path = Collapse(part.Attribute("xpath")!.Value);
            Require(path.StartsWith(axis, StringComparison.Ordinal), "Unexpected key axis.", NativeDecimalUnsupportedReason.DeclarationShape);
            var token = path[axis.Length..];
            if (token == "*") return new(null, null);
            if (token.EndsWith(":*", StringComparison.Ordinal))
            {
                var prefix = token[..^2];
                Require(prefix != "xmlns" && IsLocalIdentityName(prefix), "Expected wildcard prefix.", NativeDecimalUnsupportedReason.DeclarationShape);
                var ns = part.GetNamespaceOfPrefix(prefix);
                Check(ns is not null, "Unbound key wildcard prefix.");
                return new(null, ns);
            }
            if (axis == "@" && IsLocalIdentityName(token)) return new(XName.Get(token), null);
            return new(ResolveIdentityConstraintName(part, unionStep: token), null);
        }
    }

    private static bool IsQualifiedRowKeyPath(string path) =>
        path == "*" || path.EndsWith(":*", StringComparison.Ordinal) ||
        path.StartsWith("child::", StringComparison.Ordinal) || path.StartsWith(".//", StringComparison.Ordinal);

    private static (XName Selector, XName? Row) ReadQualifiedTableIdentityField(XElement constraint)
    {
        var members = Elements(constraint);
        Attributes(members[0], "xpath");
        Attributes(members[1], "xpath");
        Require(Elements(members[0]).Count == 0 && Elements(members[1]).Count == 0,
            "The table identity constraint requires simple XPath steps.", NativeDecimalUnsupportedReason.DeclarationShape);
        var fieldPath = Collapse((string?)members[1].Attribute("xpath") ?? "");
        if (constraint.Name == Xs + "unique" && members[0].Attribute("xpath") is { Value.Length: <= 256 } path &&
            Collapse(path.Value) is var step && step.StartsWith(".//", StringComparison.Ordinal) &&
            IsLocalIdentityName(step[3..]) && fieldPath.Contains(':') && !fieldPath.Contains("::", StringComparison.Ordinal) &&
            !fieldPath.EndsWith(":*", StringComparison.Ordinal) && constraint.Parent?.Parent is { } schema &&
            schema.Attribute("xpathDefaultNamespace") is null && schema.Elements(Xs + "element").Any(e =>
                (e.Attribute("type") is not null || e.Element(Xs + "complexType") is not null) &&
                Collapse((string?)e.Attribute("name") ?? "") == step[3..]))
        {
            // With local XPath defaults the XML default namespace does not qualify the selector.
            return (XName.Get(step[3..]), ResolveIdentityConstraintName(members[1]));
        }

        var selector = ResolveIdentityConstraintName(members[0], allowDescendantSelector: true);
        if (fieldPath == "*" || fieldPath.EndsWith(":*", StringComparison.Ordinal))
        {
            Require(Collapse(members[0].Attribute("xpath")!.Value).StartsWith(".//", StringComparison.Ordinal) &&
                !fieldPath.StartsWith("child::", StringComparison.Ordinal) &&
                IsWildcardStringField(members[1], out var ns) && (ns is null || ns == selector.Namespace),
                "A table wildcard must match the selected owner's namespace.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            return (selector, null);
        }
        if (constraint.Name == Xs + "key")
            return (selector, ResolveIdentityConstraintName(members[1], allowDescendantSelector: true, allowChildAxis: true));
        if (fieldPath.Contains(':'))
            return (selector, ResolveIdentityConstraintName(members[1], allowChildAxis: true));

        var field = ReadRootStringPath(members[1], allowDescendant: false, out var isAttribute);
        Require(!isAttribute, "Unique must select a child field.", NativeDecimalUnsupportedReason.DeclarationShape);
        return (selector, field);
    }

    private static void CompileQualifiedTableIdentity(XElement element, XElement complex, XElement constraint,
        NativeDecimalSchema plan, HashSet<string> identityNames)
    {
        Attributes(element, "name");
        Attributes(complex);
        Attributes(constraint, "name", "id");
        Check(identityNames.Add(Name(constraint)), "Duplicate identity-constraint name.");
        if (constraint.Attribute("id") is { } id)
        {
            try { XmlConvert.VerifyNCName(Collapse(id.Value)); }
            catch (XmlException)
            {
                throw new NativeProfileException(NativeOutcome.Invalid, "Invalid identity-constraint ID.");
            }
        }


        Require(plan.boundedStringTable && plan.Children is [{ Container: not null }],
            "Expected the admitted qualified table and row.", NativeDecimalUnsupportedReason.DeclarationShape);
        var owner = plan.Children[0];
        var table = owner.Container!;
        if (Elements(constraint).Count == 3)
        {
            var paths = ReadQualifiedRowKey(constraint);
            Require(AdmitsQualifiedRowKey(table) && owner.SubstitutionMembers.IsEmpty &&
                owner.NamespaceUri.Length != 0 && paths.Selector.Matches(owner.ExpandedName) &&
                paths.Attribute.Matches(table.AttributeUses[0].ExpandedName) &&
                paths.Child == table.Children[0].ExpandedName,
                "Expected a qualified string table with matching key paths.", NativeDecimalUnsupportedReason.DeclarationShape);
            plan.rootStringTuple = new(paths.Child, table.AttributeUses[0].ExpandedName,
                SelectsChildren: paths.Selector.Matches(paths.Child),
                AllAttributes: paths.Attribute is { Name: null, Namespace: null });
            return;
        }
        Require(!AdmitsQualifiedRowKey(table), "A singleton row requires a two-field key.", NativeDecimalUnsupportedReason.DeclarationShape);
        var (selector, rowName) = ReadQualifiedTableIdentityField(constraint);
        var isKey = constraint.Name == Xs + "key";
        if (isKey || rowName is null)
        {
            // The sole child is a string terminal, so it is also the only possible descendant.
            Require(AdmitsUnboundedStringTable(table, named: true) && owner.SubstitutionMembers.IsEmpty &&
                owner.ExpandedName == selector && table.Children[0].ExpandedName != selector &&
                (rowName is null || rowName == table.Children[0].ExpandedName),
                "The field must match the sole qualified string row under the named table owner.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            plan.rootStringIdentity = new(new(selector, table.Children[0].ExpandedName, false), null, IsKey: isKey);
            return;
        }

        var field = new RootStringField(selector, rowName, IsAttribute: false);
        var localSelector = selector.NamespaceName.Length == 0 && selector.LocalName == owner.Name &&
            owner.SubstitutionMembers.IsEmpty;
        if (table.Root.Type.Name is null && table.Children is [var qualifiedRow] &&
            qualifiedRow.NamespaceUri == owner.NamespaceUri)
        {
            // Neither the qualified owner nor its qualified string rows match this local selector.
            // Keep the resolved field name even though no values participate in uniqueness.
            Require(localSelector && rowName.NamespaceName.Length != 0 && rowName.NamespaceName != owner.NamespaceUri,
                "Anonymous qualified rows require an unprefixed owner selector and a foreign field.",
                NativeDecimalUnsupportedReason.DeclarationShape);
        }
        else
        {
            var foreignSelector = selector.LocalName == owner.Name &&
                selector.NamespaceName.Length != 0 && selector.NamespaceName != owner.NamespaceUri;
            Require(table.Children is [var row] && row.ExpandedName == field.Name &&
                (table.Root.Type.Name is null ? foreignSelector : localSelector || owner.ExpandedName == selector),
                "Unique must select the admitted qualified table and row or its bounded foreign selector.",
                NativeDecimalUnsupportedReason.DeclarationShape);
        }
        plan.rootStringIdentity = new(field, null, IsKey: false);
    }

    private static XElement? FindLocalIntegerContentUniqueField(XElement complex, XElement constraint)
    {
        if (complex.Parent?.Parent is not { } schema || schema.Name != Xs + "schema" ||
            schema.Attribute("xpathDefaultNamespace") is not null || schema.Attribute("defaultAttributes") is not null ||
            constraint.Name != Xs + "unique" || Elements(constraint) is not [var selector, var field] ||
            selector.Name != Xs + "selector" || field.Name != Xs + "field" ||
            !IsUnprefixedIdentityStep(selector) || !IsUnprefixedIdentityStep(field) ||
            Elements(complex) is not [var sequence] || sequence.Name != Xs + "sequence" ||
            Elements(sequence) is not [var owner] || owner.Name != Xs + "element" ||
            Collapse((string?)owner.Attribute("minOccurs") ?? "") != "0" ||
            Collapse((string?)owner.Attribute("maxOccurs") ?? "") != "unbounded" ||
            Elements(owner) is not [var ownerType] || ownerType.Name != Xs + "complexType" ||
            Elements(ownerType) is not [var ownerSequence] || ownerSequence.Name != Xs + "sequence" ||
            Elements(ownerSequence) is not [var terminal] || terminal.Name != Xs + "element" ||
            Elements(terminal) is not [var terminalType] || terminalType.Name != Xs + "complexType" ||
            Elements(terminalType) is not [var content] || content.Name != Xs + "simpleContent" ||
            Elements(content) is not [var extension] || extension.Name != Xs + "extension" ||
            extension.Attribute("base") is null || ResolveTypeName(extension, "base") != Xs + "integer" ||
            Elements(extension) is not [var attribute] || attribute.Name != Xs + "attribute" ||
            !attribute.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") ||
            Elements(attribute).Count != 0)
            return null;

        return terminal;
    }

    private static bool AdmitsLocalIntegerContentUniqueOwner(NativeDecimalSchema owner) =>
        owner.Root.Type is { Name: null, ContentType: null, MixedContent: false } &&
        owner.AttributeUses.IsEmpty && owner.Children is
        [
            {
                MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, NamespaceUri: "",
                Container: { Root.Type.ContentType: { Name: "integer", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } field
            }
        ] &&
        field.AttributeUses is
        [
            {
                MinOccurs: 0, NamespaceUri: "", ValueConstraint: null,
                Type: { Name: "anySimpleType", NamespaceUri: "http://www.w3.org/2001/XMLSchema" }
            }
        ];

    private static void CompileLocalIntegerContentUnique(XElement element, XElement complex, XElement constraint,
        NativeDecimalSchema plan, HashSet<string> identityNames)
    {
        Attributes(element, "name");
        Attributes(complex);
        Attributes(constraint, "name");
        Check(identityNames.Add(Name(constraint)), "Duplicate identity-constraint name.");
        var members = Elements(constraint);
        var selector = ResolveSchemaDefaultIdentityStep(members[0], "");
        var field = ResolveSchemaDefaultIdentityStep(members[1], "");
        Require(plan.Children is [{ IsNillable: false, ValueConstraint: null, Container: { } container } owner] &&
            AdmitsLocalIntegerContentUniqueOwner(container) && selector == owner.ExpandedName &&
            field == container.Children[0].ExpandedName,
            "Unique requires the admitted integer simple-content field.", NativeDecimalUnsupportedReason.DeclarationShape);
        plan.localIntegerContentUnique = plan.Children[0].Container!.Children[0];
    }

    private static XName ReadRootStringPath(XElement host, bool allowDescendant, out bool isAttribute, bool allowNamedChild = false)
    {
        Attributes(host, "xpath");
        Require(Elements(host).Count == 0 && host.Attribute("xpath") is { Value.Length: <= 256 },
            "Expected one bounded identity-constraint XPath step.", NativeDecimalUnsupportedReason.DeclarationShape);
        var token = Collapse(host.Attribute("xpath")!.Value);
        isAttribute = false;
        if (allowNamedChild && token.StartsWith("child::", StringComparison.Ordinal))
            return ResolveIdentityConstraintName(host, allowChildAxis: true);
        isAttribute = !allowDescendant && token.StartsWith('@');
        if (isAttribute) token = token[1..];
        else if (allowDescendant && token.StartsWith(".//", StringComparison.Ordinal)) token = token[3..];
        else if (token.StartsWith("./", StringComparison.Ordinal)) token = token[2..];
        if (token.Contains(':')) return ResolveIdentityConstraintName(host,
            allowDescendantSelector: allowDescendant, allowSelfStep: true);
        try { return XName.Get(XmlConvert.VerifyNCName(token)); }
        catch (Exception error) when (error is XmlException or ArgumentException)
        {
            throw new NativeProfileException(NativeOutcome.Unsupported, "Expected one identity-constraint name step.",
                NativeDecimalUnsupportedReason.DeclarationShape);
        }
    }

    private void AssessRootStringIdentity(XElement[] nodes, CancellationToken token)
    {
        if (rootStringIdentity is not { } identity) return;
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var node in nodes)
        {
            token.ThrowIfCancellationRequested();
            if (node.Name != identity.Key.Selector) continue;
            // The bound mixed child occurs exactly once in every structurally valid row.
            var selected = identity.Key.SelectorChild is { } child ? node.Element(child) : node;
            Check(selected is not null, "Missing key owner.");
            var value = ReadRootStringIdentityValue(selected!, identity.Key);
            Check(value is not null || !identity.IsKey, "A selected key node has no field value.");
            if (value is not null) Check(keys.Add(value), "Duplicate identity-constraint value.");
        }

        if (identity.Reference is not { } reference) return;
        foreach (var node in nodes)
        {
            token.ThrowIfCancellationRequested();
            if (node.Name != reference.Selector) continue;
            // Binding guarantees a required singleton child. Keep lookup relative to this row.
            var selected = reference.SelectorChild is null ? node : node.Element(reference.SelectorChild);
            if (selected is null) continue;
            if (reference.SelectorChild is not null && reference.Selector.NamespaceName.Length != 0)
                Require(node.Attribute(Xsi + "type") is null && selected.Attribute(Xsi + "type") is null,
                    "Qualified nested reference type overrides are outside the profile.", NativeDecimalUnsupportedReason.ValueType);
            // Nested attributes have already been checked against the governing type.
            var value = reference.SelectorChild is null
                ? ReadRootStringIdentityValue(selected, reference)
                : selected.Attribute(reference.Name)?.Value;
            if (value is not null) Check(keys.Contains(value), "Key reference has no corresponding value.");
        }
    }

    private static string? ReadRootStringIdentityValue(XElement node, RootStringField field)
    {
        var matches = field.IsAttribute || field.IsSelf ? [] : node.Elements(field.Name).Take(2).ToArray();
        Check(matches.Length <= 1, "An identity-constraint field selects more than one node.");
        var child = field.IsSelf ? node : matches.FirstOrDefault();
        Require(node.Attribute(Xsi + "type") is null && child?.Attribute(Xsi + "type") is null,
            "Instance type overrides on selected identity fields are outside the profile.",
            NativeDecimalUnsupportedReason.ValueType);
        Check(child is null || !field.EmptyComplex, "A selected identity field must have simple content.");
        return field.IsAttribute ? node.Attribute(field.Name)?.Value ?? field.FixedValue : child?.Value;
    }
}
