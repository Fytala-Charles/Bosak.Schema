# d4_3_15ii12 assertion preflight

The unchanged schema and invalid instance come from W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. Both files match the Git blob SHA-1 and SHA-256 in the broader manifest. The schema combines three unbounded optional complex particles, two back references to `rootType`, and descendant-count assertions introduced on an extension and inherited from a base type. [Pinned fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json)

Both facades agree across 80 observations covering direct and closed-catalog compilation. All 24 supported controls match their expected validity. The other 56 return Unsupported at compilation. All 40 catalog assemblies succeed, and an independent rerun produces byte-identical replay output.

| Control | Observed result |
| --- | --- |
| Original, assertions removed, and recursion cut alone | Unbounded occurrence refusal |
| Bounds reduced to two, with and without assertions | Recursive complex-type refusal |
| Bounds reduced and back references replaced by anyType | Extension assertion shape refusal |
| Bounds reduced, back references replaced and assertions removed | Remaining structural owner refusal |
| Standalone string repetition with finite and unbounded maxima | Both assess as expected |
| Standalone direct-child count | Accepts one child and rejects zero or two |
| Standalone absolute and relative descendant counts | Both fail assertion name binding |
| Nested finite sequence with no assertion | All three controls assess as expected |
| Same nested sequence with absolute or relative descendant count | Both fail structural assertion grammar |
| Extension-local and inherited count, with outer and sibling controls | Both fail compilation before assertion scope can be assessed |

The first refusal depends on the owner and particle shape. The scalar control confirms separate support for unbounded repetition. Bounding the original source exposes recursion before assertion evaluation. Cutting the back references exposes distinct extension and structural guards. The nested control isolates descendant matching on a supported structure without recursion or extension.

## Qualification identity

The runner resolved the exact local `Bosak.Schema.0.56.0-beta.11.32` package used at the pushed `59d3e2cb` checkpoint. Its archive SHA-256 is `b8570a23bf782528cb422f9b4c0826e5bf33dfb28e07a368c6911342e7635896`. The loaded and packaged Schema DLL both match the prior receipt at `238efedcd743d22de9aff048389ac37765af0222ac87f862984311963b356721`. The preceding qualification supplies the full source and package suite results. [Baseline qualification](OPEN024-SUFFIX-RESTRICTION-QUALIFICATION.json)

- Request SHA-256 `3c2d0f88b4397f23d5f23124da9d3e50cb666c21a7673127c56e417e5aecc8c8`. [Replay request](D4-3-15II12-ASSERTION-PREFLIGHT-REQUEST.json)
- Replay SHA-256 `490f7c41fc3830097b1e198f9e91970b1451a12aa938a4eed0f218bbe8542dab`. [Replay results](D4-3-15II12-ASSERTION-PREFLIGHT-REPLAY.json)

## Next checkpoint

Qualify an owner-local descendant count on the finite nested sequence. Use both absolute and relative forms, a matching descendant below the direct child level, and counts of zero, one and two. Then move the assertion onto a derived owner and verify sibling and ancestor isolation before addressing the original recursive shape.
