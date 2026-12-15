# Repeated named string sequences and direct extension redefinition

Recorded before implementation on 15 December 2026 at Schema revision `839b64ab5e9758f38ef8b336ad791185db234b1a`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.4.2, 3.4.4 and 3.4.6 for complex type extension, 3.8 and 3.9 for ordered occurrences, 3.11.4 for key correspondence, and 4.2.4 for redefinition. Apply [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 3.3.1 for string equality.

Admit a no-namespace named row with a required string terminal and an optional leading string element. Support an ordinary extension and one direct catalog redefinition extending the private original sequence. Permit repeated local rows preceding repeated global key owners. Preserve the existing bounded assessment model. General redefinition chains, arbitrary particle composition and general selector XPath remain outside scope.

Use idH028 in the [pinned review](FOLLOWUP73-MANIFEST.json), [paired controls](FOLLOWUP83-NEXT.json) and [isolated extension probes](FOLLOWUP85-NEXT.json).

## Local qualification

Unpublished `0.56.0-beta.11.86` matches all 36 original instances in the [1 January 2001 UTC replay](FOLLOWUP86-REPLAY.json), up from 35. Both sessions agree. The original idH028 instance now validates, and XML export and typed readback preserve all four references and their corresponding key attributes.

The [Unix epoch replay](FOLLOWUP86-EPOCH.json) matches 35 of 36. Neither context returns Unsupported. The single difference is d4_3_15ii11, where the original assertion requires `current-date() le @date` and the supplied date is 12 December 2000. Both sessions return Valid on 11 and 12 December and Invalid on 13 December 2000 UTC. The original expected outcome remains Invalid.

All [80 extension probes](FOLLOWUP86-EXTENSIONS.json) match, including standalone types, local rows, paired sequences and constraints. The [90 identity probes](FOLLOWUP86-CONTROLS.json) yield 80 matches. Ten cases with finite paired global references and identity constraints remain Unsupported. The paired unbounded profile assesses at most eight rows in each group. Excess rows return Unsupported. A single named row sequence without the key group shares the 16-value budget across rows.

The [qualification receipt](FOLLOWUP86-QUALIFICATION.json) records the date checks and 34,647 passing source tests including 29 new checks. All 32,222 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain. The public API is unchanged. Signed beta.11 remains the baseline. This review covers the selected instances only.
