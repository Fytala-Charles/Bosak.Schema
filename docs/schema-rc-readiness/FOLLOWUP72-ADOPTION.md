# Attribute tuples and scoped decimal references

Recorded before implementation on 15 December 2026 at Schema revision `51cfe7be0453bcaf2c9becced2712a791909ddd8`.

The [5 April 2012 XML Schema 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.3.4, 3.4.4, 3.8, 3.9 and 3.11.2 through 3.11.4 govern occurrence, simple content, selector scope, key uniqueness and corresponding key references. Apply string and decimal equality from sections 3.3.1 and 3.3.3 of [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/), SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`.

Limit attribute tuples to a single repeated global declaration with two optional local string attributes, identical ordered selector and fields on key and keyref, and no content. Both values must exist for every key. Compare pairs without concatenation or whitespace normalization.

For repeated choices, restrict the model to two local elements sharing one named sequence of string extensions with required decimal keys and optional decimal references. Bind declarations by expanded name. Each occurrence has a separate table, including when a branch uses constraint references. Preserve the existing decimal representation limits and bound assessment to 16 rows overall. General identity XPath, arbitrary choices and cross-owner joins remain outside this work.

[Original fixture provenance](FOLLOWUP61-MANIFEST.json) and [authored controls](FOLLOWUP71-NEXT.json) are separate from adoption evidence.

## Local qualification

Both session types match [all 37 original instances](FOLLOWUP72-REPLAY.json) on unpublished package `0.56.0-beta.11.72`. The idH018 instance supplies distinct attribute pairs. The two id044 instances distinguish resolved and unresolved decimal references. The valid originals also passed XML export and typed attribute readback checks. The [60 controls](FOLLOWUP72-CONTROLS.json) exercise both constraint orders, independent declarations, referenced declarations, forward references, missing fields and duplicate values.

The [qualification receipt](FOLLOWUP72-QUALIFICATION.json) covers 2,425 internal and 31,786 public source tests. All public tests passed again against the isolated package. The 27 new tests cover both loading paths and session types. A preliminary build resolved malformed element references during shape detection. The final implementation filters by local spelling before resolving the selected declaration and preserves the existing diagnostic expectations. Public API comparisons found no changes. Signed beta.11 remains the publication baseline.
