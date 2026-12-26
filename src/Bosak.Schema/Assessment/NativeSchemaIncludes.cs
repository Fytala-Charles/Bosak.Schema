// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Assembles bounded same-namespace includes from an explicit closed text catalog.
// SPECIAL NOTES        : Private compilation context; no ambient state or public authority factories.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
//                      | Charles Korthout | 0.37  | 08-12-2026     | Admit an inline optional self-reference through direct override.                        |
//                      | Charles Korthout | 0.38  | 08-12-2026     | Replace a bounded group of NOTATION and choice declarations together.                   |
//                      | Charles Korthout | 0.39  | 08-12-2026     | Retain the original interleave base during a bounded direct redefine.                    |
//                      | Charles Korthout | 0.40  | 08-12-2026     | Bind one attribute-group redefine self-reference to the original uses.                 |
//                      | Charles Korthout | 0.41  | 08-12-2026     | Bind an integer enumeration redefine to its anonymous original restriction.             |
//                      | Charles Korthout | 0.42  | 08-12-2026     | Bind two successive integer enumeration redefinitions in source order.                  |
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 25-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 25-11-2026     | Preserve imported named simple-type namespaces in private assembly metadata |
//                      | Charles Korthout | 0.3 | 26-11-2026     | Prepare opaque annotations before closed schema assembly |
//                      | Charles Korthout | 0.4   | 28-11-2026     | Adopt bounded pre-composition version conditions                                              |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.5   | 29-11-2026     | Adopt bounded chameleon source contexts.                                                 |
//                      | Charles Korthout | 0.6   | 29-11-2026     | Carry original chameleon source coordinates.                                             |
//                      | Charles Korthout | 0.7  | 01-12-2026     | Require compatible effective schema block defaults across includes                       |
//                      | Charles Korthout | 0.8   | 02-12-2026     | Project names of imported empty complex types                                           |
//                      | Charles Korthout | 0.9   | 02-12-2026     | Preserve original namespace and form on imported attribute groups                        |
//                      | Charles Korthout | 0.10  | 02-12-2026     | Admit an entry schema default referencing a directly imported group                      |
//                      | Charles Korthout | 0.11  | 03-12-2026     | Compose bounded chameleon elements under the entry schema namespace                      |
//                      | Charles Korthout | 0.12  | 03-12-2026     | Compose chameleon simple-content extensions and attribute groups                         |
//                      | Charles Korthout | 0.13  | 03-12-2026     | Retain original chameleon global attribute coordinates                                  |
//                      | Charles Korthout | 0.14  | 03-12-2026     | Allow unused location-free imports in a bounded single-document catalog                 |
//                      | Charles Korthout | 0.15  | 03-12-2026     | Compose empty redefine directives through the closed catalog                            |
//                      | Charles Korthout | 0.16  | 03-12-2026     | Omit unresolved includes in native closed catalogs                                     |
//                      | Charles Korthout | 0.17  | 03-12-2026     | Omit unresolved relative imports in native closed catalogs                             |
//                      | Charles Korthout | 0.18  | 04-12-2026     | Verify castability target names before combining catalog sources                          |
//                      | Charles Korthout | 0.19  | 04-12-2026     | Check original cast target bindings for complex simple content                           |
//                      | Charles Korthout | 0.20  | 04-12-2026     | Verify Boolean cast prefix against the original catalog source                           |
//                      | Charles Korthout | 0.21  | 05-12-2026     | Validate the unique selector prefix in its original catalog scope                        |
//                      | Charles Korthout | 0.22  | 05-12-2026     | Validate the source QName for selectors on attribute tuples                              |
//                      | Charles Korthout | 0.23  | 05-12-2026     | Validate selector and key field QNames against the original catalog source               |
//                      | Charles Korthout | 0.24  | 05-12-2026     | Validate source prefixes on child fields and defer local attribute binding               |
//                      | Charles Korthout | 0.25  | 05-12-2026     | Validate original QName bindings for both root keys when assembling catalogs             |
//                      | Charles Korthout | 0.26  | 05-12-2026     | Resolve root key reference QNames before assembly.                                       |
//                      | Charles Korthout | 0.27  | 06-12-2026     | Preserve original namespace bindings for the outer key.                                  |
//                      | Charles Korthout | 0.28  | 06-12-2026     | Verify original namespace bindings for nested reference QNames.                          |
//                      | Charles Korthout | 0.29  | 06-12-2026     | Preserve original namespace scope in NOTATION enumeration literals.                      |
//                      | Charles Korthout | 0.30  | 06-12-2026     | Preserve source bindings for derived NOTATION enumerations.                              |
//                      | Charles Korthout | 0.31  | 06-12-2026     | Check the default alternative QName in the original source scope.                        |
//                      | Charles Korthout | 0.32  | 08-12-2026     | Project bounded open content in its source before catalog flattening.                     |
//                      | Charles Korthout | 0.33  | 08-12-2026     | Replace one named complex type before applying the target default.                      |
//                      | Charles Korthout | 0.34  | 08-12-2026     | Admit direct overrides of bare three-integer sequences.                                |
//                      | Charles Korthout | 0.35  | 08-12-2026     | Admit direct overrides of integer upper-bound restrictions.                             |
//                      | Charles Korthout | 0.36  | 08-12-2026     | Admit a direct global element override using a same-namespace type.                      |
//                      | Charles Korthout | 0.43  | 09-12-2026     | Bind a prohibited-attribute redefine to its private original type.                       |
//                      | Charles Korthout | 0.44  | 09-12-2026     | Preserve original XPath namespace context for the root string identity pair.              |
//                      | Charles Korthout | 0.45  | 09-12-2026     | Validate both original field paths in the bounded root string tuple.                     |
//                      | Charles Korthout | 0.46  | 09-12-2026     | Validate original self and descendant field paths before catalog flattening.             |
//                      | Charles Korthout | 0.47  | 09-12-2026     | Resolve the bounded standalone identity paths using local XPath defaults.                |
//                      | Charles Korthout | 0.48  | 09-12-2026     | Resolve the original local selector for explicit string self-keys.                       |
//                      | Charles Korthout | 0.49  | 09-12-2026     | Preserve the local selector and self field for the typed unique route.                   |
//                      | Charles Korthout | 0.50  | 09-12-2026     | Preserve the local selector and unqualified field for the attribute-key route.           |
//                      | Charles Korthout | 0.51  | 09-12-2026     | Recognize the experimental qualified unique during catalog validation.                    |
//                      | Charles Korthout | 0.52  | 09-12-2026     | Validate standalone table tuple paths during catalog assembly.                            |
//                      | Charles Korthout | 0.53  | 09-12-2026     | Validate schema-default key paths against the catalog target namespace.                   |
//                      | Charles Korthout | 0.54  | 09-12-2026     | Validate the bounded scalar choice union and self field.                                  |
//                      | Charles Korthout | 0.55  | 09-12-2026     | Validate the locally bound complex integer unique field.                                  |
//                      | Charles Korthout | 0.56  | 09-12-2026     | Accept optional include ID metadata without changing declaration binding.                 |
//                      | Charles Korthout | 0.57  | 09-12-2026     | Bind a direct string minLength redefine to its original anonymous base.                   |
//                      | Charles Korthout | 0.58  | 09-12-2026     | Carry projected named anyType sequence origins through catalog assembly.                  |
//                      | Charles Korthout | 0.59  | 09-12-2026     | Project recursive chameleon references while retaining declaration origins.               |
//                      | Charles Korthout | 0.60  | 09-12-2026     | Project the scoped chameleon assertion owner and retain its origin.                       |
//                      | Charles Korthout | 0.61  | 09-12-2026     | Project one bounded foreign global for strict wildcard restriction.                     |
//                      | Charles Korthout | 0.62  | 09-12-2026     | Project one bare no-namespace global for the wildcard sequence tail.                     |
//                      | Charles Korthout | 0.63  | 09-12-2026     | Preserve projected components in a bounded reciprocal import.                            |
//                      | Charles Korthout | 0.64   | 10-12-2026     | Validate bounded selector unions in the original catalog namespace context. |
//                      | Charles Korthout | 0.65   | 12-12-2026     | Route validated source-default open content before catalog flattening.                    |
//                      | Charles Korthout | 0.66  | 15-12-2026     | Keep local default attribute groups in standalone catalog entries.                       |
//                      | Charles Korthout | 0.67  | 15-12-2026     | Preserve built-in date replacements across direct, projected and empty return overrides. |
//                      | Charles Korthout | 0.68  | 15-12-2026     | Check date constructor bindings before combining catalog namespaces.                     |
//                      | Charles Korthout | 0.69  | 15-12-2026     | Resolve scalar reference names before catalog projection and isolate duration keys.      |
//                      | Charles Korthout | 0.70  | 15-12-2026     | Keep XML wildcard defaults in entry scope across direct override and redefine.           |
//                      | Charles Korthout | 0.71  | 15-12-2026     | Keep repeated identity bindings local to standalone catalog entries.                     |
//                      | Charles Korthout | 0.72  | 15-12-2026     | Admit scalar sequence replacements with one closed foreign declaration library.          |
//                      | Charles Korthout | 0.73  | 15-12-2026     | Validate direct ID group overrides against a matching empty original group.              |
//                      | Charles Korthout | 0.74  | 15-12-2026     | Compose a shared XML declaration library with a direct group replacement.                |
//                      | Charles Korthout | 0.75  | 15-12-2026     | Admit a single asserted date restriction replacing one matching simple type.             |
//                      | Charles Korthout | 0.76  | 15-12-2026     | Replace a matching global attribute with a date declaration.                             |
//                      | Charles Korthout | 0.77  | 15-12-2026     | Match a recursive model group replacement and omit the unreferenced sibling.             |
//                      | Charles Korthout | 0.78  | 15-12-2026     | Check self and wildcard fields in the owning catalog context.                            |
//                      | Charles Korthout | 0.79  | 15-12-2026     | Validate wildcard field prefixes before catalog assembly.                                |
//                      | Charles Korthout | 0.80  | 15-12-2026     | Retain the optional string particle of a directly redefined complex type.               |
//                      | Charles Korthout | 0.81  | 16-12-2026     | Validate unqualified selector and attribute paths on simple-content row keys.           |
//                      | Charles Korthout | 0.82  | 16-12-2026     | Recognize the two-step local selector during catalog assembly.                          |
//                      | Charles Korthout | 0.83  | 18-12-2026     | Check simple content metadata only in the original single catalog source.                |
//                      | Charles Korthout | 0.84  | 18-12-2026     | Route local string uniqueness through the catalog identity path.                         |
//                      | Charles Korthout | 0.85  | 18-12-2026     | Recognize local attribute uniqueness during catalog assembly.                            |
//                      | Charles Korthout | 0.86  | 18-12-2026     | Check wildcard key paths during qualified table catalog assembly.                        |
//                      | Charles Korthout | 0.87  | 19-12-2026     | Project the original fixed integer group for a self-only redefine.                       |
//                      | Charles Korthout | 0.88  | 19-12-2026     | Admit a single typed choice library through a direct closed import.                      |
//                      | Charles Korthout | 0.89  | 19-12-2026     | Recognize scalar self fields in standalone identity pairs.                              |
//                      | Charles Korthout | 0.90  | 20-12-2026     | Resolve direct integer attribute imports for wildcard owners.                           |
//                      | Charles Korthout | 0.91  | 20-12-2026     | Admit direct attribute imports for local wildcard children.                              |
//                      | Charles Korthout | 0.92  | 20-12-2026     | Bind supplied bare element libraries for strict local and foreign wildcard lists.        |
//                      | Charles Korthout | 0.93  | 20-12-2026     | Use the same scalar reference field rules during catalog assembly.                       |
//                      | Charles Korthout | 0.94  | 20-12-2026     | Validate qualified two-field key paths in the source namespace context.                  |
//                      | Charles Korthout | 0.95  | 20-12-2026     | Resolve nested key reference paths in the source catalog context.                        |
//                      | Charles Korthout | 0.96  | 20-12-2026     | Check a direct string import against the unique field before assembly.                   |
//                      | Charles Korthout | 0.97  | 20-12-2026     | Preserve the original required string particle in a mixed row redefinition.              |
//                      | Charles Korthout | 0.98  | 20-12-2026     | Resolve local attribute group additions and paired closed catalog directives.           |
//                      | Charles Korthout | 0.99  | 21-12-2026     | Admit a single supplied attribute library for a grouped complex choice.                  |
//                      | Charles Korthout | 0.100 | 23-12-2026     | Bind one required reference to an imported implicit anyType declaration.                 |
//                      | Charles Korthout | 0.101 | 23-12-2026     | Bind two supplied integer attribute libraries to a named strict wildcard owner.          |
//                      | Charles Korthout | 0.102 | 23-12-2026     | Keep supplied notation names and companion string roots in their own namespace.          |
//                      | Charles Korthout | 0.103 | 23-12-2026     | Validate both supplied import edges for a qualified sequence extension.                  |
//                      | Charles Korthout | 0.104 | 23-12-2026     | Scope version and language metadata to included restriction libraries.                   |
//                      | Charles Korthout | 0.105 | 23-12-2026     | Recognize a standalone unqualified self-field selector before prefixed paths.            |
//                      | Charles Korthout | 0.106 | 23-12-2026     | Keep a supplied foreign global distinct from two entry element references.               |
//                      | Charles Korthout | 0.107 | 24-12-2026     | Preserve source bindings and provenance for one included integer substitution member.    |
//                      | Charles Korthout | 0.108 | 26-12-2026     | Validate standalone built-in attribute library metadata before binding.                  |
//                      | Charles Korthout | 0.109 | 26-12-2026     | Check a two-use restriction against its original optional attribute group.               |
//                      | Charles Korthout | 0.110 | 26-12-2026     | Validate a singleton all-to-choice restriction before lowering its projected group.      |
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Text;
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed record NativeSchemaAssembly(string Text,ImmutableDictionary<int,string> SimpleTypeNamespaces,
    ImmutableDictionary<XName, NativeChameleonOrigin> ChameleonOrigins)
{
 internal NativeRedefinedComplexBase? RedefinedComplexBase { get; init; }
 internal ImmutableDictionary<XName, NativeChameleonOrigin> ChameleonElementOrigins { get; init; }
     = ImmutableDictionary<XName, NativeChameleonOrigin>.Empty;
 internal ImmutableDictionary<XName, NativeChameleonOrigin> ChameleonComplexTypeOrigins { get; init; }
     = ImmutableDictionary<XName, NativeChameleonOrigin>.Empty;
 internal ImmutableDictionary<XName, NativeChameleonOrigin> ChameleonAttributeGroupOrigins { get; init; }
     = ImmutableDictionary<XName, NativeChameleonOrigin>.Empty;
 internal ImmutableDictionary<XName, NativeChameleonOrigin> ChameleonAttributeOrigins { get; init; }
     = ImmutableDictionary<XName, NativeChameleonOrigin>.Empty;
}
internal sealed record NativeChameleonOrigin(string SourceUri, int OriginalOrdinal, string EffectiveNamespace);
internal sealed record NativeImportedTypeNamespace(string NamespaceUri);
internal abstract record NativeRedefinedComplexBase(XName Name);
internal sealed record NativeRedefinedInterleaveBase(XName Name, NativeStrictAttributeWildcard Wildcard)
    : NativeRedefinedComplexBase(Name);
