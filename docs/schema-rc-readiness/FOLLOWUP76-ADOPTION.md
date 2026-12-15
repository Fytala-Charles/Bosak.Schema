# Explicit temporal defaults and inherited chapter selection

Recorded before implementation on 15 December 2026 at Schema revision `f5882216f7de7c13fda13f01519d7349a4adf729`.

Use [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.2.2.2, 3.3.4.1, 3.3.5.6, 3.12.2 through 3.12.4 and 3.4.7. Apply [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) (SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`), section 3.3.10 for gYearMonth. Retain the attribute comparisons of [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/) sections 3.2 and 3.5.2.

* In the existing temporal union, allow a final untested gYearMonth member. When no test matches, this member governs both the referenced and standalone element. Omission retains the declared union.
* Accept a single chapter reference owner with two inline language alternatives. A physical selector takes precedence over an inherited one. Selected branches may omit the selector attribute declaration. Inherited values do not create physical attributes. Preserve xs:error when present and use the declared anyType when the default is omitted. Limit fallback content to a bounded leaf shape and retain the prior two-owner profile.
* Preserve occurrence and instance-type limits. General alternative expressions, new temporal types and arbitrary fallback subtrees remain outside this extension.

[Original instances](FOLLOWUP73-MANIFEST.json) and [diagnostic controls](FOLLOWUP75-NEXT.json) are separate from adoption evidence.

## Local qualification

Unpublished `0.56.0-beta.11.76` matches 17 of the [36 original instances](FOLLOWUP76-REPLAY.json) through both sessions. The remaining 19 return Unsupported. Both cta0014 and cta0009 now match their original valid and invalid instances through direct and closed-catalog loading. XML export and typed readback verified date and year-month selection, the original language attribute and the second chapter leaf.

All [30 diagnostic controls](FOLLOWUP76-CONTROLS.json) match. They cover explicit and implicit temporal defaults, inherited and overridden selectors, optional branch attributes and the error fallback. The implicit chapter fallback permits the selector attribute and at most one undeclared child with no nested elements or application attributes. The [qualification receipt](FOLLOWUP76-QUALIFICATION.json) records 34,343 passing source tests. The 31,918 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain, with 29 new checks. The public API is unchanged. Signed beta.11 remains the baseline.

## Integer content diagnostics

The [48 separate probes](FOLLOWUP76-NEXT.json) exercise named extensions of xs:int at the root and in finite and unbounded sequences. The [results](FOLLOWUP76-NEXT-RESULTS.json) show eight matches for plain content at the root and in a finite sequence. Four plain unbounded cases reach the occurrence restriction. The other 36 cases stop at the attribute restriction, including optional local uses, an inline even-number assertion and a required global string reference.

First isolate attribute support at the root and in finite sequences. Retain integer overflow checks and distinguish omitted optional attributes from missing required ones. Then address repeated occurrences in assert_014 and the separate alternative table in typeAlternatives_002.
