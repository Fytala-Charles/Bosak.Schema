// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Resolves bounded attribute groups by actual component-preserving set union.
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
//                      | Charles Korthout | 0.2   | 02-12-2026     | Resolve and compile groups under their original expanded names                           |
//                      | Charles Korthout | 0.3   | 08-12-2026     | Preserve implicit anySimpleType on local attributes in the grouped choice profile.       |
//                      | Charles Korthout | 0.4   | 12-12-2026     | Use the shared option for implicit local attribute types.                                |
//                      | Charles Korthout | 0.5   | 17-12-2026     | Admit groups of optional unqualified attributes with omitted types.                      |
//                      | Charles Korthout | 0.6   | 20-12-2026     | Preserve implicit types in optional groups with local int attributes.                    |
//                      | Charles Korthout | 0.7   | 26-12-2026     | Preserve implicit types in a restricted optional and required fixed pair.                |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed class NativeAttributeGroups(ImmutableDictionary<XName,XElement> definitions,
 Func<XElement,ImmutableArray<NativeDeclaration>> compile,CancellationToken token)
{
 private readonly Dictionary<XName,ImmutableArray<NativeDeclaration>> resolved=[];
 private readonly HashSet<XName> visiting=[];
 internal static NativeAttributeGroups? For(XElement source)=>source.AncestorsAndSelf()
  .Select(e=>e.Annotation<NativeAttributeGroups>()).FirstOrDefault(c=>c is not null);
 internal ImmutableArray<NativeDeclaration> Resolve(XName name)
 {
  token.ThrowIfCancellationRequested();if(resolved.TryGetValue(name,out var uses))return uses;
  NativeDecimalSchema.Require(definitions.TryGetValue(name,out var definition),"Unresolved closed attribute group.",NativeDecimalUnsupportedReason.Attributes);
  NativeDecimalSchema.Require(visiting.Add(name),"Circular attribute groups require fixed-point support outside this profile.",NativeDecimalUnsupportedReason.DeclarationShape);
  var result=compile(definition!);visiting.Remove(name);resolved.Add(name,result);return result;
 }
}

internal sealed partial class NativeDecimalSchema
{
 private static bool IsAttributeUseMember(XElement element)=>element.Name==Xs+"attribute" || element.Name==Xs+"attributeGroup";
 private static void CompileAttributeGroups(XElement schema,string targetNamespace,string attributeForm,
  NativeType decimalType,NativeType? stringType,NativeType? booleanType,NativeType? integerType,
  Dictionary<XName,NativeType> simple,CancellationToken token)
 {
  var definitions=Elements(schema).Where(e=>e.Name==Xs+"attributeGroup").ToArray();
  Require(definitions.Length<=16,"Attribute group definition capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
  var map=ImmutableDictionary.CreateBuilder<XName,XElement>();
  foreach(var definition in definitions)
  {
   token.ThrowIfCancellationRequested();Attributes(definition,"name");var name=Name(definition,NativeDecimalUnsupportedReason.DeclarationShape);
   Require(name.Length<=256,"Attribute group name capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
   var key=XName.Get(name,DefinitionNamespace(definition,targetNamespace));Check(!map.ContainsKey(key),"Duplicate global attribute group.");map.Add(key,definition);
  }
  var context=new NativeAttributeGroups(map.ToImmutable(),definition=>
  {
   var members = Elements(definition);
   var ns = DefinitionNamespace(definition, targetNamespace);
   var groupedChoice = ns.Length != 0 && members.Count == 2 &&
       members.All(IsOptionalDirectAttribute) &&
       members.Count(attribute => attribute.Attribute("fixed") is not null &&
           Form(attribute, "form", attributeForm) == "qualified") == 1 &&
       members.Count(HasValueConstraint) == 1;
   // Decide for the whole definition before resolving references to its shared declarations.
   var optionalGroup = members.Count > 0 && members.All(attribute =>
       IsOptionalDirectAttribute(attribute) && attribute.Attribute("name") is not null &&
       attribute.Attribute("type") is null && !attribute.HasElements && !HasValueConstraint(attribute) &&
       attribute.Attribute("inheritable") is null && Form(attribute, "form", attributeForm) == "unqualified");
   var integerGroup = ns.Length == 0 && members.Any(a => a.Attribute("type") is null) &&
       members.Any(a => a.Attribute("type") is not null) && members.All(a =>
           IsOptionalDirectAttribute(a) && a.Attribute("name") is not null && !a.HasElements &&
           Form(a, "form", attributeForm) == "unqualified" && a.Attribute("default") is null &&
           (a.Attribute("type") is null ? !HasValueConstraint(a) : ResolveTypeName(a) == Xs + "int"));
   return CompileAttributes(members, ns, attributeForm, decimalType, stringType,
       booleanType, integerType, simple, token, allowImplicitTypes: groupedChoice || optionalGroup || integerGroup ||
           ns.Length != 0 && attributeForm == "unqualified" && IsFixedGroupRestriction(members));
  },token);
  schema.AddAnnotation(context);foreach(var key in map.Keys)context.Resolve(key);
 }
}
