# Actual occurrence budgets for unbounded sequences

Recorded before implementation on 15 December 2026 on Schema revision `980fcb37d19596108d1b0175a6f88eef97afbc20`.

The immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.2, 3.4.4, 3.8.4 and 3.9.4 govern default attributes, complex content, ordered sequences and particle validation. The [original catalog replay](LOCAL-DEFAULT-REPLAY.json) and [finite diagnostic variants](LOCAL-DEFAULT-BOUNDED-RESULTS.json) use the separate [xsdtests fixture pin](DELIVERY49-MANIFEST.json).

Preserve unbounded particle maxima. Limit this extension to a standalone root with an opted-out default group and a repeated inline flat record, or an inline sequence of optional unbounded union elements with dateTime members. Keep existing group, union, facet and identity processing. Bound actual record counts by the nested representation budget and actual scalar children by sixteen across the sequence. Capacity exhaustion returns Unsupported. In-budget occurrence, order and value violations remain Invalid. General unbounded content models remain outside this profile.

## Results

The [independent replay](SEQUENCE-BUDGET-REPLAY.json) matches 18 of 43 originals. Only open035.n1, open035.v1, d4_3_16v04 and d4_3_16ii04 changed. Both session types agree. Nineteen cases stop at assembly and six at compilation. The counts apply to this sample only.

The [paired request](SEQUENCE-BUDGET-REQUEST.json) retains the original schemas. The [34 results](SEQUENCE-BUDGET-RESULTS.json) cover four original instances and thirteen authored controls on direct and catalog routes. The [prior default group controls](SEQUENCE-BUDGET-PRIOR-CONTROLS.json) change only for the open035 pair on both routes.

- Each Book consumes five scalar slots. Three records fit. A fourth exceeds capacity. Empty content, absent IDs and duplicate IDs fail validation. The root still opts out of default attributes.
- Each temporal union element consumes one slot. Sixteen values fit in one particle or across several. Seventeen exceed capacity. The original order and each union's member order remain significant.

The [qualification record](SEQUENCE-BUDGET-QUALIFICATION.json) compares local .51 against .50 and signed beta.11. All 33,689 source tests passed, including 31,273 public consumer tests that also passed against the isolated package. The public surface remains at 55 types and 663 members. Nineteen retained outputs match .50 byte for byte, including the 35-case gate, the 79-case gap sample and the 747/748 earlier result. The [notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md) remains open.

## Next override case

The original over018 catalog refuses a global element replacement typed as xs:date because the type namespace differs from the schema target. In [authored variants](SEQUENCE-BUDGET-OVERRIDE.json), a local type restricting xs:date succeeds through override. A flat schema declaring doc and para directly also works. The [twelve results](SEQUENCE-BUDGET-OVERRIDE-RESULTS.json) cover valid and invalid dates, child content and the retained sibling declaration. Review built-in type references on the same-namespace override route first. Chameleon targets and cycles remain separate.
