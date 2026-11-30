// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Assembles bounded same-namespace includes from an explicit closed text catalog.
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
//                      | Charles Korthout | 0.2   | 25-11-2026     | Preserve imported named simple-type namespaces in private assembly metadata |
//                      | Charles Korthout | 0.3 | 26-11-2026     | Prepare opaque annotations before closed schema assembly |
//                      | Charles Korthout | 0.4   | 28-11-2026     | Adopt bounded pre-composition version conditions                                              |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.5   | 29-11-2026     | Adopt bounded chameleon source contexts.                                                 |
//                      | Charles Korthout | 0.6   | 29-11-2026     | Carry original chameleon source coordinates.                                             |
//                      | Charles Korthout | 0.7   | 29-11-2026     | Prototype per-source catalog default-group context.                                      |
//                      | Charles Korthout | 0.8   | 29-11-2026     | Prototype bounded foreign default group imports.                                         |
//                      | Charles Korthout | 0.9   | 29-11-2026     | Prototype bounded imported empty complex types.                                          |
//                      | Charles Korthout | 0.10  | 29-11-2026     | Probe literal relative import namespace names.                                          |
//                      | Charles Korthout | 0.11  | 29-11-2026     | Check castability target bindings in original catalog scope.                            |
//                      | Charles Korthout | 0.12  | 29-11-2026     | Qualify local alternatives on an uncomposed catalog root.                                |
//                      | Charles Korthout | 0.13  | 29-11-2026     | Support local alternatives across one bounded catalog include.                           |
//                      | Charles Korthout | 0.14  | 29-11-2026     | Preserve include-local namespace prefixes in conditional tables.                         |
//                      | Charles Korthout | 0.15  | 29-11-2026     | Preserve shared prefix shadowing across one include.                                     |
//                      | Charles Korthout | 0.16  | 29-11-2026     | Keep catalog-root-only prefixes on their original components.                            |
//                      | Charles Korthout | 0.17  | 30-11-2026     | Preserve distinct original default namespace bindings.                                   |
//                      | Charles Korthout | 0.18  | 30-11-2026     | Qualify a bounded same-namespace include chain.                                          |
//                      | Charles Korthout | 0.19  | 30-11-2026     | Qualify sibling includes in the bounded conditional catalog.                             |
//                      | Charles Korthout | 0.20  | 30-11-2026     | Qualify four-document conditional include trees.                                         |
//                      | Charles Korthout | 0.21  | 30-11-2026     | Use the existing closed catalog document capacity.                                       |
//                      | Charles Korthout | 0.22  | 30-11-2026     | Qualify shared documents on acyclic include paths.                                       |
//                      | Charles Korthout | 0.23  | 30-11-2026     | Reuse one original schema for repeated include directives.                               |
//                      | Charles Korthout | 0.24  | 30-11-2026     | Assemble original schemas once across cyclic includes.                                   |
//                      | Charles Korthout | 0.25  | 30-11-2026     | Admit one closed foreign simple-type import for local tables.                            |
//                      | Charles Korthout | 0.26  | 30-11-2026     | Support two root-direct foreign simple-type imports.                                     |
//                      | Charles Korthout | 0.27  | 30-11-2026     | Use the existing catalog limit for direct simple-type imports.                           |
//                      | Charles Korthout | 0.28  | 30-11-2026     | Qualify independent same-namespace includes with direct imports.                         |
//                      | Charles Korthout | 0.29  | 30-11-2026     | Qualify sibling independent includes alongside imports.                                  |
//                      | Charles Korthout | 0.30  | 30-11-2026     | Qualify nested independent includes alongside direct imports.                            |
//                      | Charles Korthout | 0.31  | 30-11-2026     | Reuse shared and cyclic includes in mixed catalogs.                                      |
//                      | Charles Korthout | 0.32  | 30-11-2026     | Reuse foreign simple-type libraries for equivalent imports.                              |
//                      | Charles Korthout | 0.33  | 30-11-2026     | Admit same-namespace includes in imported simple-type libraries.                         |
//                      | Charles Korthout | 0.34  | 30-11-2026     | Admit a bounded transitive integer restriction import.                                   |
//                      | Charles Korthout | 0.35  | 30-11-2026     | Qualify bounded linear foreign integer import chains.                                    |
//                      | Charles Korthout | 0.36  | 30-11-2026     | Qualify branching foreign integer import trees.                                          |
//                      | Charles Korthout | 0.37  | 30-11-2026     | Qualify shared base libraries in acyclic import graphs.                                  |
//                      | Charles Korthout | 0.38  | 30-11-2026     | Reuse equivalent import directives in transitive catalogs.                               |
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Text;
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed record NativeSchemaAssembly(string Text,ImmutableDictionary<int,string> SimpleTypeNamespaces,
    ImmutableDictionary<XName, NativeChameleonOrigin> ChameleonOrigins,
    ImmutableArray<NativeCatalogDefaultContext> DefaultContexts,
    ImmutableDictionary<int, NativeForeignDefaultGroup> ForeignGroups,
    ImmutableDictionary<int, NativeForeignEmptyType> ForeignEmptyTypes, bool SupportsLocalAlternatives);
