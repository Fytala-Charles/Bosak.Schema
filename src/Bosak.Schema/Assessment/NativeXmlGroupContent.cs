// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Binds finite model group choices and assesses recursive global element references.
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
    private sealed record XmlParticle(ImmutableHashSet<XName> Names, int Minimum, int Maximum);
    private sealed record XmlContent(NativeType Type, ImmutableArray<NativeDeclaration> Uses,
        ImmutableArray<XmlParticle> Particles);
    private XmlContent? xmlContent;

    private static NativeDecimalSchema CompileXmlContent(XElement schema, string ns, XElement[] declarations,
        Dictionary<XName, NativeType> simple, NativeNumericLimits limits, int maxStringCharacters,
        NativeAttributeDeclarations globals, CancellationToken token)
    {
        Require(Elements(schema).All(e => e.Name == Xs + "complexType" || e.Name == Xs + "group" ||
            e.Name == Xs + "element" || e.Name == Xs + "attributeGroup" ||
            e.Name == Xs + "attribute" && DefinitionNamespace(e, ns) == XNamespace.Xml.NamespaceName),
            "Unsupported component in the XML group catalog.");
        var names = new HashSet<XName>();
        foreach (var element in declarations)
            Check(names.Add(XName.Get(Name(element), ns)), "Duplicate global element.");
        var groups = new Dictionary<XName, XElement>();
        foreach (var group in schema.Elements(Xs + "group"))
        {
            Attributes(group, "name");
            Require(groups.Count < 16, "Group capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            Check(groups.TryAdd(XName.Get(Name(group), ns), group), "Duplicate model group.");
        }

        var expanded = new Dictionary<XName, ImmutableHashSet<XName>>();
        var active = new HashSet<XName>();
        ImmutableHashSet<XName> ResolveParticle(XElement particle)
        {
            token.ThrowIfCancellationRequested();
            Require(Elements(particle).Count == 0 && particle.Attribute("ref") is not null,
                "Only global references are supported in these particles.");
            var name = ResolveTypeName(particle, "ref");
            if (particle.Name == Xs + "element")
            {
                Check(names.Contains(name), "Unknown global element reference.");
                return ImmutableHashSet.Create(name);
            }
            Require(particle.Name == Xs + "group", "Expected an element or group reference.");
            return Expand(name);
        }

        ImmutableHashSet<XName> Alternatives(XElement choice)
        {
            var alternatives = ImmutableHashSet.CreateBuilder<XName>();
            var branches = Elements(choice);
            Require(branches.Count is >= 1 and <= 16, "Expected a bounded nonempty choice.");
            foreach (var branch in branches)
            {
                Attributes(branch, "ref");
                foreach (var name in ResolveParticle(branch))
                    Check(alternatives.Add(name), "Ambiguous choice particle.");
            }
            return alternatives.ToImmutable();
        }

        ImmutableHashSet<XName> Expand(XName name)
        {
            if (expanded.TryGetValue(name, out var cached)) return cached;
            Check(groups.TryGetValue(name, out var group), "Unknown choice group.");
            Check(active.Add(name), "Circular model group definition.");
            var choice = Single(group!, "choice");
            Attributes(choice);
            var alternatives = Alternatives(choice);
            active.Remove(name);
            expanded.Add(name, alternatives);
            return alternatives;
        }

        foreach (var name in groups.Keys) Expand(name);

        XmlContent CompileType(XElement complex, string? name)
        {
            token.ThrowIfCancellationRequested();
            Attributes(complex, name is null ? ["mixed"] : ["name", "mixed"]);
            var members = Elements(complex);
            var mixed = ReadMixedContent(complex);
            if (!mixed && members is [var content] && content.Name == Xs + "complexContent")
            {
                Attributes(content);
                var restriction = Single(content, "restriction");
                Attributes(restriction, "base");
                Require(ResolveTypeName(restriction, "base") == Xs + "anyType" && Elements(restriction).Count == 0,
                    "Expected an empty restriction of anyType.");
                var type = new NativeType(name, false, name is null ? "" : ns, baseName: Xs + "anyType",
                    derivationBase: AnyTypeCompilation(schema).Use(), isComplexRestriction: true) { EmptyContent = true };
                return new(type, [], []);
            }

            Require(members.Count >= 1 && members.Skip(1).All(e => e.Name == Xs + "attribute" ||
                e.Name == Xs + "attributeGroup"), "Unexpected content model tail.");
            foreach (var member in members.Skip(1))
                if (member.Name == Xs + "attribute")
                {
                    Attributes(member, "name");
                    Require(Elements(member).Count == 0, "Expected an implicit local attribute.");
                }
            var uses = CompileAttributes(members.Skip(1).ToArray(), ns, Form(schema, "attributeFormDefault", "unqualified"),
                simple[Xs + "decimal"], simple[Xs + "string"], simple[Xs + "boolean"], simple[Xs + "integer"],
                simple, token, allowImplicitTypes: true);
            var model = members[0];
            var particles = ImmutableArray.CreateBuilder<XmlParticle>();
            if (mixed)
            {
                Attributes(model, "minOccurs", "maxOccurs");
                Require(model.Name == Xs + "choice" && Occurs(model, "minOccurs", 1) == 0 &&
                    (string?)model.Attribute("maxOccurs") == "unbounded", "Expected a repeated mixed choice.");
                particles.Add(new(Alternatives(model), 0, int.MaxValue));
            }
            else
            {
                Attributes(model);
                Require(model.Name == Xs + "sequence" && Elements(model).Count is >= 1 and <= 16,
                    "Expected a bounded sequence of references.");
                var consumed = new HashSet<XName>();
                foreach (var item in Elements(model))
                {
                    Attributes(item, "ref", "minOccurs", "maxOccurs");
                    var minimum = Occurs(item, "minOccurs", 1);
                    var maximum = (string?)item.Attribute("maxOccurs") == "unbounded" ? int.MaxValue : Occurs(item, "maxOccurs", 1);
                    Require(minimum is 0 or 1 && maximum is 1 or int.MaxValue, "Unsupported reference occurrence.");
                    var alternatives = ResolveParticle(item);
                    Require(!alternatives.Overlaps(consumed), "Overlapping sequence name sets are outside this profile.");
                    consumed.UnionWith(alternatives);
                    particles.Add(new(alternatives, minimum, maximum));
                }
            }
            return new(MixedComplexType(complex, name, ns), uses, particles.ToImmutable());
        }

        var named = new Dictionary<XName, XmlContent>();
        foreach (var type in schema.Elements(Xs + "complexType"))
        {
            var name = Name(type);
            Check(named.TryAdd(XName.Get(name, ns), CompileType(type, name)), "Duplicate named content type.");
        }
        var plans = ImmutableDictionary.CreateBuilder<XName, NativeDecimalSchema>();
        foreach (var element in declarations)
        {
            Attributes(element, "name", "type");
            XmlContent? content;
            if (element.Attribute("type") is null) content = CompileType(Single(element, "complexType"), null);
            else
            {
                Require(Elements(element).Count == 0, "A named type excludes an inline type.");
                Check(named.TryGetValue(ResolveTypeName(element), out content), "Unresolved named type.");
            }
            var root = new NativeDeclaration(Name(element), content!.Type, 1, 1, ns);
            plans.Add(root.ExpandedName, new NativeDecimalSchema(root, [], [], limits)
            {
                NestedProfile = true, AttributeUses = content.Uses, xmlContent = content
            });
        }
        var first = plans[XName.Get(Name(declarations[0]), ns)];
        first.roots = plans.ToImmutable();
        first.GlobalAttributeDeclarations = globals.Values;
        first.NamedTypes = simple.Values.Concat(named.Values.Select(t => t.Type)).ToImmutableArray();
        first.DecimalType = simple[Xs + "decimal"];
        first.IntegerType = simple[Xs + "integer"];
        first.StringType = simple[Xs + "string"];
        first.BooleanType = simple[Xs + "boolean"];
        first.maxStringCharacters = maxStringCharacters;
        first.CompleteAnyTypeMetadata(schema, true);
        first.PrepareInstanceTypes();
        return first;
    }

    private void AssessXmlParticles(XElement owner, XmlContent content,
        ImmutableArray<NativeElementState>.Builder states, ImmutableArray<NativeElementState>.Builder attributes,
        ImmutableArray<int> path, CancellationToken token, NativePatternBudget budget)
    {
        var children = owner.Elements().ToArray();
        var index = 0;
        foreach (var particle in content.Particles)
        {
            var count = 0;
            while (index < children.Length && count < particle.Maximum && particle.Names.Contains(children[index].Name))
            {
                token.ThrowIfCancellationRequested();
                var child = children[index];
                var plan = roots[child.Name];
                AssessContainer(child, plan.Root, plan, states, attributes, path.Add(index), token, budget,
                    allowDeclarationAbsent: false);
                index++;
                count++;
            }
            Check(count >= particle.Minimum, "Missing or out-of-order required child.");
        }
        Check(index == children.Length, "Unexpected child in XML group content.");
    }
}
