# Wildcard fields, string assertions and repeated interleave

Recorded before implementation on 15 December 2026 at Schema revision `f61f43d5cbea5eee04b98ad057b0b0028165e17d`.

Use [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.4.4, 3.8, 3.9, 3.10 and 3.11.2?3.11.4. Use [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) (SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`), sections 3.3.1 and 4.3.15. Apply [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/) sections 3.2.1, 3.5.1 and 3.6 and the dated [Functions and Operators specification](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/) entries for string-length, ends-with and not.

* Bind child wildcards only in the existing closed single-name table. Resolve prefixes on the original field. An unrelated namespace selects no value. Multiple matching children still violate field cardinality.
* Extend simple string assertion facets with a strict lower length bound and a negated suffix combined with an inclusive upper bound. Count Unicode code points and retain inherited facets. Keep the existing expression, numeric and evaluation limits.
* Admit a named, unqualified sequence of required integer then optional date particles with a shared 16-child assessment limit. For local skip interleave, use declared particles whenever the current sequence can consume a child. Skip only otherwise unmatched local leaves. General overlapping particles, arbitrary XPath and unrestricted wildcard trees remain outside this extension.

[Original selection](FOLLOWUP73-MANIFEST.json) and [diagnostic cases](FOLLOWUP73-PROBES.json) supply separate test evidence.

## Local qualification

Unpublished `0.56.0-beta.11.74` matches nine of the [36 original instances](FOLLOWUP74-REPLAY.json) through both sessions. The remaining 27 return Unsupported. The prior .72 comparison matched two. The [51 diagnostic controls](FOLLOWUP74-CONTROLS.json) all match. The [qualification receipt](FOLLOWUP74-QUALIFICATION.json) records the unchanged 115 regression outcomes, 34,283 passing source tests and 31,858 overlapping public tests against the isolated package. All prior test names remain, with 34 new checks. The public API is unchanged. Signed beta.11 remains the publication baseline.

* idL060 and idL063 now match through both loading paths. Foreign namespace controls ignore unrelated rows while duplicate keys still fail.
* assert_007, d4_3_15v07 and d4_3_15v05 now match. The controls exercise ancestor facets, length boundaries and supplementary characters.
* Both open025 instances match. The invalid integer fails while the integer particle is still available. In the valid case a date receives its declared type and a later integer name passes through skip. Public readback confirms that the later value is text. All six newly matched valid documents passed XML export and value checks.

## Follow-up diagnostics

The [24 separate cases](FOLLOWUP74-NEXT.json) compare standalone declarations with finite and unbounded global references. The [results](FOLLOWUP74-NEXT-RESULTS.json) show six matches for prefixed double casts and six unsupported cases for the same target under an explicit XPath default namespace. Start with namespace resolution in assert-simple003. For assert-simple005, removing the foreign message attribute reveals a second restriction on list assertions. All 12 list cases remain unsupported. Test integer value equality across different lexical forms before admitting distinct-value assertions.
