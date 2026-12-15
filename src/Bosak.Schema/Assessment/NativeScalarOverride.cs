// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Validates scalar sequence overrides and their closed foreign declaration bindings.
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
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private sealed record ScalarOverride(XElement Replacement, XName? Element, XName? Attribute);

    private static ScalarOverride? ReadScalarOverride(XElement schema, string targetNamespace)
    {
        if (schema.Elements(Xs + "override").Take(2).ToArray() is not [var directive] ||
            Elements(directive) is not [var replacement] || replacement.Name != Xs + "complexType" ||
            Elements(replacement) is not [var sequence, var attribute] ||
            sequence.Name != Xs + "sequence" || attribute.Name != Xs + "attribute") return null;

        var imported = attribute.Attribute("ref") is not null;
        Require(targetNamespace.Length != 0 && schema.Elements().Count(IsCatalogComposition) == (imported ? 2 : 1),
            "A scalar override requires a named target namespace and at most one import.");
        Attributes(replacement, "name");
        _ = Name(replacement);
        Attributes(sequence);
        var particles = Elements(sequence);
        Require(particles.Count is >= 2 and <= 8 && particles.All(e => e.Name == Xs + "element" && Elements(e).Count == 0),
            "A scalar override requires a bounded sequence of leaf declarations.");
        foreach (var leaf in particles.Take(particles.Count - (imported ? 1 : 0)))
        {
            Attributes(leaf, "name", "type", "minOccurs");
            _ = Name(leaf);
            var type = ResolveTypeName(leaf);
            Require((type == Xs + "integer" || type == Xs + "string") && Occurs(leaf, "minOccurs", 1) is 0 or 1,
                "Expected a local string or integer leaf.");
        }

        Require(Elements(attribute).Count == 0, "Expected a bare scalar attribute.");
        if (!imported)
        {
            Attributes(attribute, "name", "type");
            _ = Name(attribute);
            var type = ResolveTypeName(attribute);
            Require(type == Xs + "integer" || type == Xs + "nonNegativeInteger",
                "Expected a local integer attribute.");
            return new(replacement, null, null);
        }

        Attributes(attribute, "ref");
        var last = particles[^1];
        Attributes(last, "ref", "minOccurs");
        Require(last.Attribute("ref") is not null && Occurs(last, "minOccurs", 1) == 0,
            "Expected an optional terminal element reference.");
        var elementName = ResolveTypeName(last, "ref");
        var attributeName = AttributeReferenceName(attribute);
        var composition = schema.Elements().Where(IsCatalogComposition).ToArray();
        Require(composition[0].Name == Xs + "import" && composition[1] == directive &&
            composition[0].Attribute("schemaLocation") is not null, "Expected a closed import before override.");
        var ns = Collapse((string?)composition[0].Attribute("namespace") ?? "");
        Check(ns.Length != 0 && ns == elementName.NamespaceName && ns == attributeName.NamespaceName,
            "The two references must resolve to the imported namespace.");
        return new(replacement, elementName, attributeName);
    }

    private static void ValidateScalarLibrary(ScalarOverride scope, XElement source, string ns)
    {
        Attributes(source, "targetNamespace", "elementFormDefault", "attributeFormDefault", "version");
        var members = Elements(source);
        Require(members.Count == 2 && members.Count(e => e.Name == Xs + "element") == 1 &&
            members.Count(e => e.Name == Xs + "attribute") == 1,
            "A scalar override import requires one global element and one global attribute.");
        foreach (var member in members)
        {
            Attributes(member, "name", "type");
            var element = member.Name == Xs + "element";
            Check(XName.Get(Name(member), ns) == (element ? scope.Element : scope.Attribute),
                "Imported reference does not name the supplied global declaration.");
            Require(Elements(member).Count == 0 && ResolveTypeName(member) == Xs + (element ? "string" : "nonNegativeInteger"),
                "Unsupported scalar override import type.");
        }
    }
}
