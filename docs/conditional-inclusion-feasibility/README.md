# Conditional-inclusion feasibility

The isolated minVersion/maxVersion experiment passes 31,533 source tests (2,234 internal / 29,299 public), preserving all 31,387 prior names and fixtures. Its 69 authored contracts through both facades plus eight native proofs add 146 experimental checks. Identical authored payloads have 138 passing production-baseline checks with explicit baseline expectations. API 55/663 and nine signed Core 1.86.0 payloads match. The unchanged original vc004/vc003 recovered-catalog case now matches through both experimental facades; shipping production still refuses it. Single-text samples remain pilot 21, structural 75 matches / 54 Unsupported and datatype 584 / 14, with zero mismatches/errors. Production source/tests/API/Core/version/controllers are unchanged; no new full package qualification or publication is claimed.

- [Contract](CONTRACT.md), [experimental adoption](ADOPTION.json), [69 payloads](CASE-PLAN.json)
- [Qualification](QUALIFICATION.json), [API review](API-REVIEW.json), [runtime identities](RUNTIME-IDENTITIES.json)
- [Baseline and proposed effects](AUTHORED-IMPACTS.json), [catalog trials](CATALOG-TRIALS.json), [sample results](SAMPLES.json)
- [Archived source](EXPERIMENT-SOURCE.zip), [source patch](EXPERIMENT-SOURCE.patch.txt), [execution evidence](EXECUTION-EVIDENCE.zip)
- [Chameleon preflight](../chameleon-context-preflight/README.md), [current matrix](CURRENT-MATRIX.json), [next production contract](NEXT-CONTRACT.md)

Run `python docs/conditional-inclusion-feasibility/validate.py` offline. Experimental test counts are not shipped product coverage. Existing production qualification is reused from the separately sealed 0.54 correction. Full XSD 1.1/PSVI/C45 remain incomplete; there is no normative coverage percentage.

Original W3C test material stays at its exact recovered pin with the [original notices and license](../catalog-dependency-recovery/LICENSING.md). Original bytes, expectations and sealed prior receipts remain unchanged.
