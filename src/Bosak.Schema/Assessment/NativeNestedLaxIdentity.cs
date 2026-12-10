// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 10 December 2026
// PURPOSE              : Assesses bounded string identity constraints on a nested lax sequence.
// SPECIAL NOTES        : Selects original element nodes and compares assessed field values.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 10-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private sealed record LaxIdentityPath(bool Descendant, ImmutableArray<XName?> Steps);
    private sealed record LaxIdentity(
        ImmutableArray<LaxIdentityPath> Keys, ImmutableArray<LaxIdentityPath> References,
        NativeDeclaration KeyAttribute, NativeDeclaration ReferenceElement);

    private LaxIdentity? nestedLaxIdentity;

    private static bool IsNestedLaxIdentityOwner(XElement complex) =>
        Elements(complex) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var laxOwner, var reference] &&
        laxOwner.Name == Xs + "element" && reference.Name == Xs + "element" &&
        laxOwner.Element(Xs + "complexType")?.Element(Xs + "sequence")?.Element(Xs + "any") is { } wildcard &&
        Collapse((string?)wildcard.Attribute("processContents") ?? "") == "lax" &&
        reference.Attribute("type") is not null && ResolveTypeName(reference) == Xs + "string" &&
        Collapse((string?)reference.Attribute("maxOccurs") ?? "") == "unbounded";

    private static (ImmutableArray<LaxIdentityPath> Paths, string Field) ReadNestedLaxIdentitySelector(XElement constraint)
    {
        var keyref = constraint.Name == Xs + "keyref";
        Attributes(constraint, keyref ? ["name", "refer"] : ["name"]);
        var members = Elements(constraint);
        Require(members is [_, _] && members[0].Name == Xs + "selector" && members[1].Name == Xs + "field",
            "Nested lax identity requires one selector and one field.", NativeDecimalUnsupportedReason.DeclarationShape);
        var selector = members[0];
        var field = members[1];
        Attributes(selector, "xpath");
        Attributes(field, "xpath");
        var expression = (string?)selector.Attribute("xpath") ?? "";
        var fieldText = Collapse((string?)field.Attribute("xpath") ?? "");
        Require(Elements(selector).Count == 0 && Elements(field).Count == 0 && expression.Length <= 512 &&
            (keyref ? fieldText == "." : fieldText.StartsWith('@') && IsLocalIdentityName(fieldText[1..])),
            "Nested lax identity field or selector is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);

        var branches = expression.Split('|', StringSplitOptions.TrimEntries);
        Require(branches.Length is >= 1 and <= 4, "Nested lax selector branch capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        var paths = ImmutableArray.CreateBuilder<LaxIdentityPath>(branches.Length);
        foreach (var branch in branches)
        {
            var descendant = branch.StartsWith(".//", StringComparison.Ordinal);
            var path = descendant ? branch[3..] : branch.StartsWith("./", StringComparison.Ordinal) ? branch[2..] : branch;
            var tokens = path.Split('/', StringSplitOptions.TrimEntries);
            Require(keyref ? tokens.Length == 1 : descendant && tokens.Length is 4 or 5,
                "Nested lax selector path is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            var steps = ImmutableArray.CreateBuilder<XName?>(tokens.Length);
            foreach (var token in tokens)
            {
                Require(token == "*" || token.Contains(':'),
                    "Nested lax selectors require qualified names or a child wildcard.", NativeDecimalUnsupportedReason.DeclarationShape);
                steps.Add(token == "*" ? null : ResolveTypeQName(selector, token));
            }
            paths.Add(new LaxIdentityPath(descendant, steps.MoveToImmutable()));
        }
        return (paths.MoveToImmutable(), fieldText);
    }

    private void CompileNestedLaxIdentity(XElement owner, XElement key, XElement reference,
        Func<XName, NativeDecimalSchema> resolveElement, HashSet<string> identityNames)
    {
        Attributes(owner, "name");
        Require(owner.Parent?.Attribute("xpathDefaultNamespace") is null &&
            Children is [{ MinOccurs: 1, MaxOccurs: 1, Container.nestedLaxSequence: not null }, _],
            "Nested lax identity requires the admitted root sequence.", NativeDecimalUnsupportedReason.DeclarationShape);
        var series = Children[1];
        Require(series is { MinOccurs: 0, MaxOccurs: int.MaxValue, IsNillable: false, ValueConstraint: null, Container: null } &&
            series.Type.Name == "string" && series.Type.NamespaceUri == Xs.NamespaceName,
            "Nested lax identity reference requires a direct xs:string series.", NativeDecimalUnsupportedReason.DeclarationShape);

        var (keys, field) = ReadNestedLaxIdentitySelector(key);
        var (references, _) = ReadNestedLaxIdentitySelector(reference);
        var recordName = keys[0].Steps[^1];
        Require(recordName is not null && recordName.NamespaceName == Root.NamespaceUri &&
            keys.All(path => path.Steps[0] == Children[0].ExpandedName && path.Steps[^1] == recordName &&
                path.Steps[1] is { } wrapper && wrapper.NamespaceName == Root.NamespaceUri &&
                path.Steps.Skip(2).Take(path.Steps.Length - 3).All(step => step is null)) &&
            references.All(path => path.Steps[0] == series.ExpandedName),
            "Nested lax identity selectors do not bind the admitted record and reference series.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var record = resolveElement(recordName!);
        var attribute = XName.Get(field[1..]);
        Require(record.recursiveLaxRecord && record.AttributeUses is [var use] && use.ExpandedName == attribute,
            "Nested lax key must select the recursive record string attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
        var keyName = Name(key);
        Check(identityNames.Add(keyName) && identityNames.Add(Name(reference)), "Duplicate identity-constraint name.");
        Check(ResolveTypeName(reference, "refer") == XName.Get(keyName, Root.NamespaceUri),
            "Nested lax key reference does not name its companion key.");
        nestedLaxIdentity = new LaxIdentity(keys, references, record.AttributeUses[0], series);
    }

    private static bool MatchesLaxIdentityPath(XElement root, XElement node, LaxIdentityPath path)
    {
        XElement? current = node;
        for (var index = path.Steps.Length - 1; index >= 0; index--)
        {
            if (current is null || current == root || path.Steps[index] is { } name && current.Name != name)
                return false;
            current = current.Parent;
        }
        return path.Descendant || current == root;
    }

    private static void CheckNestedLaxIdentity(NativeAssessedDocument document, LaxIdentity identity, CancellationToken token)
    {
        var root = document.CreateDocumentCopy().Root!;
        var keyValues = new HashSet<string>(StringComparer.Ordinal);
        var fields = document.Attributes.Where(attribute =>
            ReferenceEquals(attribute.Declaration, identity.KeyAttribute)).ToDictionary(attribute => attribute.OwnerElementIndex);
        var references = new List<string>();
        var ordinal = 0;
        foreach (var node in root.DescendantsAndSelf())
        {
            token.ThrowIfCancellationRequested();
            var index = ordinal++;
            if (identity.Keys.Any(path => MatchesLaxIdentityPath(root, node, path)))
            {
                Check(fields.TryGetValue(index, out var field) && field.StringValue is not null,
                    "A selected nested lax key has no string field.");
                Check(keyValues.Add(field!.StringValue!), "Duplicate nested lax key value.");
            }
            if (identity.References.Any(path => MatchesLaxIdentityPath(root, node, path)))
            {
                var state = document.Elements[index];
                Require(ReferenceEquals(state.Declaration, identity.ReferenceElement) && state.StringValue is not null,
                    "Nested lax keyref must select the assessed string series.", NativeDecimalUnsupportedReason.DeclarationShape);
                references.Add(state.StringValue!);
            }
        }
        Check(references.All(keyValues.Contains), "Nested lax key reference has no corresponding value.");
    }
}
