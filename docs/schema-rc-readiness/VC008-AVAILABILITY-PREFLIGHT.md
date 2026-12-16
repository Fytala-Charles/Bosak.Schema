# vc008 empty availability preflight

The unchanged schema and both original instances come from W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. Their Git blob SHA-1 and SHA-256 values match the broader manifest. The schema contains empty `vc:typeAvailable` and `vc:facetAvailable` predicates, an empty sequence, two attributes with omitted types, and an assertion guarded by `vc:minVersion="1.1"`. [Pinned fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json)

Both facades agree across 78 observations on direct and closed-catalog compilation. All 22 supported observations match expected validity. The other 56 return Unsupported, including 18 observations that stop at catalog assembly. A second run reproduces the replay byte-for-byte.

| Control | Observed result |
| --- | --- |
| Original pair | Availability predicate refusal |
| Each original empty availability predicate in isolation | Same refusal |
| Availability predicates removed | Retained comparison reaches the bounded assertion grammar refusal |
| Availability predicates and assertion removed, with empty sequence retained | Required and optional attributes assess as expected |
| Availability predicates removed and assertion gated at version 1.2 | Existing filtering removes the assertion and the attributes assess as expected |
| Empty sequence removed | The alternative owner route has separate assertion or attribute-type restrictions |
| Explicit attribute types, assertion retained | Existing empty-owner structural assertion refusal |
| Explicit attribute types, assertion removed | Required and optional attributes assess as expected |
| Standalone scalar with an empty availability predicate | Same availability refusal, including XML whitespace only |
| Standalone scalar with an empty unavailability predicate | Same refusal before exclusion can be observed |

The [XSD 1.1 conditional inclusion rule](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cip) excludes an element for an available predicate if any member is unknown. An empty list therefore preserves the element. For an unavailable predicate the rule excludes the element if every member is known. An empty list therefore excludes the element. The controls measure these cases independently of the original assertion.

## Package identity

The runner resolved the exact local `Bosak.Schema.0.56.0-beta.11.42` package used at the pushed `72a61c95` checkpoint. Its archive SHA-256 is `2fab61b508582d4e2e8e3c1d5809a28963296f1bcbd30b7cd4ece33d90dc7a94`. The loaded and packaged Schema DLL both match the prior receipt at `210a154b721467b120e4a84cf55e5c6d20a9e6738b4f029308b0a90684eae0ec`. The preceding checkpoint supplies the full source and package suite results. [Baseline qualification](D4-3-15II12-RECURSIVE-ASSERTION-QUALIFICATION.json)

- Request SHA-256 `ad48f92adaf87b84a85f6b2ae368e56da2461dade3db89bc7a44fbdd2c28d325`. [Replay request](VC008-AVAILABILITY-PREFLIGHT-REQUEST.json)
- Replay SHA-256 `36d86fb2acad4154b810936a3137a04a80519f01618a9c3dd5d4d504ce44e9b1`. [Replay results](VC008-AVAILABILITY-PREFLIGHT-REPLAY.json)

## Next checkpoint

Qualify empty availability and unavailability lists on their shared preprocessing path. Verify retention, exclusion, XML whitespace and composition with the existing version bounds through both compilation routes. Then qualify the retained `@x > 300` assertion on the original empty-sequence owner.
