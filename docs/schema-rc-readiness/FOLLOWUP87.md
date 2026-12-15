# Independent XSD 1.1 review after Follow-up 73

15 December 2026

## Selection fixed before replay

Use [W3C xsdtests revision 7bc3365](https://github.com/w3c/xsdtests/tree/7bc3365c652a322f3d762021b3879eb92dae7e30) and salt `followup87-v1`. Retain the five Follow-up 73 categories in order. Select up to six groups each for complex assertions, assertion facets, type alternatives, open content and key references. Exclude groups and Git blobs for schemas, dependencies and instances from all nine previous samples. Keep every selected outcome.

Compare signed beta.11 with the unchanged local package `0.56.0-beta.11.86` from Schema revision `2d6c0516ac215d06a14ea1f5a855d2a635dc07be`. Use both public sessions with closed catalogs at 1 January 2001 UTC and the Unix epoch. Record mismatches separately from unsupported inputs. This review changes no validation semantics or adoption decisions.

## Frozen regression coverage

[BroaderSampleTests](../../tests/Bosak.Schema.PublicConsumer.Tests/BroaderSampleTests.cs) now pins the Follow-up 73 manifest and request by SHA-256, checks 30 groups and 36 distinct instance IDs, and runs each through both public sessions at both dates. The regression set grows from 115 to 151 distinct instances. All 36 new cases match the original expectations at 1 January 2001 UTC. At the Unix epoch, d4_3_15ii11 returns Valid because its assertion compares the assessment date with 12 December 2000. The test checks that result separately. The [original expectations](FOLLOWUP73-MANIFEST.json) and [boundary checks](FOLLOWUP86-QUALIFICATION.json) remain unchanged.

The [qualification record](FOLLOWUP87-QUALIFICATION.json) covers 34,684 passing source tests. All 32,259 public tests also passed against the isolated .86 package. The 37 new checks comprise the 36 cases and one input check. All prior test names remain.

## Reproduction

From the Schema root, supply a clean checkout at the pinned revision and fresh output directories to the [selector](select-delivery49.py).

```sh
python -B docs/schema-rc-readiness/select-delivery49.py --upstream <xsdtests> --output <prior> --review
python -B docs/schema-rc-readiness/select-delivery49.py --upstream <xsdtests> --output <fresh> --review87
```

Both modes reproduced their manifests and requests byte for byte. All 83 metadata, schema and instance files in the new [manifest](FOLLOWUP87-MANIFEST.json) matched their Git blob IDs and SHA-256 digests. The [upstream copyright notice](../expanded-conformance/upstream/00COPYRIGHT) applies to the inputs and derivatives.

Use each [request](FOLLOWUP87-REQUEST.json) group?s root URI and document dictionary with the options in BroaderSampleTests. Assess each original instance with zero implicit timezone offset. A match requires successful compilation and the expected instance verdict through both sessions.

## Independent results

The same public caller produced byte-identical [public results](FOLLOWUP87-SIGNED.json) with signed beta.11 and local .86 at both dates. The [candidate diagnostics](FOLLOWUP87-REPLAY.json) separate six instances blocked by catalog assembly from 31 blocked after assembly. Four instances reached assessment, all with the expected verdict. Neither session reported a mismatch or harness error.

| Category | Groups | Instances | Matches on each version | Unsupported on each version |
|---|---:|---:|---:|---:|
| Complex assertions | 6 | 8 | 1 | 7 |
| Assertion facets | 6 | 6 | 2 | 4 |
| Type alternatives | 6 | 11 | 0 | 11 |
| Open content | 6 | 9 | 0 | 9 |
| Key references | 6 | 7 | 1 | 6 |
| Total | 30 | 41 | 4 | 37 |

These results describe a deliberately selected sample. They cannot establish overall XSD 1.1 coverage. Keep the 41 separate from the frozen regressions.

## Implementation priorities

The [98 diagnostic cases](FOLLOWUP87-PROBES.json) use 1 January 2001 UTC. Both sessions [matched 34 and returned Unsupported for 64](FOLLOWUP87-PROBE-RESULTS.json). Record specification evidence before each semantic extension.

1. Start with date comparisons against `current-date()`. All 12 controls without the facet match across scalar, repeated, list and union inputs. Adding either strict comparison blocks all 24 corresponding probes. Begin with the scalar before, equal and after cases. Keep the original expectation for assert_034 separate from the assessment date. Its 2009 and 2011 values are later than both frozen dates, so check an additional context after 2011 before interpreting its expected invalid verdict.
2. Isolate open014 and open020. All four open014 controls with the retained suffix match. Closing that restriction blocks four controls. All four mixed open020 controls match, while the element-only shape fails. For open004 and open031, removing annotations alone still leaves other compilation barriers.
3. Isolate temporal alternatives before adding substitution groups for cta0040 and cta0041. All 12 directly declared dateTime and dateTimeStamp controls match with either string or NCName attributes. All 24 single-alternative and repeated-alternative probes stop at compilation. Preserve timezone distinctions in both head and member types.
