# cta0015 unbounded event reference preflight

The exact local package `Bosak.Schema.0.56.0-beta.11.16.nupkg` from Schema commit
`013dd80b30db8c249980c2cdf175e1bbb437eb12` replayed 36 observations. Scalar and node assessment agreed
through direct and closed-catalog compilation. The original schema and
both instances matched their pinned SHA-256 and Git blob SHA-1 digests.

| Control | Result on both routes |
| --- | --- |
| Unchanged unbounded schema, original instances | Unsupported at compilation |
| Finite maximum of 16, original instances | Negative instance Invalid, positive instance Valid |
| Finite maximum of 16, zero or 17 events | Invalid at assessment |
| Finite maximum of 16, one or 16 valid events | Valid, including mixed selectors and all 16 direct overrides |
| Finite maximum of 16, wrong temporal value in event 16 | Invalid through the ancestor's date selector |
| Finite maximum of 17 | Unsupported at compilation |
| Unbounded schema with the same boundary instances | Unsupported at compilation |

The catalog diagnostic identifies the complex-reference occurrence guard
in all unbounded and finite-17 controls. The finite-16 shape fits the
current expanded representation at 33 element states, 16 scalar states,
depth three and 17 possible attribute states. The existing extended
sequence evaluator limits a non-mixed owner to 16 matching occurrences.
The finite-16 control establishes the shape and selector behavior at that
boundary. The unchanged unbounded schema currently cannot reach assessment.

The next implementation can admit the sole required event reference in
the already qualified temporal graph, preserving the unbounded schema
maximum. Verify that 17 otherwise valid events return Unsupported for
capacity, zero events remain Invalid, and selector failures within
capacity stay Invalid. Keep the finite-17 and unrelated complex-reference
refusals as controls.

[Request](CTA0015-UNBOUNDED-PREFLIGHT-REQUEST.json) and [Replay](CTA0015-UNBOUNDED-PREFLIGHT-REPLAY.json)

- Package SHA-256 `bed61653fcdfd1a75d7ea0944e669bbbc737ce6a2fad45bffd79bb4a6f115d2b`
- Request SHA-256 `4af1693a4a6183ce22dd1b53b4477a1edd76bdfb57c369c15ac98e02072a0d55`
- Replay SHA-256 `5b07d0dc2799642589a5aa00560b0467fb000bd2d21624a1a6c81e7485cbf00f`
