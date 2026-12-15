# Date element replacements in closed catalogs

Recorded before implementation on 15 December 2026 on Schema revision `969478bbc6da9e72a95d8e02ee61517fe4454711`.

The immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.3.2 and 3.3.4 cover declaration mapping and validation. Sections 4.2.3 and 4.2.5 and appendices F.1 and F.2 govern chameleon namespace adoption and override transformation.

Admit a single global element replacement referencing the expanded built-in date name. Match the declaration by kind and name. Keep the replacement's QName bindings and retain other globals. For a no-namespace target inheriting the entry namespace, limit retained declarations to bare global string elements and preserve their source origins. For a same-namespace two-document cycle, admit only an empty override back to an entry consisting solely of the forward override. The return adds no declarations. Other graphs and arbitrary foreign type references remain outside this extension.

[Prior replay](SEQUENCE-BUDGET-REPLAY.json) and [authored date controls](SEQUENCE-BUDGET-OVERRIDE-RESULTS.json) are separate from the [W3C fixture revision](DELIVERY49-MANIFEST.json).

## Results

The [independent replay](DATE-OVERRIDE-REPLAY.json) matches 24 of 43 originals, up from 18. Both facades accept the valid date and reject the instance containing child elements in each of over018, over019 and over023. Only those six cases changed. Thirteen cases remain unsupported at assembly and six at compilation. No assessed instance has an incorrect validity result.

Eleven tests cover the original pairs, an invalid leap day, namespace aliases, retained siblings and refusal of unsupported types, unmatched targets and other cycles. The [qualification record](DATE-OVERRIDE-QUALIFICATION.json) checks local .52 against .51 and signed beta.11. All 33,700 source tests passed, including 31,284 public consumer tests that also passed against the isolated package. The public surface remains at 55 types and 663 members. All 24 retained outputs match .51 byte for byte, including the 35-case gate, the 79-case gap sample and the 747/748 earlier result. The [notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md) remains open.

## Follow-up diagnostics

[Authored schema variants](DATE-OVERRIDE-NEXT.json) and [their results](DATE-OVERRIDE-NEXT-RESULTS.json) are excluded from the sample. Removing just the date assertion from assert-simple007 and assert-simple008 makes their instances valid even with unbounded references. The originals require invalidity from assertion errors. For assert_033, replacing the date comparison with a maxExclusive facet preserves acceptance through the last union member. Verify the selected member as well as overall validity when implementing that assertion.

For zone302, bounding the equivalent durations alone leaves the identity constraint failure. Removing both constraints alone leaves an unsupported unbounded sequence. With both changes the two instances are valid. A solution must retain the original constraints and compare the durations by value.
