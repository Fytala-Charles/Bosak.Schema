# Integer keys on qualified rows

Recorded before implementation on 15 December 2026 at Schema revision `cdd6c531c83258b45e01f395cb6c78075851602b`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.3.4, 3.9.4, 3.11.2, 3.11.4 and 3.11.6 for local element scope, sequence occurrences, key completeness, uniqueness and reference correspondence. Apply [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 3.4.13 for integer equality across lexical forms.

Limit this change to a single qualified local owner with a named table type. Each qualified row extends string with two optional unqualified integer attributes. Bind a required key and optionally a reference to it and a redundant unique constraint on the key field. Compare typed integers after all rows are assessed. Retain the 16-row assessment ceiling for unbounded particles. General selectors, composite fields and schema redefinition remain outside this change.

Use addB047 from the [pinned review](FOLLOWUP73-MANIFEST.json) and the [named row probes](FOLLOWUP83-NEXT.json).

## Local qualification

Unpublished `0.56.0-beta.11.85` matches 34 of 36 original instances in the [Unix epoch replay](FOLLOWUP85-EPOCH.json), up from 33. The date comparison in d4_3_15ii11 returns valid at the epoch and invalid as expected in the [1 January 2001 UTC replay](FOLLOWUP85-REPLAY.json), bringing the latter count to 35. Both sessions agree. Only idH028 returns Unsupported.

The [90 previous probes](FOLLOWUP85-CONTROLS.json) now yield 60 matches and 30 Unsupported. All 40 numeric cases match, up from five. The tests cover cycles, missing and duplicate keys, unmatched references and equality across integer lexical forms. XML export and typed readback verified all four integer attributes of the original addB047 document. Both finite and unbounded rows use the existing bounded assessment model.

The [qualification receipt](FOLLOWUP85-QUALIFICATION.json) records 34,618 passing source tests including 25 new checks. All 32,193 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain. The public API is unchanged. Signed beta.11 remains the publication baseline.

## Named rows and redefinition diagnostics

Of [80 separate probes](FOLLOWUP85-NEXT.json), [10 match and 70 return Unsupported at compilation](FOLLOWUP85-NEXT-RESULTS.json). A standalone named sequence works with or without the optional leading child. Repeating that type as a local element fails independently of the global key particle. Combining the local and global particles also encounters a reference occurrence check, and adding the constraints reaches a schema shape check.

Start with a bounded repeated named sequence. Then bind the child reference to the required terminal while preserving the optional prefix. Ordinary extension and catalog redefinition require separate work. The current catalog route requires a bare restriction where idH028 extends its original type.
