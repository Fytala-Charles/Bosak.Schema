# Cancellation during node path traversal

26 December 2026. Recorded before implementation at
cbb2873a622337c7d3ed56fb6dd5edf456bffc52. This host behavior change
uses the existing [node document contract](../../../src/Bosak.Schema/Assessment/NativeSchemaNodeDataDocument.cs)
and [cancellation review](../path-qualification/README.md).
No XSD interpretation, public signature or depth limit changes.

Observe the supplied token while walking child elements and after
selecting a segment. A cancellation observed there precedes a later
value, missing attribute or unsupported atomization result. Preserve
admission checks, path and name validation and session recovery.
Cancellation remains cooperative. No guarantee applies after the last
check. Test the original three-step API independently of the proposed
four-step option.

## Qualification

Run `python -B docs/schema-rc-readiness/path-cancellation/verify.py`
from the repository root. In a temporary build, seven operations
at three depths and two injection points produced 42 cancellations
with the supplied token and successful recovery. The shipped code
contains no injection points. The public consumer tests also check
pre-cancelled calls to all five operations.

The Release solution and isolated package consumer tests passed.
The [package receipt](package-replay.json) matches the width baseline
for nine dependencies, all 13 output hashes including the 196-case
audit, capacity hash and comparisons. Signed beta.12 remains the
release baseline. RC promotion stays on hold.

To reproduce, use the [width commands](../recursive-choice-width/README.md#reproduction).
In the commands and a temporary sibling copy of the width verifier,
replace `cw107` with `cancel113` and `alpha.107` with `alpha.113`.
Run that copy with `--save obj/cancel113-replay.json`. Compare the
dependencies, outputs, capacitySha256 and comparisons fields against
this receipt. Archive and assembly hashes identify this local build.
