// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 November 2026
// PURPOSE              : Resolves bounded instance-selected types with original component identity.
// SPECIAL NOTES        : Internal mixed profile; immutable component graph and closed type lookup.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 21-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 21-11-2026     | Adopt bounded complex restriction with original and atomic component identities |
//                      | Charles Korthout | 0.3   | 22-11-2026     | Prototype bounded string patterns and per-assessment accounting |
//                      | Charles Korthout | 0.4   | 22-11-2026     | Adopt qualified bounded native string patterns |
//                      | Charles Korthout | 0.5   | 24-11-2026     | Probe revised bounded date transport in isolated source copy |
//                      | Charles Korthout | 0.6   | 24-11-2026     | Adopt qualified bounded native date transport |
//                      | Charles Korthout | 0.7   | 25-11-2026     | Preserve simple nillability and actual typed-empty values |
//                      | Charles Korthout | 0.8   | 25-11-2026     | Validate scalar element constraints against provided original values |
//                      | Charles Korthout | 0.9   | 25-11-2026     | Admit bounded exact native calendar values and original typed transport |
//                      | Charles Korthout | 0.10   | 25-11-2026     | Add bounded binary and namespace-sensitive QName transport |
//                      | Charles Korthout | 0.11   | 25-11-2026     | Preserve bounded list/union types and ordered selected member facts |
//                      | Charles Korthout | 0.12   | 26-11-2026     | Preserve native URI and IEEE floating-point datatype values |
//                      | Charles Korthout | 0.13   | 26-11-2026     | Preserve bounded exact native duration values and provenance |
//                      | Charles Korthout | 0.14   | 26-11-2026     | Add bounded native Gregorian fragments with original typed provenance |
//                      | Charles Korthout | 0.15 | 26-11-2026     | Refuse non-self anyType instance selection without false derivation failures |
//                      | Charles Korthout | 0.16  | 27-11-2026     | Reject abstract canonical scalar declarations before xsi:type and nil selection.          |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.17 | 27-11-2026     | Enforce abstract complex types after admitted type resolution.                           |
//                      | Charles Korthout | 0.18  | 01-12-2026     | Admit built-in atomic instance types on anyType roots                                    |
//                      | Charles Korthout | 0.19  | 01-12-2026     | Reject restricted xsi:type overrides blocked by the original declaration                 |
//                      | Charles Korthout | 0.20  | 02-12-2026     | Read integer ancestry from the canonical derivation graph                               |
//                      | Charles Korthout | 0.21  | 02-12-2026     | Apply restriction blocking to atomic overrides on anyType roots                         |
//                      | Charles Korthout | 0.22  | 02-12-2026     | Admit atomic xsi:type selection through unfaceted union membership                       |
//                      | Charles Korthout | 0.23  | 02-12-2026     | Admit list xsi:type selection through unfaceted union membership                         |
//                      | Charles Korthout | 0.24  | 02-12-2026     | Admit union xsi:type selection through unfaceted union membership                        |
//                      | Charles Korthout | 0.25  | 02-12-2026     | Admit integer-family instance types on built-in decimal declarations                    |
//                      | Charles Korthout | 0.26  | 06-12-2026     | Check instance type overrides against the selected alternative.                          |
//                      | Charles Korthout | 0.27  | 07-12-2026     | Resolve qualified named mixed types on anyType validation roots.                         |
//                      | Charles Korthout | 0.28  | 07-12-2026     | Resolve and assess named string restrictions on undeclared validation roots.             |
//                      | Charles Korthout | 0.29  | 07-12-2026     | Apply the declared default on empty referenced anonymous string children.                |
//                      | Charles Korthout | 0.30  | 07-12-2026     | Validate an empty floating constraint against the actual instance-selected type.         |
//                      | Charles Korthout | 0.31  | 07-12-2026     | Apply compatible floating-point child defaults under an instance override. |
//                      | Charles Korthout | 0.32  | 07-12-2026     | Apply compatible floating-point fixed values under instance overrides.                   |
//                      | Charles Korthout | 0.33  | 07-12-2026     | Carry schema-supplied optional local fixed attributes on empty validation roots.         |
//                      | Charles Korthout | 0.34  | 08-12-2026     | Preserve direct anySimpleType declarations within the bounded compile profile.           |
//                      | Charles Korthout | 0.35  | 15-12-2026     | Admit unconstrained anySimpleType without instance overrides.                            |
// ===========================================================================================================================================================

