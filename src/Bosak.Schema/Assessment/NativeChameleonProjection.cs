// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 29 November 2026
// PURPOSE              : Projects a bounded chameleon simple type into an effective namespace.
// SPECIAL NOTES        : Private compilation context; no ambient state or public authority factories.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 29-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 29-11-2026     | Carry original chameleon source coordinates.                                             |
//                      | Charles Korthout | 0.3   | 03-12-2026     | Qualify empty chameleon owners with a lax attribute wildcard                             |
//                      | Charles Korthout | 0.4   | 03-12-2026     | Admit chameleon owners with an optional lax element wildcard                            |
//                      | Charles Korthout | 0.5   | 03-12-2026     | Project named simple-content extensions and local attribute groups                       |
//                      | Charles Korthout | 0.6   | 03-12-2026     | Project simple-content restrictions and global attribute references                      |
//                      | Charles Korthout | 0.7   | 09-12-2026     | Project two qualified implicit-anyType particles from a named chameleon base.             |
//                      | Charles Korthout | 0.8   | 09-12-2026     | Recognize and project the bounded recursive component graph.                              |
//                      | Charles Korthout | 0.9   | 09-12-2026     | Project the recursive self-reference and its original XPath default.                      |
//                      | Charles Korthout | 0.10  | 19-12-2026     | Project fixed int constraints on bounded local attribute groups.                         |
//                      | Charles Korthout | 0.11  | 23-12-2026     | Project named list items, union members and inline restriction bases.                    |
//                      | Charles Korthout | 0.12  | 23-12-2026     | Retain positiveInteger on projected named restrictions.                                  |
//                      | Charles Korthout | 0.13  | 26-12-2026     | Recognize repeated qualified self references with an optional string attribute.          |
// ===========================================================================================================================================================
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private sealed record ChameleonRecursiveGroup(XElement Type, XElement Group, XElement AttributeGroupUse, bool Repeated);

    private static ChameleonRecursiveGroup? ReadChameleonRecursiveGroup(XElement schema, string targetNamespace)
    {
        if (schema.Attribute("defaultAttributes") is not null || schema.Attribute("xpathDefaultNamespace") is not null ||
            Form(schema, "elementFormDefault", "unqualified") != "qualified")
            return null;
        var members = Elements(schema);
        if (members.Count != 6 || members.Any(member => member.Attribute("name") is null)) return null;
        var root = members.FirstOrDefault(e => e.Name == Xs + "element");
        var type = members.FirstOrDefault(e => e.Name == Xs + "complexType");
        var group = members.FirstOrDefault(e => e.Name == Xs + "group");
        var attributeGroup = members.FirstOrDefault(e => e.Name == Xs + "attributeGroup");
        var attribute = members.FirstOrDefault(e => e.Name == Xs + "attribute");
        var simple = members.FirstOrDefault(e => e.Name == Xs + "simpleType");
        if (root is null || type is null || group is null || attributeGroup is null || attribute is null || simple is null ||
            root.Attribute("type") is null || Elements(root).Count != 0 ||
            Elements(type) is not [var groupUse, var attributeGroupUse] ||
            groupUse.Name != Xs + "group" || attributeGroupUse.Name != Xs + "attributeGroup" ||
            groupUse.Attribute("ref") is null || attributeGroupUse.Attribute("ref") is null ||
            Elements(groupUse).Count != 0 || Elements(attributeGroupUse).Count != 0 ||
            Elements(group) is not [var sequence] || sequence.Name != Xs + "sequence" ||
            Elements(sequence) is not [var self] || self.Name != Xs + "element" ||
            self.Attribute("ref") is null || Elements(self).Count != 0 ||
            Collapse((string?)self.Attribute("minOccurs") ?? "") != "0" ||
            Elements(attributeGroup) is not [var attributeUse] || attributeUse.Name != Xs + "attribute" ||
            attributeUse.Attribute("ref") is null || Elements(attributeUse).Count != 0 ||
            attribute.Attribute("type") is null || Elements(attribute).Count != 0 ||
            Elements(simple) is not [var restriction] || restriction.Name != Xs + "restriction" ||
            restriction.Attribute("base") is null || ResolveTypeName(restriction, "base") != Xs + "string" ||
            Elements(restriction).Count > 16 ||
            Elements(restriction).Any(facet => facet.Name != Xs + "enumeration" || Elements(facet).Count != 0))
            return null;

        var maximum = Collapse((string?)self.Attribute("maxOccurs") ?? "1");
        var repeated = maximum == "unbounded";
        if (repeated ? targetNamespace.Length == 0 || Elements(restriction).Count != 0
                     : maximum != "1" || Elements(restriction).Count == 0)
            return null;

        if (ResolveTypeName(root) != XName.Get(Name(type), targetNamespace) ||
            ResolveTypeName(groupUse, "ref") != XName.Get(Name(group), targetNamespace) ||
            ResolveTypeName(attributeGroupUse, "ref") != XName.Get(Name(attributeGroup), targetNamespace) ||
            ResolveTypeName(self, "ref") != XName.Get(Name(root), targetNamespace) ||
            ResolveTypeName(attributeUse, "ref") != XName.Get(Name(attribute), targetNamespace) ||
            ResolveTypeName(attribute) != XName.Get(Name(simple), targetNamespace))
            return null;

        Attributes(root, "name", "type");
        Attributes(type, "name");
        Attributes(group, "name");
        Attributes(groupUse, "ref");
        Attributes(sequence);
        Attributes(self, "ref", "minOccurs", "maxOccurs");
        Attributes(attributeGroup, "name");
        Attributes(attributeGroupUse, "ref");
        if (repeated)
        {
            if (Collapse((string?)attributeUse.Attribute("use") ?? "optional") != "optional") return null;
            Attributes(attributeUse, "ref", "use");
        }
        else Attributes(attributeUse, "ref");
        Attributes(attribute, "name", "type");
        return new(type, group, attributeGroupUse, repeated);
    }

    private static XName ProjectChameleonRecursiveComponent(XElement original, XElement projection, string effectiveNamespace)
    {
        var prefix = BindChameleonNamespace(projection, effectiveNamespace);
        foreach (var member in projection.DescendantsAndSelf())
            foreach (var attribute in member.Attributes().Where(a => a.Name == "ref" || a.Name == "type"))
                attribute.Value = prefix + ":" + Collapse(attribute.Value);
        return XName.Get(Name(original), effectiveNamespace);
    }

    private static XElement? FindRecursiveAssertionReference(XElement element, string targetNamespace,
        string defaultXPathNamespace)
    {
        if (element.Name != Xs + "element" || element.Attribute("name") is null ||
            element.Attributes().Any(attribute => !attribute.IsNamespaceDeclaration && attribute.Name != "name") ||
            Elements(element) is not [var owner] || owner.Name != Xs + "complexType" ||
            owner.Attributes().Any(attribute => !attribute.IsNamespaceDeclaration) ||
            Elements(owner) is not [var sequence, var assertion] ||
            assertion.Name != Xs + "assert" || Elements(assertion).Count != 0 ||
            FindRepeatedRecursiveReference(sequence) is not { } reference)
            return null;

        var name = Name(element);
        var xpathDefault = Collapse((string?)assertion.Attribute("xpathDefaultNamespace") ?? defaultXPathNamespace);
        if (ResolveTypeName(reference, "ref") != XName.Get(name, targetNamespace) ||
            xpathDefault != "##targetNamespace" && (targetNamespace.Length == 0 || xpathDefault != targetNamespace) ||
            Collapse((string?)assertion.Attribute("test") ?? "") != $"empty({name}/{name}/{name})")
            return null;

        Attributes(assertion, "test", "xpathDefaultNamespace");
        return reference;
    }

    private static XElement? FindRepeatedRecursiveReference(XElement sequence)
    {
        if (sequence.Name != Xs + "sequence" || Elements(sequence) is not [var reference] ||
            reference.Name != Xs + "element" || reference.Attribute("ref") is null || Elements(reference).Count != 0 ||
            Collapse((string?)reference.Attribute("minOccurs") ?? "") != "0" ||
            Collapse((string?)reference.Attribute("maxOccurs") ?? "") != "unbounded")
            return null;

        Attributes(sequence);
        Attributes(reference, "ref", "minOccurs", "maxOccurs");
        return reference;
    }

    private static XName ProjectChameleonRecursiveAssertion(XElement original, XElement projection, string effectiveNamespace)
    {
        var prefix = BindChameleonNamespace(projection, effectiveNamespace);
        var name = Name(original);
        var owner = Single(projection, "complexType");
        Single(owner.Element(Xs + "sequence")!, "element").SetAttributeValue("ref", prefix + ":" + name);
        owner.Element(Xs + "assert")!.SetAttributeValue("xpathDefaultNamespace", effectiveNamespace);
        return XName.Get(name, effectiveNamespace);
    }

    private static XName CheckChameleonWildcardOwner(XElement original, string effectiveNamespace)
    {
        Attributes(original, "name");
        var complex = Single(original, "complexType");
        Attributes(complex);
        if (ReadOptionalElementWildcard(complex, effectiveNamespace) is not null)
            return XName.Get(Name(original), effectiveNamespace);

        var members = Elements(complex);
        Require(members.Count == 2 && members[0].Name == Xs + "sequence" &&
            members[1].Name == Xs + "anyAttribute",
            "Chameleon element requires a bare empty sequence and an attribute wildcard.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        Attributes(members[0]);
        var wildcard = members[1];
        Attributes(wildcard, "notNamespace", "processContents");
        Require(Elements(members[0]).Count == 0 && Elements(wildcard).Count == 0 &&
            wildcard.Attribute("notNamespace") is not null &&
            Collapse((string?)wildcard.Attribute("processContents") ?? "") == "lax",
            "Chameleon owner requires an empty sequence and a lax negative attribute wildcard.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        return XName.Get(Name(original), effectiveNamespace);
    }

    private static bool IsBoundedImplicitAnyTypeParticle(XElement particle) =>
        particle.Name == Xs + "element" && particle.Attribute("name") is not null &&
        Elements(particle).Count == 0 &&
        particle.Attributes().All(attribute => attribute.IsNamespaceDeclaration ||
            attribute.Name.Namespace == XNamespace.None &&
            attribute.Name.LocalName is "name" or "minOccurs" or "maxOccurs" or "form");

    private static bool IsChameleonAnyTypeSequence(XElement original) =>
        original.Name == Xs + "complexType" && original.Attribute("name") is not null &&
        Elements(original) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var first, var second] &&
        IsBoundedImplicitAnyTypeParticle(first) && IsBoundedImplicitAnyTypeParticle(second);

    private static XName ProjectChameleonAnyTypeSequence(XElement original, XElement projection,
        string effectiveNamespace, string elementForm)
    {
        Attributes(original, "name");
        var sequence = Single(original, "sequence");
        Attributes(sequence);
        foreach (var particle in Elements(sequence))
            Require(Form(particle, "form", elementForm) == "qualified" &&
                Occurs(particle, "minOccurs", 1) == 1 && Occurs(particle, "maxOccurs", 1) is >= 1 and <= 5,
                "The chameleon base requires two qualified, required and bounded anyType particles.",
                NativeDecimalUnsupportedReason.DeclarationShape);

        foreach (var particle in Elements(Single(projection, "sequence")))
            particle.SetAttributeValue("form", "qualified");
        return XName.Get(Name(original), effectiveNamespace);
    }

    private static XName ProjectChameleonSimpleContent(XElement original, XElement projection, string effectiveNamespace)
    {
        Attributes(original, "name");
        var content = Single(original, "simpleContent");
        Attributes(content);
        var derivations = Elements(content);
        Require(derivations.Count == 1, "Chameleon simple content requires one derivation.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var derivation = derivations[0];
        var restriction = derivation.Name == Xs + "restriction";
        Require(restriction || derivation.Name == Xs + "extension", "Unsupported chameleon simple-content derivation.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        Attributes(derivation, "base");

        var baseName = ResolveTypeName(derivation, "base");
        var source = original.Parent!;
        var baseElement = restriction ? Xs + "complexType" : Xs + "simpleType";
        Require(baseName.Namespace == XNamespace.None && source.Elements(baseElement).Any(t =>
            (string?)t.Attribute("name") == baseName.LocalName &&
            (!restriction || t.Element(Xs + "simpleContent")?.Element(Xs + "extension") is not null)),
            "Chameleon derivation requires an admitted base from the same source.",
            NativeDecimalUnsupportedReason.DeclarationShape);

        var references = Elements(derivation);
        Require(references.Count is > 0 and <= 16, "Chameleon attribute reference count is outside the profile.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var group = !restriction && references.Count == 1 && references[0].Name == Xs + "attributeGroup";
        var componentKind = group ? Xs + "attributeGroup" : Xs + "attribute";
        var prefix = BindChameleonNamespace(projection, effectiveNamespace);
        var projectedDerivation = projection.Element(Xs + "simpleContent")!.Element(derivation.Name)!;
        projectedDerivation.SetAttributeValue("base", prefix + ":" + baseName.LocalName);
        var projectedReferences = Elements(projectedDerivation);
        for (var index = 0; index < references.Count; index++)
        {
            var reference = references[index];
            Require(reference.Name == componentKind && Elements(reference).Count == 0,
                "Chameleon derivation requires bare attribute references.", NativeDecimalUnsupportedReason.DeclarationShape);
            Attributes(reference, "ref");
            var name = AttributeReferenceName(reference);
            Require(name.Namespace == XNamespace.None &&
                source.Elements(componentKind).Any(e => (string?)e.Attribute("name") == name.LocalName),
                "Chameleon attribute reference must target a declaration in the same source.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            projectedReferences[index].SetAttributeValue("ref", prefix + ":" + name.LocalName);
        }

        return XName.Get(Name(original), effectiveNamespace);
    }

    private static XName CheckChameleonGlobalAttribute(XElement original, string effectiveNamespace)
    {
        Attributes(original, "name", "type");
        Require(Elements(original).Count == 0 && ResolveTypeName(original).Namespace == Xs,
            "Chameleon global attributes require a built-in type and no children.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        return XName.Get(Name(original), effectiveNamespace);
    }

    private static bool IsFixedIntegerGroup(List<XElement> uses, string attributeForm) =>
        uses.Count == 3 && uses.All(use => use.Name == Xs + "attribute" &&
            use.Attribute("name") is not null && use.Attribute("type") is not null &&
            ((string?)use.Attribute("use") ?? "optional") == "optional" &&
            Form(use, "form", attributeForm) == "unqualified" &&
            ResolveTypeName(use) == Xs + (use.Attribute("fixed") is null ? "string" : "int")) &&
        uses.Count(use => use.Attribute("fixed") is not null) == 1;

    private static XName ProjectChameleonAttributeGroup(XElement original, XElement projection,
        string effectiveNamespace, string attributeForm)
    {
        Attributes(original, "name");
        var uses = Elements(original);
        Require(uses.Count is > 0 and <= 16, "Chameleon attribute group size is outside the profile.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var fixedGroup = IsFixedIntegerGroup(uses, attributeForm);
        var projectedUses = Elements(projection);
        for (var index = 0; index < uses.Count; index++)
        {
            var use = uses[index];
            Require(use.Name == Xs + "attribute" && Elements(use).Count == 0,
                "Chameleon group requires direct typed attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (fixedGroup) Attributes(use, "name", "type", "use", "form", "fixed");
            else Attributes(use, "name", "type", "use", "form");
            Require(ResolveTypeName(use).Namespace == Xs, "Chameleon group requires built-in attribute types.",
                NativeDecimalUnsupportedReason.ValueType);
            if (use.Attribute("form") is null) projectedUses[index].SetAttributeValue("form", attributeForm);
        }

        return XName.Get(Name(original), effectiveNamespace);
    }

    private static string BindChameleonNamespace(XElement projection, string effectiveNamespace)
    {
        var attributes = projection.DescendantsAndSelf().Attributes().ToArray();
        var suffix = 0;
        string prefix;
        do
        {
            prefix = "chameleon" + suffix++;
        }
        while (attributes.Any(attribute =>
            (attribute.IsNamespaceDeclaration && attribute.Name.LocalName == prefix) ||
            attribute.Value.Contains(prefix + ":", StringComparison.Ordinal)));

        projection.Add(new XAttribute(XNamespace.Xmlns + prefix, effectiveNamespace));
        return prefix;
    }

    private static XName ProjectChameleonType(
        XElement original, XElement projection, XElement aggregate, string effectiveNamespace,
        HashSet<XName> projectedBases)
    {
        Require(original.Name == Xs + "simpleType" && original.Attribute("name") is not null,
            "Chameleon libraries admit only named simple types.", NativeDecimalUnsupportedReason.DeclarationShape);
        var members = Elements(original);
        Require(members.Count == 1, "Chameleon types require one construction.", NativeDecimalUnsupportedReason.ValueType);
        if (projection.Attribute("xmlns") is null && original.GetDefaultNamespace() == XNamespace.None)
            projection.Add(new XAttribute("xmlns", ""));

        string? prefix = null;
        string Reference(XElement source, string token, bool compound)
        {
            // Resolve before attaching the clone so entry-only prefixes cannot acquire meaning.
            var type = ResolveTypeQName(source, token);
            if (type.Namespace == Xs)
            {
                Require(compound ? type.LocalName is "string" or "Name" or "int"
                                 : type.LocalName is "decimal" or "integer" or "string" or "boolean" or "QName" or "Name" or "positiveInteger",
                    "Built-in base is outside the bounded chameleon profile.", NativeDecimalUnsupportedReason.ValueType);
                return token;
            }
            Require(type.Namespace == XNamespace.None || type.NamespaceName == effectiveNamespace,
                "Foreign custom bases are outside the bounded chameleon profile.", NativeDecimalUnsupportedReason.ValueType);
            projectedBases.Add(XName.Get(type.LocalName, effectiveNamespace));
            if (type.Namespace != XNamespace.None)
                return token;
            prefix ??= BindChameleonNamespace(projection, effectiveNamespace);
            return prefix + ":" + type.LocalName;
        }

        void Restriction(XElement restriction, XElement copy, bool inline)
        {
            Require(restriction.Name == Xs + "restriction" && restriction.Attribute("base") is not null,
                "Chameleon types require a named scalar restriction base.", NativeDecimalUnsupportedReason.ValueType);
            var facets = Elements(restriction);
            Require(facets.All(facet => facet.Name.Namespace == Xs && facet.Name.LocalName != "assertion" && !facet.HasElements),
                "Nested or assertion facets are outside this chameleon profile.", NativeDecimalUnsupportedReason.ValueType);

            foreach (var facet in facets.Where(facet => facet.Name == Xs + "enumeration"))
            {
                var literal = Collapse((string?)facet.Attribute("value") ?? "");
                var colon = literal.IndexOf(':');
                if (colon <= 0)
                    continue;
                var prefix = literal[..colon];
                var aggregateBindsPrefix = aggregate.Attributes().Any(attribute =>
                    attribute.Name.Namespace == XNamespace.Xmlns && attribute.Name.LocalName == prefix);
                Require(!aggregateBindsPrefix || facet.GetNamespaceOfPrefix(prefix) is not null,
                    "An aggregate-only prefix could change an original QName literal.", NativeDecimalUnsupportedReason.ValueType);
            }

            copy.SetAttributeValue("base", Reference(restriction, Collapse(restriction.Attribute("base")!.Value), inline));
        }

        var construction = members[0];
        var projected = Elements(projection).Single();
        if (construction.Name == Xs + "list")
        {
            Require(construction.Attribute("itemType") is not null && Elements(construction).Count == 0,
                "Projected lists require a named item type.", NativeDecimalUnsupportedReason.ValueType);
            projected.SetAttributeValue("itemType", Reference(construction, Collapse(construction.Attribute("itemType")!.Value), true));
        }
        else if (construction.Name == Xs + "union")
        {
            var inline = Elements(construction);
            var copies = Elements(projected);
            var lexical = (string?)construction.Attribute("memberTypes") ?? "";
            Require(lexical.Length <= 256, "MemberTypes lexical capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            var tokens = Collapse(lexical).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Require(tokens.Length + inline.Count <= 8, "Union member capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            Check(tokens.Length + inline.Count > 0, "A union requires at least one member.");
            if (tokens.Length > 0)
                projected.SetAttributeValue("memberTypes", string.Join(" ", tokens.Select(t => Reference(construction, t, true))));
            for (var index = 0; index < inline.Count; index++)
            {
                var child = inline[index];
                Require(child.Name == Xs + "simpleType" && Elements(child).Count == 1,
                    "Expected an inline union restriction.", NativeDecimalUnsupportedReason.ValueType);
                Restriction(Elements(child)[0], Elements(copies[index]).Single(), true);
            }
        }
        else
            Restriction(construction, projected, false);

        return XName.Get(Name(original), effectiveNamespace);
    }
}
