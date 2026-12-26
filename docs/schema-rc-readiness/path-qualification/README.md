# Session path API and cancellation review

26 December 2026. Recorded before running the experiment on source
06630380728ba814dfc32a83e496040b510430fb. No production changes.
Keep the [session opt-in scope](../node-path-opt-in/README.md) and its
XSD 1.1 Structures and Datatypes references unchanged. This review
concerns host behavior rather than schema semantics.

## Protocol

Build temporary copies with the current API, the proposed option and
an option with cancellation checks in the resolver. Compare exported
signatures and the default System.Text.Json shape. Exercise all five
node operations on the original quantity and local-key paths. Inject
cancellation deterministically while visiting a child and after
selecting a segment. Check the original token and require subsequent
usable document reads. Distinguish cancellation from missing attributes,
untyped containers and successful results. Keep injection out of timing
builds.

For local resource observations use a warmed session, one live document,
integer reads, XML export and disposal. Record elapsed time and caller
thread allocations per batch on the standard and extended paths. Keep
the document at the 18-element boundary and compare identical inputs
when assessing default overhead. Treat times as descriptive only.
The [price budgets](../recursive-capacity-review/README.md) apply to
a different workload. No production memory or latency limit is assumed.

## API decision

Retain the three-step default. The [temporary implementation](verify.py)
of `AllowFourStepPaths` adds an init-only Boolean to
NativeSchemaSessionOptions. The reflected public member comparison found
only its property and two accessors added. The existing constructor
remains intact. This is a source and behavior review of a proposed
option. No production API is added here.

The option affects both recursive assessment and all five node operations
on already supported models. Document both effects at the property and
the consuming APIs. Keep separate sessions when schemas need different
limits. The [original session experiment](../node-path-opt-in/README.md)
covers interleaved clients and the default behavior of old binaries.

### Configuration compatibility

The default System.Text.Json writer added an extra field even when the
option was false. The [cross-version checks](repeat.json) found that
old options read by the new client preserve false. In the reverse
direction an old strict reader throws JsonException for either value.
An old permissive reader ignores the field and loses an explicit opt-in.

The [omission trial](omission.json) applied JsonIgnoreCondition.WhenWritingDefault
to the property. Default serialization then matched the original bytes
and both older readers accepted them. The enabled setting round-tripped
with the new reader. Recommend omitting false and requiring a compatible
reader for true. This covers the tested serializer settings only.

## Cancellation

The [client](Client.cs.txt) cancels at each step of a three-index default
path and four-index enabled path, once during child enumeration and once
immediately after selection. Each operation has 14 trials. The client
checks token identity and successful element and attribute reads after
each trial. All three runs reproduced the following results.

| Operation | Original prototype | Checked prototype |
| --- | --- | --- |
| Element value, element items, attribute value, attribute items | 56 cancellations | 56 cancellations |
| IsNilled | 14 returned values | 14 cancellations |
| Absent attribute | 14 argument exceptions | 14 cancellations |
| Complex element without typed value | 14 unsupported results | 14 cancellations |

The original resolver relies on admission and downstream checks. Some
paths finish without entering the query runner. The revised experiment
passes the caller token to the shared resolver and checks it while
enumerating children and after each segment. It propagated cancellation
in 98/98 trials. These checks change error precedence even for default
clients. Review that behavior separately before adopting the public
option. The probes do not guarantee interruption after the last check.

## Resources

The [first run](results.json), [repeat](repeat.json) and
[omission run](omission.json) each contributed three process pairs.
The table reports medians of nine batches per row. Each batch assesses,
reads every leaf, exports and disposes three documents after one warm-up.
Instrumentation was absent during measurement. Each document has 18
elements including its root. The enabled three-step case uses the
same input as the default. The four-step case trades one leaf for a
container and therefore performs fewer reads.

| Build and path | Leaves per document | Scalar ms | Scalar bytes | Node ms | Node bytes |
| --- | ---: | ---: | ---: | ---: | ---: |
| Unmodified source, 3 steps | 15 | 3252.78 | 601792 | 3254.76 | 729640 |
| Checked default, 3 steps | 15 | 3339.00 | 601792 | 3368.91 | 729640 |
| Checked enabled, 3 steps | 15 | 3174.59 | 562152 | 3215.19 | 734896 |
| Checked enabled, 4 steps | 14 | 2985.45 | 540312 | 3014.95 | 727152 |

Default median allocations matched the control. Default elapsed medians
were about 2.7% higher for scalar and 3.5% higher for node. The fixed
within-process order and small local samples limit causal conclusions.
Caller-thread allocation does not measure peak or retained memory.

With a one-value cache, a second distinct node read was refused and
the first value remained readable. Exact export length passed at 271
and 273 characters respectively. One fewer character was refused.
Both sessions could assess another document after disposal.

## Reproduction and release scope

With the pinned Git history, Python, .NET 10 and cached dependencies,
run from the repository root with a fresh output filename.

```powershell
python -B docs/schema-rc-readiness/path-qualification/verify.py obj/path-review-repeat.json
```

The current runner includes the JSON and limit follow-ups in addition
to the initial checks. It builds the client against the unmodified
assembly and loads temporary variants with identical Core dependencies.
The injection callback exists only in temporary test builds.

Main at 06952db56f9f05ad7e65b7b2ae2bb91e96aaa29a has the same tree
as the [qualified #344 source](../node-path-opt-in/width-replay.json).
It supports 18 elements, four levels and three child indexes. Keep
deeper workloads on XSLT. The five-level option and cancellation change
remain experiments. The 196-case audit and price results are retained
from #344. Production workload requirements remain open and RC promotion
stays on hold.
