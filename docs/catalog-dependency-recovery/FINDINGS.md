# Actual post-recovery blockers

| Original roots | First recovered-route refusal | Interpretation |
| --- | --- | --- |
| wild012, wild011, ctE018_a, ctE019_a | Chameleon include conversion outside profile | Missing texts are recovered. Effective namespaces, original QName/component identity and source-local defaults need a separate contract; wildcard/derivation co-blockers remain. |
| vc004 including vc003 | Assembly Valid; native compile reports Unsupported date facet | vc003 contains hypothetical `xs:last-day-of-month` under `vc:minVersion="5.0"`. The exposed gap is conditional-inclusion preprocessing before component checks, not an ordinary date primitive. |
| open205 | Unsupported schema attribute | The catalog assembler rejects root `defaultAttributes`; the single-document engine supports its bounded form. The recovered foreign library also requires broader complex import/context handling. Removing one attribute guard would not establish support. |
| schE4, anyURI_a002 | Only absolute namespace URIs admitted | Original target namespaces are relative; current bounded policy refuses them. One original import has no location, and the Japanese reference path is absent at the exact revision. No replacement URI is invented. |

All 11 original instance IDs remain Unsupported through both facades; no original admission or mismatch is hidden by counting schema failures as instance failures. Four controls match valid/invalid outcomes and two missing-document controls remain Unsupported. These counts repeat facades. First refusals are measured; additional co-blockers are nonexhaustive and not promises of eventual admissions.
