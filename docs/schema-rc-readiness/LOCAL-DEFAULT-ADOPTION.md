# Default attribute groups in standalone catalog entries

Recorded before implementation on 15 December 2026 at Schema revision `fdae422c30020be2e50ba79669d2cb303bb1c7cf`.

The immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.2, 3.6.2 and 3.17.2 govern complex type mapping, attribute group definitions and schema document mapping.

For a catalog entry with no active include, import, redefine or override, preserve a default group QName in the entry target namespace, including the absent namespace. Delegate group resolution, attribute use validation and defaultAttributesApply to the existing compiler. Composed schemas retain existing restrictions. This does not add augmentation, new attribute types or default propagation between documents.

The [preflight](DELIVERY49-OPEN-REPLAY.json) uses [three unchanged instances](DELIVERY49-OPEN-REQUEST.json) from [W3C xsdtests revision 7bc3365](DELIVERY49-MANIFEST.json). Direct compilation matches each case. Both catalog facades stop at assembly.

## Results

The [route replay](LOCAL-DEFAULT-OPEN.json) now matches all six observations on both facades. The [full sample](LOCAL-DEFAULT-REPLAY.json) improves from 10 to 14 matches out of 43. The fourth gain is the original invalid s3_4_2_4ii11 instance, which omits a required attribute from an explicit group. The [paired controls](LOCAL-DEFAULT-CONTROLS.json) and [results](LOCAL-DEFAULT-CONTROL-RESULTS.json) verify both required groups with qualified Boolean values, missing attributes and invalid lexical input. For open035 both routes still refuse compilation. In total 19 cases stop during assembly and ten more during compilation. No assessed case has the wrong validity.

The [qualification record](LOCAL-DEFAULT-QUALIFICATION.json) compares local 0.56.0-beta.11.50 with .49 and signed beta.11. All 33,677 source tests passed, including 31,261 public consumer tests that also passed against the isolated package. The public surface remains at 55 types and 663 members. All 19 retained replay files match .49 byte for byte, including the 35-case gate, the 79-case gap sample and the 747/748 earlier result. The [notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md) remains open.

## Occurrence limits for follow-up

The [diagnostic variants](LOCAL-DEFAULT-BOUNDED-PROBES.json) change only occurrence maxima. The [results](LOCAL-DEFAULT-BOUNDED-RESULTS.json) do not count toward conformance. With Book limited to one or two occurrences, open035 rejects the root ID and accepts the child ID as expected. With maxima of four, five and six on the three union particles, d4_3_16v04 and d4_3_16ii04 give the expected valid and invalid outcomes. Setting each maximum to sixteen exceeds the corresponding representation budgets. All four originals still use unbounded maxima. Review how to enforce capacity on actual input counts while preserving the original cardinalities.
