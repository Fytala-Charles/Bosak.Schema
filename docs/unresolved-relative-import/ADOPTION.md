# Unresolved relative imports in native closed catalogs

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 4.2.6.2 separates the lexical comparison of namespace names from resolving a source and permits an unsuccessful component reference strategy. Section 5.3 covers missing subcomponents. Namespaces in XML 1.0 Third Edition sections 2.1 and 2.3 deprecate relative namespace references and specify string equality. [XSD Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#imports) [Namespaces in XML](https://www.w3.org/TR/2009/REC-xml-names-20091208/#ns-decl)

The new bounded path admits a nonempty relative import namespace with a supplied location that passes URI checks but has no matching canonical key. Namespace names remain literal and absent targets contribute no components. A supplied catalog target still requires the existing absolute import namespace. The native compiler continues to refuse unresolved component references. Location-free imports and the existing absolute-import catalog contract retain their separate restrictions. No external resolution is performed.

Both facades validate the isolated import control. The unchanged recovered anyURI_a002 catalog assembles and refuses at the notation public identifier. Two complete-catalog controls preserve composition and the original instance while either replacing the public identifier with ASCII or omitting it. Both controls validate through both facades and export equivalent XML. [Diagnostic controls](ANYURI-IMPORT-CONTROLS.json)

Across 806 frozen observations, four anyURI_a002 rows advance from assembly refusal to compilation refusal. Compile and assessment outcomes remain the same. [Frozen replay](REPLAY-SUMMARY.json)

All 32,099 Release tests passed (2,353 internal and 29,746 public). Six catalog cases run across both facades and three context timezones.
