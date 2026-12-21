// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 November 2026
// PURPOSE              : Compiles bounded complex simple-content restriction with original component identity.
// SPECIAL NOTES        : Internal finite native profile; no Core adapter or full XSD 1.1 conformance claim.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 21-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 21-11-2026     | Adopt bounded integer simple content with actual component identity |
//                      | Charles Korthout | 0.3   | 21-11-2026     | Adopt bounded contextual and inherited integer assertions |
//                      | Charles Korthout | 0.4   | 24-11-2026     | Probe integer enumeration in isolated source copies |
//                      | Charles Korthout | 0.5   | 24-11-2026     | Adopt qualified bounded integer enumeration |
//                      | Charles Korthout | 0.6   | 24-11-2026     | Probe bounded date simple content in isolated source copy |
//                      | Charles Korthout | 0.7   | 24-11-2026     | Adopt qualified bounded date simple-content extension |
//                      | Charles Korthout | 0.8   | 24-11-2026     | Admit bounded date complex restriction with distinct atomic content |
//                      | Charles Korthout | 0.9   | 24-11-2026     | Compile local complex-date patterns with the shared bounded context |
//                      | Charles Korthout | 0.10   | 24-11-2026     | Refuse complex restrictions over newly enumerated decimal bases pending qualification |
//                      | Charles Korthout | 0.11   | 25-11-2026     | Adopt native decimal complex enumeration and base-valid declarations |
//                      | Charles Korthout | 0.12   | 25-11-2026     | Admit bounded exact native calendar values and original typed transport |
//                      | Charles Korthout | 0.13   | 25-11-2026     | Add bounded binary and namespace-sensitive QName transport |
//                      | Charles Korthout | 0.14   | 25-11-2026     | Preserve compound simple-content enumeration and member identity |
//                      | Charles Korthout | 0.15   | 26-11-2026     | Support bounded text datatypes and inherited normalization facets |
//                      | Charles Korthout | 0.16   | 26-11-2026     | Preserve native URI and IEEE floating-point datatype values |
//                      | Charles Korthout | 0.17   | 26-11-2026     | Preserve bounded exact native duration values and provenance |
//                      | Charles Korthout | 0.18   | 26-11-2026     | Add bounded native Gregorian fragments with original typed provenance |
//                      | Charles Korthout | 0.19 | 26-11-2026     | Preserve numeric complex-pattern refusal including inherited lexical constraints |
//                      | Charles Korthout | 0.20  | 01-12-2026     | Keep asserted integer lists outside complex restriction support                          |
//                      | Charles Korthout | 0.21  | 03-12-2026     | Preserve explicit and inherited text restriction attribute uses                         |
//                      | Charles Korthout | 0.24  | 04-12-2026     | Bind bounded castability on retained string content                                      |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================


