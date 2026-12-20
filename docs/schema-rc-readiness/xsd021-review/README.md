# Why both xsd021 instances remain unsupported

20 December 2026. The [string switch candidate](../string-switch-cta/README.md)
at 51ca9362502d26516f927cb114c5e79977d18b72 reproduces 76 expected valid,
50 expected invalid and 70 unsupported results across the frozen 196 cases.
Only suntest/xsd021 still contributes two refusals among the 69 remaining groups.
This investigation leaves the engine, signed beta.12 and RC hold unchanged.

The [original schema](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/sunData/combined/xsd021/xsd021.xsd)
imports bar and zot into foo. All three declare global integer attributes.
The negative instance supplies a malformed known integer under laxAny.
The positive instance has 14 children covering seven of the eight branches.
It includes malformed values under skip and declared foreign attributes under
strict. The positive instance omits strictLocal. Compilation stops before
either original instance reaches assessment.

## What the controls isolate

Each of three namespace mappings (unchanged, absolute imports, all absolute)
crosses four catalogs (both imports, either alone, neither) and 21 shapes.
Each shape gets the two original XML instances plus 12 probes. Only the two
cases under the unchanged schema retain upstream expectations. When foo
changes to urn:foo, the two original root names no longer match.

| Schema variants | Count | First observed compiler result |
| --- | ---: | --- |
| Relative imports present | 63 | Resolved import requires an absolute namespace URI |
| Absolute imports present | 126 | Foreign component outside the closed import profile |
| No imports, unbounded choice with complex or string branches | 6 | Occurrence requires a bounded integer |
| No imports, choice bounded at 14 | 3 | Repeated outer choice excluded |
| No imports, single choice with inline complex branches | 3 | Scalar alternative restriction |
| No imports, single string choice or isolated wildcard on root or sequence child | 51 | Compiled |

The reasons come from a local compiler trace. The replay checks public
statuses in both sessions. Each session has 2,814 compile refusals and
714 assessments (159 valid, 440 invalid and 115 unsupported). These counts
include diagnostic variants. In isolation, a root laxAny accepts a known
integer and rejects malformed input. Both root and sequence child laxAny
reject the malformed known value. An unknown target attribute passes on
the root but returns Unsupported on the child. Removing imports also removes
the foreign declarations required to check strictAny.

## Next implementation decision

Record immutable specification revisions, affected sections and deviations
before changing semantics. Start with catalog lookup for global attributes
from both supplied imports, including namespace identity, missing libraries
and collisions. Test child wildcard handling separately for strict, lax and
skip, including typed and untyped values. Then exercise repeated complex
choices under resource limits. A finite bound of 14 only describes the
positive example. Preserve the unbounded source declaration and rerun both
originals before claiming coverage.

## Reproduce

Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and audit196.input.json. Set `$library` to Bosak.Schema.dll from the
0.57.0-alpha.28.local [package receipt](../string-switch-cta/package-replay.json).
The replay checks the binary hashes and frozen output before running controls.

```powershell
python -B docs/schema-rc-readiness/xsd021-review/test_review.py
python -B docs/schema-rc-readiness/xsd021-review/replay.py $payload $library
```
