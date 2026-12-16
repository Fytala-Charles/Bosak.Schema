# d4_3_15ii12 bounded named cycle preflight

The unchanged schema and invalid instance are pinned to W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. Both files match their recorded Git blob SHA-1 and SHA-256. The bounded original control caps the original occurrences at two and removes its assertions. The smaller controls reduce the model to local particles referencing one or two named types. [Pinned fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json)

Both facades agree across 52 observations on direct and closed-catalog compilation. All 14 supported observations match expected validity. The other 38 return Unsupported at compilation. All 26 catalog assemblies succeed. A second run reproduces the replay byte-for-byte.

| Control | Observations | Result |
| --- | ---: | --- |
| Original fixture | 2 | Unbounded occurrence refusal |
| Bounded original with assertions removed | 6 | Recursive complex-type refusal |
| Two-type optional singleton cycle, both declaration orders | 20 | Recursive complex-type refusal |
| Two-type cycle with finite repetition | 4 | Recursive complex-type refusal |
| Named self-cycle with an optional singleton edge | 6 | Recursive complex-type refusal |
| Acyclic cut at the back reference | 8 | Expected assessments |
| Finite unrolling with distinct named types | 6 | Expected assessments |

The same finite instance path is valid under the unrolled model and receives Unsupported at compilation under the cycle. Changing declaration order preserves the refusal. The compiler's named-type resolution guard fires before instance traversal or assessment capacity can be exercised. The existing chameleon recursive path uses a projected global self-reference, a distinct case from these local typed edges. [Existing recursive profile](CHAMELEON-RECURSIVE-ASSERTION.md)

## Qualification identity

The runner resolved the exact local `Bosak.Schema.0.56.0-beta.11.36` package used at the pushed `c77f4e41` checkpoint. Its archive SHA-256 is `6a25210dc39565baa65e885807b4a7c21f21a4b5de7cc352dede346a9eda`. The loaded and packaged Schema DLL both match the prior receipt at `5bba3ee9310acb4d462ebf380c64261403c03df499d5ee3f0ef2ca026ff6c987`. The previous checkpoint supplies the full source and package suite results. [Baseline qualification](D4-3-15II12-INHERITED-COUNT-QUALIFICATION.json)

- Request SHA-256 `4b02f4c077b5250a719b9bf712bff85d3258355398086fd8da03d098c81d956b`. [Replay request](D4-3-15II12-NAMED-CYCLE-PREFLIGHT-REQUEST.json)
- Replay SHA-256 `5460b066321471f27ae67089275fb0228b2b69d093fd557d553cc15532c011f3`. [Replay results](D4-3-15II12-NAMED-CYCLE-PREFLIGHT-REPLAY.json)

## Next checkpoint

Qualify the two-type optional singleton cycle. Bind the original type and declaration identities on both edges and verify the same finite instance paths as the unrolled control. Check wrong and duplicate edges and exercise an independent traversal cap on deeper instances. Finite repetitions and assertions follow separately.
