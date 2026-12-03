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
// ===========================================================================================================================================================
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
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

    private static XName ProjectChameleonExtension(XElement original, XElement projection, string effectiveNamespace)
    {
        Attributes(original, "name");
        var content = Single(original, "simpleContent");
        Attributes(content);
        var extension = Single(content, "extension");
        Attributes(extension, "base");
        var group = Single(extension, "attributeGroup");
        Attributes(group, "ref");
        Require(Elements(group).Count == 0, "Chameleon group reference must be empty.",
            NativeDecimalUnsupportedReason.DeclarationShape);

        var baseName = ResolveTypeName(extension, "base");
        var groupName = AttributeReferenceName(group);
        var source = original.Parent!;
        Require(baseName.Namespace == XNamespace.None && groupName.Namespace == XNamespace.None &&
            source.Elements(Xs + "simpleType").Any(t => (string?)t.Attribute("name") == baseName.LocalName) &&
            source.Elements(Xs + "attributeGroup").Any(g => (string?)g.Attribute("name") == groupName.LocalName),
            "Chameleon extension base and group must originate in the same source.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var prefix = BindChameleonNamespace(projection, effectiveNamespace);
        var projectedExtension = projection.Element(Xs + "simpleContent")!.Element(Xs + "extension")!;
        projectedExtension.SetAttributeValue("base", prefix + ":" + baseName.LocalName);
        projectedExtension.Element(Xs + "attributeGroup")!.SetAttributeValue("ref", prefix + ":" + groupName.LocalName);
        return XName.Get(Name(original), effectiveNamespace);
    }

    private static XName ProjectChameleonAttributeGroup(XElement original, XElement projection,
        string effectiveNamespace, string attributeForm)
    {
        Attributes(original, "name");
        var uses = Elements(original);
        Require(uses.Count is > 0 and <= 16, "Chameleon attribute group size is outside the profile.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var projectedUses = Elements(projection);
        for (var index = 0; index < uses.Count; index++)
        {
            var use = uses[index];
            Require(use.Name == Xs + "attribute" && Elements(use).Count == 0,
                "Chameleon group requires direct typed attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
            Attributes(use, "name", "type", "use", "form");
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
        Require(members.Count == 1 && members[0].Name == Xs + "restriction" && members[0].Attribute("base") is not null,
            "Chameleon types require a named scalar restriction base.", NativeDecimalUnsupportedReason.ValueType);
        var restriction = members[0];
        var facets = Elements(restriction);
        Require(facets.All(facet => facet.Name.Namespace == Xs && facet.Name.LocalName != "assertion" && !facet.HasElements),
            "Nested or assertion facets are outside this chameleon profile.", NativeDecimalUnsupportedReason.ValueType);

        // Materialize the absence of a default binding before attaching the clone to a new parent.
        if (projection.Attribute("xmlns") is null && original.GetDefaultNamespace() == XNamespace.None)
            projection.Add(new XAttribute("xmlns", ""));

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

        var baseName = ResolveTypeName(restriction, "base");
        if (baseName.Namespace == XNamespace.None)
        {
            var prefix = BindChameleonNamespace(projection, effectiveNamespace);
            projection.Element(Xs + "restriction")!.SetAttributeValue("base", prefix + ":" + baseName.LocalName);
            baseName = XName.Get(baseName.LocalName, effectiveNamespace);
        }

        if (baseName.Namespace == Xs)
            Require(baseName.LocalName is "decimal" or "integer" or "string" or "boolean" or "QName",
                "Built-in base is outside the bounded chameleon profile.", NativeDecimalUnsupportedReason.ValueType);
        else
        {
            Require(baseName.NamespaceName == effectiveNamespace,
                "Foreign custom bases are outside the bounded chameleon profile.", NativeDecimalUnsupportedReason.ValueType);
            projectedBases.Add(baseName);
        }

        return XName.Get(Name(original), effectiveNamespace);
    }
}
