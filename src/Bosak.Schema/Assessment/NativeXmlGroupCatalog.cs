// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Composes a shared XML declaration library and an overridden attribute group.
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
using System.Collections.Immutable;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private static XElement? ComposeXmlGroup(XElement entry, string entryId,
        IReadOnlyDictionary<string, string> catalog, ImmutableDictionary<int, string>.Builder namespaces,
        CancellationToken token)
    {
        if (entry.Elements().Take(3).ToArray() is not [var import, var directive] ||
            import.Name != Xs + "import" || directive.Name != Xs + "override" ||
            (string?)import.Attribute("namespace") != XNamespace.Xml.NamespaceName ||
            Elements(directive) is not [var replacement] || replacement.Name != Xs + "attributeGroup")
            return null;

        _ = Elements(entry);

        static string Resolve(XElement reference, string owner)
        {
            var location = Collapse((string?)reference.Attribute("schemaLocation") ?? "");
            Require(location.Length is > 0 and <= 1024 && Uri.TryCreate(new Uri(owner), location, out var uri) &&
                uri.IsAbsoluteUri && uri.Fragment.Length == 0 && uri.AbsoluteUri.Length <= 1024,
                "Expected a bounded catalog location.");
            return new Uri(new Uri(owner), location).AbsoluteUri;
        }

        XElement Read(string id)
        {
            token.ThrowIfCancellationRequested();
            Require(catalog.TryGetValue(id, out var text), "Missing XML group catalog source.");
            var doc = Parse(text!, 32768, token).Root!;
            Require(doc.Name == Xs + "schema", "Expected an XSD schema.");
            PrepareConditionalInclusion(doc, token);
            PrepareSchemaAnnotations(doc, token);
            Attributes(doc, "targetNamespace", "elementFormDefault", "attributeFormDefault");
            _ = Form(doc, "elementFormDefault", "unqualified");
            _ = Form(doc, "attributeFormDefault", "unqualified");
            return doc;
        }

        Attributes(entry, "targetNamespace", "elementFormDefault", "attributeFormDefault");
        Attributes(import, "schemaLocation", "namespace");
        Attributes(directive, "schemaLocation");
        Require(Elements(import).Count == 0, "Expected an empty import.");
        var ns = TargetNamespace(entry, true);
        Require(ns.Length != 0, "A named XML group catalog requires a target namespace.");
        _ = Form(entry, "elementFormDefault", "unqualified");
        _ = Form(entry, "attributeFormDefault", "unqualified");
        var libraryId = Resolve(import, entryId);
        var targetId = Resolve(directive, entryId);
        Require(libraryId != targetId && libraryId != entryId && targetId != entryId, "Cyclic XML group catalog.");
        var target = Read(targetId);
        var library = Read(libraryId);
        Check(TargetNamespace(target, true) == ns &&
            (string?)library.Attribute("targetNamespace") == XNamespace.Xml.NamespaceName,
            "Catalog target namespace mismatch.");
        Require(target.Elements().Where(IsCatalogComposition).ToArray() is [var dependency] &&
            dependency.Name == Xs + "import" && dependency == target.Elements().First() &&
            (string?)dependency.Attribute("namespace") == XNamespace.Xml.NamespaceName &&
            Elements(dependency).Count == 0 && Resolve(dependency, targetId) == libraryId,
            "The target must import the same XML namespace document.");
        var shared = target.Element(Xs + "import")!;
        Attributes(shared, "schemaLocation", "namespace");
        shared.Remove();
        var attributes = Elements(library);
        Require(attributes.Count is >= 1 and <= 8 && attributes.All(e => e.Name == Xs + "attribute"),
            "The XML library can only supply global attributes.");
        var globals = new HashSet<XName>();
        foreach (var attribute in attributes)
        {
            Attributes(attribute, "name", "type");
            var name = Name(attribute);
            Check(globals.Add(XNamespace.Xml + name), "Duplicate XML attribute declaration.");
            Require(name switch
            {
                "id" => Elements(attribute).Count == 0 && ResolveTypeName(attribute) == Xs + "ID",
                "lang" or "base" => Elements(attribute).Count == 0 && attribute.Attribute("type") is null,
                "space" => attribute.Attribute("type") is null &&
                    ResolveTypeName(Single(Single(attribute, "simpleType"), "restriction"), "base") == Xs + "token",
                _ => false
            }, "Unsupported declaration in the supplied XML library.");
        }

        void ValidateGroup(XElement group)
        {
            Attributes(group, "name");
            var names = new HashSet<XName>();
            foreach (var use in Elements(group))
            {
                Attributes(use, "ref");
                Require(use.Name == Xs + "attribute" && Elements(use).Count == 0, "Expected XML attribute references.");
                var key = AttributeReferenceName(use);
                Check(globals.Contains(key) && names.Add(key), "Missing or duplicate XML attribute reference.");
            }
        }

        Require(target.Elements(Xs + "attributeGroup").Count() == 1, "Expected one attribute group.");
        var original = target.Element(Xs + "attributeGroup")!;
        Check(Name(original) == Name(replacement), "Unknown XML group replacement target.");
        ValidateGroup(original);
        ValidateGroup(replacement);
        original.ReplaceWith(CopyRedefineComponent(replacement));
        var index = Elements(target).Count;
        foreach (var attribute in attributes)
        {
            namespaces.Add(index++, XNamespace.Xml.NamespaceName);
            target.Add(CopyRedefineComponent(attribute));
        }
        return target;
    }
}
