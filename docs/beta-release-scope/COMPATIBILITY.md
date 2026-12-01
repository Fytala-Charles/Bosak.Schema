# Published beta compatibility review

The exact signed `0.5.0-beta.1` package exposes 40 public types and 488 declared public member rows. The exact qualified `0.56.0-alpha.0.114` package exposes 55 types and 663 rows. The reflection comparison found zero removed types or rows. This checks exported names, declared public signatures and literal constants. It is a surface comparison rather than a blanket compatibility guarantee. [Package identities and reflected delta](API-COMPATIBILITY.json)

## Retained invoice caller

The original beta.1 Braid invoice caller passed against the published package and Core 1.81.17. With the same caller and the candidate package plus signed Core 1.86.0, it reached the historical assertion that namespaced decimal schemas must return Unsupported and stopped there.

A separate diagnostic kept the original workflow and logged that outcome before continuing. On beta.1 the namespaced schema compiled as Unsupported. On 0.56 it compiled as Valid, and the original unqualified invoice assessed as Invalid against it. The other assertions passed on both versions, including exact decimal reads, detached export, assertion rejection, attribute refusal, quota, cancellation, ownership and fixture state.

## Release decision

Treat the expanded namespace admission as an explicit behavioral compatibility change in the draft contract and release notes. The public signature inventory does not expose a blocker, but callers that branch on Unsupported can observe the enlarged profile. Review and accept that change before freezing scope.

The recommended version is `0.56.0-beta.1` if the reviewed release remains on the 0.56 line. A consumer-owned schema corpus remains the open workflow gate. The checked-in starter corpus and the retained Braid invoice provide public representative evidence. [Draft scope and corpus](README.md) · [Published beta contract](../BETA1_RELEASE.md)
