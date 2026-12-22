// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 26 November 2026
// PURPOSE              : Validates bounded schema annotations before native declaration scans.
// SPECIAL NOTES        : Internal bounded annotation grammar; no public annotation PSVI projection.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 26-11-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.2   | 27-11-2026     | Validate bounded xml:lang on documentation without traversing opaque payloads.             |
//                      | Charles Korthout | 0.3 | 28-11-2026 | Adopt opaque annotations on admitted open-content wrappers only. |
//                      | Charles Korthout | 0.4   | 11-12-2026     | Check inline lax suffix IDs against annotation IDs in their source document.             |
//                      | Charles Korthout | 0.5   | 16-12-2026     | Process opaque annotations on schema default open content.                              |
//                      | Charles Korthout | 0.6   | 18-12-2026     | Validate single-document string content IDs against annotation IDs.                      |
//                      | Charles Korthout | 0.7   | 21-12-2026     | Apply existing annotation validation to assertion facets.                                |
//                      | Charles Korthout | 0.8   | 22-12-2026     | Check mixed alternative and anonymous type IDs against schema annotation IDs.            |
// ===========================================================================================================================================================
using System.Xml;
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    // Inspect the source before version filtering or catalog assembly can erase exclusions.
    private static XAttribute? SimpleContentIdCandidate(XElement schema)
    {
        if (schema.Element(Xs + "complexType")?.Element(Xs + "simpleContent")?.Attribute("id") is not { } id)
            return null;

        var content = id.Parent!;
        var type = content.Parent!;
        if (schema.Name != Xs + "schema" || schema.Elements().ToArray() is not [var first, var element] ||
            first != type || element.Name != Xs + "element" || element.HasElements ||
            type.Elements().ToArray() is not [var only] || only != content ||
            schema.DescendantsAndSelf().Attributes().Any(a => a.Name.Namespace == Versioning))
            return null;

        var children = content.Elements().ToArray();
        if (children.Length is < 1 or > 2 || children.Length == 2 && children[0].Name != Xs + "annotation" ||
            children[^1].Name != Xs + "extension" || children[^1].HasElements)
            return null;

        var extension = children[^1];
        static bool Only(XElement owner, params string[] names) =>
            owner.Attributes().All(a => a.IsNamespaceDeclaration ||
                a.Name.Namespace == XNamespace.None && names.Contains(a.Name.LocalName, StringComparer.Ordinal));

        if (!Only(schema) || !Only(type, "name") || !Only(element, "name", "type") ||
            !Only(content, "id") || !Only(extension, "base") || element.Attribute("name") is null ||
            type.Attribute("name") is not { } name || element.Attribute("type") is null ||
            extension.Attribute("base") is null || ResolveTypeName(extension, "base") != Xs + "string")
            return null;
        var reference = ResolveTypeName(element);
        return reference.Namespace == XNamespace.None && reference.LocalName == Collapse(name.Value) ? id : null;
    }

    private static XElement? MixedTitleUse(XElement schema)
    {
        if (schema.Attribute("targetNamespace") is null || schema.Attribute("defaultAttributes") is not null ||
            schema.Elements().Count() != 2 || schema.Elements(Xs + "complexType").Count() != 1 ||
            schema.Element(Xs + "element")?.Element(Xs + "complexType")?.Element(Xs + "sequence")?
                .Element(Xs + "element") is not { } use ||
            use.Elements().ToArray() is not [var first, var second, var last] ||
            first.Attribute("test") is null || second.Attribute("test") is null || last.Attribute("test") is not null)
            return null;
        return use.Elements().All(a => a.Name == Xs + "alternative" &&
            a.Element(Xs + "complexType")?.Element(Xs + "complexContent")?.Element(Xs + "restriction") is not null)
            ? use : null;
    }

    private static void PrepareSchemaAnnotations(XElement schema, CancellationToken cancellationToken,
        XAttribute? contentId = null)
    {
        var parents = new HashSet<string>(StringComparer.Ordinal)
        {
            "schema", "defaultOpenContent", "element", "attribute", "simpleType", "complexType", "simpleContent", "complexContent",
            "restriction", "extension", "list", "union", "sequence", "choice", "all", "group", "attributeGroup",
            "include", "import", "assert", "assertion", "length", "minLength", "maxLength", "pattern", "enumeration", "whiteSpace",
            "minInclusive", "maxInclusive", "minExclusive", "maxExclusive", "totalDigits", "fractionDigits", "explicitTimezone"
        };
        var count = 0; var identifiers = new HashSet<string>(StringComparer.Ordinal);
        void Visit(XElement owner)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var children = owner.Elements().ToArray();
            var annotations = children.Where(e => e.Name == Xs + "annotation").ToArray();
            if (annotations.Length != 0)
            {
                Require(owner.Name.Namespace == Xs && (parents.Contains(owner.Name.LocalName) || owner.Name == Xs + "openContent" || owner.Name == Xs + "any" && owner.Parent?.Name == Xs + "openContent"), "Annotation parent is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                Check(owner.Name == Xs + "schema" || annotations.Length == 1 && ReferenceEquals(children[0], annotations[0]), "Component annotation must occur once before other members.");
            }
            foreach (var child in children)
            {
                if (child.Name != Xs + "annotation") { Visit(child); continue; }
                Require(++count <= 16, "Annotation wrapper capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                Attributes(child, "id");
                if (child.Attribute("id") is { } identifier)
                {
                    var text = ReadSchemaMetadataId(identifier, "Invalid annotation ID.");
                    Check(identifiers.Add(text), "Duplicate annotation ID.");
                }
                Check(child.Nodes().All(n => n is XElement or XComment or XProcessingInstruction || n is XText t && IsWhitespace(t.Value)), "Annotation wrapper cannot contain character content.");
                foreach (var payload in child.Elements())
                {
                    Check(payload.Name == Xs + "appinfo" || payload.Name == Xs + "documentation", "Unexpected annotation payload wrapper.");
                    if (payload.Name == Xs + "documentation") DocumentationAttributes(payload);
                    else Attributes(payload, "source");
                    // No traversal into payloads: even XSD-named content remains opaque application data.
                }
                child.Remove();
            }
        }
        Visit(schema);
        if (MixedTitleUse(schema) is { } title)
        {
            foreach (var alternative in title.Elements())
            {
                foreach (var id in alternative.Attributes("id").Concat(alternative.Elements(Xs + "complexType").Attributes("id")))
                {
                    var text = ReadSchemaMetadataId(id, "Invalid mixed alternative ID.");
                    Check(identifiers.Add(text), "Duplicate mixed alternative ID.");
                }
            }
        }
        if (contentId is not null)
        {
            var text = ReadSchemaMetadataId(contentId, "Invalid simple content ID.");
            Check(identifiers.Add(text), "Duplicate simple content ID.");
            contentId.Remove();
        }
        if (identifiers.Count != 0 && Elements(schema) is [var root] && root.Name == Xs + "element" &&
            root.Element(Xs + "complexType")?.Element(Xs + "openContent") is { } openContent &&
            Collapse((string?)openContent.Attribute("mode") ?? "") == "suffix" &&
            Collapse((string?)openContent.Element(Xs + "any")?.Attribute("processContents") ?? "") == "lax" &&
            openContent.Attribute("id") is { } openId)
            Check(!identifiers.Contains(Collapse(openId.Value)), "Duplicate open-content ID.");
    }

    private static string ReadSchemaMetadataId(XAttribute id, string diagnostic)
    {
        var text = Collapse(id.Value);
        Check(text.Length != 0, diagnostic);
        try { return XmlConvert.VerifyNCName(text); }
        catch (XmlException) { throw new NativeProfileException(NativeOutcome.Invalid, diagnostic); }
    }

    private static void DocumentationAttributes(XElement documentation)
    {
        var languageName = XNamespace.Xml + "lang";
        Require(documentation.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == languageName || a.Name.NamespaceName.Length == 0 && a.Name.LocalName == "source"),
            "Unsupported documentation attribute.", NativeDecimalUnsupportedReason.Attributes);
        if (documentation.Attribute(languageName) is not { } language) return;
        Require(language.Value.Length <= 256, "Annotation language source capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        // Union whitespace is member-specific: language collapses; the empty string branch preserves.
        Check(language.Value.Length == 0 || NativeTextRules.Accepts(Collapse(language.Value), NativeTextKind.Language),
            "Invalid documentation language value.");
    }

}
