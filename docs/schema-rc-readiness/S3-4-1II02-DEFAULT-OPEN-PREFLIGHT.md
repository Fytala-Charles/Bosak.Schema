# s3_4_1ii02 default open content preflight

The exact local package `Bosak.Schema.0.56.0-beta.11.25.nupkg` at Schema commit
`635fe5e998661a1c2c0871384f8c91773f27d8b3` replayed 102 observations. Both facades agreed through
direct and closed-catalog compilation. The original schema and
instance matched the pinned SHA-256 and Git blob SHA-1 digests.

| Control | Result |
| --- | --- |
| Original, explicit interleave, omitted appliesToEmpty, or numeric false | Unsupported at the catalog default shape guard |
| Omitted mode with appliesToEmpty true | Same catalog default shape refusal |
| Explicit suffix with appliesToEmpty false | Unsupported at the bare-sequence guard for the named empty type |
| Schema default removed | Empty named child Valid. Content inside it and extras around the required child Invalid. |
| Explicit outer interleave with original named empty child | Unsupported at the inline owner guard, even when the wildcard is disjoint |
| Sole inline implicit-anyType child, disjoint explicit wildcard | Extras before and after the child are Valid. Omitting the required child is Invalid. |
| Sole inline implicit-anyType child, overlapping explicit wildcard | Unsupported at the particle/wildcard disjointness guard |

The original refusal persists when mode and Boolean spelling are made
explicit. The current catalog shape gate and the explicit assessment
shape need independent qualification. The original requires lax
interleave on the outer nonempty sequence and closed content for the
empty named type because appliesToEmpty is false. Once that shape is
admitted, the required unqualified child must still take precedence
over a matching interleave wildcard.

Start with an explicit disjoint interleave around the required named
empty child. Then isolate overlap routing before projecting the source
default. Preserve the controls where outer extras are accepted and
content inside the empty child is rejected.

[Request](S3-4-1II02-DEFAULT-OPEN-PREFLIGHT-REQUEST.json) and [Replay](S3-4-1II02-DEFAULT-OPEN-PREFLIGHT-REPLAY.json)

- Package SHA-256 `827827faad3c9752ab3ff7b07fa7914d59307db776d1970ca701af36df8e4dc8`
- Request SHA-256 `6b78366a6a384ba9383624d719afe49dedb0a6ea352981bcb416cdd9f0511866`
- Replay SHA-256 `eee367115dafa7b697f29088950f22f360e00f7721c4d77f2ad918389414e7b5`
