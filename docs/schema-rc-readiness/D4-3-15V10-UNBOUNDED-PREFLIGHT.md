# Unbounded named restriction preflight

The preflight ran the exact local `Bosak.Schema.0.56.0-beta.11.12.nupkg`
qualified at `602b2d5404e685f532a55eb78a26c9af696f5a13`. The original schema and instance match the pinned
fixture digests. Both assessment facades agreed on all 14 observations
across direct and closed-catalog compilation.

| Control | Result on both routes |
| --- | --- |
| Original unbounded base and restriction | Compile Unsupported |
| Unbounded base, finite restriction | Compile Unsupported |
| Finite base, unbounded restriction | Compile Unsupported |
| Both maxima finite | Valid |
| Unbounded string particle with 0 or 16 children | Valid |
| Unbounded string particle with 17 children | Assessment Unsupported |

The catalog compiler rejects the original at the extended particle shape
check. A sole unbounded string particle reaches assessment and uses the
existing 16-occurrence budget. That result confirms the budget behavior
for a scalar particle. The original local anyType particle needs its own
budget test because each occurrence can carry content.

An implementation can preserve the original unbounded maximum for
restriction compatibility and apply a separate assessed-occurrence budget.
Cover unbounded base to finite restriction and both-unbounded derivation,
and check that a finite base may not be widened to unbounded. Exercise
empty and content-bearing anyType children at the budget boundary, inherited
assertion failure within budget, and refusal above budget. Keep the aggregate
node, depth and attribute ceilings in force.

[Qualified package identity](D4-3-15V10-FINITE-QUALIFICATION.json) | [Request](D4-3-15V10-UNBOUNDED-PREFLIGHT-REQUEST.json) | [Replay](D4-3-15V10-UNBOUNDED-PREFLIGHT-REPLAY.json)

- Package SHA-256 `243eac1f1e2260291b4e2074068df65a671608ad24df2b52b0afa49664d6df5a`
- Request SHA-256 `df46c791ef0130b2047eb0f53f1f32c631c3cc1ee6da6053e8b04ad167681133`
- Replay SHA-256 `8f0bc3241542d706076809f1c1cae20af2586893a44ffc30a7c09b6a990bae5f`
