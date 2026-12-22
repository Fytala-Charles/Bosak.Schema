# Conditional xs:error in s3_12ii05

22 December 2026. This review uses the [bounded restriction package](../bounded-anytype-restriction/README.md)
at f93eff9e9e7c68fc5e200e3f7e347428c49476bf and the identical tree at
5b5055523db78cc1788d8503db7d3f2e245cb05e. No engine behavior changed.

The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/instance_invalid/S3_12/s3_12ii05.xsd)
allows one through five unqualified titles. The text test selects a
named restriction. The number test selects xs:error. The original
instance has a text title followed by a number title. Its expected
result is Invalid. Both sessions stop at compilation with Unsupported.

## Evidence

The [saved traces](review.json) cover the original and twelve tables
with 61 instances each. The replay verifies both sessions on the
196-case audit before varying the tables. Each table receives the
original instance, six selector spellings or omissions at counts zero
through six, all 15 placements of one number among one to five titles,
a foreign title, an unknown name and an empty number title.

| Tables | Count | Observed outcome |
| --- | ---: | --- |
| Original, error as default, named tests without default | 3 | Expected the declared mixed type as default |
| Explicit, reversed with and without default, error only with default, both overlap orders | 6 | Expected lexical equality and a named target |
| Text test alone | 1 | Outside the finite table shape |
| Named tests or text test with declared default | 2 | Each admits 47 instances and rejects 14 |

Of 732 observations, 610 stop before assessment, 94 validate and 28
are invalid. Both admitted controls accept the original instance and
all 15 number placements. Neither control preserves the error branch.
The two overlap orders fail during compilation, so these results do
not establish runtime precedence for overlapping tests.

## Implementation boundary

The [mixed table compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L3242)
requires the last entry to be an untested declared default and checks
tested targets against named definitions. The [lexical selector](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L402)
returns the first matching plan or null. The [assessment path](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L6664)
can use the declared container when no plan is selected.

Before implementation, record the specification revision and scope.
Keep an explicit error selection distinct from a missing match. Preserve
first-match order and use the declared type for unmatched values in
the original table. Check every title independently, including an empty
number title, and verify exact selector spelling, path reads and export.
Retain existing exclusions for instance type overrides. Keep this
diagnostic receipt unchanged for comparison.

## Reproduction

Use the signed beta.12 replay directory and the qualified local DLL
from the linked package. The runner verifies the binary and audit hashes.

```powershell
python -B docs/schema-rc-readiness/error-alternative-review/replay.py $payload $library
```
