# Simple content keys and wildcard reference fields

Recorded before implementation on 15 December 2026 on Schema revision `63fde16f440d81b94f6cf116d5a8c38a564123be`.

The [5 April 2012 XML Schema 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.3.4, 3.4.4, 3.8, 3.9 and 3.11.2 through 3.11.4 govern occurrence, simple content, selector scope, key uniqueness and corresponding key references. Apply string equality from section 3.3.1 of [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/), SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`.

Admit a singleton group or its sole local particle repeating unboundedly. Its anonymous string extension supplies one optional unqualified string attribute. A self field supplies each key and the attribute can refer to any key on the same root. Preserve whitespace, ignore absent references and reject duplicates and unresolved references. For the existing closed string table, bind a wildcard field only when exactly one declared child name is possible. Multiple child occurrences still violate field cardinality. Retain the 16-value assessment ceiling. Arbitrary XPath, nested tables and general wildcard expansion remain outside this extension.

The [fixture manifest](FOLLOWUP61-MANIFEST.json) at W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30` and [authored controls](FOLLOWUP70-NEXT.json) are separate from adoption evidence.

## Local qualification

Unpublished package `0.56.0-beta.11.71` matches 34 of the [37 original instances](FOLLOWUP71-REPLAY.json) through both session types. The two idconstrdefs00204m instances distinguish matching and missing parents. The idL059 and idL062 instances distinguish matching and unresolved wildcard fields. Public readback verified the parent attribute, string content, row text and XML export on the two valid inputs.

All [60 previous controls](FOLLOWUP71-CONTROLS.json) match, including finite and unbounded table declarations. The [qualification receipt](FOLLOWUP71-QUALIFICATION.json) covers 34,184 passing source tests. The 31,759 public tests passed again against the isolated package, including 32 new tests. The API comparison found no public changes. Signed beta.11 remains the publication baseline.

## Composite and scoped key diagnostics

The [60 new controls](FOLLOWUP71-NEXT.json) separate composite attribute keys from chapter and appendix scopes. Four tests with finite row limits without constraints match. The other [56 controls](FOLLOWUP71-NEXT-RESULTS.json) return Unsupported. For idH018, first admit repeated global references to empty records with two attributes, then bind both fields in order. For id044, the repeated choice and nested sequence already fail without constraints. Check that shared declarations keep independent key tables for each owner.
