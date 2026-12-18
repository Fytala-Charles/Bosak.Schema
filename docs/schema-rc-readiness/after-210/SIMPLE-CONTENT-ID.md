# Review of simpleContent IDs

18 December 2026 | [Audit](README.md) | [Controls](replay.py)

**Proceed only with a narrow experiment.** All three original cases use
the same ID and a named type extending xs:string. ctC001 and ctC008 have identical
schema text. The sample gives little
evidence for other derivations. This review changes no engine behavior.

## Specification basis for a future experiment

Use the 5 April 2012 Recommendations. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#element-simpleContent)
section 3.4.2 permits an optional unqualified ID on simpleContent and
an optional leading annotation before the derivation. Section 3.3.4.5
checks ID uniqueness at the validation root. [XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#ID)
sections 3.4.7 and 3.4.8 supply the NCName lexical rules and whitespace
collapse. Keep schema document metadata separate from instance IDs.

## Baseline controls

The [replay](replay.py) checks nine variants of ctC012 at efcd4483 using
both public catalog sessions. The instance is unchanged. The two passing
controls omit the wrapper ID. All seven refusals occur during compilation
with reason Attributes. Only the current behavior is measured.

| Wrapper ID | Annotation ID | Current result | Proposed result |
| --- | --- | --- | --- |
| Absent | Absent or foo123 | Valid | Valid |
| foo123, plain or padded | Absent | Unsupported | Valid |
| foo:123 or empty | Absent | Unsupported | Invalid schema |
| Padded foo123 | foo123 | Unsupported | Invalid schema |
| foo123 | Foo123 | Unsupported | Valid |
| Qualified m:id | Absent | Unsupported | Unsupported |

## Implementation boundary

Start with one named top-level complex type and one element using that
type in a single document, with an empty extension of xs:string. Resolve
the base as a QName. Keep restrictions, anonymous types, composition,
conditional declarations and additional metadata outside this experiment.
Preserve existing behavior when the wrapper ID is absent.

[Catalog assembly](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
prepares annotations separately on each document. The
[annotation visitor](../../../src/Bosak.Schema/Assessment/NativeSchemaAnnotations.cs)
removes annotations and owns a per-document ordinal ID set. Check the
eligible wrapper there before removal with ReadSchemaMetadataId and the
same set. Include annotation IDs in either traversal order. Leave payloads
opaque. Consume only the validated unqualified attribute after confirming
the complete shape. A change to CompileSimpleContent alone would lose the
annotation IDs. Broadening its attribute allowlist would also reach
restrictions and nested callers.

Before adoption, test direct and catalog entry points, both session types,
annotation order, unknown attributes, opaque payloads, duplicate IDs,
whitespace, non-ASCII names and cancellation. Verify that composed inputs
stay outside the new admission and unrelated Invalid or Unsupported
outcomes remain stable. Replay the original 196 instances and compare
exact case identities. Three additional valid verdicts are a hypothesis.