internal sealed record NativeRedefinedStringBase(XName Name, XElement Particle)
    : NativeRedefinedComplexBase(Name);
internal sealed record NativeRedefinedAttributeBase(XName Name, XElement Attribute)
    : NativeRedefinedComplexBase(Name);

internal sealed partial class NativeDecimalSchema
{
 private static bool PrepareProjectedRestrictionMetadata(XElement source)
 {
     var language = source.Attribute(XNamespace.Xml + "lang");
     var version = source.Attribute("version");
     if ((language is null && version?.Value != "1.0") || source.Attribute("targetNamespace") is not null ||
         !source.HasElements || !source.Elements().All(type => type.Name == Xs + "simpleType" &&
             type.Attribute("name") is not null && type.Elements().Take(2).ToArray() is [var restriction] &&
             restriction.Name == Xs + "restriction" && restriction.Attribute("base") is not null))
         return false;

     if (language is not null)
     {
         Require(language.Value.Length <= 256, "Schema language source capacity exceeded.",
             NativeDecimalUnsupportedReason.RepresentationCapacity);
         Check(language.Value.Length == 0 || NativeTextRules.Accepts(Collapse(language.Value), NativeTextKind.Language),
             "Invalid schema language value.");
         language.Remove();
     }
     if (version?.Value == "1.0")
         version.Remove();
     return true;
 }

 private sealed record OriginalSchemaOrdinal(int Value);
 private sealed record CatalogRedefinition(XElement Declaration, XElement? OuterIntegerRestriction = null);

 private static bool IsCatalogComposition(XElement member) =>
     member.Name == Xs + "include" || member.Name == Xs + "import" ||
     member.Name == Xs + "redefine" || member.Name == Xs + "override";

 private static Dictionary<(XName Kind, string Name), XElement> ReadDirectOverrideReplacements(
     XElement directive, string targetNamespace, CancellationToken cancellationToken)
 {
  var declarations = Elements(directive);
  if (declarations.Count is 1 or 2 && declarations.All(d => d.Name == Xs + "group"))
  {
   var entry = directive.Parent!;
   var owner = entry.Element(Xs + "element");
   Require(targetNamespace.Length == 0 && Elements(entry).Count == 2 && owner is not null &&
       declarations.Select(group => Name(group)).Distinct().Count() == declarations.Count,
       "Expected a single recursive owner and distinct model groups.", NativeDecimalUnsupportedReason.DeclarationShape);
   var used = declarations.Where(group => ReadOptionalGlobalSelfReference(owner!, targetNamespace, group) is not null).ToArray();
   Require(used.Length == 1, "Expected one matching recursive group replacement.",
       NativeDecimalUnsupportedReason.DeclarationShape);
   foreach (var unused in declarations.Where(group => group != used[0]))
   {
    Attributes(unused, "name");
    var sequence = Single(unused, "sequence");
    Attributes(sequence);
    var leaf = Single(sequence, "element");
    Attributes(leaf, "name", "type");
    _ = Name(leaf);
    Require(leaf.Attribute("type") is not null && ResolveTypeName(leaf) == Xs + "string" && Elements(leaf).Count == 0,
        "An unused group requires a single string leaf.", NativeDecimalUnsupportedReason.DeclarationShape);
   }
   return new() { [(Xs + "group", Name(used[0]))] = used[0] };
  }
  if (declarations.Count == 1 && declarations[0].Name == Xs + "attributeGroup")
  {
   Require(targetNamespace.Length == 0 && directive.Parent is { } entry && Elements(entry).Count == 2 &&
       entry.Element(Xs + "element")?.Element(Xs + "complexType")?.Element(Xs + "attributeGroup") is { } use &&
       AttributeReferenceName(use) == XName.Get(Name(declarations[0])),
       "Expected a sole recursive owner referencing the replacement group.");
   _ = ReadRecursiveIdWildcard(declarations[0]);
  }
  else if (declarations.Count == 1)
   ValidateSingleOverrideReplacement(declarations[0], targetNamespace);
  else
   ValidateNotationChoiceReplacements(declarations, targetNamespace, cancellationToken);

  return declarations.ToDictionary(declaration => (declaration.Name, Name(declaration)));
 }

 private static void ValidateNotationChoiceReplacements(
     List<XElement> declarations, string targetNamespace, CancellationToken cancellationToken)
 {
  Require(declarations.Count == 4 && declarations.Count(member => member.Name == Xs + "notation") == 2 &&
      declarations.Count(member => member.Name == Xs + "simpleType") == 1 &&
      declarations.Count(member => member.Name == Xs + "element") == 1,
      "Override requires a single replacement or the bounded NOTATION choice replacements.",
      NativeDecimalUnsupportedReason.DeclarationShape);
  _ = ReadNotations(declarations, targetNamespace, cancellationToken);
  var type = declarations.Single(member => member.Name == Xs + "simpleType");
  Attributes(type, "name");
  var restriction = Single(type, "restriction");
  Attributes(restriction, "base");
  Require(restriction.Attribute("base") is not null && ResolveTypeName(restriction, "base") == Xs + "NOTATION" &&
      Elements(restriction) is { Count: 3 } facets && facets.All(facet => facet.Name == Xs + "enumeration"),
      "The override NOTATION type requires three enumeration facets.", NativeDecimalUnsupportedReason.DeclarationShape);

  var element = declarations.Single(member => member.Name == Xs + "element");
  Attributes(element, "name");
  var complex = Single(element, "complexType");
  var alternatives = ReadNotationChoiceAlternatives(complex);
  Require(alternatives is not null, "The override root requires a direct two-branch NOTATION choice.",
      NativeDecimalUnsupportedReason.DeclarationShape);
  var notationName = XName.Get(Name(type), targetNamespace);
  var branchTypes = alternatives!.Select(branch => ResolveTypeName(branch)).ToArray();
  Require(branchTypes.All(name => name.NamespaceName == targetNamespace) && branchTypes.Count(name => name == notationName) == 1,
      "The override choice must reference the replacement NOTATION type and a same-namespace record.",
      NativeDecimalUnsupportedReason.DeclarationShape);
 }

 private static void ValidateSingleOverrideReplacement(XElement replacement, string targetNamespace)
 {
  if (replacement.Name == Xs + "attribute")
  {
   Attributes(replacement, "name", "type");
   Require(replacement.Attribute("type") is not null && ResolveTypeName(replacement) == Xs + "date" &&
       Elements(replacement).Count == 0, "A global attribute replacement requires the built-in date type.",
       NativeDecimalUnsupportedReason.DeclarationShape);
   return;
  }
  Require(replacement.Name == Xs + "complexType" || replacement.Name == Xs + "simpleType" || replacement.Name == Xs + "element",
      "Override requires one named type or global element replacement.", NativeDecimalUnsupportedReason.DeclarationShape);
  _ = Name(replacement);
  if (replacement.Name == Xs + "element")
  {
   if (ReadOptionalGlobalSelfReference(replacement, targetNamespace) is not null) return;
   Attributes(replacement, "name", "type");
   Require(replacement.Attribute("type") is not null && Elements(replacement).Count == 0 &&
       (ResolveTypeName(replacement).NamespaceName == targetNamespace || ResolveTypeName(replacement) == Xs + "date"),
       "An override element requires a local type or the built-in date type.",
       NativeDecimalUnsupportedReason.DeclarationShape);
   return;
  }
  Attributes(replacement, "name");
  if (replacement.Name == Xs + "simpleType")
  {
   var restriction = Single(replacement, "restriction");
   Attributes(restriction, "base");
   if (restriction.Attribute("base") is not null && ResolveTypeName(restriction, "base") == Xs + "date")
   {
    var assertion = Single(restriction, "assertion");
    Attributes(assertion, "test");
    Require(Elements(assertion).Count == 0, "A date override assertion must be empty.",
        NativeDecimalUnsupportedReason.DeclarationShape);
    NativeDateAssertion.ValidateOriginalBindings(assertion);
    return;
   }
   Require(restriction.Attribute("base") is not null && ResolveTypeName(restriction, "base") == Xs + "integer",
       "An override simple type requires an integer restriction.", NativeDecimalUnsupportedReason.DeclarationShape);
   var bound = Single(restriction, "maxInclusive");
   Attributes(bound, "value");
   Require(Elements(bound).Count == 0, "An override facet must be empty.",
       NativeDecimalUnsupportedReason.DeclarationShape);
   return;
  }
  var sequence = Single(replacement, "sequence");
  Attributes(sequence);
  var particles = Elements(sequence);
  Require(particles.Count == 0 || particles.Count == 3 && particles.All(particle =>
      particle.Name == Xs + "element" && particle.Attribute("type") is not null &&
      Elements(particle).Count == 0 && ResolveTypeName(particle) == Xs + "integer"),
      "An override replacement requires an empty sequence or three integer leaves.",
      NativeDecimalUnsupportedReason.DeclarationShape);
  foreach (var particle in particles)
  {
   Attributes(particle, "name", "type");
   _ = Name(particle);
  }
 }

 // The first library supplies a group to the second. Resolve its references
 // against the assembled catalog, after both declarations have been bound.
 private static XName? PairedAttributeGroup(List<XElement> members)
 {
  if (members.Where(IsCatalogComposition).ToArray() is not [var first, var second] ||
      second.Name != Xs + "redefine" || Elements(second) is not [var extension] ||
      extension.Name != Xs + "attributeGroup" || Elements(extension) is not [var self, var added] ||
      self.Name != Xs + "attributeGroup" || added.Name != Xs + "attributeGroup" ||
      self.Attribute("ref") is null || added.Attribute("ref") is null ||
      AttributeReferenceName(self) != XName.Get(Name(extension))) return null;
  var dependency = AttributeReferenceName(added);
  return first.Name == Xs + "include" && Elements(first).Count == 0 ||
      first.Name == Xs + "redefine" && Elements(first) is [var basis] &&
      basis.Name == Xs + "attributeGroup" && dependency == XName.Get(Name(basis))
      ? dependency : null;
 }

 private static string SingletonGroupElement(XElement definition, string compositor)
 {
  Attributes(definition, "name");
  var group = Single(definition, compositor);
  Attributes(group);
  var element = Single(group, "element");
  Attributes(element, "name");
  Require(element.Attribute("name") is not null && Elements(element).Count == 0,
      "Expected a single implicit local element.", NativeDecimalUnsupportedReason.DeclarationShape);
  return Name(element);
 }

 private static bool IsFixedGroupRestriction(List<XElement> members) =>
     members is [var optional, var required] &&
     members.All(a => a.Name == Xs + "attribute" && a.Attribute("name") is not null &&
         Elements(a).Count == 0 && a.Attributes().All(x => x.IsNamespaceDeclaration ||
             x.Name == "name" || x.Name == "use" || x.Name == "fixed")) &&
     Collapse((string?)optional.Attribute("use") ?? "optional") == "optional" &&
     optional.Attribute("fixed") is null && required.Attribute("fixed") is not null &&
     Collapse((string?)required.Attribute("use") ?? "") == "required";

