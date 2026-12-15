# Cast target namespaces and distinct integer list values

Recorded before implementation on 15 December 2026 at Schema revision `f3fd747a73b8c100e38b9d4b82357b2ee40a7169`.

Use [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.13 and 3.14 on assertions and simple type definitions. Use [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) (SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`), sections 2.4.1.2, 3.4.13 and 4.3.15. Apply [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/) sections 2.1.1, 3.5.1 and 3.10.3 and the dated [Functions and Operators specification](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/) entries for count and distinct-values.

For string assertion facets, resolve unprefixed double and integer cast targets through the effective XPath default namespace. A local setting overrides the schema default. Preserve explicit prefix resolution and require the XML Schema namespace.

For restrictions on integer lists, accept a single count equality against distinct-values per restriction. Evaluate each typed list independently using exact integer equality under existing item and evaluation limits. Accept only the Saxon message attribute in `http://saxon.sf.net/` as inert foreign metadata on this form. Do not execute templates or surface its text. Other list expressions and foreign attributes remain outside this extension.

The [fixture manifest](FOLLOWUP73-MANIFEST.json) and [diagnostic inputs](FOLLOWUP74-NEXT.json) are separate from adoption evidence.

## Local qualification

Unpublished `0.56.0-beta.11.75` matches 13 of the [36 original instances](FOLLOWUP75-REPLAY.json) through both sessions. The remaining 23 return Unsupported. Both assert-simple003 and assert-simple005 now match their original valid and invalid instances through direct and closed-catalog loading. XML export and typed readback verified the original string spelling, ordered integer values and empty list on the valid documents.

All [24 diagnostic controls](FOLLOWUP75-CONTROLS.json) match, including standalone declarations and finite and unbounded references. The [qualification receipt](FOLLOWUP75-QUALIFICATION.json) records 34,314 passing source tests. The 31,889 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain, with 31 new checks. The public API is unchanged. Signed beta.11 remains the baseline.

## Conditional type assignment diagnostics

The [30 separate probes](FOLLOWUP75-NEXT.json) exercise temporal and chapter fallback types. The [results](FOLLOWUP75-NEXT-RESULTS.json) show five matches for the temporal union with implicit fallback. Explicit `xs:gYearMonth` causes all five corresponding cases to return Unsupported. Start with cta0014 and preserve the distinction between an unknown selector that allows the full union and one that requires a year and month.

All 20 chapter cases remain unsupported. The cta0009 shape uses one reference owner and branches without selector attributes. Adding an explicit error fallback exposes the branch attribute restriction. Supplying the attribute too exposes the current two-owner requirement. Test each dimension independently before extending the inherited selector profile.