internal sealed record NativeForeignEmptyType(string SourceUri, string NamespaceUri);
internal sealed record NativeForeignDefaultGroup(string NamespaceUri, string AttributeForm);
internal sealed record NativeCatalogDefaultContext(string SourceUri, XName Group, ImmutableArray<int> Members);
internal sealed record NativeChameleonOrigin(string SourceUri, int OriginalOrdinal, string EffectiveNamespace);
internal sealed record NativeImportedTypeNamespace(string NamespaceUri);

internal sealed partial class NativeDecimalSchema
{
 private sealed record OriginalSchemaOrdinal(int Value);

 private static bool IsIndependentIntegerRestriction(XElement source) => IsIntegerRestriction(source, null);

 private static bool IsIntegerRestriction(XElement source, IReadOnlySet<string>? importedBaseNamespaces)
 {
     if (source.Name != Xs + "simpleType" || Elements(source) is not [var restriction] ||
         restriction.Name != Xs + "restriction")
         return false;

     var baseName = ResolveTypeName(restriction, "base");
     return (baseName == Xs + "integer" || importedBaseNamespaces?.Contains(baseName.NamespaceName) == true) &&
         Elements(restriction).All(facet => facet.Name == Xs + "minInclusive" || facet.Name == Xs + "maxInclusive");
 }

 private static bool IsTransitiveIntegerImport(
     IReadOnlyList<(XElement Source, HashSet<string> Imports)> sources)
 {
     if (sources.Count < 3)
         return false;

     var namespaces = sources.Select(entry => TargetNamespace(entry.Source, true)).ToHashSet(StringComparer.Ordinal);
     if (namespaces.Count != sources.Count)
         return false;

     var root = sources[0].Source;
     foreach (var (source, imports) in sources)
     {
         var sourceNamespace = TargetNamespace(source, true);
         if (source.DescendantsAndSelf().Attributes().Any(attribute =>
             attribute.IsNamespaceDeclaration && attribute.Value != sourceNamespace &&
             namespaces.Contains(attribute.Value) && !imports.Contains(attribute.Value)))
             return false;

         if (source != root && !Elements(source).Where(member => member.Name != Xs + "import")
             .All(member => IsIntegerRestriction(member, imports)))
             return false;
     }

     var importsByNamespace = sources.ToDictionary(entry => TargetNamespace(entry.Source, true),
         entry => entry.Imports, StringComparer.Ordinal);
     // Removing leaves exhausts an acyclic graph even when several sources share a dependency.
     while (namespaces.Count != 0)
     {
         if (namespaces.RemoveWhere(ns => !importsByNamespace[ns].Overlaps(namespaces)) == 0)
             return false;
     }

     return true;
 }

