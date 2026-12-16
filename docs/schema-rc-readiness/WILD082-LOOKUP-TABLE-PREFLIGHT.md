# wild082 strict lookup and table preflight

The exact local package `Bosak.Schema.0.56.0-beta.11.20.nupkg` from Schema commit
`3e9f23772186c5869c2fcf5a69de34ac8440063f` replayed 44 observations. Both facades agreed
across direct and closed-catalog compilation. The original schema and
instance match their pinned SHA-256 and Git blob SHA-1 digests.

| Control | Result |
| --- | --- |
| Original, and original with both tables removed | Unsupported at the ##local sequence wildcard |
| ##local with both declarations implicit anyType | Same compile refusal |
| ##any with both declarations implicit anyType | Declared name Valid. Unknown name and missing required suffix Invalid. |
| ##any with original typed local prefix and tables removed | Unsupported at the prefix shape check |
| ##any with implicit prefix and original typed global declaration | Compiles. Assessment refuses the typed global at the implicit-anyType check. |
| Original local or global table isolated | Each exposes a separate compile refusal |
| Two fixed same-name local positions with identical tables or equivalent quote and whitespace spelling | Both routes select integer and double restrictions. Malformed branch content is Invalid. Unmatched or omitted selectors use the declared string content. |
| Different target in the second local table | Invalid at compilation |
| Different target in the original global table | Still stops at the ##local wildcard guard |

The native checks confirm that strict lookup on the admitted ##any
control keeps the original local and global declarations distinct.
The paired local-table control likewise retains both local declarations
and the selected restriction type at each position. The local equality
check alone cannot establish equivalence between a local declaration
and a global declaration reached through the wildcard.

Start with ##local strict lookup on the implicit-anyType control.
Then isolate the typed prefix and typed global dispatch before binding
the original local and global tables. Use an unequal global target as
the negative consistency control once that path reaches the check.

[Request](WILD082-LOOKUP-TABLE-PREFLIGHT-REQUEST.json) and [Replay](WILD082-LOOKUP-TABLE-PREFLIGHT-REPLAY.json)

- Package SHA-256 `b63708ffa254196cef9842b5054167efd595defed5d718f8a57c7f4f06aa95e5`
- Request SHA-256 `2caa22dca7437514f14521054dc16c63f62b530f99035cbdcde09c225d27fc42`
- Replay SHA-256 `956a1d1454beae88a8af0c44a1ed5b7e86529d90caca6112613f2d1310d67c31`
