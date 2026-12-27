# ADR-065 Optional fourth child index in native sessions

**Status** Proposed

**Date** 2026-12-26

**Deciders** Schema API maintainers

## Context

[REQ-009](FEATURE_REQUESTS.md) covers bounded native assessment.
A fifth recursive choice level requires a fourth index to reach a
leaf. Some callers rely on an exception at the fourth index, even
for existing nonrecursive models.

## Decision

Propose an init-only Boolean `NativeSchemaSessionOptions.AllowFourStepPaths`.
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

## Package review on 27 December 2026

[Package and memory evidence](schema-rc-readiness/path-memory/README.md)
confirms the expected three reflected additions. The default live
managed memory medians matched the cancellation control in two local
runs. The review supports retaining the opt-in design. Approval and
production resource limits remain open.

The [default workload review](schema-rc-readiness/path-workloads/README.md)
passed the existing local limits for five workloads and eight price
pairs. These results cover the unchanged default behavior.

The [matched latency run](schema-rc-readiness/path-latency/README.md)
found a median of about 994 ms per four-step document on both
routes with 14 checked integer reads. Three-step medians were also
near one second. Evaluate deployment latency independently of API
compatibility.

[First and repeated reads](schema-rc-readiness/path-reads/README.md)
showed similar costs across the two depths. A fourth-step nil check
averaged about 2.3 microseconds in the median batch. Keep the existing
evaluation and lifetime checks.

Managed thread samples frequently included monitor entry during
atomization. Four separate single-session runs recorded zero monitor
contentions. Keep the existing monitor and lifetime checks.

In the [validation timing study](schema-rc-readiness/path-stages/README.md),
six stored-value validations accounted for about 68% of first-read
time and 96% of repeat-read time. No single site dominated.

Keep the existing lease loop. The [two-member experiment](schema-rc-readiness/path-lease-loop/README.md)
showed inconsistent timing changes when process order was reversed.
All 1,408 callback controls passed in temporary builds.

## References

- [Compatibility evidence](schema-rc-readiness/four-step-paths/README.md)
- [Serialization and cancellation](schema-rc-readiness/path-qualification/README.md)
