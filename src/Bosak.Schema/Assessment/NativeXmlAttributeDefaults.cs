// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Preserves XML wildcard scope and partial assessment on bounded mixed sequences.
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
//                      | Charles Korthout | 0.2   | 15-12-2026     | Admit xml:space only on the bounded recursive ID group route.                            |
//                      | Charles Korthout | 0.3   | 15-12-2026     | Allow XML attributes through closed group use validation.                                |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed record NativeXmlAttributeDefaults(XName Name, NativeStrictAttributeWildcard Wildcard,
    bool Redefine, NativeStrictAttributeWildcard? Basis = null) : NativeRedefinedComplexBase(Name);

internal sealed partial class NativeDecimalSchema
{
    private static readonly XName XmlLanguage = XNamespace.Xml + "lang";
    private NativeStrictAttributeWildcard? xmlRootDefault;
    private bool xmlLanguageSequence;

    private static NativeXmlAttributeDefaults ReadXmlDefaults(XElement source)
    {
        Attributes(source, "defaultAttributes");
        var members = Elements(source);
        Require(members is [var directive, var group, var element] &&
            (directive.Name == Xs + "override" || directive.Name == Xs + "redefine") &&
            group.Name == Xs + "attributeGroup" && element.Name == Xs + "element" &&
            Elements(directive) is [var replacement] && replacement.Name == Xs + "complexType",
            "XML defaults require one direct type replacement, group and root.");
        var redefine = members[0].Name == Xs + "redefine";
        var type = Elements(members[0])[0];
        Attributes(type, "name");
        if (redefine)
        {
            var restriction = ReadEmptyComplexContentRestriction(type);
            Require(restriction is not null && Elements(restriction).Count == 1,
                "XML defaults require an empty restriction.");
            Attributes(restriction!.Parent!);
            Attributes(restriction, "base");
            Attributes(Single(restriction, "sequence"));
        }
        else CheckEmptyXmlType(type, false);

        Attributes(members[1], "name");
        Check(ReadDefaultAttributeGroupName(source, source.Attribute("defaultAttributes")!) == XName.Get(Name(members[1])),
            "Default group does not resolve to the entry group.");
        var any = Single(members[1], "anyAttribute");
        Attributes(any, "namespace", "processContents");
        var wildcard = CompileStrictAttributeWildcard(any, "", allowLax: true);
        Require(IsXmlWildcard(wildcard), "Expected an XML-only lax attribute wildcard.");

        Attributes(members[2], "name");
        var mixed = Single(members[2], "complexType");
        Attributes(mixed, "mixed");
        var sequence = Single(mixed, "sequence");
        Attributes(sequence);
        Require(ReadMixedContent(mixed) &&
            Elements(sequence).Count is >= 1 and <= 8, "XML defaults require one bounded mixed sequence.");
        foreach (var child in Elements(sequence))
        {
            Attributes(child, "name", "type");
            Require(child.Name == Xs + "element" && child.Attribute("type") is not null &&
                ResolveTypeName(child).NamespaceName.Length == 0 && Elements(child).Count == 0,
                "XML defaults require local children with no-namespace named types.");
        }
        // The target types must never inherit the entry default through the aggregate document.
        source.Attribute("defaultAttributes")!.Remove();
        members[1].Remove();
        return new(XName.Get(Name(type)), wildcard, redefine);
    }

    private static NativeStrictAttributeWildcard? CheckEmptyXmlType(XElement type, bool original)
    {
        Require(type.Name == Xs + "complexType", "Expected an empty complex type.");
        Attributes(type, "name");
        var members = Elements(type);
        Require(members.Count == (original ? 2 : 1) && members[0].Name == Xs + "sequence" &&
            Elements(members[0]).Count == 0, "Expected an empty sequence.");
        Attributes(members[0]);
        if (!original) return null;
        var any = members[1];
        Require(any.Name == Xs + "anyAttribute", "Expected an attribute wildcard on the base type.");
        Attributes(any, "namespace", "processContents");
        var basis = CompileStrictAttributeWildcard(any, "", allowLax: true);
        Require(basis is { Mode: "##other", IsLax: true }, "Expected a lax foreign wildcard base.");
        return basis;
    }

    private static bool IsXmlWildcard(NativeStrictAttributeWildcard? wildcard) =>
        wildcard is { Mode: "enumeration", IsLax: true, Namespaces.Count: 1, DisallowDefined: false,
            DisallowedNames.Count: 0 } && wildcard.Allows(XNamespace.Xml.NamespaceName);

    private bool CanAssessAttribute(XAttribute attribute) =>
        IsAdmittedInstanceAttribute(attribute) || xmlLanguageSequence && attribute.Name == XmlLanguage ||
        recursiveIdGroup && attribute.Name == XNamespace.Xml + "space" ||
        xmlContent is not null && attribute.Name.Namespace == XNamespace.Xml ||
        attribute.Name.Namespace != Xsi && attribute.Name.Namespace != XNamespace.Xml;

    private static NativeDecimalSchema CompileXmlRestriction(NativeDeclaration root,
        NativeXmlAttributeDefaults scope, NativeNumericLimits limits)
    {
        var basis = new NativeType(null, false, "") { EmptyContent = true, AttributeWildcard = scope.Basis };
        var derived = new NativeType(root.Type.Name, false, "", baseName: scope.Name,
            derivationBase: basis, isComplexRestriction: true)
        {
            EmptyContent = true, AttributeWildcard = scope.Wildcard
        };
        return new NativeDecimalSchema(new NativeDeclaration(root.Name, derived, root.MinOccurs,
            root.MaxOccurs, root.NamespaceUri), [], [], limits) { NestedProfile = true };
    }
}
