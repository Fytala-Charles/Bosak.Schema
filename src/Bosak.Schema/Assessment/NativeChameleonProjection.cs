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
