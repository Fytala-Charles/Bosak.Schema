# Included substitution members and local declarations in elemZ021f

24 December 2026. Diagnostic review of the [group extension package](../groupb010v/package-replay.json)
from 4e036d95aa4d8b2a8a1b7c2618bd1f5800216d65 and the identical
tree at 2d46d1c267c17fee56cb5a7035340bad927c4c58.

The [entry schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/element/test115044_3.xsd)
declares a local string e in root and a separate global e with implicit
anyType. The [supplied include](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/element/test115044_inc.xsd)
has no target namespace. It declares an xs:int member e1 affiliated
with the global e. The original instance puts e1 under root. Its
expected verdict is invalid. Assembly stops before assessment.

## What the controls isolate

Each of the first five rows varies local declaration versus global
reference, implicit versus int or integer head, affiliation present
versus absent, and relative versus absolute namespace.

| Member location | Compiled | First result |
| --- | ---: | --- |
| Include without a target namespace | 0/24 | Unsupported schema attribute |
| Same include with qualified element form | 0/24 | Same refusal |
| Include with matching target namespace only | 0/24 | Source form defaults differ |
| Include with matching target and qualified form | 20/24 | Affiliated members with an implicit head stop at compilation |
| Entry schema | 20/24 | Same four compilation refusals |
| Additional catalog controls | 2/12 | Missing and empty libraries compile without e1 |

[Catalog assembly](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
routes the original element through CheckChameleonWildcardOwner in
[the projection code](../../../src/Bosak.Schema/Assessment/NativeChameleonProjection.cs).
That path accepts only the name attribute before requiring inline
complex content. Removing the affiliation alone still leaves type.
Removing both attributes reaches the child structure check. A foreign
target namespace is invalid. The alias, rebound, unbound and duplicate
controls stop at the attribute check, so they do not establish how
those bindings or duplicates would be handled after projection.

With matching defaults and a declared target namespace, the
[nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
requires a simple substitution head. In the admitted numeric controls,
the local string preserves whitespace and rejects e1 even when e1
validates independently. A global reference accepts an affiliated
e1 and yields integer 123 for the fixture. The same reference rejects
an independent e1. Malformed and out-of-range xs:int values fail.

## Next implementation boundary

Qualify projection of one supplied global member with its original
namespace bindings and declaration provenance. Separately test a
numeric member of an implicit anyType head. Keep local particles
independent from global substitutions and check both the member root
and a real global reference. Missing, rebound, unbound and duplicate
declarations need explicit tests. This review changes no engine
behavior or specification adoption.

## Replay

The [runner](replay.py) checks the pinned input, package assembly,
dependencies and original audit output. The [receipt](review.json)
records 132 distinct catalogs and 2,640 observations per session.
42 compile, 89 are unsupported and one is invalid. The reused
[reader](../particlesdb006-review/Reads.cs) compares 118 child values
and 118 XML exports per session. Global root probes check verdicts only.
The original sample stays at 187/196 with 116 valid matches, 71 invalid
matches and nine unsupported cases.

Use the signed beta.12 replay directory for `$payload` and the qualified
alpha.82.local Bosak.Schema.dll for `$library`.

```powershell
python -B docs/schema-rc-readiness/elemz021f-review/replay.py $payload $library
```
