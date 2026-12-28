# ADR-065 Optional fourth child index in native sessions

**Status** Accepted on 27 December 2026

**Date** 2026-12-26

**Deciders** Schema API maintainers

## Context

[REQ-009](FEATURE_REQUESTS.md) covers bounded native assessment.
A fifth recursive choice level requires a fourth index to reach a
leaf. Some callers rely on an exception at the fourth index, even
for existing nonrecursive models.

## Decision

Use an init-only Boolean `NativeSchemaSessionOptions.AllowFourStepPaths`.
Keep the existing constructor. False retains current limits and is
omitted by System.Text.Json. True admits five levels for recursive
integer choices and four indexes for every node path operation.
The root counts as one level and requires zero indexes.

## Consequences

### Positive

Callers can opt in per session. Both assessment routes agree on
depth and keep the same 18-element bound.

### Negative / Accepted Costs

Reflection exposes a new property and its accessors. Older strict
JSON readers reject the enabled flag. Permissive readers may silently
lose it. Enabled sessions can reach existing fourth-step nodes across
models. Production memory and workload acceptance remain open.

## Alternatives Considered

| Option | Reason to decline |
| --- | --- |
| Raise depth globally | Breaks existing fourth-index refusal behavior. |
| Raise only assessment depth | Leaves some valid leaves inaccessible by node path. |
| Add a required constructor argument | Requires callers to change existing construction sites. |

## Review on 27 December 2026

The [package review](schema-rc-readiness/path-memory/README.md)
confirmed the three expected reflected additions and unchanged default
JSON. Legacy clients retained their previous results.
On 27 December 2026 the owner accepted the opt-in fourth child
index and authorized merging #349 after checks. This decision covers
the API and its compatibility behavior. The [deployment targets](schema-rc-readiness/deployment-profile/README.md)
are provisional. The [local qualification](schema-rc-readiness/deployment-run/README.md)
missed four-worker latency targets. Release promotion requires separate review.

The [performance and release review](schema-rc-readiness/FOUR-STEP-REVIEW.md)
closes the local optimization investigation. Keep the existing lease
loop, monitor and validation order. Production acceptance requires
deployment measurements against agreed limits.

## References

- [Compatibility evidence](schema-rc-readiness/four-step-paths/README.md)
- [Serialization and cancellation](schema-rc-readiness/path-qualification/README.md)
