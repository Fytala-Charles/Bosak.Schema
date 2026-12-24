// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Compiles closed global element references with canonical declaration identity.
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
//                      | Charles Korthout | 0.2  | 01-12-2026     | Carry extended scalar sequence maxima on canonical element references                    |
//                      | Charles Korthout | 0.3  | 01-12-2026     | Keep head particles outside the substitution member type slice                           |
//                      | Charles Korthout | 0.4  | 01-12-2026     | Bind closed substitution members to admitted sequence references                         |
//                      | Charles Korthout | 0.5  | 01-12-2026     | Resolve closed substitution members for all admitted reference particles                 |
//                      | Charles Korthout | 0.6  | 01-12-2026     | Apply global declaration block controls to head reference expansion                      |
//                      | Charles Korthout | 0.7  | 01-12-2026     | Resolve schema substitution defaults and explicit declaration overrides                  |
//                      | Charles Korthout | 0.8  | 01-12-2026     | Filter direct restricted substitution members using the head block flags                 |
//                      | Charles Korthout | 0.9  | 02-12-2026     | Follow recorded atomic restriction chains with canonical type identity                   |
//                      | Charles Korthout | 0.10  | 02-12-2026     | Admit schema block defaults and explicit anyType element overrides                        |
//                      | Charles Korthout | 0.11  | 02-12-2026     | Allow recorded list restriction chains for substitution                                 |
//                      | Charles Korthout | 0.12  | 02-12-2026     | Allow recorded union restriction chains for substitution                               |
//                      | Charles Korthout | 0.13  | 02-12-2026     | Admit substitution through unfaceted union membership                                    |
//                      | Charles Korthout | 0.14  | 02-12-2026     | Admit explicit block for list and union element declarations                           |
//                      | Charles Korthout | 0.15  | 02-12-2026     | Share unfaceted union membership with instance-type selection                            |
//                      | Charles Korthout | 0.16  | 04-12-2026     | Keep conditional global declarations in the document-root profile                        |
//                      | Charles Korthout | 0.17  | 05-12-2026     | Keep the integer uniqueness profile confined to document roots                           |
//                      | Charles Korthout | 0.18  | 05-12-2026     | Keep attribute uniqueness in the document-root profile                                   |
//                      | Charles Korthout | 0.19  | 05-12-2026     | Keep admitted identity constraints confined to document roots                            |
//                      | Charles Korthout | 0.20  | 05-12-2026     | Keep shared occurrence budgeting confined to document roots                              |
//                      | Charles Korthout | 0.21  | 08-12-2026     | Admit bounded assessment of the unbounded reference to an optional-ID child.             |
//                      | Charles Korthout | 0.22  | 08-12-2026     | Apply optional local ID defaults with original owner identity.                           |
//                      | Charles Korthout | 0.23  | 09-12-2026     | Recognize bounded paired references to closed string containers.                         |
//                      | Charles Korthout | 0.24  | 09-12-2026     | Admit an unbounded reference to a closed string table.                                   |
//                      | Charles Korthout | 0.25  | 09-12-2026     | Recognize the qualified named string table in the bounded mixed sequence.                |
//                      | Charles Korthout | 0.26  | 09-12-2026     | Admit optional repeated string fields and two attributes in the local identity route.    |
//                      | Charles Korthout | 0.27  | 09-12-2026     | Permit a bounded repeated anyType reference for the typed self-unique only.              |
//                      | Charles Korthout | 0.28  | 09-12-2026     | Permit a bounded repeat of an empty local attribute-key owner.                           |
//                      | Charles Korthout | 0.29  | 09-12-2026     | Admit the bounded anonymous qualified table for standalone unique.                        |
//                      | Charles Korthout | 0.30  | 12-12-2026     | Admit a sole required repetition of the bounded date restriction.                       |
//                      | Charles Korthout | 0.31  | 12-12-2026     | Bind group or particle repetition for the bounded inner owner.                           |
//                      | Charles Korthout | 0.32 | 13-12-2026     | Permit an unbounded required event reference in the qualified temporal graph.            |
//                      | Charles Korthout | 0.33 | 13-12-2026     | Admit the original unbounded global chapter and part references.                         |
//                      | Charles Korthout | 0.34  | 15-12-2026     | Permit finite and unqualified named rows for closed string key tables.                   |
//                      | Charles Korthout | 0.35  | 16-12-2026     | Admit named empty string rows and a same-type member in a paired sequence.              |
//                      | Charles Korthout | 0.36  | 16-12-2026     | Allow repeated string or empty attributed child fields on bounded identity rows.        |
//                      | Charles Korthout | 0.37  | 16-12-2026     | Bound unbounded global string rows with a singleton attributed child.                   |
//                      | Charles Korthout | 0.38  | 18-12-2026     | Share the existing empty owner limit across attribute identity constraints.              |
//                      | Charles Korthout | 0.39  | 18-12-2026     | Share qualified table reference limits between key and unique constraints.               |
//                      | Charles Korthout | 0.40  | 19-12-2026     | Allow qualified rows in bounded anonymous identity tables.                               |
//                      | Charles Korthout | 0.41  | 19-12-2026     | Bound extra string attributes to local identity sequences.                               |
//                      | Charles Korthout | 0.42  | 20-12-2026     | Bound qualified key tables to one required string child and one string attribute.        |
//                      | Charles Korthout | 0.43  | 20-12-2026     | Allow a qualified attribute target only for a paired nested key reference.               |
//                      | Charles Korthout | 0.44  | 20-12-2026     | Bind a required imported string reference within the local table budget.                 |
//                      | Charles Korthout | 0.45  | 20-12-2026     | Admit repeated references to two-value mixed rows within the nested budget.              |
//                      | Charles Korthout | 0.46  | 21-12-2026     | Allow a sole unbounded reference to a nillable implicit anyType declaration.             |
//                      | Charles Korthout | 0.47  | 24-12-2026     | Check inherited anyType members when binding repeated substitution references.          |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml;
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed class NativeElementDeclarations(Func<XName,NativeDecimalSchema> resolve, IReadOnlyDictionary<XName, ImmutableArray<XName>> substitutionMembers)
{
 internal NativeDecimalSchema Resolve(XName name)=>resolve(name);
 internal ImmutableDictionary<XName, NativeDeclaration> ResolveSubstitutionMembers(NativeDeclaration head)
 {
  if ((head.Block & NativeElementBlock.Substitution) != 0 ||
   !substitutionMembers.TryGetValue(head.ExpandedName, out var names))
   return ImmutableDictionary<XName, NativeDeclaration>.Empty;

  var members = ImmutableDictionary.CreateBuilder<XName, NativeDeclaration>();
  foreach (var name in names)
  {
   var member = Resolve(name).Root;
   if ((head.Block & NativeElementBlock.Restriction) == 0 || ReferenceEquals(member.Type, head.Type))
    members.Add(name, member);
  }
  return members.ToImmutable();
 }
 internal static NativeElementDeclarations? For(XElement source)=>source.AncestorsAndSelf()
  .Select(e=>e.Annotation<NativeElementDeclarations>()).FirstOrDefault(c=>c is not null);
}

