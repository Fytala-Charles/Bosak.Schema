# Numeric alternatives on nested attribute records

Recorded before implementation on 15 December 2026 on Schema revision `5193e07fd00f0ed1352091558590016430d53d8c`.

- [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.2.4, 3.3.4, 3.4.4, 3.4.6, 3.9 and 3.12 govern attributes, assessment, restrictions, occurrence and type selection.
- [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/), sections 3.5.2 and 3.6 govern numeric general comparisons and conjunction.
- [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/), SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`, sections 3.2.1, 3.3.9 and 3.4.17 cover anySimpleType, date and int.

Limit this extension to an unqualified local sequence of named parent records and optional repeated empty children. A local int attribute can select an empty restriction at zero or a required child sequence with a date attribute for a positive value below a fixed integer bound. Preserve the fallback for absent and unmatched attributes. The selector does not assert cardinality. Use the existing untypedAtomic mapping for explicit anySimpleType attributes. Limit assessment to 16 parents and 16 children in total. General XPath, arbitrary restriction chains and instance overrides are excluded.

The [fixture manifest](FOLLOWUP61-MANIFEST.json) at W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30` and [authored controls](FOLLOWUP69-NEXT.json) are separate from adoption evidence.

## Local qualification

Unpublished package `0.56.0-beta.11.70` matches 30 of the [37 original instances](FOLLOWUP70-REPLAY.json) through both session types. The original s3_12ii02 document fails because the zero branch contains a child. Replacing only the last parent with its empty equivalent passes. All eight selected type alternative cases now match. Seven key reference instances remain unsupported.

All [60 nested record controls](FOLLOWUP70-CONTROLS.json) match. Public readback verified a date under the selected restriction and preserved text under the fallback. The [qualification receipt](FOLLOWUP70-QUALIFICATION.json) covers 34,152 passing source tests. The 31,727 public tests passed again against the isolated package, including 30 new tests. The API comparison found no public changes. Signed beta.11 remains the publication baseline.

## Key reference diagnostics

The [60 new controls](FOLLOWUP70-NEXT.json) compare simple content with an optional parent attribute and a table with a referenced child. Sixteen controls without constraints match. The other [44 controls](FOLLOWUP70-NEXT-RESULTS.json) return Unsupported. The unbounded parent particle fails even without constraints. Start with bounded assessment of repeated simple content, then check forward and missing parent references, duplicate keys and self references. For the table cases, isolate global reference repetition from descendant selection and wildcard field cardinality.
