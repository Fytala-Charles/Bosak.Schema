# Why wild064 stops at compilation

19 December 2026. Investigation against the [PR 233](https://github.com/Fytala-Charles/Bosak.Schema/pull/233)
candidate e437856616537f5ef26566353e1c4e3f285a9916 and its
[local package receipt](../scalar-references/package-replay.json).
No engine or frozen fixture changes.

## Original cases

The [W3C fixture](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/saxonData/Wild/wild064.xsd)
declares a named type with required local integer elements e and f,
then exactly one lax wildcard restricted to ##local. Global e has
type decimal. Global g is a byte in the substitution group of e.
After e = -12 and f = 42, the negative instance supplies e = 93.7
and the positive one supplies g = 6. Both sessions refuse the schema
before they can assess either instance.

## Controls

The [replay](replay.py) checks the original audit digest before running
80 combinations of two owner forms, eight sequence forms and five global
declaration sets. The owners are named and inline. The declarations
retain the original pair, change global e to integer, remove just the
substitution affiliation, retain only the head or remove both globals.
Each variant has both original XML instances and eight probes. Four extra
direct assessments use the closed named variant with original globals.
One additional inline singleton control qualifies the document root
and leaves its children unqualified.

| Sequence form | Schemas | Compile refusals in case rows | Valid | Invalid |
| --- | ---: | ---: | ---: | ---: |
| Two integers then lax local, lax unrestricted, strict local or skip local wildcard | 40 | 400 | 0 | 0 |
| Sole lax local or unrestricted wildcard without target namespace | 20 | 200 | 0 | 0 |
| Two integers alone, including direct global probes | 10 | 0 | 12 | 92 |
| Three explicit integers | 10 | 0 | 10 | 90 |
| Qualified root with sole unrestricted lax wildcard and no globals | 1 | 0 | 6 | 4 |
| Total per session | 81 | 600 | 28 | 186 |

All 814 observations agree across the scalar and node sessions. Only
the two original cases on the unchanged schema retain upstream expected
results. The other rows record diagnostic behavior. They do not add
conformance admissions. The candidate audit retains 78 refusals in 73 groups.

## Interpretation

With the original substitution group, local tracing reached the
[element and group expansion guard](../../../src/Bosak.Schema/Assessment/NativeModelGroups.cs).
Removing the affiliation alone reached the
[local particle reader](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs),
which also requires an element at that position. Replacing the wildcard
with an integer z or removing it allows compilation in every declaration
set. The [singleton route](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
requires a target namespace, an inline owner, no other declarations and
an unrestricted lax particle. It cannot cover the original sequence.

With the wildcard removed, direct global assessment accepts g = 6 and
rejects g = 128. It accepts e = 93.7 and rejects e = 1E2. The qualified
singleton without global declarations accepts both g values. These
controls isolate scalar validation from wildcard dispatch. Direct global
validation alone would accept the negative case's final decimal.

## Next implementation decision

Pin the immutable specification revision and the relevant particle,
wildcard, substitution and element declaration consistency rules before
changing semantics. Start with one required local lax tail following
two integer declarations. Preserve the existing generic sequence guards.
Test unknown local and foreign names, missing and extra children, global
byte range, and the same-name local integer and global decimal declarations.
Check both original instances and typed readback before widening the shape.

## Reproduction

Set `$payload` to the [signed replay](../BETA12-PUBLICATION.json) directory
and `$library` to the exact 0.57.0-alpha.24.local Bosak.Schema.dll from the
candidate receipt. The verifier checks the frozen input and assembly hashes
and runs Compare.dll in a temporary directory.

```powershell
python -B docs/schema-rc-readiness/wild064-review/test_review.py
python -B docs/schema-rc-readiness/wild064-review/replay.py $payload $library
```