[Flags]
internal enum NativeElementBlock { None = 0, Extension = 1, Restriction = 2, Substitution = 4 }

internal sealed partial class NativeDecimalSchema
{
 private static NativeElementBlock ReadElementBlock(XElement source, NativeType type)
 {
  if (source.Attribute("block") is not { } attribute)
  {
   var schema = source.Ancestors(Xs + "schema").FirstOrDefault();
   return schema is null ? NativeElementBlock.None : ReadSchemaBlockDefault(schema);
  }

  Require(type.IsAnyType || !type.IsComplex,
   "An explicit block is supported only on simple or anyType element declarations.", NativeDecimalUnsupportedReason.DeclarationShape);
  return ParseElementBlock(attribute);
 }

 private static NativeElementBlock ReadSchemaBlockDefault(XElement schema)
 {
  if (schema.Attribute("blockDefault") is not { } attribute) return NativeElementBlock.None;
  return ParseElementBlock(attribute);
 }

 private static bool IsAdmittedSubstitutionType(NativeType member, NativeType head,
  IReadOnlyDictionary<XName, NativeType> simple)
 {
  if (ReferenceEquals(member, head)) return true;

  var ancestry = new HashSet<NativeType>(ReferenceEqualityComparer.Instance);
  for (NativeType? current = member; current is not null && !current.IsComplex && ancestry.Add(current);)
  {
   if (ReferenceEquals(current, head)) return true;
   current = current.DerivationBase ??
    (current.BaseName is { } baseName ? simple.GetValueOrDefault(baseName) : null);
  }

  return HasUnfacetedUnionMembership(head, ancestry);
 }

 private static bool HasUnfacetedUnionMembership(NativeType head, HashSet<NativeType> ancestry)
 {
  if (!head.IsUnion || head.CompoundFacets?.HasFacets == true) return false;
  var visited = new HashSet<NativeType>(ReferenceEqualityComparer.Instance);
  return head.UnionMembers.Any(MatchesUnionMember);

  bool MatchesUnionMember(NativeType candidate) => visited.Add(candidate) &&
   (ancestry.Contains(candidate) || candidate.IsUnion && candidate.CompoundFacets?.HasFacets != true &&
    candidate.UnionMembers.Any(MatchesUnionMember));
 }

