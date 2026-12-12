# Repeated inner sequence preflight

The qualified package for Schema checkpoint `b910b05ffa9ac56866d5cab061a5a5d983f35ad3`
was used for 74 observations through direct and closed-catalog compilation.
Both native facades agreed throughout. Twenty observations matched their
expected assessment outcomes and 54 were Unsupported. Both unchanged
`assert005` instances remain Unsupported on both routes. The original
schema and instances match the fixture manifest's Git blob and SHA-256
identities. [Package qualification](ASSERT016-QUALIFICATION.json) ·
[Fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) ·
[W3C fixture terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT)

| Isolation | Result on both routes |
| --- | --- |
| Original, with or without the assertions | Unsupported. The closed-catalog diagnostic reports an unsupported schema attribute. |
| Isolated inner owner with the original group bounds | Unsupported with implicit attributes, explicit string attributes, or no attributes. |
| Isolated group with only its minimum or only its maximum specified | Unsupported even with no owner attributes. |
| Inner control with the same bounds on the required singleton group member, with explicit string attributes or no attributes | Compiles. An empty group and multiple in-range occurrences pass. A fifth `a` or `b` fails. The explicitly typed control also rejects missing `x`. |
| Same inner control with implicit attributes | Unsupported at attribute type resolution. |
| Both occurrence bounds moved onto their respective singleton particles, with explicit string attributes and the assertions removed | The repeated outer reference still fails at its occurrence guard. A singleton outer reference passes. |

The edited schema controls deliberately use the equivalent singleton
particle ranges to isolate compositor handling. They do not change the
original fixture inputs. [Replay request](ASSERT005-PREFLIGHT-REQUEST.json) ·
[Replay results](ASSERT005-PREFLIGHT-REPLAY.json)

## Proposed implementation order

1. Qualify explicit finite occurrences on the inner sequence containing
   one required singleton particle. Preserve its original declaration,
   count the particle within each `a`, and exercise zero, one, four and
   five occurrences. Keep general repeated multi-member groups separate.
2. Qualify the implicit attributes and the outer repeated global reference
   as independent controls. Keep the existing node, scalar and depth
   budgets when combining the two repetition levels.
3. Qualify descendant counting and preceding-axis behavior against each
   assertion's own subtree before replaying either original instance.