 private static void ValidateAttributeGroupRedefinition(XElement declaration, List<XElement> entryMembers,
     string targetNamespace, bool paired)
 {
  Attributes(declaration, "name");
  var name = XName.Get(Name(declaration), targetNamespace);
  var members = Elements(declaration);
  if (targetNamespace.Length != 0 && !paired && IsFixedGroupRestriction(members))
  {
   Check(Name(members[0]) != Name(members[1]), "Duplicate restricted attribute.");
   return;
  }
  if (targetNamespace.Length == 0 && members is [var self, var use] &&
      self.Name == Xs + "attributeGroup" && self.Attribute("ref") is not null &&
      use.Name == Xs + "attribute" && use.Attribute("name") is not null)
  {
   Attributes(self, "ref");
   Attributes(use, "name", "type");
   var type = use.Attribute("type") is null ? null : ResolveTypeName(use);
   Require(Elements(self).Count == 0 && Elements(use).Count == 0 &&
       (type is null || type == Xs + "int" || type == Xs + "string"),
       "Expected one optional implicit, string or int attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
   Check(AttributeReferenceName(self) == name, "Expected the original group reference.");
   return;
  }
  Require(members.Count is 1 or 2 && members.All(member => member.Name == Xs + "attributeGroup" &&
      member.Attribute("ref") is not null && Elements(member).Count == 0),
      "Attribute-group redefine requires a self-reference and at most one added group reference.",
      NativeDecimalUnsupportedReason.DeclarationShape);
  foreach (var member in members) Attributes(member, "ref");
  var references = members.Select(member => ResolveTypeName(member, "ref")).ToArray();
  Require(references.Count(reference => reference == name) == 1,
      "Attribute-group redefine requires exactly one reference to its original group.",
      NativeDecimalUnsupportedReason.DeclarationShape);
  if (references.Length == 1) return;
  var added = references.Single(reference => reference != name);
  Require(added.NamespaceName == targetNamespace && (paired || entryMembers.Any(member =>
      member.Name == Xs + "attributeGroup" && Name(member) == added.LocalName)),
      "The added attribute group must be declared in the redefining schema.",
      NativeDecimalUnsupportedReason.DeclarationShape);
 }

 private static void BindOriginalRedefinedAttributeUses(XElement redefinition, XElement original, XName name)
 {
  Attributes(original, "name");
  var uses = Elements(original);
  var replacement = Elements(redefinition);
  if (IsFixedGroupRestriction(replacement))
  {
   Require(original.Parent is { } source && Form(source, "attributeFormDefault", "unqualified") == "unqualified" &&
       uses.Count == 3 && uses.All(a => a.Name == Xs + "attribute" && a.Attribute("name") is not null &&
           Elements(a).Count == 0 && Collapse((string?)a.Attribute("use") ?? "optional") == "optional"),
       "Expected three optional unqualified attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
   foreach (var attribute in uses) Attributes(attribute, "name", "type", "use");
   Check(uses.Select(a => Name(a)).Distinct(StringComparer.Ordinal).Count() == uses.Count,
       "Duplicate original attribute.");
   foreach (var retained in replacement)
   {
    var prior = uses.SingleOrDefault(a => Name(a) == Name(retained));
    Check(prior is not null, "Restriction adds an attribute outside the original group.");
    Require(prior!.Attribute("type") is null, "Only implicit retained types are supported.",
        NativeDecimalUnsupportedReason.ValueType);
   }
   var omitted = uses.Single(a => replacement.All(r => Name(r) != Name(a)));
   Require(omitted.Attribute("type") is not null && original.Parent!.Elements(Xs + "simpleType").Any(t =>
       ResolveTypeName(omitted) == XName.Get(Name(t), name.NamespaceName)),
       "Expected an omitted attribute with a local simple type.", NativeDecimalUnsupportedReason.ValueType);
   return;
  }
  Require(uses.Count is >= 1 and <= 16 && uses.All(use => use.Name == Xs + "attribute" &&
      use.Attribute("name") is not null && use.Attribute("type") is not null && Elements(use).Count == 0),
      "The original attribute group requires bounded direct typed uses.",
      NativeDecimalUnsupportedReason.DeclarationShape);
  foreach (var use in uses)
  {
   if (name.NamespaceName.Length == 0 && ResolveTypeName(use) == Xs + "int")
    Attributes(use, "name", "type", "form", "use", "fixed");
   else Attributes(use, "name", "type", "form", "use");
  }

  var selfReference = Elements(redefinition).Single(member =>
      member.Name == Xs + "attributeGroup" && ResolveTypeName(member, "ref") == name);
  selfReference.ReplaceWith(uses.Select(CopyRedefineComponent).ToArray());
 }

 private static XElement ReadIntegerEnumerationRestriction(XElement definition)
 {
  Attributes(definition, "name");
  var restriction = Single(definition, "restriction");
  Attributes(restriction, "base");
  var facets = Elements(restriction);
  Require(restriction.Attribute("base") is not null && facets.Count is >= 1 and <= 16 &&
      facets.All(facet => facet.Name == Xs + "enumeration" && Elements(facet).Count == 0),
      "Integer enumeration redefine requires a named base and bounded enumeration facets.",
      NativeDecimalUnsupportedReason.DeclarationShape);
  foreach (var facet in facets) Attributes(facet, "value");
  return restriction;
 }

 private static void BindOriginalRedefinedIntegerBase(XElement redefinition, XElement original)
 {
  var originalRestriction = ReadIntegerEnumerationRestriction(original);
  Require(ResolveTypeName(originalRestriction, "base") == Xs + "int",
      "Integer enumeration redefine requires an original restriction of xs:int.",
      NativeDecimalUnsupportedReason.DeclarationShape);
  BindAnonymousRedefineBase(redefinition, original);
 }

 private static bool IsStringMinLengthRedefinition(XElement definition) =>
  definition.Name == Xs + "simpleType" && Elements(definition) is [var restriction] &&
  restriction.Name == Xs + "restriction" && restriction.Attribute("base") is not null &&
  Elements(restriction) is [var minimum] && minimum.Name == Xs + "minLength";

 private static XElement ReadStringMinLengthRedefinition(XElement definition)
 {
  Attributes(definition, "name");
  var restriction = Single(definition, "restriction");
  Attributes(restriction, "base");
  var minimum = Single(restriction, "minLength");
  Attributes(minimum, "value");
  Require(Elements(minimum).Count == 0, "String minLength facet children are outside the profile.",
      NativeDecimalUnsupportedReason.DeclarationShape);
  return restriction;
 }

 private static void BindOriginalRedefinedStringBase(XElement redefinition, XElement original)
 {
  Attributes(original, "name");
  var restriction = Single(original, "restriction");
  Attributes(restriction, "base");
  Require(ResolveTypeName(restriction, "base") == Xs + "string" && Elements(restriction).Count == 0,
      "String minLength redefine requires an unfaceted original restriction of xs:string.",
      NativeDecimalUnsupportedReason.DeclarationShape);
  BindAnonymousRedefineBase(redefinition, original);
 }

 private static void BindAnonymousRedefineBase(XElement redefinition, XElement original)
 {
  var anonymous = CopyRedefineComponent(original);
  anonymous.Attribute("name")!.Remove();
  var restriction = redefinition.Element(Xs + "restriction")!;
  restriction.Attribute("base")!.Remove();
  restriction.AddFirst(anonymous);
 }

 private static XElement CopyRedefineComponent(XElement source)
 {
  var component = new XElement(source);
  CopyNamespaceBindings(component, source.AncestorsAndSelf());
  if (source.GetDefaultNamespace() == XNamespace.None && component.Attribute("xmlns") is null)
   component.Add(new XAttribute("xmlns", ""));
  return component;
 }

 private static void CopyNamespaceBindings(XElement component, IEnumerable<XElement> sources)
 {
  foreach (var binding in sources.SelectMany(element => element.Attributes().Where(attribute => attribute.IsNamespaceDeclaration)))
   if (component.Attribute(binding.Name) is null) component.Add(new XAttribute(binding));
 }

 private static string DefinitionNamespace(XElement source,string fallback)=>source.Annotation<NativeImportedTypeNamespace>()?.NamespaceUri ?? fallback;
 internal static NativeResult<string> AssembleIncludes(string rootDocumentUri,IReadOnlyDictionary<string,string> schemaDocuments,CancellationToken token)
 {
  var result=AssembleCatalogCore(rootDocumentUri,schemaDocuments,token,false);
  return result.Outcome==NativeOutcome.Valid?NativeResult<string>.Valid(result.Value!.Text):NativeResult<string>.Failure(result.Outcome,result.Diagnostic!,result.UnsupportedReason);
 }
 internal static NativeResult<NativeSchemaAssembly> AssembleCatalog(string rootDocumentUri,IReadOnlyDictionary<string,string> schemaDocuments,CancellationToken token)=>AssembleCatalogCore(rootDocumentUri,schemaDocuments,token,true);
 private static bool AdmitsReciprocalLeafChoiceLibrary(XElement entry, XElement library, Uri libraryUri, string entryId)
 {
  var entryNamespace = TargetNamespace(entry, true);
  var libraryNamespace = TargetNamespace(library, true);
  if (entryNamespace.Length == 0 || libraryNamespace.Length == 0 ||
      entry.Attribute("defaultAttributes") is not null || ReadSchemaBlockDefault(entry) != NativeElementBlock.None ||
      library.Attributes().Any(attribute => !attribute.IsNamespaceDeclaration && attribute.Name != "targetNamespace") ||
      Elements(entry).Where(IsCatalogComposition).ToArray() is not [var import] ||
      import.Name != Xs + "import" || Collapse((string?)import.Attribute("namespace") ?? "") != libraryNamespace)
   return false;

  var members = Elements(library);
  if (members.Count != 4 || members.Where(IsCatalogComposition).ToArray() is not [var back] ||
      back.Name != Xs + "import" || Collapse((string?)back.Attribute("namespace") ?? "") != entryNamespace ||
      back.Attribute("schemaLocation") is not { } backLocation ||
      !Uri.TryCreate(libraryUri, Collapse(backLocation.Value), out var resolved) || resolved.AbsoluteUri != entryId)
   return false;

  var globals = members.Where(member => member.Name == Xs + "element").ToArray();
  if (globals.Length != 2 || globals.Where(element => element.Attribute("type") is not null).ToArray() is not [var alias] ||
      members.Where(member => member.Name == Xs + "complexType").ToArray() is not [var importedType])
   return false;
  Attributes(alias, "name", "type");
  var aliasName = Name(alias);
  var aliasType = ResolveTypeName(alias);
  if (Elements(alias).Count != 0 || aliasType.NamespaceName != entryNamespace ||
      !entry.Elements(Xs + "complexType").Any(type => Name(type) == aliasType.LocalName &&
          Elements(type) is [var choice] && choice.Name == Xs + "choice" &&
          Elements(choice) is { Count: >= 2 and <= 8 } leaves &&
          leaves.All(leaf => leaf.Name == Xs + "element" && IsAnyTypeElement(leaf))))
   return false;

  var record = globals.Single(element => element != alias);
  Attributes(record, "name");
  if (Name(record) == aliasName || Elements(record) is not [var recordType] || recordType.Name != Xs + "complexType")
   return false;
  Attributes(recordType);
  var uses = Elements(recordType);
  if (uses.Count != 2 || uses.Any(use => use.Name != Xs + "attribute" || use.Attribute("type") is null))
   return false;
  foreach (var use in uses)
  {
   Attributes(use, "name", "type");
   if (Elements(use).Count != 0) return false;
  }
  if (Name(uses[0]) == Name(uses[1]) ||
      !uses.Select(use => ResolveTypeName(use)).ToHashSet().SetEquals([Xs + "string", Xs + "int"]))
   return false;

  Attributes(importedType, "name");
  if (Elements(importedType) is not [var wildcardChoice] || wildcardChoice.Name != Xs + "choice" ||
      Elements(wildcardChoice) is not [var wildcard] || wildcard.Name != Xs + "any")
   return false;
  Attributes(wildcardChoice);
  Attributes(wildcard, "namespace", "processContents");
  return Elements(wildcard).Count == 0 &&
      Collapse((string?)wildcard.Attribute("namespace") ?? "") == libraryNamespace &&
      Collapse((string?)wildcard.Attribute("processContents") ?? "") == "lax";
 }

 private static XName? FindNoNamespaceRestrictionReference(XElement entry)
 {
  var entryNamespace = TargetNamespace(entry, true);
  var directives = Elements(entry).Where(IsCatalogComposition).ToArray();
  if (entryNamespace.Length == 0 || entry.Attribute("defaultAttributes") is not null ||
      directives is not [var import] || import.Name != Xs + "import" ||
      import.Attribute("namespace") is not null || import.Attribute("schemaLocation") is null)
   return null;

  var restrictions = entry.Elements(Xs + "complexType").Select(NamedSequenceRestriction)
      .OfType<XElement>().ToArray();
  if (restrictions is not [var restriction] ||
      Elements(restriction.Element(Xs + "sequence")!) is not [var prefix, var choice] ||
      prefix.Name != Xs + "element" || prefix.Attribute("ref") is not null || choice.Name != Xs + "choice" ||
      Elements(choice) is not [var reference] || reference.Name != Xs + "element" || reference.Attribute("ref") is null)
   return null;

  var name = ResolveTypeName(reference, "ref");
  if (name.NamespaceName.Length != 0) return null;
  var basis = ResolveTypeName(restriction, "base");
  return basis.NamespaceName == entryNamespace && entry.Elements(Xs + "complexType").Any(type =>
      Name(type) == basis.LocalName &&
      Elements(type) is [var sequence] && sequence.Name == Xs + "sequence" &&
      Elements(sequence) is [var leadingElement, var wildcard] && leadingElement.Name == Xs + "element" &&
      wildcard.Name == Xs + "any" && Collapse((string?)wildcard.Attribute("namespace") ?? "##any") == "##any" &&
      Collapse((string?)wildcard.Attribute("processContents") ?? "strict") == "strict")
      ? name : null;
 }

 private static bool IsElementImportNamespace(string ns) =>
  ns.Length is > 0 and <= 256 && (Uri.TryCreate(ns, UriKind.Absolute, out _) ||
      char.IsAsciiLetter(ns[0]) && ns.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.'));

 private static XName? ChainedSequenceEntry(XElement schema)
 {
  if (schema.Attribute("targetNamespace") is null || schema.Attribute("defaultAttributes") is not null ||
      Form(schema, "elementFormDefault", "unqualified") != "qualified" ||
      Elements(schema) is not [var import, var type, var root] || import.Name != Xs + "import" ||
      import.Attribute("schemaLocation") is null || type.Name != Xs + "complexType" ||
      type.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name") ||
      root.Name != Xs + "element" || root.Attribute("type") is null || Elements(root).Count != 0 ||
      Elements(type) is not [var sequence] || sequence.Name != Xs + "sequence" ||
      sequence.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
      Elements(sequence) is not [var child] || child.Name != Xs + "element" ||
      child.Attribute("type") is null || Elements(child).Count != 0 ||
      child.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name" && a.Name != "type")) return null;
  var ns = Collapse((string?)import.Attribute("namespace") ?? "");
  if (!IsElementImportNamespace(ns)) return null;
  var name = ResolveTypeName(child);
  return name.NamespaceName == ns && ResolveTypeName(root) == XName.Get(Name(type), TargetNamespace(schema, true))
      ? name : null;
 }

 private static XName? ReadChainedSequenceLibrary(XElement schema, XName expected, bool derived, string entryNamespace)
 {
  Require(Form(schema, "elementFormDefault", "unqualified") == "qualified" &&
      schema.Attribute("defaultAttributes") is null, "Chained sequences require qualified local elements.",
      NativeDecimalUnsupportedReason.DeclarationShape);
  var members = Elements(schema);
  Require(members.Count == (derived ? 2 : 1) && members[^1].Name == Xs + "complexType",
      "Expected a single imported complex type.", NativeDecimalUnsupportedReason.DeclarationShape);
  var type = members[^1];
  Attributes(type, "name");
  Check(Name(type) == expected.LocalName, "Imported sequence type is undeclared.");
  XName? basis = null;
  var owner = type;
  if (derived)
  {
   var import = members[0];
   var ns = Collapse((string?)import.Attribute("namespace") ?? "");
   Require(import.Name == Xs + "import" && import.Attribute("schemaLocation") is not null &&
       IsElementImportNamespace(ns) && ns != entryNamespace, "Expected a distinct supplied base library.",
       NativeDecimalUnsupportedReason.DeclarationShape);
   var content = Single(type, "complexContent");
   Attributes(content);
   owner = Single(content, "extension");
   Attributes(owner, "base");
   basis = ResolveTypeName(owner, "base");
   Check(basis.NamespaceName == ns, "Extension base must name the imported namespace.");
  }
  var sequence = Single(owner, "sequence");
  Attributes(sequence);
  var leaf = Single(sequence, "element");
  Attributes(leaf, "name", "type");
  Require(Elements(leaf).Count == 0 && (leaf.Attribute("type") is null || ResolveTypeName(leaf) == Xs + "string"),
      "Expected one implicit anyType or string leaf.", NativeDecimalUnsupportedReason.DeclarationShape);
  return basis;
 }

 private static string? ImportedNotationNamespace(XElement schema)
 {
  if (schema.Attribute("targetNamespace") is null || schema.Attribute("defaultAttributes") is not null ||
      schema.Elements(Xs + "notation").Skip(1).Any() ||
      schema.Elements().Where(e => e.Name != Xs + "notation").ToArray() is not [var import, var type, var root] ||
      import.Name != Xs + "import" || import.Attribute("schemaLocation") is null ||
      type.Name != Xs + "complexType" || type.Attribute("name") is null ||
      root.Name != Xs + "element" || root.Attribute("type") is null || Elements(root).Count != 0 ||
      Elements(type) is not [var attribute] || attribute.Name != Xs + "attribute" ||
      attribute.Attribute("name") is null || Collapse((string?)attribute.Attribute("use") ?? "optional") != "optional" ||
      Elements(attribute) is not [var simple] || simple.Name != Xs + "simpleType" ||
      Elements(simple) is not [var restriction] || restriction.Name != Xs + "restriction" ||
      Elements(restriction) is not [var facet] || facet.Name != Xs + "enumeration" ||
      facet.Attribute("value") is not { } value || ResolveTypeName(restriction, "base") != Xs + "NOTATION")
   return null;
  var ns = Collapse((string?)import.Attribute("namespace") ?? "");
  if (!IsElementImportNamespace(ns)) return null;
  var rootType = ResolveTypeName(root);
  if (rootType != Xs + "string" && rootType != XName.Get(Name(type), TargetNamespace(schema, true))) return null;
  var literal = NativeInterchangeParser.Parse(value.Value, NativeInterchangeKind.Notation, 256, facet);
  return literal.Name.NamespaceUri == ns ? ns : null;
 }

 private static string? ImportedCompanionNamespace(XElement schema)
 {
  var members = Elements(schema);
  if (schema.Attribute("targetNamespace") is null || schema.Attribute("defaultAttributes") is not null ||
      (string?)schema.Attribute("elementFormDefault") != "qualified" ||
      members is not [var import, var root, var first, var second, ..] || members.Count > 6 ||
      import.Name != Xs + "import" || import.Attribute("schemaLocation") is null ||
      root.Name != Xs + "element" || Elements(root) is not [var type] || type.Name != Xs + "complexType" ||
      Elements(type) is not [var sequence] || sequence.Name != Xs + "sequence" ||
      Elements(sequence) is not [var left, var right]) return null;
  var ns = Collapse((string?)import.Attribute("namespace") ?? "");
  var target = TargetNamespace(schema, true);
  if (ns == target || !IsElementImportNamespace(ns)) return null;
  bool Matches(XElement child, XElement global) =>
      child.Name == Xs + "element" && child.Attribute("ref") is not null && !child.HasElements &&
      child.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "ref") &&
      global.Name == Xs + "element" && !global.HasElements &&
      global.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" ||
          a.Name == "abstract" && a.Value == "false") &&
      ResolveTypeName(child, "ref") == XName.Get(Name(global), target);
  if (!Matches(left, first) || !Matches(right, second)) return null;
  var index = 4;
  if (index < members.Count && members[index].Name == Xs + "complexType" &&
      Elements(members[index]) is [var choice] && choice.Name == Xs + "choice") index++;
  if (index < members.Count && members[index].Name == Xs + "element" && !members[index].HasElements) index++;
  return index == members.Count ? ns : null;
 }

 private static bool IsProjectedIntegerMember(XElement member, string target)
 {
  if (target.Length == 0 || member.Name != Xs + "element" || member.HasElements ||
      member.Attribute("type") is null || member.Attribute("substitutionGroup") is not { } link ||
      member.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name" &&
          a.Name != "type" && a.Name != "substitutionGroup")) return false;
  var token = Collapse(link.Value);
  // Resolve on the library element before the aggregate can supply an unrelated prefix.
  return token.Contains(':') && !token.Contains(' ') && ResolveTypeName(member) == Xs + "int" &&
      ResolveTypeQName(member, token).NamespaceName == target;
 }

 private static XName? ImportedSingletonElement(XElement schema)
 {
  if (schema.Attribute("targetNamespace") is null || schema.Attribute("defaultAttributes") is not null ||
      Elements(schema) is not [var import, var type, var root] || import.Name != Xs + "import" ||
      import.Attribute("schemaLocation") is null || type.Name != Xs + "complexType" ||
      root.Name != Xs + "element" || root.Attribute("type") is null || Elements(root).Count != 0 ||
      Elements(type) is not [var sequence] || sequence.Name != Xs + "sequence" ||
      Elements(sequence) is not [var child] || child.Name != Xs + "element" ||
      child.Attribute("ref") is null || Elements(child).Count != 0 ||
      sequence.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
      child.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "ref")) return null;
  var ns = Collapse((string?)import.Attribute("namespace") ?? "");
  if (!IsElementImportNamespace(ns)) return null;
  var name = ResolveTypeName(child, "ref");
  return name.NamespaceName == ns && ResolveTypeName(root) == XName.Get(Name(type), TargetNamespace(schema, true))
      ? name : null;
 }

