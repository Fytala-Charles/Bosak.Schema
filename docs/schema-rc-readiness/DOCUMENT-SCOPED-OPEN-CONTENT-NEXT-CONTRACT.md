# Document-scoped suffix default open content in open040

The pinned schema declares suffix default open content with appliesToEmpty true in the document that owns alpha and the mixed root. A separate included document owns beta. The positive original adds foreign content to alpha only. The negative original adds it to both alpha and beta. Both facades agree across 34 observations over the original pair and 15 controls. All inputs assemble. [Replay inputs](DOCUMENT-SCOPED-OPEN-CONTENT-PROBE-REQUEST.json) [Replay outcomes and binary hash](DOCUMENT-SCOPED-OPEN-CONTENT-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Original default, with or without extra content or appliesToEmpty | Compile Unsupported at the global schema child guard |
| Default removed and include retained | Empty children validate. An extra element under either closed type is invalid |
| Included type inlined with no default | Empty children validate. An extra element under the closed alpha type is invalid |
| Both types inlined with the root default, or default placed in the included document, or default in both documents | Compile Unsupported at the same global schema child guard |
| Schema default replaced by an explicit lax suffix on alpha | Compile Unsupported at the named open-content shape guard |

The existing default-open-content preparation covers a separate inline-owner shape. The explicit control reaches a second compile boundary for the named type with an empty sequence. The closed controls establish the include and named type resolution needed to test source ownership.

Next qualify an explicit lax suffix on the named alpha type with its original empty sequence. Then qualify the schema default using the declaring source document for each type. Verify that the original positive instance validates and the original negative instance rejects foreign content beneath beta. Retain the namespace condition and respect appliesToEmpty. [XSD 1.1 Structures, complex type XML representation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#declare-type)

## Explicit suffix adoption

The implementation adopts the XML representation and suffix mapping in §3.4.2 and the suffix validation rule in §3.4.4 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). This slice admits named element-only owners with an unadorned empty sequence and an explicit lax suffix. Existing wildcard namespace, scalar target, unknown leaf and resource limits apply. Schema-document default inheritance remains a separate slice.

## Source-document default adoption

The implementation adopts the source-schema mapping and appliesToEmpty rule in §3.4.2 and suffix validation in §3.4.4 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). Closed same-namespace catalog assembly projects bounded lax suffixes onto copies of the declaring source's named empty-sequence types and inline mixed root sequences. Existing wildcard and instance limits apply. This slice excludes chameleon and imported defaults, complex derivation, nested inline complex types, and overlapping declared particles.

Both public facades compile the original catalog. The original positive instance validates and the original negative instance fails under beta. Controls cover appliesToEmpty false, default ownership in either or both sources, namespace mismatch, and root suffix placement after the declared sequence. The request above retains the original fixture bytes and the historical results retain the earlier refusal.
