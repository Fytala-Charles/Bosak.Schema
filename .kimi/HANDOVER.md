## Architecture documentation handover

Last updated: 2026-12-29. Source baseline `132e8afc6008fde7a38651dde25b1f19f324304e`. SCHEMA-DOCS-001 covers schema compilation, native evidence and ownership. The overview links three subsystem guides. Record activity in `docs/DEVELOPMENT_HISTORY.md`. The [overview](../docs/ARCHITECTURE.md) links the intact historical file. No product behavior changed.

## Current handover

Last updated: 2026-12-28

The owner approved [RC1 preparation](../docs/schema-rc-readiness/RC1-ACCEPTANCE.md)
on 28 December 2026. Freeze features and qualify the exact candidate
before promotion. Signed beta.12 remains the published baseline.
Benchmarks fluctuated while other tests shared the machine. Isolated
performance testing is deferred to deployment qualification.

The [four-step review](../docs/schema-rc-readiness/FOUR-STEP-REVIEW.md) closes the local
optimization investigation at 57d1b117. Keep the existing lease loop,
monitor and six stored-value validations. The owner accepted
[ADR-065](../docs/ADR-065-four-step-paths.md) on 27 December 2026.
[PR #349](https://github.com/Fytala-Charles/Bosak.Schema/pull/349)
adds an optional fourth child index and a fifth recursive choice
level within 18 elements. The three-step default and 196-case audit
remain unchanged.

Main at a1554345 includes #349. The [local qualification](../docs/schema-rc-readiness/deployment-run/README.md)
met the [provisional targets](../docs/schema-rc-readiness/deployment-profile/README.md) for
validation at all steady levels and typed reads at one and two workers.
Four workers missed five typed latency limits. The two-hour soak stayed
within the memory limits.

The [four-worker placement repeat](../docs/schema-rc-readiness/deployment-placement/README.md)
met the provisional limits on both CPU sets across 52,685 steady
requests. The earlier slowdown remains unexplained.

At [four scheduled requests per second](../docs/schema-rc-readiness/deployment-arrivals/README.md),
two workers missed both price limits including queue time. Four
workers met all provisional targets. Test four workers first at this
rate on dedicated hardware, with one active request per session.

### Earlier checkpoints

The [26 December timing evidence](../docs/schema-rc-readiness/lifecycle-disposal-followup.md#timed-observation-on-26-december-2026)
shows the admitted worker timed out before release in run 51892842243.
The test now observes a dedicated disposal completion signal. Both
cases passed ten repetitions and the full Release suite passed locally.
Production behavior is unchanged.

Open [disposal synchronization follow-up](../docs/schema-rc-readiness/lifecycle-disposal-followup.md) for runs 50998008645 and 51282240754. The test now records monotonic timing and both worker outcomes on failure. Both cases passed ten local repetitions. The cause remains unresolved.

[#345](https://github.com/Fytala-Charles/Bosak.Schema/pull/345)
merged at ac7ad4dd7f995e8d9a3d74d663e7d2c481450809. Draft #346 now
targets main and #347 targets #346. The [cancellation fix](../docs/schema-rc-readiness/path-cancellation/README.md)
checks child traversal and selection in all five node operations.
All 42 injected cancellations preserved token identity and permitted
reuse. The three-step limit and public signatures are unchanged.
Signed beta.12 remains the baseline and RC promotion stays on hold.

[#344](https://github.com/Fytala-Charles/Bosak.Schema/pull/344)
merged at 06952db56f9f05ad7e65b7b2ae2bb91e96aaa29a with the qualified
18-element tree. Draft #345 at c48243ab targets main and #346 at
06630380 targets #345. The [path API review](../docs/schema-rc-readiness/path-qualification/README.md)
found 42 late cancellation cases in 98 probes. Temporary resolver
checks propagated all 98. Omitting the false option preserved default
JSON. Review cancellation precedence separately before adopting the
option. Production retains three child indexes. Signed beta.12 remains
the baseline and RC promotion stays on hold.

[#343](https://github.com/Fytala-Charles/Bosak.Schema/pull/343)
merged at 1544f10b3ecd977865b8218f0ef135b464e6aa49. Draft #344 at
f0167c77 includes main and passed fresh qualification. Draft #345
at cddb2bbc targets #344. The [isolated session option](../docs/schema-rc-readiness/node-path-opt-in/README.md)
preserved the default results for previously compiled and explicitly
disabled clients. Enabled sessions read all 318 values per route.
The option remains experimental. Main retains 16 elements and #344
allows 18. Both retain three-step node paths and 196/196 audit results.
Signed beta.12 remains the release baseline and RC promotion stays on hold.

[#342](https://github.com/Fytala-Charles/Bosak.Schema/pull/342)
merged at 717ff791e90feba8e5bac317454d7a774fcbde8f. Draft #343 at
dd7e6d78 targets main and #344 at e7fbbdd1 targets #343. The
[compatibility and integration review](../docs/schema-rc-readiness/node-path-compatibility/README.md)
confirmed all 196 audit results and all 13 frozen hashes on main.
A temporary four-step resolver changed behavior for existing keyed
documents. Preserve the three-step default. Main supports four levels
and 16 elements in recursive int choices. The width candidate supports
18 elements. Signed beta.12 remains the release baseline and RC promotion
stays on hold.

[#341](https://github.com/Fytala-Charles/Bosak.Schema/pull/341)
merged at 6b89f45e7fdbfdf05dbb37b46b31e1fbba08b1be. Draft #342 at
4d9fb6aa targets main and #343 at 01797e6e targets #342. The
[width candidate](../docs/schema-rc-readiness/recursive-choice-width/README.md) admits 18 elements
at four levels. Both sessions reproduced 69 cases and 257 reads each.
The [path contract](../docs/schema-rc-readiness/recursive-choice-width/NODE-PATH-REVIEW.md)
remains at three indexes. All 13 frozen hashes and the 196/196 audit
are unchanged. Keep the existing XSLT route for deeper inputs.
Signed beta.12 remains the release baseline and RC promotion stays on hold.

[#340](https://github.com/Fytala-Charles/Bosak.Schema/pull/340)
merged at 4419ab6c847737217f44959c3d1a38e58af601f9. Draft #341 at
603ebd64 targets main and #342 at 1d25924d targets #341. The
[capacity and price review](../docs/schema-rc-readiness/recursive-capacity-review/README.md)
found 61 inaccessible node values with five levels. Next qualify
four levels and 18 elements separately. The #342 limits remain
four levels and 16 elements. Both native routes passed two rounds
of local price regression checks. Production budgets remain open
and RC promotion stays on hold.

[#339](https://github.com/Fytala-Charles/Bosak.Schema/pull/339)
merged at 5fd3a54139a132f6ef88eab984b66f26261bc1a1. Its tree matches
the qualified 196/196 candidate. Draft #340 at 7561100b targets main
and #341 at d753554c targets #340. Both native sessions now accept the
[bounded recursive quantity choice](../docs/schema-rc-readiness/recursive-int-choice/README.md)
on the development branch. Three larger inputs still require the
existing XSLT path. All 13 frozen output hashes are unchanged.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

After [#338](https://github.com/Fytala-Charles/Bosak.Schema/pull/338)
merged at 5d531e2f, main covers 195/196 audit cases. The #339 draft
at 6f0ea7f0 covers 196/196. The [recursive choice review](../docs/schema-rc-readiness/recursive-choice-review/README.md)
uses the #339 package and identifies separate recursion, branch type
and occurrence restrictions across nine schemas. Keep the existing
XSLT route and release hold. The #340 review at 4088b7ab retains
the earlier main qualification.

The [26 December readiness review](../docs/schema-rc-readiness/post-audit-review/README.md)
records the integrated main result after #337 at 609ebd2f (194/196)
and the #339 candidate (196/196). Both packages reproduced the signed
baseline consumer outcomes. Native recursive choice coverage and price
workload budgets remain open. Keep RC promotion on hold.

[PR 335](https://github.com/Fytala-Charles/Bosak.Schema/pull/335)
merged at 62ddd8f6be9f1426d91e22bff2f7bdb9a257545b.
[Draft PR 337](https://github.com/Fytala-Charles/Bosak.Schema/pull/337)
at 5429301e40ba185a46bef9a8b9613c79d25e74d4 targets main.
[Draft PR 338](https://github.com/Fytala-Charles/Bosak.Schema/pull/338)
at 16c798cd70169a489dc59d385f96f1775605fe57 targets feature/singleton-group-redefine.
The [repeating root group](../docs/schema-rc-readiness/recursive-root-group/README.md)
covers suntest/xsd003a. Both sessions now match 196/196 audit cases
(122 valid, 74 invalid and zero unsupported). The other 1,596 frozen
outcomes are unchanged. This result applies only to the audit sample.
Recheck the integrated branch before reassessing remaining release
criteria. Signed beta.12 remains the baseline and RC promotion stays on hold.

[PR 334](https://github.com/Fytala-Charles/Bosak.Schema/pull/334)
merged at dc2e51f595a6103ed935e2dfe1727c489ed7dce5.
[Draft PR 335](https://github.com/Fytala-Charles/Bosak.Schema/pull/335)
at 2360333b0fb82b2f3baeda5482c1f20dfc11439c targets main.
[Draft PR 337](https://github.com/Fytala-Charles/Bosak.Schema/pull/337)
at 9d6a908a9c0c7150f9790e3bad2569c025db2143 targets feature/attribute-group-restriction.
Both sessions reject the [stE071 fixed list mismatch](../docs/schema-rc-readiness/fixed-idrefs-union/README.md).
The candidate covers 195/196 audit cases (121 valid, 74 invalid
and one unsupported). The other 1,596 frozen outcomes are unchanged.
Next examine recursion through a repeating group in suntest/xsd003a.
Signed beta.12 remains the baseline and RC promotion stays on hold.

[PR 333](https://github.com/Fytala-Charles/Bosak.Schema/pull/333)
merged at 39949785808eba79ab0bb41644e936667bd26cee.
[PR 336](https://github.com/Fytala-Charles/Bosak.Schema/pull/336)
merged at 8840a50adc51bea9f963f784ae55e464566b0667.
[Draft PR 334](https://github.com/Fytala-Charles/Bosak.Schema/pull/334)
at 400b4bdfdeb3a7cbfe04a240e20bc59d766f374e targets main.
[Draft PR 335](https://github.com/Fytala-Charles/Bosak.Schema/pull/335)
at 6c755449c4ed96a8405d49c1f13bdc5a15796786 targets feature/duration-final-default.
The [singleton group restriction and remaining cases](../docs/schema-rc-readiness/singleton-group-redefine/README.md)
record the mgO034 gain in both sessions. Coverage is 194/196
(121 valid, 73 invalid and two unsupported). All other 1,596
frozen outcomes are unchanged. Next isolate fixed union values
and IDREFS resolution in stE071. Signed beta.12 remains the baseline
and RC promotion stays on hold.

[PR 332](https://github.com/Fytala-Charles/Bosak.Schema/pull/332)
merged at 04a3734e197d1f098bc0027da5778f47b8fd2f6a.
[Draft PR 333](https://github.com/Fytala-Charles/Bosak.Schema/pull/333)
at d08b6973a33461e64d2135c6b4aee154063657e3 targets main.
[Draft PR 334](https://github.com/Fytala-Charles/Bosak.Schema/pull/334)
at 1bbb272bb753704f15c3fd92f2cc6faf0deae4aa targets feature/order-amounts.
The [group restriction and remaining cases](../docs/schema-rc-readiness/group-restriction/README.md)
record the schT10 gain in both sessions. Coverage is 193/196
(120 valid, 73 invalid and three unsupported). All other 1,596
frozen outcomes are unchanged. Next isolate the singleton model
group redefinition in mgO034. Signed beta.12 remains the baseline
and RC promotion stays on hold.

[PR 331](https://github.com/Fytala-Charles/Bosak.Schema/pull/331)
merged at e82536ba87cf3eccc6bdc7dcfbbbdbdddfe8319b.
[Draft PR 332](https://github.com/Fytala-Charles/Bosak.Schema/pull/332)
at 4c5e71d7e3f4a5b8e7d696621b51efab68b5bfb9 targets main.
[Draft PR 333](https://github.com/Fytala-Charles/Bosak.Schema/pull/333)
at 59679ea69403cd3fc116fc130b3930d9fb5b1eea targets feature/order-address-rule.
The [duration library and remaining cases](../docs/schema-rc-readiness/duration-library/README.md)
record the duration029_1997 gain in both sessions. Coverage is
192/196 (119 valid, 73 invalid and four unsupported). All other 1,596
frozen outcomes are unchanged. Next isolate the attribute group
restriction in schT10. Signed beta.12 remains the baseline and RC
promotion stays on hold.

[PR 330](https://github.com/Fytala-Charles/Bosak.Schema/pull/330)
merged at 52c6ab0ce26d08916763189351ba666eba5aef6b.
[Draft PR 331](https://github.com/Fytala-Charles/Bosak.Schema/pull/331)
at e22aa4d8155cdd9e7efc191f9c2decd02f40164d targets main.
[Draft PR 332](https://github.com/Fytala-Charles/Bosak.Schema/pull/332)
at dff20ae5bcf5f0cd526d0e67d1a430d3043001f7 targets feature/order-inheritance.
The [inherited order totals and remaining cases](../docs/schema-rc-readiness/order-amounts/README.md)
record the original assert_019 gain in both sessions. Coverage is
191/196 (119 valid, 72 invalid and five unsupported). All other 1,596
frozen outcomes are unchanged. Next isolate finalDefault on the
duration case. Signed beta.12 remains the baseline and RC promotion
stays on hold.

[PR 329](https://github.com/Fytala-Charles/Bosak.Schema/pull/329)
merged at a7e8b16f3002e0df558515bbeb5b12b2a3f59e29.
[Draft PR 330](https://github.com/Fytala-Charles/Bosak.Schema/pull/330)
at c0538ef1a32d580a153122b1ca986e178ba220e4 targets main.
[Draft PR 331](https://github.com/Fytala-Charles/Bosak.Schema/pull/331)
at 9024f3c1367394a95bb56b097ee5ea14c44a7523 targets feature/order-addresses.
The [address assertion checks](../docs/schema-rc-readiness/order-address-rule/README.md)
qualify the two address-only variants. Next verify tax and bill
arithmetic against the original price sequence.
Coverage remains 190/196. Signed beta.12 remains the baseline and RC
promotion stays on hold.

[PR 328](https://github.com/Fytala-Charles/Bosak.Schema/pull/328)
merged at e27d872d96a27ff5a6e090ee5e5046b0abdf41ee.
[Draft PR 329](https://github.com/Fytala-Charles/Bosak.Schema/pull/329)
at 6fa6dcf48ed64e54ec40133b0becd7cab71ffd6a targets main.
[Draft PR 330](https://github.com/Fytala-Charles/Bosak.Schema/pull/330)
at 152e6fb9287d9dcf0daa912729ee924b575457ea targets feature/order-buyer-items.
The [inheritance checks](../docs/schema-rc-readiness/order-inheritance/README.md)
qualify four orders extending an empty named base. Next isolate
the inherited address rule before tax and bill assertions.
Coverage remains 190/196. Signed beta.12 remains the baseline and RC
promotion stays on hold.

[PR 327](https://github.com/Fytala-Charles/Bosak.Schema/pull/327)
merged at 0db6f8821ca74dc3c27883ec60183482d22801d1.
[Draft PR 328](https://github.com/Fytala-Charles/Bosak.Schema/pull/328)
at c20cda3f833a31b9d82a694faaf87596cbb49aff targets main.
[Draft PR 329](https://github.com/Fytala-Charles/Bosak.Schema/pull/329)
at b09e2e180edfce0e1cd5fa5c6f183b8f0b5acb10 targets feature/order-items.
The [address checks](../docs/schema-rc-readiness/order-addresses/README.md)
qualify four direct orders with billing and shipping. Next isolate
order inheritance before address, tax and bill assertions.
Coverage remains 190/196. Signed beta.12 remains the baseline and RC
promotion stays on hold.

[PR 326](https://github.com/Fytala-Charles/Bosak.Schema/pull/326)
merged at 46c6af0ac1e1a47831250d1e7813e8b8cfa1e211.
[Draft PR 327](https://github.com/Fytala-Charles/Bosak.Schema/pull/327)
at 2e6de9d8bd58973306e333da4392b950830ee7d6 targets main.
[Draft PR 328](https://github.com/Fytala-Charles/Bosak.Schema/pull/328)
at 1b98c71dd94c85e6bab6c340e7a76dd9dc443bff targets feature/nested-buyer.
The [combined buyer and item checks](../docs/schema-rc-readiness/order-buyer-items/README.md)
qualify four more direct order variants. Next check both addresses
against the representation limits before inherited assertions.
Coverage remains 190/196. Signed beta.12 remains the baseline and RC
promotion stays on hold.

[PR 325](https://github.com/Fytala-Charles/Bosak.Schema/pull/325)
merged at d4834af3d88ad5c9f933bb1aa741b6c304d49eda.
[Draft PR 326](https://github.com/Fytala-Charles/Bosak.Schema/pull/326)
at 870ed7d55aa68ca0436f4cd4e4d279a9f1e1780d targets main.
[Draft PR 327](https://github.com/Fytala-Charles/Bosak.Schema/pull/327)
at 26605794e176f95b5621e928d6ac09f3185f1e5b targets review/order-wrapper.
The [direct order item checks](../docs/schema-rc-readiness/order-items/README.md)
qualify four additional variants. Next test buyer and item selection
together, including representation limits, before adding addresses
and inherited assertions. Coverage remains 190/196. Signed beta.12
remains the baseline and RC promotion stays on hold.

[PR 324](https://github.com/Fytala-Charles/Bosak.Schema/pull/324)
merged at e6f06ff8e94e524dfd4d981b0f248c78a86df76a.
[Draft PR 325](https://github.com/Fytala-Charles/Bosak.Schema/pull/325)
at 6a57769e12790dab2869bfbb87180eefc39e7ee8 targets main.
[Draft PR 326](https://github.com/Fytala-Charles/Bosak.Schema/pull/326)
at e363014f28485bd43cda32bf35b2df00a5ec4a84 targets feature/item-selection.
The [nested buyer checks and six remaining cases](../docs/schema-rc-readiness/nested-buyer/README.md)
cover both buyer branches inside a direct order. Next qualify item
collections in that wrapper. Coverage remains 190/196. Signed beta.12
remains the baseline and RC promotion stays on hold.

[PR 323](https://github.com/Fytala-Charles/Bosak.Schema/pull/323)
merged at d67465fd888a322f36decc92773bb2e71a7df253.
[Draft PR 324](https://github.com/Fytala-Charles/Bosak.Schema/pull/324)
at ac7dbfe6b3b7d6cd3bbec91aaeef0f8b3146f4a7 targets main.
[Draft PR 325](https://github.com/Fytala-Charles/Bosak.Schema/pull/325)
at e0c2b76e4a0aa7a58170dacf21992884512c5c96 targets feature/unbounded-items.
The [ORDER wrapper review](../docs/schema-rc-readiness/order-wrapper-review/README.md)
isolates choice nesting, collection nesting, capacity and extension
limits across 126 catalogs. Next qualify a nested buyer choice with the
four scalar fields. Coverage remains 190/196. Signed beta.12 remains
the release baseline and RC promotion stays on hold.

[PR 322](https://github.com/Fytala-Charles/Bosak.Schema/pull/322)
merged at bdc5f630d1bc9cf2f9922dee12a8288e6ec3e024.
[Draft PR 323](https://github.com/Fytala-Charles/Bosak.Schema/pull/323)
at 5954e17ada4369139f5a6b3386fd43977d40abfe targets main.
[Draft PR 324](https://github.com/Fytala-Charles/Bosak.Schema/pull/324)
at 05c402125e508db16f98559ce54a1935f2476572 targets feature/finite-items.
The [item selector](../docs/schema-rc-readiness/item-selection/README.md)
validates the original isolated collection in both orders. Next isolate
the ORDER wrapper with buyer, addresses and items before inherited
assertions. Coverage remains 190/196. Signed beta.12 remains the release
baseline and RC promotion stays on hold.

[PR 321](https://github.com/Fytala-Charles/Bosak.Schema/pull/321)
merged at 4a04ce4828eb073d61680ef5f8e1fe09501a07bd.
[Draft PR 322](https://github.com/Fytala-Charles/Bosak.Schema/pull/322)
at 8f0e57bb1847daeff0d53416c7cf503474b7e80b targets main.
[Draft PR 323](https://github.com/Fytala-Charles/Bosak.Schema/pull/323)
at f96347e2d904365470d68d29e2277501c7385a98 targets review/repeated-items.
The [unbounded ITEM profile](../docs/schema-rc-readiness/unbounded-items/README.md)
admits ten fixed item catalogs with a 16-item processing limit. Next
qualify per-item selection by id presence, including empty id, mixed
order and conflicting content. Coverage remains 190/196. Signed beta.12
remains the release baseline and RC promotion stays on hold.

[PR 320](https://github.com/Fytala-Charles/Bosak.Schema/pull/320)
merged at 0d4362532a968c2b1ae945078a9afb740e39d592.
[Draft PR 321](https://github.com/Fytala-Charles/Bosak.Schema/pull/321)
at 431768b7b9e0ae5ea75eca03c96bdd82d95897b4 targets main.
[Draft PR 322](https://github.com/Fytala-Charles/Bosak.Schema/pull/322)
at 687f5fd3657d5d862b06c6cde5041c405fc3f481 targets feature/item-description.
The [finite ITEM profile](../docs/schema-rc-readiness/finite-items/README.md)
matches both direct controls under named and inline owners. Next qualify
unbounded repetition with a 16-item processing limit before per-item
selection. Coverage remains 190/196. Signed beta.12 remains the release
baseline and RC promotion stays on hold.

[PR 319](https://github.com/Fytala-Charles/Bosak.Schema/pull/319)
merged at 1c426e2944d887884b842f02b671d3442d2373d1.
[Draft PR 320](https://github.com/Fytala-Charles/Bosak.Schema/pull/320)
at ce05f84289e653824ef49b944e77e6a0ff323ac3 targets main.
[Draft PR 321](https://github.com/Fytala-Charles/Bosak.Schema/pull/321)
at 86469b253a4004deca3d36e7f0956f3fe8ef5600 targets feature/item-attributes.
The [repeated ITEM review](../docs/schema-rc-readiness/repeated-items-review/README.md)
isolates finite occurrence, unbounded and alternative selection limits.
Next qualify fixed derived types under a finite wrapper. Coverage stays
at 190/196. Signed beta.12 remains the release baseline and RC promotion
stays on hold.

[PR 318](https://github.com/Fytala-Charles/Bosak.Schema/pull/318)
merged at d197c4d9a72f9839250c2f9674598057ddf374aa.
[Draft PR 319](https://github.com/Fytala-Charles/Bosak.Schema/pull/319)
at 3a7e0af43c0a2f025b49c7416bea79be3bff89a7 targets main.
[Draft PR 320](https://github.com/Fytala-Charles/Bosak.Schema/pull/320)
at b7a0e1a4539e3811783cb15b52370639f7bbdf25 targets review/item-extensions.
The [required string extension](../docs/schema-rc-readiness/item-description/README.md)
matches the direct long ITEM control on all 27 instances. Next isolate
repeated ITEM occurrences and attribute-based type selection. The full
purchase order remains unsupported. Coverage stays at 190/196. Signed
beta.12 remains the release baseline and RC promotion stays on hold.

[PR 317](https://github.com/Fytala-Charles/Bosak.Schema/pull/317)
merged at 1b5ca32d5e11c2bf56f0f6e10ec342af5e1f5944.
[Draft PR 318](https://github.com/Fytala-Charles/Bosak.Schema/pull/318)
at 8a3359f37e4e7a0e526839502a3d7922e0320532 targets main.
[Draft PR 319](https://github.com/Fytala-Charles/Bosak.Schema/pull/319)
at 8b4465d493846e62d7106c2050b4c4f83a044e97 targets feature/buyer-choice.
The [optional string extension](../docs/schema-rc-readiness/item-attributes/README.md)
matches the direct short ITEM control on all 27 instances. Next qualify
the required description extension against its direct control. The full
purchase order remains unsupported. Coverage stays at 190/196. Signed
beta.12 remains the release baseline and RC promotion stays on hold.

[PR 316](https://github.com/Fytala-Charles/Bosak.Schema/pull/316)
merged at 5224a78cdf35b0e8d9454289753219f162d852ad.
[Draft PR 317](https://github.com/Fytala-Charles/Bosak.Schema/pull/317)
at ec02d91866bdf70249c72e12ad4c79dda2460849 targets main.
[Draft PR 318](https://github.com/Fytala-Charles/Bosak.Schema/pull/318)
at 6f9d5ab39e058cb9688df77f2dee7bed50faa623 targets review/assert019.
The [ITEM extension review](../docs/schema-rc-readiness/item-extensions-review/README.md)
isolates both extension refusals across six base layouts. Next qualify
the optional id extension against its direct control, then the required
description. Coverage remains 190/196. Signed beta.12 remains the release
baseline and RC promotion stays on hold.

[PR 315](https://github.com/Fytala-Charles/Bosak.Schema/pull/315)
merged at 30c17a3f6693a2649693ac6506c22503805a1a4a.
[Draft PR 316](https://github.com/Fytala-Charles/Bosak.Schema/pull/316)
at 9485c704b7cd432f7b197c5ba01197bae732e418 targets main.
[Draft PR 317](https://github.com/Fytala-Charles/Bosak.Schema/pull/317)
at af0a8814d17f0103baccef4418db5445c9b06a72 targets feature/open022.
The [bounded sequence choice](../docs/schema-rc-readiness/buyer-choice/README.md)
supports both isolated BUYER branches. The full order still stops during
extension compilation. Next isolate ITEM attribute inheritance and the
description extension before repeated alternatives. Candidate coverage
remains 190/196. Signed beta.12 remains the release baseline and RC
promotion stays on hold.

[PR 314](https://github.com/Fytala-Charles/Bosak.Schema/pull/314)
merged at 843c673b048fe992c079525e88caf7ed582400f0.
[Draft PR 315](https://github.com/Fytala-Charles/Bosak.Schema/pull/315)
at c3dc4c10282e4fdac23aa73e360b15093983bc8e targets main.
[Draft PR 316](https://github.com/Fytala-Charles/Bosak.Schema/pull/316)
at 060766b4463e2b277abb5502379da406495d74a7 targets review/open022.
The [purchase order review](../docs/schema-rc-readiness/assert019-review/README.md)
isolates independent extension, choice, item and assertion refusals in
68 catalogs. Next qualify the BUYER sequence and scalar choice. Candidate
coverage remains 190/196. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 313](https://github.com/Fytala-Charles/Bosak.Schema/pull/313)
merged at 3aa2d99dd5646b380abf7444d0e8db19d6025a62.
[Draft PR 314](https://github.com/Fytala-Charles/Bosak.Schema/pull/314)
at 1f906948a91d2ec6084dfed76d5a62119718223a targets main.
[Draft PR 315](https://github.com/Fytala-Charles/Bosak.Schema/pull/315)
at 120316809b31b46815b8961de6bef175b7e4302e targets feature/disallowedsubst00401m1.
The [bounded wildcard restriction](../docs/schema-rc-readiness/open022/README.md)
validates open022 in both sessions. Candidate coverage reaches 190/196
(118 valid, 72 invalid, 6 unsupported). Signed beta.12 remains the release
baseline and RC promotion stays on hold. Next isolate the purchase order
extension and assertion requirements in Assert/assert_019.

[PR 312](https://github.com/Fytala-Charles/Bosak.Schema/pull/312)
merged at c04d0f3dbfa34d75618f7413fde9b29a6d8986b0.
[Draft PR 313](https://github.com/Fytala-Charles/Bosak.Schema/pull/313)
at f88595ec53a65c634f12655471123dfe6a6bd49b targets main.
[Draft PR 314](https://github.com/Fytala-Charles/Bosak.Schema/pull/314)
at 3cfdef51a75740685b58f6380ccf55a41bd8fb03 targets review/disallowedsubst00401m1.
The [open022 review](../docs/schema-rc-readiness/open022-review/README.md)
isolates the wildcard sequence and restriction refusals in 150 catalogs.
Next qualify the named wildcard and the empty interleaved restriction
while preserving base identity. Candidate coverage remains 189/196.
Signed beta.12 remains the release baseline and RC promotion stays on hold.

[PR 311](https://github.com/Fytala-Charles/Bosak.Schema/pull/311)
merged at 2e23bc9b172519e28c4bbd69f2fcf55500d1efd4.
[Draft PR 312](https://github.com/Fytala-Charles/Bosak.Schema/pull/312)
at d242bfb854b06ac2d1345cad3de24c48cc1743a7 targets main.
[Draft PR 313](https://github.com/Fytala-Charles/Bosak.Schema/pull/313)
at 3e13842a83f7e171c7a994f16105730bc9b3cf35 targets feature/elemz021f.
The [inherited substitution profile](../docs/schema-rc-readiness/transitive-anytype/README.md)
validates disallowedsubst00401m1 in both sessions. Candidate coverage
reaches 189/196 (117 valid, 72 invalid, 7 unsupported). Signed beta.12
remains the release baseline and RC promotion stays on hold. Next
isolate the wildcard base and interleaved restriction in open022.

[PR 310](https://github.com/Fytala-Charles/Bosak.Schema/pull/310)
merged at e33c58a41c59c174dc72551484461d0f0bac66a1.
[Draft PR 311](https://github.com/Fytala-Charles/Bosak.Schema/pull/311)
at cc4bccf8b9119682c267603f602c29baeff7e4ed targets main.
[Draft PR 312](https://github.com/Fytala-Charles/Bosak.Schema/pull/312)
at 1e220daac52c22438371ff88e3f9bdee69ae4333 targets review/elemz021f.
The [disallowedsubst00401m1 review](../docs/schema-rc-readiness/disallowedsubst00401m1-review/README.md)
isolates the implicit head and unbounded reference refusals across 88
catalogs. Next qualify inherited anyType members and repeated references
while preserving each actual declaration. Candidate coverage remains
188/196. Signed beta.12 remains the release baseline and RC promotion
stays on hold.

[PR 309](https://github.com/Fytala-Charles/Bosak.Schema/pull/309)
merged at fc7fa023d34f98a7bdb7db297a55d96a312e8ef8.
[Draft PR 310](https://github.com/Fytala-Charles/Bosak.Schema/pull/310)
at 9d6e71947712835c5b73b9d7c65aea67df7f2d7e targets main.
[Draft PR 311](https://github.com/Fytala-Charles/Bosak.Schema/pull/311)
at b29b9b7a04f7e21c99abfcf4d7996df16cdc8bbc targets feature/groupb010v.
The [included substitution profile](../docs/schema-rc-readiness/elemz021f/README.md)
rejects elemZ021f in both sessions and preserves local declaration
identity. Candidate coverage reaches 188/196 (116 valid, 72 invalid,
8 unsupported). Signed beta.12 remains the release baseline and RC
promotion stays on hold. Next isolate repeated head references and
multiple affiliations in disallowedsubst00401m1.

[PR 308](https://github.com/Fytala-Charles/Bosak.Schema/pull/308)
merged at 29c00b5d4265bb95c29db38dc0733201d17f11ca.
[Draft PR 309](https://github.com/Fytala-Charles/Bosak.Schema/pull/309)
at 820c545ee9a6fd0fb3065da9e007d034805a1d1a targets main.
[Draft PR 310](https://github.com/Fytala-Charles/Bosak.Schema/pull/310)
at 2d46d1c267c17fee56cb5a7035340bad927c4c58 targets review/groupb010v.
The [elemZ021f review](../docs/schema-rc-readiness/elemz021f-review/README.md)
isolates projection and implicit substitution head refusals in 132
catalogs. Next qualify the included member and preserve the distinction
between a local particle and a global reference. Candidate coverage
remains 187/196. Signed beta.12 remains the release baseline and RC
promotion stays on hold.

[PR 307](https://github.com/Fytala-Charles/Bosak.Schema/pull/307)
merged at 214845cd9a8d6d059df8f335bdf35cfe0d47fc13.
[Draft PR 308](https://github.com/Fytala-Charles/Bosak.Schema/pull/308)
at dbf4634388e2f0105a43011cacba5a28891c32fd targets main.
[Draft PR 309](https://github.com/Fytala-Charles/Bosak.Schema/pull/309)
at 15fff039f101ee60d628cab5d3c60d7af06b690a targets feature/s3-10-1v02.
The [inline group extension](../docs/schema-rc-readiness/groupb010v/README.md)
validates groupB010v in both sessions. Candidate coverage reaches
187/196 (116 valid, 71 invalid, 9 unsupported). Signed beta.12 remains
the release baseline. RC promotion stays on hold. Next isolate the
included substitution group and local declaration in elemZ021f.

[PR 306](https://github.com/Fytala-Charles/Bosak.Schema/pull/306)
merged at d614e001a870fe40da9ef34ea84a66d1d3e5f275.
[Draft PR 307](https://github.com/Fytala-Charles/Bosak.Schema/pull/307)
at 6ab82cf146f46d26fe930de5bb25d6fe93b853eb targets main.
[Draft PR 308](https://github.com/Fytala-Charles/Bosak.Schema/pull/308)
at 7e67fb94800dcfbb5140f57697343f24cee918f2 targets review/s3-10-1v02.
The [groupB010v review](../docs/schema-rc-readiness/groupb010v-review/README.md)
isolates the inline extension refusal in 200 catalogs. All 64 flat
pair controls compile, including those using the supplied group.
Next qualify the inline extension while preserving base and global
declaration identity. Candidate coverage remains 186/196. Signed beta.12
remains the release baseline and RC promotion stays on hold.

[PR 305](https://github.com/Fytala-Charles/Bosak.Schema/pull/305)
merged at ef4ae3c3043c4e960431787d3d73fb7702a0fb4e.
[Draft PR 306](https://github.com/Fytala-Charles/Bosak.Schema/pull/306)
at 58bfa808465f32d98d51620b60bbb952e187c688 targets main.
[Draft PR 307](https://github.com/Fytala-Charles/Bosak.Schema/pull/307)
at 5dd137fdc86af6f2319a526bbf08c9d272e7a893 targets feature/particlesdb006.
The [named wildcard implementation](../docs/schema-rc-readiness/named-sequence-wildcard/README.md)
validates s3_10_1v02 in both sessions. Candidate coverage reaches
186/196 (115 valid, 71 invalid, 10 unsupported). Signed beta.12 remains
the release baseline. RC promotion stays on hold. Next isolate the
included group and complex extension in groupB010v.

[PR 304](https://github.com/Fytala-Charles/Bosak.Schema/pull/304)
merged at 009b5a7930075b5538ca46fc701ee831f1d25a35.
[Draft PR 305](https://github.com/Fytala-Charles/Bosak.Schema/pull/305)
at 68c5853cf64ed373b0c80d0d930090e211e29ec1 targets main.
[Draft PR 306](https://github.com/Fytala-Charles/Bosak.Schema/pull/306)
at 8210bedbd580ccf1465f44411bbfc63eb4e2aa03 targets review/particlesdb006.
The [s3_10_1v02 review](../docs/schema-rc-readiness/s3-10-1v02-review/README.md)
isolates named ownership, occurrence bounds, QName exclusions and relative
namespace tokens in 96 catalogs. Only two optional inline controls compile.
Candidate coverage remains 185/196. Signed beta.12 remains the release
baseline and RC promotion stays on hold.

[PR 303](https://github.com/Fytala-Charles/Bosak.Schema/pull/303)
merged at 668640bce180cf75756e0be07f0e590dff0ab262.
[Draft PR 304](https://github.com/Fytala-Charles/Bosak.Schema/pull/304)
at a96953ecaef5497f6d002e50c69ed6c0be1ea996 targets main.
[Draft PR 305](https://github.com/Fytala-Charles/Bosak.Schema/pull/305)
at 7e3a8fcff5da46222c63876c8c63cd3f73cfe3d3 targets feature/fields00203m5.
The [particlesDb006 implementation](../docs/schema-rc-readiness/particlesdb006/README.md)
preserves imported declaration identity and admits one optional choice
branch. Both sessions reject the original foreign child. Candidate
coverage reaches 185/196 (114 valid, 71 invalid, 11 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.
Next investigate the named wildcard owner, notNamespace and notQName
in s3_10_1v02 independently.

[PR 302](https://github.com/Fytala-Charles/Bosak.Schema/pull/302)
merged at fc4287bb80e30506160b3e29283e02f2bb865020.
[Draft PR 303](https://github.com/Fytala-Charles/Bosak.Schema/pull/303)
at 6c2904d96ad16da8df3c104e201252742b043552 now targets main.
[Draft PR 304](https://github.com/Fytala-Charles/Bosak.Schema/pull/304)
at d24481f0a690506322330bf31806c82eacdca24e targets review/fields00203m5.
The [particlesDb006 review](../docs/schema-rc-readiness/particlesdb006-review/README.md)
isolates the foreign declaration and optional choice branch across 2,052
observations. The original still stops during assembly. Candidate coverage
remains 184/196 with 12 unsupported. Signed beta.12 remains the release
baseline and RC promotion stays on hold.

[PR 301](https://github.com/Fytala-Charles/Bosak.Schema/pull/301)
merged at fce7d6defea91296c47e91c890166579b5d80c90.
[PR 302](https://github.com/Fytala-Charles/Bosak.Schema/pull/302)
at 3f37d87398990e7a1372728d87bb52e34cc4cebd now targets main.
[Draft PR 303](https://github.com/Fytala-Charles/Bosak.Schema/pull/303)
at f6091fa2b47a32350046373a12e18518dbbe1734 targets feature/boolean-simple-content.
The [local string uniqueness candidate](../docs/schema-rc-readiness/local-string-unique/README.md)
compiles fields00203m5 and rejects the original duplicate values in both
sessions. Candidate coverage reaches 184/196 with 12 unsupported.
Signed beta.12 remains the release baseline and RC promotion stays on hold.

[PR 300](https://github.com/Fytala-Charles/Bosak.Schema/pull/300)
merged at b98607d474f27e9c900bb09e1aba3d1387abd8ff.
[PR 301](https://github.com/Fytala-Charles/Bosak.Schema/pull/301)
at 76dd11200c312f61ed0eb57de9dc95d22f769440 now targets main.
[Draft PR 302](https://github.com/Fytala-Charles/Bosak.Schema/pull/302)
at f8fcb7fdeea38858f454a37cc0be92bd343cdef1 targets feature/addb148.
The [fields00203m5 review](../docs/schema-rc-readiness/fields00203m5-review/README.md)
isolates selector, repetition, local type and instance override limits
across 1,952 observations. No engine change. Candidate coverage remains
183/196 with 13 unsupported. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 299](https://github.com/Fytala-Charles/Bosak.Schema/pull/299)
merged at 31b903149bfe2b87799146c4f39de41d6c255504.
[PR 300](https://github.com/Fytala-Charles/Bosak.Schema/pull/300)
at 3ee2f318575a3a1bc775818237293b5bfb6d4296 contains the addB148 review.
[Draft PR 301](https://github.com/Fytala-Charles/Bosak.Schema/pull/301)
at 19a3e712ff5618942da4c07b6d387e7f0398e387 targets that review branch.
The [Boolean simple-content candidate](../docs/schema-rc-readiness/boolean-simple-content/README.md)
validates valueconstraint00402m5 and retains 1,596 frozen outcomes.
Both sessions check the second declaration directly across 360 controls.
Candidate coverage reaches 183/196 with 13 unsupported. Signed beta.12
remains the release baseline and RC promotion stays on hold.

[PR 298](https://github.com/Fytala-Charles/Bosak.Schema/pull/298)
merged at 97bc4355a84daae1d298f5bc5b38509263e79400.
[PR 299](https://github.com/Fytala-Charles/Bosak.Schema/pull/299)
at d774f99c69e24f9992a76b6f78e4a1691a43ddff supplies the qualified
chameleon union implementation. The [addB148 review](../docs/schema-rc-readiness/addb148/README.md)
isolates schema language, version and positiveInteger projection across
64 catalog variants. The candidate following review commit
3f91cfc27345ca3e1a53b5435808fbb9fb26142a validates the original in both
sessions and preserves the other 1,596 frozen results. Candidate coverage
reaches 182/196 with 14 unsupported. Signed beta.12 remains the release
baseline and RC promotion stays on hold.

[PR 297](https://github.com/Fytala-Charles/Bosak.Schema/pull/297)
merged at 8cb1863d6ed61c72449a85f918a0664a016c2213.
[PR 298](https://github.com/Fytala-Charles/Bosak.Schema/pull/298)
at 01d637b20645a19f5e4a40a9c29fa843dba39550 records the
[chameleon union review](../docs/schema-rc-readiness/chameleon-union-review/README.md).
The [candidate](../docs/schema-rc-readiness/chameleon-unions/README.md)
projects union members, named list items and inline restriction bases.
Both public sessions validate stZ071 and stZ074. The other 1,595 frozen
outcomes match. Candidate coverage reaches 181/196 with 15 unsupported.
Signed beta.12 remains the release baseline and RC promotion stays on hold.

[PR 294](https://github.com/Fytala-Charles/Bosak.Schema/pull/294)
merged at 3e90da904130ff5d9a313ba953c23d531699ee07.
[PR 295](https://github.com/Fytala-Charles/Bosak.Schema/pull/295)
at 2fb673a55c66af29e241df039edc44540797fc93 supplies the baseline for
the [chained import review](../docs/schema-rc-readiness/chained-complex-import-review/README.md).
Both sessions agree on 800 controls and 14 typed reads. The foreign
component and qualified extension checks independently block elemZ009.
Coverage stays at 178/196. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 294](https://github.com/Fytala-Charles/Bosak.Schema/pull/294)
at 85eca5b2419ea5dfdec38e938238d71906f9408a supplies the controls for
[imported notation](../docs/schema-rc-readiness/imported-notation/README.md).
Both sessions validate Notation/targetns00101m2. The compiler keeps
the library notation and same-name global roots in their respective
namespaces. Coverage reaches 178/196 with 18 unsupported. Signed
beta.12 remains the release baseline and RC promotion stays on hold.

[PR 291](https://github.com/Fytala-Charles/Bosak.Schema/pull/291)
merged at 0d65d8015923ce3adb4b6fb5355255c3190e499b.
[PR 292](https://github.com/Fytala-Charles/Bosak.Schema/pull/292)
merged at 76c3aeb4010716a993559f0ca6e629d13f374aa1 and supplies the baseline for
the [imported notation review](../docs/schema-rc-readiness/imported-notation-review/README.md).
Both sessions agree on 896 controls and 30 typed reads. The foreign
notation and string element independently encounter assembly refusals.
Coverage stays at 177/196. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 293](https://github.com/Fytala-Charles/Bosak.Schema/pull/293) merged at 78ac314cd2f258bc19686cd8599e2d089ea99516 with lifecycle diagnostics after run 51282240754 passed on retry. The cause remains unresolved.

[PR 290](https://github.com/Fytala-Charles/Bosak.Schema/pull/290)
merged at 8fbed84ac5e4c3d88c2ed93aabcc215cafcf5a30.
[PR 291](https://github.com/Fytala-Charles/Bosak.Schema/pull/291)
at 5af784320b43c36cc7b5bdd8d926a83293e7c4d2 supplies the controls for
[named strict attribute wildcards](../docs/schema-rc-readiness/named-attribute-exclusions/README.md).
Both sessions assess s3_10_6ii02 invalid. The named type and canonical
imported attribute survive prefix shadowing. Coverage reaches 177/196
with 19 unsupported. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 289](https://github.com/Fytala-Charles/Bosak.Schema/pull/289)
merged at ed1cef212b7b269466378b463ff87b5777f04d30.
[PR 290](https://github.com/Fytala-Charles/Bosak.Schema/pull/290)
at 0c23de2f2016ab931b1d1312630e08235e93acac supplies the baseline for
the [imported attribute review](../docs/schema-rc-readiness/imported-attribute-review/README.md).
Both sessions agree on 840 controls and 42 typed reads. The named
wildcard owner and the relative b token independently block s3_10_6ii02.
Coverage stays at 176/196. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 288](https://github.com/Fytala-Charles/Bosak.Schema/pull/288)
merged at ff89ec3f0fa758441e28177604cf276f69f3c7f8.
[PR 289](https://github.com/Fytala-Charles/Bosak.Schema/pull/289)
at 3ed372595297d9bf2a8ccbcc1c144c67784401a3 supplies the controls for
[required imported elements](../docs/schema-rc-readiness/imported-singleton-element/README.md).
Both sessions validate particlesZ003 and retain the other 1,596 frozen
results. Internal checks confirm the canonical imported declaration.
Coverage reaches 176/196 with 20 unsupported. Signed beta.12 remains
the release baseline and RC promotion stays on hold.

[PR 287](https://github.com/Fytala-Charles/Bosak.Schema/pull/287)
merged at a8f2cb72a7f82915ba819689ae2ca1503398c478.
[PR 288](https://github.com/Fytala-Charles/Bosak.Schema/pull/288)
at 08cedb5657c3daa3489a96d321d9ba21e0a2f1d1 supplies the baseline for
the [direct import review](../docs/schema-rc-readiness/imported-element-review/README.md).
Both sessions agree on 624 controls and 37 typed reads. Direct foreign
references stop during assembly even with an absolute namespace.
Check canonical declaration identity when implementing particlesZ003.
Coverage remains 175/196. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 286](https://github.com/Fytala-Charles/Bosak.Schema/pull/286)
merged at f961d63c7f5ff03d27fe276f83888d4682d3519b.
[PR 287](https://github.com/Fytala-Charles/Bosak.Schema/pull/287)
at e8285c8308382465eaa56babf5036b944dc54bbf supplies the baseline for
the [relative namespace review](../docs/schema-rc-readiness/relative-namespace-review/README.md).
Both sessions agree on 152 controls. All four original schema sets
still refuse foreign components after absolute namespace substitution.
Investigate the imported element reference in particlesZ003 first.
Coverage remains 175/196. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 285](https://github.com/Fytala-Charles/Bosak.Schema/pull/285)
merged at 0e04f9cccc65867079d0b4be1ad4565ddd790507.
[PR 286](https://github.com/Fytala-Charles/Bosak.Schema/pull/286)
at 60745be9ff73f900e3e5a4f25b2e59431d3ae076 supplies the controls for
[required address wildcards](../docs/schema-rc-readiness/required-address-wildcards/README.md).
Both sessions assess s3_12ii04 invalid. Coverage reaches 175/196 with
21 unsupported. All 1,596 other frozen results are unchanged. The
four-address refusal comes from the existing 16-value limit, verified
at 16 and 17. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

[PR 284](https://github.com/Fytala-Charles/Bosak.Schema/pull/284)
merged at 9eef03294c2bb39a18c51e7848c595ec5268b822.
[PR 285](https://github.com/Fytala-Charles/Bosak.Schema/pull/285)
at 886f0871016eaa7975ea318f2ff2f3101e87bef0 supplies the baseline for
the [address alternative review](../docs/schema-rc-readiness/address-alternatives-review/README.md).
Both sessions agree on 670 controls. The required wildcard blocks
s3_12ii04 before country selection. A four-address capacity question
remains open. Coverage stays at 174/196. Signed beta.12 remains the
release baseline and RC promotion stays on hold.

[PR 283](https://github.com/Fytala-Charles/Bosak.Schema/pull/283)
merged at c52fe7a2fd401e13c53c10c78ecc6b300cac0321.
[PR 284](https://github.com/Fytala-Charles/Bosak.Schema/pull/284)
at 9280715650acd7b6349472ff0d385a94f08ad798 supplies the controls for
[mixed title restrictions](../docs/schema-rc-readiness/mixed-title-restrictions/README.md).
Both sessions validate s3_12v03. The selected anonymous mixed type
preserves the original text, including 007 under the number selector.
The audit covers 174 of 196 cases (107 valid, 67 invalid, 22 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 282](https://github.com/Fytala-Charles/Bosak.Schema/pull/282)
merged at 0e0a7eb481a57b699c61bc70274ada82540ed73a.
[PR 283](https://github.com/Fytala-Charles/Bosak.Schema/pull/283)
at 70490aa322bff79dee2f068613dd3a0f20aecc7f provides the baseline for
the [mixed title review](../docs/schema-rc-readiness/mixed-title-review/README.md).
Both sessions agree on 3,150 controls and ten typed values. The s3_12v03
review isolates the omitted local type, mixed restrictions, inline default
and IDs. The integer control rejects 22 cases accepted by the string control.
Coverage remains 173/196. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

[PR 281](https://github.com/Fytala-Charles/Bosak.Schema/pull/281)
merged at 18ea331fd314994ff49659da52e31eb1537d7671.
[PR 282](https://github.com/Fytala-Charles/Bosak.Schema/pull/282)
at b9adfba67fb9d60c48beecaabe18ce1809e3a4a0 supplies the controls for
[inline title alternatives](../docs/schema-rc-readiness/inline-title-alternatives/README.md).
Both sessions validate s3_12v02. The corrected integer-first probe and
the original duplicate-string probe are checked separately.
The audit covers 173 of 196 cases (106 valid, 67 invalid, 23 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 280](https://github.com/Fytala-Charles/Bosak.Schema/pull/280)
merged at 7f6b8761185408a238f2d9e0736437fe5aa7f1cf.
[PR 281](https://github.com/Fytala-Charles/Bosak.Schema/pull/281)
at 917944abb9a35b747ddbee87da01c6e1a047a271 provides the baseline for
the [inline title review](../docs/schema-rc-readiness/inline-title-review/README.md).
Both sessions agree on 1,484 controls and 30 typed reads. Either inline
restriction blocks s3_12v02. The named equivalent validates the original
instance and rejects 22 malformed numeric cases missed by fallback.
Coverage remains 172/196. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

[PR 279](https://github.com/Fytala-Charles/Bosak.Schema/pull/279)
merged at 30766f42e939f9f403451582d4376bbc37078d3d.
[PR 280](https://github.com/Fytala-Charles/Bosak.Schema/pull/280)
at 0afb32cae3081666d45366ce01956b236b4ac1f9 supplies the controls for
[single floating alternatives](../docs/schema-rc-readiness/single-floating-alternative/README.md).
Both sessions compile s3_12ii01 and reject the malformed float.
The audit covers 172 of 196 cases (105 valid, 67 invalid, 24 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 278](https://github.com/Fytala-Charles/Bosak.Schema/pull/278)
merged at 7a07c35ab87221593a035d026ea041041e64c210.
[PR 279](https://github.com/Fytala-Charles/Bosak.Schema/pull/279)
at fc5bd0d49d868bfacfe2e7b6d42c105c5fe64961 provides the baseline for
the [remaining 25 review](../docs/schema-rc-readiness/remaining-25-review/README.md).
Both sessions agree on 196 originals and 616 controls. The 13 assembly
and 12 compilation refusals retain their reasons. Prioritize the single
float alternative in s3_12ii01. Coverage remains 171/196.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 277](https://github.com/Fytala-Charles/Bosak.Schema/pull/277)
merged at 490dbf3a023e1fa6349e657c81b3a9a6a922fced.
[PR 278](https://github.com/Fytala-Charles/Bosak.Schema/pull/278)
at cb3e3507a2f7356fbdc52472a3424e8504ba752f supplies the controls for
[inline chapter defaults and inheritance](../docs/schema-rc-readiness/chapter-inheritance/README.md).
Both sessions validate cta0012 and enforce the reference override.
The audit covers 171 of 196 cases (105 valid, 66 invalid, 25 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 276](https://github.com/Fytala-Charles/Bosak.Schema/pull/276)
merged at fc6081f13a660a7211e021c66e4bbc1d25ebe3d2.
[PR 277](https://github.com/Fytala-Charles/Bosak.Schema/pull/277)
at ea680f3524ffee30e622e5bc15c038933c3a15eb provides the baseline for
the [cta0012 review](../docs/schema-rc-readiness/cta0012-review/README.md).
Both sessions agree on 1,872 controls. Global inheritance flags and
inline chapter defaults independently block compilation. The implicit
default admits unrelated children. Coverage remains 170/196.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 275](https://github.com/Fytala-Charles/Bosak.Schema/pull/275)
merged at 5906a64fcb21d118872e9a06d72c02aa995eafb8.
[PR 276](https://github.com/Fytala-Charles/Bosak.Schema/pull/276)
at a60b06914b0c7914df04046ab9327aacff2dd5b9 supplies the controls for
[conditional xs:error](../docs/schema-rc-readiness/conditional-error-alternative/README.md).
Both sessions compile s3_12ii05 and reject its instance as Invalid.
The audit covers 170 of 196 cases (104 valid, 66 invalid, 26 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 274](https://github.com/Fytala-Charles/Bosak.Schema/pull/274)
merged at ff7d0771a731d571404e61a24919d65a67e41ac6.
[PR 275](https://github.com/Fytala-Charles/Bosak.Schema/pull/275)
at 5b5055523db78cc1788d8503db7d3f2e245cb05e provides the baseline for
the [conditional xs:error review](../docs/schema-rc-readiness/error-alternative-review/README.md).
Both sessions agree on 732 controls. The original s3_12ii05 stops at
the default check. An explicit default exposes the named target check.
Coverage remains 169/196. Signed beta.12 remains the release baseline.

[PR 273](https://github.com/Fytala-Charles/Bosak.Schema/pull/273)
merged at f89fa80bed9287bd7860a39faf8bbcf087691850.
[PR 274](https://github.com/Fytala-Charles/Bosak.Schema/pull/274)
at 02af3f7c02f9e7548028d0ad1d5097239a491e8d supplies the controls for
[bounded anyType restrictions](../docs/schema-rc-readiness/bounded-anytype-restriction/README.md).
Both sessions validate particlesIc006 and reject widening of either member.
The audit covers 169 of 196 cases (104 valid, 65 invalid, 27 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 272](https://github.com/Fytala-Charles/Bosak.Schema/pull/272)
merged at b3834c0843aa7dcc22a7000c741bdec6e07599ce.
[PR 273](https://github.com/Fytala-Charles/Bosak.Schema/pull/273)
at 3e3b6c137cc60d60897a89504c08c1370999084a is the basis for the
[particlesIc006 review](../docs/schema-rc-readiness/particles-ic006/README.md).
Both sessions agree on 3,024 controls. Direct sequences enforce the
counts. Namespace and singleton checks block the original restriction,
and the first singleton check can mask a second-member widening.
Coverage remains 168/196. Signed beta.12 remains the release baseline.

[PR 271](https://github.com/Fytala-Charles/Bosak.Schema/pull/271)
merged at ed74a40db9f370ec4ef2bbc9dc591c3ec1f283a3.
[PR 272](https://github.com/Fytala-Charles/Bosak.Schema/pull/272)
at 04790f443131bbb0ba2b2c2b2036fcc6b0a5c14b provides the review for
[mixed singleton sequences](../docs/schema-rc-readiness/mixed-singleton-sequence/README.md).
The original PopenContent/s3_4_1v11 now validates in both sessions.
The audit covers 168 of 196 cases (103 valid, 65 invalid, 28 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 270](https://github.com/Fytala-Charles/Bosak.Schema/pull/270)
merged at 906cb04156858e8f1c76a26f24c7d4a4d4a3bd3d.
[PR 271](https://github.com/Fytala-Charles/Bosak.Schema/pull/271)
at f7f7d9d26c992af66ef4a750483d8973d6ece75f is the basis for the
[remaining 29 review](../docs/schema-rc-readiness/remaining-29-review/README.md).
Both sessions reproduce 196 originals and 407 controls. Thirteen groups
stop at assembly and 16 at compilation. Prioritize s3_4_1v11, preserving
the qualified string child, optional decimal and mixed root text.

[PR 269](https://github.com/Fytala-Charles/Bosak.Schema/pull/269)
merged at 5ac057379abb1d6663ca0c6c8a15143bf2d07bd3.
[PR 270](https://github.com/Fytala-Charles/Bosak.Schema/pull/270)
at 5d5078b72d9e6ec5f33bef5577b3d454111b5dac is the comparison for
[mixed all groups](../docs/schema-rc-readiness/mixed-all-members/README.md).
Both sessions accept all003. The audit has 102 expected valid results,
65 expected invalid results and 29 unsupported cases. Signed beta.12
remains the release baseline. RC promotion stays on hold.

[PR 268](https://github.com/Fytala-Charles/Bosak.Schema/pull/268)
merged at acde7ce9f7475db2fc75735de90333ceeedc7045.
[PR 269](https://github.com/Fytala-Charles/Bosak.Schema/pull/269)
at d5af089ae8d007644f58476b8635174bf7eb838e is the comparison for
[global attribute references in string extensions](../docs/schema-rc-readiness/implicit-global-attribute/README.md).
Both sessions accept ctA049. The audit has 101 expected valid results,
65 expected invalid results and 30 unsupported cases. Signed beta.12
remains the release baseline. RC promotion stays on hold.

[PR 267](https://github.com/Fytala-Charles/Bosak.Schema/pull/267)
merged at 7367d81fe5b377c36f2ea7f02fc3b4c129fa0eba.
[PR 268](https://github.com/Fytala-Charles/Bosak.Schema/pull/268)
at 2799c9f014cc3a82ea33bc59fd068bccf157afab records the comparison for
[local type unavailability](../docs/schema-rc-readiness/local-type-unavailable/README.md).
Both sessions accept vc013. The audit has 100 expected valid results,
65 expected invalid results and 31 unsupported cases. Signed beta.12
remains the release baseline. RC promotion stays on hold.

[PR 265](https://github.com/Fytala-Charles/Bosak.Schema/pull/265)
merged at 133fb19cf21b752e0980fac63c6b62ddca7c651d and
[PR 266](https://github.com/Fytala-Charles/Bosak.Schema/pull/266)
merged at 4f61fcf1646e0fce352e95c85ee84b12213a5fd8.
[PR 267](https://github.com/Fytala-Charles/Bosak.Schema/pull/267)
at 5ac17b964318e9ce1a491ebd6e3c9f022d241a42 records the comparison for
[repeated nillable references](../docs/schema-rc-readiness/nillable-anytype-reference/README.md).
Both sessions reject QFE1700f3 at assessment. The audit has 99 expected
valid results, 65 expected invalid results and 32 unsupported cases.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 264](https://github.com/Fytala-Charles/Bosak.Schema/pull/264)
merged at ab834c23d28e456a758cdb60df8ce50dfcbb6bad.
[PR 265](https://github.com/Fytala-Charles/Bosak.Schema/pull/265)
at dc05d884a7c998030116dddfa5e40280b2a80d33 was the original base of
[PR 266](https://github.com/Fytala-Charles/Bosak.Schema/pull/266)
at 22b62c75c7628d38edc48f8a44ace2201a7b98c6.
The [remaining 33 review](../docs/schema-rc-readiness/remaining-33-review/README.md)
reproduces all 196 originals and 156 controls. Fourteen schemas stop
at assembly and 19 at compilation. Prioritize QFE1700f3 while retaining
the implicit type and the existing 16-item assessment limit.

The [recursive attribute path candidate](../docs/schema-rc-readiness/recursive-attribute-paths/README.md)
builds on finite paths at d8faa85956f166688b8c3df37738e30e5a2a9a9d.
Both sessions now reject the d4_3_15ii32 instance after successful schema
compilation. The audit has 99 expected valid results, 64 expected invalid
results and 33 unsupported cases. The existing named cycle budget is
16 elements including the root. Signed beta.12 remains the release
baseline and RC promotion stays on hold.

[PR 263](https://github.com/Fytala-Charles/Bosak.Schema/pull/263)
merged at 4e12a6076435bd7c17282ad1ff31b919ac5ed1e6.
[PR 264](https://github.com/Fytala-Charles/Bosak.Schema/pull/264)
at a6023606c05cc8dff38a3d75dad95bc7f08ecd40 establishes the comparison for
[finite attribute paths](../docs/schema-rc-readiness/finite-attribute-paths/README.md).
Both sessions distinguish an absolute path error from a relative count
of zero. Recursive variants remain unsupported at this checkpoint.

[PR 262](https://github.com/Fytala-Charles/Bosak.Schema/pull/262)
merged at 64e756c70d58baa9b6e059c12aaa8a113183d2cc.
[PR 263](https://github.com/Fytala-Charles/Bosak.Schema/pull/263)
at 957123611c1bb4ed46895656d0f2dc6b2fd589a8 carries the ordered suffix changes.
The [recursive subtree review](../docs/schema-rc-readiness/recursive-subtree-review/README.md)
isolates three compile limits for d4_3_15ii32 across 15 observations.
The audit remains at 162 matches and 34 unsupported cases. Qualify
finite path semantics separately from recursive type binding.

[PR 261](https://github.com/Fytala-Charles/Bosak.Schema/pull/261)
merged at 801de93c36dfe1494a052fbdff2208ab97e851b2.
[PR 262](https://github.com/Fytala-Charles/Bosak.Schema/pull/262)
at 94f841e211286d34b32a176fbaf453cda8e96785 is the comparison point for
[child counts and ordered attribute suffixes](../docs/schema-rc-readiness/ordered-attribute-suffixes/README.md).
Both sessions accept assert_015. The audit has 99 expected valid
results, 63 expected invalid results and 34 unsupported cases.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 260](https://github.com/Fytala-Charles/Bosak.Schema/pull/260)
merged at 96c0d37e98f970302c2847369f5fd439906e63d5.
[PR 261](https://github.com/Fytala-Charles/Bosak.Schema/pull/261)
at 788f69f2bfa25418c5fa99e422af962f0a4d99d1 is the comparison point for
[paired simple-content assertions](../docs/schema-rc-readiness/simple-content-assertions/README.md).
Both sessions accept assert_016. The audit now has 98 expected valid
results, 63 expected invalid results and 35 unsupported cases.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 259](https://github.com/Fytala-Charles/Bosak.Schema/pull/259)
merged at 28835e2401cf4b37fe5d3b1a9c36954a6c0a3003.
[PR 260](https://github.com/Fytala-Charles/Bosak.Schema/pull/260)
at 0f92a76f1d906903df1269618c28d1a86fe60e5d is the comparison point for
[ascending integer assertions](../docs/schema-rc-readiness/ascending-integer-assertion/README.md).
Both sessions accept assert_026. The audit now has 97 expected valid
results, 63 expected invalid results and 36 unsupported cases.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 258](https://github.com/Fytala-Charles/Bosak.Schema/pull/258)
merged at ebf2592e990b8b800e991a1aff1727477908c38d.
[PR 259](https://github.com/Fytala-Charles/Bosak.Schema/pull/259)
at bc36ee4412262eff6d47ebac1e677e3eae3dc0f7 is the comparison point for
[versioning metadata on totalDigits](../docs/schema-rc-readiness/totaldigits-version-metadata/README.md).
Both sessions reject vc_005 as expected. The audit now has 96 expected
valid results, 63 expected invalid results and 37 unsupported cases.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 257](https://github.com/Fytala-Charles/Bosak.Schema/pull/257)
merged at bd70b6cdd289acb6620ee3f1e0209c24cd217b51.
[PR 258](https://github.com/Fytala-Charles/Bosak.Schema/pull/258)
at 2abc6eeb8db15ba5b07eea449dec1ac163651cfe is the baseline for the
[current-date child assertion and six-case review](../docs/schema-rc-readiness/current-date-child-assertion/README.md).
Both sessions accept d4_3_15v13 in the 2026 episode. The audit now
has 96 expected valid results, 62 expected invalid results and 38
unsupported cases. Investigate lowercase versioning metadata on
totalDigits next. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

[PR 256](https://github.com/Fytala-Charles/Bosak.Schema/pull/256)
merged at 0d4bcea54e50ad26a769118f4a1acd93fbd46771.
[PR 257](https://github.com/Fytala-Charles/Bosak.Schema/pull/257)
at 8c7f43c329a40b62215e25f9090eeaecd10360f4 is the comparison point for
[QName attribute assertions](../docs/schema-rc-readiness/qname-attribute-assertions/README.md).
Both sessions accept assert024. The audit now has 95 expected valid
results, 62 expected invalid results and 39 unsupported cases. A child
with an unbounded maximum retains the 16-occurrence assessment limit.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 255](https://github.com/Fytala-Charles/Bosak.Schema/pull/255)
merged at 9250c406f6a6e576d2eb5b2749b4bc13ec59f514.
[PR 256](https://github.com/Fytala-Charles/Bosak.Schema/pull/256)
at a99b5eae2fb3742f0af67a912b910b656ae1367c is the comparison point for
[identity attribute assertions](../docs/schema-rc-readiness/identity-attribute-assertions/README.md).
Both sessions reject s3_3_4ii24 as expected. The audit now has 94
expected valid results, 62 expected invalid results and 40 unsupported
cases. The QName case assert024 still needs per-child equality and
extended occurrence support. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

[PR 254](https://github.com/Fytala-Charles/Bosak.Schema/pull/254)
merged at ba1dce894c5f1c4c1efce2f155583740ac61001e.
[PR 255](https://github.com/Fytala-Charles/Bosak.Schema/pull/255)
at b7e7e2257d0c20bbcf4a6b18d15558068e82c410 supplies the controls for
[repeated scalar choices](../docs/schema-rc-readiness/repeated-scalar-choice/README.md).
Both sessions accept elemZ020 and preserve the other 1,596 outcomes.
The audit now has 94 expected valid results, 61 expected invalid results
and 41 unsupported cases. The 256-node XML input ceiling remains in force.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 253](https://github.com/Fytala-Charles/Bosak.Schema/pull/253)
merged at e4a6e089ba1784fda12dd25dfa0dd03fc89bb0aa.
The [remaining 42 review](../docs/schema-rc-readiness/remaining-42-review/README.md)
uses [PR 254](https://github.com/Fytala-Charles/Bosak.Schema/pull/254)
at 30cb5f833717e113ce6bb25b8eaa839bcd734c13. Both sessions match 154
originals. The other 42 stop at compilation, including 16 in catalog
assembly. The 62 diagnostic observations point to elemZ020 as the next
candidate for repeated scalar choices. No engine behavior changed.

[PR 252](https://github.com/Fytala-Charles/Bosak.Schema/pull/252)
merged at 24b40778f0bbc42e360521bf7d672bd963b3aa00.
[PR 253](https://github.com/Fytala-Charles/Bosak.Schema/pull/253)
at 9383f5182681bfb22fa2a54f199ce76ffdf97233 is the comparison point for
[named and grouped fixed integers](../docs/schema-rc-readiness/named-grouped-fixed-integers/README.md).
The new candidate covers the remaining 13 fixed omissions in the
48-schema study. The earlier totals below describe previous candidates.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 251](https://github.com/Fytala-Charles/Bosak.Schema/pull/251)
merged at 497983c549b2b85ea72950e1cc059b957ae6b3d1.
[PR 252](https://github.com/Fytala-Charles/Bosak.Schema/pull/252)
at 5f10dd386877b3637f21d54a2e11e44ec92079d6 is the baseline for
[nested fixed integers](../docs/schema-rc-readiness/nested-fixed-integers/README.md).
Both sessions now supply all six anonymous nested omissions in the
48-schema study. Eleven of 24 fixed omissions receive values and 13
remain unsupported. All 57 previously refused omission observations
in the two catalog matrices match the independent verdicts. The audit
remains at 154 matches and 42 unsupported. Signed beta.12 remains
the release baseline. RC promotion stays on hold.

### Imported choice baseline

[PR 251](https://github.com/Fytala-Charles/Bosak.Schema/pull/251)
at f245a34ced9bf81bd9aa0cf5575423eda378f184 is the baseline for the
[imported choice attribute candidate](../docs/schema-rc-readiness/imported-choice-attributes/README.md).
Both sessions accept attQ019. All ten original attribute cases now match.
The audit has 93 expected valid and 61 expected invalid results, with
42 unsupported. At this baseline, five of 24 fixed omission controls received a supplied
value and 19 remained unsupported. Signed beta.12 remains the
release baseline. RC promotion stays on hold.

### Group redefinition baseline

The [local group redefinition candidate](../docs/schema-rc-readiness/local-group-redefinitions/README.md)
builds on 65c623ca2980a20682154a3abbb5afccadb7fa7e. Both sessions
reject attgC006 and accept attgC007, attgC036 and attgC038 as expected.
The audit now has 92 expected valid and 61 expected invalid results,
with 43 unsupported. Only attQ019 remains from the ten attribute cases.
Omitted fixed values on nested owners remain outside this change.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

### Mixed attribute baseline

[PR 250](https://github.com/Fytala-Charles/Bosak.Schema/pull/250)
merged at 011769ff74b60c36975762e5b935777fd457fc52.
Both sessions now accept attgD005 with [mixed text and attribute groups](../docs/schema-rc-readiness/mixed-attribute-groups/README.md).
The audit has 89 expected valid and 60 expected invalid results,
with 47 unsupported. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

### Six-case review baseline

[PR 249](https://github.com/Fytala-Charles/Bosak.Schema/pull/249)
merged at 3b6ffbaa5a4240116c306f7e72e96b479a94a928.
[PR 250](https://github.com/Fytala-Charles/Bosak.Schema/pull/250)
at fda83c8631b93eff652077557e0d5a7edd4d7b3e is the baseline for the
[six remaining attribute cases](../docs/schema-rc-readiness/remaining-attribute-cases/README.md).
The pinned and rebuilt packages agree on 1,476 observations across
102 schemas. All six originals were unsupported at that revision.
The audit then stood at 148 matches and 48 unsupported cases. Signed
beta.12 remains the release baseline. RC promotion stays on hold.

### Implicit choice attribute baseline

[PR 249](https://github.com/Fytala-Charles/Bosak.Schema/pull/249)
at ed69419e8f4127c54e61c2be8f0191ecdcf7d520 is the baseline for
[implicit choice attributes](../docs/schema-rc-readiness/implicit-choice-attributes/README.md).
Both sessions accept attF003 and attMb008 and reject attJ008 as expected.
Of 196 cases, 88 match expected valid results, 60 match expected invalid
results and 48 remain unsupported. Six cases from the attribute review
remain open. Signed beta.12 remains the release baseline. RC promotion
stays on hold.

### Single complex choice baseline

[PR 248](https://github.com/Fytala-Charles/Bosak.Schema/pull/248)
merged at 5d71b1f6cf34b691cd15aedb1fb8e7b6f07522ec.
The [single complex choice candidate](../docs/schema-rc-readiness/single-complex-choice/README.md)
correctly rejects the unqualified attributes in attMa001 in both sessions.
Of 196 cases, 86 match expected valid results, 59 match expected invalid
results and 51 remain unsupported. At this baseline the three omitted-type cases
still required separate work on implicit anySimpleType. Signed beta.12 remains
the release baseline. RC promotion stays on hold.

### Attribute review baseline

[PR 248](https://github.com/Fytala-Charles/Bosak.Schema/pull/248)
at 3fdad242097757ff6b1a1b5a68d4c7ef8f08c6aa is the baseline for the
[ten attribute cases](../docs/schema-rc-readiness/attribute-cases-review/README.md).
Both sessions agree on 630 observations across 74 schemas. At that revision all ten
originals remained unsupported. Only a sequence was needed to isolate
attMa001. The audit then had 144 matches and 52 unsupported cases.

### Local key baseline

[PR 247](https://github.com/Fytala-Charles/Bosak.Schema/pull/247)
merged at 2fee82d3c36713ddfaaa40a41951505573cca030.
The [local key candidate](../docs/schema-rc-readiness/local-key-scopes/README.md)
accepts idZ006 in both sessions. All eight identity cases now match.
Of 196 audit cases, 86 match expected valid results, 58 match expected
invalid results and 52 remain unsupported. The 22 keyless variants
retain their original outcomes. Signed beta.12 remains the release
baseline. RC promotion stays on hold.

### Local key review baseline

[PR 247](https://github.com/Fytala-Charles/Bosak.Schema/pull/247)
at eb473d66f3b3fa4dd964a916414ec74792d48fcf is the baseline for the
[idZ006 local key review](../docs/schema-rc-readiness/local-key-scope-review/README.md).
At that revision both sessions agreed on 2,500 observations across
100 schemas and the original remained unsupported.
The shallow control accepts 64 elements and refuses a projection of 65.

### Mixed row baseline

[PR 246](https://github.com/Fytala-Charles/Bosak.Schema/pull/246)
merged at 6806eb26e89542fbe8c21e3ac3b84a88ffee2ee1.
The [redefined mixed row candidate](../docs/schema-rc-readiness/redefined-mixed-key/README.md)
accepts idG019 in both sessions. Of 196 cases, 85 match expected valid
results, 58 match expected invalid results and 53 remain unsupported.
Only idZ006 remains open from the eight-case identity review. Signed
beta.12 remains the release baseline. RC promotion stays on hold.

### Redefinition review baseline

[PR 245](https://github.com/Fytala-Charles/Bosak.Schema/pull/245)
merged at a85a403f3de85794f62f710f44dcb0c94a6baf16.
[PR 246](https://github.com/Fytala-Charles/Bosak.Schema/pull/246)
at 7dac9034e873882750d9040d5409256c667be120 is the baseline for the
[idG019 review](../docs/schema-rc-readiness/redefined-key-review/README.md).
Both sessions agree on 1,680 observations across 120 schemas. All nine
compiled controls omit the key and cap the owner count at four. The
original was unsupported at that baseline.

### Imported uniqueness baseline

The [imported string unique candidate](../docs/schema-rc-readiness/imported-string-unique/README.md)
builds on [PR 245](https://github.com/Fytala-Charles/Bosak.Schema/pull/245)
and resolves idF029. Both sessions now match 84 expected valid and 58
expected invalid results. At that stage, 54 of 196 cases were unsupported, including
idG019 and idZ006 from the identity review. Signed beta.12 remains the
release baseline. RC promotion stays on hold.

### Import review baseline

The [imported uniqueness review](../docs/schema-rc-readiness/imported-unique-review/README.md)
uses [PR 245](https://github.com/Fytala-Charles/Bosak.Schema/pull/245)
at d89283666c3e6a70aa5b94eb94b15dca43d293f1. Both sessions agree on
352 observations across 32 schemas. The idF029 import, selector and
required global string reference need separate checks.
[PR 244](https://github.com/Fytala-Charles/Bosak.Schema/pull/244)
merged at b19fe6717af78d9900f2375d8de0c33c05032987.

### Nested reference baseline

The [nested qualified reference candidate](../docs/schema-rc-readiness/nested-qualified-keyref/README.md)
builds on [PR 244](https://github.com/Fytala-Charles/Bosak.Schema/pull/244)
at 14c7b4011d7ab15b3be5b0cc6ce3394c6a5b118c. Both sessions accept
idH030. Of 196 cases, 83 match expected valid results, 58 match expected
invalid results and 55 remain unsupported. Three reviewed identity cases
remained open at that stage (idZ006, idG019 and idF029). The signed beta.12 baseline
is unchanged and RC promotion stays on hold.

[PR 243](https://github.com/Fytala-Charles/Bosak.Schema/pull/243)
merged at 3a55622e3699cd18ee68f786b16ba0567fbc0e64.

### Row-key baseline

The [qualified row key candidate](../docs/schema-rc-readiness/qualified-row-keys/README.md)
builds on [PR 243](https://github.com/Fytala-Charles/Bosak.Schema/pull/243)
at e2858bd56618c41c0415fa5f379e66a797116bb0. Both sessions reject
idL085 and idL087 for incomplete descendant keys and accept idL088.
Of 196 cases, 82 match expected valid results, 58 match expected invalid
results and 56 remain unsupported. Four reviewed identity cases remained
open at that stage (idH030, idZ006, idG019 and idF029). The signed beta.12 baseline
is unchanged and RC promotion stays on hold.

[PR 241](https://github.com/Fytala-Charles/Bosak.Schema/pull/241)
merged at 3fcd72fb53498347760f07c7c1098ab113171285, followed by
[PR 242](https://github.com/Fytala-Charles/Bosak.Schema/pull/242)
at fe956b3e2aea3e9ec20b32060fe58f711d1dc0ef.

### Child-axis baseline

The [scalar key reference candidate](../docs/schema-rc-readiness/scalar-keyref-child-axis/README.md)
resolves idL054 through a qualified child:: field. Of 196 cases, 81
match expected valid outcomes, 56 match expected invalid outcomes and
59 remain unsupported. Seven of the eight reviewed identity cases
remained open at this stage. Signed beta.12 remains the release baseline. RC promotion
stays on hold.

### Review baseline

The [identity constraint review](../docs/schema-rc-readiness/identity-constraint-review/README.md)
using the head of [PR 242](https://github.com/Fytala-Charles/Bosak.Schema/pull/242)
covers eight originals, 118 schema variants and 478 observations per session.
PR 242 built on [PR 241](https://github.com/Fytala-Charles/Bosak.Schema/pull/241).
Only idL054 reaches its expected verdict by shortening a single axis step.

The [repeated strict wildcard candidate](../docs/schema-rc-readiness/imported-repeated-wildcard/README.md)
builds on the attribute group extension at d1d0063a. Both sessions
accept wildG010. Across 196 cases, 80 match expected valid results,
56 match expected invalid results and 60 remain unsupported. The
candidate resolves all three cases from the
[three-case review](../docs/schema-rc-readiness/wildcard-attribute-group-review/README.md).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

### Earlier candidates

[PR 240](https://github.com/Fytala-Charles/Bosak.Schema/pull/240) merged
at 88b1578c7ac5f1a973b56248477218ce1db85c76. The
[attribute group extension candidate](../docs/schema-rc-readiness/attribute-group-extension/README.md)
resolves attgC025 and attgC026, bringing the audit to 79 expected valid,
56 expected invalid and 61 unsupported cases. The
[original controls](../docs/schema-rc-readiness/wildcard-attribute-group-review/README.md)
remain historical. The next candidate addresses wildG010.

The [strict singleton candidate](../docs/schema-rc-readiness/strict-singleton-wildcard/README.md)
resolves wildG021, wildG008, wildG036, wildH008 and addB037 in both
sessions. The [remaining 68 review](../docs/schema-rc-readiness/remaining-68-review/README.md)
identified these five standalone cases. That audit had 78 expected
valid results, 55 expected invalid results and 63 unsupported cases in
63 groups. No other frozen results changed. Signed beta.12 remains
the release baseline. RC promotion stays on hold.

[PR 239](https://github.com/Fytala-Charles/Bosak.Schema/pull/239) merged
[child wildcard processing](../docs/schema-rc-readiness/child-attribute-wildcards/README.md)
at 8198559c04fe24211134ac94bda0553ae548238e, resolving both
[xsd021 cases](../docs/schema-rc-readiness/xsd021-review/README.md).
[PR 238](https://github.com/Fytala-Charles/Bosak.Schema/pull/238)
merged [direct integer imports](../docs/schema-rc-readiness/imported-integer-attributes/README.md)
at c0e1bb0e9a2bc38b3a391c56135ba9ebfcb98adb.

[PR 236](https://github.com/Fytala-Charles/Bosak.Schema/pull/236) and
[PR 237](https://github.com/Fytala-Charles/Bosak.Schema/pull/237)
merged [numeric](../docs/schema-rc-readiness/numeric-message-cta/README.md)
and [string alternatives](../docs/schema-rc-readiness/string-switch-cta/README.md)
through 1ffc8e7e8d4d33656dd8a7c341b6796b54e149eb.

[PR 235](https://github.com/Fytala-Charles/Bosak.Schema/pull/235) merged
[even child counts](../docs/schema-rc-readiness/repeated-inner-count/README.md)
at ba61b71954533eb69976c3419f84587a55cdf7a1, resolving assert004 and
leaving 74 refusals across 71 groups.

[PR 234](https://github.com/Fytala-Charles/Bosak.Schema/pull/234) merged
[required local lax wildcards](../docs/schema-rc-readiness/local-lax-tail/README.md)
at cc547736b678061ec8c7804c2e19a235e54b54c3, resolving wild064 and leaving
76 refusals across 72 groups.

[PR 233](https://github.com/Fytala-Charles/Bosak.Schema/pull/233) merged
[scalar keys and references](../docs/schema-rc-readiness/scalar-references/README.md)
at 7c4ca2c774a29ca07c2124ffb2badc04c2619b70, resolving identitytestsuitetest001
and idL052 and leaving 78 refusals across 73 groups.

[PR 232](https://github.com/Fytala-Charles/Bosak.Schema/pull/232) merged
[sibling wildcard exclusions](../docs/schema-rc-readiness/sibling-wildcards/README.md)
at f1fe4b5ce6d3071927a4d95403e2ef3682e2eedd, resolving wild071 and
wild072 and leaving 81 refusals across 75 groups.

[PR 231](https://github.com/Fytala-Charles/Bosak.Schema/pull/231) merged
[singleton lax roots and typed choice groups](../docs/schema-rc-readiness/lax-imported-choice/README.md)
at 0963ba1207fdd484cca080a8dc74bb11875240a5, resolving pscontents00301m2
and targetns00101m2 and leaving 85 refusals across 77 groups.

[PR 230](https://github.com/Fytala-Charles/Bosak.Schema/pull/230) merged
[relative wildcard namespaces and duration keys](../docs/schema-rc-readiness/wildcard-duration-identity/README.md)
at e0b90836c5a92ed4da2bee7484c40ac5af6470fa, resolving nsconstraint00302m1
and zone301 and leaving 89 refusals across 79 groups.

[PR 229](https://github.com/Fytala-Charles/Bosak.Schema/pull/229) merged
[fixed integer groups](../docs/schema-rc-readiness/fixed-integer-attribute-group/README.md)
at f817f218d8b2ac7180503cc2068fcfc2a1feb689, resolving attgD035 and
attgD036 and leaving 93 refusals across 81 groups.

[PR 228](https://github.com/Fytala-Charles/Bosak.Schema/pull/228) merged
[nested typed choices](../docs/schema-rc-readiness/nested-typed-choice/README.md)
at 0430207c86cdadabc34cb301ff594a5752dbc548, resolving both
particles00203m1 cases and leaving 95 refusals across 83 groups.

[PR 227](https://github.com/Fytala-Charles/Bosak.Schema/pull/227) resolved
particlesEc016 and particlesEc033, leaving 97 refusals across 84 groups.

[PR 226](https://github.com/Fytala-Charles/Bosak.Schema/pull/226) resolved
particlesEa009 and particlesEa016, leaving 99 refusals across 86 groups.

[PR 225](https://github.com/Fytala-Charles/Bosak.Schema/pull/225) resolved
ctA047 and ctA048, leaving 101 refusals across 88 groups.

[PR 224](https://github.com/Fytala-Charles/Bosak.Schema/pull/224) resolved
idK004, idG003 and idH010, leaving 103 refusals across 90 groups.

[Anonymous table selectors](../docs/schema-rc-readiness/anonymous-table-selector/README.md)
resolved idF028 and idF035 in PR 223, leaving 106 refusals across 93 groups.

[Unprefixed table selectors](../docs/schema-rc-readiness/unprefixed-table-selector/README.md)
resolved idF027 in PR 222, leaving 108 refusals across 95 groups.

[Qualified row field paths](../docs/schema-rc-readiness/qualified-row-field-paths/README.md)
resolved idL012, idL015, idL029, idL030 and idL038 in PR 221, leaving
109 refusals across 96 groups.

[Qualified row wildcard keys](../docs/schema-rc-readiness/qualified-row-wildcard-key/README.md)
resolved idL033 and idL037 in PR 220, leaving 114 refusals across 101 groups.

[Optional attribute uniqueness](../docs/schema-rc-readiness/optional-string-attribute-unique/README.md)
resolved idF001 in PR 219, leaving 116 refusals across 103 groups.

[String uniqueness](../docs/schema-rc-readiness/string-self-unique/README.md)
resolved idL001 and idL002 in PR 218, leaving 117 refusals across 104 groups.

[Nested required sequences](../docs/schema-rc-readiness/nested-required-sequences/README.md)
resolved mgN002 in PR 217, leaving 119 refusals across 106 groups.

[Single-member all groups](../docs/schema-rc-readiness/singleton-all-count/README.md)
resolved s3_4_6ii01 in PR 216, leaving 120 refusals across 107 groups.

[Single-branch choices](../docs/schema-rc-readiness/repeated-singleton-choice/README.md)
resolved mgJ023 in PR 215, leaving 121 refusals across 108 groups.

[PR 214](https://github.com/Fytala-Charles/Bosak.Schema/pull/214) merged
[namespaced integer content](../docs/schema-rc-readiness/namespaced-int-content/README.md)
at 29782922b35b289264f9425464f478357519f1b0. The [post-merge audit](../docs/schema-rc-readiness/after-214/README.md)
confirmed 48 expected valid and 26 expected invalid verdicts. Only the
derivationmethod00102m2 pair gained verdicts. The 122 remaining refusals
cover 109 groups. Namespace URI policy remains unchanged.

[PR 213](https://github.com/Fytala-Charles/Bosak.Schema/pull/213) merged
[optional singleton sequences](../docs/schema-rc-readiness/optional-singleton-sequence/README.md)
at fb22bdd8a2787c253e0b3aa676afe05a9e846150. The [post-merge audit](../docs/schema-rc-readiness/after-213/README.md)
confirmed 47 expected valid and 25 expected invalid verdicts. Only mgG007
and mgG008 gained verdicts. The 124 remaining refusals cover 110 groups.

[PR 212](https://github.com/Fytala-Charles/Bosak.Schema/pull/212) merged
[bounded simple content IDs](../docs/schema-rc-readiness/simple-content-id/README.md)
at 7cfb2efcfd4d8bae3ded2e82144b493ce7606a49. The [post-merge audit](../docs/schema-rc-readiness/after-212/README.md)
reproduced 46 expected valid and 24 expected invalid verdicts. The 126
remaining refusals cover 112 groups. Diagnostic copies leave these totals
unchanged.

Keep signed beta.12 as the baseline and RC promotion on hold.

PR 211 moved build and manual release actions to Node.js 24.
The [main build](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/50268736503)
passed with zero annotations. Release permissions and gates are unchanged.

The [0.57 optional group change](../docs/schema-rc-readiness/optional-group-attributes/README.md) is based on
439937583a9d6ef4506aee1682218177c763b0f4. Only general group admission
is included. Keep mixed inheritance and direct omission separate. The
published beta.12 package remains the baseline. RC promotion stays on hold.
All 34,832 source tests and 32,387 overlapping local package checks passed.
Only ctB111 and ctE007 gained expected valid verdicts in the frozen replay.

The [performance review](../docs/schema-rc-readiness/NATIVE-READ-REVIEW.md)
closes the current workload study. Retain the production implementation.
The scope review below classifies the 131 beta.12 refusals.

[Schema PR #206](https://github.com/Fytala-Charles/Bosak.Schema/pull/206)
merged the [ownership scans](../docs/ownership-scans/README.md) at 322348ab.
All 34,805 local tests and both CI runs passed. The [latency study](../docs/native-read-latency/README.md)
traces 94.39% of operation checks to live facts on the measured reads.
The [guard study](../docs/native-guard-study/README.md) traced 96.47% of repeat
live checks to six validations. Keep all six. All 528 interruptions
stopped delivery and fresh-document reads succeeded.

The [snapshot lock comparison](../docs/snapshot-lock/README.md) favors retaining
the current monitor. The typed lock cost more per isolated check in both
JIT configurations and public read results varied with tiering.

The [sustained price study](../docs/sustained-price/README.md) measured 1,536
documents. Amount and currency reads used at least 99.8% of measured native
time. Retain the existing XSLT example route. Service limits remain open.

The [two-field prototype](../docs/price-pair/README.md) saved about 15% of
calling-thread allocations with little timing change. All eight retries
refused while simulated withdrawal persisted. Keep separate public reads.

The [current handover](../docs/AGENT_HANDOVER.md) covers the signed beta.12 baseline. The [Core advisor decision brief](../docs/schema-rc-readiness/CORE-ADVISOR-ADOPTION-DECISION.md) was approved for Core PR #512. The 156-case replay matched the recorded observations. Core merged [2d0fae83](https://github.com/Fytala-Charles/Bosak/commit/2d0fae83352a1d065ec01a63b2fac89df76d37f7) without publishing a package.

The [scope audit](../docs/schema-rc-readiness/audit-scope/README.md) reconciles
131 unsupported instances across 117 groups with the beta.12 receipt.
The [diagnostic correction](../docs/schema-rc-readiness/omitted-types/CORRECTION.md)
distinguishes omitted attribute types from malformed QNames internally.
All 34,814 tests passed and the 1,597 public observations stayed unchanged.
At that checkpoint all four implicit-type gains were experimental. RC promotion stays on hold.

## Historical handover of 9 December 2026

The isolated local attribute-key candidate now rejects the original idG009 instance for its missing attribute. The source matches 56/79 gap-focused cases and preserves all earlier outcomes. The signed beta.10 publication baseline remains a separate package checkpoint. [Source replay](../docs/schema-rc-readiness/LOCAL-ATTRIBUTE-KEY-RC-REPLAY.json)

NuGet published the exact sealed 0.56.0-beta.10 package in run 48327076877. Repository signature, reviewed entries, loaded DLL and all nine Core payloads verify. The signed package reproduces 747/748 earlier and 55/79 gap-focused outcomes. [Publication receipt](../docs/schema-rc-readiness/BETA10-PUBLICATION.json)

The exact unpublished 0.56.0-beta.10.local.2 package reproduces 55/79 gap-focused and 747/748 earlier matches. Both facade replays agree, the public API matches signed beta.9, and the original invoice workflow passes. Next review accepted source and controller pins for hosted preparation. [Package qualification](../docs/schema-rc-readiness/BETA10-LOCAL2-QUALIFICATION.md)

The scalar self-key candidate admits idL053 and idL055. The exact local 0.56.0-beta.10.local.1 package replays at 747/748 earlier and 51/79 gap-focused matches through both native facades. Next preflight the thirteen assembly refusals sharing the identity-path prefix diagnostic. [Package checkpoint](../docs/schema-rc-readiness/BETA10-LOCAL-QUALIFICATION.md)

The idL053 and idL055 preflight isolates the root constraint shape and three occurrence-budget guards. The next implementation should share the row and scalar key budget, then bind the self-key and direct or descendant reference field. [Preflight](../docs/schema-rc-readiness/SCALAR-SELF-KEY-PREFLIGHT.md)

The idH019 preflight is 671b981e. Its unchanged catalog and original instance now match through both native facades. The frozen replay reaches 49 matches in 79 cases. Only idH019 changed outcome. [Adoption and replay](../docs/schema-rc-readiness/IDENTITY-TUPLE-ADOPTION.md)

## Suffix instance-type refusal ordering - 28 November 2026

Development 0.54 qualifies correct Unsupported classification for excluded suffix xsi:type before global declaration lookup. All 31,387 source tests (2,226 internal / 29,161 public) and 29,161 overlapping exact-package checks pass. All 31,378 prior names and original fixture bytes remain. 3 authored contracts through both facades plus 3 native proofs add 9 checks. Historical reconciliations: 0 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](../docs/suffix-instance-type-refusal/README.md). Earlier entries remain historical.

## Exact upstream dependency closure recovered - 28 November 2026

Recovered the exact upstream dependency closure at 7bc3365c652a322f3d762021b3879eb92dae7e30: 14 original schema files (eight roots plus six dependencies), three original license/notice files and separately hash-recorded linked W3C license text. Git blob SHA1 and SHA256 provenance verify every imported file. One referenced Japanese path is absent at that pin and one import has no original location; neither is guessed. Through both qualified 0.54 facades, all 11 original cases remain Unsupported with recovered catalogs, as in root-only controls; there are zero mismatches or harness errors. Four roots expose chameleon restrictions, one assembles then reaches a version-controlled future facet, one retains the defaultAttributes assembly gap and two retain relative namespace restrictions. Production implementation/API/Core/version/controller are unchanged by this recovery. Full source 31,378 / package 29,155 qualification is reused from the preceding production suffix delivery, not rerun locally here. [Recovery and next contracts](../docs/catalog-dependency-recovery/README.md). Earlier entries remain historical.

## Bounded strict suffix open content - 28 November 2026

Development 0.54 qualifies bounded explicit strict suffix open content on original inline root finite atomic sequences. All 31,378 source tests (2,223 internal / 29,155 public) and 29,155 overlapping exact-package checks pass. All 31,260 prior names and original fixture bytes remain. 54 authored contracts through both facades plus 10 native proofs add 118 checks. Historical reconciliations: 0 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](../docs/strict-suffix-open-content/README.md). Earlier entries remain historical.

## Strict suffix feasibility and frozen catalog preflight - 28 November 2026

Strict suffix feasibility passes 31,355 isolated source checks: 2,222 internal and 29,133 facade checks. All 31,260 prior names pass without expectation changes; 43 contracts through both facades plus nine native proofs add 95 experimental checks. API 55/663 and nine signed Core 1.86.0 payloads match. All ten unchanged original open-content cases remain Unsupported in production and experiment. Catalog preflight checks eight original roots / 11 case IDs against 687 distinct frozen schema paths through both unchanged production facades; all originals remain Unsupported. Separate included-dependency controls pass and missing-dependency controls refuse. No production source/test/API/Core/version/controller or publication change. [Evidence and next contract](../docs/suffix-catalog-feasibility/README.md). Earlier entries remain historical.

## Default-group batch coverage and readiness - 28 November 2026

Development 0.53 remains unpublished. Fresh unchanged-input runs give pilot 21 matches, structural 75 matches / 54 Unsupported and datatype 584 matches / 14 Unsupported, with zero mismatches or harness errors. All 68 remaining original refusals across 53 schema byte sequences are freshly diagnosed: 67 at compile time and 1 at assessment. Full source 31,260 and overlapping package 29,047 qualification are reused from the immediately preceding simple-content delivery, not new full-suite runs. The exact Schema binary and nine signed Core 1.86.0 payloads are freshly checked, and both invoice facades pass. No semantic, product/test/API/Core/version or publication change. Samples are not a normative specification denominator. [Audit and next contracts](../docs/default-batch-readiness/README.md). Earlier entries remain historical.

## Default groups on existing noninteger simple-content extensions - 28 November 2026

Development 0.53 qualifies original default-attribute groups on existing noninteger source simple-content extensions, preserving governing complex and actual content identities. All 31,260 source tests (2,213 internal / 29,047 public) and 29,047 overlapping exact-package checks pass. All 31,008 prior names and original fixture bytes remain. 120 authored contracts through both facades plus 12 native proofs add 252 checks. Historical reconciliations: 2 public / 1 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](../docs/simple-content-default-groups/README.md). Earlier entries remain historical.

## Default groups on bounded all and choice owners - 28 November 2026

Development 0.52 qualifies original schema default-attribute groups on existing bounded all/choice complex owners without changing model recognition. All 31,008 source tests (2,201 internal / 28,807 public) and 28,807 overlapping exact-package checks pass. All 30,798 prior names and original fixture bytes remain. 98 authored contracts through both facades plus 14 native proofs add 210 checks. Historical reconciliations: 4 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](../docs/all-choice-default-groups/README.md). Earlier entries remain historical.

## Closed attributes after a bounded default-group opt-out - 28 November 2026

Development 0.51 qualifies ordinary undeclared-attribute validity on existing empty/finite-sequence complex owners that explicitly opt out of schema defaults, declare no attribute uses and have no wildcard. All 30,798 source tests (2,187 internal / 28,611 public) and 28,611 overlapping exact-package checks pass. All 30,597 prior names and original fixture bytes remain. 96 authored contracts through both facades plus 9 native proofs add 201 checks. Historical reconciliations: 24 public / 1 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](../docs/default-optout-attributes/README.md). Earlier entries remain historical.

## Schema default-attribute groups - 28 November 2026

Development 0.50 qualifies schema default-attribute groups on existing empty and finite element-only sequence complex owners. Each source type independently applies original group uses unless explicitly opted out. No instance attributes are inserted. All 30,597 source tests (2,178 internal / 28,419 public) and 28,419 overlapping exact-package checks pass. All 30,298 prior names and original fixture bytes remain; 140 authored contracts through both facades plus 19 native proofs add 299 checks. Six historical public assertions are archived and reconciled. Pilot: 21 matches; structural: 74 matches / 55 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](../docs/default-attribute-groups/README.md). Earlier entries remain historical.

## QName length component compatibility - 28 November 2026

Development0.49 qualifies bounded QName length/minLength/maxLength component compatibility. QName values are not measured by prefix spelling, namespace/local-name strings or binary octets; original component inheritance/fixed consistency remains enforced. All30,298 source tests(2,159 internal/28,139 public) and28,139 overlapping exact-package checks pass. All29,913 prior names and original fixture bytes remain;185 authored contracts x2+15native=385new checks. Ten public expectations are archived/reconciled. Pilot21; structural70/59; datatype584/14; zeroerrors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; full XSD1.1/PSVI/C45 acceptance remains pending. [Scope and evidence](../docs/qname-length-facets/README.md). Earlier entries remain historical.

## Named integer restriction chains - 28 November 2026

Development 0.48 qualifies bounded named-integer restriction chains through original named type objects and source facets. All 29,913 source tests (2,144 internal / 27,769 public) and 27,769 overlapping exact-package checks pass. All 29,374 prior names and original fixture bytes remain. There are 252 authored contracts through both facades, one unchanged upstream trial through both facades and 33 native proofs: 539 new checks. Four public and one internal expectations are explicitly reconciled. Pilot21; structural 65/64; datatype 583/15; zero errors. API55/663 and nine signed Core1.86.0 payloads remain unchanged. Unpublished; full XSD1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](../docs/named-integer-bases/README.md). Earlier entries remain historical.

## Post-anonymous-family coverage review — 28 November 2026

The post-anonymous-family review covers all 80 retained Unsupported cases across 65 distinct schemas. Fresh unchanged-binary checks reproduce 79 compile refusals and 1 assessment refusal, with zero harness errors. Product 0.47, API/Core pins and original fixtures remain unchanged. Full source 29,374 and overlapping package 27,263 counts are reused from PR112 qualification, not new suite runs. Next: bounded named-integer restriction chains, QName length-facet compatibility, then schema default-attribute groups before broader open content/composition. Samples are not a specification denominator; full XSD1.1/PSVI/public Core acceptance remains separate. [Review and next contract](../docs/post-anonymous-coverage/README.md). Earlier entries remain historical.

## Anonymous floating restriction bases — 28 November 2026

Development 0.47 qualifies bounded inline anonymous float and double restriction bases. Original unnamed objects, direct base links and facet sources preserve IEEE family mapping/rounding, special values, value/lexical facet ancestry and bounded lifetime rules. All 29,374 source tests (2,111 internal / 27,263 public) and 27,263 overlapping exact-package checks pass. All 28,931 prior names and original test inputs remain; four public expectations are explicitly reconciled and 443 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; broader simple-type/complex-content derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](../docs/anonymous-floating-bases/README.md). Earlier entries remain historical.

## Anonymous URI and text-derived restriction bases — 28 November 2026

Development 0.46 qualifies bounded inline anonymous anyURI, language, Name, NCName, NMTOKEN, ID and IDREF restriction bases. Original unnamed objects, direct base links and facet sources preserve URI/text normalization, lexical families, Unicode scalar lengths, facet ancestry and validation-root identity checks. All 28,931 source tests (2,080 internal / 26,851 public) and 26,851 overlapping exact-package checks pass. All 28,107 prior names and original test inputs remain; 32 public expectations are explicitly reconciled and 824 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; floating/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](../docs/anonymous-text-bases/README.md). Earlier entries remain historical.

## Anonymous binary and QName restriction bases — 28 November 2026

Development 0.45 qualifies bounded inline anonymous hexBinary, base64Binary and QName restriction bases. Original unnamed objects, direct base links and facet namespace scopes preserve exact octets/length, expanded-name QName equality and fixed/enumeration/whitespace/pattern ancestry. All 28,107 source tests (2,044 internal / 26,063 public) and 26,063 overlapping exact-package checks pass. All 27,708 prior names and original test inputs remain; 26 public expectations are explicitly reconciled and 399 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](../docs/anonymous-interchange-bases/README.md). Earlier entries remain historical.

## Anonymous duration restriction bases — 27 November 2026

Development 0.44 qualifies bounded inline anonymous duration, yearMonthDuration and dayTimeDuration restriction bases. Original unnamed objects, direct base links and original facet sources preserve exact month/second values, family grammar, equality/partial ordering and fixed/enumeration/bound/whitespace/pattern ancestry. All 27,708 source tests (2,025 internal / 25,683 public) and 25,683 overlapping exact-package checks pass. All 27,209 prior names and original test inputs remain; six public expectations are explicitly reconciled and 499 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](../docs/anonymous-duration-bases/README.md). Earlier entries remain historical.

## Anonymous Gregorian restriction bases — 27 November 2026

Development 0.43 qualifies bounded inline anonymous gYear, gYearMonth, gMonth, gMonthDay and gDay restriction bases. Original unnamed objects, direct base links and original facet sources preserve existing Gregorian component/value mapping, timezone equality/partial order and fixed/enumeration/bound/whitespace/pattern ancestry. All 27,209 source tests (2,002 internal / 25,207 public) and 25,207 overlapping exact-package checks pass. All 26,412 prior names and original test inputs remain; six public expectations are explicitly reconciled and 797 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](../docs/anonymous-gregorian-bases/README.md). Earlier entries remain historical.

## Anonymous dateTimeStamp restriction bases — 27 November 2026

Development 0.42 qualifies bounded inline anonymous xs:dateTimeStamp restriction bases. Original unnamed base objects, direct derivation links and original facet sources preserve inherited required timezone, exact calendar values and existing fixed/bound/whitespace/pattern ancestry. All 26,412 source tests (1,975 internal / 24,437 public) and 24,437 overlapping exact-package checks pass. All 26,198 prior names and original test inputs remain; two public expectation/kind cases are explicitly reconciled and 214 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](../docs/anonymous-stamp-bases/README.md). Earlier entries remain historical.

## Anonymous dateTime and time restriction bases — 27 November 2026

Development 0.41 qualifies bounded inline anonymous xs:dateTime and xs:time restriction bases. Original unnamed base objects, direct derivation links and exact original facet sources preserve fractional seconds, enumeration equality, partial-order bounds, fixed/timezone/whitespace facets and lexical pattern ancestry. All 26,198 source tests (1,961 internal / 24,237 public) and 24,237 overlapping exact-package checks pass. All 25,834 prior names and original test inputs remain; four public expectations are explicitly reconciled and 364 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; dateTimeStamp, other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](../docs/anonymous-calendar-bases/README.md). Earlier entries remain historical.

## Anonymous date restriction bases — 27 November 2026

Development 0.40 qualifies bounded inline anonymous xs:date restriction bases. Original unnamed base objects, direct derivation links and original facet sources preserve existing date equality, enumeration, partial-order bounds, explicitTimezone and lexical pattern ancestry. All 25,834 source tests (1,939 internal / 23,895 public) and 23,895 overlapping exact-package checks pass. All 25,624 prior names and original test inputs remain; four public expectations are explicitly reconciled and 210 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other calendar/interchange/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](../docs/anonymous-date-bases/README.md). Earlier entries remain historical.

## Anonymous integer and Boolean restriction bases — 27 November 2026

Development 0.39 qualifies bounded inline anonymous integer-family and Boolean restriction bases. Actual unnamed base objects, direct derivation links and original facet sources preserve exact integer bounds/enumeration/digits, numeric patterns and Boolean fixed-collapse/pattern ancestry. All 25,624 source tests (1,925 internal / 23,699 public) and 23,699 overlapping exact-package checks pass. All 25,369 prior names and original test inputs remain; four public expectations are explicitly reconciled and 255 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, assertions, broader named-integer derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](../docs/anonymous-integral-bases/README.md). Earlier entries remain historical.

## Anonymous decimal and string restriction bases — 27 November 2026

Development 0.38 qualifies bounded inline anonymous decimal and xs:string/normalizedString/token restriction bases. Original unnamed base objects, direct derivation links, facet ancestry and original source contexts remain authoritative. All 25,369 source tests (1,910 internal / 23,459 public) and 23,459 overlapping exact-package checks pass. All 25,171 prior names and original test inputs remain; five public expectations and one native case are explicitly reconciled, and 198 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. The preceding empty-union rejection is corrected: an empty union is a valid type with no values. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](../docs/anonymous-scalar-bases/README.md). Earlier entries remain historical.

## Anonymous compound restriction bases — 27 November2026

Development0.37 qualifies inline anonymous list/union restriction bases at admitted simple-type placements. Original unnamed base objects, direct derivation links, item/member identities and facet/source scopes are preserved without synthetic names or declarations. All25,171 source tests(1,898 internal/23,273 public) and23,273 overlapping exact-package checks pass. All24,979 prior names, expectations and original inputs remain unchanged;192 checks added. Pilot21; structural65/64; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; anonymous atomic/complex bases, broader overrides/derivation and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/anonymous-restriction-bases/README.md). Earlier entries remain historical.

## Documentation annotation language — 27 November2026

Development0.36 qualifies xml:lang on admitted xs:documentation wrappers using the dated XML namespace schema union: collapsed valid xs:language or exact empty undeclaration; whitespace-only is Invalid. Payloads stay opaque and original assessment/component/value/nil authority is unchanged. All24,979 source tests(1,884 internal/23,095 public) and23,095 overlapping exact-package checks pass. All24,733 prior names and original inputs remain;246 checks added. Original MK-084 has two explicitly reconciled facade compile expectations. Pilot21; structural64/65; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; other wrapper attributes/locations, inherited metadata and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/annotation-language/README.md). Earlier entries remain historical.

## Bounded anyType nillability — 27 November2026

Development0.35 qualifies nillability on admitted implicit/explicit anyType roots, sequence particles/references and known-lax matches. True nil preserves original anyType/declaration authority with a typed-empty sequence and independent wildcard-attribute assessment; false/omitted nil retains ordinary untypedAtomic values. All24,733 source tests(1,872 internal/22,861 public) and22,861 overlapping exact-package checks pass. All24,501 prior names and original inputs remain;232 checks added. Original AT-055/056 have four explicitly reconciled facade compile expectations. Pilot21; structural63/66; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; general complex/all-choice nil, broader overrides and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/anytype-nillability/README.md). Earlier entries remain historical.

## Abstract global complex types — 27 November2026

Development0.34 qualifies explicit abstract Boolean flags on admitted global named complex types. Frozen original type identities reject abstract actual governing types after admitted instance-type resolution at roots/references/nested/known-lax paths. All24,501 source tests(1,858 internal/22,643 public) and22,643 overlapping exact-package checks pass. All24,313 prior names and original inputs remain;188 checks added. Original AE-089 has two explicitly reconciled facade expectations. Pilot21; structural61/68; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader complex overrides/nillability, local complex abstract and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/abstract-complex-types/README.md). Earlier entries remain historical.

## Global simple-type final controls — 27 November 2026

Development 0.33 qualifies explicit final controls on global named simple types. Restriction, list, union and simple-content extension edges resolve source-bound names and reject prohibited methods before a compiled schema is published. All 24,313 source tests (1,846 internal /22,467 public) and22,467 overlapping exact-package checks pass. All24,147 prior names and original inputs remain unchanged;166 checks added. Pilot21; structural59/70; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader derivation, finalDefault, complex-type final and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/simple-type-final/README.md). Earlier entries remain historical.

## Abstract global element declarations — 27 November 2026

Development 0.32 qualifies abstract Boolean flags on existing admitted global element declarations. Immutable canonical declaration identities enforce direct-use rejection at roots, references and known-lax matches before type/nil selection, without marking shared types or same-name locals abstract. All24,147 source tests(1,840internal/22,307public) and22,307 overlapping package checks pass. All23,953 prior names and original test inputs remain unchanged;194 checks added with no historical expectation changes. Pilot21; structural55/74; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; substitution groups, abstract complex types and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/abstract-elements/README.md). Earlier entries remain historical.

## Text-only anyType choice alternatives — 27 November 2026

Development 0.31 qualifies direct text-only implicit/explicit anyType alternatives in bounded choice roots and named aliases. One selected expanded-name branch may repeat within existing occurrence bounds; mixed alternatives remain Invalid. Original declarations/canonical anyType and actual untypedAtomic text, including empty strings, retain physical order. All23,953 source tests(1,826internal/22,127public) and22,127 overlapping package checks pass. All23,793 prior names remain;160 checks added. Pilot21; structural53/76; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader composition/projection and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/choice-anytype-terminals/README.md). Earlier entries remain historical.

## Text-only anyType all-group members — 27 November 2026

Development 0.30 qualifies direct text-only implicit/explicit anyType members in bounded all-group roots and named aliases. Original local declarations and canonical anyType components remain; actual values are original untypedAtomic text, including empty strings. Unordered matching preserves physical-order facts and typed scalar siblings. All23,793 source tests(1,814internal/21,979public) and21,979 overlapping package checks pass. All23,649 prior names remain;144 checks added. Pilot21; structural50/79; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader composition/projection and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/all-anytype-terminals/README.md). Earlier entries remain historical.

## Empty-owner skip attribute wildcards — 27 November 2026

Development 0.29 qualifies skip attribute wildcards on empty complex owners. Skipped extras have no node declaration, anySimpleType node types and original untypedAtomic values, even when globals exist. Roots with skipped extras project to canonical anyType; no-extra roots retain original empty typing. Explicit uses retain validation. All 23,649 source tests (1,802 internal /21,847 public) and21,847 overlapping package checks pass. All23,485 prior names remain;164 checks are added. Pilot21; structural47/82; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; broader projection, full XSD1.1, PSVI and C45 acceptance remain separate. [Scope and evidence](../docs/skip-empty-attributes/README.md). Earlier entries remain historical.

## Empty-owner lax attribute wildcards — 27 November 2026

Development 0.28 qualifies lax attribute wildcards on empty complex owners. Known globals retain their declaration/type constraints. Undeclared attributes at an empty root carry no declaration, anySimpleType node types and untypedAtomic values; partial roots project to canonical anyType while original declared schema components remain. All 23,485 source tests (1,790 internal / 21,695 public) and 21,695 overlapping package checks pass. All 23,313 prior names remain, with 172 checks added. Pilot21; structural44/85; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; broader projection, full XSD1.1, PSVI and C45 acceptance remain separate. [Scope and evidence](../docs/lax-empty-attributes/README.md). Earlier entries remain historical.

## Simple-content strict attribute wildcards — 27 November 2026

Development 0.27 qualifies strict attribute wildcards on existing noninteger simple-content extension owners. Original complex governing components and actual scalar values remain distinct, with independent global attribute validation. All 23,313 source tests (1,776 internal / 21,537 public) and 21,537 overlapping fresh package checks pass. All 23,171 prior test names remain; 142 checks are added. The frozen pilot has 21 matches; structural samples have 43 matches / 86 Unsupported; datatype samples have 582 matches / 16 Unsupported, with zero errors. API 55 types / 663 rows and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain separate. [Scope and evidence](../docs/simple-content-wildcards/README.md). Earlier entries remain historical.

## Mixed-sequence strict attribute wildcards —26November2026

Development0.26 qualifies strict attribute wildcards on existing finite mixed sequence owners, retaining original mixed types/declarations and raw untypedAtomic aggregates independently from normalized child/attribute values. All23,171source tests(1,764internal/21,407public) and21,407overlapping fresh package checks pass. All23,025prior names retained;146controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; wider models/modes/composition and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/mixed-wildcards/README.md). Earlier entries remain historical.

## All/choice-root strict attribute wildcards —26November2026

Development0.25 qualifies strict attribute wildcards on existing bounded nonempty all/choice root models and named-root aliases. Original particle validation, physical-order values and governing identities remain. All23,025source tests(1,752internal/21,273public) and21,273overlapping fresh package checks pass. All22,843prior names retained;182controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; broader containers/modes/composition and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/group-wildcards/README.md). Earlier entries remain historical.

## Sequence-owner strict attribute wildcards —26November2026

Development0.24 qualifies strict attribute wildcards on finite, direct, nonempty element-only sequence owners, preserving original governing types/declarations and independent child/attribute validation. All22,843source tests(1,740internal/21,103public) and21,103overlapping fresh package consumers pass. All22,704prior names remain;139controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; wider owners/modes/composition and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/sequence-wildcards/README.md). Earlier entries remain historical.

## Strict wildcard exclusions — 26 November 2026

Development 0.23 qualifies bounded notNamespace/notQName exclusions on strict empty-owner attribute wildcards, including source-bound QNames and ##defined. All 22,704 source tests (1,729 internal /20,975 public) and20,975 overlapping fresh package consumers pass. All22,570 prior names remain;134 controls are added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads are unchanged. Unpublished; wider owners/modes/composition and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/wildcard-exclusions/README.md). Earlier entries remain historical.

## Strict attribute wildcards — 26 November 2026

Development 0.22 qualifies bounded strict attribute wildcards on empty complex owners. All 22,570 source tests (1,719 internal / 20,851 public) and 20,851 overlapping fresh package consumers pass. All 22,426 prior names remain; 144 controls are added. Pilot 21 matches; structural 43 matches / 86 Unsupported; datatype 582 matches / 16 Unsupported; zero errors. API 55 types / 663 rows and nine signed Core 1.86.0 payloads are unchanged. Unpublished; broader wildcard modes, negative constraints, inheritance and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/strict-attributes/README.md). Earlier entries remain historical.

## Declaration-absent lax content — 26 November 2026

Development 0.21 qualifies declaration-absent lax elements and application attributes beneath uninterrupted anyType ancestor chains. All 22,426 source tests (1,711 internal / 20,715 public) and 20,715 overlapping fresh package consumers pass. All 22,346 prior names remain; 80 controls are added. Pilot 21 matches; structural 41 matches / 88 Unsupported; datatype 582 matches / 16 Unsupported; zero errors. API 55 types / 663 reflection rows and nine signed Core 1.86.0 payloads are unchanged. This candidate is unpublished; broader wildcards, partial-type projection and full XSD 1.1/PSVI/C45 remain separate. [Scope and evidence](../docs/absent-lax/README.md). Earlier entries remain historical.

## Known-declaration anyType lax matches —26November2026

Development0.20 qualifies bounded anyType lax matches against original known global element/attribute declarations. Source22,346/internal1,703/public20,643 and fresh package20,643 overlapping checks pass; all22,198 prior names remain with148 added. Pilot21matches; structural41matches/88Unsupported; datatype582matches/16Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. Unknown/declaration-absent lax nodes remain Unsupported; no publication or fullXSD1.1/PSVI/C45 acceptance. [Contract, guide and evidence](../docs/known-lax/README.md). Earlier dated entries remain historical.

## Text-only anyType terminals —26November2026

Development0.19 qualifies text-only implicit/explicit anyType terminals with canonical anyType governing and actual untypedAtomic components. Source22,198/internal1,695/public20,503 and fresh package20,503 overlapping tests pass; all22,030 prior names remain with168 added. Pilot21matches; structural41matches/88Unsupported; datatype582matches/16Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. Wildcard child/application-attribute assessment remains Unsupported; no publication or fullXSD1.1/PSVI/C45 acceptance. [Guide and evidence](../docs/anytype-terminals/README.md). Earlier dated entries remain historical.

## Bounded numeric lexical patterns —26November2026

Development0.18 qualifies bounded integer/decimal lexical pattern facets independently from exact numeric normalization. Source22,030/internal1,687/public20,343 and fresh package20,343 overlapping tests pass; all21,870 prior names remain with160 added. Pilot21matches; structural39matches/90Unsupported; datatype582matches/16Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. No publication or fullXSD1.1/PSVI/C45 acceptance. [Guide and evidence](../docs/numeric-patterns/README.md). Earlier dated entries remain historical.

## Empty complex owners with attributes — 26 November 2026

Development0.17 qualifies declared attributes on bounded empty complex owners, with original empty typed values and independent attribute/member provenance. Source21,870/internal1,679/public20,191 and fresh package20,191 overlapping tests pass; all21,730 prior names remain with140 added. Pilot21matches; structural39matches/90Unsupported; datatype568matches/30Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. No publication or fullXSD1.1/PSVI/C45 acceptance. [Guide and evidence](../docs/empty-owners/README.md). Earlier dated entries remain historical.

## Bounded document identity coverage — 26 November 2026

Development 0.16 qualifies bounded ID/IDREF/IDREFS validation: owner-aware ID bindings, forward references, actual union/list members and assessment-local resolution. Source 21,730 and fresh package 20,059 overlapping tests pass; all 21,544 prior names remain. The frozen datatype sample improves to 558 matches / 40 Unsupported (+21 admissions), with zero errors. Pilot21 and structural39/90 remain unchanged. Public API55 types/663 rows and signed Core1.86.0 are unchanged. No publication or full XSD1.1/C45 acceptance. [Scope and qualification](../docs/identity-coverage/README.md). Earlier dated entries below remain historical.

## Original markup and annotation coverage — 26 November 2026

Development0.15 adds original instance comment/PI support and bounded opaque schema annotations before declaration scans/closed assembly. [Guide](../docs/markup-coverage/GUIDE.md); [readiness](../docs/markup-coverage/BETA-READINESS.md). Source21,544/package19,881overlapping pass; API55names/663rows and signed Core1.86.0 unchanged. Frozen21matches; structural39/90; datatype537/61; zeroerrors. Original invoice workflow passes. Earlier dated entries are historical; publication/fullXSD/C45 remain separate.

## Bounded structural coverage â€” 26 November 2026

Development 0.14 adds empty all/optional empty choice and original anonymous attribute simple types on admitted owners. The [guide](../docs/structural-coverage/GUIDE.md) records capacities and exclusions; [beta readiness](../docs/structural-coverage/BETA-READINESS.md) separates bounded qualification from general XSD1.1/C45 acceptance. All21,358 source/19,701 overlapping package tests pass; API55names/663rows and signed Core1.86.0 are unchanged. Structural sample improves32â†’38 matches; datatype454matches remains co-blocked. Original invoice workflow passes. Earlier dated entries are historical; publication remains separate.

## Native Gregorian fragment candidate â€” 26 November 2026

The 0.13 development candidate adds bounded gYear/gYearMonth/gMonth/gMonthDay/gDay with exact nullable components, REC timezone-aware comparisons, finite facets and original typed/member facts on signed Core1.86.0. GR-901â€“GR-1300 track400 behavioral contracts, including the shared equal-exclusive-endpoint schema correction. Qualification passes21,147 source/19,497 overlapping package tests; API55types/663rows adds15 without removals. Frozen21 and expanded32matches/97Unsupported retain zero errors. Existing lifetime/XML and explicit Unsupported boundaries remain. General legacy operators, ID graphs, full XSD1.1/C45 and publication remain separate. [Scope, bounds and example](../docs/gregorian-400/GUIDE.md).

## Exact native duration candidate â€” 26 November 2026

The 0.12 development candidate adds bounded duration, yearMonthDuration and dayTimeDuration with exact independent months/seconds, finite facets and original selected-member facts on signed Core 1.86.0. Immutable DurationMonths, DurationSeconds and collapsed DurationValue reads retain owner/lifetime and XML boundaries. DU-701â€“DU-900 track 200 behavioral contracts. Qualification passes17,866 source tests and16,249 overlapping package tests; API55 type names/648 rows adds9 without removals. Frozen21 and expanded32matches/97Unsupported retain zero errors. Partial-order and lexical ambiguity exclusions remain explicit; general legacy duration operators, full XSD1.1/C45 and publication remain separate. [Scope, capacities and example](../docs/duration-200/GUIDE.md).

## Native URI and IEEE candidate â€” 26 November 2026

The 0.11 development candidate adds bounded anyURI, float and double validation and immutable typed reads on signed Core1.86.0. URI collapse/ordinal equality and IEEE signed-zero/NaN/rounding semantics retain original nodes, member provenance and owner lifetime. NU-501â€“NU-700 track 200 behavioral contracts, not 200 new specification features. Qualification passes 16,196 source tests and 14,611 overlapping fresh package tests; API adds nine rows with no removals. Frozen 21 and expanded 32 matches / 97 Unsupported have zero errors. All nine signed Core dependencies verify. Reviewed green PR merge and exact-main CI remain delivery gates. Full XSD1.1, general PSVI/C45, augmentation and publication remain separate. [Scope, bounds and example](../docs/numeric-uri-200/GUIDE.md).

## Native text datatype candidate â€” 26 November 2026

The 0.10 development candidate qualifies all 200 text contracts, TX-301â€“TX-500: normalizedString, token, language, XML Name/NCName/NMTOKEN, nonempty NMTOKENS and inherited finite string facets. All 14,548 source tests (1,567 internal / 12,981 public) and 12,981 overlapping fresh package-only public tests pass. Sixteen actual Core proof controls and 25 lifecycle/context controls supplement the 1,600 catalog checks. The public API remains 55 exported type names / 630 reflection rows, with zero additions or removals. All nine Core1.86.0 signed archives/DLLs match publication. Frozen21 and expanded25matches/104Unsupported retain zero mismatches or harness errors. Thirty historical contexts are reconciled with original fixture bytes unchanged. This is bounded behavioral coverage; no full-XSD/C45, public query factory or registry publication. [Scope and evidence](../docs/text-200/README.md).

## Native list and union candidate â€” 25 November 2026

All 200 datatype contracts (DT-101â€“DT-300) are qualified in the 0.9 development candidate: binary/QName values plus bounded lists/unions, original member provenance and six immutable item-read methods. All 12,907 source tests (1,551 internal / 11,356 public) and 11,356 overlapping fresh package-only public tests pass; all nine signed Core 1.86.0 archives/DLLs match publication. API review preserves 55 exported type names and all earlier members, adding six item-read methods in this phase. The frozen pilot remains 21 matches; the expanded 129 cases now have 25 matches / 104 Unsupported / zero errors. Prior atomic/calendar packets and original upstream fixtures remain unchanged. These are behavioral contracts; they do not represent 200 new XSD features or complete specification coverage. No registry publication, public query factory or full-XSD/C45 acceptance. [Scope and sealed evidence](../docs/datatypes-200/README.md).

## Datatype composition candidate â€” 25 November 2026

The 0.8 development candidate qualifies DT-101â€“DT-180: bounded hexBinary/base64Binary/QName values through both native facades, finite facets, original namespace contexts, actual owned Core provenance and detached immutable reads. All 11,848 source tests and 10,308 overlapping fresh package-only tests pass; all nine Core1.86.0 signed archives/DLLs match publication. API review preserves 55 exported type names and all existing members, adding seven reflection rows. The frozen pilot remains 21 matches; expanded samples now have20matches/109Unsupported/zero errors. Lists/unions (DT-181â€“DT-300) remain planned. No Schema publication, public query factory or full-XSD/C45 acceptance. [Scope and evidence](../docs/datatypes-200/README.md).

## Exact native calendars - 25 November 2026

The 0.7 development candidate admits bounded dateTime/time/dateTimeStamp on signed Core 1.86.0 through both native facades, with exact fractional seconds, applicable finite facets, original typed facts and preserved lifetime/capacity gates. All 100 [calendar contracts](../docs/calendar-100/README.md) are qualified: 11,024 source tests and 9,516 overlapping package-only public tests pass. API additions are three enum values and CalendarValue; existing exported type names and members are preserved. The frozen pilot is 21/21; the expanded sample remains 19 matches/110 Unsupported/zero errors. This supersedes earlier calendar-refusal/planned notices below. Published beta.1 and its controller remain historical; no Schema publication or general C45/full-XSD acceptance.

Last updated: 2026-11-29


The [calendar transport prerequisite assessment](../docs/calendar-transport-prerequisites/README.md) completes item 20 of the approved batch. Its 48 handled observations confirm current millisecond precision loss and native dateTime/time/dateTimeStamp refusals against the qualified package. Next is a separately adopted additive exact fractional-second Core contract. No production source/API/pin or publication changes occur; slice 19 qualification is reused without a new execution claim. The batch stops at 20.


## Mixed sequence content - 25 November 2026

Batch slice 19 admits finite sequence mixed content with actual complex governing types and xs:untypedAtomic aggregate facts. Original interleaved text, child order/types/attributes and physical paths remain; invalid children still prevent all fact publication. Empty mixed aggregate is one empty string atom, distinct from nil/Empty/FOTY0012. Existing original-node transport preserves payload annotation and actual atomic provenance. Mixed all/choice/empty/simple-content/assertion/default augmentation/complex nil remain excluded. The16value-bearing budget includes mixed aggregates, each under MaxStringCharacters. REQ-009 remains In Progress; API55types/413rows and signed Core1.81.17 are unchanged. [Contract and Core transport review](../docs/mixed-sequences/README.md).


## Provided attribute default/fixed constraints - 25 November 2026

Batch slice 18 admits provided attribute default/fixed constraints across existing local/global/reference/group owners. Complete-type literals are checked eagerly, effective use/global fixed values compare exactly, and overrides of global fixed require identical values, including date calendar/offset identity. Explicit default+required and fixed+prohibited are Invalid. Provided defaults remain original; optional missing constrained attributes remain Unsupported pending augmented nodes, while required absence stays Invalid. REQ-009 remains In Progress; API55types/413rows and signed Core1.81.17 are unchanged. [Contract and qualification](../docs/attribute-value-constraints/README.md).


## Provided element default/fixed constraints - 25 November 2026

Batch slice 17 admits default/fixed metadata on existing simple element declarations, validates literals against complete actual types/facets and compares provided fixed values with exact family equality. Original provided values and XML remain unchanged; default metadata does not replace provided content. Empty-present default/fixed application remains Unsupported pending augmented XDM text/provenance; optional absent elements remain absent. Nil suppresses default while fixed forbids nil. Complex constraints and reference overrides remain excluded. REQ-009 remains In Progress; API55types/413rows and signed Core1.81.17 are unchanged. [Contract and qualification](../docs/element-value-constraints/README.md).


## Simple nillability and empty typed values - 25 November 2026

Batch slice 16 adds nillability on existing simple-valued element declarations with actual Core IsNilled facts and supported zero-atomic typed values. Any xsi:nil attribute on a nonnillable declaration is Invalid, including false. True nil requires no text/element children; complex nillability and assertion+nillability combinations remain Unsupported. Detached Empty=6, scalar IsRootNilled and node-data IsNilled(path) add three reviewed API rows. Opt-in scalar reads share captured original-node atomization; legacy decimal identity and FOTY0012 boundaries remain. REQ-009 remains In Progress; Core1.81.17 is unchanged. [Contract and transport review](../docs/simple-nillability/README.md).


## Closed named simple-type imports - 25 November 2026

Batch slice 15 extends the explicit catalog overloads with closed imports of named simple-type libraries. Private immutable component namespace metadata preserves actual foreign type/derivation identities and same-local-name distinctions; source QName bindings remain intact. Includes/imports validate expected namespaces even on reused documents. Foreign global elements, complex owners, attributes/groups and no-namespace imports remain Unsupported. Current catalog/component/value bounds apply. All8,788prior outcomes remain unchanged. REQ-009 remains In Progress; public API remains55types/410rows and signed Core1.81.17 is unchanged. [Contract and qualification](../docs/simple-type-imports/README.md).


## Closed schema inclusion - 25 November 2026

Batch slice 14 adds explicit closed schema catalogs to both owned facades through two additive Create overloads. Matching-namespace/context includes resolve relative identifiers and deduplicate cycles/diamonds without external I/O. Original per-source prefix bindings survive private assembly; chameleon conversion, differing effective form/assertion contexts and imports remain Unsupported. Catalog8/32KiB-per-source/64KiB-total/32KiB-aggregate limits apply. All 8,554 prior outcomes remain unchanged; original instance nodes and canonical declaration identities are retained. REQ-009 remains In Progress; nine signed Core 1.81.17 payloads are unchanged. [Contract and API review](../docs/closed-includes/README.md).


## Named sequence model groups - 25 November 2026

Batch slice 13 adds closed named sequence groups at owner content roots and inside sequences, with exactly-one group occurrences. Forward/nested groups cache their original source particles; actual local declarations and anonymous types remain shared across owners. Circular model groups are Invalid under the REC; recursive element graphs through groups are separately Unsupported. Current scalar facets, attribute/assertion exclusions, namespaces and finite budgets remain. All 8,260 earlier outcomes are unchanged; 48 authored cases across both facades/three contexts and six native identity controls qualify the candidate. REQ-009 remains In Progress; API and Core 1.81.17 are unchanged. [Contract and qualification](../docs/model-groups/README.md).


## Global element references - 25 November 2026

Batch slice 12 adds closed global element reference particles with canonical global declaration identity and independent occurrence bounds. Scalar references work in admitted sequence/all/choice shapes; admitted complex containers and simple-content terminals work in sequences. Forward references and eager globals preserve source-order root selection, original nodes and values. Recursive graphs and broader metadata remain Unsupported. All 7,966 previous tests retain their outcomes; 48 cases across both facades/three contexts plus six native identity controls bring source tests to 8,260. REQ-009 remains In Progress; public API and signed Core 1.81.17 payloads remain unchanged. [Contract and qualification](../docs/global-element-references/README.md).


## Attribute-group review correction - 25 November 2026

The corrected candidate preserves the existing nested structural-assertion/application-attribute exclusion for group members. A supported namespace-uri(.) probe reproduced six unintended compile-Valid outcomes; the shared member predicate now retains Unsupported. Original candidate receipts remain sealed, and the final candidate passes7,966source/6,550reviewed package cases. No API/Core/publication change. [Corrected evidence](../docs/attribute-groups-review/README.md).


## Attribute groups with component-preserving union - 25 November 2026

Batch slice 11 adds closed acyclic named groups and actual attribute-use set union on existing owners. Repeated/shared diamond components deduplicate by identity; distinct same-name uses are Invalid. Required flags, global/group-local declarations, original facts and private compilation contexts remain intact. Cycles are Unsupported rather than Invalid because XSD1.1 permits circular groups. Nine measured old results are reconciled without input/ID changes: six valid group cases, two Invalid duplicate-use schemas and one refined missing-group refusal reason. REQ-009 remains In Progress; API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](../docs/attribute-groups/README.md).


## Global attribute declarations and references - 25 November 2026

Batch slice 10 adds closed typed globals and optional/required reference uses on existing attribute owners. Canonical global declaration handles remain shared across uses; each owner keeps its presence constraint and original node origin. Private per-schema context and lookup avoid ambient state or per-use authoritative copies. One measured old malformed ref+name/type case now returns Invalid with unchanged input. Global namespaces, scalar facets, eager unused declarations and capacities are qualified. REQ-009 remains In Progress; public API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](../docs/global-attribute-references/README.md).


## Decimal complex enumeration restriction - 25 November 2026

Batch slice 9 enables local/inherited exact enumeration on the existing attribute/assertion-free decimal complex restriction route, using qualified native base-value validity and narrowing rules. Actual governing complex and anonymous atomic components keep their bases and authority. Fourteen measured old results are reconciled without changing payloads/IDs: six base-invalid schemas are Invalid and eight valid cases compile/assess successfully. Integer/date routes and legacy decimal-only grammar remain unchanged. REQ-009 remains In Progress; API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](../docs/decimal-complex-restriction/README.md).


## Named decimal restriction chains - 24 November 2026

Batch slice 8 adds closed named decimal bases and forward references with actual DerivationBase identity, inherited exact enumeration/range/digit constraints and base-valid declaration checks. Bounds and digit facets narrow the base; same-side exclusive endpoint repetition follows the REC exception. Six measured old results are reconciled with unchanged payloads/IDs. The explicit native derivation path leaves the prior complex/legacy route separate until slice 9. REQ-009 remains In Progress; public API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](../docs/decimal-chains/README.md).


## Direct decimal enumeration - 24 November 2026

Batch slice 7 adds bounded enumeration on direct decimal restrictions in the opt-in facades. Normalized exact coefficient/scale membership preserves original instance XML and typed values, including signed zero and equivalent lexical forms beyond System.Decimal precision. Sixteen source entries and existing raw numeric/digit/scale limits apply before normalization. Legacy enumeration refusal remains; complex restrictions over enumerated decimal bases are explicitly deferred. Two measured IE-093 results are reconciled with actual Decimal reads and unchanged inputs. REQ-009 remains In Progress; API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](../docs/decimal-enumeration/README.md).


## Named Boolean restriction chains - 24 November 2026

Batch slice 6 adds closed named Boolean bases, forward references and facet-free aliases with inherited pattern conjunctions and actual DerivationBase identity. Same-step alternatives, fixed-collapse whitespace, primitive lexical validity and original Boolean/XML facts remain. Automata are compiled once per definition; inherited matching shares the assessment budget/cancellation. Six measured old refusal outcomes are reconciled without changing payloads/IDs. REQ-009 remains In Progress; API and Core 1.81.17 are unchanged. [Contract and qualification](../docs/boolean-chains/README.md).


## Direct Boolean restrictions - 24 November 2026

Batch slice 5 adds direct Boolean patterns, facet-free aliases and explicit collapse whitespace on existing scalar placements. Primitive validity and patterns precede original Boolean fact issuance. Boolean enumeration is inapplicable under XSD 1.1 and is Invalid; assertions, named Boolean base chains, fixed attribute syntax and Boolean complex content stay separate. Nine measured original outcomes are reconciled with original payloads/IDs unchanged, including actual Boolean reads in two older catalogs. REQ-009 remains In Progress; Core 1.81.17 and API are unchanged. [Contract and qualification](../docs/boolean-patterns/README.md).


## Bounded date patterns - 24 November 2026

Batch slice 4 admits the existing finite pattern grammar on direct, named and bounded complex date restrictions. Same-step alternatives and inherited conjunctions check normalized literals; original date components, timezone presence and XML stay intact. New bounds over a patterned ancestor remain Unsupported pending a separate value-space contract. String/date states and matching work share their respective schema/assessment budgets. Numeric complex patterns retain their existing refusal. REQ-009 remains In Progress; Core 1.81.17 and the public API are unchanged. [Contract and qualification](../docs/date-patterns/README.md).


# Packaged guidance reconciled after M1 - 19 November 2026

24 November 2026: authorized batch slice3 adds attribute/assertion-free date complex simple-content restriction with distinct governing/atomic components and exact caller capacities. [Contract](../docs/date-complex-restriction/CONTRACT.md). Ten measured old results change without changing fixtures/IDs, including two unused-definition schemas whose string roots remain string-valued. No public API/Core/publication change.

24 November 2026: authorized batch slice2 adds named date restriction chains, closed forward references and inherited facet/timezone validation. [Contract](../docs/date-chains/CONTRACT.md). Six measured original results change; original inputs/IDs remain. Core1.81.17, public API and publication boundaries remain unchanged.

24 November 2026: authorized specification batch slice1 adds bounded date bounds/explicitTimezone on Core1.81.17. [Contract](../docs/date-bounds/CONTRACT.md); 25measured original results reconciled without changing stimuli/IDs. Full XSD1.1 and publication remain separate. Batch commit/push/PR/green-merge authorization persists for up to20slices.

24 November 2026: [final date-enumeration/Core-baseline review](../docs/date-enumeration-review/README.md) has no blocking findings. All69packets/4797entries verify; prior4874source/3509package/20native qualification stands. Retained minimum migration124/22/32behavior passes and two full historical old-pin failures are explicit. Ready for commit/push/PR only on explicit owner request; no new source changes or publication.

24 November 2026: [bounded date enumeration production candidate](../docs/date-enumeration-implementation/README.md) adopts direct date membership with preserved timezone presence/original values on Core1.81.17. Source4,874cases, package3,509public/20native, six examples and unchanged55type/408rowAPI qualify. Expanded sample16matches/113Unsupported/zeroerrors. Retained migration passes124/22/32behavior cases; two full historical catalogs retain their explicit old-Core pin assertion failures. REQ-009 remains In Progress; no publication.

24 November 2026: [isolated date-enumeration feasibility](../docs/date-enumeration-feasibility/README.md) passes428native controls and4,442regression results after three measured expectation updates. API55types/408rows unchanged; expanded sample16matches/113Unsupported/zero errors. Original container comments are already admitted; scalar comments remain refused. Production enumeration behavior and earlier sealed evidence are unchanged.

24 November 2026: [date-enumeration/value-equality contract](../docs/date-enumeration/README.md) prepared for review on the Core 1.81.17 baseline candidate. Proposed direct date restrictions preserve timezone presence and original typed representations; no implementation/adoption or new semantic execution is claimed. REQ-009 remains In Progress.

24 November 2026: the development candidate now requires **Core 1.81.17**. New qualification uses this single baseline; earlier two-pin evidence and published beta.1 remain historical and unchanged. [Dependency adoption](../docs/core-18117-baseline/README.md).

PR16 now follows merged M1 main3946352. New examples and namespace/diagnostic guidance verified against actual local M1 package; original receipts remain historical. No runtime/tests/dependency/workflow difference from M1 main. See [reconciliation](../docs/package-readme06-reconciled/README.md). Coverage remains primary; no tag/publication/controller changes.

# M1 namespace candidate - 19 November 2026

The local M1 candidate adds namespace-aware expanded declaration names, qualified/unqualified local forms, QName assertion binding and zero-to-eight assertions within the finite decimal shape. All409source cases pass (315implementation/94public), including41authored clause-mapped cases and three real Core-session controls. Package-only94cases pass with Core1.81.2; a separate42case public lane passes with published Core1.81.17. Retained124/23/33binary catalogs pass with onlySchema.dll replaced; these lanes overlap. No Core runtime/API/source-wrapper pin, published package, version/tag or release-controller change. See [evidence](../docs/m1-namespaces/README.md).

# Specification coverage priority - 19 November 2026

Owner priority is specification coverage and useful external application workflows across Bosak and Bosak.Schema. The shared24-area matrix separates bounded native behavior, legacy/descriptor support, refusal and unassessed work;365historical Schema case IDs are indexed without claiming conformance. M1 proposes namespace-aware decimal documents with optional assertions, followed by coherent named-type/attribute/datatype and structural slices. No runtime or release change. See [programme](../docs/specification-coverage/PROGRAM.md). Previous release/candidate entries remain historical.

## Beta.1 publication documentation â€” 18 November 2026

## Packaged README candidate - 19 November 2026

The packaged README now distinguishes the0.6diagnostic API from published0.5.0-beta.1, documents all seven detected reasons and Unspecified/future-value tolerance, and preserves stage-code/message, outcome and grammar boundaries. All three actual C#blocks compile against the local0.6package; public workflow and diagnostic branch probes pass, and ten immutable link destinations are verified. This is documentation only; no new product test count, package build, controller change, tag or publication. Final product source selection waits for review/merge of this package-text change. [Evidence](../docs/package-readme06/README.md).


## Next prerelease review - 19 November 2026

The next prerelease review recommends0.6.0-beta.1 for the merged additive diagnostics, with no tag or publication authorization. Final product source is not selected until the packaged README is updated/reviewed. Controller changes must require365/53catalogs, retain124/23lanes and add a fixed signed published-beta.1/33case compatibility lane; existing provenance/OIDC/artifact/absence guards remain. This is a review proposal only; published beta.1 and runtime/controller/workflow are unchanged. [Review](../docs/prerelease06-review/README.md).


## Bounded Unsupported-reason candidate - 19 November 2026

The local development candidate adds `NativeDecimalDiagnostic.UnsupportedReason` and the fixed `NativeDecimalUnsupportedReason` enum. Existing stage codes/messages, outcomes and grammar are preserved; categories describe one detected refusal and may be Unspecified. All365source cases pass (312 implementation/53public, including20new controls), as do53package-only cases and retained124/23 unchanged-binary replacement catalogs. These lanes overlap and are not additive. The54release and six workload-integrity controls pass. MinVer minimum advances to0.6 for this additive feature;0.6.0-alpha.0.2 is local/unsigned only. Published0.5.0-beta.1 and allCore1.81.2 pins remain unchanged. No commit/push, tag or publication. [Candidate](../docs/unsupported-reasons/README.md).


## Beta.2 gap assessment - 19 November 2026

A public-example beta.2 gap assessment finds no confirmed new beta.1 defect. Namespace support alone would not admit the existing sku/orders schemas. The proposed first bounded slice is clearer Unsupported reason categories, preserving stage codes, input-free diagnostics and current grammar; API/design acceptance and a concrete application priority remain pending. Beta.1 stays current; no implementation or release change. [Assessment](../docs/beta2-gap-assessment/README.md).


Base52a4997daba109bc5daec03522e9fe98725b78aa. Owner requested next steps after beta publication/GitHub prerelease. Canonical current-release docs now point to verified0.5.0-beta.1 and explicit accepted scope/exclusions; dated dossiers remain unchanged. Publication44245557198/preparation44244606595, exact hashes and GitHub asset identities are in docs/beta1-publication/RECEIPT.json. No engine/package/workflow/dependency/version changes or additional publication. [Release guide](../docs/BETA1_RELEASE.md). Worktree .worktrees/Schema.BetaReleaseDocs / docs/schema-beta1-publication. Commit/push/PR still require explicit instruction under AGENTS. Owner selected the public invoice fixture. The package-only trial passes exact reads/XML, supported violation, namespace/attribute refusal, quota/disposal and pre-cancel recovery; all nine Core signatures/payloads verified. No new engine defect or beta.2 expansion justified. See ../docs/BETA1_INVOICE_TRIAL.md. Representative coverage is separate from product totals and is not production-user acceptance.

ï»¿

## Beta.1 preparation â€” 17 November 2026

Bounded ADR009/010 acceptance is merged in PR12; source `2a5abf6fb663313dc32bfeca5bbb8740bbe987ae`, main44174792275 green. [Beta.1 preparation](../docs/BETA1_PREPARATION.md) records the exact product/tag plan and fresh local beta package.345 source,33 package-only, retained124/23 control/replacement cases and nine signed Core1.81.2 payloads pass;54 release and six runner controls pass separately. The controller candidate requires the reviewed beta tag and both retained lanes. No remote beta tag or NuGet beta publication; controller delivery, hosted preparation and exact hosted-artifact approval remain pending. Accepted bounded application scope does not close general CoreC45/ADR006 or production SLA/full-XSD acceptance.

Worktree .worktrees/Schema.BetaRelease, branch release/schema-beta1-preparation; base2a5abf6. Local packet .guard-tmp/schema-beta1-20261117. No commit/push yet: AGENTS requires explicit request. Local tag is isolated from shared repository refs.

## Owner accepted bounded beta ADR/API decisions â€” 17 November 2026

Owner response: "Approve, please commit and push and open PR" to the explicit bounded ADR009/010 decision and31-file review delivery question. Recorded Accepted status for these application-facing Schema contracts, scoped publicCore1.81.2 consumption and listed exclusions. GeneralCoreC45/ADR006 acceptance, productionSLA, beta tag/artifact and publication remain separate/unapproved. Product/source compatibility package and all prior evidence unchanged. Deliver this31-file accepted-contract review as instructed, run hosted checks, then review/merge/main before exact beta source/tag/controller decisions.

Last updated: 2026-11-18

# Bounded beta contract review â€” 17 November 2026

Last updated: 2026-11-17

PR11 merged/main green6d4e1e2bae2ee7889791e9a9dd22a2034cf3ab05. review/schema-beta-contract has concrete Proposed ADR009/010/public facade decisions; originals retained. Clean normalMinVer alpha0.14 compatibility package passes345source/33package/124legacy+23public retained binary catalogs and nineCore1.81.2 signatures. Counts overlap. No acceptance, tag, beta artifact, commit/push or publication. See docs/BETA_CONTRACT_REVIEW.md.

## 19 November 2026 - M2A candidate

Named complex types/QName root references are implemented locally;465source/145minimum-Core/52current-Core and retained124-23-33pass. See docs/m2a-named-types/README.md and adoption before semantic edits. Branch docs/m2a-named-complex-type-scope at0d9e72a plus unstaged changes; no commit/push/publication. Core pins/engine unchanged.

## 19 November 2026 - M2B candidate

Direct named decimal restrictions and selected facets implemented locally;534source cases pass. See docs/m2b-decimal-restrictions/README.md and adoption; baseline6861c04 plus unstaged changes. Core engine/pins/controller and published beta.1 unchanged.

## 19 November 2026 - M2C1 implementation

Ten-type opt-in string/decimal facade implemented locally;614source cases pass. See docs/m2c-string-facade/ADOPTION.md and qualification before edits. Legacy decimal semantics and Core pins unchanged. No commit/push/publication.

## 19 November 2026 - M2C2 Boolean candidate

PR20 merged/main green; primitive Boolean support implemented locally with671source passes. See docs/m2c-boolean/ADOPTION.md and qualification. Core engine/pins/controller unchanged; no commit/push/publication of Boolean work.

## 19 November 2026 - bounded integer candidate

M2C2 merged20cc520/main CI green671/54. Isolated feature/native-integer-scalars locally implements M2C3 with748source tests; see docs/m2c-integer/README.md and ADOPTION.md. No new release/Core pin. Source remains uncommitted pending explicit commit/push request.

## 19 November 2026 - string restriction candidate

M2C3 merged014cb28/main CI green748/54/6. Isolated feature/native-string-restrictions locally implements M2D1 with837source cases; see docs/m2d-string-restrictions/README.md and ADOPTION.md. No new public member/Core pin/release. Source remains uncommitted pending explicit commit/push request.

## 19 November 2026 - root attribute contract

PR23 merged098fdaf/main CI green837/54/6. Isolated docs/native-attribute-contract prepares concrete M2E1 root attribute API/ADR012 and27synthetic public Core probes per lane. Source/API unchanged; actual attribute validation is not implemented. See docs/m2e-attributes/README.md and CONTRACT.md. Proposal remains uncommitted.

## 19 November 2026 - root attribute implementation

M2E1 is locally implemented under docs/m2e-root-attributes with950source cases and unchanged prior837outcomes. Separate owned attribute reads preserve leaf indexing and original facts. Proposed ADR012/general API acceptance and publication remain separate; source is uncommitted. Prior docs/m2e-attributes planning receipts remain sealed.

## 20 November 2026 - decimal simple content

Isolated feature/native-decimal-simple-content ond4eca99 implements direct decimal simple-content root reads with1036source cases. See docs/decimal-simple-content/README.md and ADOPTION.md. Prior950outcomes unchanged; proposal/actual qualification separate, no Core pin/release or general API acceptance. Source is uncommitted.


## Bounded nested-sequence proposal - 20 November 2026

PR25 merged at c34e9fe; fresh main CI44695518279 passed 1,036 source cases,
54 release controls and six workload controls. The [nested-sequence proposal](../docs/nested-sequences/PLAN.md)
defines acyclic named/anonymous element-only nesting, finite occurrences and an
internal terminal-scalar projection preserving existing flat indexes. Proposed
limits are depth 4, 64 expanded element nodes and 16 terminal scalar occurrences
per root. Root attributes remain separate; nested attributes/simple content,
choice/all, recursion, unbounded repetition and nested-profile assertions remain
excluded. Planning only: no new implementation, API, semantic adoption, passed
feature count, Core pin or publication. REQ-009 remains In Progress.


## Nested transport feasibility and semantic adoption - 20 November 2026

The [nested dossier](../docs/nested-sequences/FEASIBILITY.md) records 50 public-only synthetic controls per signed
Core1.81.2/1.81.17 lane (13 new, 37 inherited), 18 package signature/source/payload
checks and an actual pre-implementation Schema refusal. These are transport and
baseline controls, not new product cases or nested validation. A separate exact
Structures/XDM adoption now precedes production changes. All production files,
the 1,036-case source catalog, public API and Core pins remain unchanged. Actual
nested assessment and terminal-only projection implementation are next; REQ-009
remains In Progress. No commit/push or publication.


## Nested-sequence implementation candidate - 20 November 2026

The [adopted nested-sequence candidate](../docs/nested-sequences/README.md) locally implements acyclic named/
anonymous element-only nesting, finite occurrence rules and separate terminal
scalar reads. Existing root attributes/scalar datatypes are reused; complete
original element facts include containers, while ScalarCount/ReadScalar exclude
them. All 1,036 prior source outcomes remain unchanged. The full local suite is
1,125 cases (395 implementation/730 public), including 76 authored nested cases,
four public operation controls and nine actual provider/lifecycle controls.
Depth 4, 16 terminal scalars, defensive 64 element nodes and 16 local anonymous
types are explicit profile ceilings. Nested attributes/simple content, choice/all,
recursion, unbounded repetition and assertions in nested schemas remain excluded.
No new public API, Core pin or published package/controller change; REQ-009 and
general API/C45 acceptance remain In Progress. Package/retained/API evidence is
recorded separately in the candidate dossier, not inferred from source tests.


Nested qualification is complete locally: package-only730minimum-Core and
729unchanged current-reference public cases plus one current-version identity
control pass; retained124/23/33callers pass with onlySchemaDLLchanged. API52types/
389rows is unchanged. All ten actual packaged README C#blocks,18Core signatures/
payload identities,54release and six workload controls pass. Exact source hashes
and overlapping lane scopes are in docs/nested-sequences/QUALIFICATION-RESULTS.json.
Local unsigned0.6.0-alpha.0.13 retains basec34e9femetadata; it is not a published
release. No commit/push, tag/controller or Core integration-pin change.


## Nested container attribute proposal - 20 November 2026

PR26 merged at3e067cd; fresh main CI44706432874 passed1,125source cases,
54release controls and six workload controls. The [nested-attribute proposal](../docs/nested-attributes/PLAN.md)
and proposed ADR014 define separate descendant reads plus immutable owner-element
paths, preserving existing root/terminal indexes. Reuse current local attribute
semantics on nested element-only complex containers, with64potential attribute
uses including root/optional expansions. Planning only: no runtime/API, semantic
adoption or new passed product case. Nested simple content/leaf attributes remain
excluded. REQ-009 and general API/C45 acceptance remain In Progress; published
beta.1, Core pins and release controller are unchanged.


## Nested attribute feasibility and before-code adoption - 20 November 2026

The [nested attribute evidence](../docs/nested-attributes/FEASIBILITY.md) records69public-only controls per signed
Core1.81.2/1.81.17lane (19new/50inherited),18signature/source/payload identities
and four actual pre-implementation Schema/API controls. Exact node/fact binding
rejects authentic same-authority facts swapped across owners. Path prototypes
are detached locators, not facade implementation or authority. Separate dated
Structures/Datatypes/XML/XDM semantic adoption now precedes production edits.
Product source/API and1,125source catalog remain unchanged; broader API/C45,
official suite and publication acceptance remain separate. REQ-009 is In Progress.


## Owner-aware nested attribute candidate - 20 November 2026

The [adopted nested-attribute candidate](../docs/nested-attributes/README.md) implements separate descendant
reads and detached immutable owner-element paths with unchanged root/terminal
indexes. Source1,200cases(404implementation/796public)pass:1,123prior outcomes
unchanged, exactly NS-049/NS-075former refusals deliberately admitted,75new cases.
Original owner/path/index/name checks precede fact publication; aggregate64uses
include root/optional/repeated branches, with16perowner and existing nested limits.
Three additive members/no new public type; nested simple content and scalar-leaf
attributes remain excluded. Package/API/retained proof is separate from source
counts. REQ-009 remains In Progress; no Core pin or publication/controller change.


Nested attribute compatibility qualification complete:796minimum-Core and
795current-reference cases plus one version identity control pass; retained124/
23/33callers pass with onlySchemaDLLchanged.18fresh signed dependencies/source/
payload identities verify. API52types/389prior rows plus exactly3additions/392rows;
eleven actual packaged README blocks,54release/sixworkload controls and workload
consumer build pass. Exact local package0.6.0-alpha.0.14 retainsbase3e067cdmetadata;
actual source/evidence hashes are in docs/nested-attributes. Original sealed
receipts unchanged; no commit/push, publication or Corepin change.


## Nested decimal simple-content proposal - 20 November 2026

PR27 merged at32f8214; fresh main CI44726412611 passed1,200source cases,
54release/sixworkload controls and documentation hygiene. The [next proposal](../docs/nested-simple-content/PLAN.md)
and proposedADR015 define complex decimal simple-content terminals in existing
ReadScalar order, original complex/atomic provenance and depth4three-segment
attribute-owner paths, with unchanged root reads/budgets and zero public API delta.
Planning only: no production change, semantic adoption or new passed feature case.
Potential NS-062/NA-046compile admissions need explicit before-code baselines and
instance outcomes. REQ-009/generalAPI/C45 remain In Progress; publishedbeta.1 and
Core pins/controller unchanged.


## Nested decimal simple-content implementation - 20 November2026

The [adopted nested decimal candidate](../docs/nested-simple-content/README.md) implements direct decimal/named-decimal
complex scalar-bearing terminals and existing owner-aware attributes.1,255source
cases(415implementation/840public)pass;1,198prior unchanged, exact NS-062/NA-046
compile admissions now have Invalid supplied instances,55new controls. Root reads
and existing valid indexes remain separate. Complex/atomic provenance, normalized
node text versus lexical export and depth4three-segment owners are explicit;
original budgets and zero public API delta remain. Signed Core feasibility and
adoption precede implementation; compatibility/retained/API evidence is separate.
No Core pin/controller/publication change; REQ-009/generalAPI/C45 stay In Progress.


Nested decimal simple-content compatibility is qualified:840minimum-Core package
cases and839current-reference cases plus one identity control, retained124/23/33
callers with onlySchemaDLLchanged,18signed dependencies/source/payload identities,
zero public API delta(52types/392rows),12actual packaged README blocks and54release/
sixworkload controls pass. Workload consumer builds cleanly. Local unsigned
0.6.0-alpha.0.15 retainsbase32f8214metadata; source hashes identify actual code.
No commit/push, registry/controller/tag or Corepin change.

## Upstream conformance pilot â€” 20 November 2026

20 November 2026: the unchanged PR28 engine was measured against a frozen,
clause-mapped upstream XSD 1.1 pilot (21 cases / 15 groups / 42 original files).
All 21 are Unsupported: 16 during compilation and five during assessment;
zero Valid/Invalid comparisons means no positive conformance claim. Source
regression remains 1,255 passing cases (415 implementation / 840 public), with
10 separate harness integrity controls. No engine/API/Core pin or release change.
Next: adopt a scoped schema-location hint policy under an explicitly supplied
schema, keeping xsi:type separate, then assess anonymous decimal/string restrictions.
[Pilot and gap evidence](../docs/conformance-pilot/README.md). REQ-009 remains In Progress.

## Explicit-schema location hints â€” 20 November 2026

The opt-in NativeSchemaSession preserves exact xsi location-hint attributes
without fetching them or changing the explicitly supplied schema. Legacy decimal
refusals and xsi:type/nil refusal remain unchanged. Original parsed hints are
exported but do not enter typed application-attribute indexes; built-in hint PSVI
is outside this bounded policy. All 1,255 previous source outcomes are unchanged;
47 new public cases give 1,302 passing tests (415 implementation / 887 public).
The unchanged upstream pilot advances to one validity match / zero mismatches /
20 Unsupported / zero errors; four invalid xsi:type cases remain Unsupported.
One case is not whole-suite conformance. No API/Core pin or publication change.
[Adoption and qualification](../docs/schema-location-hints/README.md). REQ-009 remains In Progress.

## Pilot and hint delivery review â€” 20 November 2026

Fixed baseline harness refusal of untracked production files; 15 controls pass.
Candidate rerun remains 1 validity match / 20 Unsupported / zero mismatches/errors.
Production/runtime bytes and original sealed packets are unchanged. PR title/body
are prepared; no delivery performed pending explicit commit/push request under
AGENTS Git Rules. [Review](../docs/schema-location-hints/delivery-review/README.md).

## Anonymous restriction adoption ? 20 November 2026

PR29 merged at1438f719863d0c13f976f1b0eb683e146a3511e5 with the exact reviewed tree.
Main CI44752564556 passes1,302source cases(415implementation/887public), release
refusal controls, six workload controls and documentation hygiene. The next
anonymous local decimal/string restriction adoption is recorded before production
edits. Anonymous identity/provenance transport requires feasibility qualification;
no implementation or new upstream matches yet. NS-051 and six original upstream
eligibility targets are pinned, preserving integer and other profile exclusions.
[Adoption and qualification plan](../docs/anonymous-simple-restrictions/README.md). REQ-009 remains In Progress.

## Anonymous restriction feasibility â€” 20 November 2026

Before-code public Core feasibility passes90controls per separately restored
signed1.81.2/1.81.17lane(13newanonymous/77inherited), with18package signatures
and source/archive/cache/runtime identities verified. Original anonymous simple
type handles survive node atomization/direct reads, repeated/distinct identity,
foreign refusal and expiry. Six separate actual Schema baseline controls pass;
anonymous types still refuse. No production/API/pin/package or upstream outcome
change. Native implementation and source/package/retained qualification remain.
[Before-code evidence](../docs/anonymous-simple-restrictions/FEASIBILITY.md). REQ-009 remains In Progress.

## Anonymous restriction implementation â€” 20 November 2026

Anonymous local decimal/string restrictions are locally implemented under the
original adoption: shared facets, original unnamed identities and combined16local
definition budget. Source1,373passes(421implementation/952public),1,301prior
unaffected/NS-051adopted admission/71new. Package-only952minimum/952current and
retained124/23/33pass with exact signature/payload checks. Frozenpilot now7matches,
14Unsupported,0mismatches/errors; six targeted cases advance unchanged. Public
API52types/392rows unchanged. Owned scalar reads are qualified; native general
node queries remain refused and legacy null-QName data(.) is unqualified.
No Corepin, published beta.1, tag/controller or generalC45/full-XSD acceptance change.
[Implementation and qualification](../docs/anonymous-simple-restrictions/implementation/README.md). REQ-009 remains In Progress.

## Anonymous restriction delivery review â€” 20 November 2026

No blocking self-review findings; six original packets/corpus and candidate
source/runtime hashes verified. No code changes during review; 1,373source
qualification remains applicable. PR title/body prepared with route and evidence
limits explicit. No staging/commit/push/PR pending explicit owner request under
AGENTS Git Rules. [Review and proposed PR](../docs/anonymous-simple-restrictions/delivery-review/README.md).

## Specification priorities after PR30 ? 20 November 2026

PR30 is merged at5bfbb1e798cdf18bac6ac7bb15705b1a0e50bc65 with the exact reviewed
a637a5d tree. The remaining frozen14Unsupported cases comprise10schema compile
refusals and4instance refusals; the pilot stays7validitymatches/0mismatches/errors.
Next recommendation is bounded direct integer restrictions, followed by separately
contracted typed-node integration and other ranked gaps. The integer contract is
proposed only: no adoption, engine change or new outcomes. GeneralCoreC45/query
acceptance remains separate; published beta.1 and all Core pins remain unchanged.
[Ranked gaps and next contract](../docs/specification-next/README.md). REQ-009 remains In Progress.

## Integer restriction implementation â€” 20 November 2026

Bounded direct named/anonymous xs:integer restrictions are locally qualified:
exact BigInteger bounds/totalDigits/fixedfractionDigits0, including named root
and descendant attribute uses. Source1,482passes(427implementation/1,055public),
1,371prior unaffected/twoadopted admissions/109new. M2B-54legacyrow stays unchanged;
its separate opt-in payload becomes Invalid. Package-only1,055minimum/1,055current
and retained124/23/33pass; all18Core signatures/payloads and API52types/392rows
verify. Frozenpilot9matches/12Unsupported/0mismatches/errors, exactlytwointeger
validity advances with unchanged fixtures. No Corepin, publicAPI, query-profile,
publishedbeta.1/tag/controller or generalC45/fullXSDacceptance change.
[Adoption and qualification](../docs/integer-restrictions/README.md). REQ-009 remains In Progress.

## Integer restriction delivery review â€” 20 November 2026

No blocking self-review findings. Nine packets, original corpus, candidate hashes
and protected prior payloads verify; no source/runtime change during review.
1,482source qualification remains applicable. Exact PR title/body is prepared
with two opt-in admissions, unchanged legacy M2B-54 and selected9/12pilot limits
explicit. No staging/commit/push/PR pending explicit request under AGENTS Git Rules.
[Review and proposed PR](../docs/integer-restrictions/delivery-review/README.md).

## Original-node data contract proposal ? 20 November 2026

PR31 is merged at43f14dbf56c36e5185e705af901678c42c8d1aff with the exact reviewed
21939a1tree. Main CI44774979540 passes1,482source(427implementation/1,055public),
release controls, sixworkload and documentation hygiene. The next proposed API
is a separate owned original-node data session, not arbitrary XPath. It binds
released Core's exact original-node-data profile before native assessment,
resolves original element/attribute targets, and returns detached scalars. Old
scalar guards/episodes remain unchanged; feasibility/adoption/API review pending.
Frozenpilot9matches/12Unsupported unchanged. No production/API/Corepin or
published beta.1/tag/controller change, and no new generalC45/PSVI acceptance.
[Contract, proposed API and qualification](../docs/typed-node-contract/README.md). REQ-009 remains In Progress.

## Actual native node-data feasibility â€” 20 November 2026

Actual native original-node data feasibility passes73controls per signed
Core1.81.2/1.81.17lane and eight before-code controls. The isolated two-file
candidate preserves all1,482existing named test outcomes on minimum Core and
API52types/392rows;18Core signatures/payload identities verify. Native nodes need
the guarded original-fact interface in addition to explicit provider mode/context.
Core FOTY0012 is InvalidOperationException; proposed facade mapping/adoption/API
review remain pending. Production source/guards/API/Corepins and frozen9/12pilot
are unchanged; this is native transport feasibility, not new XSD conformance.
[Native evidence and remaining decisions](../docs/typed-node-contract/FEASIBILITY.md). REQ-009 remains In Progress.


## Original-node scalar data (0.6 development candidate)

`NativeSchemaNodeDataSession` is a separate owned session for fixed original-node
atomization. Create it with existing explicit `NativeSchemaSessionOptions`, then
Assess with `NativeSchemaAssessmentContext`. A valid assessment returns an owned
`NativeSchemaNodeDataDocument`. `ReadElement(ImmutableArray<int>)` selects original
element-child indexes (empty selects root, maximum three segments).
`ReadAttribute(ownerElementPath, namespaceUri, localName)` selects a present original
attribute by expanded name. Both return one detached `NativeScalarValue`.
`ExportXml` returns bounded parsed lexical XML. Dispose documents and session.

The existing bounded schema grammar and native scalar families apply. Element-only
containers refuse reads with NotSupportedException carrying FOTY0012. Default paths,
invalid names and missing targets throw documented argument exceptions; query/cache
capacity and unassessed hint attributes are Unsupported read operations, not Invalid
instance assessments. Operations are sequential; overlap is refused and disposal
waits for admitted synchronous work. No expression, raw node, provider authority,
callback, general XPath, list/nil support or transferable PSVI is exposed.

This additive API is implemented locally for review. ADR-016 owner API acceptance,
general Core C45 and full XSD 1.1 conformance remain pending. Published 0.5.0-beta.1
and the existing decimal/scalar facades are unchanged. See [implementation adoption](../docs/native-node-data/ADOPTION.md).


## Owned node-data qualification ? 20 November 2026

Local candidate on base `43f14dbf56c36e5185e705af901678c42c8d1aff` passes
1,615 source cases (503 implementation / 1,112 public), preserving all 1,482 prior
named outcomes. Package-only minimum Core 1.81.2 passes 1,112; Core 1.81.17 passes
1,111 shared cases plus its explicit current-version check. The deliberately
minimum-version-only surface test is excluded only from that current lane.
Retained 124/23/33 unchanged callers pass with only Schema.dll replaced. Counts
overlap. All 392 prior public surface rows are preserved; two sealed owned types
add nine rows (54 types / 401 rows total). Frozen pilot remains 9 matches / 12
Unsupported / zero mismatch or harness error. No new XSD expectations or grammar.

The local unsigned package is `0.6.0-alpha.0.19`; published beta.1, Core source/pins,
release controllers and tags are unchanged. The earlier sealed proposal and
feasibility packets are unchanged. Owner API acceptance/ADR-016 and delivery
remain pending. No commit or push has been performed for this candidate.


## Owned node-data contract review ? 20 November 2026

The local code/API self-review found no blocking implementation issue. The current
review addendum supersedes the sealed original ADR's historical pending-implementation
wording; ADR-016 owner acceptance and explicit commit/push/PR authorization are
still pending. Qualification and sealed packets are unchanged. [Review and prepared delivery](../docs/native-node-data-review/README.md).


## Bounded ADR-016/API accepted ? 20 November 2026

The owner accepted the reviewed two-type/seven-method owned original-node data
contract and authorized commit, push and PR delivery. This dated acceptance
supersedes historical pending-owner-acceptance wording in the sealed ADR/proposal,
feasibility, implementation and review packets; those originals remain unchanged.
All qualified source/binary identities remain unchanged. General C45/ADR006,
full-XSD/general XPath and release/publication decisions remain separate.
[Owner acceptance](<../docs/native-node-data-acceptance/README.md>).


## Bounded string assertions (0.6 development)

The opt-in scalar and owned node-data sessions admit string equality assertions
on declared immediate children of flat complex content. Primitive and existing
named/anonymous string restrictions use exact parsed string values. Quoted XPath
literals support doubled quote escaping. `eq`/`ne` require at most one value per
operand; multiple values make assessment Invalid. `=`/`!=` test whether any pair
matches the comparison; an empty operand gives false. Equality uses codepoint
semantics, without trimming, case folding or Unicode normalization.

Existing exists/empty/count checks now accept string children, including present
empty strings. They compose with existing decimal comparisons and and/or under
the original namespace and capacity rules. Attribute expressions, nested
assertions, string ordering, Boolean/integer operands, general XPath and
configurable collation remain outside this slice. The decimal-only facade keeps
its previous grammar. False assertions publish no document or native facts.

See [bounded string assertion evidence](../docs/string-assertions/README.md) for adoption, seven explicit authored admissions and qualification.
The frozen W3C fixtures/expectations are unchanged. No public API, Core source/pin,
release-controller, tag or published-package change is included.


### String assertion qualification ? 20 November 2026

The local string-assertion candidate passes 1,886 source cases (520 implementation /
1,366 public), including 271 added controls and seven explicitly recorded authored
admissions. Both package-only Core lanes pass 1,366; retained 124/23/33 callers
pass, with no public API delta (54 types / 401 rows). Nine pure-string controls
agree with published minimum Core. The unchanged frozen pilot is now 10 matches /
11 Unsupported / zero mismatch or harness errors. Counts overlap. Core pins and
published beta.1 stay unchanged; alpha.0.20 is local unsigned qualification only.
No commit/push has been performed. See [string assertion evidence](../docs/string-assertions/README.md).


### String assertion delivery review ? 20 November 2026

Local code/contract review found no blocking implementation issue. The six sealed
packets, qualified source/binary identities, exact seven authored admissions and
unchanged frozen corpus verify. Other 180 rows in the three amended fixture files
are unchanged. PR title/body are prepared; explicit commit/push/PR authorization
is pending. No implementation or qualification result changed in this review.
[Review and prepared delivery](../docs/string-assertions-review/README.md).


### String assertion delivery authorized ? 20 November 2026

The owner approved commit, push and open PR for the reviewed bounded slice.
The qualified implementation and sealed evidence are unchanged. Earlier pending
statements are historical; merge and publication remain separate.
[Delivery authorization](../docs/string-assertions-delivery/README.md).


### PR33 lifecycle-test correction ? 20 November 2026

The initial hosted run failed two pre-existing lifecycle entry waits under
concurrent blocking-worker load. Dedicated test-only workers now run the same
barrier protocol across eight lifecycle classes; assertions/timeouts are unchanged.
All25focused lifecycle and1,886full source cases pass with unchanged named outcomes.
Product source/API and prior package/pilot/signature evidence are unchanged.
[Original failure and correction](<../docs/string-assertions-ci/README.md>).


## Next bounded xsi:type contract ? 20 November 2026

PR33 is merged at b1759d22761587b2abe507d12aacf3f5b6b33535; main CI44819529110
passed 1,886 source cases and supporting controls. The next slice is a proposed
instance-type contract, not an implementation or new admission. It covers exact
type identity and current same-family direct restrictions, with explicit QName
resolution, component derivation and separate original declaration/declared type /
effective governing type. Cross-family and new complex projections are deferred.

Static review records all 51 built-in names to distinguish absent names from known
unsupported types, both pinned Core contracts, four original negative pilot cases,
33 well-formed proposed payloads and 27 scenario gates. These are planned controls,
not executed product tests or new pilot matches. Current frozen results stay
10 matches / 11 Unsupported/zero mismatches or harness errors. Next gate is actual
native feasibility on both Core pins, then separate adoption before source edits.
[Contract and qualification plan](<../docs/xsi-type-contract/README.md>).


## Actual native xsi:type feasibility ? 21 November 2026

An isolated copied-source candidate passes 169 controls on each pinned Core version
(96 type-selection controls plus 73 retained original-node controls). It preserves
original declaration D/declared T and supplies effective governing G to guarded
facts, annotations and atomic evidence; selected facets are enforced and failed
requests publish no facts. Fixed node-data operations still refuse ReadTypedValue;
separate native typed-identity sessions prove that route without rebinding origins.

The unmodified source comparison has 1,882 passes and four expected xsi:type=true
Unsupported-to-Invalid differences. With exactly four scratch-only expectation
changes, all 1,886 stable source cases pass. Production tests/fixtures are unchanged.
All 18 Core signatures/source/cache/runtime identities verify; public API remains
54 types / 401 rows. These lanes overlap and are not a new product test count.

Production src/tests/tools/configuration and the sealed original proposal remain
unchanged. No new pilot/package/publication/commit/push. Original pilot remains
10 matches / 11 Unsupported / zero mismatches or harness errors. Next: record
production semantic adoption, implement the measured mapping, then full consumer,
retained-binary and frozen-pilot qualification. ADR017 review remains separate.
[Native feasibility and preserved iterations](<../docs/xsi-type-contract/FEASIBILITY.md>).


## Bounded xsi:type production candidate - 21 November 2026

The two mixed owned facades now admit same-component requests and existing direct
same-family restrictions using instance-scoped QNames and an immutable compiled
base graph. Original D/T remain distinct from effective G; selected facets,
annotations and original atomic provenance agree. Failed requests publish no facts.
Legacy decimal-only refusal and the54-type/401-row public API remain unchanged.

Qualification:2,024source passes(550implementation/1,474public),1,474package-only
passes per Core1.81.2/1.81.17,30overlapping current-package native controls and
retained124/23/33passes. Four authored absent-type expectations are explicitly
reconciled. The unchanged frozen pilot now measures14matches/7Unsupported/zero
mismatches or harness errors; positive selected restrictions are tested separately.
Signed dependencies and published beta.1 baseline verify. These lanes overlap.

Production adoption is recorded; original proposal/feasibility dossiers remain
historical. ADR017 owner review and Git delivery remain pending. Published beta.1,
Core pins and release controller are unchanged. No commit/push/publication.
[Implementation qualification](<../docs/xsi-type-contract/implementation/README.md>).


## PR34 merged and next specification gaps - 21 November 2026

PR34 is merged as ee32ac81c7a704c95647b121d1cde23cfa32dcbd; its tree equals the
reviewed9d48071 tree. Main CI44871576728 passes2,024source tests(550/1,474),
release controls, docs and workload integrity. Existing bounded xsi:type scope,
API and publication boundaries remain unchanged. No new package/pilot measurement.

The seven frozen Unsupported cases span four schemas. The next proposed slice
is schema namespace/form declarations: review relative namespace-name support
and admit legal attributeFormDefault without requiring application attributes.
One such gate currently masks the assert006 family's independent integer content,
complex restriction and inherited assertion gaps. Decimal complex simple-content
restriction follows; context-item/nested assertions remain separate. Analyse
original inputs and record exact adoption before implementation; no forecast pass
count or full-conformance percentage. This step changes documentation only.
[Merge receipt, ranked gaps and next contract](<../docs/post-xsi-type/README.md>).


## Namespace/form development candidate - 21 November 2026

The mixed owned facades now accept bounded relative target namespace references
as exact strings, with no URI resolution/normalization/acquisition. Legal schema
attributeFormDefault no longer requires application attribute uses. Explicit
assertion-default URI literals and legacy decimal-only limits/diagnostics remain
unchanged. Actual adoption follows31native controls per signed Core pin.

Final qualification:2,143source passes(581implementation/1,562public),1,562public
package-only passes per Core1.81.2/1.81.17,31overlapping current-package native
controls and retained124/23/33. Two authored expectation admissions are recorded;
the prior2,024stable source IDs remain. API54types/401rows has zero delta, and
18Core signatures/source/runtime identities plus signed beta.1 verify. Frozen
pilot16matches/5Unsupported/zero mismatch/harness errors; assert006 remains
Unsupported at its next assertion gate. All lanes overlap; no full-XSD percentage.

One production source file changes. Local unsigned alpha.0.25 is qualification
only; no commit/push, Core pin, tag/controller or publication change. Next after
review/delivery: bounded decimal complex simple-content restriction. Original
post-xsi-type proposal remains historical; corrected schema representation section
is Structures3.17.2. [Contract, adoption and receipts](<../docs/namespace-form/README.md>).


## PR35 merged; decimal complex restriction contract - 21 November 2026

PR35 merged as7ce8ada7ca78a77a13e07151b199639fa757317a, exactly preserving the
reviewed313fc1c tree. Main CI44884962349 passes2,143source tests(581/1,562),
release/docs/workload checks. Existing frozen qualification remains16matches/
5Unsupported/zero errors; no new package, controller/pin or publication change.

The next bounded contract proposes one direct attribute-free/assertion-free decimal
complex simple-content restriction, using the six existing facets. It preserves
separate G->complex B and anonymous C1->content C0 identities, including a distinct
C1 when no facets are supplied. Static inherited facet validity precedes runtime
checks; equal exclusive endpoints may define a valid empty type, whereas mixed
endpoint equality is invalid. Proposed new admitted facet/reference errors are
schema-Invalid; excluded grammar/dependencies/capacity stay Unsupported. Legacy
routes and deferred complex xsi:type substitution policy remain unchanged.

53concrete payloads,25separate gates and16facet relations are proposed artifacts,
not executed tests or conformance passes. Exact normative review pins and source/
upstream hashes are recorded. No semantic adoption or production/source/test/tool
change. Next: experimental scope + actual native copied-source feasibility on both
signed Core pins, then production adoption only after the gate passes. General
inheritance, integer assertions, full-XSD/PSVI/C45 remain separate.
[Merge evidence and contract](<../docs/complex-simple-restriction/README.md>).


## Complex restriction native feasibility - 21 November 2026

An isolated copied-source candidate passes 176 controls per signed Core pin,
including all 53 proposed payloads through both facades, 48 normative facet-bound
conditions and exact native D/T/G/B/C0/C1 ownership/provenance gates. Static facet
validity, valid empty types, anonymous/sibling contexts, no-target namespaces,
limits, query rollback and fresh assessment origins are demonstrated. Data-profile
ReadTypedValue refusal and independent typed-identity evidence stay separate.

Original source comparison: 581 implementation + 1,561 public pass, with exactly
one existing refusal-reason difference. SC-058 still refuses its restriction
attribute, now as Attributes rather than DeclarationShape. With that one explicit
scratch-only overlay, all 2,143 stable cases pass. Production fixtures/source are
unchanged. API stays 54 types / 401 rows; all 18 signed Core source/runtime/archive
identities verify. These scopes overlap and are not new product coverage totals.

Production adoption and implementation remain pending. Original proposal and
sealed prior dossiers remain historical. No new package/retained-binary/pilot
execution, Core change, commit/push or publication. Current production pilot stays
16 matches / 5 Unsupported / zero errors. Next: separate production adoption,
implement the measured mapping with explicit admission review, then full product
consumer/binary/pilot qualification. [Feasibility and receipts](<../docs/complex-simple-restriction/FEASIBILITY.md>).


## Decimal complex restriction production candidate - 21 November 2026

Production adoption followed176actual-native controls per signed Core pin. The
mixed owned facades now admit one direct decimal complex simple-content restriction
with attribute/assertion-free base/derived types and six existing numeric facets.
Static inherited-facet validity, G->B versus anonymous C1->C0 identities and original
D/T/G/actual-C1 provenance are enforced. No public API/Core profile expansion; legacy
and deferred complex xsi:type policies remain intact. SC-058 has one explicit
refusal-reason reconciliation, preserving schema/instance/ID and Unsupported.

Qualification:2,319source passes(651implementation/1,668public),1,668public
package-only passes per Core1.81.2/1.81.17,70overlapping current-package native
controls, retained124/23/33, API54types/401rows zero delta,18verified signed Core
archives/source/runtime payloads and signed beta.1 baseline. All2,143oldcase IDs
remain;176new source cases are70internal+106public. The unchanged frozen corpus
measures17matches/4Unsupported/zero mismatch/harness errors; onlyctD017.v becomes
a new match. Remaining assertion-family cases retain independent unsupported requirements.

Six production source files change. Local unsigned alpha.0.26 is qualification
only; published beta.1, Core pins and release controllers are unchanged. No commit/
push/tag/publication requested. Original proposal and feasibility seals remain
historical. Next: review/deliver, then assess integer complex content separately
from context-item/inherited assertions. [Implementation and exact receipts](<../docs/complex-simple-restriction/IMPLEMENTATION.md>).


## PR36 merged; proposed integer simple content - 21 November 2026

PR36 merged as ab7e20afacd83edf93e71be2123fb40235c4f646, preserving reviewed
7cfe414 tree. Main CI44896328993 passes 2,319 source cases (651/1,668), release,
docs and workload controls. Frozen qualification remains 17 matches/4 Unsupported/
zero errors. The next proposal covers exact integer complex extension plus one
direct restriction, with attribute/assertion-free types and fixed fractionDigits=0.
Actual G->B and anonymous C1->C0 identities, inherited static facet validity,
valid-empty integer ranges and raw digit capacities remain distinct requirements.
SC-053 remains excluded; any refusal reason change needs measured reconciliation.
Assert006 still needs inherited/contextual assertions, so no new matches forecast.
No implementation/adoption/new engine execution, Core/API/controller or publication
change. Next: experiment-only adoption and actual signed-Core native feasibility.
[Contract and review evidence](<../docs/integer-simple-content/README.md>).


## Actual native integer simple-content feasibility - 21 November 2026

An isolated three-file copied-source candidate passes 203 controls per signed Core
pin:120public-facade payloads,48normative bound comparisons and35native identity/
resource controls. Exact50digit integer atomics, G->B/C1->C0, anonymous/sibling/
namespace contexts, no-facet C1, fixed fractionDigits0 and valid-empty ranges pass.
Data-profile ReadTypedValue refusal and separate typed-identity evidence remain.
All18Core signatures/source/cache/runtime identities verify; API54types/401rows
has zero delta. Unmodified source comparison651implementation+1665public pass,
with3expected failures across SC-053(reason) and CR-042(schema admitted, original
fractional instance Invalid through both facades). With two scratch-only fixture
expectation reconciliations, all2319stable source identities pass. Original source/
fixtures unchanged; lanes overlap. No new package/retained-binary/pilot execution.
Production adoption remains pending; frozen pilot stays17matches/4Unsupported/zero
errors. Next: separate production adoption, measured implementation/reconciliations
and full consumer/binary/pilot qualification. No commit/push/publication.
[Native feasibility and preserved evidence](<../docs/integer-simple-content/FEASIBILITY.md>).


## Integer simple-content production candidate - 21 November 2026

Production adoption followed203actual-native controls per signed Core pin. Three
source files now admit attribute/assertion-free integer complex extension and one
direct restriction. BigInteger values, static inherited facets/fixedfractionDigits0,
G->B versus anonymousC1->C0, original authority and existing quotas are retained.
SC-053 staysUnsupported/Attributes;CR-042 schemaValid/original4.5instanceInvalid;
explicit authored receipts preserve schema/instance/IDs and all2319stablecases.
Qualification:2522source(734implementation/1788public),1788package-only perCore,
83overlapping current-package native controls, retained124/23/33,API54types/401rows
zero delta,18signedCore identities and signedbeta.1baseline. README example passes.
Frozenpilot17matches/4Unsupported/zeroerrors with no classificationchanges;
42originalcorpusfiles unchanged. Localunsignedalpha.0.27 only;noCore/API/controller
or publishedbeta.1change. No commit/push/tag/publication requested. Originalproposal/
feasibility seals remain historical. Next: review/deliver, then contextual/inherited
assertion contract with separate exact adoption;no fullXSD/PSVI/C45/SLAacceptance.
[Implementation and exact qualification receipts](<../docs/integer-simple-content/IMPLEMENTATION.md>).


## PR37 merged; contextual/inherited assertion proposal - 21 November 2026

PR37 merged as2e8d6102e10e9ccbddee87249eaefa2fdfaa4468; reviewed16694d1tree
preserved and mainCI44910612674 passes2522source(734/1788),release/docs/workload
checks. Next proposed slice:attribute-free integer simple-content assertions with
inherited base/local conjunction, dot versus typed$value, bounded sequence/range/
mod and existing original type/authority semantics. XSD's partial context normally
atomizes dot as untypedAtomic, not integer; numeric comparison/arithmetic conversions
and value-comparison type errors need separate controls.71planned payloads/25gates
are not executed tests/admissions. No new pilot/package/source/API/Core/controller
change;current frozen17matches/4Unsupported/zeroerrors. Separate namespace-uri/
nested-empty-content case remains deferred. Next:experiment-only adoption then
actual signed-Core native feasibility. No commit/push/publication requested.
[Proposed assertion contract and review evidence](<../docs/contextual-assertions/README.md>).


## Actual native contextual assertion feasibility - 21 November 2026

An isolated five-overlay candidate passes248native controls per signedCore pin:
142proposal/facade+48facet+58context/ownership/grammar controls. Partial dot
untypedAtomic versus exact typed$value, inherited/static contexts, original final
G/C1provenance, invalid/no-publication, capacities and retained ownership guards
are verified. API54types/401rows zero delta;18Core signatures/source/cache/runtime
identities verify. True source comparison734implementation+1784public pass/4fail
across exactlyIC-046/IC-050. Their unchanged `. gt 0` instances fail value-comparison
type errors after schema admission. With2scratch-only expectation reconciliations,
all2522stable source identities pass. Initial nested-gate failures, probe build
errors and stale historical fixture wiring are preserved separately;SC-053 has
no product delta. Production source/fixtures remain unchanged;no new package,
retained-binary or frozen-pilot execution. Frozen17matches/4Unsupported/zeroerrors.
Next:separate production adoption, measured implementation/reconciliations and full
consumer/binary/pilot qualification. No commit/push/tag/publication requested.
[Native feasibility and preserved evidence](<../docs/contextual-assertions/FEASIBILITY.md>).


## Contextual/inherited integer assertion production candidate - 21 November 2026

Production adoption followed248native controls per signedCore pin. Five source
files now admit bounded integer simple-content assertions with inherited base/local
conjunction, distinct dot untypedAtomic/typed$value, original static bindings and
finalG/C1provenance. No public API/Core/profile change. IC-046/IC-050 schemasValid,
original `. gt 0` instancesInvalid;explicit receipts preserve schema/instance/IDs.
All2522priorstablecases retained. Qualification:2770source(840/1930),1930package-only
perCore,106overlapping current-package native controls,retained124/23/33,API54types/
401rows zero delta,18signedCore identities and signedbeta.1baseline. README example
passes bothfacades and separate inherited/local negatives. Frozen21casepilot now
20matches/1Unsupported/zeroerrors:three originalassert006cases newlymatch;42corpus
files/expectations unchanged. namespace-uri structural/empty-content case remains
Unsupported. Localunsignedalpha.0.28only;publishedbeta.1/pins/controllers unchanged.
Originalproposal/feasibilityseals preserved. Next:review/deliver,then separate
structural-context/namespace-uri contract. No commit/push/tag/publication or
fullXSD/PSVI/C45/SLAacceptance requested.
[Implementation and exact qualification receipts](<../docs/contextual-assertions/IMPLEMENTATION.md>).


## PR38 merged; structural assertion contract - 21 November 2026

PR38 merged as `2effee5bf9daa317599c9285ba2de5e333bc786f`; reviewed tree preserved. Main CI44944736601
passes2,770source(840/1,930) plus release/docs/workload checks. Frozen pilot remains
20matches/1Unsupported/zeroerrors; all42original files remain unchanged.
Next proposed slice: bounded namespace-uri structural assertions and genuine empty
complex content. Empty typed sequence differs from absent element-only typed value;
actual original-node fidelity on both signed Core pins is a mandatory feasibility
gate. Current provider/session assumes single atomics; public Core XML documentation
also needs reconciliation. 27proposed XML payloads/18native gates are unexecuted plans.
No semantic adoption, source/API/Core/package/controller or published-beta change.
Next: isolated native feasibility, retaining Unsupported if empty typing cannot be
represented faithfully. No commit/push/publication requested for this proposal.
[Contract and review evidence](<../docs/structural-assertions/README.md>).


## Empty typed-value native gate - 21 November 2026

The first structural-assertion feasibility gate passes 29 actual-native controls
per signed Core pin (1.81.2/1.81.17); unchanged baseline passes four per pin.
Five scratch-only overlays faithfully issue present non-list empty typed sequences.
Original-node data atomizes them to empty; typed identity and scalar APIs refuse
without fabricating atomics. Element-only FOTY0012, original ownership, invalid/no
publication, export/reopen, cancellation and lifetime controls pass. All 18 Core
signatures/archive/cache/runtime identities verify; initial harness failures remain
preserved. No Core change is needed for this measured path; its public XML example
still needs separate correction. Namespace assertions, quotas, full stable-case
comparison and production adoption remain pending. Product source/API/pins/packages,
frozen pilot (20 matches/1 Unsupported/zero errors) and published beta.1 unchanged.
Next: full isolated structural namespace-assertion candidate and qualification.
No commit/push/publication requested for this step.
[Scoped native results and preserved receipts](<../docs/structural-assertions/EMPTY-VALUE-FEASIBILITY.md>).


## Structural namespace assertion feasibility - 22 November 2026

The isolated six-overlay candidate passes 114 native controls per signed Core pin
(1.81.2/1.81.17), including all 27 proposal payloads through both facades, retained
empty-value controls, static/context/authority guards and exact expression/node limits.
All 2,770 unchanged source identities pass (840 implementation/1,930 public), without
expectation changes. API remains 54 types/401 rows; all 18 signed Core identities verify.
The original remaining assert_027_2 passes a direct native probe, distinct from a
frozen-pilot run. Initial named-root empty-whitespace failure and its scratch-only
plan-copy correction are retained separately; earlier evidence remains sealed.
Production source/API/pins/packages/controllers unchanged; frozen pilot stays
20 matches/1 Unsupported/zero errors. Next: separate production adoption and measured
implementation/package/retained/pilot qualification. No commit/push/publication.
[Native feasibility and exact preserved receipts](<../docs/structural-assertions/FEASIBILITY.md>).


## Structural namespace assertion production candidate - 22 November 2026

Exact production adoption follows the retained native feasibility. Six source files
now implement opt-in bounded namespace-uri assertions and faithful empty complex typed
values, preserving element-only FOTY0012, original authority, scalar refusal and limits.
The established decimal-only facade retains its profile, with two new refusal controls.
All2,770priorstablecases preserved without expectation changes; source2,886(900/1,986),
package-only1,986per signedCore pin,60current-package native controls,retained124/23/33
pass. API54types/401rows zero delta;18Core identities and signedbeta.1baseline verify.
Frozen21casepilot now21matches/0Unsupported/zeroerrors; only originalassert_027_2
newlymatches. All42corpus files/expectations unchanged. This is not fullXSDcoverage.
Packaged README/example and source/package/runner payloads agree. Initial legacy
profile refusal failure and qualification-project error remain separately retained.
Localunsignedalpha.0.29only; publishedbeta.1,Corepins,controllers unchanged. Next:
review/deliver on explicitGit request,then mainCIverification and broader gap ranking.
No commit/push/tag/publication or fullXSD/PSVI/C45/SLAacceptance requested.
[Implementation and qualification receipts](<../docs/structural-assertions/IMPLEMENTATION.md>).


## Expanded public coverage assessment - 22 November 2026

PR39 merged/mainCI45002890073verified at677b5628be9b22c993dddb6ff8dce1b268a282db.
A separate statically selected assessment measures129original instances/108groups,
18feature buckets across12matrix areas, on both signedCore1.81.2/1.81.17. Each pin
reports0matches/129Unsupported/zeroerrors, with identical classifications; refusal
is not positive validation coverage. Frozenpilot remains21matches/zeroUnsupported/
zeroerrors;all42files and the historical matrix remain unchanged. This is not a
fullsuite run or coverage percentage. Original metadata, selection, product/runtime
hashes, W3C notices, raw receipts and co-feature dependencies are retained separately.
Recommendation: boundedXSDstring-pattern facet contract/publicCorefeasibility first,
then simple-typed roots, derivedintegerfamilies and choice/all. SKU independently needs
both pattern and simple root; particle examples also contain implicitanyType. No
single-feature admission forecast or new semantic adoption. Product/API/Corepins/
packages/controllers unchanged. No commit/push/publication requested for assessment.
[Expanded sample, rankings and exact evidence](<../docs/expanded-conformance/README.md>).


## String-pattern contract and public Core review - 22 November 2026

A new bounded pattern-facet proposal follows the preserved expanded assessment.
Exact XSD/F&O sources confirm whole-literal XSD matching, literal caret/dollar and
same-restriction pattern OR.20safe public-Core sentinels per signed1.81.2/1.81.17
agree after experimental wrapping;7rawdifferences are specified XPath semantics,
not Core defects. The caller-bounded execution gate is not met: pinned sources use
ambient regex timeout and probes observe infinity. No adversarial patterns, private
calls, machine settings or product source changes. Proposed route: Schema-owned
Unicode-scalar bounded automaton, existing String transport, deterministic work and
cancellation budgets.58XML payloads/12nativegates are plans, not Schema test passes.
Unicode property/name/digit classes, class subtraction, new chains and simple roots
remain outside the first proposed subset. SKU remains excluded; no admission forecast.
Next: isolated automaton/accounting prototype then actual-native feasibility, before
separate production adoption. No commit/push/package/publication or fullXSDacceptance.
[Contract, exact review pins and measured Core capability](<../docs/string-patterns/README.md>).


## Native string-pattern feasibility - 22 November 2026

An isolated six-overlay Unicode-scalar automaton candidate passes164controls per
signedCore1.81.2/1.81.17, with37147finite-oracle comparisons within one control.
Exact syntax/state/work bounds, shared element/attribute work exhaustion, cancellation/
recovery, original emptyString/named/anonymous provenance and disposal/export pass.
The three unchanged original pattern examples pass direct native probes, not full
corpus runs. Source comparison:900implementation pass;1984public pass/2authored
admissions (M2D1-66/M2D1-80 nowValid/abc). Copied runtime expectation reconciliation
passes1986public;all2886stable identities retained,productionfixtures unchanged.
API54types/401rows zero delta;18Core signatures/source/runtime identities verify.
Initial class-escape/hyphen prototype defect and harness setup errors preserved;
finalnativecontrols pass. No product/Core/API/pin/package/controller/corpus change.
Next: separate production adoption and implementation,then full package/retained/
frozen/expanded qualification. No commit/push/publication or fullXSD/PSVIacceptance.
[Native feasibility and exact preserved receipts](<../docs/string-patterns/FEASIBILITY.md>).


## Bounded string-pattern production candidate - 22 November 2026

The qualified candidate implements bounded scalar pattern automata on existing
`xs:string` placements. It preserves whole-literal matching, OR between patterns
in one restriction, String provenance, shared work limits and cancellation.
Source qualification passes 3,050 tests (948 internal and 2,102 public). All 2,886
prior test identities remain; the two authored expectation admissions are recorded
separately, with schema, instance and case IDs unchanged.

Package consumers pass 2,102 tests on each Core pin; 48 package-native controls and
retained callers (124/23/33) pass. The public API remains 54 types / 401 rows.
The frozen pilot remains 21 matches with zero errors. The expanded 129-case sample
now has 3 matches and 126 Unsupported on both pins, with zero mismatches or harness
errors. Original corpus inputs and expectations remain unchanged.

This is an unsigned local alpha.0.30 candidate. Published beta.1, Core pins and
release controllers remain unchanged. Broader regex syntax, new roots and type
chains remain outside this slice. Git delivery awaits an explicit request.
See the [implementation and qualification](../docs/string-patterns/IMPLEMENTATION.md).


## PR40 merged; simple-root contract - 22 November 2026

PR40 merges as `1f2cca34ce8dc93b25f11b402bbe60330b8ee1cf`, preserving the reviewed
tree. Main CI45027251051 passes 3,050 source tests plus release, documentation and
workload controls. Pattern qualification remains sealed: frozen pilot 21 matches,
expanded sample 3 matches / 126 Unsupported, zero mismatches or harness errors.

Next proposed slice: global simple-typed roots for existing bounded decimal,
integer, boolean and string families. Exact specification and source reviews,
38 XML payloads and 17 actual-native gates are prepared, unexecuted. Preserve root
scalar/leaf separation, original declaration/governing/atomic identity, selected
xsi:type facets, string whitespace, shared limits and both compiler routes.
Original SKU remains excluded by its unsupported digit escape. No product source,
API, Core pin, package/controller or semantic-adoption change in this proposal.
[Contract and next feasibility gates](../docs/simple-typed-roots/README.md).


## Native simple-root feasibility - 22 November 2026

The isolated three-overlay candidate passes 135 actual-native controls per signed
Core pin (1.81.2/1.81.17), with four unchanged-production baseline controls per pin.
Original simple root declaration/type/atomic evidence, root/leaf separation, string
whitespace, selected governing facets, mixed catalogs, budgets and lifetime pass.
Two proposal boolean restrictions remain Unsupported; built-in boolean roots pass.
All 3,050 prior source identities remain: 948 implementation pass; public comparison
2,101 pass / one authored admission (AS-050), then scratch reconciliation 2,102 pass.
Original schema/instance/ID and product fixture remain unchanged. API54/401 has zero
delta; all 18 signed Core identities verify. Product source/pins/packages/controllers
and frozen/expanded results remain unchanged. Next: separate production adoption
and complete package/retained/corpus qualification. No commit/push/publication.
[Feasibility and preserved receipts](../docs/simple-typed-roots/FEASIBILITY.md).


## Bounded simple-root production candidate - 22 November 2026

Production adoption precedes the qualified simple-root implementation. Existing
bounded scalar families now work at declared global roots through both opt-in
facades, preserving original type evidence, root/leaf separation, string whitespace,
selected governing facets, compiler routes, limits and lifetime. Boolean restrictions
and new datatype/type-chain breadth remain excluded; legacy grammar is unchanged.

All 3,050 prior source identities remain, with explicit AS-050 compile/label
reconciliation and 135 new cases. Source 3,185 (1,007 internal / 2,178 public), package
consumers 2,178 per Core, 59 current-package native controls and retained 124/23/33 pass.
API 54 types / 401 rows has zero delta; 18 signed Core identities and signed beta.1 verify.
Frozen pilot stays 21 matches; expanded 129 cases stay 3 matches / 126 Unsupported, zero errors
on both pins. Eight first-refusal reason changes are recorded explicitly; all 42 frozen
and 274 expanded original files/expectations remain unchanged. Packaged example passes.
Local unsigned alpha.0.31 only; published beta.1, pins and controllers unchanged.
Next: review/deliver on explicit Git request, then merge/main verification and the
next ranked derived-integer family contract. No commit/push/tag/publication.
[Implementation and exact qualification](../docs/simple-typed-roots/IMPLEMENTATION.md).


## PR41 merged; derived-integer contract - 22 November 2026

PR41 merges as `f9e9ad7c0599ba7b36b6d8d71704875990b54b98`, preserving the reviewed
tree. Main CI45039993274 passes 3,185 source tests plus release, documentation and
workload controls. Earlier simple-root qualification and all original evidence stay
sealed; frozen pilot 21 matches, expanded 3 matches / 126 Unsupported / zero errors unchanged.

Next proposed slice: all twelve built-in integer descendants, existing placements,
original type graph/provenance and inherited bounds/fixed semantics. Exact normative
ranges/parents and four spec bodies, ten Schema/eight Core source files are reviewed.
158 XML payloads and 18 native gates are unexecuted plans. Enumeration and other facet/
datatype breadth remain separate; no corpus-admission forecast. Capacity, legacy
profile, ownership and type-selection distinctions remain mandatory. No production
source/API/Core pin/package/controller or semantic-adoption change in this proposal.
[Contract and next feasibility gates](../docs/derived-integer-types/README.md).


## Native derived-integer feasibility - 22 November 2026

The isolated three-overlay/59-file candidate passes 435 actual-native controls per
signed Core pin (1.81.2/1.81.17), with 24 unchanged-production baseline controls per
pin. All 158 proposed payloads run through both facades; 84 original identity gates
per pin retain builtin/named/anonymous and complex/atomic distinctions, node QNames,
BigInteger values beyond Int64, inherited bounds and selection. Descriptive type
names are recorded separately; no general typed-query or closure acceptance.

All 3,185 original source stimuli remain. Scratch reconciliation passes 1,007 internal
and 2,178 public tests after 11 logical expectations / 14 executed admissions, with one
explicit outcome-argument display rename. Production fixtures unchanged. Initial
identity-selector harness failures are preserved; candidate source needed no fix.
18 signed Core identities verify; API 54/401 zero delta. Direct original totalDigits
probe matches invalid expectation; two enumeration schemas remain Unsupported.
No full corpus/package/retained run here; product source/pins/packages/controllers
and earlier frozen/expanded measurements unchanged. Next: separate production
adoption and full qualification. No commit/push/publication.
[Native feasibility and preserved receipts](../docs/derived-integer-types/FEASIBILITY.md).


## Bounded derived-integer production candidate - 22 November 2026

Production adoption precedes the qualified twelve-type builtin integer registry and
two compiler/restriction overlays. Existing placements preserve original type graph,
inherited bounds, exact BigInteger values, selected governing identity, limits and
lifetime. No public API/Core pin or legacy grammar change. Excluded facet/type-chain
breadth remains separate.

All 3,185 original stimuli remain; 11 logical expectations / 14 executed cases are
explicitly reconciled, with one expected-outcome display rename and no schema/XML/ID
change. Source 3,620 (1,126 internal / 2,494 public), package consumers 2,494 per Core,
119 current-package native controls and retained 124/23/33 pass. API 54 types / 401 rows zero
delta; 18 signed Core identities and signed beta.1 verify. Exact packaged unsignedLong
example passes. Frozen stays 21 matches / zero errors; expanded 129 cases now 8 matches /
121 Unsupported / zero errors on both pins, five new matches and no other detail changes.
All 42 frozen and 274 expanded original files/expectations unchanged. Local unsigned
alpha.0.32 only; published beta.1, pins and controllers unchanged. Next: explicit Git
delivery/review, merge/main checks, then bounded choice/all contract with UPA and
implicit-anyType co-blockers. No commit/push/tag/publication.
[Implementation and exact qualification](../docs/derived-integer-types/IMPLEMENTATION.md).


## Reviewed PR42; bounded particle contract - 23 November 2026

PR42 remains open at reviewed `442f742cebf98b9c4818be51edffc760c6b85ee9`, with
CI45130016318 passing 3,620 source tests plus release/docs/workload controls. Merge
is pending explicit owner approval. This reversible contract uses that reviewed
head rather than claiming a merged-main base. Existing qualification remains sealed.

Next proposal: bounded nonempty choice first, direct all second, with 50 unexecuted
XML payloads and 18 actual-native gates. Expanded-name UPA/occurrences, physical-order
facts, root/leaf and nullable element-only typed-value distinctions are mandatory.
All six ranked original examples also require implicit anyType, still excluded.
No original admission forecast, source/API/Corepin/package/controller change or
semantic adoption. Product source remains unchanged in this contract step.
[Contract and next feasibility gates](../docs/particles/README.md).


### 23 November 2026 â€” merged integer support; isolated choice feasibility

PR #42 merged as `aa07e801ad5f2d89ebccd7299a4f539800e20df1`; main CI `45139587221` passed 3,620 source tests. The [bounded choice experiment](../docs/particles/CHOICE-FEASIBILITY.md) passes 119 controls per Core pin and all 3,620 unchanged source tests, with zero public API delta. Production inputs and published packages remain unchanged. Choice production adoption and full qualification are next; `xs:all` remains a separate deferred phase. Earlier pre-merge contract receipts remain historical evidence.


### 23 November 2026 - bounded choice production candidate

The [bounded root choice implementation](../docs/particles/IMPLEMENTATION.md) is qualified: 3,739 source tests (1,191 internal / 2,548 public), 2,548 package consumers per Core pin, 65 current-package native controls and retained callers 124/23/33 pass. All 3,620 prior source names/outcomes remain unchanged; 119 controls are added. API 54/401 has zero delta. Frozen pilot stays 21 matches; expanded stays 8 matches / 121 Unsupported / zero errors, with six explicit first-refusal reason changes per pin. Eighteen signed Core identities and signed beta.1 verify. Local unsigned alpha.0.34 only; published beta, pins and controllers unchanged. NuGet advisory endpoints were unavailable; no fresh vulnerability-data assessment is claimed. Choice is bounded and opt-in; xs:all remains excluded and is the next separate phase after review/delivery and merge verification. No commit/push/publication.


### 23 November 2026 - choice merged; separate all-group contract

PR43 merged as `724d834b7e2cf1353bdacf100802ff29866c8c71`; main CI45168029488 passes all 3,739 source tests and supporting checks. Next is the [bounded root all-group proposal](../docs/all-particles/README.md): 43 unexecuted XML plans, 20 actual-native gates and three unchanged original co-blocked examples. It explicitly records 18 proposed changes among 23 existing authored refusal controls, preserving payloads and IDs. This is contract review only: all semantics, production source/tests, API, Core pins, packages and release controllers are unchanged. Native feasibility precedes separate production adoption and qualification. No new commit, push or publication.


### 23 November 2026 - isolated all-group feasibility

The [bounded all-group scratch candidate](../docs/all-particles/FEASIBILITY.md) passes 146 controls per signed Core pin, with 86 unchanged-production baseline refusals per pin. All 3,739 original source names/stimuli remain: the initial run has exactly 18 predeclared all-refusal failures; scratch-only expected compile reconciliation passes 1,191 internal and 2,548 public tests. Production source/tests remain unchanged. Original physical order, declaration/governing type, optional-group/member rules, FOTY0012, sum budgets and lifetime pass; API54/401zero delta and18signed Core identities verify. Three original all schemas remain Unsupported; no new full corpus/package/retained run or publication. Next is separate production adoption and full qualification, explicitly recording the18authored admissions. No commit/push.


### 23 November 2026 - bounded all-group production candidate

The [bounded all-group implementation](../docs/all-particles/IMPLEMENTATION.md) is qualified: 3,885 source tests (1,251 internal / 2,634 public), 2,634 package consumers per Core pin, 60 current-package native controls and retained 124/23/33 pass. All 3,739 previous names/stimuli remain, with 18 explicit measured compile expectation changes and 146 new controls. API 54/401 zero delta; 18 signed Core identities and signed beta.1 verify. Frozen stays 21 matches; expanded stays 8 matches / 121 Unsupported / zero errors, with six explicit first-refusal changes per pin. Exact packaged all/unsignedLong examples pass; advisory checks enabled after network retry. Local unsigned alpha.0.35 only; beta/pins/controllers unchanged. Next: explicit Git delivery/review and merge/main verification, then re-rank remaining specification coverage. No commit/push/publication.


### 24 November 2026 - all groups merged; specification priorities reassessed

PR44 merged as `b08187d5f59f47a068737154ecdd6872506d3a88`; main CI45382084851 passes 3,885 source tests and supporting checks. The [post-particle coverage reassessment](../docs/post-particle-coverage/README.md) reuses the qualified 23 November sample: 8 matches / 121 Unsupported / zero errors, with no new corpus run or coverage percentage. Next recommended contract is bounded integer enumeration, followed by date/time transport design and wider Unicode regex support; schema assembly and implicit anyType remain separate dependencies. Source/test/build inputs, API, Core pins and packages are unchanged. Earlier matrices, rankings and seals remain historical; no new semantic adoption, commit/push or publication.


### 24 November 2026 - integer-enumeration contract prepared

The [bounded integer-enumeration contract](../docs/integer-enumeration/README.md) proposes value-space membership for existing integer families and placements, with 105 unexecuted XML cases and 18 native gates. Exact specification/source pins distinguish base-type entry validity from sibling intersections, preserve inheritance and define capacities. Static expectation impacts and a retained original-fixture Invalid-only harness assumption are recorded for measured reconciliation; upstream validities and payloads stay unchanged. No semantic adoption or product/API/Core/package change. Next: isolated native feasibility, then separate production adoption and qualification. No commit/push/publication.


### 24 November 2026 - isolated integer-enumeration feasibility

The [isolated candidate](../docs/integer-enumeration/FEASIBILITY.md) passes 261 controls per signed Core pin and 210 unchanged-baseline refusals per pin. One authored attribute-only root is retained as Unsupported; IE-073Q explicitly qualifies the supported attribute placement without widening grammar. Initial source regression has 10 measured expectation failures; scratch-only expectation/upstream-validity reconciliation passes all 3,885 prior test names with no removal or rename. Two original schemas compile Valid and their instances match preserved upstream valid/invalid outcomes. API 54/401 has zero delta and 18 signed Core identities verify. Production source/tests and earlier seals remain unchanged. Next: separate production adoption and full qualification; no commit/push/publication.


### 24 November 2026 - integer-enumeration production qualification

The [bounded integer-enumeration implementation](../docs/integer-enumeration/IMPLEMENTATION.md) passes 4,146 source tests (1,300 internal / 2,846 public), 2,846 package consumers per Core pin, 49 packaged native controls and retained callers 124/23/33. All 3,885 prior source names remain; 261 controls are added and ten measured expectations plus the original-fixture harness assumption are explicitly reconciled. API54/401 zero delta; 18 signed Core identities and published beta.1 verify. Frozen stays 21 matches; expanded is now 10 matches /119 Unsupported /zero errors, with exactly two original integer-enumeration admissions per pin. Integer membership is bounded to existing types/placements; original IE-073 remains Unsupported and its qualified variant is separate. Local unsigned alpha.0.37 only; no publication, pin/controller change or full XSD/PSVI claim. Next: explicit Git delivery/review and merge verification, then separate date/time transport design.


### 24 November 2026 - PR45 merged; date/time transport proposal

PR45 merged as 2eb999052188a872a54548c71c378d6a05a8cc3c; main CI45407113398 passes 4,146 source tests and supporting checks. The [calendar representation contract](../docs/date-time-transport/README.md) and proposed ADR018 recommend xs:date feasibility first, with exact year/month/day and optional timezone; dateTime/time need separate exact fractional-second transport review because both pinned Core carriers store milliseconds. There are 37 unexecuted root XML plans and 18 unexecuted native gates. Nine original calendar cases retain additional obligations; no admission forecast or new corpus execution. All 323 production inputs and earlier seals remain unchanged. No semantic adoption, public API, Core pin, source/test/package change or publication. Next: isolated package-only date transport feasibility and API review before native semantic adoption.


### 24 November 2026 - date transport preflight reaches boundary stop

The [package-only date preflight](../docs/date-transport-preflight/README.md) measures32 component round-trips and28 expected formatter results per Core pin; all four long.MinValue/zone combinations throw caught OverflowException. Both actual Schema facades still refuse xs:date. No native facts, detached facade, lifetime or validation success is claimed. The original full-Int64 proposal is preserved; a separate bound revision proposes excluding long.MinValue before the next isolated native experiment. All18 native gates remain pending. Eighteen unchanged Core archives/runtime payloads and two fresh Core signatures verify; all323 production inputs and59 earlier packets stay unchanged. No production/API/pin/package change, semantic adoption, commit/push or publication.


### 24 November 2026 - revised native date feasibility

The [isolated date candidate](../docs/native-date-feasibility/README.md) passes 99 uniquely labelled native controls and 4,147 scratch source cases per signed Core pin (1,301 internal / 2,846 public). All 4,146 original logical cases remain, with one explicit expected-outcome display rename and one newly eligible AL-008 identity case. Nine measured semantic failures are reconciled in isolated copies; the current lane additionally adjusts its hard-coded minimum-version assertion. The revised interval excludes long.MinValue; original sealed proposal and formatter failures remain intact. API preserves 401 rows and proposes seven additions (55 types / 408 rows). Eighteen signed Core payloads and two fresh Core signatures verify. All 323 production inputs and 60 prior seals stay unchanged. Native original-node facts, both public facades, ownership, cancellation, export and lifetime are measured; full packaged/retained/corpus qualification remains. Date complex simple content and temporal facets remain excluded. No production adoption, source/API/pin/package change, commit/push or publication. Next: separate production adoption and full qualification.


### 24 November 2026 - bounded native date production candidate

The [native date implementation](../docs/native-date-implementation/README.md) passes 4,246 source tests (1,308 internal / 2,938 public), 2,938 package consumers per Core pin, seven packaged native identity controls and retained124/23/33. Original4,146 logical cases remain with one explicit display rename,99 new controls and one newly eligible original AL-008 identity case; measured expectations are reconciled explicitly. API preserves401rows and adds seven (55types/408rows);18signed Core identities and published beta.1 verify. Frozen stays21matches; expanded now12matches/117Unsupported/zeroerrors: two original date admissions and one unchanged wildcard refusal with changed first reason. Exact packaged date/enumeration/all/unsignedLong examples pass; normal advisory checks stay enabled. Year interval excludes only long.MinValue within the signed representation; temporal facets and dateTime/time remain separate. Local unsigned alpha.0.40 only. Earlier61packets stay intact; no publication or Corepin/controller change. Next: explicit Git delivery/review and merge verification, then updated coverage reassessment.


### 24 November 2026 - PR46 merged; calendar gaps reassessed

PR46 merged as 383914562d89d3f7fad3a6a60cf4e29884cce912; main CI45426915018 passes 4,246 source tests. The [post-date reassessment](../docs/post-date-coverage/README.md) reuses the qualified sample of 12 matches / 117 Unsupported / zero errors, with no new execution. Nine calendar cases split into two delivered date matches, two date simple-content extensions, two mixed-content cases, two enumerations and one bound. Recommended next contract is bounded date simple-content extension with accurate complex-governing/atomic-date identity and an explicit guard against decimal restriction fallback. Date equality/facets and exact-seconds Core transport remain distinct follow-ups. All 328 production inputs and 62 earlier packets remain unchanged. No semantic adoption, API/source/test/pin/package change, commit/push or publication.


### 24 November 2026 - date simple-content contract prepared

The [bounded date simple-content contract](../docs/date-simple-content/README.md) defines named/anonymous roots and terminals, existing attribute uses, distinct complex G versus atomic date A, retained capacities and explicit derivation exclusions. It contains 77 unexecuted XML proposals and 18 native gates plus two unchanged original trials, without an admission forecast. Ordinary extra attributes are Invalid within this proposed date-extension closure even with zero uses; older profile behavior stays unchanged. Date complex restriction must be refused before decimal fallback. Static expectation impacts are recorded; no source/native/corpus execution or semantic adoption occurs. All 328 production inputs and 63 prior packets remain unchanged. Next: separate experimental adoption and isolated native feasibility on both signed Core pins. No API/pin/package change, commit/push or publication.


### 24 November 2026 - date simple-content isolated feasibility

The [isolated date extension candidate](../docs/date-simple-content-feasibility/README.md) passes 196 native controls per signed Core pin, including all 77 authored payloads on both facades, actual G/atomic-A identities and both unchanged original upstream trials matching their validities. All 4,246 original source names pass after one measured date-extension expectation correction in scratch copies; the current lane also adjusts its known minimum-version assertion. API remains55types/408rows with zero delta;18signed Core payloads and two fresh Core signatures verify. Three isolated source overlays implement date extension, scoped ordinary attribute closure and the date-restriction fallback guard. An initial nested-operation diagnostic error was corrected without source bypass; all receipts remain. All 328 production inputs and64 earlier packets remain unchanged. No production semantic adoption, source/API/pin/package change or full corpus/package/retained run. Next: separate production adoption and full qualification. No commit/push/publication.


### 24 November 2026 - date simple-content production candidate

The [date extension implementation](../docs/date-simple-content-implementation/README.md) passes 4,442 source tests (1,345 internal / 3,097 public), 3,097 package consumers per Core pin, 37 packaged identity controls and retained124/23/33. All4,246 prior source names/stimuli remain;196 controls are added, and the single measured factory refusal is explicitly reconciled. Actual complex G versus atomic date A, scoped closed attributes including zero uses and date-restriction fallback refusal are qualified. API55types/408rows has zero delta;18signed Core identities and published beta.1 verify. Frozen stays21matches; expanded now14matches/115Unsupported/zeroerrors, with exactlytwo original date-extension admissions per pin and no other row changes. Five exact packaged examples pass after a stale README exclusion was corrected without changing the DLL. Local unsigned alpha.0.43 only;65earlier packets intact. No publication/Corepin/controller change. Next: explicit Git delivery/review and merge verification, then separate date-enumeration/equality work.

## Conditional inclusion feasibility and chameleon preflight - 28 November 2026

The isolated minVersion/maxVersion experiment passes 31,533 source tests (2,234 internal / 29,299 public), preserving all 31,387 prior names and fixtures. Its 69 authored contracts through both facades plus eight native proofs add 146 experimental checks. Identical authored payloads have 138 passing production-baseline checks with explicit baseline expectations. API 55/663 and nine signed Core 1.86.0 payloads match. The unchanged original vc004/vc003 recovered-catalog case now matches through both experimental facades; shipping production still refuses it. Single-text samples remain pilot 21, structural 75 matches / 54 Unsupported and datatype 584 / 14, with zero mismatches/errors. Production source/tests/API/Core/version/controllers are unchanged; no new full package qualification or publication is claimed. [Scope and evidence](../docs/conditional-inclusion-feasibility/README.md). Next is separate production adoption/full qualification, followed by bounded chameleon context feasibility.

## Bounded schema version filtering (29 November 2026)

Development 0.55 applies bounded minVersion and maxVersion filtering at fixed XSD 1.1 before native schema checks and catalog discovery. The local candidate passes 31,533 source tests and 29,299 overlapping exact-package consumer tests. The original recovered vc004 case passes through both catalog facades. Type and facet availability predicates remain Unsupported on retained nodes. API 55/663 and nine signed Core 1.86.0 payloads match the prior qualified identities. [Scope and qualification](../docs/version-filtering/README.md). Local candidate based on bf4bb4b. Reviewed delivery and exact-main verification are pending.

## Bounded chameleon source contexts (29 November 2026)

Development 0.56 supports bounded chameleon projection for named scalar restrictions in explicit closed catalogs. The source URI and effective namespace govern reuse. Canonical projected types retain a private original-source coordinate. Version filtering precedes projection, and QName literals retain their source scope. [Scope and adoption](../docs/chameleon-context/README.md). The local candidate is based on 83b0279. Reviewed delivery is pending.
