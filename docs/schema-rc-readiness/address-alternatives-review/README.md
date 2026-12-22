# Nested address alternatives in s3_12ii04

22 December 2026. This review uses the [mixed title package](../mixed-title-restrictions/README.md)
at bfe91a118032c45523652566511ed7cac18094eb and the identical tree at
886f0871016eaa7975ea318f2ff2f3101e87bef0. No engine behavior changed.

The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/instance_invalid/S3_12/s3_12ii04.xsd)
omits minOccurs on the lax wildcard. Its minimum is one. Compilation stops
before assessing the expected-invalid invoice. The original combines
wrong-country sequences and malformed integers, so its result alone
cannot establish that either check works.

## Evidence

Both public sessions agreed on 196 frozen results and 67 instances
against each of ten schema variants. The [report](review.json) includes
11 compilation traces. A null assessment indicates compilation refused.

| Wildcard or other change | Observed behavior |
| --- | --- |
| Original, explicit minimum one or two, or exactly one | All four fail the optional wildcard check. |
| Minimum zero | The original invoice assesses invalid. Matching US and Canadian sequences pass with or without a street prefix. |
| Minimum zero with one item or one address allowed | Only the corresponding level rejects its two-record control. |
| Zero or one wildcard child | Two prefix elements fail even with a matching US suffix. |
| Optional strict or local-only wildcard | Both remain outside the compiled profile. |

With the optional lax wildcard, missing country uses the base type.
Unknown country and unknown address type fail their enumerations.
US and Canadian branches reject malformed integer leaves. The US branch
also rejects 2147483648, a qualified state and a second state after
the first one has started the declared sequence.

Three selected addresses across two items pass. Four small fallback
addresses in one item also pass. Four matching selected addresses
across two items return Unsupported, including with a bounded wildcard.
Changing the final zip to malformed text returns Invalid. Trace the
assessment limit separately before claiming coverage for larger invoices.

## Implementation boundary

Record the immutable specification revision and sections before changing
semantics. In NativeNestedSchema, retain the actual minimum in the mixed
base plan and inherited extensions. The assessment loop currently stops
at the first matching declared name even when the wildcard minimum is
unsatisfied. Consume required wildcard elements first, then give eligible
declared particles priority. Never resume the wildcard after that point.

Test a US address starting with two state elements followed by currency
and zip. With a required wildcard, the first state must satisfy the
wildcard and the second can start the suffix. With an optional wildcard
the same input already fails. Also check text-only fallback, missing
prefix, both countries, lower and upper bounds, and capacity refusals.
Preserve existing optional behavior and compare all 195 other originals.

## Reproduction

Use the signed beta.12 payload and qualified DLL from the linked package.
The [runner](replay.py) checks hashes and compares the regenerated report.

```powershell
python -B docs/schema-rc-readiness/address-alternatives-review/replay.py $payload $library
```
