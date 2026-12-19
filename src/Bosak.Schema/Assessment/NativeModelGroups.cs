// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Resolves sequence, choice and all groups without duplicating source declarations.
// SPECIAL NOTES        : Private compilation context; no ambient state or public authority factories.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 25-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 18-12-2026     | Preserve original required local declarations across nested sequences.                  |
//                      | Charles Korthout | 0.3   | 19-12-2026     | Bind a required named all group to its original anonymous root type.                     |
//                      | Charles Korthout | 0.4   | 19-12-2026     | Bind repeated choice bounds separately from required local group members.                |
//                      | Charles Korthout | 0.5   | 19-12-2026     | Bind one level of required choices to their original typed local declarations.           |
//                      | Charles Korthout | 0.6   | 19-12-2026     | Bind flat typed choices to local and imported owners by expanded name.                   |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
private sealed record BoundGroup(XElement Owner, XElement Particle, int Minimum, int Maximum,
    List<XElement>? TypedAlternatives = null);

private sealed class NativeModelGroups(ImmutableDictionary<XName,XElement> definitions,CancellationToken token)
{
 private readonly Dictionary<XName,ImmutableArray<XElement>> resolved=[];
 private readonly HashSet<XName> visiting=[];
 internal IEnumerable<XName> Names=>definitions.Keys;
 internal BoundGroup? Bound { get; init; }
 internal BoundGroup? LibraryOwner { get; init; }
 internal BoundGroup? BindingFor(XElement owner) =>
     Bound?.Owner == owner ? Bound : LibraryOwner?.Owner == owner ? LibraryOwner : null;
 internal ImmutableArray<XElement> Resolve(XName name)
 {
  token.ThrowIfCancellationRequested();if(resolved.TryGetValue(name,out var particles))return particles;
  NativeDecimalSchema.Require(definitions.TryGetValue(name,out var definition),"Unresolved closed model group.",NativeDecimalUnsupportedReason.DeclarationShape);
  NativeDecimalSchema.Check(visiting.Add(name),"Circular model groups are invalid.");
  var sequence=NativeDecimalSchema.Elements(definition!);NativeDecimalSchema.Require(sequence.Count==1 && sequence[0].Name==NativeDecimalSchema.Xs+"sequence","Only nonempty sequence model groups are admitted.",NativeDecimalUnsupportedReason.DeclarationShape);
  var result=Expand(sequence[0]);visiting.Remove(name);resolved.Add(name,result);return result;
 }
 private ImmutableArray<XElement> ExpandRequiredSequences(XElement source)
 {
     var result = ImmutableArray.CreateBuilder<XElement>();
     var names = new HashSet<string>(StringComparer.Ordinal);
     Visit(source, 1);
     return result.ToImmutable();

     void Visit(XElement sequence, int depth)
     {
         token.ThrowIfCancellationRequested();
         Require(depth <= 3, "Nested sequence depth exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
         Attributes(sequence);
         var members = Elements(sequence);
         Require(members.Count is >= 1 and <= 16, "Sequence group source ceiling exceeded.",
             NativeDecimalUnsupportedReason.RepresentationCapacity);
         foreach (var member in members)
         {
             token.ThrowIfCancellationRequested();
             if (member.Name == Xs + "sequence")
             {
                 Visit(member, depth + 1);
                 continue;
             }

             Require(member.Name == Xs + "element" && member.Attribute("name") is not null &&
                 Elements(member).Count == 0, "Nested sequences require local terminal declarations.",
                 NativeDecimalUnsupportedReason.DeclarationShape);
             Attributes(member, "name");
             Require(names.Add(Name(member)), "Nested sequence names must be distinct.",
                 NativeDecimalUnsupportedReason.DeclarationShape);
             Require(result.Count < ScalarSequenceOccurrenceLimit, "Expanded sequence particle ceiling exceeded.",
                 NativeDecimalUnsupportedReason.RepresentationCapacity);
             // Each group occurs exactly once. Keep the original declaration and its namespace context.
             result.Add(member);
         }
     }
 }

 internal ImmutableArray<XElement> Expand(XElement source)
 {
  token.ThrowIfCancellationRequested();
  if(source.Name==NativeDecimalSchema.Xs+"group")
  {
   NativeDecimalSchema.Check(source.Attribute("name") is null && source.Attribute("ref") is not null,"Group use requires only a reference.");
   NativeDecimalSchema.Attributes(source,"ref","minOccurs","maxOccurs");NativeDecimalSchema.Require(NativeDecimalSchema.Elements(source).Count==0,"Group reference children are unsupported.",NativeDecimalUnsupportedReason.DeclarationShape);
   NativeDecimalSchema.Require(NativeDecimalSchema.Occurs(source,"minOccurs",1)==1 && NativeDecimalSchema.Occurs(source,"maxOccurs",1)==1,"Group occurrence must be exactly one.",NativeDecimalUnsupportedReason.DeclarationShape);
   return Resolve(NativeDecimalSchema.AttributeReferenceName(source));
  }
  NativeDecimalSchema.Require(source.Name==NativeDecimalSchema.Xs+"sequence","Only sequence group expansion is admitted.",NativeDecimalUnsupportedReason.DeclarationShape);
  if (source.Element(Xs + "sequence") is not null &&
      source.Parent is { } complex && complex.Name == Xs + "complexType" &&
      complex.Attribute("name") is { } typeName && Elements(complex).Count == 1 &&
      complex.Parent is { } schema && schema.Name == Xs + "schema" &&
      schema.Attribute("targetNamespace") is null && schema.Elements().Count() == 2 &&
      schema.Element(Xs + "element") is { } owner && !owner.HasElements &&
      owner.Attribute("type") is not null && ResolveTypeName(owner) == XName.Get(Collapse(typeName.Value)))
  {
      Attributes(schema);
      Attributes(complex, "name");
      Attributes(owner, "name", "type");
      return ExpandRequiredSequences(source);
  }
  NativeDecimalSchema.Attributes(source);var members=NativeDecimalSchema.Elements(source);NativeDecimalSchema.Require(members.Count is >=1 and <=16,"Sequence group source ceiling exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
  var result=ImmutableArray.CreateBuilder<XElement>();foreach(var member in members)
  {
   token.ThrowIfCancellationRequested();if(member.Name==NativeDecimalSchema.Xs+"group")result.AddRange(Expand(member));else{NativeDecimalSchema.Require(member.Name==NativeDecimalSchema.Xs+"element","Only element and group sequence members are admitted.",NativeDecimalUnsupportedReason.DeclarationShape);result.Add(member);}
   NativeDecimalSchema.Require(result.Count<=16,"Expanded sequence particle ceiling exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
  }
  return result.ToImmutable();
 }
}

 private static List<XElement> ReadTypedChoices(List<XElement> choices, CancellationToken token)
 {
     var alternatives = new List<XElement>();
     foreach (var choice in choices)
     {
         token.ThrowIfCancellationRequested();
         Attributes(choice, "minOccurs", "maxOccurs");
         var leaves = Elements(choice);
         Require(leaves.Count > 0 && Occurs(choice, "minOccurs", 1) == 1 && Occurs(choice, "maxOccurs", 1) == 1,
             "Inner choices must be nonempty and occur once.", NativeDecimalUnsupportedReason.DeclarationShape);
         Require(leaves.Count <= ScalarSequenceOccurrenceLimit - alternatives.Count,
             "Nested choice alternative capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
         foreach (var leaf in leaves)
         {
             token.ThrowIfCancellationRequested();
             Attributes(leaf, "name", "type", "minOccurs", "maxOccurs");
             Require(leaf.Name == Xs + "element" && leaf.Attribute("name") is not null &&
                 leaf.Attribute("type") is not null && Elements(leaf).Count == 0 &&
                 Occurs(leaf, "minOccurs", 1) == 1 && Occurs(leaf, "maxOccurs", 1) == 1,
                 "Nested choices require single typed local elements.", NativeDecimalUnsupportedReason.DeclarationShape);
             var type = ResolveTypeName(leaf);
             Require(type.Namespace == Xs && type.LocalName is "date" or "boolean" or "int" or "string",
                 "Nested choice scalar type is outside the profile.", NativeDecimalUnsupportedReason.ValueType);
             alternatives.Add(leaf);
         }
     }
     return alternatives;
 }

 private static BoundGroup BindLocalGroup(XElement schema, string targetNamespace,
     XElement group, XElement particle, CancellationToken token)
 {
     var choice = particle.Name == Xs + "choice";
     var members = Elements(particle);
     var nested = choice && members.Count == 2 && members.All(m => m.Name == Xs + "choice");
     var elements = Elements(schema).Where(e => e.Name == Xs + "element").ToArray();
     Require(targetNamespace.Length != 0 && schema.Attribute("defaultAttributes") is null &&
         Form(schema, "elementFormDefault", "unqualified") == (nested ? "unqualified" : "qualified") &&
         elements.Length is 1 or 2 && (!choice || elements.Length == 1) && Elements(schema).Count == elements.Length + 1,
         "Named group requires the supported local element form and a standalone owner.", NativeDecimalUnsupportedReason.DeclarationShape);
     Attributes(particle);
     Require(members.Count is >= 1 and <= 16, "Named group member capacity exceeded.",
         NativeDecimalUnsupportedReason.RepresentationCapacity);
     Require(!choice || members.Count == 2, "Named choice requires two alternatives.",
         NativeDecimalUnsupportedReason.DeclarationShape);
     var typedAlternatives = nested ? ReadTypedChoices(members, token) : null;
     if (!nested)
     {
         foreach (var member in members)
         {
             token.ThrowIfCancellationRequested();
             Attributes(member, "name", "minOccurs", "maxOccurs");
             Require(member.Name == Xs + "element" && member.Attribute("name") is not null &&
                 Elements(member).Count == 0 && Occurs(member, "minOccurs", 1) == 1 && Occurs(member, "maxOccurs", 1) == 1,
                 "Named group members must be required local elements with implicit types.", NativeDecimalUnsupportedReason.DeclarationShape);
         }
     }

     BoundGroup? binding = null;
     foreach (var element in elements)
     {
         Attributes(element, "name");
         var content = Elements(element);
         if (content.Count == 0) continue;
         Require(binding is null && content.Count == 1 && content[0].Name == Xs + "complexType",
             "Named group requires a single anonymous owner.", NativeDecimalUnsupportedReason.DeclarationShape);
         var owner = content[0];
         Attributes(owner);
         var particles = Elements(owner);
         Require(particles.Count == 1 && particles[0].Name == Xs + "group",
             "Expected a single group reference.", NativeDecimalUnsupportedReason.DeclarationShape);
         var use = particles[0];
         Attributes(use, "ref", "minOccurs", "maxOccurs");
         var minimum = Occurs(use, "minOccurs", 1);
         var maximum = Occurs(use, "maxOccurs", 1);
         Require(use.Attribute("ref") is not null && Elements(use).Count == 0 &&
             (choice && !nested ? minimum >= 1 && minimum <= maximum && maximum is >= 2 and <= ScalarSequenceOccurrenceLimit
                     : minimum == 1 && maximum == 1) &&
             AttributeReferenceName(use) == XName.Get(Name(group), targetNamespace),
             "Expected a bounded reference to the named group.", NativeDecimalUnsupportedReason.DeclarationShape);
         binding = new(owner, particle, minimum, maximum, typedAlternatives);
     }
     Require(binding is not null, "Unused named group.", NativeDecimalUnsupportedReason.DeclarationShape);
     return binding!;
 }

 private static NativeModelGroups BindTypedGroup(XElement schema, string targetNamespace,
     XElement group, XElement choice, CancellationToken token)
 {
     var groupNamespace = DefinitionNamespace(group, targetNamespace);
     Require(targetNamespace.Length != 0 && schema.Attribute("defaultAttributes") is null,
         "Typed group requires a target namespace without defaults.", NativeDecimalUnsupportedReason.DeclarationShape);
     var groupName = XName.Get(Name(group), groupNamespace);
     var leaves = ReadTypedChoices([choice], token);
     var declarations = Elements(schema).Where(member => member != group).ToArray();

     BoundGroup BindOwner(string ns)
     {
         var members = declarations.Where(member => DefinitionNamespace(member, targetNamespace) == ns).ToArray();
         var roots = members.Where(member => member.Name == Xs + "element").ToArray();
         Require(roots.Length == 1, "Expected a single typed group root per namespace.",
             NativeDecimalUnsupportedReason.DeclarationShape);
         var root = roots[0];
         XElement owner;
         if (root.Attribute("type") is not null)
         {
             Attributes(root, "name", "type");
             var types = members.Where(member => member.Name == Xs + "complexType").ToArray();
             Require(members.Length == 2 && types.Length == 1 && Elements(root).Count == 0 &&
                 ResolveTypeName(root) == XName.Get(Name(types[0]), ns),
                 "Expected a local named group owner.", NativeDecimalUnsupportedReason.DeclarationShape);
             owner = types[0];
             Attributes(owner, "name");
         }
         else
         {
             Require(members.Length == 1 && ns == targetNamespace, "Expected a single anonymous entry owner.",
                 NativeDecimalUnsupportedReason.DeclarationShape);
             Attributes(root, "name");
             owner = Single(root, "complexType");
             Attributes(owner);
         }
         var use = Single(owner, "group");
         Attributes(use, "ref", "minOccurs", "maxOccurs");
         Require(Elements(use).Count == 0 && use.Attribute("ref") is not null &&
             AttributeReferenceName(use) == groupName && Occurs(use, "minOccurs", 1) == 1 &&
             Occurs(use, "maxOccurs", 1) == 1, "Expected one reference to the typed choice group.",
             NativeDecimalUnsupportedReason.DeclarationShape);
         return new BoundGroup(owner, choice, 1, 1, leaves);
     }

     var entry = BindOwner(targetNamespace);
     var library = groupNamespace != targetNamespace &&
         declarations.Any(member => DefinitionNamespace(member, targetNamespace) == groupNamespace)
         ? BindOwner(groupNamespace) : null;
     Require(declarations.Select(member => DefinitionNamespace(member, targetNamespace))
         .All(ns => ns == targetNamespace || ns == groupNamespace), "Unexpected typed group dependency.",
         NativeDecimalUnsupportedReason.DeclarationShape);
     return new NativeModelGroups(ImmutableDictionary<XName, XElement>.Empty, token)
         { Bound = entry, LibraryOwner = library };
 }

 private static NativeModelGroups CompileModelGroups(XElement schema,string targetNamespace,CancellationToken token)
 {
  var definitions=Elements(schema).Where(e=>e.Name==Xs+"group").ToArray();Require(definitions.Length<=16,"Model group definition capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
  var map=ImmutableDictionary.CreateBuilder<XName,XElement>();foreach(var definition in definitions)
  {
   token.ThrowIfCancellationRequested();Attributes(definition,"name");var name=Name(definition);Require(name.Length<=256,"Model group name capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);var key=XName.Get(name,DefinitionNamespace(definition,targetNamespace));Check(!map.ContainsKey(key),"Duplicate model group definition.");map.Add(key,definition);
  }
  if (definitions is [var group] && Elements(group) is [var particle] &&
      (particle.Name == Xs + "all" || particle.Name == Xs + "choice"))
  {
      if (particle.Name == Xs + "choice" && Elements(particle) is [var first, var second] &&
          first.Attribute("type") is not null && second.Attribute("type") is not null)
      {
          Attributes(particle);
          return BindTypedGroup(schema, targetNamespace, group, particle, token);
      }
      var binding = BindLocalGroup(schema, targetNamespace, group, particle, token);
      // Preserve the compositor and original declarations instead of expanding a sequence.
      return new NativeModelGroups(ImmutableDictionary<XName, XElement>.Empty, token)
          { Bound = binding };
  }
  var context=new NativeModelGroups(map.ToImmutable(),token);foreach(var name in context.Names)context.Resolve(name);return context;
 }
}
