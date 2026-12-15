# Independent XSD 1.1 sample and prerelease review

15 December 2026

This review adds regression tests and evidence only. It changes no engine semantics or specification adoption decisions. The W3C xsdtests fixture revision is `7bc3365c652a322f3d762021b3879eb92dae7e30`.

Before execution, freeze up to six groups each for override, assertion, alternative, openContent and keyref in that order. Use the Delivery 49 selection rules with salt `followup61-v1`, excluding the seven earlier samples by metadata group and Git blob. Keep every selected outcome. Compare the original 43 cases and this independent selection through both public sessions against signed beta.11 and the local package.

## Selection and reproduction

From the repository root, use a clean checkout of the pinned W3C suite and a fresh output directory.

```sh
python docs/schema-rc-readiness/select-delivery49.py --upstream <xsdtests> --output <directory> --follow-up
```

The [manifest](FOLLOWUP61-MANIFEST.json) and [request](FOLLOWUP61-REQUEST.json) contain 37 instances from 28 groups. Only four override groups remained eligible. Each other category supplied six groups. All 69 schema and instance paths matched their Git blob identities and SHA-256 hashes. None shared a group or input blob with the seven prior samples. Omitting `--follow-up` reproduced both original Delivery 49 files byte for byte.

## Results

The same public caller ran with the signed beta.11 assembly and with unpublished 0.56.0-beta.11.61. Each group used its closed catalog, the session limits from [BroaderSampleTests](../../tests/Bosak.Schema.PublicConsumer.Tests/BroaderSampleTests.cs) and the Unix epoch assessment context. A match requires successful compilation and the expected instance verdict through both sessions. Every other case returned Unsupported. The two session types agreed on every outcome.

| Independent sample | Cases | Signed matches | Local matches | Local unsupported |
|---|---:|---:|---:|---:|
| Override | 6 | 0 | 1 | 5 |
| Assertion | 7 | 1 | 1 | 6 |
| Type alternative | 8 | 0 | 0 | 8 |
| Open content | 8 | 0 | 1 | 7 |
| Key reference | 8 | 1 | 1 | 7 |
| **Total** | **37** | **2** | **4** | **33** |

The [local replay](FOLLOWUP61-REPLAY.json) retains both [signed matches](FOLLOWUP61-SIGNED-FOLLOWUP61.json) and adds over001 and s3_4_1v09. The earlier 43-case selection improved from [ten signed matches](FOLLOWUP61-SIGNED-DELIVERY49.json) to [43 local matches](MIXED-GROUP-REPLAY.json), unchanged from .60. The 35-case and 79-case selections remain green. The earlier 748-case replay retains the [notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md).

## Prerelease decision

Keep signed beta.11 as the published baseline. The regression results support the specific improvements since beta.11. The fresh sample still has limited coverage, particularly for type alternatives. It is a targeted selection and cannot estimate overall conformance.

The [qualification receipt](FOLLOWUP61-QUALIFICATION.json) records 2,423 internal and 31,488 public source tests passing. All 31,488 public tests passed again against the package with nine verified Core dependencies. The 44 additions cover 43 original cases and one integrity test. API comparisons with .60 and signed beta.11 retain 55 types and 663 members. All 33 Python and 22 Node workflow tests passed locally. No hosted release or publication was performed.

## Next investigation

The valid and invalid over010 instances share a date override. Catalog assembly currently requires an integer restriction for that replacement. The [15 separate diagnostic probes](FOLLOWUP61-OVER010.json) bypass the override to isolate the assertion grammar. They are excluded from all sample counts.

Both sessions rejected the original current-date expression and its uncast form. They also rejected the fixed threshold with `xs:date($value)`, even with a single occurrence. With the fixed threshold and plain `$value`, both sessions accepted the unbounded sequence declaration and returned Invalid before and at the threshold and Valid after it. [Probe results](FOLLOWUP61-OVER010-RESULTS.json)

Record immutable specification evidence before implementing date casts or changing override validation. Check the original and replacement declarations independently, then rerun the unchanged 37 cases.
