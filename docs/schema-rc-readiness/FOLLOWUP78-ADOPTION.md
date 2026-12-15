# String and integer assertions on finite sequences

Recorded before implementation on 15 December 2026 at Schema revision `28b9a96aa7d924e78df9802e152b58f3decdd052`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.4.4 and 3.13 for complex assertions, [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/) sections 2.1, 3.2, 3.5 and 3.6 for expanded names, equality and boolean combinations, and [Functions and Operators 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/) sections 2 and 7 for string conversion and prefix comparison.

* Limit string(child) equality to a single direct singleton xs:string declaration and a literal. Resolve the name against the assertion context. An empty selection converts to the empty string.
* Limit starts-with to a direct unqualified primitive xs:string attribute without value constraints and a literal prefix. Use ordinal comparison. Absent attributes contribute the empty string.
* In a required singleton xs:string and xs:integer pair, admit numeric equality within the bounded logical grammar. Retain exact integer comparisons and require every assertion to succeed. General XPath evaluation and repeating numeric operands remain out of scope.

The [original cases](FOLLOWUP73-MANIFEST.json) and [separate controls](FOLLOWUP77-NEXT.json) are fixture evidence.

## Local qualification

Unpublished `0.56.0-beta.11.78` matches 21 of the [36 original instances](FOLLOWUP78-REPLAY.json) through both sessions. The remaining 15 return Unsupported. The two new matches are assert_011 and assert_004. Both passed direct and catalog loading, XML export and typed readback. The latter confirmed the customer ID, plan and integer rent.

All [39 controls](FOLLOWUP78-CONTROLS.json) match. Without an XPath default namespace the unprefixed message test misses a qualified child. With ##targetNamespace it selects that child. The billing controls check customer prefixes and prices separately and together. The [qualification receipt](FOLLOWUP78-QUALIFICATION.json) records 34,408 passing source tests. The 31,983 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain, with 34 new checks. The public API is unchanged. Signed beta.11 remains the baseline.

## Structural assertion diagnostics

The [56 separate probes](FOLLOWUP78-NEXT.json) isolate two remaining assertion cases. Both sessions match seven controls with the existing present/absent literals and an empty child count. The [other 49 results](FOLLOWUP78-NEXT-RESULTS.json) stop at compilation.

For assert_010, changing the flag literals to YES/NO or the count comparison to gt 0 independently causes refusal. Retain the base attribute presence check when generalizing the derived rule. For assert009, both singleton and unbounded required skip wildcards are unsupported even without the descendant predicate. Establish assessment limits and preserve skipped subtrees before adding the predicate. Include nested matches and same-local-name elements in other namespaces.
