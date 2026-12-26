# Public node path review

26 December 2026. Reviewed at 01797e6e89e60c33adb6fa808f8039576fdd9da7.
Keep the three-step path limit for the width change.

## Contract

[NativeSchemaNodeDataDocument.ReadElement](../../../src/Bosak.Schema/Assessment/NativeSchemaNodeDataDocument.cs)
documents at most three zero-based child-element indexes. An empty
path selects the root. Four levels including the root need three
indexes. A wider sibling list changes the index values only.

The [shared resolver](../../../src/Bosak.Schema/Assessment/NativeNodeDataCore.cs)
checks document lifetime and rejects default paths and paths longer
than three before walking the element children. Missing or negative
indexes are also out of range. Attribute reads check their names
before resolving the owner. For an active document, a valid attribute
name where applicable and a four-index path, the following failures
are observable.

| Operation | Exception | Parameter |
| --- | --- | --- |
| ReadElement, ReadElementItems, IsNilled | ArgumentOutOfRangeException | elementPath |
| ReadAttribute, ReadAttributeItems | ArgumentOutOfRangeException | ownerElementPath |

The [consumer test](../../../tests/Bosak.Schema.PublicConsumer.Tests/RecursiveIntChoiceTests.cs)
checks all five failures and reads the deepest admitted leaf again.
It also reads 17 distinct leaves by index and as individual singleton
item sequences. The query result atom limit still applies per result.

## Implications for depth

In the [five-level experiment](../recursive-capacity-review/README.md)
six accepted documents had 61 leaves that scalar callers could read
but node callers could not reach. A change to the shared resolver
would affect every supported schema using these five operations.
There is no public signature change in the width candidate.

Before adopting a longer path contract, review its effect on existing
out-of-range behavior across all five operations. Test typed and nil
facts, owner attributes, ordered sequences, missing indexes, lifetime,
cancellation and export at the new boundary. Recheck resource costs
and assessment limits together. Until then, keep the existing XSLT
route for the deeper recursive workload.