 private static NativeElementBlock ParseElementBlock(XAttribute attribute)
 {
  Require(attribute.Value.Length <= 256, "Element block capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
  var lexical = Collapse(attribute.Value);
  if (lexical == "#all") return NativeElementBlock.Extension | NativeElementBlock.Restriction | NativeElementBlock.Substitution;

  var flags = NativeElementBlock.None;
  foreach (var token in lexical.Split(' ', StringSplitOptions.RemoveEmptyEntries))
  {
   flags |= token switch
   {
    "extension" => NativeElementBlock.Extension,
    "restriction" => NativeElementBlock.Restriction,
    "substitution" => NativeElementBlock.Substitution,
    _ => throw new NativeProfileException(NativeOutcome.Invalid, "Invalid element block token.")
   };
  }
  return flags;
 }

 private static bool IsNillableAnyTypeReference(XElement source, NativeDeclaration global)
 {
  if (!IsUnboundedGlobalReference(source) ||
      global is not { NamespaceUri: "", Type.IsAnyType: true, IsNillable: true, ValueConstraint: null } ||
      source.Parent is not { } sequence || sequence.Name != Xs + "sequence" || Elements(sequence).Count != 1 ||
      sequence.Parent is not { } body || body.Name != Xs + "complexType" || Elements(body).Count != 1 ||
      body.Parent is not { } owner || owner.Name != Xs + "element" || Elements(owner).Count != 1 ||
      owner.Parent is not { } schema || schema.Name != Xs + "schema" || Elements(schema).Count != 2)
   return false;
  return schema.Elements(Xs + "element").Any(item => item != owner && Name(item) == global.Name &&
      item.Attribute("type") is null && Elements(item).Count == 0);
 }

 private static NativeDeclaration? CompileElementReference(XElement source,bool allowComplex,bool allowExtendedSequence = false, bool allowExtendedComplex = false, bool allowPairedComplex = false, bool allowNamedStringTable = false, bool allowLocalStringField = false, bool allowTypedSelfUnique = false, bool allowLocalAttributeIdentity = false, bool allowQualifiedTableIdentity = false,
   (int Minimum, int Maximum)? singletonSequenceBounds = null, bool allowUnboundedInheritedReference = false, bool allowInheritedAnyType = false)
 {
  if(source.Attribute("ref") is null)return null;
  Check(source.Attribute("name") is null && source.Attribute("type") is null && source.Attribute("form") is null,
   "Element reference cannot redefine name, type or form.");
  Attributes(source,"ref","minOccurs","maxOccurs");Require(Elements(source).Count==0,"Element reference children are unsupported.",NativeDecimalUnsupportedReason.DeclarationShape);
  var raw=(string?)source.Attribute("ref") ?? "";Require(raw.Length<=256,"Element reference QName capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
  var text=Collapse(raw);var parts=text.Split(':');Check(parts.Length is 1 or 2 && parts.All(p=>p.Length!=0),"Invalid element reference QName.");
  try{foreach(var part in parts)XmlConvert.VerifyNCName(part);}catch(Exception e) when(e is XmlException or ArgumentException){throw new NativeProfileException(NativeOutcome.Invalid,"Invalid element reference QName.");}
  var ns=parts.Length==1?source.GetDefaultNamespace().NamespaceName:source.GetNamespaceOfPrefix(parts[0])?.NamespaceName;Check(ns is not null,"Unbound element reference prefix.");
  var context=NativeElementDeclarations.For(source);Require(context is not null,"Element reference context unavailable.",NativeDecimalUnsupportedReason.DeclarationShape);
  var name=XName.Get(parts[^1],ns!);
  var plan=context!.Resolve(name);var global=plan.Root;
  Require(plan.globalBooleanAlternative is null,"References to global alternatives are outside the profile.",
   NativeDecimalUnsupportedReason.DeclarationShape);
  Require(!plan.HasRootIdentityConstraint,"References to global identity constraints are outside the profile.",
   NativeDecimalUnsupportedReason.DeclarationShape);
  Require(!plan.sharedSequenceBudget && !plan.boundedInnerSeries,"References to global shared occurrence are outside the profile.",
   NativeDecimalUnsupportedReason.DeclarationShape);
  var members = context.ResolveSubstitutionMembers(global);
  Require(!global.Type.IsComplex || allowComplex,"Complex references are outside flat scalar compositors.",NativeDecimalUnsupportedReason.DeclarationShape);
  Require(!global.Type.IsComplex || plan.AllMinimum is null && plan.ChoiceMinimum is null,"Nested all/choice global containers are outside the profile.",NativeDecimalUnsupportedReason.DeclarationShape);
  Require(singletonSequenceBounds is null || allowExtendedComplex && members.IsEmpty && plan.boundedInnerOwner,
   "Repeated singleton reference group requires the admitted inner owner.",NativeDecimalUnsupportedReason.DeclarationShape);
  var min=singletonSequenceBounds?.Minimum ?? Occurs(source,"minOccurs",1);
  var max=singletonSequenceBounds?.Maximum ?? SequenceMaximum(source,allowExtendedSequence);
  var pairedRow = allowPairedComplex && AdmitsPairedComplexReference(plan);
  var pairedMember = pairedRow && members.Count == 1 && global.Type.Name is not null &&
   ReferenceEquals(members.Values.Single().Type, global.Type);
  if (allowInheritedAnyType)
  {
   Require(global.Type.IsAnyType && members.Values.All(m => ReferenceEquals(m.Type, global.Type)),
       "Expected inherited anyType members.", NativeDecimalUnsupportedReason.ValueType);
  }
  var admitsExtendedComplexReference = max == int.MaxValue && (members.IsEmpty || pairedMember) &&
   (allowExtendedComplex && (AdmitsUnboundedOptionalIdReference(plan) || AdmitsUnboundedStringTable(plan) ||
       AdmitsNestedAttributeRow(plan) || AdmitsMixedKeyRow(plan) ||
       min == 1 && (plan.inlineDateRestriction || plan.boundedInnerOwner ||
           members.IsEmpty && IsNillableAnyTypeReference(source, global))) ||
    allowUnboundedInheritedReference && min == 1 &&
       (!plan.chapterAlternatives.IsEmpty || plan.chapterReferenceOwner ||
        plan.temporalReferenceOwner && plan.Children is [var temporalLeaf] && IsTemporalUnionReference(temporalLeaf) &&
        !context.Resolve(temporalLeaf.ExpandedName).temporalAlternatives.IsEmpty) ||
    pairedRow ||
    allowPairedComplex && source.Parent?.Parent is { } pair && IsQualifiedNestedPair(pair) &&
       AdmitsQualifiedAttributeOwner(plan, ns!) ||
    allowPairedComplex && source.Parent?.Parent is { } complex && IsAttributeReferencePair(complex) &&
       (HasTwoOptionalStrings(plan) || IsFixedStringOwner(plan)) ||
    allowNamedStringTable && AdmitsUnboundedStringTable(plan, named: true, keyTable: true) ||
    allowQualifiedTableIdentity && AdmitsQualifiedTableIdentity(plan) ||
    allowLocalStringField && AdmitsUnboundedStringTable(plan, localField: true) ||
    allowTypedSelfUnique && global is { Type.IsAnyType: true, IsNillable: false, ValueConstraint: null } ||
    allowLocalAttributeIdentity && (AdmitsLocalAttributeIdentityOwner(plan) || HasTwoOptionalStrings(plan)));
  Require(min is 0 or 1 && max>=1 && min<=max &&
   (max<=ScalarSequenceOccurrenceLimit || allowExtendedSequence && (!global.Type.IsComplex || admitsExtendedComplexReference || allowInheritedAnyType && max == int.MaxValue)),
   "Element reference occurrence outside the sequence profile.",NativeDecimalUnsupportedReason.DeclarationShape);
  return new NativeDeclaration(global.Name,global.Type,min,max,global.NamespaceUri,referencedDeclaration:global)
   {Container=global.Type.IsComplex?plan:null, SubstitutionMembers=members};
 }

 private static bool AdmitsQualifiedTableIdentity(NativeDecimalSchema plan) =>
  AdmitsUnboundedStringTable(plan, named: true) || AdmitsUnboundedStringTable(plan, qualifiedAnonymous: true) ||
  AdmitsQualifiedRowKey(plan);

 private static bool AdmitsQualifiedRowKey(NativeDecimalSchema plan) =>
  plan.Children is [{ MaxOccurs: 1 }] && AdmitsUnboundedStringTable(plan, named: true, keyTable: true, rowKey: true);

 private static bool AdmitsUnboundedStringTable(NativeDecimalSchema plan, bool named = false, bool localField = false,
     bool qualifiedAnonymous = false, bool keyTable = false, bool rowKey = false) =>
  plan.Root is { IsNillable: false, ValueConstraint: null, Type: { IsComplex: true,
      MixedContent: false, ContentType: null, IsComplexRestriction: false } } &&
  (named ? plan.Root.Type.Name is not null && (keyTable || plan.Root.NamespaceUri.Length > 0) :
      plan.Root.Type.Name is null && (qualifiedAnonymous ? plan.Root.NamespaceUri.Length != 0 : plan.Root.NamespaceUri.Length == 0)) &&
  plan.Children is [{ MinOccurs: 0 or 1, IsNillable: false,
      ValueConstraint: null, Container: null, Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } child] &&
  (localField && plan.Root.NamespaceUri.Length == 0 && plan.AttributeUses.Length == 1 &&
      child.NamespaceUri.Length != 0 && child.MinOccurs == 1 && child.MaxOccurs == 1 &&
      !ReferenceEquals(child, child.CanonicalDeclaration) ||
   (child.MaxOccurs == int.MaxValue || keyTable && child.MaxOccurs is >= 1 and <= ScalarSequenceOccurrenceLimit) &&
  (localField || child.MinOccurs == 1) && (child.NamespaceUri == plan.Root.NamespaceUri ||
      qualifiedAnonymous && child.NamespaceUri.Length == 0) && ReferenceEquals(child, child.CanonicalDeclaration)) &&
  child.SubstitutionMembers.IsEmpty && child.LocalTypeAlternatives.IsEmpty &&
  (plan.AttributeUses.Length == 1 || localField && plan.AttributeUses.Length == 2) &&
  plan.AttributeUses.All(attribute => (attribute.NamespaceUri.Length == 0 || rowKey && attribute.NamespaceUri == plan.Root.NamespaceUri) &&
      attribute is { MinOccurs: 0, ValueConstraint: null,
      Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } &&
      ReferenceEquals(attribute, attribute.CanonicalDeclaration)) &&
  plan.ChoiceMinimum is null && plan.AllMinimum is null && plan.AttributeWildcard is null &&
  plan.OptionalElementWildcard is null && plan.Interleave is null && plan.StrictSuffix is null &&
  plan.structuralAssertions.IsEmpty && !plan.assertEvenIntegerChild &&
  plan.inheritedScalarAlternative is null && plan.inheritedComplexAlternative is null && plan.inheritedIntegerAlternatives is null;

 private static bool AdmitsPairedComplexReference(NativeDecimalSchema plan) =>
  (plan.Root.Type.Name is null || plan.Root.NamespaceUri.Length == 0 && plan.Root.Type.EmptyContent &&
   plan.Children.IsEmpty && plan.Root.LocalTypeAlternatives.IsEmpty && plan.globalBooleanAlternative is null) &&
  plan.Root is { IsNillable: false, ValueConstraint: null, Type: { IsComplex: true,
      MixedContent: false, ContentType: null, IsComplexRestriction: false } } &&
  plan.AttributeWildcard is null && plan.Interleave is null && plan.StrictSuffix is null &&
  plan.OptionalElementWildcard is null &&
  plan.structuralAssertions.IsEmpty && !plan.assertEvenIntegerChild &&
  plan.AttributeUses.Length is 1 or 2 && plan.AttributeUses.All(attribute =>
   attribute is { MinOccurs: 0, NamespaceUri: "", ValueConstraint: null,
      Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } &&
   ReferenceEquals(attribute, attribute.CanonicalDeclaration)) &&
  (plan.Root.Type.EmptyContent && plan.Children.IsEmpty && plan.AttributeUses.Length == 1 ||
   plan.Children is [{ MinOccurs: 1, IsNillable: false, ValueConstraint: null } child] &&
   ReferenceEquals(child, child.CanonicalDeclaration) && child.SubstitutionMembers.IsEmpty &&
   (child is { Container: null, Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } ||
    child.Container is { } empty && AdmitsLocalAttributeIdentityOwner(empty)));

 private static bool AdmitsUnboundedOptionalIdReference(NativeDecimalSchema plan) =>
  plan.Root is { IsNillable: false, ValueConstraint: null, Type: { Name: null, IsComplexRestriction: false,
      ContentType: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } } &&
  plan.Children.IsEmpty && plan.AttributeWildcard is null &&
  plan.AttributeUses is [{ MinOccurs: 0, NamespaceUri: "" } attribute] &&
  IsBuiltInId(attribute.Type) && attribute.ValueConstraint is null or { IsFixed: false } &&
  ReferenceEquals(attribute, attribute.CanonicalDeclaration);
}
