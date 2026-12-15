# Scalar self keys and duration references

Recorded before implementation on 15 December 2026 on Schema base `9145d6f47c818625756cb52e323e0ff977322fac` with the [local date assertion candidate](DATE-ASSERTION-QUALIFICATION.json).

The [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.11.2 through 3.11.6 define selectors, fields, key uniqueness, reference scope and identity tables. Sections 3.8.4 and 3.9.4 govern sequence occurrences. The [5 April 2012 XSD 1.1 Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) has SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`. Sections 2.2 and 3.4.26 cover equality and yearMonthDuration.

Limit the new self selector and self field route to closed sets of global string elements carrying a single key or reference apiece. A scalar reference cannot see a sibling root's key. For duration keys admit an unqualified root with one required yearMonthDuration key element and one repeated yearMonthDuration reference particle. Use original typed month counts, preserve declared minima, and limit actual values to sixteen. Other selectors, cross-document tables, arbitrary durations and general reference graphs remain outside these changes.

[Original results](DATE-ASSERTION-REPLAY.json), [scalar probes](DATE-ASSERTION-PROBE-RESULTS.json) and [duration probes](DATE-OVERRIDE-NEXT-RESULTS.json) precede these changes.

## Results

The [independent replay](SELF-REFERENCE-REPLAY.json) matches 30 of 43 originals. The thirteen remaining cases stop during assembly. Both facades agree on all outcomes. The positive name00505m1 document assesses the key owner. Assessing either reference root by itself is invalid because the key owner is outside the subtree. The [previous probes](SELF-REFERENCE-PRIOR-PROBES.json) change only for the isolated key owner.

Both zone302 instances now match. P2Y4M equals P28M and P01Y016M. P298M does not match. Additional tests cover negative and zero durations, invalid lexical input, unresolved constraints, duplicate names, missing required references and the shared limit. Fifteen references fit alongside the key. A sixteenth reference returns Unsupported.

The [qualification record](SELF-REFERENCE-QUALIFICATION.json) compares local .54 with .53 and signed beta.11. All 33,737 source tests passed, including 31,318 public consumer tests that also passed against the isolated package. The public surface remains at 55 types and 663 members. All 25 retained outputs match .53 byte for byte, including the 35-case gate, the 79-case gap sample and the 747/748 earlier result. The [notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md) remains open.

## Composition diagnostics

The [modified catalogs](SELF-REFERENCE-COMPOSITION.json) and [20 observations](SELF-REFERENCE-COMPOSITION-RESULTS.json) are excluded from conformance counts.

- In open045 removing only the schema default exposes the wildcard group restriction. Removing that group as well lets the positive document pass. The negative document with xml:lang remains Unsupported. The same outcomes occur with flat empty types.
- In open044 the redefine restriction still stops assembly after removal of the default and group. Both original instances use xml:lang. Both are unsupported with flat empty types.
- In over029 moving the replacement type directly into the entry exposes the separate foreign component restriction. The diagnostic that also removes imported components cannot assess either original instance.

## Versioning follow-up

The [conditional inclusion rules in section 4.2.2](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) allow an unrecognized versioning attribute to appear. The lowercase minversion in vc_001 is distinct from minVersion. The [case-sensitivity controls](SELF-REFERENCE-VERSION-PROBES.json) and [results](SELF-REFERENCE-VERSION-RESULTS.json) distinguish the behaviors with version 2.0. Correctly spelled minVersion removes the assertion and both inputs pass. Omitting the attribute retains the assertion and rejects 3. Lowercase minversion and a synthetic future marker still stop assembly. A future change should keep the six recognized predicates separate from extension attributes.
