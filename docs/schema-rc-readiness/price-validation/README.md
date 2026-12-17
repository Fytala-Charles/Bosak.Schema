# What the six stored validations protect

16 December 2026 | [Protocol](PROTOCOL.md) | [Trace](results.json) | [Instrumentation](count.py)

**Keep all six validations.** The count, transport and final checks are adjacent on this scalar path. The earlier validation can itself call mutable provider code after its last container ownership answer. Two intervening cache checks establish registration, without asking the provider whether it still owns the container. A successful trace cannot establish that the later check is redundant.

## Call map

The [original node reader](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs#L184-L205) handles one nonempty atomic value here. The map follows successful first and repeat reads on both native APIs. It describes the checks performed, without claiming continuous ownership after a callback returns.

| Site | What happened since the previous validation | What this call checks before proceeding |
|---|---|---|
| 1. Stored group | Lookup returned a group, or the reader captured a new group. | Rechecks the selected container and stored cells before the caller compares governing identity, tests nil and handles result shape. |
| 2. Provider before commit | Two CheckStored calls and snapshot membership verification surround local shape and registration work. | Checks the proposed group against the current operation before cache mutation. Failure here precedes installation. |
| 3. Commit result | Install selected the resident group, which can differ from the staged group. The result adopted that selection. | Checks the selected group between two cache membership checks before Commit returns. A failure at this boundary does not promise rollback of a completed installation. |
| 4. Count | The caller ran CheckStored after Commit. | Revalidates before exposing the registered count used in the caller's shape comparison. |
| 5. Transport | The caller compared the count with the staged cell length. | Revalidates before retrieving the registered scalar transport at index zero. |
| 6. Final | The caller assigned the transport to a local result. | Revalidates the group before a final CheckStored and return from atomization. This is an internal return boundary. |

[Registration and commit](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedScalarCache.cs#L220-L228) check operation membership before site 2. [Install and cache checks](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedScalarCache.cs#L132-L166) enforce different properties. Installation verifies registration activity, resolves an existing entry or inserts within capacity, and removes partial inserts if insertion throws. Cache membership checks verify the cache is open, the group belongs to it and the first entry still matches. The [registered view](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedScalarCache.cs#L254-L270) brackets sites 3 through 6 with those checks.

## Ownership and lifetime

Each [ValidateStored](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedContainer.cs#L185-L203) checks governing, declared and actual type ownership, the atom budget, original assessment identity and plain payload constraints. The [container checks](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedContainer.cs#L97-L112) also check operation membership, cancellation, input and issuer availability, environment, origin, authority and container binding. The [guarded issuer](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs#L213-L224) calls back into [original-node verification](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs#L83-L133), including node, facts, input and origin binding.

Both trace processes agreed on all 32 accesses each. Every site had nine CheckContainer calls, 18 input and 18 origin ownership questions at the guarded issuer, 162 CheckStored calls and 486 CheckFacts calls. The six bodies therefore account for 2,916 CheckFacts calls. Four surrounding CheckStored calls add 12 more. The remaining 1,340 on first access or 95 on repeat precede site 1. These reconcile to 4,268 and 3,023 respectively. The [timing intervals](../price-stage-time/README.md) include surrounding work.

### The two adjacent transitions

Between sites 4 and 5, and again between 5 and 6, the only nonzero traced count was two cache checks, one on each side of the transition. The final guarded ownership sequence within **every** validation was container, input, origin (trace code 123). The trace resets this code at each container question. It records only those three kinds of wrapper calls. Other checks and underlying provider calls can intervene.

The [issuer mutation study](../price-guard-experiment/issuer-review/README.md) demonstrated that a trailing input callback can revoke the container while leaving input ownership intact. The verifier reproduced the saved discrepancy inventory of three successful internal returns and five extra authority calls for a previously rejected change **inside** ValidateStored. No mutation was injected at these six sites in this study. The earlier result identifies a risk mechanism, without proving any particular call can or cannot be removed.

The next useful test is to revoke container ownership in the trailing input callback at sites 4 and 5 on a disposable provider, then record where unchanged Core first refuses, which callbacks still run and whether a transport reaches the caller. Include an unchanged-provider control and preserve the original behavior as the comparison. No optimization or release change was made.

## Replay

From the public Schema checkout use Python 3.11 or later, .NET 10, a public Core clone containing the [pinned revision](../price-beta12/plan.json) and the populated package cache.

```powershell
python -B docs/schema-rc-readiness/price-validation/replay.py $core --cache $cache
```

The [runner](replay.py) checks ten DLL identities, instruments only a temporary Core Runtime, compares two independent process outputs byte for byte and verifies all twelve [prior counters](../price-first-read/results.json) per read. It checks the saved issuer evidence without rerunning the earlier mutation suite. Each stored interval starts at entry and ends immediately before successful exit. The trace stores one common breakdown per access class after checking equality across the API, field and order combinations. Add `--output fresh.json` for a new receipt.