 private static XName? ImportedUniqueField(XElement schema)
 {
  if (schema.Attribute("targetNamespace") is not null || schema.Attribute("defaultAttributes") is not null ||
      schema.Attribute("xpathDefaultNamespace") is not null ||
      Elements(schema) is not [var import, var first, var second] || import.Name != Xs + "import" ||
      import.Attribute("schemaLocation") is null || first.Name != Xs + "element" || second.Name != Xs + "element")
   return null;
  var ns = Collapse((string?)import.Attribute("namespace") ?? "");
  if (!IsElementImportNamespace(ns)) return null;
  var (root, table) = first.Element(Xs + "unique") is null ? (second, first) : (first, second);
  if (Elements(root) is not [var type, var unique] || type.Name != Xs + "complexType" || unique.Name != Xs + "unique" ||
      Elements(type) is not [var sequence] || sequence.Name != Xs + "sequence" ||
      Elements(sequence) is not [var owner] || !IsUnboundedGlobalReference(owner) ||
      Elements(unique) is not [var selector, var field] || selector.Name != Xs + "selector" || field.Name != Xs + "field" ||
      Elements(table) is not [var row] || row.Name != Xs + "complexType" ||
      Elements(row) is not [var content, var attribute] || content.Name != Xs + "sequence" || attribute.Name != Xs + "attribute" ||
      Elements(content) is not [var child] || child.Name != Xs + "element" || child.Attribute("ref") is null ||
      child.Attribute("minOccurs") is not null || child.Attribute("maxOccurs") is not null ||
      Collapse((string?)selector.Attribute("xpath") ?? "") != ".//" + Name(table) ||
      ResolveTypeName(owner, "ref") != XName.Get(Name(table))) return null;
  var name = ResolveIdentityConstraintName(field);
  return name.NamespaceName == ns && ResolveTypeName(child, "ref") == name ? name : null;
 }

 private static XElement? FindStrictRestrictionImportTarget(XElement entry, XElement library, string ns)
 {
  var directives = Elements(entry).Where(IsCatalogComposition).ToArray();
  if (directives is not [var import] || import.Name != Xs + "import" ||
      Collapse((string?)import.Attribute("namespace") ?? "") != ns ||
      entry.Attribute("defaultAttributes") is not null)
   return null;

  var restrictions = entry.Elements(Xs + "complexType").Select(NamedSequenceRestriction)
      .OfType<XElement>().ToArray();
  if (restrictions is not [var restriction] ||
      Elements(restriction.Element(Xs + "sequence")!) is not [var reference] ||
      reference.Name != Xs + "element" || reference.Attribute("ref") is null)
   return null;
  var name = ResolveTypeName(reference, "ref");
  if (name.NamespaceName != ns) return null;
  var basisName = ResolveTypeName(restriction, "base");
  if (basisName.NamespaceName != TargetNamespace(entry, true) ||
      !entry.Elements(Xs + "complexType").Any(type => Name(type) == basisName.LocalName &&
          Elements(type) is [var sequence] && sequence.Name == Xs + "sequence" &&
          Elements(sequence) is [var wildcard] && wildcard.Name == Xs + "any" &&
          Collapse((string?)wildcard.Attribute("namespace") ?? "##any") is "##any" or "##other" &&
          Collapse((string?)wildcard.Attribute("processContents") ?? "strict") == "strict"))
   return null;

  var members = Elements(library);
  var globals = members.Where(member => member.Name == Xs + "element").ToArray();
  var matches = globals.Where(element => Name(element) == name.LocalName).ToArray();
  Check(matches.Length <= 1, "Duplicate imported global element.");
  if (matches is not [var target] || Elements(target).Count != 0 ||
      target.Attributes().Any(attribute => !attribute.IsNamespaceDeclaration && attribute.Name != "name"))
   return null;
  if (members.Count == 1) return target;

  // Validate the unused sibling shapes before omitting them from the bounded projection.
  var types = members.Where(member => member.Name == Xs + "complexType").ToArray();
  if (members.Count != 4 || globals.Length != 2 || types.Length != 2 ||
      library.Attributes().Any(attribute => !attribute.IsNamespaceDeclaration && attribute.Name != "targetNamespace"))
   return null;
  var sibling = globals.Single(element => element != target);
  Attributes(sibling, "name", "type");
  if (sibling.Attribute("type") is null || Elements(sibling).Count != 0 ||
      types.Select(type => Name(type)).Distinct().Count() != 2)
   return null;
  var siblingType = ResolveTypeName(sibling);
  if (siblingType.NamespaceName != ns) return null;
  var record = types.SingleOrDefault(type => Name(type) == siblingType.LocalName);
  if (record is null || Elements(record) is not [var sequenceMember, var attributeMember] ||
      sequenceMember.Name != Xs + "sequence" || attributeMember.Name != Xs + "attribute" ||
      Elements(sequenceMember) is not [var first, var second] ||
      first.Name != Xs + "element" || second.Name != Xs + "element")
   return null;
  Attributes(record, "name");
  Attributes(sequenceMember);
  foreach (var leaf in new[] { first, second, attributeMember })
  {
   Attributes(leaf, "name");
   if (Elements(leaf).Count != 0) return null;
   _ = Name(leaf);
  }
  if (Name(first) == Name(second)) return null;

  var other = types.Single(type => type != record);
  Attributes(other, "name");
  if (Elements(other) is not [var otherSequence] || otherSequence.Name != Xs + "sequence" ||
      Elements(otherSequence) is not [var otherWildcard, var optionalLeaf] ||
      otherWildcard.Name != Xs + "any" || optionalLeaf.Name != Xs + "element")
   return null;
  Attributes(otherSequence);
  Attributes(otherWildcard, "namespace", "minOccurs", "maxOccurs");
  Attributes(optionalLeaf, "name", "maxOccurs");
  _ = Name(optionalLeaf);
  return Elements(otherWildcard).Count == 0 && Elements(optionalLeaf).Count == 0 &&
      Collapse((string?)otherWildcard.Attribute("namespace") ?? "##any") == "##any" &&
      Occurs(otherWildcard, "minOccurs", 1) == 1 && Occurs(otherWildcard, "maxOccurs", 1) == 1 &&
      Occurs(optionalLeaf, "maxOccurs", 1) is >= 1 and <= 5 ? target : null;
 }

 // Inspect the entry before assembly and the same group after namespace projection.
 private static string? ChoiceAttributeNamespace(XElement schema)
 {
  if (schema.Attribute("targetNamespace") is not { } target ||
      schema.Elements(Xs + "element").ToArray() is not [var entry] ||
      Elements(entry) is not [var owner] || owner.Name != Xs + "complexType" ||
      Elements(owner) is not [var choice] || choice.Name != Xs + "choice" ||
      Elements(choice) is not [var branch] || branch.Name != Xs + "element" ||
      branch.Attribute("name") is null || !Once(choice) || !Once(branch) ||
      schema.Elements(Xs + "attributeGroup").ToArray() is not [var group]) return null;

  var ns = Collapse(target.Value);
  var type = branch.Attribute("type") is null ? branch.Element(Xs + "complexType") :
      schema.Elements(Xs + "complexType").FirstOrDefault(t => XName.Get(Name(t), ns) == ResolveTypeName(branch));
  if (type is null || Elements(type) is not [var use] || use.Name != Xs + "attributeGroup" ||
      use.Attribute("ref") is null || AttributeReferenceName(use) != XName.Get(Name(group), ns)) return null;

  string? foreign = null;
  var local = false;
  foreach (var member in Elements(group))
  {
   if (member.Name != Xs + "attribute" || HasValueConstraint(member) || Elements(member).Count != 0) return null;
   if (member.Attribute("ref") is null)
   {
    local = true;
    continue;
   }
   var imported = AttributeReferenceName(member).NamespaceName;
   if (imported.Length == 0 || imported == ns || foreign is not null && imported != foreign) return null;
   foreign = imported;
  }
  return local ? foreign : null;

  static bool Once(XElement particle) => Collapse((string?)particle.Attribute("minOccurs") ?? "1") == "1" &&
      Collapse((string?)particle.Attribute("maxOccurs") ?? "1") == "1";
 }

 private static bool IsNamedAttributeImportEntry(XElement entry)
 {
  if (entry.Attribute("targetNamespace") is null || entry.Attribute("defaultAttributes") is not null ||
      Elements(entry) is not [var first, var second, var type, var attribute, var root] ||
      first.Name != Xs + "import" || second.Name != Xs + "import" ||
      first.Attribute("schemaLocation") is null || second.Attribute("schemaLocation") is null ||
      type.Name != Xs + "complexType" || type.Attribute("name") is null ||
      type.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name") ||
      Elements(type) is not [var wildcard] || wildcard.Name != Xs + "anyAttribute" ||
      Collapse((string?)wildcard.Attribute("processContents") ?? "strict") != "strict" ||
      attribute.Name != Xs + "attribute" || attribute.Attribute("type") is null ||
      Elements(attribute).Count != 0 || root.Name != Xs + "element" || root.Attribute("type") is null ||
      Elements(root).Count != 0) return false;
  var left = Collapse((string?)first.Attribute("namespace") ?? "");
  var right = Collapse((string?)second.Attribute("namespace") ?? "");
  return left != right && IsAttributeImportNamespace(left) && IsAttributeImportNamespace(right) &&
      ResolveTypeName(attribute) == Xs + "integer" &&
      ResolveTypeName(root) == XName.Get(Name(type), TargetNamespace(entry, true));
 }

 private static bool IsAttributeImportEntry(XElement entry)
 {
  var imports = entry.Elements(Xs + "import").ToArray();
  if (imports.Length is not (1 or 2) || imports.Any(i => i.Attribute("schemaLocation") is null) ||
      entry.Elements().Any(e => e.Name != Xs + "import" && e.Name != Xs + "attribute" && e.Name != Xs + "element") ||
      entry.Elements(Xs + "element").ToArray() is not [var root]) return false;
  return Elements(root) is [var type] && type.Name == Xs + "complexType" &&
      Elements(type) is [var wildcard] && (wildcard.Name == Xs + "anyAttribute" || IsWildcardChildGroup(wildcard));
 }

