# String identity constraints in either particle order

Recorded before implementation on 15 December 2026 at Schema revision `d1d185ca120e00c97772d49eac148ccc06975975`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.11.2, 3.11.4 and 3.11.6 for selector and field binding, key uniqueness and reference correspondence. Apply [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 3.3.1 for string equality with preserved whitespace.

Bind the two distinct unbounded global element references by selector in either sequence order. Preserve existing namespace checks, the bounded string field shapes and the assessment limit. General XPath, multiple fields and arbitrary nested selectors remain outside this change. Use the original idK005 case from the [pinned review](FOLLOWUP73-MANIFEST.json).

## Local qualification

Unpublished `0.56.0-beta.11.84` matches 33 of 36 original instances in the [Unix epoch replay](FOLLOWUP84-EPOCH.json), up from 32. The date comparison in d4_3_15ii11 returns valid at the epoch and invalid as expected in the [1 January 2001 UTC replay](FOLLOWUP84-REPLAY.json), bringing the latter count to 34. Both sessions agree. Only addB047 and idH028 return Unsupported.

The [90 previous probes](FOLLOWUP84-CONTROLS.json) now yield 25 matches and 65 Unsupported. All ten newly matching controls use either direct or descendant selectors over unbounded global references. XML export and typed readback verified all four child strings in the original idK005 instance. Assessment preserves the distinction between 1 and 1.0.

The [qualification receipt](FOLLOWUP84-QUALIFICATION.json) records 34,593 passing source tests including 14 new checks. All 32,168 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain. The public API is unchanged. Signed beta.11 remains the publication baseline.

## Numeric and reverse reference diagnostics

Of [120 separate probes](FOLLOWUP84-NEXT.json), [20 match and 100 return Unsupported at compilation](FOLLOWUP84-NEXT-RESULTS.json). For addB047, plain finite rows work both under a local inline owner and at the root. Adding a key or allowing unbounded rows independently blocks both shapes. Start with finite rows and compare integer values such as 01 and 1 for equality. Then cover cyclic references, missing keys and the unbounded occurrence limit.

For idH028, references preceding keys work with an optional attribute and a single required string child on the reference owner. Removing the attribute or adding an optional child blocks compilation even without constraints. Isolate that particle shape before addressing the named type and catalog redefinition.
