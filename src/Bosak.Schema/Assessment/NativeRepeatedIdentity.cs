// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Compiles and checks bounded row choices and subtree-scoped integer references.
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
using System.Numerics;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private enum RepeatedIdentityKind { StringChoice, IntegerSequence }
    private RepeatedIdentityKind? repeatedIdentity;

    private static RepeatedIdentityKind? RepeatedIdentityShape(XElement schema)
    {
        if (schema.Elements(Xs + "element").Take(2).ToArray() is not [var owner] ||
            owner.Element(Xs + "complexType") is not { } type) return null;
        if (owner.Element(Xs + "unique") is not null && owner.Element(Xs + "keyref") is not null &&
            (string?)type.Element(Xs + "choice")?.Attribute("maxOccurs") == "unbounded")
            return RepeatedIdentityKind.StringChoice;
        if (owner.Element(Xs + "key") is not null && type.Element(Xs + "sequence") is { } sequence &&
            sequence.Elements(Xs + "element").ToArray() is [var first, var second] &&
            first.Element(Xs + "keyref") is not null && first.Attribute("type") is not null &&
            second.Attribute("type") is not null && first.Attribute("maxOccurs") is not null)
            return RepeatedIdentityKind.IntegerSequence;
        return null;
    }

    private static void PrepareRepeatedChoiceMetadata(XElement schema)
    {
        if (RepeatedIdentityShape(schema) != RepeatedIdentityKind.StringChoice ||
            schema.Elements().Take(2).Count() != 1) return;
        if (schema.Attribute("id") is { } id)
        {
            Check(IsLocalIdentityName(Collapse(id.Value)), "Invalid schema ID.");
            id.Remove();
        }
        schema.Element(Xs + "element")!.Attribute(XName.Get("IsDataSet", "urn:schemas-microsoft-com:xml-msdata"))?.Remove();
    }

    private static (XElement Selector, XElement Field) ReadRepeatedConstraint(XElement constraint, bool reference)
    {
        Attributes(constraint, reference ? ["name", "refer"] : ["name"]);
        var parts = Elements(constraint);
        Require(parts is [var selector, var field] && selector.Name == Xs + "selector" &&
            field.Name == Xs + "field", "Expected one selector and one field.");
        foreach (var part in parts)
        {
            Attributes(part, "xpath");
            Require(Elements(part).Count == 0 && part.Attribute("xpath") is { Value.Length: <= 256 },
                "Expected a bounded identity path.");
        }
        return (parts[0], parts[1]);
    }

    private static NativeDecimalSchema CompileRepeatedIdentity(XElement schema, XElement owner,
        RepeatedIdentityKind kind, string ns, Dictionary<XName, NativeType> simple,
        Dictionary<XElement, NativeType> anonymous, NativeNumericLimits limits, int maxStringCharacters,
        CancellationToken token)
    {
        var choice = kind == RepeatedIdentityKind.StringChoice;
        Attributes(schema, "targetNamespace", "elementFormDefault", "attributeFormDefault", "version");
        Require((choice ? ns.Length == 0 : ns.Length != 0 && Form(schema, "elementFormDefault", "unqualified") == "qualified") &&
            Form(schema, "attributeFormDefault", "unqualified") == "unqualified" &&
            Elements(schema).Count == (choice ? 1 : 3) &&
            schema.Elements().All(e => e == owner || e.Name == Xs + "complexType"),
            "Expected standalone local choice or qualified named row types.");
        Attributes(owner, "name");
        var members = Elements(owner);
        Require(members.Count == (choice ? 3 : 2) && members[0].Name == Xs + "complexType" &&
            members[1].Name == Xs + (choice ? "unique" : "key"), "Unexpected repeated table members.");
        Attributes(members[0]);
        var particle = Single(members[0], choice ? "choice" : "sequence");
        Attributes(particle, choice ? ["maxOccurs"] : []);
        var rows = Elements(particle);
        Require(rows.Count == 2 && rows.All(e => e.Name == Xs + "element"), "Expected two row declarations.");
        Check(Name(rows[0]) != Name(rows[1]), "Row names must be distinct.");
        var reference = choice ? members[2] : Single(rows[0], "keyref");
        Require(reference.Name == Xs + "keyref", "Expected a single key reference.");
        var target = ReadRepeatedConstraint(members[1], false);
        var source = ReadRepeatedConstraint(reference, true);
        Check(Name(reference) != Name(members[1]) && reference.Attribute("refer") is not null &&
            ResolveTypeName(reference, "refer") == XName.Get(Name(members[1]), ns),
            "Duplicate constraint or unresolved key reference.");

        var children = ImmutableArray.CreateBuilder<NativeDeclaration>();
        var named = new HashSet<XName>();
        for (var index = 0; index < rows.Count; index++)
        {
            token.ThrowIfCancellationRequested();
            var row = rows[index];
            var binding = (index == 0) == choice ? target : source;
            Attributes(row, choice ? ["name"] : ["name", "type", "maxOccurs"]);
            var maximum = choice ? 1 : Occurs(row, "maxOccurs", 1);
            Require(maximum is >= 1 and <= ScalarSequenceOccurrenceLimit, "Unsupported row occurrence limit.");
            XElement rowType;
            XName? typeName = null;
            if (choice)
            {
                rowType = Single(row, "complexType");
                Attributes(rowType);
                Require(ReadRootStringPath(binding.Selector, true, out _) == XName.Get(Name(row)),
                    "Selector must match its row.");
            }
            else
            {
                Require(index == 0 || Elements(row).Count == 0, "Unexpected nested constraint.");
                typeName = ResolveTypeName(row);
                Require(typeName.NamespaceName == ns && named.Add(typeName), "Expected distinct local named row types.");
                var definition = schema.Elements(Xs + "complexType").FirstOrDefault(t => Name(t) == typeName.LocalName);
                Check(definition is not null, "Unknown row type.");
                rowType = definition!;
                Attributes(rowType, "name");
            }
            var sequence = Single(rowType, "sequence");
            Attributes(sequence);
            var leaf = Single(sequence, "element");
            Attributes(leaf, choice ? ["name", "minOccurs"] : ["name", "minOccurs", "maxOccurs"]);
            var min = Occurs(leaf, "minOccurs", 1);
            Require(min is 0 or 1, "Expected optional or required field.");
            var field = ReadRootStringPath(binding.Field, false, out var attribute);
            NativeDeclaration terminal;
            if (choice)
            {
                var restriction = Single(leaf, "simpleType");
                Require(!attribute && field == XName.Get(Name(leaf)) &&
                    ResolveTypeName(Single(restriction, "restriction"), "base") == Xs + "string" &&
                    anonymous[restriction].IsString, "Expected an inline string child field.");
                terminal = new NativeDeclaration(Name(leaf), anonymous[restriction], min, 1);
            }
            else
            {
                var steps = Collapse(binding.Selector.Attribute("xpath")!.Value).Split('/');
                Require(steps.Length == index + 1 &&
                    (index == 0 || ResolveIdentityConstraintName(binding.Selector, unionStep: steps[0]) == XName.Get(Name(row), ns)) &&
                    ResolveIdentityConstraintName(binding.Selector, unionStep: steps[^1]) == XName.Get(Name(leaf), ns),
                    "Expected the original qualified row and field path.");
                Require((string?)leaf.Attribute("maxOccurs") == "unbounded", "Expected repeated terminals.");
                var complex = Single(leaf, "complexType");
                var content = Single(complex, "simpleContent");
                var extension = Single(content, "extension");
                var use = Single(extension, "attribute");
                Attributes(complex);
                Attributes(content);
                Attributes(extension, "base");
                Attributes(use, "name", "type");
                Require(attribute && field == XName.Get(Name(use)) && Elements(use).Count == 0 &&
                    ResolveTypeName(extension, "base") == Xs + "string" && ResolveTypeName(use) == Xs + "integer",
                    "Expected an integer attribute on string content.");
                var type = new NativeType(null, false, contentType: simple[Xs + "string"]);
                var part = new NativeDeclaration(Name(leaf), type, min, int.MaxValue, ns);
                var partPlan = new NativeDecimalSchema(part, [], [], limits)
                {
                    AttributeUses = [new NativeDeclaration(Name(use), simple[Xs + "integer"], 0, 1, isAttribute: true)]
                };
                terminal = new NativeDeclaration(part.Name, type, min, int.MaxValue, ns) { Container = partPlan };
            }
            var rowComponent = new NativeType(typeName?.LocalName, true, ns);
            var declaration = new NativeDeclaration(Name(row), rowComponent, 1, maximum, ns);
            var rowPlan = new NativeDecimalSchema(declaration, [terminal], [], limits) { NestedProfile = true };
            children.Add(new NativeDeclaration(declaration.Name, rowComponent, 1, maximum, ns) { Container = rowPlan });
        }
        var root = new NativeDeclaration(Name(owner), new NativeType(null, true), 1, 1, ns);
        var plan = new NativeDecimalSchema(root, children.ToImmutable(), [], limits)
        {
            repeatedIdentity = kind, NestedProfile = true, maxStringCharacters = maxStringCharacters,
            DecimalType = simple[Xs + "decimal"], IntegerType = simple[Xs + "integer"],
            StringType = simple[Xs + "string"], BooleanType = simple[Xs + "boolean"],
            NamedTypes = simple.Values.Concat(children.Where(c => c.Type.Name is not null).Select(c => c.Type)).ToImmutableArray()
        };
        plan.roots = plan.roots.Add(root.ExpandedName, plan);
        plan.PrepareInstanceTypes();
        return plan;
    }

    private void CheckRepeatedIdentity(ImmutableArray<NativeElementState>.Builder elements,
        ImmutableArray<NativeElementState>.Builder attributes)
    {
        if (repeatedIdentity == RepeatedIdentityKind.StringChoice)
        {
            var key = Children[0].Container!.Children[0];
            var reference = Children[1].Container!.Children[0];
            var values = new HashSet<string>(StringComparer.Ordinal);
            foreach (var state in elements)
                if (state.Declaration == key)
                    Check(values.Add(state.StringValue!), "Duplicate unique child value.");
            foreach (var state in elements)
                if (state.Declaration == reference)
                    Check(values.Contains(state.StringValue!), "Reference does not match a unique child.");
        }
        else if (repeatedIdentity == RepeatedIdentityKind.IntegerSequence)
        {
            var local = Children[0].Container!.Children[0];
            var target = Children[1].Container!.Children[0];
            var keys = new HashSet<BigInteger>();
            for (var index = 1; index < elements.Count; index++)
            {
                var declaration = elements[index].Declaration;
                if (declaration != local && declaration != target) continue;
                var field = attributes.FirstOrDefault(a => a.OwnerElementIndex == index);
                // XSD 3.11.4 clause 4.3 consults the referencing owner's subtree only.
                if (declaration == local)
                    Check(field is null, "A local keyref cannot see a key table defined above its owner.");
                else
                    Check(field?.IntegerValue is { } value && keys.Add(value), "Missing or duplicate integer key.");
            }
        }
    }
}