 private static string DefinitionNamespace(XElement source,string fallback)=>source.Annotation<NativeImportedTypeNamespace>()?.NamespaceUri ?? source.Annotation<NativeForeignEmptyType>()?.NamespaceUri ?? fallback;
 internal static NativeResult<string> AssembleIncludes(string rootDocumentUri,IReadOnlyDictionary<string,string> schemaDocuments,CancellationToken token)
 {
  var result=AssembleCatalogCore(rootDocumentUri,schemaDocuments,token,false);
  return result.Outcome==NativeOutcome.Valid?NativeResult<string>.Valid(result.Value!.Text):NativeResult<string>.Failure(result.Outcome,result.Diagnostic!,result.UnsupportedReason);
 }
 internal static NativeResult<NativeSchemaAssembly> AssembleCatalog(string rootDocumentUri,IReadOnlyDictionary<string,string> schemaDocuments,CancellationToken token)=>AssembleCatalogCore(rootDocumentUri,schemaDocuments,token,true);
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
   var defaultContexts = ImmutableArray.CreateBuilder<NativeCatalogDefaultContext>();
   var foreignGroups = ImmutableDictionary.CreateBuilder<int, NativeForeignDefaultGroup>();
   var foreignGroupNames = new HashSet<XName>();
   var foreignEmptyTypes = ImmutableDictionary.CreateBuilder<int, NativeForeignEmptyType>();
   var foreignEmptyNames = new HashSet<XName>();
   var originalSources = new List<(XElement Source, HashSet<string> Imports)>();
   var requestedForeignGroups = new HashSet<XName>();
   var seen=new HashSet<(string SourceUri,string EffectiveNamespace)>();var origins = ImmutableDictionary.CreateBuilder<XName, NativeChameleonOrigin>();var projectedBases=new HashSet<XName>();var parsed=new Dictionary<string,XElement>(StringComparer.Ordinal);var namespaces=ImmutableDictionary.CreateBuilder<int,string>();XElement? aggregate=null;string? target=null;string? elementForm=null;string? attributeForm=null;string? assertionNamespace=null;
   var hasImport = false;
   var hasIndirectImport = false;
   var hasInclude = false;
   void Visit(string id,string? expectedNamespace,bool simpleOnly,bool importReference,bool projectedInclude = false)
   {
    token.ThrowIfCancellationRequested();if(!parsed.TryGetValue(id,out var source))
    {
     Require(catalog.TryGetValue(id,out var text),"Schema document is absent from the closed catalog.",NativeDecimalUnsupportedReason.DeclarationShape);source=Parse(text!,32768,token).Root!;if (allowImports)
     {
      var ordinal = 0;
      foreach (var child in source.Elements())
       child.AddAnnotation(new OriginalSchemaOrdinal(ordinal++));
      PrepareConditionalInclusion(source, token);
     }
     PrepareSchemaAnnotations(source,token);Require(source.Name==Xs+"schema","Schema root namespace is unsupported.",NativeDecimalUnsupportedReason.DeclarationShape);if (allowImports)
      Attributes(source, "version", "xpathDefaultNamespace", "targetNamespace", "elementFormDefault", "attributeFormDefault", "defaultAttributes");
     else
      Attributes(source, "version", "xpathDefaultNamespace", "targetNamespace", "elementFormDefault", "attributeFormDefault");
     Require(source.Attribute("version") is null || (string?)source.Attribute("version")=="1.1","Only schema version1.1 is admitted.",NativeDecimalUnsupportedReason.DeclarationShape);parsed.Add(id,source);
    }
    var sourceNamespace = TargetNamespace(source, true);
    var chameleon = allowImports && !importReference && sourceNamespace.Length == 0 && expectedNamespace is { Length: > 0 };
    var ns = chameleon ? expectedNamespace! : sourceNamespace;
    var ef=Form(source,"elementFormDefault","unqualified");var af=Form(source,"attributeFormDefault","unqualified");var ax=AssertionNamespace(source,ns,"");
    if(expectedNamespace is not null){if(!importReference)Require(ns.Length!=0 || expectedNamespace.Length==0,"Chameleon include conversion is outside this profile.",NativeDecimalUnsupportedReason.DeclarationShape);Check(ns==expectedNamespace,"Catalog source targetNamespace differs from its reference.");}
    Require(!projectedInclude || chameleon, "Projected libraries can include only no-namespace sources.", NativeDecimalUnsupportedReason.DeclarationShape);
    // Processing configuration is fixed for the lifetime of this catalog invocation.
    // Assemble each original source once, even when an include closes a cycle.
    if (!seen.Add((id, ns))) return;
    var defaultGroup = ReadDefaultAttributeGroupName(source, token);
    Require(defaultGroup is null || (!simpleOnly && !chameleon),
        "Default groups require an original nonforeign catalog owner source.", NativeDecimalUnsupportedReason.Attributes);
    var defaultMembers = defaultGroup is null ? null : ImmutableArray.CreateBuilder<int>();
    if(aggregate is null){aggregate=new XElement(source.Name,source.Attributes().Where(attribute => attribute.Name != "defaultAttributes"));target=ns;elementForm=ef;attributeForm=af;assertionNamespace=ax;}
    else if(!simpleOnly && !chameleon)Require(ef==elementForm && af==attributeForm && ax==assertionNamespace,"Per-source form/assertion contexts differ.",NativeDecimalUnsupportedReason.DeclarationShape);
    var members=Elements(source);var references=new List<(string Id,string Namespace,bool SimpleOnly,bool Import,bool ProjectedInclude)>();
    foreach(var member in members)
    {
     token.ThrowIfCancellationRequested();var include=member.Name==Xs+"include";var import=member.Name==Xs+"import";
     if(include || import && allowImports)
     {
      hasImport |= import;
      hasIndirectImport |= import && id != rootId;
      hasInclude |= include;
      Attributes(member,include?["schemaLocation"]:["namespace","schemaLocation"]);var expected=ns;
      if(import){Require(member.Attribute("namespace") is not null,"No-namespace imports are outside this profile.",NativeDecimalUnsupportedReason.Namespace);expected=Collapse((string)member.Attribute("namespace")!);Require(expected.Length!=0,"No-namespace imports are outside this profile.",NativeDecimalUnsupportedReason.Namespace);NamespaceUri(expected, allowRelative: true);Check(expected!=ns,"A schema cannot import its own target namespace.");Require(!chameleon,"Imports from projected libraries are outside this experiment.",NativeDecimalUnsupportedReason.DeclarationShape);}
      if(include)Check(member.Attribute("schemaLocation") is not null,"Include requires schemaLocation.");else Require(member.Attribute("schemaLocation") is not null,"Closed import requires a catalog location.",NativeDecimalUnsupportedReason.DeclarationShape);
      Require(Elements(member).Count==0,"Composition metadata is outside this profile.",NativeDecimalUnsupportedReason.DeclarationShape);var location=Collapse((string)member.Attribute("schemaLocation")!);Require(location.Length is >0 and <=1024 && Uri.TryCreate(new Uri(id,UriKind.Absolute),location,out var resolved) && resolved.IsAbsoluteUri && resolved.Fragment.Length==0,"Composition URI is outside the closed catalog profile.",NativeDecimalUnsupportedReason.DeclarationShape);references.Add((Identifier(new Uri(new Uri(id),location).AbsoluteUri).AbsoluteUri,expected,simpleOnly || import,import,chameleon));continue;
     }
     var foreignGroup = simpleOnly && !chameleon && member.Name == Xs + "attributeGroup";
     var foreignEmpty = simpleOnly && !chameleon && member.Name == Xs + "complexType";
     Require(!simpleOnly || member.Name == Xs + "simpleType" || foreignGroup || foreignEmpty,
        "Foreign complex and other component shapes remain outside this profile.", NativeDecimalUnsupportedReason.DeclarationShape);
     if (allowImports)
         foreach (var facet in member.Descendants(Xs + "assertion").Where(facet => facet.Parent?.Name == Xs + "restriction"))
             NativeAtomicAssertion.CheckOriginalCastTarget(facet);
     var component=new XElement(member);foreach(var binding in source.Attributes().Where(a=>a.IsNamespaceDeclaration))if(component.Attribute(binding.Name) is null)component.Add(new XAttribute(binding));
     if (chameleon)
         {
         var name = ProjectChameleonType(member, component, aggregate!, ns, projectedBases);
         var origin = new NativeChameleonOrigin(id, member.Annotation<OriginalSchemaOrdinal>()!.Value, ns);
         Require(origins.TryAdd(name, origin), "Duplicate projected type.", NativeDecimalUnsupportedReason.DeclarationShape);
     }
     var memberIndex = aggregate!.Elements().Count();
     if (foreignGroup)
     {
         Require(Elements(member).All(attribute => attribute.Name == Xs + "attribute" &&
             attribute.Attribute("ref") is null && attribute.Attribute("type") is not null &&
             Elements(attribute).Count == 0 && ResolveTypeName(attribute) is var type && type.Namespace == Xs &&
             type.LocalName is "decimal" or "integer" or "string" or "boolean" or "date"),
             "Foreign default groups require direct local scalar uses.", NativeDecimalUnsupportedReason.Attributes);
         var name = XName.Get(Name(member), ns);
         Check(foreignGroupNames.Add(name), "Duplicate foreign default group.");
         foreignGroups.Add(memberIndex, new(ns, af));
     }
     else if (foreignEmpty)
     {
         Attributes(member, "name");
         Require(Elements(member).Count == 0, "Only empty foreign complex types are admitted.", NativeDecimalUnsupportedReason.DeclarationShape);
         Check(foreignEmptyNames.Add(XName.Get(Name(member), ns)), "Duplicate foreign complex type.");
         foreignEmptyTypes.Add(memberIndex, new(id, ns));
     }
     else if (simpleOnly && ns != target) namespaces.Add(memberIndex, ns);
     defaultMembers?.Add(memberIndex);
     aggregate.Add(component);
    }
    if (defaultGroup is not null)
    {
        if (defaultGroup.NamespaceName != ns)
        {
            Require(references.Any(reference => reference.Import && reference.Namespace == defaultGroup.NamespaceName),
                "The declaring source requires a direct closed import for its foreign default group.", NativeDecimalUnsupportedReason.Attributes);
            requestedForeignGroups.Add(defaultGroup);
        }
        defaultContexts.Add(new(id, defaultGroup, defaultMembers!.ToImmutable()));
    }
    originalSources.Add((source, references.Where(reference => reference.Import).Select(reference => reference.Namespace).ToHashSet(StringComparer.Ordinal)));
    foreach(var reference in references)Visit(reference.Id,reference.Namespace,reference.SimpleOnly,reference.Import,reference.ProjectedInclude);
   }
   Visit(rootId,null,false,false);token.ThrowIfCancellationRequested();
   if (foreignEmptyNames.Count != 0)
       foreach (var origin in originalSources)
           foreach (var element in origin.Source.Descendants(Xs + "element").Where(element => element.Attribute("type") is not null))
           {
               token.ThrowIfCancellationRequested();
               var typeName = ResolveTypeName(element);
               Require(!foreignEmptyNames.Contains(typeName) || origin.Imports.Contains(typeName.NamespaceName),
                   "The declaring source requires a direct closed import for its foreign complex type.", NativeDecimalUnsupportedReason.ValueType);
           }
   if (foreignEmptyNames.Count != 0)
       foreach (var origin in originalSources)
           foreach (var derivation in origin.Source.Descendants().Where(element =>
               element.Name.Namespace == Xs && element.Name.LocalName is "extension" or "restriction" && element.Attribute("base") is not null))
           {
               token.ThrowIfCancellationRequested();
               Require(!foreignEmptyNames.Contains(ResolveTypeName(derivation, "base")),
                   "Derivation from a foreign empty complex type is outside this profile.", NativeDecimalUnsupportedReason.ValueType);
           }
   Require(foreignGroupNames.IsSubsetOf(requestedForeignGroups), "Unrequested foreign groups are outside this profile.", NativeDecimalUnsupportedReason.Attributes);
   Require(projectedBases.All(origins.ContainsKey), "A projected base must belong to the same bounded chameleon library context.", NativeDecimalUnsupportedReason.ValueType);
   var supportsLocalAlternatives = defaultContexts.Count == 0 && catalog.Count == 1 && !hasImport;
   if (allowImports && defaultContexts.Count == 0 && catalog.Count >= 2 && parsed.Count == catalog.Count &&
       origins.Count == 0)
   {
       var catalogRoot = parsed[rootId];
       var sources = parsed.Values;
       var defaultBinding = (string?)catalogRoot.Attribute("xmlns");
       var hasLocalAlternatives = aggregate!.Descendants(Xs + "alternative").Any();
       var simpleTypeImports = hasImport && namespaces.Count != 0 &&
           foreignGroups.Count == 0 && foreignEmptyTypes.Count == 0 &&
           (!hasIndirectImport || hasLocalAlternatives && !hasInclude &&
               IsTransitiveIntegerImport(originalSources)) &&
           sources.All(source => source == catalogRoot || TargetNamespace(source, true) != target ||
               hasLocalAlternatives && Elements(source).Where(member => member.Name != Xs + "include")
                   .All(IsIndependentIntegerRestriction));
       if (simpleTypeImports || !hasImport && sources.All(source => TargetNamespace(source, true) == target))
       {
           var defaultsDiffer = sources.Any(source => (string?)source.Attribute("xmlns") != defaultBinding);
           var prefixes = catalogRoot.Attributes().Where(attribute => attribute.Name.Namespace == XNamespace.Xmlns).ToArray();
           var rootOnly = prefixes.Where(attribute => sources.Any(source => source.Attribute(attribute.Name) is null)).ToArray();
           var isolateBindings = rootOnly.Length != 0 || defaultsDiffer;
           // Keep a shared schema binding so serialization need not synthesize one for the wrapper.
           supportsLocalAlternatives = !isolateBindings || !defaultsDiffer && defaultBinding == Xs.NamespaceName ||
               prefixes.Any(attribute => attribute.Value == Xs.NamespaceName &&
                   sources.All(source => (string?)source.Attribute(attribute.Name) == Xs.NamespaceName));
           if (supportsLocalAlternatives && isolateBindings && hasLocalAlternatives)
           {
               // Each original top-level component already carries its own source bindings.
               foreach (var binding in rootOnly)
                   aggregate.Attribute(binding.Name)!.Remove();
               if (defaultsDiffer)
                   aggregate.Attribute("xmlns")?.Remove();
           }
       }
   }
   var assembled=aggregate!.ToString(SaveOptions.DisableFormatting);Require(assembled.Length<=32768 && Utf8.GetByteCount(assembled)<=32768,"Assembled schema ceiling exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);return NativeResult<NativeSchemaAssembly>.Valid(new(assembled,namespaces.ToImmutable(),origins.ToImmutable(),defaultContexts.ToImmutable(),foreignGroups.ToImmutable(),foreignEmptyTypes.ToImmutable(), supportsLocalAlternatives));
  }
  catch(NativeProfileException error){return NativeResult<NativeSchemaAssembly>.Failure(error.Outcome,error.Message,error.UnsupportedReason);}
  catch(EncoderFallbackException){return NativeResult<NativeSchemaAssembly>.Failure(NativeOutcome.Invalid,"Invalid Unicode schema catalog text.");}
 }
}
