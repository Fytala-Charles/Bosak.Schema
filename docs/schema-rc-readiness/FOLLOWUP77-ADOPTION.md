# Integer content attributes and repeated type selection

Recorded before implementation on 15 December 2026 at Schema revision `c04c4f56377394c89977e50e16367c2290242b46`.

Use [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.2, 3.3.4, 3.4.4, 3.8, 3.9 and 3.12.2 through 3.12.4. Apply [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) (SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`), sections 3.3.1, 3.3.3, 3.4 and 4.3.15 and [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/) sections 3.2, 3.4 and 3.5.2.

* Admit an unqualified named xs:int extension with an optional local int attribute, including the supported inline assertion restriction, or a required global string reference. Preserve separate assessment of the attribute and the element value, including signed 32-bit bounds.
* Allow the plain and attributed forms as the sole repeated particle under the existing 16-value assessment ceiling. Preserve the declared occurrence bounds.
* For a repeated local anyType particle, select among three named int, decimal and string extensions using literal comparisons on the same required global string attribute. A final xs:error rejects missing and unknown selectors. Do not retry another branch when a selected type fails. General XPath, arbitrary alternative graphs and instance type overrides are outside this extension.

[Original cases](FOLLOWUP73-MANIFEST.json) and [integer controls](FOLLOWUP76-NEXT.json) supply separate fixture evidence.

## Local qualification

Unpublished `0.56.0-beta.11.77` matches 19 of the [36 original instances](FOLLOWUP77-REPLAY.json) through both sessions. The remaining 17 return Unsupported. The two new matches are assert_014 and typeAlternatives_002. Both also passed direct and catalog loading, XML export and typed readback. The latter confirmed separate integer, decimal and string values on successive children and the original price selector.

All [48 integer controls](FOLLOWUP77-CONTROLS.json) match across root, finite and unbounded uses. Focused tests also cover the declared two-element maximum, the 16-value assessment ceiling, missing and unknown selectors and a numeric conversion that must fail in the selected branch. The [qualification receipt](FOLLOWUP77-QUALIFICATION.json) records 34,374 passing source tests. The 31,949 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain, with 31 new checks. The public API is unchanged. Signed beta.11 remains the baseline.

## String assertion diagnostics

The [39 separate probes](FOLLOWUP77-NEXT.json) isolate the rules in assert_011 and assert_004. Both sessions match all 12 cases without assertions. The [other 27 results](FOLLOWUP77-NEXT-RESULTS.json) stop at compilation with `Invalid decimal lexical form.` This happens even with the prefix and pricing rules tested separately.

Inspect the operand fallback in NativeDecimalAssertion before extending the grammar. Start with string(message) equality. Distinguish an unqualified message, a qualified message with no XPath default namespace and a qualified message with ##targetNamespace. Then isolate starts-with on an optional attribute and the plan and rent disjunction before combining the two rules.
