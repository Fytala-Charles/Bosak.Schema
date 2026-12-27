# Optional four-step paths

Recorded on 26 December 2026 before implementation at
e67dfbc9adb5b1275ea5afd391773042bc541806 for REQ-009.
The owner accepted [ADR-065](../../ADR-065-four-step-paths.md) on 27 December 2026.

Retain the 5 April 2012 [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
revision (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a),
sections 3.3, 3.4, 3.8, 3.9, 3.11 and 4.2.2, and
[Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.4. No schema shape or datatype interpretation changes.
Depth and width are host limits. Exceeding supported recursive choice
capacity returns Unsupported. The fourth index applies to all five
node path operations. The option permits five levels in both native
sessions, counting the root. Keep the 18-element limit and the
default three indexes and four levels.

See the [isolated experiment](../node-path-opt-in/README.md) and
[serialization review](../path-qualification/README.md).

## Qualification

From the repository root run

```powershell
python -B docs/schema-rc-readiness/four-step-paths/verify.py
python -B docs/schema-rc-readiness/path-cancellation/verify.py --with-option
```

The first command builds legacy clients against the cancellation
parent and replaces their Schema assembly with the candidate. Across
69 cases, legacy binaries and explicitly disabled clients both retained
257 typed reads per route. Enabled clients reproduced 318, an increase
of 61. Interleaved sessions, recovery and nil checks passed.
The second command verified all 98 injected cancellation outcomes,
original tokens and recovery. No test hooks ship in the package.

Release passed 2,553 internal and 33,263 public tests. The same 33,263
public tests passed against an isolated package. Default JSON omits
the new property and enabled settings round-trip. See
[ADR-065](../../ADR-065-four-step-paths.md) for older reader limits.
Production workload and memory acceptance remain open.

The Release solution and isolated package consumer tests passed.
The [package receipt](package-replay.json) matches the width baseline
for nine dependencies, all 13 output hashes including the 196-case
audit, capacity hash and comparisons. Signed beta.12 remains the
release baseline. RC promotion stays on hold.

To reproduce, use the [width commands](../recursive-choice-width/README.md#reproduction).
In the commands and a temporary sibling copy of the width verifier,
replace `cw107` with `option114` and `alpha.107` with `alpha.114`.
Run that copy with `--save obj/option114-replay.json`. Compare the
dependencies, outputs, capacitySha256 and comparisons fields against
this receipt. Archive and assembly hashes identify this local build.

See the [27 December package and memory review](../path-memory/README.md).
