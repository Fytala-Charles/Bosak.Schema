# Independent XSD 1.1 review

15 December 2026

Before replay, select up to six groups each for complex assertions, assertion facets, type alternatives, open content and key references, in that order. Follow-up 61 used the four remaining eligible override groups, so this selection replaces override with complex assertions. Use salt `followup73-v1` and exclude groups and schema, dependency or instance Git blobs from all eight previous samples. Keep every selected outcome. Compare signed beta.11 with the unchanged .72 package through both public sessions. This work changes no validation semantics or specification adoption decisions.

## Selection and reproduction

Use a clean checkout of [W3C xsdtests at 7bc3365](https://github.com/w3c/xsdtests/tree/7bc3365c652a322f3d762021b3879eb92dae7e30). Run the [selector](select-delivery49.py) from the Schema root with a fresh output directory.

```sh
python -B docs/schema-rc-readiness/select-delivery49.py --upstream <xsdtests> --output <directory> --review
```

Compare the generated files with the [manifest](FOLLOWUP73-MANIFEST.json) and [request](FOLLOWUP73-REQUEST.json). All 78 Git blobs verified, including 67 schema and instance paths. The original selector modes reproduced the Delivery 49 and Follow-up 61 manifests and requests byte for byte. The [upstream copyright notice](../expanded-conformance/upstream/00COPYRIGHT) applies to the W3C inputs and their derivatives.

## Results

The same public caller ran against [signed beta.11](FOLLOWUP73-SIGNED.json) and unpublished 0.56.0-beta.11.72. The [candidate replay](FOLLOWUP73-REPLAY.json) adds assembly and compilation diagnostics. Both sessions used closed catalogs, the Unix epoch and the options in [BroaderSampleTests](../../tests/Bosak.Schema.PublicConsumer.Tests/BroaderSampleTests.cs). A match requires successful compilation and the expected instance verdict through both sessions.

| Selection | Instances | Signed matches | Candidate matches | Candidate unsupported |
|---|---:|---:|---:|---:|
| Broader gate | 35 | 4 | 35 | 0 |
| Delivery 49 | 43 | 10 | 43 | 0 |
| Follow-up 61 | 37 | 2 | 37 | 0 |
| Fresh complex assertions | 7 | 0 | 0 | 7 |
| Fresh assertion facets | 8 | 0 | 0 | 8 |
| Fresh type alternatives | 8 | 0 | 1 | 7 |
| Fresh open content | 7 | 0 | 0 | 7 |
| Fresh key references | 6 | 1 | 1 | 5 |

The 30 fresh groups contain 36 instances. Both versions matched s3_11_2v06. The candidate also matched s3_12v05. Five candidate cases stopped at catalog assembly and 29 more at compilation. Both session types agreed throughout, with no incorrect verdicts or harness errors. The samples target specific features and cannot estimate overall conformance.

The [qualification receipt](FOLLOWUP73-QUALIFICATION.json) records the package and assembly identities, replay hashes and 34,249 passing source tests. All 31,824 public tests passed again against the isolated .72 package. The 38 new checks pin the two Follow-up 61 inputs and require all 37 expected verdicts. The fresh sample remains exploratory.

## Recommended order

The [51 separate probes](FOLLOWUP73-PROBES.json) yielded [18 matches and 33 unsupported cases](FOLLOWUP73-PROBE-RESULTS.json). They isolate three areas for further work.

1. For idL060 and idL063, start with explicit child axes and namespace wildcards in the existing closed string table. Named fields and bare wildcards already handle matches, absent targets and multiple values. Both catalog and direct compilation refuse `child::*` and `myNS:*`. Preserve the distinction between the row namespace and a foreign namespace.
2. For assert_007 and d4_3_15v07, isolate inherited length comparisons. The suffix test alone passes, while `string-length($value) gt 3` alone is unsupported. Assess the negated suffix and length conjunction in d4_3_15v05 separately.
3. For open025, separate particle repetition from interleave. The closed finite integer and date sequence passes. The closed unbounded variant fails at occurrence parsing, and finite interleave still requires singleton string particles.

Record specification evidence before each semantic extension. Keep the original inputs and results immutable.