 private static bool IsAttributeImportNamespace(string ns) =>
     Uri.TryCreate(ns, UriKind.Absolute, out _) ||
     ns.Length is > 0 and <= 256 && char.IsAsciiLetter(ns[0]) &&
     ns.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.');

 private static NativeResult<NativeSchemaAssembly> AssembleCatalogCore(string rootDocumentUri,IReadOnlyDictionary<string,string> schemaDocuments,CancellationToken token,bool allowImports)
 {
  try
  {
   token.ThrowIfCancellationRequested();Require(schemaDocuments.Count is >=1 and <=8,"Closed schema catalog capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
   Uri Identifier(string text)
   {
    Require(text.Length<=1024 && Uri.TryCreate(text,UriKind.Absolute,out var candidate) && candidate.Fragment.Length==0,"Absolute fragment-free schema identifier required.",NativeDecimalUnsupportedReason.DeclarationShape);return new Uri(text,UriKind.Absolute);
   }
   var rootId=Identifier(rootDocumentUri).AbsoluteUri;var catalog=new Dictionary<string,string>(StringComparer.Ordinal);var total=0;
   foreach(var pair in schemaDocuments)
   {
    token.ThrowIfCancellationRequested();ArgumentNullException.ThrowIfNull(pair.Key);ArgumentNullException.ThrowIfNull(pair.Value);var id=Identifier(pair.Key).AbsoluteUri;Require(pair.Value.Length<=32768,"Schema document character ceiling exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);var bytes=Utf8.GetByteCount(pair.Value);Require(bytes<=32768,"Schema document byte ceiling exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);total+=bytes;Require(total<=65536 && catalog.Count<8,"Closed schema catalog byte/count ceiling exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);Require(catalog.TryAdd(id,pair.Value),"Duplicate canonical schema document identifier.",NativeDecimalUnsupportedReason.DeclarationShape);
   }
   var seen=new HashSet<(string SourceUri,string EffectiveNamespace)>();var origins = ImmutableDictionary.CreateBuilder<XName, NativeChameleonOrigin>();var projectedBases=new HashSet<XName>();
   var elementOrigins = ImmutableDictionary.CreateBuilder<XName, NativeChameleonOrigin>();
   var complexTypeOrigins = ImmutableDictionary.CreateBuilder<XName, NativeChameleonOrigin>();
   var attributeGroupOrigins = ImmutableDictionary.CreateBuilder<XName, NativeChameleonOrigin>();
   var notationBases = new HashSet<XName>();
   string? choiceAttributeLibrary = null;
   var directAttributeImports = new HashSet<string>(StringComparer.Ordinal);
   var namedAttributeEntry = false;
   var importedElementNames = new HashSet<XName>();
   XName? importedUnique = null, importedSingleton = null;
   string? companionNamespace = null;
   string? notationNamespace = null;
   XName? chainedDerived = null, chainedBase = null;
   var directElementImports = new HashSet<string>(StringComparer.Ordinal);
   var derivedEnumerationSources = new List<(XElement Original, XElement Projected)>();
   var attributeOrigins = ImmutableDictionary.CreateBuilder<XName, NativeChameleonOrigin>();var parsed=new Dictionary<string,XElement>(StringComparer.Ordinal);var namespaces=ImmutableDictionary.CreateBuilder<int,string>();XElement? aggregate=null;string? target=null;string? elementForm=null;string? attributeForm=null;string? assertionNamespace=null;
   var blockDefault = NativeElementBlock.None;
   NativeRedefinedComplexBase? redefinedBase = null;
   ScalarOverride? scalarOverride = null;
   var projectedMetadata = new HashSet<string>(StringComparer.Ordinal);
   void Visit(string id,string? expectedNamespace,bool simpleOnly,bool importReference,bool projectedInclude = false, Dictionary<(XName Kind, string Name), XElement>? replacements = null, CatalogRedefinition? incomingRedefinition = null)
   {
    var projectedIncludeEdge = allowImports && !importReference && expectedNamespace is { Length: > 0 } &&
        replacements is null && incomingRedefinition is null;
    token.ThrowIfCancellationRequested();if(!parsed.TryGetValue(id,out var source))
    {
     Require(catalog.TryGetValue(id,out var text),"Schema document is absent from the closed catalog.",NativeDecimalUnsupportedReason.DeclarationShape);source=Parse(text!,32768,token).Root!;
     var contentId = allowImports && catalog.Count == 1 ? SimpleContentIdCandidate(source) : null;
     if (allowImports)
     {
      var ordinal = 0;
      foreach (var child in source.Elements())
       child.AddAnnotation(new OriginalSchemaOrdinal(ordinal++));
      PrepareConditionalInclusion(source, token);
     }
     PrepareSchemaAnnotations(source,token,contentId);Require(source.Name==Xs+"schema","Schema root namespace is unsupported.",NativeDecimalUnsupportedReason.DeclarationShape);
     // Without composition the aggregate retains the entry's own namespace and component scope.
     if (allowImports && id == rootId && source.Attribute("defaultAttributes") is not null &&
         source.Elements().Any(e => e.Name == Xs + "override" || e.Name == Xs + "redefine"))
      redefinedBase = ReadXmlDefaults(source);
     if (allowImports && id == rootId) PrepareRepeatedChoiceMetadata(source);
     if (allowImports && id == rootId) PrepareBuiltinAttributeLibrary(source);
     if (projectedIncludeEdge && PrepareProjectedRestrictionMetadata(source))
         projectedMetadata.Add(id);
     var standalone = allowImports && id == rootId && source.Attribute("defaultAttributes") is not null &&
         !source.Elements().Any(IsCatalogComposition);
     var allowEntryDefault = standalone || (allowImports && id == rootId && !source.Elements(Xs + "include").Any() &&
         source.Elements(Xs + "import").Any());
     Attributes(source, allowEntryDefault
         ? ["version", "xpathDefaultNamespace", "targetNamespace", "elementFormDefault", "attributeFormDefault", "blockDefault", "defaultAttributes"]
         : ["version", "xpathDefaultNamespace", "targetNamespace", "elementFormDefault", "attributeFormDefault", "blockDefault"]);
     if (source.Attribute("defaultAttributes") is { } defaultGroup)
     {
      var name = ReadDefaultAttributeGroupName(source, defaultGroup);
      if (standalone)
       Require(name.NamespaceName == TargetNamespace(source, true),
           "Standalone entry default must refer to a local group.", NativeDecimalUnsupportedReason.DeclarationShape);
      else
       Require(name.NamespaceName.Length != 0 && source.Elements(Xs + "import").Any(e =>
           Collapse((string?)e.Attribute("namespace") ?? "") == name.NamespaceName),
           "Catalog entry default must refer to a directly imported group.", NativeDecimalUnsupportedReason.DeclarationShape);
     }
     Require(source.Attribute("version") is null || (string?)source.Attribute("version")=="1.1","Only schema version1.1 is admitted.",NativeDecimalUnsupportedReason.DeclarationShape);parsed.Add(id,source);
    }
    if (allowImports && id == rootId && ComposeXmlGroup(source, id, catalog, namespaces, token) is { } composed)
    {
     aggregate = composed;
     return;
    }
    var sourceNamespace = TargetNamespace(source, true);
    var chameleon = allowImports && !importReference && sourceNamespace.Length == 0 && expectedNamespace is { Length: > 0 };
    // A cached source may later be visited through a different catalog edge.
    Require(projectedIncludeEdge || !projectedMetadata.Contains(id), "Library metadata requires a projected include.",
        NativeDecimalUnsupportedReason.DeclarationShape);
    var ns = chameleon ? expectedNamespace! : sourceNamespace;
    var sourceBlockDefault = ReadSchemaBlockDefault(source);
    var ef=Form(source,"elementFormDefault","unqualified");var af=Form(source,"attributeFormDefault","unqualified");var ax=AssertionNamespace(source,ns,"");
    if(expectedNamespace is not null){if(!importReference)Require(ns.Length!=0 || expectedNamespace.Length==0,"Chameleon include conversion is outside this profile.",NativeDecimalUnsupportedReason.DeclarationShape);Check(ns==expectedNamespace,"Catalog source targetNamespace differs from its reference.");}
    Require(!projectedInclude || chameleon, "Projected libraries can include only no-namespace sources.", NativeDecimalUnsupportedReason.DeclarationShape);
    // Processing configuration is fixed for the lifetime of this catalog invocation.
    if (!seen.Add((id, ns)))
    {
     Require(incomingRedefinition is null, "Circular redefine is outside the profile.",
         NativeDecimalUnsupportedReason.DeclarationShape);
     return;
    }
    if(aggregate is null){aggregate=new XElement(source.Name,source.Attributes());target=ns;elementForm=ef;attributeForm=af;assertionNamespace=ax;blockDefault=sourceBlockDefault;}
    else if(!simpleOnly && !chameleon)
    {
     Require(ef==elementForm && af==attributeForm && ax==assertionNamespace,"Per-source form/assertion contexts differ.",NativeDecimalUnsupportedReason.DeclarationShape);
     Require(sourceBlockDefault==blockDefault,"Per-source block defaults differ.",NativeDecimalUnsupportedReason.DeclarationShape);
    }
    var recursiveChameleon = chameleon && ns == target && sourceBlockDefault == blockDefault &&
        ReadChameleonRecursiveGroup(source, "") is not null;
    var members=Elements(source);var references=new List<(string Id,string Namespace,bool SimpleOnly,bool Import,bool ProjectedInclude,Dictionary<(XName Kind, string Name), XElement>? Replacements,CatalogRedefinition? Redefinition)>();
    if (allowImports && id == rootId) scalarOverride = ReadScalarOverride(source, ns);
    var scalarLibrary = importReference && scalarOverride?.Element is not null;
    if (scalarLibrary) ValidateScalarLibrary(scalarOverride!, source, ns);
    if (scalarOverride is not null && replacements is not null)
    {
     Require(!chameleon && members.Count == 1 && members[0].Name == Xs + "complexType",
         "A scalar replacement requires a single original named type.");
     Check(Name(members[0]) == Name(scalarOverride.Replacement), "Scalar replacement target is missing.");
    }
    if (id != rootId && redefinedBase is NativeXmlAttributeDefaults scope)
    {
     Attributes(source);
     Require(members.Count is >= 1 and <= 8 && members.All(e => e.Name == Xs + "complexType") &&
         members.Count(e => Name(e) == scope.Name.LocalName) == 1,
         "XML defaults require a closed target with one matching named type.");
     foreach (var member in members)
     {
      var basisWildcard = CheckEmptyXmlType(member, scope.Redefine && Name(member) == scope.Name.LocalName);
      if (basisWildcard is not null) redefinedBase = scope with { Basis = basisWildcard };
     }
    }
    if (replacements is not null)
    {
     if (replacements.Count == 1 && replacements.Values.Single().Name == Xs + "group")
      Require(members is [var model] && model.Name == Xs + "group" &&
          replacements.ContainsKey((model.Name, Name(model))),
          "Expected a sole matching model group in the target.", NativeDecimalUnsupportedReason.DeclarationShape);
     if (replacements.Count == 1 && replacements.Values.Single().Name == Xs + "attributeGroup")
     {
      Require(members is [var group] && group.Name == Xs + "attributeGroup" && Elements(group).Count == 0,
          "The recursive override target must contain one empty group.");
      Attributes(members[0], "name");
      Check(replacements.ContainsKey((members[0].Name, Name(members[0]))), "Missing original group.");
     }
     if (replacements.Count == 1 && replacements.Values.Single().Name == Xs + "attribute")
      Require(members.Count(member => member.Name == Xs + "attribute" &&
          replacements.ContainsKey((member.Name, Name(member)))) == 1,
          "Date override requires one matching global attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
     if (replacements.Count == 1 && replacements.Values.Single() is { } typeReplacement &&
         typeReplacement.Name == Xs + "simpleType" && typeReplacement.Element(Xs + "restriction") is { } dateRestriction &&
         ResolveTypeName(dateRestriction, "base") == Xs + "date")
      Require(members.Count(member => member.Name == Xs + "simpleType" &&
          Name(member) == Name(typeReplacement)) == 1,
          "Date override requires one matching simple type.", NativeDecimalUnsupportedReason.DeclarationShape);
     var dateOverride = replacements.Count == 1 && replacements.Values.Single() is { } candidate &&
         candidate.Name == Xs + "element" && candidate.Attribute("type") is not null &&
         ResolveTypeName(candidate) == Xs + "date";
     if (dateOverride)
     {
      Require(members.Count(member => member.Name == Xs + "element" &&
          replacements.ContainsKey((member.Name, Name(member)))) == 1,
          "Date override requires one matching target element.", NativeDecimalUnsupportedReason.DeclarationShape);
      if (chameleon)
       Require(ns == target && sourceBlockDefault == blockDefault && members.All(m => m.Name == Xs + "element"),
           "Projected date overrides require an element-only target.", NativeDecimalUnsupportedReason.DeclarationShape);
      // An empty return to the sole entry directive contributes no new components.
      if (!chameleon && members.Where(IsCatalogComposition).ToArray() is [var back] &&
          back.Name == Xs + "override" && Elements(back).Count == 0 &&
          Elements(parsed[rootId]) is [var forward] && forward.Name == Xs + "override")
      {
       Attributes(back, "schemaLocation");
       var location = Collapse((string?)back.Attribute("schemaLocation") ?? "");
       Require(location.Length is > 0 and <= 1024 && Uri.TryCreate(new Uri(id), location, out var destination) &&
           destination.Fragment.Length == 0 && destination.AbsoluteUri == rootId,
           "Empty override must return to the entry.", NativeDecimalUnsupportedReason.DeclarationShape);
       members.Remove(back);
      }
     }
     Require((!chameleon || dateOverride) && members.All(member => !IsCatalogComposition(member)),
         "An override target must be a same-namespace source without composition directives.",
         NativeDecimalUnsupportedReason.DeclarationShape);
     for (var index = 0; index < members.Count; index++)
     {
      var member = members[index];
      if (member.Attribute("name") is not null && replacements.TryGetValue((member.Name, Name(member)), out var replacement))
       members[index] = replacement;
     }
    }
    XElement? strictRestrictionImport = null;
    if (allowImports && id == rootId && catalog.Count == 2)
    {
     importedUnique = ImportedUniqueField(source);
     importedSingleton = ImportedSingletonElement(source);
     companionNamespace = ImportedCompanionNamespace(source);
    }
    if (allowImports && id == rootId && catalog.Count <= 2)
     notationNamespace = ImportedNotationNamespace(source);
    if (allowImports && id == rootId && catalog.Count == 3)
     chainedDerived = ChainedSequenceEntry(source);
    var chainedLibrary = simpleOnly && importReference && chainedDerived is not null;
    if (chainedLibrary)
    {
     var derived = ns == chainedDerived!.NamespaceName;
     var expectedType = derived ? chainedDerived : chainedBase!;
     var next = ReadChainedSequenceLibrary(source, expectedType, derived, target!);
     if (derived) chainedBase = next;
    }
    var notationLibrary = simpleOnly && importReference && ns == notationNamespace;
    if (notationLibrary)
    {
     var notations = members.Where(e => e.Name == Xs + "notation").ToArray();
     Require(members.Count - notations.Length <= 1, "A notation library admits at most one companion.",
         NativeDecimalUnsupportedReason.DeclarationShape);
     Check(notations.Select(e => Name(e)).Distinct(StringComparer.Ordinal).Count() == notations.Length,
         "Duplicate imported notation.");
     Require(notations.Length <= 1, "Multiple foreign notations are outside the profile.",
         NativeDecimalUnsupportedReason.DeclarationShape);
     foreach (var item in members.Where(e => e.Name != Xs + "notation"))
     {
      Require(item.Name == Xs + "element" && Elements(item).Count == 0 &&
          item.Attribute("type") is not null && ResolveTypeName(item) == Xs + "string",
          "A notation companion must be a global string element.", NativeDecimalUnsupportedReason.DeclarationShape);
      Attributes(item, "name", "type");
     }
     Check(notations.Length == 1, "Imported NOTATION enumeration has no declared notation.");
    }
    var companionLibrary = simpleOnly && importReference && ns == companionNamespace &&
        members is [var companion] && companion.Name == Xs + "element" && !companion.HasElements &&
        companion.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name");
    var singletonLibrary = simpleOnly && importReference && importedSingleton is not null && ns == importedSingleton.NamespaceName;
    if (singletonLibrary)
    {
     Require(members is [var declaration] && declaration.Name == Xs + "element" && Elements(declaration).Count == 0,
         "A singleton import requires one bare global element.", NativeDecimalUnsupportedReason.DeclarationShape);
     Attributes(members[0], "name");
     Check(Name(members[0]) == importedSingleton!.LocalName, "Imported singleton element is undeclared.");
    }
    var uniqueLibrary = simpleOnly && importReference && importedUnique is not null && ns == importedUnique.NamespaceName;
    if (uniqueLibrary)
    {
     Require(members is [var item] && item.Name == Xs + "element" && Elements(item).Count == 0 &&
         item.Attribute("type") is not null && ResolveTypeName(item) == Xs + "string",
         "Imported unique field requires a single global string declaration.", NativeDecimalUnsupportedReason.DeclarationShape);
     Attributes(members[0], "name", "type");
     Check(Name(members[0]) == importedUnique!.LocalName, "Imported unique field is undeclared.");
    }
    var elementLibrary = simpleOnly && importReference && directElementImports.Contains(id);
    if (elementLibrary)
    {
     Require(members.Count is >= 1 and <= 8 && members.All(e => e.Name == Xs + "element" && Elements(e).Count == 0),
         "Strict wildcard imports require bare global elements.", NativeDecimalUnsupportedReason.DeclarationShape);
     foreach (var global in members)
     {
      Attributes(global, "name", "type");
      Check(importedElementNames.Add(XName.Get(Name(global), ns)), "Duplicate imported global element.");
      Require(global.Attribute("type") is null || ResolveTypeName(global) == Xs + "string",
          "Imported wildcard elements require implicit anyType or original string bindings.",
          NativeDecimalUnsupportedReason.ValueType);
     }
    }
    else if (!notationLibrary && !singletonLibrary && !companionLibrary && !uniqueLibrary && simpleOnly && importReference && catalog.Count == 2 && ns != target)
    {
     if (ns.Length != 0)
      strictRestrictionImport = FindStrictRestrictionImportTarget(parsed[rootId], source, ns);
     else
     {
      var reference = FindNoNamespaceRestrictionReference(parsed[rootId]);
      Require(reference is not null && members is [var global] && global.Name == Xs + "element" &&
          Name(global) == reference.LocalName && Elements(global).Count == 0 &&
          global.Attributes().All(attribute => attribute.IsNamespaceDeclaration || attribute.Name == "name") &&
          source.Attributes().All(attribute => attribute.IsNamespaceDeclaration),
          "No-namespace wildcard restriction requires only its original bare imported global.",
          NativeDecimalUnsupportedReason.DeclarationShape);
      strictRestrictionImport = members[0];
     }
    }
    var choiceLibrary = simpleOnly && importReference && catalog.Count == 2 && ns.Length != 0 && ns != target &&
        strictRestrictionImport is null && members.Count is 1 or 3 &&
        members.Count(m => m.Name == Xs + "group" && Elements(m) is [var choice] &&
            choice.Name == Xs + "choice" && Elements(choice) is [var left, var right] &&
            left.Attribute("type") is not null && right.Attribute("type") is not null) == 1 &&
        (members.Count == 1 || members.Count(m => m.Name == Xs + "complexType") == 1 &&
            members.Count(m => m.Name == Xs + "element") == 1) &&
        ef == "unqualified" && elementForm == ef && sourceBlockDefault == blockDefault &&
        parsed[rootId].Elements().Count(IsCatalogComposition) == 1 &&
        parsed[rootId].Elements(Xs + "import").Count() == 1;
    var choiceImport = allowImports && id == rootId && catalog.Count == 2 &&
        members.Count(IsCatalogComposition) == 1 && source.Element(Xs + "import") is not null
        ? ChoiceAttributeNamespace(source) : null;
    if (allowImports && id == rootId && catalog.Count == 3)
     namedAttributeEntry = IsNamedAttributeImportEntry(source);
    var attributeEntry = allowImports && id == rootId && (namedAttributeEntry || IsAttributeImportEntry(source));
    var wildcardImport = allowImports && id == rootId ? StrictImportNamespace(source) : null;
    var attributeLibrary = directAttributeImports.Contains(id) && simpleOnly && importReference && ns != target &&
        members.Count != 0 && members.All(m => m.Name == Xs + "attribute");
    if (namedAttributeEntry && importReference)
     Require(attributeLibrary, "Named wildcard imports require global attribute libraries.",
         NativeDecimalUnsupportedReason.DeclarationShape);
    if (id == choiceAttributeLibrary)
     Require(attributeLibrary, "A choice import must supply only global attributes.",
         NativeDecimalUnsupportedReason.DeclarationShape);
    if (attributeLibrary)
    {
     foreach (var attribute in members)
     {
      Attributes(attribute, "name", "type");
      if (id == choiceAttributeLibrary)
      {
       var declared = attribute.Attribute("type") is null ? null : ResolveTypeName(attribute);
       Require(Elements(attribute).Count == 0 && (declared is null || declared == Xs + "string" ||
           declared == Xs + "integer"), "Unsupported imported choice attribute type.",
           NativeDecimalUnsupportedReason.DeclarationShape);
       continue;
      }
      // Resolve before copying the component under the entry's namespace bindings.
      Require(Elements(attribute).Count == 0 && attribute.Attribute("type") is not null &&
          ResolveTypeName(attribute) == Xs + "integer", "Imported attributes require a direct integer type.",
          NativeDecimalUnsupportedReason.DeclarationShape);
     }
    }
    else if (choiceLibrary)
    {
     // Resolve QNames before the entry's default namespace and prefixes are in scope.
     foreach (var component in source.Descendants())
     {
      if (component.Name == Xs + "element" && component.Attribute("type") is not null)
       Require(ResolveTypeName(component).NamespaceName == (component.Parent == source ? ns : Xs.NamespaceName),
           "Imported choice types require original namespace bindings.", NativeDecimalUnsupportedReason.Namespace);
      if (component.Name == Xs + "group" && component.Attribute("ref") is not null)
       Require(AttributeReferenceName(component).NamespaceName == ns,
           "Imported choice references must be local to the library.", NativeDecimalUnsupportedReason.Namespace);
     }
    }
    else if (!chainedLibrary && !notationLibrary && !singletonLibrary && !companionLibrary && !uniqueLibrary && importReference && ns.Length != 0) NamespaceUri(ns);
    var reciprocalLeafChoiceLibrary = simpleOnly && importReference && catalog.Count == 2 && ns != target &&
        strictRestrictionImport is null && AdmitsReciprocalLeafChoiceLibrary(parsed[rootId], source, new Uri(id), rootId);
    if (strictRestrictionImport is not null) members = [strictRestrictionImport];
    var redefinition = incomingRedefinition?.Declaration;
    var chainedIntegerRedefine = redefinition?.Name == Xs + "simpleType" && !IsStringMinLengthRedefinition(redefinition) &&
        incomingRedefinition!.OuterIntegerRestriction is null &&
        members.Where(IsCatalogComposition).ToArray() is [var inner] && inner.Name == Xs + "redefine" &&
        Elements(inner).Count != 0;
    if (chainedIntegerRedefine)
    {
     Require(!chameleon && members.All(member => member.Name != Xs + "simpleType" ||
         Name(member) != Name(redefinition!)),
         "The middle integer redefine source cannot also declare the redefined name.",
         NativeDecimalUnsupportedReason.DeclarationShape);
    }
    else if (redefinition?.Name == Xs + "attributeGroup" && Elements(redefinition).Count == 1)
    {
     // An identity redefine retains the source declaration and its projection coordinates.
     if (ns.Length == 0 && !chameleon)
     {
      Require(!members.Any(IsCatalogComposition), "Identity redefine requires a leaf catalog document.",
          NativeDecimalUnsupportedReason.DeclarationShape);
      Check(members.Count(m => m.Name == Xs + "attributeGroup" && Name(m) == Name(redefinition)) == 1,
          "Identity redefine requires its original group.");
     }
     else Require(chameleon && members is [var group] && group.Name == Xs + "attributeGroup" &&
         Name(group) == Name(redefinition) && IsFixedIntegerGroup(Elements(group), af),
         "Self-only redefine requires one matching chameleon fixed integer group.",
         NativeDecimalUnsupportedReason.DeclarationShape);
    }
    else if (redefinition is not null)
    {
     Require(!chameleon && members.All(member => !IsCatalogComposition(member)),
         "A redefine target must be a same-namespace source without composition directives.",
         NativeDecimalUnsupportedReason.DeclarationShape);
     var name = Name(redefinition);
     var originals = members.Where(member => member.Name == redefinition.Name && Name(member) == name).ToArray();
     Check(originals.Length == 1, "Redefine must identify one original declaration of the same kind.");
     var basis = originals[0];
     if (redefinition.Name == Xs + "group")
     {
      Require(ns.Length == 0 && members.Count == 1, "Expected one no-namespace model group.",
          NativeDecimalUnsupportedReason.DeclarationShape);
      var originalName = SingletonGroupElement(basis, "all");
      var replacementName = SingletonGroupElement(redefinition, "choice");
      Check(originalName == replacementName, "A singleton restriction cannot change the accepted element name.");
      // Both particles require exactly the same one element. Lower only the projected copy.
      redefinition.Element(Xs + "choice")!.Name = Xs + "sequence";
     }
     else if (redefinition.Name == Xs + "attributeGroup")
      BindOriginalRedefinedAttributeUses(redefinition, basis, XName.Get(name, ns));
     else if (redefinition.Name == Xs + "simpleType")
     {
      if (IsStringMinLengthRedefinition(redefinition))
       BindOriginalRedefinedStringBase(redefinition, basis);
      else
      {
       BindOriginalRedefinedIntegerBase(redefinition, basis);
       if (incomingRedefinition!.OuterIntegerRestriction is { } outer)
       {
        BindAnonymousRedefineBase(outer, redefinition);
        redefinition = outer;
       }
      }
     }
     else if (redefinedBase is NativeXmlAttributeDefaults xml)
      Require(xml is { Redefine: true, Basis: not null } && xml.Name == XName.Get(name, ns),
          "XML restriction requires its original foreign wildcard.");
     else if (ns.Length == 0 && MixedRowExtension(redefinition) is not null)
     {
      var required = RequiredStringBase(basis);
      Require(members.Count == 1 && source.Attribute("finalDefault") is null &&
          source.Attribute("defaultAttributes") is null && required is not null,
          "The mixed row must extend one required string.", NativeDecimalUnsupportedReason.DeclarationShape);
      redefinedBase = new NativeRedefinedStringBase(XName.Get(name), CopyRedefineComponent(required!));
     }
     else if (ns.Length == 0 && StringRowExtension(redefinition) is not null)
     {
      var prefix = OptionalStringBase(basis);
      Require(members.Count == 1 && source.Attribute("finalDefault") is null &&
          source.Attribute("defaultAttributes") is null && prefix is not null,
          "The original string type must contain one optional local string.", NativeDecimalUnsupportedReason.DeclarationShape);
      redefinedBase = new NativeRedefinedStringBase(XName.Get(name), CopyRedefineComponent(prefix!));
     }
     else if (NamedProhibitedAttributeRestriction(redefinition) is not null)
     {
      Attributes(basis, "name");
      var uses = Elements(basis);
      Require(ns.Length == 0 && source.Attribute("defaultAttributes") is null &&
          source.Attribute("finalDefault") is null && uses is [{ } attribute] && attribute.Name == Xs + "attribute",
          "Redefined attribute restriction requires a no-namespace empty base with one local attribute.",
          NativeDecimalUnsupportedReason.DeclarationShape);
      var originalUse = uses[0];
      Attributes(originalUse, "name", "type", "use", "form");
      Require(originalUse.Attribute("name") is not null && Elements(originalUse).Count == 0 &&
          Form(originalUse, "form", af) == "unqualified" && ResolveTypeName(originalUse, "type") == Xs + "string",
          "Redefined attribute restriction requires a bare unqualified string attribute.",
          NativeDecimalUnsupportedReason.Attributes);
      redefinedBase = new NativeRedefinedAttributeBase(XName.Get(name), CopyRedefineComponent(originalUse));
     }
     else
      redefinedBase = new NativeRedefinedInterleaveBase(XName.Get(name, ns), CompileNamedEmptyInterleave(basis, ns));
     members[members.IndexOf(basis)] = redefinition;
    }
    var sourceDefault = allowImports ? ReadCatalogDefaultOpenContent(members, ns, chameleon || simpleOnly || importReference) : null;
    var pairedGroup = id == rootId && ns.Length == 0 ? PairedAttributeGroup(members) : null;
    foreach(var member in members)
    {
     if (sourceDefault is not null && member.Name == Xs + "defaultOpenContent") continue;
     token.ThrowIfCancellationRequested();var include=member.Name==Xs+"include";var import=member.Name==Xs+"import";
     var redefine = allowImports && member.Name == Xs + "redefine";
     var directOverride = allowImports && member.Name == Xs + "override";
     if(include || import && allowImports || redefine || directOverride)
     {
      var allowStrictChoiceIncludeId = include && source.Elements(Xs + "element").Any(element => FindStrictCatalogChoice(element) is not null);
      Attributes(member, import ? ["namespace", "schemaLocation"] : allowStrictChoiceIncludeId ? ["schemaLocation", "id"] : ["schemaLocation"]);
      if (include && member.Attribute("id") is { } includeId)
       Check(IsLocalIdentityName(Collapse(includeId.Value)), "Invalid include ID.");
      var expected = ns;
      var suppliedLocation = member.Attribute("schemaLocation");
      if (import)
      {
       var importNamespace = member.Attribute("namespace");
       if (importNamespace is null)
       {
        Require(wildcardImport is not null || id == rootId && catalog.Count == 2 && FindNoNamespaceRestrictionReference(source) is not null,
            "No-namespace imports are outside this profile.", NativeDecimalUnsupportedReason.Namespace);
        expected = "";
       }
       else
       {
        expected = Collapse(importNamespace.Value);
        Require(expected.Length != 0, "No-namespace imports are outside this profile.", NativeDecimalUnsupportedReason.Namespace);
        NamespaceUri(expected, allowRelative: true);
       }
       Check(expected != ns, "A schema cannot import its own target namespace.");
       Require(!chameleon, "Imports from projected libraries are outside this experiment.", NativeDecimalUnsupportedReason.DeclarationShape);
       if (suppliedLocation is null)
       {
        Require(id == rootId && catalog.Count == 1 && members.All(e =>
            (e.Name == Xs + "import" && e.Attribute("schemaLocation") is null) ||
            (e.Name == Xs + "element" && e.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
                Elements(e).Count == 0)),
            "Closed import requires a catalog location when components may be referenced.", NativeDecimalUnsupportedReason.DeclarationShape);
        Require(Elements(member).Count == 0, "Composition metadata is outside this profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        continue;
       }
      }
      else Check(suppliedLocation is not null, $"{member.Name.LocalName} requires schemaLocation.");
      Dictionary<(XName Kind, string Name), XElement>? nextReplacements = null;
      CatalogRedefinition? nextRedefinition = null;
      if (directOverride)
      {
       Require(id == rootId && (scalarOverride is not null || members.Count(IsCatalogComposition) == 1),
           "Override requires a single composition directive on the entry schema.", NativeDecimalUnsupportedReason.DeclarationShape);
       nextReplacements = scalarOverride is null ? ReadDirectOverrideReplacements(member, ns, token) :
           new() { [(Xs + "complexType", Name(scalarOverride.Replacement))] = scalarOverride.Replacement };
      }
      else if (redefine && Elements(member).Count != 0)
      {
       var paired = pairedGroup is not null;
       Require(paired || (id == rootId || chainedIntegerRedefine) && members.Count(IsCatalogComposition) == 1,
           "Nonempty redefine requires one directive in the entry or middle integer schema.", NativeDecimalUnsupportedReason.DeclarationShape);
       var declarations = Elements(member);
       Require(declarations.Count == 1, "Redefine requires exactly one supported declaration.",
           NativeDecimalUnsupportedReason.DeclarationShape);
       var declaration = declarations[0];
       if (chainedIntegerRedefine)
        Require(declaration.Name == Xs + "simpleType" && Name(declaration) == Name(redefinition!),
            "Chained integer redefine requires the same named simple type at both levels.",
            NativeDecimalUnsupportedReason.DeclarationShape);
       if (declaration.Name == Xs + "group")
       {
        Require(ns.Length == 0 && !paired, "Expected a no-namespace singleton group restriction.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        SingletonGroupElement(declaration, "choice");
       }
       else if (declaration.Name == Xs + "attributeGroup")
        ValidateAttributeGroupRedefinition(declaration, members, ns, paired);
       else if (declaration.Name == Xs + "simpleType")
       {
        var stringRedefinition = IsStringMinLengthRedefinition(declaration);
        Require(!stringRedefinition || !chainedIntegerRedefine,
            "Chained string redefine is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        var restriction = stringRedefinition ? ReadStringMinLengthRedefinition(declaration) :
            ReadIntegerEnumerationRestriction(declaration);
        Require(ResolveTypeName(restriction, "base") == XName.Get(Name(declaration), ns),
            "Simple-type redefine must name its original type as the base.", NativeDecimalUnsupportedReason.DeclarationShape);
       }
       else
       {
        var restriction = (ns.Length == 0 && sourceDefault is null ? StringRowExtension(declaration) ?? MixedRowExtension(declaration) : null) ??
            ReadEmptyComplexContentRestriction(declaration) ??
            (ns.Length == 0 ? NamedProhibitedAttributeRestriction(declaration)?.Parent : null);
        Require(declaration.Name == Xs + "complexType" && restriction is not null &&
            ResolveTypeName(restriction, "base") == XName.Get(Name(declaration), ns),
            "Redefine requires a bare restriction whose base names the original type.", NativeDecimalUnsupportedReason.DeclarationShape);
       }
       var projected = CopyRedefineComponent(declaration);
       if (sourceDefault is not null) ProjectCatalogDefaultOpenContent(projected, sourceDefault);
       nextRedefinition = new CatalogRedefinition(projected, chainedIntegerRedefine ? redefinition : null);
      }
      else Require(Elements(member).Count == 0, "Composition metadata is outside this profile.", NativeDecimalUnsupportedReason.DeclarationShape);
      var location = Collapse(suppliedLocation!.Value);
      var baseUri = new Uri(id, UriKind.Absolute);
      Require(location.Length is > 0 and <= 1024 && Uri.TryCreate(baseUri, location, out var resolved) &&
          resolved.IsAbsoluteUri && resolved.Fragment.Length == 0,
          "Composition URI is outside the closed catalog profile.", NativeDecimalUnsupportedReason.DeclarationShape);
      var referenceId = Identifier(new Uri(baseUri, location).AbsoluteUri).AbsoluteUri;
      if (directOverride || nextRedefinition is not null)
       Require(referenceId != id && catalog.ContainsKey(referenceId),
           "Override or nonempty redefine requires a distinct target present in the closed catalog.", NativeDecimalUnsupportedReason.DeclarationShape);
      if (import)
      {
       if (scalarOverride is not null)
        Require(catalog.ContainsKey(referenceId), "Scalar override import is absent from the closed catalog.");
       if (wildcardImport is not null)
       {
        Require((expected.Length == 0 || expected == wildcardImport) && catalog.ContainsKey(referenceId),
            "Strict wildcard requires matching supplied libraries.", NativeDecimalUnsupportedReason.DeclarationShape);
        directElementImports.Add(referenceId);
       }
       var attributeImport = (attributeEntry || choiceImport == expected) && IsAttributeImportNamespace(expected);
       if (choiceImport == expected && attributeImport) choiceAttributeLibrary = referenceId;
       if (attributeImport)
       {
        directAttributeImports.Add(referenceId);
        Require(catalog.ContainsKey(referenceId), "Attribute import is absent from the closed catalog.",
            NativeDecimalUnsupportedReason.DeclarationShape);
       }
       if (chainedDerived is not null)
        Require(catalog.ContainsKey(referenceId) && referenceId != rootId && referenceId != id,
            "Chained import requires a distinct supplied document.", NativeDecimalUnsupportedReason.DeclarationShape);
       if (notationNamespace is not null)
        Require(catalog.ContainsKey(referenceId), "Notation library is missing.", NativeDecimalUnsupportedReason.DeclarationShape);
       if (importedSingleton is not null)
        Require(catalog.ContainsKey(referenceId), "Singleton import is missing.", NativeDecimalUnsupportedReason.DeclarationShape);
       if (importedUnique is not null)
        Require(catalog.ContainsKey(referenceId), "Unique field import is missing.", NativeDecimalUnsupportedReason.DeclarationShape);
       if (!catalog.ContainsKey(referenceId) && !Uri.TryCreate(expected, UriKind.Absolute, out _)) continue;
       if (chainedDerived is null && notationNamespace is null && importedSingleton is null && importedUnique is null && !attributeImport && expected.Length != 0 && !(id == rootId && catalog.Count == 2 && referenceId != id &&
           expected.Length <= 256 && char.IsAsciiLetter(expected[0]) &&
           expected.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.') &&
           source.Descendants(Xs + "group").Any(g => g.Attribute("ref") is not null &&
               AttributeReferenceName(g).NamespaceName == expected)))
        NamespaceUri(expected);
      }
      else if (allowImports && !catalog.ContainsKey(referenceId)) continue;
      references.Add((referenceId, expected, simpleOnly || import, import, chameleon, nextReplacements, nextRedefinition));
      continue;
     }
     if (simpleOnly && !chainedLibrary && !notationLibrary && !singletonLibrary && !companionLibrary && !uniqueLibrary && !elementLibrary && !attributeLibrary && !choiceLibrary && !scalarLibrary && !reciprocalLeafChoiceLibrary && member != strictRestrictionImport && member.Name != Xs + "simpleType")
     {
      Require(!chameleon && (member.Name == Xs + "attributeGroup" ||
          member.Name == Xs + "complexType" && Elements(member).Count == 0),
          "Foreign component is outside the closed import profile.", NativeDecimalUnsupportedReason.DeclarationShape);
      Attributes(member, "name");
     }
     if (HasTypedSelfConstraint(member))
     {
      _ = ResolveTypeName(member);
      if (member.Element(Xs + "keyref") is { } selfReference)
       _ = ResolveTypeName(selfReference, "refer");
     }
     var rootConstraints = RootIdentityConstraints(member);
     var stringIdentityPair = rootConstraints is [_, var pairedReference] && pairedReference.Name == Xs + "keyref";
     var scalarSelfKey = stringIdentityPair && member.Element(Xs + "complexType") is { } rootComplex &&
         HasScalarSelfKeySequence(rootComplex);
     var contentSelfKey = stringIdentityPair && member.Element(Xs + "complexType") is { } contentOwner &&
         RepeatedStringContent(contentOwner) is not null;
     foreach (var constraint in rootConstraints)
     {
      if (member.Element(Xs + "complexType") is { } scalarOwner && IsScalarPair(scalarOwner))
      {
       Require(id == rootId && !source.Elements().Any(IsCatalogComposition) &&
           source.Attribute("xpathDefaultNamespace") is null, "Scalar pairs require a standalone entry.");
       _ = ScalarSelector(constraint);
       if (constraint.Name == Xs + "keyref") _ = ResolveTypeName(constraint, "refer");
       continue;
      }
      if (id == rootId && LocalStringUniqueChild(member, constraint) is not null)
       continue;
      if (RepeatedIdentityShape(source) is not null)
      {
       Require(id == rootId && !source.Elements().Any(IsCatalogComposition),
           "Repeated identity tables require a standalone entry.");
       continue;
      }
      if (stringIdentityPair && member.Element(Xs + "complexType") is { } ownerType && IsDurationPair(ownerType))
      {
       Require(id == rootId && !source.Elements().Any(IsCatalogComposition),
           "Duration references require a standalone entry.", NativeDecimalUnsupportedReason.DeclarationShape);
       continue;
      }
      if (stringIdentityPair && member.Element(Xs + "complexType") is { } laxOwner &&
          IsNestedLaxIdentityOwner(laxOwner))
      {
       Require(source.Attribute("xpathDefaultNamespace") is null,
           "Nested lax identity requires the default local XPath namespace.", NativeDecimalUnsupportedReason.DeclarationShape);
       _ = ReadNestedLaxIdentitySelector(constraint);
       continue;
      }
      var identityMembers = Elements(constraint);
      if (identityMembers.Count is not (2 or 3) || identityMembers[0].Name != Xs + "selector" ||
          identityMembers.Skip(1).Any(field => field.Name != Xs + "field")) continue;
      var isKeyReference = constraint.Name == Xs + "keyref";
      if (isKeyReference && constraint.Attribute("refer") is not null) _ = ResolveTypeName(constraint, "refer");
      var localOwner = ns.Length == 0 && rootConstraints.Length == 1
          ? member.Element(Xs + "complexType") : null;
      var localStringField = localOwner is not null && (IsLocalStringFieldConstraint(localOwner, constraint) ||
          importedUnique is not null && constraint.Name == Xs + "unique");
      var localSelfConstraint = localOwner is not null &&
          (IsLocalStringSelfConstraint(localOwner, constraint) || IsLocalTypedSelfUnique(localOwner, constraint));
      var localAttributeIdentity = localOwner is not null && (FindLocalAttributeIdentityParticle(localOwner, constraint) is not null ||
          constraint.Name == Xs + "key" && StringAttributeParticle(localOwner) is not null);
      var localTupleUnique = localOwner is not null && IsLocalTableTupleUnique(localOwner, constraint);
      if (stringIdentityPair || localStringField || localSelfConstraint || localAttributeIdentity || localTupleUnique)
      {
       Require(source.Attribute("xpathDefaultNamespace") is null,
           "The root string identity constraint requires local XPath defaults.", NativeDecimalUnsupportedReason.DeclarationShape);
       if (stringIdentityPair && member.Element(Xs + "complexType") is { } nestedPair && IsQualifiedNestedPair(nestedPair))
       {
        Require(id == rootId && !source.Elements().Any(IsCatalogComposition),
            "Qualified nested references require a standalone entry.", NativeDecimalUnsupportedReason.DeclarationShape);
        _ = ReadQualifiedAttributePath(constraint, isKeyReference);
        continue;
       }
       if (!(ns.Length == 0 && isKeyReference && IsNestedAttributeReference(constraint)))
        _ = ReadRootStringPath(identityMembers[0], allowDescendant: true, out _);
       foreach (var field in identityMembers.Skip(1))
        if (!(scalarSelfKey && isKeyReference && IsWildcardStringField(field, out _)) &&
            ((!scalarSelfKey && !contentSelfKey && !localSelfConstraint) || isKeyReference || !IsRootSelfField(field)))
         _ = ReadRootStringPath(field, allowDescendant: scalarSelfKey && isKeyReference, out _,
             allowNamedChild: scalarSelfKey && isKeyReference);
       continue;
      }
      if (member.Element(Xs + "complexType") is { } qualifiedOwner &&
          IsQualifiedTableIdentity(qualifiedOwner, constraint, ns))
      {
       Require(source.Attribute("xpathDefaultNamespace") is null,
           "The table identity constraint requires local XPath defaults.", NativeDecimalUnsupportedReason.DeclarationShape);
       if (identityMembers.Count == 3) _ = ReadQualifiedRowKey(constraint);
       else _ = ReadQualifiedTableIdentityField(constraint);
       continue;
      }
      if (member.Element(Xs + "complexType") is { } defaultKeyOwner &&
          IsSchemaDefaultIntegerKey(source, defaultKeyOwner, constraint, ns))
      {
       _ = ResolveSchemaDefaultIdentityStep(identityMembers[0], ns);
       _ = ResolveSchemaDefaultIdentityStep(identityMembers[1], ns);
       continue;
      }
      if (member.Element(Xs + "complexType") is { } unionOwner &&
          FindScalarChoiceUnionKey(unionOwner, constraint, ns) is not null)
      {
       Require(source.Attribute("xpathDefaultNamespace") is null,
           "Scalar choice key requires local XPath defaults.", NativeDecimalUnsupportedReason.DeclarationShape);
       _ = ReadScalarChoiceUnionSelector(constraint);
       continue;
      }
      if (localOwner is not null && FindLocalIntegerContentUniqueField(localOwner, constraint) is not null)
      {
       _ = ResolveSchemaDefaultIdentityStep(identityMembers[0], "");
       _ = ResolveSchemaDefaultIdentityStep(identityMembers[1], "");
       continue;
      }
      if (localOwner is not null && IsNestedMixedKey(localOwner, constraint))
      {
       _ = ReadRootStringPath(identityMembers[1], false, out _);
       continue;
      }
      var isKey = constraint.Name == Xs + "key" || isKeyReference;
      _ = ResolveIdentityConstraintName(identityMembers[0], isKey);
      if (isKey)
       foreach (var field in identityMembers.Skip(1))
        if (!Collapse((string?)field.Attribute("xpath") ?? "").StartsWith('@'))
         _ = ResolveIdentityConstraintName(field);
     }
     if (member.Name == Xs + "element")
     {
      if (member.Element(Xs + "complexType")?.Element(Xs + "sequence") is { } sequence &&
          Elements(sequence) is [var owner] && owner.Name == Xs + "element" &&
          Elements(owner) is [var inlineType, var outerKey] &&
          inlineType.Name == Xs + "complexType" && outerKey.Name == Xs + "key" &&
          Elements(outerKey) is [var selector, var field] &&
          selector.Name == Xs + "selector" && field.Name == Xs + "field")
      {
       _ = ResolveIdentityConstraintName(selector);
       _ = ResolveIdentityConstraintName(field, allowSelfStep: true);
       if (FindBoundedNestedKeyReference(owner) is { } reference)
       {
        if (reference.Attribute("refer") is not null) _ = ResolveTypeName(reference, "refer");
        if (Elements(reference) is [var referenceSelector, var referenceField] &&
            referenceSelector.Name == Xs + "selector" && referenceField.Name == Xs + "field")
         _ = ResolveIdentityConstraintName(referenceField, allowSelfStep: true);
       }
      }
      if (FindGlobalDefaultIntegerAlternative(member) is { } defaultAlternative)
       Require(ResolveTypeName(defaultAlternative) == Xs + "integer",
           "The default integer alternative requires its original schema namespace binding.",
           NativeDecimalUnsupportedReason.DeclarationShape);
      foreach (var alternative in member.Elements(Xs + "alternative"))
      {
       var test = (string?)alternative.Attribute("test") ?? "";
       if (test.Length > 1024) continue;
       var match = InheritedBooleanCast.Match(test);
       Require(!match.Success || alternative.GetNamespaceOfPrefix(match.Groups["prefix"].Value) == Xs,
        "Expected an original schema namespace binding on the Boolean cast.", NativeDecimalUnsupportedReason.AssertionGrammar);
       if (match.Success && alternative.Attribute("type") is not null) _ = ResolveTypeName(alternative);
      }
     }
     if (allowImports)
     {
      foreach (var facet in member.Descendants(Xs + "assertion"))
       if (facet.Parent?.Name == Xs + "restriction" && (facet.Parent.Parent?.Name == Xs + "simpleType" ||
           facet.Parent.Parent?.Name == Xs + "simpleContent"))
       {
        NativeStringAssertion.ValidateOriginalCastTarget(facet);
        NativeDateAssertion.ValidateOriginalBindings(facet);
       }
     }
     foreach (var restriction in member.Descendants(Xs + "restriction"))
     {
      var baseLexical = (string?)restriction.Attribute("base");
      if (baseLexical is null || Collapse(baseLexical).Split(':')[^1] != "NOTATION" ||
          ResolveTypeName(restriction, "base") != Xs + "NOTATION") continue;
      if (member.Name == Xs + "simpleType" && restriction.Parent == member && member.Attribute("name") is { } notationBase)
       notationBases.Add(XName.Get(Collapse(notationBase.Value), ns));
      foreach (var facet in restriction.Elements(Xs + "enumeration"))
      {
       if (facet.Attribute("value") is not { } value) continue;
       var expanded = NativeInterchangeParser.Parse(value.Value, NativeInterchangeKind.Notation, 256, facet);
       Require(expanded.Name.Prefix.Length != 0 || expanded.Name.NamespaceUri.Length != 0 ||
           aggregate!.GetDefaultNamespace() == XNamespace.None || source.Attribute("xmlns") is not null ||
           facet.AncestorsAndSelf().Any(e => e.Attribute("xmlns") is not null),
           "Aggregate default namespace could change an original NOTATION value.", NativeDecimalUnsupportedReason.ValueType);
      }
     }
     var component = new XElement(member);
     var namespaceSources = member.Parent?.Name == Xs + "override" ? member.AncestorsAndSelf() : [source];
     if (!ReferenceEquals(member, redefinition))
     {
      CopyNamespaceBindings(component, namespaceSources);
      if (sourceDefault is not null) ProjectCatalogDefaultOpenContent(component, sourceDefault);
     }
     var originalRestrictions = member.Descendants(Xs + "restriction").ToArray();
     var projectedRestrictions = component.Descendants(Xs + "restriction").ToArray();
     for (var index = 0; index < originalRestrictions.Length; index++)
      if (originalRestrictions[index].Attribute("base") is not null &&
          originalRestrictions[index].Element(Xs + "enumeration") is not null)
       derivedEnumerationSources.Add((originalRestrictions[index], projectedRestrictions[index]));

     if (simpleOnly && member.Name == Xs + "attributeGroup")
     {
      var uses = Elements(component);
      Require(uses.Count != 0, "Imported attribute group must declare attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
      foreach (var use in uses)
      {
       token.ThrowIfCancellationRequested();
       Require(use.Name == Xs + "attribute" && use.Attribute("type") is not null && Elements(use).Count == 0,
           "Imported groups require direct typed attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
       Attributes(use, "name", "type", "use", "form");
       if (use.Attribute("form") is null) use.SetAttributeValue("form", af);
      }
     }
     if (chameleon && member.Parent?.Name != Xs + "override")
     {
         var origin = new NativeChameleonOrigin(id, member.Annotation<OriginalSchemaOrdinal>()!.Value, ns);
         if (replacements is not null)
         {
             Attributes(member, "name", "type");
             Require(Elements(member).Count == 0 && member.Attribute("type") is not null &&
                 ResolveTypeName(member) == Xs + "string",
                 "Projected date override siblings require built-in string types.", NativeDecimalUnsupportedReason.DeclarationShape);
             Check(elementOrigins.TryAdd(XName.Get(Name(member), ns), origin), "Duplicate projected global element.");
         }
         else if (recursiveChameleon && member.Name != Xs + "simpleType")
         {
             var name = ProjectChameleonRecursiveComponent(member, component, ns);
             if (member.Name == Xs + "element")
                 Check(elementOrigins.TryAdd(name, origin), "Duplicate projected global element.");
             else if (member.Name == Xs + "complexType")
                 Check(complexTypeOrigins.TryAdd(name, origin), "Duplicate projected complex type.");
             else if (member.Name == Xs + "attributeGroup")
                 Check(attributeGroupOrigins.TryAdd(name, origin), "Duplicate projected attribute group.");
             else if (member.Name == Xs + "attribute")
                 Check(attributeOrigins.TryAdd(name, origin), "Duplicate projected global attribute.");
         }
         else if (ns == target && sourceBlockDefault == blockDefault && ef == "qualified" &&
             Elements(source).Count == 1 && FindRecursiveAssertionReference(member, "",
                 (string?)source.Attribute("xpathDefaultNamespace") ?? "") is not null)
         {
             var name = ProjectChameleonRecursiveAssertion(member, component, ns);
             Check(elementOrigins.TryAdd(name, origin), "Duplicate projected global element.");
         }
         else if (catalog.Count == 2 && ns == target && sourceBlockDefault == blockDefault &&
             Elements(source).Count == 1 && IsProjectedIntegerMember(member, ns))
         {
             var name = XName.Get(Name(member), ns);
             Check(!parsed[rootId].Elements(Xs + "element").Any(e => Name(e) == name.LocalName) &&
                 elementOrigins.TryAdd(name, origin), "Duplicate projected global element.");
         }
         else if (member.Name == Xs + "element" && ns == target && sourceBlockDefault == blockDefault)
         {
             var name = CheckChameleonWildcardOwner(member, ns);
             Check(elementOrigins.TryAdd(name, origin), "Duplicate projected global element.");
         }
         else if (ns == target && sourceBlockDefault == blockDefault && member.Name == Xs + "complexType" &&
             member.Element(Xs + "simpleContent") is not null)
         {
             var name = ProjectChameleonSimpleContent(member, component, ns);
             Check(complexTypeOrigins.TryAdd(name, origin), "Duplicate projected complex type.");
         }
         else if (ns == target && sourceBlockDefault == blockDefault && IsChameleonAnyTypeSequence(member))
         {
             var name = ProjectChameleonAnyTypeSequence(member, component, ns, ef);
             Check(complexTypeOrigins.TryAdd(name, origin), "Duplicate projected complex type.");
         }
         else if (ns == target && sourceBlockDefault == blockDefault && member.Name == Xs + "attributeGroup")
         {
             var name = ProjectChameleonAttributeGroup(member, component, ns, af);
             Check(attributeGroupOrigins.TryAdd(name, origin), "Duplicate projected attribute group.");
         }
         else if (ns == target && sourceBlockDefault == blockDefault && member.Name == Xs + "attribute")
         {
             var name = CheckChameleonGlobalAttribute(member, ns);
             Check(attributeOrigins.TryAdd(name, origin), "Duplicate projected global attribute.");
         }
         else
         {
             var name = ProjectChameleonType(member, component, aggregate!, ns, projectedBases);
             Require(origins.TryAdd(name, origin), "Duplicate projected type.", NativeDecimalUnsupportedReason.DeclarationShape);
         }
     }
     if(simpleOnly && ns!=target)namespaces.Add(aggregate!.Elements().Count(),ns);aggregate!.Add(component);
    }
    if (pairedGroup is not null)
     Require(references.Count == 2 && references[0].Id != references[1].Id && references[0].Id != rootId,
         "Group composition requires two distinct supplied libraries.", NativeDecimalUnsupportedReason.DeclarationShape);
    foreach(var reference in references)Visit(reference.Id,reference.Namespace,reference.SimpleOnly,reference.Import,reference.ProjectedInclude,reference.Replacements,reference.Redefinition);
    if (pairedGroup is not null)
    {
     var library = parsed[references[0].Id];
     Require(!library.Elements().Any(IsCatalogComposition) &&
         library.Elements(Xs + "attributeGroup").Any(g => Name(g) == pairedGroup.LocalName),
         "The first library must supply the referenced group directly.", NativeDecimalUnsupportedReason.DeclarationShape);
    }
   }
   Visit(rootId,null,false,false);token.ThrowIfCancellationRequested();
   if (notationBases.Count != 0)
    foreach (var (original, projected) in derivedEnumerationSources)
    {
     token.ThrowIfCancellationRequested();
     var lexical = Collapse(projected.Attribute("base")!.Value);
     if (!notationBases.Any(name => name.LocalName == lexical.Split(':')[^1]) ||
         !notationBases.Contains(ResolveTypeName(projected, "base"))) continue;
     Require(ResolveTypeName(original, "base") == ResolveTypeName(projected, "base"),
         "Aggregate namespace could change an original NOTATION base.", NativeDecimalUnsupportedReason.ValueType);
     var projectedFacets = projected.Elements(Xs + "enumeration").ToArray();
     var index = 0;
     foreach (var facet in original.Elements(Xs + "enumeration"))
     {
      var projectedFacet = projectedFacets[index++];
      if (facet.Attribute("value") is not { } value) continue;
      var originalValue = NativeInterchangeParser.Parse(value.Value, NativeInterchangeKind.Notation, 256, facet);
      var projectedValue = NativeInterchangeParser.Parse(value.Value, NativeInterchangeKind.Notation, 256, projectedFacet);
      Require(originalValue.ValueEquals(projectedValue), "Aggregate namespace could change an original NOTATION value.",
          NativeDecimalUnsupportedReason.ValueType);
     }
    }
   Require(projectedBases.All(origins.ContainsKey), "A projected base must belong to the same bounded chameleon library context.", NativeDecimalUnsupportedReason.ValueType);
   var assembled=aggregate!.ToString(SaveOptions.DisableFormatting);Require(assembled.Length<=32768 && Utf8.GetByteCount(assembled)<=32768,"Assembled schema ceiling exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);return NativeResult<NativeSchemaAssembly>.Valid(new(assembled,namespaces.ToImmutable(),origins.ToImmutable()) {
       RedefinedComplexBase = redefinedBase,
       ChameleonElementOrigins = elementOrigins.ToImmutable(),
       ChameleonComplexTypeOrigins = complexTypeOrigins.ToImmutable(),
       ChameleonAttributeGroupOrigins = attributeGroupOrigins.ToImmutable(),
       ChameleonAttributeOrigins = attributeOrigins.ToImmutable()
   });
  }
  catch(NativeProfileException error){return NativeResult<NativeSchemaAssembly>.Failure(error.Outcome,error.Message,error.UnsupportedReason);}
  catch(EncoderFallbackException){return NativeResult<NativeSchemaAssembly>.Failure(NativeOutcome.Invalid,"Invalid Unicode schema catalog text.");}
 }
}