//                      | Charles Korthout | 0.22  | 04-12-2026     | Retain the original optional integer attribute on unchanged string restrictions          |
//                      | Charles Korthout | 0.23  | 04-12-2026     | Carry native numeric limits into text facet compilation                                   |
//                      | Charles Korthout | 0.24  | 14-12-2026     | Retain both selector declarations in bounded string enumeration restrictions.            |
//                      | Charles Korthout | 0.25  | 21-12-2026     | Retain an optional int attribute with paired text and presence assertions.               |
using System.Collections.Immutable;
using System.Xml;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private static NativeDecimalSchema CompileComplexRestriction(XElement restriction, NativeDeclaration root,
        string targetNamespace, Dictionary<XName, NativeType> simple, NativeNumericLimits limits,
        Func<XName, NativeDecimalSchema?>? resolveComplex, CancellationToken token, string assertionNamespace, int? maxStringCharacters, NativePatternCompilation? patternCompilation,
        bool retainConstructorAttributes = false)
    {
        token.ThrowIfCancellationRequested();
        Attributes(restriction, "base");
        var children = Elements(restriction);
        var castabilityFacet = children.Count == 1 && children[0].Name == Xs + "assertion" ? children[0] : null;
        var pairedFacet = children is [var first, var second] && first.Name == Xs + "assertion" &&
            second.Name == Xs + "assert" ? first : null;
        var attributeOnly = children.Count != 0 && children.All(e => e.Name == Xs + "attribute" && e.Attribute("ref") is not null);
        var localAssertions = children.Where(e => e.Name == Xs + "assert").ToArray();
        Require(!children.SkipWhile(e => e.Name != Xs + "assert").Any(e => e.Name != Xs + "assert"), "Facets must precede assertions.", NativeDecimalUnsupportedReason.DeclarationShape);
        foreach (var child in children.Where(e => !attributeOnly && e.Name != Xs + "assert" && e != castabilityFacet && e != pairedFacet))
        {
            token.ThrowIfCancellationRequested();
            Require(child.Name != Xs + "attribute" && child.Name != Xs + "attributeGroup" && child.Name != Xs + "anyAttribute",
                "Restriction attribute uses are outside the profile.", NativeDecimalUnsupportedReason.Attributes);
            Require(child.Name != Xs + "assert", "Restriction assertions are outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
            Require(child.Name != Xs + "simpleType", "Inline restriction types are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            Require(child.Name.Namespace == Xs && child.Name.LocalName is "minInclusive" or "minExclusive" or "maxInclusive" or "maxExclusive" or "totalDigits" or "fractionDigits" or "enumeration" or "explicitTimezone" or "pattern",
                "Restriction facet is outside the profile.", NativeDecimalUnsupportedReason.ValueType);
            Attributes(child, "value");
            Require(Elements(child).Count == 0, "Facet child grammar is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        }
        var lexical = Collapse((string?)restriction.Attribute("base") ?? "");
        var parts = lexical.Split(':');
        Check(parts.Length is 1 or 2 && parts.All(part => part.Length != 0), "Invalid complex base QName.");
        try { foreach (var part in parts) XmlConvert.VerifyNCName(part); }
        catch (Exception error) when (error is XmlException or ArgumentException)
        { throw new NativeProfileException(NativeOutcome.Invalid, "Invalid complex base QName."); }
        var ns = parts.Length == 1 ? restriction.GetDefaultNamespace().NamespaceName : restriction.GetNamespaceOfPrefix(parts[0])?.NamespaceName;
        Check(ns is not null, "Complex base prefix is unbound.");
        var name = XName.Get(parts[^1], ns!);
        if (name.Namespace == Xs)
        {
            Check(KnownBuiltinNames.Contains(name.LocalName), "Complex base is absent from closed schema.");
            throw new NativeProfileException(NativeOutcome.Unsupported, "Complex base kind is outside the profile.", NativeDecimalUnsupportedReason.ValueType);
        }
        Require(!simple.ContainsKey(name), "Simple base kind is outside the complex restriction profile.", NativeDecimalUnsupportedReason.ValueType);
        var basePlan = resolveComplex?.Invoke(name);
        Check(basePlan is not null, "Complex base is absent from closed schema.");
        var baseType = basePlan!.Root.Type;
        Require(!baseType.IsComplexRestriction, "Complex restriction chains are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        var retainBaseAttribute = (children.Count == 0 || castabilityFacet is not null) && root.Type.Name is not null &&
            baseType.Name is not null && baseType.ContentType is { Name: "string", IsString: true } stringContent &&
            stringContent.NamespaceUri == Xs.NamespaceName && basePlan.AttributeWildcard is null &&
            !basePlan.ClosedDefaultAttributeOptOut &&
            restriction.Ancestors(Xs + "schema").FirstOrDefault()?.Attribute("defaultAttributes") is null &&
            basePlan.AttributeUses is [{ MinOccurs: 0, NamespaceUri: "", ValueConstraint: null } use] &&
            ReferenceEquals(use, use.CanonicalDeclaration) && use.Type.IsInteger &&
            use.Type.Name == "integer" && use.Type.NamespaceUri == Xs.NamespaceName;
        NativeStringAssertion? contains = null;
        XName? requiredAttribute = null;
        if (pairedFacet is not null)
        {
            Require(targetNamespace.Length == 0 && !retainConstructorAttributes && root.Type.Name is null &&
                restriction.Parent?.Parent?.Parent is { } owner && owner.Name == Xs + "element" &&
                owner.Parent is { } schema && schema.Name == Xs + "schema" && Elements(schema).Count == 2 &&
                !ReadNillable(owner) && schema.Attribute("defaultAttributes") is null &&
                baseType.Name is not null && baseType.ContentType is { IsString: true, Name: "string" } text &&
                text.NamespaceUri == Xs.NamespaceName && basePlan.AttributeWildcard is null &&
                !basePlan.ClosedDefaultAttributeOptOut && basePlan.presenceAttribute is null &&
                basePlan.AttributeUses is [{ MinOccurs: 0, NamespaceUri: "", ValueConstraint: null } inherited] &&
                ReferenceEquals(inherited, inherited.CanonicalDeclaration) && inherited.Type.IsInteger &&
                inherited.Type.Name == "int" && inherited.Type.NamespaceUri == Xs.NamespaceName,
                "Paired assertions require a string base with one optional local int attribute.",
                NativeDecimalUnsupportedReason.Attributes);
            var presence = localAssertions[0];
            var test = ReadAssertionExpression(presence);
            _ = AssertionNamespace(presence, targetNamespace, assertionNamespace);
            _ = AssertionNamespace(pairedFacet, targetNamespace, assertionNamespace);
            Require(test.Length <= 512, "Presence assertion exceeds capacity.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            Require(Collapse(test) == "@" + basePlan.AttributeUses[0].Name,
                "Expected a direct inherited attribute presence test.", NativeDecimalUnsupportedReason.AssertionGrammar);
            contains = NativeStringAssertion.CompileContains(ReadAssertionExpression(pairedFacet));
            requiredAttribute = basePlan.AttributeUses[0].ExpandedName;
            retainBaseAttribute = true;
        }
        if (retainConstructorAttributes)
        {
            Require(children is [var facet] && facet.Name == Xs + "enumeration" &&
                baseType.ContentType is { Name: "string", IsString: true } &&
                basePlan.AttributeUses.Length == 2 && basePlan.AttributeUses.All(use =>
                    use.MinOccurs == 0 && use.NamespaceUri.Length == 0 && IsAnySimpleType(use.Type)),
                "Constructor targets require a single enumeration and the original selector pair.",
                NativeDecimalUnsupportedReason.ValueType);
            retainBaseAttribute = true;
        }
        Require(castabilityFacet is null || retainBaseAttribute,
            "Complex simple-content assertion is outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
        Require(attributeOnly || retainBaseAttribute || basePlan.AttributeUses.IsEmpty, "Base attribute uses are outside the restriction profile.", NativeDecimalUnsupportedReason.Attributes);
        Require(basePlan.assertions.IsEmpty, "Base assertions are outside the restriction profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
        var content = baseType.ContentType;
        Require(content is not null && !content.IsComplex && !content.IsBoolean,
            "Complex base content is outside the decimal profile.", NativeDecimalUnsupportedReason.ValueType);
        Require(!attributeOnly || content!.IsString, "Restriction references require native text content.",
            NativeDecimalUnsupportedReason.Attributes);
        if (content!.GregorianKind is { } gregorianKind)
        {
            Require(localAssertions.Length == 0 && basePlan.integerAssertions.IsEmpty, "Gregorian assertions excluded.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var characters = maxStringCharacters ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Character context required.", NativeDecimalUnsupportedReason.ValueType);
            var compilation = patternCompilation ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Pattern context required.", NativeDecimalUnsupportedReason.ValueType);
            var atom = new NativeType(null, false, targetNamespace, gregorianKind: gregorianKind, derivationBase: content,
                gregorianFacets: NativeGregorianFacets.Compile(restriction, gregorianKind, characters, compilation, content.GregorianFacets));
            var gregorianGoverning = new NativeType(root.Type.Name, false, targetNamespace, contentType: atom, derivationBase: baseType, isComplexRestriction: true);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, gregorianGoverning, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits);
        }
        if (content!.DurationKind is { } durationKind)
        {
            Require(localAssertions.Length == 0 && basePlan.integerAssertions.IsEmpty, "Duration assertions excluded.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var characters = maxStringCharacters ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Character context required.", NativeDecimalUnsupportedReason.ValueType);
            var compilation = patternCompilation ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Pattern context required.", NativeDecimalUnsupportedReason.ValueType);
            var atom = new NativeType(null, false, targetNamespace, durationKind: durationKind, derivationBase: content,
                durationFacets: NativeDurationFacets.Compile(restriction, durationKind, limits, characters, compilation, content.DurationFacets));
            var durationGoverning = new NativeType(root.Type.Name, false, targetNamespace, contentType: atom, derivationBase: baseType, isComplexRestriction: true);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, durationGoverning, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits);
        }
        if (content!.IsUri || content.FloatingKind is not null)
        {
            Require(localAssertions.Length == 0 && basePlan.integerAssertions.IsEmpty, "URI/floating assertions excluded.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var characters = maxStringCharacters ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Character context required.", NativeDecimalUnsupportedReason.ValueType);
            var compilation = patternCompilation ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Pattern context required.", NativeDecimalUnsupportedReason.ValueType);
            var newAtomic = new NativeType(null, false, targetNamespace, isUri: content.IsUri, textKind: NativeTextKind.Token, floatingKind: content.FloatingKind, derivationBase: content,
                textFacets: content.IsUri ? NativeTextFacets.Compile(restriction, content, characters, compilation, limits) : null,
                floatingFacets: content.FloatingKind is { } kind ? NativeFloatingFacets.Compile(restriction, kind, characters, compilation, content.FloatingFacets) : null);
            var newGoverning = new NativeType(root.Type.Name, false, targetNamespace, contentType: newAtomic, derivationBase: baseType, isComplexRestriction: true);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, newGoverning, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits);
        }
        if (content!.IsString)
        {
            Require((localAssertions.Length == 0 || contains is not null) && basePlan.integerAssertions.IsEmpty, "Text assertions outside profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var characters = maxStringCharacters ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Text context required.", NativeDecimalUnsupportedReason.ValueType);
            var compilation = patternCompilation ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Pattern context required.", NativeDecimalUnsupportedReason.ValueType);
            var textFacetsSource = attributeOnly ? new XElement(restriction.Name, restriction.Attributes()) : restriction;
            var textAtomic = new NativeType(null, false, targetNamespace, isString: true, textKind: content.TextKind,
                textFacets: NativeTextFacets.Compile(textFacetsSource, content, characters, compilation, limits,
                    complexCastability: castabilityFacet is not null, complexContains: contains), derivationBase: content);
            var textGoverning = new NativeType(root.Type.Name, false, targetNamespace, contentType: textAtomic, derivationBase: baseType, isComplexRestriction: true);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, textGoverning, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits)
            {
                presenceAttribute = requiredAttribute,
                AttributeUses = attributeOnly
                    ? CompileRestrictionAttributeReferences(restriction, children, basePlan, token)
                    : retainBaseAttribute ? basePlan.AttributeUses : []
            };
        }
        if (content!.IsCompound)
        {
            Require(localAssertions.Length == 0 && basePlan.integerAssertions.IsEmpty && basePlan.integerListAssertions.IsEmpty, "Compound assertions are outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var characters = maxStringCharacters ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Compound character context required.", NativeDecimalUnsupportedReason.ValueType);
            var compilation = patternCompilation ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Compound pattern context required.", NativeDecimalUnsupportedReason.ValueType);
            var compoundAtomic = new NativeType(null, false, targetNamespace, listItemType: content.ListItemType, unionMembers: content.UnionMembers,
                compoundFacets: NativeCompoundFacets.Compile(restriction, content, limits, characters, compilation), derivationBase: content);
            var compoundGoverning = new NativeType(root.Type.Name, false, targetNamespace, contentType: compoundAtomic, derivationBase: baseType, isComplexRestriction: true);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, compoundGoverning, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits);
        }
        if (content!.InterchangeKind is { } interchangeKind)
        {
            Require(localAssertions.Length == 0 && basePlan.integerAssertions.IsEmpty, "Interchange assertions are outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var characters = maxStringCharacters ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Interchange character context required.", NativeDecimalUnsupportedReason.ValueType);
            var compilation = patternCompilation ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Interchange pattern context required.", NativeDecimalUnsupportedReason.ValueType);
            var interchangeAtomic = new NativeType(null, false, targetNamespace, interchangeKind: interchangeKind,
                interchangeFacets: NativeInterchangeFacets.Compile(restriction, interchangeKind, characters, compilation, content.InterchangeFacets), derivationBase: content);
            var interchangeGoverning = new NativeType(root.Type.Name, false, targetNamespace, contentType: interchangeAtomic, derivationBase: baseType, isComplexRestriction: true);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, interchangeGoverning, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits);
        }
        if (content!.CalendarKind is { } calendarKind)
        {
            Require(localAssertions.Length == 0 && basePlan.integerAssertions.IsEmpty, "Calendar assertions are outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var characters = maxStringCharacters ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Calendar character context required.", NativeDecimalUnsupportedReason.ValueType);
            var compilation = patternCompilation ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Calendar pattern context required.", NativeDecimalUnsupportedReason.ValueType);
            var calendarAtomic = new NativeType(null, false, targetNamespace, calendarKind: calendarKind,
                calendarFacets: NativeCalendarFacets.Compile(new XElement(restriction.Name, restriction.Attributes(), children), calendarKind, limits, characters, compilation, content.CalendarFacets), derivationBase: content);
            var calendarGoverning = new NativeType(root.Type.Name, false, targetNamespace, contentType: calendarAtomic, derivationBase: baseType, isComplexRestriction: true);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, calendarGoverning, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits);
        }
        if (content!.IsDate)
        {
            Require(localAssertions.Length == 0 && basePlan.integerAssertions.IsEmpty,
                "Date restriction assertions are outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var dateCharacters = maxStringCharacters ?? throw new NativeProfileException(NativeOutcome.Unsupported,
                "Date restriction requires the native scalar profile.", NativeDecimalUnsupportedReason.ValueType);
            var dateCompilation = patternCompilation ?? throw new NativeProfileException(NativeOutcome.Unsupported, "Date pattern context unavailable.", NativeDecimalUnsupportedReason.ValueType);
            var dateFacets = new XElement(restriction.Name, restriction.Attributes(), children);
            var dateAtomic = new NativeType(null, false, targetNamespace, isDate: true,
                dateFacets: NativeDateFacets.CompileDerived(dateFacets, dateCharacters, content.DateFacets, dateCompilation), derivationBase: content);
            var dateGoverning = new NativeType(root.Type.Name, false, targetNamespace, contentType: dateAtomic,
                derivationBase: baseType, isComplexRestriction: true);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, dateGoverning, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits);
        }
        Require(content.NumericPatterns is null, "Numeric complex restriction over lexical patterns is outside this slice.", NativeDecimalUnsupportedReason.ValueType);
        Require(!children.Any(e => e.Name == Xs + "pattern"), "Numeric complex patterns are outside this date slice.", NativeDecimalUnsupportedReason.ValueType);
        Require(content!.IsInteger || localAssertions.Length == 0 && basePlan.integerAssertions.IsEmpty,
            "Contextual assertions on noninteger content are outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
        var facetsOnly = new XElement(restriction.Name, restriction.Attributes(), children.Where(e => e.Name != Xs + "assert"));
        var inheritedAssertions = basePlan.integerAssertions;
        var effectiveAssertions = inheritedAssertions.AddRange(CompileIntegerAssertions(localAssertions, targetNamespace, assertionNamespace, limits, token));
        Require(effectiveAssertions.Length <= 8, "Effective integer assertion capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var atomic = content!.IsInteger
            ? new NativeType(null, false, targetNamespace, isInteger: true,
                integerFacets: NativeIntegerFacets.CompileDerived(facetsOnly, content.IntegerFacets, limits), derivationBase: content)
            : new NativeType(null, false, targetNamespace,
                facets: NativeDecimalFacets.CompileDerived(facetsOnly, content.Facets, limits, nativeDerivation: true), derivationBase: content);
        var governing = new NativeType(root.Type.Name, false, targetNamespace, contentType: atomic,
            derivationBase: baseType, isComplexRestriction: true);
        return new NativeDecimalSchema(new NativeDeclaration(root.Name, governing, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits) { integerAssertions = effectiveAssertions };
    }

    private static ImmutableArray<NativeDeclaration> CompileRestrictionAttributeReferences(
        XElement restriction, IReadOnlyList<XElement> references, NativeDecimalSchema basePlan, CancellationToken token)
    {
        Require(basePlan.AttributeWildcard is null &&
            basePlan.AttributeUses.All(use => !ReferenceEquals(use, use.CanonicalDeclaration) && use.ValueConstraint is null),
            "Restriction references require a closed base with unconstrained global attribute uses.",
            NativeDecimalUnsupportedReason.Attributes);
        var globals = NativeAttributeDeclarations.For(restriction);
        Require(globals is not null, "Restriction requires a global attribute context.", NativeDecimalUnsupportedReason.Attributes);
        var uses = basePlan.AttributeUses.ToBuilder();
        var names = new HashSet<XName>();
        foreach (var reference in references)
        {
            token.ThrowIfCancellationRequested();
            Attributes(reference, "ref");
            Require(Elements(reference).Count == 0 && reference.Attribute("ref") is not null,
                "Restriction requires a bare global attribute reference.", NativeDecimalUnsupportedReason.Attributes);
            var name = AttributeReferenceName(reference);
            Check(names.Add(name), "Duplicate restriction attribute reference.");
            Check(globals!.Declarations.TryGetValue(name, out var global), "Unresolved restriction attribute reference.");
            var index = -1;
            for (var i = 0; i < uses.Count; i++)
            {
                if (uses[i].ExpandedName != name) continue;
                index = i;
                break;
            }
            Check(index >= 0, "A closed restriction cannot add an attribute use.");
            var inherited = uses[index];
            Check(ReferenceEquals(inherited.CanonicalDeclaration, global) && inherited.MinOccurs == 0,
                "Restriction must preserve the declaration and cannot make a required attribute optional.");
            uses[index] = new NativeDeclaration(inherited.Name, inherited.Type, 0, 1, inherited.NamespaceUri,
                isAttribute: true, referencedDeclaration: global);
        }

        return uses.ToImmutable();
    }
}
