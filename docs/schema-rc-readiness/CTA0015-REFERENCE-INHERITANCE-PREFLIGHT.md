# cta0015 reference and inheritance preflight

The exact local package `Bosak.Schema.0.56.0-beta.11.13.nupkg` from Schema commit
`ab0368fe2dd9ad52508c98a78e14c752f8fd630c` replayed 104 observations. Both assessment facades agreed
on every observation across direct and closed-catalog compilation.
The original schema and both instance byte sequences match the pinned
manifest by SHA-256 and Git blob SHA-1.
[Pinned fixtures](BETA11-BROADER-SAMPLE-MANIFEST.json)

| Control with the type alternatives removed unless stated | Result on both routes |
| --- | --- |
| Ordinary explicit strings, reference maxima 1, 4, 5 and 16 | Compile. Zero and above-maximum events are Invalid. One and at-maximum events are Valid. |
| Ordinary explicit strings, reference maximum 17 or unbounded | Compile Unsupported at the reference occurrence guard. |
| Omitted attribute type at doc, event or both | Compile Unsupported at the type QName guard. |
| Explicit string with inheritable true at doc, event or both | Compile Unsupported at the schema attribute guard. |
| Explicit string with inheritable false at doc or event | Compile Unsupported at the same schema attribute guard. |
| Original implicit inheritable attributes, finite reference | Compile Unsupported at the schema attribute guard. |
| Original type table, finite reference, selector-sensitive inputs | Compile Unsupported at the type table guard. |
| Union fallback with ordinary strings, same selector-sensitive inputs | All five inputs are Valid. |

Finite references through 16 already work on the reduced schema. The two
attribute declarations expose independent blockers. First isolate the
implicit attribute type on the two owners, then qualify inheritable use
and propagation along the original references. The selector controls
distinguish choosing a branch from simply accepting the union. An inherited
`date` rejects a gYearMonth, and a nearer inheritable `date` rejects a time
that would pass the default union or the ancestor's `time` branch. The
positive override and omitted-selector controls also use the original
temporal union.

The original valid and invalid instances still stop at compilation on both
routes. The work in this checkpoint is replay evidence.

[Request](CTA0015-REFERENCE-INHERITANCE-PREFLIGHT-REQUEST.json) and [Replay](CTA0015-REFERENCE-INHERITANCE-PREFLIGHT-REPLAY.json)

- Package SHA-256 `31a972f36e126883d2b6a2ccc0d909819a51ff0af1a115919a8da8a006a2d7d8`
- Request SHA-256 `7e8db1b9aae4b32dd5f8d979fa2f2969e97890fd4c54ceba4854740c97580471`
- Replay SHA-256 `01b32db9d83bb6d22be95238080d2d4444e0b1d3439dab1bbb66c611618bb265`