using System.Collections.Immutable;
using System.Xml;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private static readonly XNamespace Xsi = "http://www.w3.org/2001/XMLSchema-instance";
    private static readonly ImmutableHashSet<string> KnownBuiltinNames = ImmutableHashSet.Create(StringComparer.Ordinal,
      "anySimpleType", "anyAtomicType", "string", "boolean", "decimal", "float", "double", "duration", "dateTime", "time", "date", "gYearMonth", "gYear", "gMonthDay", "gDay", "gMonth", "hexBinary", "base64Binary", "anyURI", "QName", "NOTATION", "normalizedString", "token", "language", "NMTOKEN", "NMTOKENS", "Name", "NCName", "ID", "IDREF", "IDREFS", "ENTITY", "ENTITIES", "integer", "nonPositiveInteger", "negativeInteger", "long", "int", "short", "byte", "nonNegativeInteger", "unsignedLong", "unsignedInt", "unsignedShort", "unsignedByte", "positiveInteger", "yearMonthDuration", "dayTimeDuration", "dateTimeStamp", "anyType", "error");
    private ImmutableDictionary<XName, NativeType> instanceTypes = ImmutableDictionary<XName, NativeType>.Empty;

    private ImmutableDictionary<NativeType, NativeType> instanceBases = ImmutableDictionary<NativeType, NativeType>.Empty;

    // Constructed once, before the compiled schema is exposed to any assessor.
    private void PrepareInstanceTypes()
    {
        var named = NamedTypes.Concat(new NativeType?[] { DecimalType, StringType, BooleanType, IntegerType }.OfType<NativeType>())
            .Where(type => type.Name is not null).Distinct().ToImmutableDictionary(type => XName.Get(type.Name!, type.NamespaceUri));
        instanceTypes = named;
        var all = new HashSet<NativeType>(ReferenceEqualityComparer.Instance);
        var seenPlans = new HashSet<NativeDecimalSchema>(ReferenceEqualityComparer.Instance);
        void AddType(NativeType type)
        {
            if (!all.Add(type)) return;
            if (type.ListItemType is { } item) AddType(item);
            if (type.IsUnion) foreach (var member in type.UnionMembers) AddType(member);
            if (type.ContentType is { } content) AddType(content);
            if (type.DerivationBase is { } parent) AddType(parent);
        }
        void Visit(NativeDecimalSchema plan)
        {
            if (!seenPlans.Add(plan)) return;
            AddType(plan.Root.Type);
            foreach (var declaration in plan.Children.Concat(plan.AttributeUses))
            {
                AddType(declaration.Type);
                if (declaration.Container is { } child) Visit(child);
            }
        }
        foreach (var type in named.Values) AddType(type);
        foreach (var plan in Roots) Visit(plan);
        var bases = ImmutableDictionary.CreateBuilder<NativeType, NativeType>();
        foreach (var type in all)
        {
            if (type.DerivationBase is { } direct) bases.Add(type, direct);
            else if (type.BaseName is { } parent) bases.Add(type, named[parent]);
            else if (type.ContentType is { } content) bases.Add(type, content);
        }
        instanceBases = bases.ToImmutable();
    }

    // Admission of the special attribute is separate from hint ignoring. Every assessed
    // element invokes ResolveInstanceType before this helper can admit its attributes.
    private bool IsAdmittedInstanceAttribute(XAttribute attribute) => IsNamespaceOrLocationHint(attribute) ||
        maxStringCharacters is not null && (attribute.Name == Xsi + "type" || attribute.Name == Xsi + "nil");

    private NativeType ResolveInstanceTypeCore(XElement element, NativeDeclaration declaration, bool allowAnyTypeRootOverride,
        NativeType? selectedByAlternative)
    {
        var declared = selectedByAlternative ?? declaration.Type;
        var request = element.Attribute(Xsi + "type");
        if (IsAnySimpleType(declared.ContentType ?? declared))
            Require(request is null && declaration.CanonicalDeclaration.ValueConstraint is null,
                "Value constraints and instance overrides on anySimpleType are excluded.", NativeDecimalUnsupportedReason.ValueType);
        if (request is null) return declared;
        Require(maxStringCharacters is not null, "Instance type selection is outside the decimal-only profile.", NativeDecimalUnsupportedReason.Attributes);
        var requested = ReadInstanceTypeName(element, request);
        var ns = requested.NamespaceName;
        if (declared.IsAnyType)
        {
            var name = requested.LocalName;
            if (ns == Xs.NamespaceName && name == "anyType") return declared;
            if (allowAnyTypeRootOverride && instanceTypes.TryGetValue(requested, out var mixed) &&
                mixed.IsParticleFreeMixed)
            {
                CheckInstanceRestrictionAllowed(declaration);
                return mixed;
            }
            if (allowAnyTypeRootOverride && ns == Xs.NamespaceName && name is not ("anySimpleType" or "untypedAtomic") &&
                instanceTypes.TryGetValue(Xs + name, out var atomic) && !atomic.IsComplex && !atomic.IsCompound)
            {
                CheckInstanceRestrictionAllowed(declaration);
                return atomic;
            }
            throw new NativeProfileException(NativeOutcome.Unsupported,
                "The anyType instance type is outside the root atomic selection profile.", NativeDecimalUnsupportedReason.ValueType);
        }
        if (!instanceTypes.TryGetValue(requested, out var selected))
        {
            if (ns == Xs.NamespaceName && KnownBuiltinNames.Contains(requested.LocalName))
                throw new NativeProfileException(NativeOutcome.Unsupported, "Known instance type is outside the native profile.", NativeDecimalUnsupportedReason.ValueType);
            throw new NativeProfileException(NativeOutcome.Invalid, "Instance type is absent from the closed schema.");
        }
        if (ReferenceEquals(selected, declared)) return selected;
        var derives = false;
        var visited = new HashSet<NativeType>(ReferenceEqualityComparer.Instance);
        for (NativeType? current = selected; current is not null && visited.Add(current); current = instanceBases.GetValueOrDefault(current))
            if (ReferenceEquals(current, declared)) { derives = true; break; }
        if (!derives && !selected.IsComplex && HasUnfacetedUnionMembership(declared, visited))
        {
            CheckInstanceRestrictionAllowed(declaration);
            return selected;
        }
        Check(derives, "Instance type does not derive from the declared type.");
        CheckInstanceRestrictionAllowed(declaration);
        if (selected.IsInteger && !selected.IsComplex && ReferenceEquals(declared, DecimalType)) return selected;

        Require(!selected.IsComplex && !declared.IsComplex && selected.IsString == declared.IsString &&
            (selected.CalendarKind == declared.CalendarKind || selected.CalendarKind == Bosak.XPath.Core.Xdm.XdmExactCalendarKind.DateTimeStamp && declared.CalendarKind == Bosak.XPath.Core.Xdm.XdmExactCalendarKind.DateTime) && selected.IsDate == declared.IsDate && selected.IsBoolean == declared.IsBoolean && selected.IsInteger == declared.IsInteger,
            "Valid type derivation changes the admitted scalar representation.", NativeDecimalUnsupportedReason.ValueType);
        Require(selected.IsUri == declared.IsUri && selected.FloatingKind == declared.FloatingKind, "Instance type changes URI/floating representation.", NativeDecimalUnsupportedReason.ValueType);
        Require(selected.DurationKind == declared.DurationKind || declared.DurationKind == NativeDurationKind.Duration && selected.DurationKind is not null, "Instance type changes duration representation.", NativeDecimalUnsupportedReason.ValueType);
        Require(selected.GregorianKind == declared.GregorianKind, "Instance type changes Gregorian primitive representation.", NativeDecimalUnsupportedReason.ValueType);
        Require(selected.IsCompound == declared.IsCompound, "Instance type changes compound variety.", NativeDecimalUnsupportedReason.ValueType);
        Require(selected.InterchangeKind == declared.InterchangeKind, "Instance type changes interchange representation.", NativeDecimalUnsupportedReason.ValueType);
        return selected;
    }

    private static XName ReadInstanceTypeName(XElement element, XAttribute request)
    {
        Require(request.Value.Length <= 256, "Instance type QName capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var token = Collapse(request.Value);
        var parts = token.Split(':');
        Check(parts.Length is 1 or 2 && parts.All(part => part.Length != 0), "Invalid instance type QName.");
        try { foreach (var part in parts) XmlConvert.VerifyNCName(part); }
        catch (Exception error) when (error is XmlException or ArgumentException)
        { throw new NativeProfileException(NativeOutcome.Invalid, "Invalid instance type QName."); }
        var ns = parts.Length == 1 ? element.GetDefaultNamespace().NamespaceName : element.GetNamespaceOfPrefix(parts[0])?.NamespaceName;
        Check(ns is not null, "Instance type prefix is unbound.");
        return XName.Get(parts[^1], ns!);
    }

    private static bool IsTypeOnlyString(XName name, NativeType type) =>
        name.Namespace != Xs && type.IsString && type.TextKind == NativeTextKind.String;

    private NativeElementState AssessTypeOnlyRoot(XElement element, NativePatternBudget patternBudget)
    {
        var request = element.Attribute(Xsi + "type");
        Require(request is not null, "A type-only schema requires xsi:type on the validation root.",
            NativeDecimalUnsupportedReason.ValueType);
        var name = ReadInstanceTypeName(element, request!);
        if (!instanceTypes.TryGetValue(name, out var selected))
            throw new NativeProfileException(NativeOutcome.Invalid, "Instance type is absent from the closed schema.");
        Require(IsTypeOnlyString(name, selected) && element.Attribute(Xsi + "nil") is null,
            "The type-only profile supports named string restrictions without xsi:nil.", NativeDecimalUnsupportedReason.ValueType);
        Check(element.Attributes().All(IsAdmittedInstanceAttribute), "A simple type cannot govern application attributes.");
        Check(!element.HasElements, "Simple root cannot contain child elements.");

        var normalized = AssessStringValue(element.Value, selected, patternBudget);
        return new NativeElementState(null, null, normalized, NormalizedStringValue: normalized)
            { OriginalName = element.Name, EffectiveType = selected };
    }

    private string AssessStringValue(string text, NativeType type, NativePatternBudget patternBudget)
    {
        Require(text.Length <= maxStringCharacters!.Value, "String capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        Require(!IsIdentityAtomic(type) || text.Length <= 256, "Identity lexical capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var normalized = NativeTextRules.Normalize(text, type.TextWhitespace);
        Check(NativeTextRules.Accepts(normalized, type.TextKind), "Invalid text datatype lexical value.");
        Check(type.TextFacets?.Accepts(normalized, patternBudget) ?? true, "Text facet violation.");
        Check(type.StringFacets?.Accepts(normalized, patternBudget) ?? true, "String facet violation.");
        return normalized;
    }

    private static void CheckInstanceRestrictionAllowed(NativeDeclaration declaration)
        => Check((declaration.CanonicalDeclaration.Block & NativeElementBlock.Restriction) == 0,
            "The declaration blocks instance type substitution by restriction.");

    private NativeElementState AssessElementScalar(XElement element, NativeDeclaration declaration,
        NativePatternBudget patternBudget, NativeType? resolvedType = null, bool applyReferencedStringDefault = false)
    {
        CheckConcreteDeclaration(declaration);
        var selected = resolvedType ?? ResolveInstanceType(element, declaration);
        if (NilledState(element, declaration, selected) is { } nilled) return nilled;

        var owner = declaration.CanonicalDeclaration;
        if (applyReferencedStringDefault && !ReferenceEquals(declaration, owner) &&
            ReferenceEquals(selected, owner.Type) && selected is { Name: null, IsString: true } &&
            ReferenceEquals(selected.DerivationBase, StringType) &&
            owner.ValueConstraint is { IsFixed: false, Text: { } defaultText } &&
            !HasProvidedElementContent(element))
            return new NativeElementState(declaration, null, StringValue: defaultText, NormalizedStringValue: defaultText)
                { EffectiveType = selected, IsSchemaSpecified = true };

        var governing = new NativeDeclaration(declaration.Name, selected, declaration.MinOccurs, declaration.MaxOccurs, declaration.NamespaceUri);
        if (!ReferenceEquals(owner.Type, selected) && element.Attribute(Xsi + "type") is not null &&
            selected.FloatingKind is { } kind && owner.Type.FloatingKind == kind &&
            owner.ValueConstraint is { LexicalForm: { } lexical } constraint &&
            !HasProvidedElementContent(element))
        {
            var selectedValue = AssessScalar(lexical, governing, patternBudget, element);
            Check(ConstraintEquals(constraint, selectedValue),
                "The value constraint differs in the instance-selected type.");
            return selectedValue with
            {
                Declaration = declaration,
                EffectiveType = selected,
                IsSchemaSpecified = true,
                SchemaSpecifiedLexicalForm = lexical
            };
        }

        RequireProvidedElementValue(element, declaration);
        var state = AssessScalar(element.Value, governing, patternBudget, element) with { Declaration = declaration, EffectiveType = selected };
        CheckFixedValue(declaration, state); return state;
    }
}
