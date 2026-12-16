# open024 suffix restriction preflight

The unchanged `open024.xsd` and `open024.v1.xml` come from W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. Both files match the Git blob SHA-1 and SHA-256 recorded in the sample manifest. The schema defines a named base with a required, unbounded leading `a` particle and optional `b` and `c` particles. The derived type keeps one required `a` and strengthens a suffix wildcard for the same namespace from `skip` to `lax`. [Pinned fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json)

Both facades agree across 100 observations covering direct and closed-catalog compilation. All 12 observations on supported controls match their expected instance validity. The other 88 return Unsupported at compilation, with zero harness errors. Catalog assembly succeeds throughout.

| Control | Observations | Result |
| --- | ---: | --- |
| Unchanged original | 2 | Refused by the named open-content owner guard |
| Named base with skip suffix and original or finite sequence | 22 | Same owner guard |
| Named base with lax suffix and original or finite sequence | 16 | Same owner guard |
| Named closed base with original sequence | 6 | Unbounded leading occurrence refused |
| Named closed base with finite sequence | 4 | Optional tail accepted and missing leading child rejected |
| Closed particle restriction with original sequence | 6 | Unbounded leading occurrence refused |
| Closed particle restriction with finite sequence | 6 | Existing direct-sequence restriction requires a base attribute |
| Suffix strengthening with unchanged particles | 8 | Base owner guard |
| Particle restriction with unchanged skip wildcard | 14 | Base owner guard |
| Inline skip suffix with a singleton particle | 8 | Existing inline profile requires lax |
| Inline lax suffix with a singleton particle | 8 | Valid suffix accepted and three invalid orders or names rejected per route |

The first diagnostic mentions named interleave even though the fixture uses suffix. The finite base controls isolate the named owner guard from the occurrence refusal. The finite closed restriction exposes a separate compatibility guard. The two derived wildcard controls still stop while compiling the base, so they give no assessment evidence for wildcard-strength comparison.

## Qualification identity

The runner resolved the exact local `Bosak.Schema.0.56.0-beta.11.28` package used at the pushed `90421cc9` checkpoint. Its archive SHA-256 is `e882aafc5a42fd525343381de537fc5dde8ee449efde851a61db8d87540a5766`. The loaded Schema DLL matches the packaged DLL and the prior receipt at `82a182dfe9714c5feba10ecc809794c9048b67fdbfd5642b639b4f6a056a4d8e`. This was a replay against those exact binaries. The preceding qualification supplies the full source and consumer suite results. [Baseline qualification](S3-4-1II02-DEFAULT-INTERLEAVE-QUALIFICATION.json)

- Request SHA-256 `92cfc7a9118a9d4337107a5999aa35a2d2567206d9db42deb9a7cb1c00fd89d5`. [Replay request](OPEN024-SUFFIX-RESTRICTION-PREFLIGHT-REQUEST.json)
- Replay SHA-256 `307129c8eeafd5825abddc86474ff7badcf7369929ec549693e2aaa21a7afe52`. [Replay results](OPEN024-SUFFIX-RESTRICTION-PREFLIGHT-REPLAY.json)

## Next checkpoint

Qualify a bounded named sequence with an explicit lax suffix first. The finite closed named sequence and singleton inline lax suffix already supply positive controls for its two parts. Then qualify the skip base and original unbounded leading particle before testing the restriction and the direction of the wildcard-strength change.
