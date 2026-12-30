## Local validation pilot - 30 December 2026

The [validator](../tools/validate-local.ps1) and [usage guide](LOCAL_VALIDATION.md) target main `5030dd43`. Keep the existing delivery and publication controls in place.

## Architecture documentation handover

Last updated: 2026-12-29. Source baseline `132e8afc6008fde7a38651dde25b1f19f324304e`. SCHEMA-DOCS-001 covers schema compilation, native evidence and ownership. The overview links three subsystem guides. Record activity in `docs/DEVELOPMENT_HISTORY.md`. The [overview](../docs/ARCHITECTURE.md) links the intact historical file. No product behavior changed.

## Current handover

Last updated: 2026-12-28

The [RC1 rehearsal](schema-rc-readiness/RC1-REHEARSAL.md) uses source
5ed5df4f and a local version override. Keep the candidate frozen.
The controller changes require review on main and the source tag needs
separate approval. Only then run preparation with publication disabled
and independently check the hosted package and manifest.

The owner approved [RC1 preparation](schema-rc-readiness/RC1-ACCEPTANCE.md)
on 28 December 2026. Freeze features and qualify the exact candidate
before promotion. Signed beta.12 remains the published baseline.
Benchmarks fluctuated while other tests shared the machine. Isolated
performance testing is deferred to deployment qualification.

The [four-step review](schema-rc-readiness/FOUR-STEP-REVIEW.md) closes the local
optimization investigation at 57d1b117. Keep the existing lease loop,
monitor and six stored-value validations. The owner accepted
[ADR-065](ADR-065-four-step-paths.md) on 27 December 2026.
[PR #349](https://github.com/Fytala-Charles/Bosak.Schema/pull/349)
adds an optional fourth child index and a fifth recursive choice
level within 18 elements. The three-step default and 196-case audit
remain unchanged.

Main at a1554345 includes #349. The [local qualification](schema-rc-readiness/deployment-run/README.md)
met the [provisional targets](schema-rc-readiness/deployment-profile/README.md) for
validation at all steady levels and typed reads at one and two workers.
Four workers missed five typed latency limits. The two-hour soak stayed
within the memory limits.

The [four-worker placement repeat](schema-rc-readiness/deployment-placement/README.md)
met the provisional limits on both CPU sets across 52,685 steady
requests. The earlier slowdown remains unexplained.

At [four scheduled requests per second](schema-rc-readiness/deployment-arrivals/README.md),
two workers missed both price limits including queue time. Four
workers met all provisional targets. Test four workers first at this
rate on dedicated hardware, with one active request per session.

### Earlier checkpoints

The [26 December timing evidence](schema-rc-readiness/lifecycle-disposal-followup.md#timed-observation-on-26-december-2026)
shows the admitted worker timed out before release in run 51892842243.
The test now observes a dedicated disposal completion signal. Both
cases passed ten repetitions and the full Release suite passed locally.
Production behavior is unchanged.

Open [disposal synchronization follow-up](schema-rc-readiness/lifecycle-disposal-followup.md) for runs 50998008645 and 51282240754. The test now records monotonic timing and both worker outcomes on failure. Both cases passed ten local repetitions. The cause remains unresolved.

[#345](https://github.com/Fytala-Charles/Bosak.Schema/pull/345)
merged at ac7ad4dd7f995e8d9a3d74d663e7d2c481450809. Draft #346 now
targets main and #347 targets #346. The [cancellation fix](schema-rc-readiness/path-cancellation/README.md)
checks child traversal and selection in all five node operations.
All 42 injected cancellations preserved token identity and permitted
reuse. The three-step limit and public signatures are unchanged.
Signed beta.12 remains the baseline and RC promotion stays on hold.

[#344](https://github.com/Fytala-Charles/Bosak.Schema/pull/344)
merged at 06952db56f9f05ad7e65b7b2ae2bb91e96aaa29a with the qualified
18-element tree. Draft #345 at c48243ab targets main and #346 at
06630380 targets #345. The [path API review](schema-rc-readiness/path-qualification/README.md)
found 42 late cancellation cases in 98 probes. Temporary resolver
checks propagated all 98. Omitting the false option preserved default
JSON. Review cancellation precedence separately before adopting the
option. Production retains three child indexes. Signed beta.12 remains
the baseline and RC promotion stays on hold.

[#343](https://github.com/Fytala-Charles/Bosak.Schema/pull/343)
merged at 1544f10b3ecd977865b8218f0ef135b464e6aa49. Draft #344 at
f0167c77 includes main and passed fresh qualification. Draft #345
at cddb2bbc targets #344. The [isolated session option](schema-rc-readiness/node-path-opt-in/README.md)
preserved the default results for previously compiled and explicitly
disabled clients. Enabled sessions read all 318 values per route.
The option remains experimental. Main retains 16 elements and #344
allows 18. Both retain three-step node paths and 196/196 audit results.
Signed beta.12 remains the release baseline and RC promotion stays on hold.

[#342](https://github.com/Fytala-Charles/Bosak.Schema/pull/342)
merged at 717ff791e90feba8e5bac317454d7a774fcbde8f. Draft #343 at
dd7e6d78 targets main and #344 at e7fbbdd1 targets #343. The
[compatibility and integration review](schema-rc-readiness/node-path-compatibility/README.md)
confirmed all 196 audit results and all 13 frozen hashes on main.
A temporary four-step resolver changed behavior for existing keyed
documents. Preserve the three-step default. Main supports four levels
and 16 elements in recursive int choices. The width candidate supports
18 elements. Signed beta.12 remains the release baseline and RC promotion
stays on hold.

[#341](https://github.com/Fytala-Charles/Bosak.Schema/pull/341)
merged at 6b89f45e7fdbfdf05dbb37b46b31e1fbba08b1be. Draft #342 at
4d9fb6aa targets main and #343 at 01797e6e targets #342. The
[width candidate](schema-rc-readiness/recursive-choice-width/README.md) admits 18 elements
at four levels. Both sessions reproduced 69 cases and 257 reads each.
The [path contract](schema-rc-readiness/recursive-choice-width/NODE-PATH-REVIEW.md)
remains at three indexes. All 13 frozen hashes and the 196/196 audit
are unchanged. Keep the existing XSLT route for deeper inputs.
Signed beta.12 remains the release baseline and RC promotion stays on hold.

[#340](https://github.com/Fytala-Charles/Bosak.Schema/pull/340)
merged at 4419ab6c847737217f44959c3d1a38e58af601f9. Draft #341 at
603ebd64 targets main and #342 at 1d25924d targets #341. The
[capacity and price review](schema-rc-readiness/recursive-capacity-review/README.md)
found 61 inaccessible node values with five levels. Next qualify
four levels and 18 elements separately. The #342 limits remain
four levels and 16 elements. Both native routes passed two rounds
of local price regression checks. Production budgets remain open
and RC promotion stays on hold.

[#339](https://github.com/Fytala-Charles/Bosak.Schema/pull/339)
merged at 5fd3a54139a132f6ef88eab984b66f26261bc1a1. Its tree matches
the qualified 196/196 candidate. Draft #340 at 7561100b targets main
and #341 at d753554c targets #340. Both native sessions now accept the
[bounded recursive quantity choice](schema-rc-readiness/recursive-int-choice/README.md)
on the development branch. Three larger inputs still require the
existing XSLT path. All 13 frozen output hashes are unchanged.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

After [#338](https://github.com/Fytala-Charles/Bosak.Schema/pull/338)
merged at 5d531e2f, main covers 195/196 audit cases. The #339 draft
at 6f0ea7f0 covers 196/196. The [recursive choice review](schema-rc-readiness/recursive-choice-review/README.md)
uses the #339 package and identifies separate recursion, branch type
and occurrence restrictions across nine schemas. Keep the existing
XSLT route and release hold. The #340 review at 4088b7ab retains
the earlier main qualification.

The [26 December readiness review](schema-rc-readiness/post-audit-review/README.md)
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
The [repeating root group](schema-rc-readiness/recursive-root-group/README.md)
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
Both sessions reject the [stE071 fixed list mismatch](schema-rc-readiness/fixed-idrefs-union/README.md).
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
The [singleton group restriction and remaining cases](schema-rc-readiness/singleton-group-redefine/README.md)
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
The [group restriction and remaining cases](schema-rc-readiness/group-restriction/README.md)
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
The [duration library and remaining cases](schema-rc-readiness/duration-library/README.md)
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
The [inherited order totals and remaining cases](schema-rc-readiness/order-amounts/README.md)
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
The [address assertion checks](schema-rc-readiness/order-address-rule/README.md)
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
The [inheritance checks](schema-rc-readiness/order-inheritance/README.md)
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
The [address checks](schema-rc-readiness/order-addresses/README.md)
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
The [combined buyer and item checks](schema-rc-readiness/order-buyer-items/README.md)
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
The [direct order item checks](schema-rc-readiness/order-items/README.md)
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
The [nested buyer checks and six remaining cases](schema-rc-readiness/nested-buyer/README.md)
cover both buyer branches inside a direct order. Next qualify item
collections in that wrapper. Coverage remains 190/196. Signed beta.12
remains the baseline and RC promotion stays on hold.

[PR 323](https://github.com/Fytala-Charles/Bosak.Schema/pull/323)
merged at d67465fd888a322f36decc92773bb2e71a7df253.
[Draft PR 324](https://github.com/Fytala-Charles/Bosak.Schema/pull/324)
at ac7dbfe6b3b7d6cd3bbec91aaeef0f8b3146f4a7 targets main.
[Draft PR 325](https://github.com/Fytala-Charles/Bosak.Schema/pull/325)
at e0c2b76e4a0aa7a58170dacf21992884512c5c96 targets feature/unbounded-items.
The [ORDER wrapper review](schema-rc-readiness/order-wrapper-review/README.md)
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
The [item selector](schema-rc-readiness/item-selection/README.md)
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
The [unbounded ITEM profile](schema-rc-readiness/unbounded-items/README.md)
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
The [finite ITEM profile](schema-rc-readiness/finite-items/README.md)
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
The [repeated ITEM review](schema-rc-readiness/repeated-items-review/README.md)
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
The [required string extension](schema-rc-readiness/item-description/README.md)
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
The [optional string extension](schema-rc-readiness/item-attributes/README.md)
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
The [ITEM extension review](schema-rc-readiness/item-extensions-review/README.md)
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
The [bounded sequence choice](schema-rc-readiness/buyer-choice/README.md)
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
The [purchase order review](schema-rc-readiness/assert019-review/README.md)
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
The [bounded wildcard restriction](schema-rc-readiness/open022/README.md)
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
The [open022 review](schema-rc-readiness/open022-review/README.md)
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
The [inherited substitution profile](schema-rc-readiness/transitive-anytype/README.md)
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
The [disallowedsubst00401m1 review](schema-rc-readiness/disallowedsubst00401m1-review/README.md)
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
The [included substitution profile](schema-rc-readiness/elemz021f/README.md)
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
The [elemZ021f review](schema-rc-readiness/elemz021f-review/README.md)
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
The [inline group extension](schema-rc-readiness/groupb010v/README.md)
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
The [groupB010v review](schema-rc-readiness/groupb010v-review/README.md)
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
The [named wildcard implementation](schema-rc-readiness/named-sequence-wildcard/README.md)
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
The [s3_10_1v02 review](schema-rc-readiness/s3-10-1v02-review/README.md)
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
The [particlesDb006 implementation](schema-rc-readiness/particlesdb006/README.md)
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
The [particlesDb006 review](schema-rc-readiness/particlesdb006-review/README.md)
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
The [local string uniqueness candidate](schema-rc-readiness/local-string-unique/README.md)
compiles fields00203m5 and rejects the original duplicate values in both
sessions. Candidate coverage reaches 184/196 with 12 unsupported.
Signed beta.12 remains the release baseline and RC promotion stays on hold.

[PR 300](https://github.com/Fytala-Charles/Bosak.Schema/pull/300)
merged at b98607d474f27e9c900bb09e1aba3d1387abd8ff.
[PR 301](https://github.com/Fytala-Charles/Bosak.Schema/pull/301)
at 76dd11200c312f61ed0eb57de9dc95d22f769440 now targets main.
[Draft PR 302](https://github.com/Fytala-Charles/Bosak.Schema/pull/302)
at f8fcb7fdeea38858f454a37cc0be92bd343cdef1 targets feature/addb148.
The [fields00203m5 review](schema-rc-readiness/fields00203m5-review/README.md)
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
The [Boolean simple-content candidate](schema-rc-readiness/boolean-simple-content/README.md)
validates valueconstraint00402m5 and retains 1,596 frozen outcomes.
Both sessions check the second declaration directly across 360 controls.
Candidate coverage reaches 183/196 with 13 unsupported. Signed beta.12
remains the release baseline and RC promotion stays on hold.

[PR 298](https://github.com/Fytala-Charles/Bosak.Schema/pull/298)
merged at 97bc4355a84daae1d298f5bc5b38509263e79400.
[PR 299](https://github.com/Fytala-Charles/Bosak.Schema/pull/299)
at d774f99c69e24f9992a76b6f78e4a1691a43ddff supplies the qualified
chameleon union implementation. The [addB148 review](schema-rc-readiness/addb148/README.md)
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
[chameleon union review](schema-rc-readiness/chameleon-union-review/README.md).
The [candidate](schema-rc-readiness/chameleon-unions/README.md)
projects union members, named list items and inline restriction bases.
Both public sessions validate stZ071 and stZ074. The other 1,595 frozen
outcomes match. Candidate coverage reaches 181/196 with 15 unsupported.
Signed beta.12 remains the release baseline and RC promotion stays on hold.

[PR 294](https://github.com/Fytala-Charles/Bosak.Schema/pull/294)
merged at 3e90da904130ff5d9a313ba953c23d531699ee07.
[PR 295](https://github.com/Fytala-Charles/Bosak.Schema/pull/295)
at 2fb673a55c66af29e241df039edc44540797fc93 supplies the baseline for
the [chained import review](schema-rc-readiness/chained-complex-import-review/README.md).
Both sessions agree on 800 controls and 14 typed reads. The foreign
component and qualified extension checks independently block elemZ009.
Coverage stays at 178/196. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 294](https://github.com/Fytala-Charles/Bosak.Schema/pull/294)
at 85eca5b2419ea5dfdec38e938238d71906f9408a supplies the controls for
[imported notation](schema-rc-readiness/imported-notation/README.md).
Both sessions validate Notation/targetns00101m2. The compiler keeps
the library notation and same-name global roots in their respective
namespaces. Coverage reaches 178/196 with 18 unsupported. Signed
beta.12 remains the release baseline and RC promotion stays on hold.

[PR 291](https://github.com/Fytala-Charles/Bosak.Schema/pull/291)
merged at 0d65d8015923ce3adb4b6fb5355255c3190e499b.
[PR 292](https://github.com/Fytala-Charles/Bosak.Schema/pull/292)
merged at 76c3aeb4010716a993559f0ca6e629d13f374aa1 and supplies the baseline for
the [imported notation review](schema-rc-readiness/imported-notation-review/README.md).
Both sessions agree on 896 controls and 30 typed reads. The foreign
notation and string element independently encounter assembly refusals.
Coverage stays at 177/196. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 293](https://github.com/Fytala-Charles/Bosak.Schema/pull/293) merged at 78ac314cd2f258bc19686cd8599e2d089ea99516 with lifecycle diagnostics after run 51282240754 passed on retry. The cause remains unresolved.

[PR 290](https://github.com/Fytala-Charles/Bosak.Schema/pull/290)
merged at 8fbed84ac5e4c3d88c2ed93aabcc215cafcf5a30.
[PR 291](https://github.com/Fytala-Charles/Bosak.Schema/pull/291)
at 5af784320b43c36cc7b5bdd8d926a83293e7c4d2 supplies the controls for
[named strict attribute wildcards](schema-rc-readiness/named-attribute-exclusions/README.md).
Both sessions assess s3_10_6ii02 invalid. The named type and canonical
imported attribute survive prefix shadowing. Coverage reaches 177/196
with 19 unsupported. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 289](https://github.com/Fytala-Charles/Bosak.Schema/pull/289)
merged at ed1cef212b7b269466378b463ff87b5777f04d30.
[PR 290](https://github.com/Fytala-Charles/Bosak.Schema/pull/290)
at 0c23de2f2016ab931b1d1312630e08235e93acac supplies the baseline for
the [imported attribute review](schema-rc-readiness/imported-attribute-review/README.md).
Both sessions agree on 840 controls and 42 typed reads. The named
wildcard owner and the relative b token independently block s3_10_6ii02.
Coverage stays at 176/196. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 288](https://github.com/Fytala-Charles/Bosak.Schema/pull/288)
merged at ff89ec3f0fa758441e28177604cf276f69f3c7f8.
[PR 289](https://github.com/Fytala-Charles/Bosak.Schema/pull/289)
at 3ed372595297d9bf2a8ccbcc1c144c67784401a3 supplies the controls for
[required imported elements](schema-rc-readiness/imported-singleton-element/README.md).
Both sessions validate particlesZ003 and retain the other 1,596 frozen
results. Internal checks confirm the canonical imported declaration.
Coverage reaches 176/196 with 20 unsupported. Signed beta.12 remains
the release baseline and RC promotion stays on hold.

[PR 287](https://github.com/Fytala-Charles/Bosak.Schema/pull/287)
merged at a8f2cb72a7f82915ba819689ae2ca1503398c478.
[PR 288](https://github.com/Fytala-Charles/Bosak.Schema/pull/288)
at 08cedb5657c3daa3489a96d321d9ba21e0a2f1d1 supplies the baseline for
the [direct import review](schema-rc-readiness/imported-element-review/README.md).
Both sessions agree on 624 controls and 37 typed reads. Direct foreign
references stop during assembly even with an absolute namespace.
Check canonical declaration identity when implementing particlesZ003.
Coverage remains 175/196. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 286](https://github.com/Fytala-Charles/Bosak.Schema/pull/286)
merged at f961d63c7f5ff03d27fe276f83888d4682d3519b.
[PR 287](https://github.com/Fytala-Charles/Bosak.Schema/pull/287)
at e8285c8308382465eaa56babf5036b944dc54bbf supplies the baseline for
the [relative namespace review](schema-rc-readiness/relative-namespace-review/README.md).
Both sessions agree on 152 controls. All four original schema sets
still refuse foreign components after absolute namespace substitution.
Investigate the imported element reference in particlesZ003 first.
Coverage remains 175/196. Signed beta.12 remains the release baseline
and RC promotion stays on hold.

[PR 285](https://github.com/Fytala-Charles/Bosak.Schema/pull/285)
merged at 0e04f9cccc65867079d0b4be1ad4565ddd790507.
[PR 286](https://github.com/Fytala-Charles/Bosak.Schema/pull/286)
at 60745be9ff73f900e3e5a4f25b2e59431d3ae076 supplies the controls for
[required address wildcards](schema-rc-readiness/required-address-wildcards/README.md).
Both sessions assess s3_12ii04 invalid. Coverage reaches 175/196 with
21 unsupported. All 1,596 other frozen results are unchanged. The
four-address refusal comes from the existing 16-value limit, verified
at 16 and 17. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

[PR 284](https://github.com/Fytala-Charles/Bosak.Schema/pull/284)
merged at 9eef03294c2bb39a18c51e7848c595ec5268b822.
[PR 285](https://github.com/Fytala-Charles/Bosak.Schema/pull/285)
at 886f0871016eaa7975ea318f2ff2f3101e87bef0 supplies the baseline for
the [address alternative review](schema-rc-readiness/address-alternatives-review/README.md).
Both sessions agree on 670 controls. The required wildcard blocks
s3_12ii04 before country selection. A four-address capacity question
remains open. Coverage stays at 174/196. Signed beta.12 remains the
release baseline and RC promotion stays on hold.

[PR 283](https://github.com/Fytala-Charles/Bosak.Schema/pull/283)
merged at c52fe7a2fd401e13c53c10c78ecc6b300cac0321.
[PR 284](https://github.com/Fytala-Charles/Bosak.Schema/pull/284)
at 9280715650acd7b6349472ff0d385a94f08ad798 supplies the controls for
[mixed title restrictions](schema-rc-readiness/mixed-title-restrictions/README.md).
Both sessions validate s3_12v03. The selected anonymous mixed type
preserves the original text, including 007 under the number selector.
The audit covers 174 of 196 cases (107 valid, 67 invalid, 22 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 282](https://github.com/Fytala-Charles/Bosak.Schema/pull/282)
merged at 0e0a7eb481a57b699c61bc70274ada82540ed73a.
[PR 283](https://github.com/Fytala-Charles/Bosak.Schema/pull/283)
at 70490aa322bff79dee2f068613dd3a0f20aecc7f provides the baseline for
the [mixed title review](schema-rc-readiness/mixed-title-review/README.md).
Both sessions agree on 3,150 controls and ten typed values. The s3_12v03
review isolates the omitted local type, mixed restrictions, inline default
and IDs. The integer control rejects 22 cases accepted by the string control.
Coverage remains 173/196. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

[PR 281](https://github.com/Fytala-Charles/Bosak.Schema/pull/281)
merged at 18ea331fd314994ff49659da52e31eb1537d7671.
[PR 282](https://github.com/Fytala-Charles/Bosak.Schema/pull/282)
at b9adfba67fb9d60c48beecaabe18ce1809e3a4a0 supplies the controls for
[inline title alternatives](schema-rc-readiness/inline-title-alternatives/README.md).
Both sessions validate s3_12v02. The corrected integer-first probe and
the original duplicate-string probe are checked separately.
The audit covers 173 of 196 cases (106 valid, 67 invalid, 23 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 280](https://github.com/Fytala-Charles/Bosak.Schema/pull/280)
merged at 7f6b8761185408a238f2d9e0736437fe5aa7f1cf.
[PR 281](https://github.com/Fytala-Charles/Bosak.Schema/pull/281)
at 917944abb9a35b747ddbee87da01c6e1a047a271 provides the baseline for
the [inline title review](schema-rc-readiness/inline-title-review/README.md).
Both sessions agree on 1,484 controls and 30 typed reads. Either inline
restriction blocks s3_12v02. The named equivalent validates the original
instance and rejects 22 malformed numeric cases missed by fallback.
Coverage remains 172/196. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

[PR 279](https://github.com/Fytala-Charles/Bosak.Schema/pull/279)
merged at 30766f42e939f9f403451582d4376bbc37078d3d.
[PR 280](https://github.com/Fytala-Charles/Bosak.Schema/pull/280)
at 0afb32cae3081666d45366ce01956b236b4ac1f9 supplies the controls for
[single floating alternatives](schema-rc-readiness/single-floating-alternative/README.md).
Both sessions compile s3_12ii01 and reject the malformed float.
The audit covers 172 of 196 cases (105 valid, 67 invalid, 24 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 278](https://github.com/Fytala-Charles/Bosak.Schema/pull/278)
merged at 7a07c35ab87221593a035d026ea041041e64c210.
[PR 279](https://github.com/Fytala-Charles/Bosak.Schema/pull/279)
at fc5bd0d49d868bfacfe2e7b6d42c105c5fe64961 provides the baseline for
the [remaining 25 review](schema-rc-readiness/remaining-25-review/README.md).
Both sessions agree on 196 originals and 616 controls. The 13 assembly
and 12 compilation refusals retain their reasons. Prioritize the single
float alternative in s3_12ii01. Coverage remains 171/196.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 277](https://github.com/Fytala-Charles/Bosak.Schema/pull/277)
merged at 490dbf3a023e1fa6349e657c81b3a9a6a922fced.
[PR 278](https://github.com/Fytala-Charles/Bosak.Schema/pull/278)
at cb3e3507a2f7356fbdc52472a3424e8504ba752f supplies the controls for
[inline chapter defaults and inheritance](schema-rc-readiness/chapter-inheritance/README.md).
Both sessions validate cta0012 and enforce the reference override.
The audit covers 171 of 196 cases (105 valid, 66 invalid, 25 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 276](https://github.com/Fytala-Charles/Bosak.Schema/pull/276)
merged at fc6081f13a660a7211e021c66e4bbc1d25ebe3d2.
[PR 277](https://github.com/Fytala-Charles/Bosak.Schema/pull/277)
at ea680f3524ffee30e622e5bc15c038933c3a15eb provides the baseline for
the [cta0012 review](schema-rc-readiness/cta0012-review/README.md).
Both sessions agree on 1,872 controls. Global inheritance flags and
inline chapter defaults independently block compilation. The implicit
default admits unrelated children. Coverage remains 170/196.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 275](https://github.com/Fytala-Charles/Bosak.Schema/pull/275)
merged at 5906a64fcb21d118872e9a06d72c02aa995eafb8.
[PR 276](https://github.com/Fytala-Charles/Bosak.Schema/pull/276)
at a60b06914b0c7914df04046ab9327aacff2dd5b9 supplies the controls for
[conditional xs:error](schema-rc-readiness/conditional-error-alternative/README.md).
Both sessions compile s3_12ii05 and reject its instance as Invalid.
The audit covers 170 of 196 cases (104 valid, 66 invalid, 26 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 274](https://github.com/Fytala-Charles/Bosak.Schema/pull/274)
merged at ff7d0771a731d571404e61a24919d65a67e41ac6.
[PR 275](https://github.com/Fytala-Charles/Bosak.Schema/pull/275)
at 5b5055523db78cc1788d8503db7d3f2e245cb05e provides the baseline for
the [conditional xs:error review](schema-rc-readiness/error-alternative-review/README.md).
Both sessions agree on 732 controls. The original s3_12ii05 stops at
the default check. An explicit default exposes the named target check.
Coverage remains 169/196. Signed beta.12 remains the release baseline.

[PR 273](https://github.com/Fytala-Charles/Bosak.Schema/pull/273)
merged at f89fa80bed9287bd7860a39faf8bbcf087691850.
[PR 274](https://github.com/Fytala-Charles/Bosak.Schema/pull/274)
at 02af3f7c02f9e7548028d0ad1d5097239a491e8d supplies the controls for
[bounded anyType restrictions](schema-rc-readiness/bounded-anytype-restriction/README.md).
Both sessions validate particlesIc006 and reject widening of either member.
The audit covers 169 of 196 cases (104 valid, 65 invalid, 27 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 272](https://github.com/Fytala-Charles/Bosak.Schema/pull/272)
merged at b3834c0843aa7dcc22a7000c741bdec6e07599ce.
[PR 273](https://github.com/Fytala-Charles/Bosak.Schema/pull/273)
at 3e3b6c137cc60d60897a89504c08c1370999084a is the basis for the
[particlesIc006 review](schema-rc-readiness/particles-ic006/README.md).
Both sessions agree on 3,024 controls. Direct sequences enforce the
counts. Namespace and singleton checks block the original restriction,
and the first singleton check can mask a second-member widening.
Coverage remains 168/196. Signed beta.12 remains the release baseline.

[PR 271](https://github.com/Fytala-Charles/Bosak.Schema/pull/271)
merged at ed74a40db9f370ec4ef2bbc9dc591c3ec1f283a3.
[PR 272](https://github.com/Fytala-Charles/Bosak.Schema/pull/272)
at 04790f443131bbb0ba2b2c2b2036fcc6b0a5c14b provides the review for
[mixed singleton sequences](schema-rc-readiness/mixed-singleton-sequence/README.md).
The original PopenContent/s3_4_1v11 now validates in both sessions.
The audit covers 168 of 196 cases (103 valid, 65 invalid, 28 unsupported).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 270](https://github.com/Fytala-Charles/Bosak.Schema/pull/270)
merged at 906cb04156858e8f1c76a26f24c7d4a4d4a3bd3d.
[PR 271](https://github.com/Fytala-Charles/Bosak.Schema/pull/271)
at f7f7d9d26c992af66ef4a750483d8973d6ece75f is the basis for the
[remaining 29 review](schema-rc-readiness/remaining-29-review/README.md).
Both sessions reproduce 196 originals and 407 controls. Thirteen groups
stop at assembly and 16 at compilation. Prioritize s3_4_1v11, preserving
the qualified string child, optional decimal and mixed root text.

[PR 269](https://github.com/Fytala-Charles/Bosak.Schema/pull/269)
merged at 5ac057379abb1d6663ca0c6c8a15143bf2d07bd3.
[PR 270](https://github.com/Fytala-Charles/Bosak.Schema/pull/270)
at 5d5078b72d9e6ec5f33bef5577b3d454111b5dac is the comparison for
[mixed all groups](schema-rc-readiness/mixed-all-members/README.md).
Both sessions accept all003. The audit has 102 expected valid results,
65 expected invalid results and 29 unsupported cases. Signed beta.12
remains the release baseline. RC promotion stays on hold.

[PR 268](https://github.com/Fytala-Charles/Bosak.Schema/pull/268)
merged at acde7ce9f7475db2fc75735de90333ceeedc7045.
[PR 269](https://github.com/Fytala-Charles/Bosak.Schema/pull/269)
at d5af089ae8d007644f58476b8635174bf7eb838e is the comparison for
[global attribute references in string extensions](schema-rc-readiness/implicit-global-attribute/README.md).
Both sessions accept ctA049. The audit has 101 expected valid results,
65 expected invalid results and 30 unsupported cases. Signed beta.12
remains the release baseline. RC promotion stays on hold.

[PR 267](https://github.com/Fytala-Charles/Bosak.Schema/pull/267)
merged at 7367d81fe5b377c36f2ea7f02fc3b4c129fa0eba.
[PR 268](https://github.com/Fytala-Charles/Bosak.Schema/pull/268)
at 2799c9f014cc3a82ea33bc59fd068bccf157afab records the comparison for
[local type unavailability](schema-rc-readiness/local-type-unavailable/README.md).
Both sessions accept vc013. The audit has 100 expected valid results,
65 expected invalid results and 31 unsupported cases. Signed beta.12
remains the release baseline. RC promotion stays on hold.

[PR 265](https://github.com/Fytala-Charles/Bosak.Schema/pull/265)
merged at 133fb19cf21b752e0980fac63c6b62ddca7c651d and
[PR 266](https://github.com/Fytala-Charles/Bosak.Schema/pull/266)
merged at 4f61fcf1646e0fce352e95c85ee84b12213a5fd8.
[PR 267](https://github.com/Fytala-Charles/Bosak.Schema/pull/267)
at 5ac17b964318e9ce1a491ebd6e3c9f022d241a42 records the comparison for
[repeated nillable references](schema-rc-readiness/nillable-anytype-reference/README.md).
Both sessions reject QFE1700f3 at assessment. The audit has 99 expected
valid results, 65 expected invalid results and 32 unsupported cases.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 264](https://github.com/Fytala-Charles/Bosak.Schema/pull/264)
merged at ab834c23d28e456a758cdb60df8ce50dfcbb6bad.
[PR 265](https://github.com/Fytala-Charles/Bosak.Schema/pull/265)
at dc05d884a7c998030116dddfa5e40280b2a80d33 was the original base of
[PR 266](https://github.com/Fytala-Charles/Bosak.Schema/pull/266)
at 22b62c75c7628d38edc48f8a44ace2201a7b98c6.
The [remaining 33 review](schema-rc-readiness/remaining-33-review/README.md)
reproduces all 196 originals and 156 controls. Fourteen schemas stop
at assembly and 19 at compilation. Prioritize QFE1700f3 while retaining
the implicit type and the existing 16-item assessment limit.

The [recursive attribute path candidate](schema-rc-readiness/recursive-attribute-paths/README.md)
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
[finite attribute paths](schema-rc-readiness/finite-attribute-paths/README.md).
Both sessions distinguish an absolute path error from a relative count
of zero. Recursive variants remain unsupported at this checkpoint.

[PR 262](https://github.com/Fytala-Charles/Bosak.Schema/pull/262)
merged at 64e756c70d58baa9b6e059c12aaa8a113183d2cc.
[PR 263](https://github.com/Fytala-Charles/Bosak.Schema/pull/263)
at 957123611c1bb4ed46895656d0f2dc6b2fd589a8 carries the ordered suffix changes.
The [recursive subtree review](schema-rc-readiness/recursive-subtree-review/README.md)
isolates three compile limits for d4_3_15ii32 across 15 observations.
The audit remains at 162 matches and 34 unsupported cases. Qualify
finite path semantics separately from recursive type binding.

[PR 261](https://github.com/Fytala-Charles/Bosak.Schema/pull/261)
merged at 801de93c36dfe1494a052fbdff2208ab97e851b2.
[PR 262](https://github.com/Fytala-Charles/Bosak.Schema/pull/262)
at 94f841e211286d34b32a176fbaf453cda8e96785 is the comparison point for
[child counts and ordered attribute suffixes](schema-rc-readiness/ordered-attribute-suffixes/README.md).
Both sessions accept assert_015. The audit has 99 expected valid
results, 63 expected invalid results and 34 unsupported cases.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 260](https://github.com/Fytala-Charles/Bosak.Schema/pull/260)
merged at 96c0d37e98f970302c2847369f5fd439906e63d5.
[PR 261](https://github.com/Fytala-Charles/Bosak.Schema/pull/261)
at 788f69f2bfa25418c5fa99e422af962f0a4d99d1 is the comparison point for
[paired simple-content assertions](schema-rc-readiness/simple-content-assertions/README.md).
Both sessions accept assert_016. The audit now has 98 expected valid
results, 63 expected invalid results and 35 unsupported cases.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 259](https://github.com/Fytala-Charles/Bosak.Schema/pull/259)
merged at 28835e2401cf4b37fe5d3b1a9c36954a6c0a3003.
[PR 260](https://github.com/Fytala-Charles/Bosak.Schema/pull/260)
at 0f92a76f1d906903df1269618c28d1a86fe60e5d is the comparison point for
[ascending integer assertions](schema-rc-readiness/ascending-integer-assertion/README.md).
Both sessions accept assert_026. The audit now has 97 expected valid
results, 63 expected invalid results and 36 unsupported cases.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 258](https://github.com/Fytala-Charles/Bosak.Schema/pull/258)
merged at ebf2592e990b8b800e991a1aff1727477908c38d.
[PR 259](https://github.com/Fytala-Charles/Bosak.Schema/pull/259)
at bc36ee4412262eff6d47ebac1e677e3eae3dc0f7 is the comparison point for
[versioning metadata on totalDigits](schema-rc-readiness/totaldigits-version-metadata/README.md).
Both sessions reject vc_005 as expected. The audit now has 96 expected
valid results, 63 expected invalid results and 37 unsupported cases.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 257](https://github.com/Fytala-Charles/Bosak.Schema/pull/257)
merged at bd70b6cdd289acb6620ee3f1e0209c24cd217b51.
[PR 258](https://github.com/Fytala-Charles/Bosak.Schema/pull/258)
at 2abc6eeb8db15ba5b07eea449dec1ac163651cfe is the baseline for the
[current-date child assertion and six-case review](schema-rc-readiness/current-date-child-assertion/README.md).
Both sessions accept d4_3_15v13 in the 2026 episode. The audit now
has 96 expected valid results, 62 expected invalid results and 38
unsupported cases. Investigate lowercase versioning metadata on
totalDigits next. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

[PR 256](https://github.com/Fytala-Charles/Bosak.Schema/pull/256)
merged at 0d4bcea54e50ad26a769118f4a1acd93fbd46771.
[PR 257](https://github.com/Fytala-Charles/Bosak.Schema/pull/257)
at 8c7f43c329a40b62215e25f9090eeaecd10360f4 is the comparison point for
[QName attribute assertions](schema-rc-readiness/qname-attribute-assertions/README.md).
Both sessions accept assert024. The audit now has 95 expected valid
results, 62 expected invalid results and 39 unsupported cases. A child
with an unbounded maximum retains the 16-occurrence assessment limit.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 255](https://github.com/Fytala-Charles/Bosak.Schema/pull/255)
merged at 9250c406f6a6e576d2eb5b2749b4bc13ec59f514.
[PR 256](https://github.com/Fytala-Charles/Bosak.Schema/pull/256)
at a99b5eae2fb3742f0af67a912b910b656ae1367c is the comparison point for
[identity attribute assertions](schema-rc-readiness/identity-attribute-assertions/README.md).
Both sessions reject s3_3_4ii24 as expected. The audit now has 94
expected valid results, 62 expected invalid results and 40 unsupported
cases. The QName case assert024 still needs per-child equality and
extended occurrence support. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

[PR 254](https://github.com/Fytala-Charles/Bosak.Schema/pull/254)
merged at ba1dce894c5f1c4c1efce2f155583740ac61001e.
[PR 255](https://github.com/Fytala-Charles/Bosak.Schema/pull/255)
at b7e7e2257d0c20bbcf4a6b18d15558068e82c410 supplies the controls for
[repeated scalar choices](schema-rc-readiness/repeated-scalar-choice/README.md).
Both sessions accept elemZ020 and preserve the other 1,596 outcomes.
The audit now has 94 expected valid results, 61 expected invalid results
and 41 unsupported cases. The 256-node XML input ceiling remains in force.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 253](https://github.com/Fytala-Charles/Bosak.Schema/pull/253)
merged at e4a6e089ba1784fda12dd25dfa0dd03fc89bb0aa.
The [remaining 42 review](schema-rc-readiness/remaining-42-review/README.md)
uses [PR 254](https://github.com/Fytala-Charles/Bosak.Schema/pull/254)
at 30cb5f833717e113ce6bb25b8eaa839bcd734c13. Both sessions match 154
originals. The other 42 stop at compilation, including 16 in catalog
assembly. The 62 diagnostic observations point to elemZ020 as the next
candidate for repeated scalar choices. No engine behavior changed.

[PR 252](https://github.com/Fytala-Charles/Bosak.Schema/pull/252)
merged at 24b40778f0bbc42e360521bf7d672bd963b3aa00.
[PR 253](https://github.com/Fytala-Charles/Bosak.Schema/pull/253)
at 9383f5182681bfb22fa2a54f199ce76ffdf97233 is the comparison point for
[named and grouped fixed integers](schema-rc-readiness/named-grouped-fixed-integers/README.md).
The new candidate covers the remaining 13 fixed omissions in the
48-schema study. The earlier totals below describe previous candidates.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

[PR 251](https://github.com/Fytala-Charles/Bosak.Schema/pull/251)
merged at 497983c549b2b85ea72950e1cc059b957ae6b3d1.
[PR 252](https://github.com/Fytala-Charles/Bosak.Schema/pull/252)
at 5f10dd386877b3637f21d54a2e11e44ec92079d6 is the baseline for
[nested fixed integers](schema-rc-readiness/nested-fixed-integers/README.md).
Both sessions now supply all six anonymous nested omissions in the
48-schema study. Eleven of 24 fixed omissions receive values and 13
remain unsupported. All 57 previously refused omission observations
in the two catalog matrices match the independent verdicts. The audit
remains at 154 matches and 42 unsupported. Signed beta.12 remains
the release baseline. RC promotion stays on hold.

### Imported choice baseline

[PR 251](https://github.com/Fytala-Charles/Bosak.Schema/pull/251)
at f245a34ced9bf81bd9aa0cf5575423eda378f184 is the baseline for the
[imported choice attribute candidate](schema-rc-readiness/imported-choice-attributes/README.md).
Both sessions accept attQ019. All ten original attribute cases now match.
The audit has 93 expected valid and 61 expected invalid results, with
42 unsupported. At this baseline, five of 24 fixed omission controls received a supplied
value and 19 remained unsupported. Signed beta.12 remains the
release baseline. RC promotion stays on hold.

### Group redefinition baseline

The [local group redefinition candidate](schema-rc-readiness/local-group-redefinitions/README.md)
builds on 65c623ca2980a20682154a3abbb5afccadb7fa7e. Both sessions
reject attgC006 and accept attgC007, attgC036 and attgC038 as expected.
The audit now has 92 expected valid and 61 expected invalid results,
with 43 unsupported. Only attQ019 remains from the ten attribute cases.
Omitted fixed values on nested owners remain outside this change.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

### Mixed attribute baseline

[PR 250](https://github.com/Fytala-Charles/Bosak.Schema/pull/250)
merged at 011769ff74b60c36975762e5b935777fd457fc52.
Both sessions now accept attgD005 with [mixed text and attribute groups](schema-rc-readiness/mixed-attribute-groups/README.md).
The audit has 89 expected valid and 60 expected invalid results,
with 47 unsupported. Signed beta.12 remains the release baseline.
RC promotion stays on hold.

### Six-case review baseline

[PR 249](https://github.com/Fytala-Charles/Bosak.Schema/pull/249)
merged at 3b6ffbaa5a4240116c306f7e72e96b479a94a928.
[PR 250](https://github.com/Fytala-Charles/Bosak.Schema/pull/250)
at fda83c8631b93eff652077557e0d5a7edd4d7b3e is the baseline for the
[six remaining attribute cases](schema-rc-readiness/remaining-attribute-cases/README.md).
The pinned and rebuilt packages agree on 1,476 observations across
102 schemas. All six originals were unsupported at that revision.
The audit then stood at 148 matches and 48 unsupported cases. Signed
beta.12 remains the release baseline. RC promotion stays on hold.

### Implicit choice attribute baseline

[PR 249](https://github.com/Fytala-Charles/Bosak.Schema/pull/249)
at ed69419e8f4127c54e61c2be8f0191ecdcf7d520 is the baseline for
[implicit choice attributes](schema-rc-readiness/implicit-choice-attributes/README.md).
Both sessions accept attF003 and attMb008 and reject attJ008 as expected.
Of 196 cases, 88 match expected valid results, 60 match expected invalid
results and 48 remain unsupported. Six cases from the attribute review
remain open. Signed beta.12 remains the release baseline. RC promotion
stays on hold.

### Single complex choice baseline

[PR 248](https://github.com/Fytala-Charles/Bosak.Schema/pull/248)
merged at 5d71b1f6cf34b691cd15aedb1fb8e7b6f07522ec.
The [single complex choice candidate](schema-rc-readiness/single-complex-choice/README.md)
correctly rejects the unqualified attributes in attMa001 in both sessions.
Of 196 cases, 86 match expected valid results, 59 match expected invalid
results and 51 remain unsupported. At this baseline the three omitted-type cases
still required separate work on implicit anySimpleType. Signed beta.12 remains
the release baseline. RC promotion stays on hold.

### Attribute review baseline

[PR 248](https://github.com/Fytala-Charles/Bosak.Schema/pull/248)
at 3fdad242097757ff6b1a1b5a68d4c7ef8f08c6aa is the baseline for the
[ten attribute cases](schema-rc-readiness/attribute-cases-review/README.md).
Both sessions agree on 630 observations across 74 schemas. At that revision all ten
originals remained unsupported. Only a sequence was needed to isolate
attMa001. The audit then had 144 matches and 52 unsupported cases.

### Local key baseline

[PR 247](https://github.com/Fytala-Charles/Bosak.Schema/pull/247)
merged at 2fee82d3c36713ddfaaa40a41951505573cca030.
The [local key candidate](schema-rc-readiness/local-key-scopes/README.md)
accepts idZ006 in both sessions. All eight identity cases now match.
Of 196 audit cases, 86 match expected valid results, 58 match expected
invalid results and 52 remain unsupported. The 22 keyless variants
retain their original outcomes. Signed beta.12 remains the release
baseline. RC promotion stays on hold.

### Local key review baseline

[PR 247](https://github.com/Fytala-Charles/Bosak.Schema/pull/247)
at eb473d66f3b3fa4dd964a916414ec74792d48fcf is the baseline for the
[idZ006 local key review](schema-rc-readiness/local-key-scope-review/README.md).
At that revision both sessions agreed on 2,500 observations across
100 schemas and the original remained unsupported.
The shallow control accepts 64 elements and refuses a projection of 65.

### Mixed row baseline

[PR 246](https://github.com/Fytala-Charles/Bosak.Schema/pull/246)
merged at 6806eb26e89542fbe8c21e3ac3b84a88ffee2ee1.
The [redefined mixed row candidate](schema-rc-readiness/redefined-mixed-key/README.md)
accepts idG019 in both sessions. Of 196 cases, 85 match expected valid
results, 58 match expected invalid results and 53 remain unsupported.
Only idZ006 remains open from the eight-case identity review. Signed
beta.12 remains the release baseline. RC promotion stays on hold.

### Redefinition review baseline

[PR 245](https://github.com/Fytala-Charles/Bosak.Schema/pull/245)
merged at a85a403f3de85794f62f710f44dcb0c94a6baf16.
[PR 246](https://github.com/Fytala-Charles/Bosak.Schema/pull/246)
at 7dac9034e873882750d9040d5409256c667be120 is the baseline for the
[idG019 review](schema-rc-readiness/redefined-key-review/README.md).
Both sessions agree on 1,680 observations across 120 schemas. All nine
compiled controls omit the key and cap the owner count at four. The
original was unsupported at that baseline.

### Imported uniqueness baseline

The [imported string unique candidate](schema-rc-readiness/imported-string-unique/README.md)
builds on [PR 245](https://github.com/Fytala-Charles/Bosak.Schema/pull/245)
and resolves idF029. Both sessions now match 84 expected valid and 58
expected invalid results. At that stage, 54 of 196 cases were unsupported, including
idG019 and idZ006 from the identity review. Signed beta.12 remains the
release baseline. RC promotion stays on hold.

### Import review baseline

The [imported uniqueness review](schema-rc-readiness/imported-unique-review/README.md)
uses [PR 245](https://github.com/Fytala-Charles/Bosak.Schema/pull/245)
at d89283666c3e6a70aa5b94eb94b15dca43d293f1. Both sessions agree on
352 observations across 32 schemas. The idF029 import, selector and
required global string reference need separate checks.
[PR 244](https://github.com/Fytala-Charles/Bosak.Schema/pull/244)
merged at b19fe6717af78d9900f2375d8de0c33c05032987.

### Nested reference baseline

The [nested qualified reference candidate](schema-rc-readiness/nested-qualified-keyref/README.md)
builds on [PR 244](https://github.com/Fytala-Charles/Bosak.Schema/pull/244)
at 14c7b4011d7ab15b3be5b0cc6ce3394c6a5b118c. Both sessions accept
idH030. Of 196 cases, 83 match expected valid results, 58 match expected
invalid results and 55 remain unsupported. Three reviewed identity cases
remained open at that stage (idZ006, idG019 and idF029). The signed beta.12 baseline
is unchanged and RC promotion stays on hold.

[PR 243](https://github.com/Fytala-Charles/Bosak.Schema/pull/243)
merged at 3a55622e3699cd18ee68f786b16ba0567fbc0e64.

### Row-key baseline

The [qualified row key candidate](schema-rc-readiness/qualified-row-keys/README.md)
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

The [scalar key reference candidate](schema-rc-readiness/scalar-keyref-child-axis/README.md)
resolves idL054 through a qualified child:: field. Of 196 cases, 81
match expected valid outcomes, 56 match expected invalid outcomes and
59 remain unsupported. Seven of the eight reviewed identity cases
remained open at this stage. Signed beta.12 remains the release baseline. RC promotion
stays on hold.

### Review baseline

The [identity constraint review](schema-rc-readiness/identity-constraint-review/README.md)
using the head of [PR 242](https://github.com/Fytala-Charles/Bosak.Schema/pull/242)
covers eight originals, 118 schema variants and 478 observations per session.
PR 242 built on [PR 241](https://github.com/Fytala-Charles/Bosak.Schema/pull/241).
Only idL054 reaches its expected verdict by shortening a single axis step.

The [repeated strict wildcard candidate](schema-rc-readiness/imported-repeated-wildcard/README.md)
builds on the attribute group extension at d1d0063a. Both sessions
accept wildG010. Across 196 cases, 80 match expected valid results,
56 match expected invalid results and 60 remain unsupported. The
candidate resolves all three cases from the
[three-case review](schema-rc-readiness/wildcard-attribute-group-review/README.md).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

### Earlier candidates

[PR 240](https://github.com/Fytala-Charles/Bosak.Schema/pull/240) merged
at 88b1578c7ac5f1a973b56248477218ce1db85c76. The
[attribute group extension candidate](schema-rc-readiness/attribute-group-extension/README.md)
resolves attgC025 and attgC026, bringing the audit to 79 expected valid,
56 expected invalid and 61 unsupported cases. The
[original controls](schema-rc-readiness/wildcard-attribute-group-review/README.md)
remain historical. The next candidate addresses wildG010.

The [strict singleton candidate](schema-rc-readiness/strict-singleton-wildcard/README.md)
resolves wildG021, wildG008, wildG036, wildH008 and addB037 in both
sessions. The [remaining 68 review](schema-rc-readiness/remaining-68-review/README.md)
identified these five standalone cases. That audit had 78 expected
valid results, 55 expected invalid results and 63 unsupported cases in
63 groups. No other frozen results changed. Signed beta.12 remains
the release baseline. RC promotion stays on hold.

[PR 239](https://github.com/Fytala-Charles/Bosak.Schema/pull/239) merged
[child wildcard processing](schema-rc-readiness/child-attribute-wildcards/README.md)
at 8198559c04fe24211134ac94bda0553ae548238e, resolving both
[xsd021 cases](schema-rc-readiness/xsd021-review/README.md).
[PR 238](https://github.com/Fytala-Charles/Bosak.Schema/pull/238)
merged [direct integer imports](schema-rc-readiness/imported-integer-attributes/README.md)
at c0e1bb0e9a2bc38b3a391c56135ba9ebfcb98adb.

[PR 236](https://github.com/Fytala-Charles/Bosak.Schema/pull/236) and
[PR 237](https://github.com/Fytala-Charles/Bosak.Schema/pull/237)
merged [numeric](schema-rc-readiness/numeric-message-cta/README.md)
and [string alternatives](schema-rc-readiness/string-switch-cta/README.md)
through 1ffc8e7e8d4d33656dd8a7c341b6796b54e149eb.

[PR 235](https://github.com/Fytala-Charles/Bosak.Schema/pull/235) merged
[even child counts](schema-rc-readiness/repeated-inner-count/README.md)
at ba61b71954533eb69976c3419f84587a55cdf7a1, resolving assert004 and
leaving 74 refusals across 71 groups.

[PR 234](https://github.com/Fytala-Charles/Bosak.Schema/pull/234) merged
[required local lax wildcards](schema-rc-readiness/local-lax-tail/README.md)
at cc547736b678061ec8c7804c2e19a235e54b54c3, resolving wild064 and leaving
76 refusals across 72 groups.

[PR 233](https://github.com/Fytala-Charles/Bosak.Schema/pull/233) merged
[scalar keys and references](schema-rc-readiness/scalar-references/README.md)
at 7c4ca2c774a29ca07c2124ffb2badc04c2619b70, resolving identitytestsuitetest001
and idL052 and leaving 78 refusals across 73 groups.

[PR 232](https://github.com/Fytala-Charles/Bosak.Schema/pull/232) merged
[sibling wildcard exclusions](schema-rc-readiness/sibling-wildcards/README.md)
at f1fe4b5ce6d3071927a4d95403e2ef3682e2eedd, resolving wild071 and
wild072 and leaving 81 refusals across 75 groups.

[PR 231](https://github.com/Fytala-Charles/Bosak.Schema/pull/231) merged
[singleton lax roots and typed choice groups](schema-rc-readiness/lax-imported-choice/README.md)
at 0963ba1207fdd484cca080a8dc74bb11875240a5, resolving pscontents00301m2
and targetns00101m2 and leaving 85 refusals across 77 groups.

[PR 230](https://github.com/Fytala-Charles/Bosak.Schema/pull/230) merged
[relative wildcard namespaces and duration keys](schema-rc-readiness/wildcard-duration-identity/README.md)
at e0b90836c5a92ed4da2bee7484c40ac5af6470fa, resolving nsconstraint00302m1
and zone301 and leaving 89 refusals across 79 groups.

[PR 229](https://github.com/Fytala-Charles/Bosak.Schema/pull/229) merged
[fixed integer groups](schema-rc-readiness/fixed-integer-attribute-group/README.md)
at f817f218d8b2ac7180503cc2068fcfc2a1feb689, resolving attgD035 and
attgD036 and leaving 93 refusals across 81 groups.

[PR 228](https://github.com/Fytala-Charles/Bosak.Schema/pull/228) merged
[nested typed choices](schema-rc-readiness/nested-typed-choice/README.md)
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

[Anonymous table selectors](schema-rc-readiness/anonymous-table-selector/README.md)
resolved idF028 and idF035 in PR 223, leaving 106 refusals across 93 groups.

[Unprefixed table selectors](schema-rc-readiness/unprefixed-table-selector/README.md)
resolved idF027 in PR 222, leaving 108 refusals across 95 groups.

[Qualified row field paths](schema-rc-readiness/qualified-row-field-paths/README.md)
resolved idL012, idL015, idL029, idL030 and idL038 in PR 221, leaving
109 refusals across 96 groups.

[Qualified row wildcard keys](schema-rc-readiness/qualified-row-wildcard-key/README.md)
resolved idL033 and idL037 in PR 220, leaving 114 refusals across 101 groups.

[Optional attribute uniqueness](schema-rc-readiness/optional-string-attribute-unique/README.md)
resolved idF001 in PR 219, leaving 116 refusals across 103 groups.

[String uniqueness](schema-rc-readiness/string-self-unique/README.md)
resolved idL001 and idL002 in PR 218, leaving 117 refusals across 104 groups.

[Nested required sequences](schema-rc-readiness/nested-required-sequences/README.md)
resolved mgN002 in PR 217, leaving 119 refusals across 106 groups.

[Single-member all groups](schema-rc-readiness/singleton-all-count/README.md)
resolved s3_4_6ii01 in PR 216, leaving 120 refusals across 107 groups.

[Single-branch choices](schema-rc-readiness/repeated-singleton-choice/README.md)
resolved mgJ023 in PR 215, leaving 121 refusals across 108 groups.

[PR 214](https://github.com/Fytala-Charles/Bosak.Schema/pull/214) merged
[namespaced integer content](schema-rc-readiness/namespaced-int-content/README.md)
at 29782922b35b289264f9425464f478357519f1b0. The [post-merge audit](schema-rc-readiness/after-214/README.md)
confirmed 48 expected valid and 26 expected invalid verdicts. Only the
derivationmethod00102m2 pair gained verdicts. The 122 remaining refusals
cover 109 groups. Namespace URI policy remains unchanged.

[PR 213](https://github.com/Fytala-Charles/Bosak.Schema/pull/213) merged
[optional singleton sequences](schema-rc-readiness/optional-singleton-sequence/README.md)
at fb22bdd8a2787c253e0b3aa676afe05a9e846150. The [post-merge audit](schema-rc-readiness/after-213/README.md)
confirmed 47 expected valid and 25 expected invalid verdicts. Only mgG007
and mgG008 gained verdicts. The 124 remaining refusals cover 110 groups.

[PR 212](https://github.com/Fytala-Charles/Bosak.Schema/pull/212) merged
[bounded simple content IDs](schema-rc-readiness/simple-content-id/README.md)
at 7cfb2efcfd4d8bae3ded2e82144b493ce7606a49. The [post-merge audit](schema-rc-readiness/after-212/README.md)
reproduced 46 expected valid and 24 expected invalid verdicts. The 126
remaining refusals cover 112 groups. Diagnostic copies leave these totals
unchanged.

Keep signed beta.12 as the baseline and RC promotion on hold.

PR 211 moved build and manual release actions to Node.js 24.
The [main build](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/50268736503)
passed with zero annotations. Release permissions and gates are unchanged.

The [0.57 optional group change](schema-rc-readiness/optional-group-attributes/README.md) is based on
439937583a9d6ef4506aee1682218177c763b0f4. Only general group admission
is included. Keep mixed inheritance and direct omission separate. The
published beta.12 package remains the baseline. RC promotion stays on hold.
All 34,832 source tests and 32,387 overlapping local package checks passed.
Only ctB111 and ctE007 gained expected valid verdicts in the frozen replay.

The [performance review](schema-rc-readiness/NATIVE-READ-REVIEW.md)
closes the current workload study. Retain the production implementation.
The scope review below classifies the 131 beta.12 refusals.

[Schema PR #206](https://github.com/Fytala-Charles/Bosak.Schema/pull/206)
merged the [ownership scans](ownership-scans/README.md) at 322348ab.
All 34,805 local tests and both CI runs passed. The [latency study](native-read-latency/README.md)
traces 94.39% of operation checks to live facts on the measured reads.
The [guard study](native-guard-study/README.md) traced 96.47% of repeat
live checks to six validations. Keep all six. All 528 interruptions
stopped delivery and fresh-document reads succeeded.

The [snapshot lock comparison](snapshot-lock/README.md) favors retaining
the current monitor. The typed lock cost more per isolated check in both
JIT configurations and public read results varied with tiering.

The [sustained price study](sustained-price/README.md) measured 1,536
documents. Amount and currency reads used at least 99.8% of measured native
time. Retain the existing XSLT example route. Service limits remain open.

The [two-field prototype](price-pair/README.md) saved about 15% of
calling-thread allocations with little timing change. All eight retries
refused while simulated withdrawal persisted. Keep separate public reads.

## Core advisor withdrawal rule merged

The [17 December readiness review](schema-rc-readiness/POST-512-READINESS.md) confirms signed-package compatibility. RC promotion remains on hold pending coverage and workload decisions.

The [scope audit](schema-rc-readiness/audit-scope/README.md) reconciles
131 unsupported instances across 117 groups with the beta.12 receipt.
The [diagnostic correction](schema-rc-readiness/omitted-types/CORRECTION.md)
distinguishes omitted attribute types from malformed QNames internally.
All 34,814 tests passed and the 1,597 public observations stayed unchanged.
At that checkpoint all four implicit-type gains were experimental. RC promotion stays on hold.

[Core PR #512](https://github.com/Fytala-Charles/Bosak/pull/512) merged into main at [2d0fae83](https://github.com/Fytala-Charles/Bosak/commit/2d0fae83352a1d065ec01a63b2fac89df76d37f7) on 17 December 2026. All six [post-merge checks](schema-rc-readiness/core-advisor-patch/main-512.json) passed. The [owner decision](schema-rc-readiness/CORE-ADVISOR-OWNER-DECISION.md) records the rule and test results. The merge added 156 regression cases and clarified documentation. Core 1.86.0 and Schema beta.12 remain the package baseline. Publication and RC promotion remain separate.

[Signed beta.12](schema-rc-readiness/BETA12-PUBLICATION.md) is the comparison baseline. Preparation 49840466992 used SDK 10.0.301 and publication 49850390717 shipped the reviewed package from `8430f069`. All 32,377 fresh package tests passed. All 13 signed replay outputs matched local qualification. The earlier preparation 49786432180 remains historical.

Keep RC promotion and feature expansion paused. The [XSLT comparison](schema-rc-readiness/xslt-beta12/README.md) reproduced all ten cases. Both native sessions refused a recursive choice accepted by the existing consumer. The [price assessment](schema-rc-readiness/price-beta12/README.md) requires no recursion and reproduced four consumer outcomes. The [typed-read profile](schema-rc-readiness/price-profile/README.md) traced repeated monitor entry to nested ownership and lifetime checks. The local [stored container experiment](schema-rc-readiness/price-guard-experiment/README.md) reduced median time for 48 reads by 42.6% with 2,082 matching Runtime passes per build. The [issuer review](schema-rc-readiness/price-guard-experiment/issuer-review/README.md) rejected this patch after three stale returns and five extra authority calls. A separate lock substitution passed 2,194 controls but showed inconsistent timing gains. Keep both patches out of production. The [consumer comparison](schema-rc-readiness/price-consumer/README.md) halved native time only when currency output could be omitted. XSLT binding had no consistent benefit. Confirm required fields and latency targets before further optimization. Preserve the signed package and the [original audit](schema-rc-readiness/audit-97/README.md). The [pair experiment](schema-rc-readiness/price-pair/README.md) reduced session entries without a consistent timing benefit. Keep separate reads. The unchanged signed control met neither proposed [two-field improvement target](schema-rc-readiness/price-targets/README.md). Production budgets remain open. The [sibling comparison](schema-rc-readiness/price-siblings/README.md) found 8,536 CheckFacts calls on a fresh two-field projection and 6,046 on a warmed owner at every tested size. The [read-order study](schema-rc-readiness/price-first-read/README.md) accounted for the difference with 1,245 extra CheckFacts calls on first access to each field. The [stage counts](schema-rc-readiness/price-stages/README.md) resolve all 1,245 extra calls. Cache installation contributes none. The [timing study](schema-rc-readiness/price-stage-time/README.md) found that shared validation and delivery dominated both rounds. Scalar first-read timing varied beyond the control tolerance. The [six-site review](schema-rc-readiness/price-validation/README.md) found 486 CheckFacts calls per stored validation. All 32 [revocation cases](schema-rc-readiness/price-revocation/README.md) refused public delivery. Late loss at transport reached the internal getter and stopped at final validation. The [site 6 study](schema-rc-readiness/price-final-validation/README.md) observed delivery in eight late wrapper revocations. Native beta.12 had no independent container revocation path in the reviewed predicates. The [public advisor review](schema-rc-readiness/price-advisor-contract/README.md) reproduced four late returns on signed Core with a custom advisor. All retries refused. The [draft delivery rule](schema-rc-readiness/price-advisor-proposal/README.md) permits completion or refusal for late withdrawal alone. All 32 diagnostic cases passed, including retries inside Run. The [156-case extension](schema-rc-readiness/price-advisor-sequences/README.md) observed no partial delivery in 92 list cases across both spellings. On 17 December the expanded replay matched the saved receipt. The [Core decision brief](schema-rc-readiness/CORE-ADVISOR-ADOPTION-DECISION.md) now links to the [owner decision and PR](schema-rc-readiness/CORE-ADVISOR-OWNER-DECISION.md). The [original Core patch](schema-rc-readiness/core-advisor-patch/README.md) carries the proposed XML remarks, guide and xUnit cases. Core merged the approved rule in [2d0fae83](https://github.com/Fytala-Charles/Bosak/commit/2d0fae83352a1d065ec01a63b2fac89df76d37f7). The published package baseline is unchanged.

## Pre-publication history

PR #202 pins the [frozen manifest checkout](schema-rc-readiness/BETA12-CHECKOUT.md) for reproducible consumer tests.

Local .98 on `feature/inline-lax-suffix` defers specialized pattern initialization. The [memory review](schema-rc-readiness/audit-97/profile/README.md) covers the branch based on `6219a44e48ff5279fec3a14b07264f39fb42d3fa`. All 34,803 source tests and 32,377 overlapping package tests pass. Both published cohorts and all 196 independent verdicts are unchanged. Keep new features paused through beta.12 qualification. The .98 package is for local comparison only.

## Independent review checkpoint

Follow-up 87 on `feature/inline-lax-suffix` uses unchanged unpublished package `0.56.0-beta.11.86` from `2d6c0516ac215d06a14ea1f5a855d2a635dc07be`. The 151 frozen instances now include the 36 Follow-up 73 cases at both dates. All 34,684 source tests and 32,259 overlapping package tests passed. Signed beta.11 and .86 each match four of 41 fresh instances. All other 37 are Unsupported. Start with strict date assertion facets, preserve both recorded contexts and record adoption evidence before semantic changes. [Follow-up 87 results](schema-rc-readiness/FOLLOWUP87.md)

## Repeated named string row checkpoint

Unpublished `0.56.0-beta.11.86` on `feature/inline-lax-suffix` uses base `839b64ab5e9758f38ef8b336ad791185db234b1a`. All 115 regression instances remain. The review matches 35 of 36 at the Unix epoch and all 36 at 1 January 2001 UTC. All 34,647 source tests and 32,222 overlapping package tests passed. Next review the 36 cases for regression coverage and select a fresh pinned sample. Retain both assessment dates and record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP86-ADOPTION.md#local-qualification)

## Integer keys on qualified rows checkpoint

Unpublished `0.56.0-beta.11.85` on `feature/inline-lax-suffix` uses base `cdd6c531c83258b45e01f395cb6c78075851602b`. All 115 regression instances remain. The review matches 34 of 36 at the Unix epoch and 35 at 1 January 2001 UTC. All 34,618 source tests and 32,193 overlapping package tests passed. Next isolate repeated named rows before handling the mixed local and global sequence and catalog extension in idH028. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP85-ADOPTION.md#local-qualification)

## String keys in either particle order checkpoint

Unpublished `0.56.0-beta.11.84` on `feature/inline-lax-suffix` uses base `d1d185ca120e00c97772d49eac148ccc06975975`. All 115 regression instances remain. The review matches 33 of 36 at the Unix epoch and 34 at 1 January 2001 UTC. All 34,593 source tests and 32,168 overlapping package tests passed. Next isolate finite numeric row keys before extending occurrence handling in addB047. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP84-ADOPTION.md#local-qualification)

## Mixed restrictions and derived all groups checkpoint

Unpublished `0.56.0-beta.11.83` on `feature/inline-lax-suffix` uses base `8e8030149efcb7ca78e57213f59af1e484bdd350`. All 115 regression instances remain. The review matches 32 of 36 at the Unix epoch and 33 at 1 January 2001 UTC. All 34,579 source tests and 32,154 overlapping package tests passed. Next isolate string keys and references in idK005. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP83-ADOPTION.md#local-qualification)

## Repeated sequences and derived suffix checkpoint

Unpublished `0.56.0-beta.11.82` on `feature/inline-lax-suffix` uses base `91b47c186741d8b34bed2d6036fd106033059b58`. All 115 regression instances remain. The 36-instance review matches 29 at the Unix epoch and 30 at 1 January 2001 UTC. Both open015 and open028 match in each context. All 34,545 source tests and 32,120 overlapping package tests passed. Next isolate mixed empty restrictions and default suffixes on derived xs:all groups. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP82-ADOPTION.md#local-qualification)

## Attribute presence and integer casts checkpoint

Unpublished `0.56.0-beta.11.81` on `feature/inline-lax-suffix` uses base `a2690d0b00b82670ecbb248f795bafbb6447ad71`. All 115 regression instances remain. The 36-instance review matches 27 at the Unix epoch and 28 at 1 January 2001 UTC. Both type alternative cases now match in each context. All 34,513 source tests and 32,088 overlapping package tests passed. Next review the repeated first base particle and derived suffix behavior in open015 and open028. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP81-ADOPTION.md#local-qualification)

## Assessment dates and attribute presence checkpoint

Unpublished `0.56.0-beta.11.80` on `feature/inline-lax-suffix` uses base `5f9f8ff9ab7597cc5d28abf4819e72e9fde3c74e`. All 115 regression instances remain. The 36-instance review matches 25 at the Unix epoch and 26 at 1 January 2001 UTC. Retain both contexts for d4_3_15ii11. All 34,477 source tests and 32,052 overlapping package tests passed. Next isolate mixed attribute-only owners and numeric cast comparisons. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP80-ADOPTION.md#local-qualification)

## Derived assertions and required skip wildcards checkpoint

Unpublished `0.56.0-beta.11.79` on `feature/inline-lax-suffix` uses base `5ca0fde47329aadc6549ead8e54fda2ac4406e40`. Derived assertions and required skip wildcards bring the 36-instance review to 24 matches, retaining all 115 frozen regression instances. All 34,444 source tests and 32,019 overlapping package tests passed. Next review the fixed Unix epoch context before qualifying current-date() and isolate simple-content attribute presence. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP79-ADOPTION.md#local-qualification)

## String and integer assertions checkpoint

Unpublished `0.56.0-beta.11.78` on `feature/inline-lax-suffix` uses base `28b9a96aa7d924e78df9802e152b58f3decdd052`. String and integer assertions bring the 36-instance review to 21 matches, retaining all 115 frozen regression instances. All 34,408 source tests and 31,983 overlapping package tests passed. Next review CompileFiniteSequenceAssertion for assert_010, then required skip wildcards for assert009. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP78-ADOPTION.md#local-qualification)

## Integer content and repeated type selection checkpoint

Unpublished `0.56.0-beta.11.77` on `feature/inline-lax-suffix` uses base `c04c4f56377394c89977e50e16367c2290242b46`. Integer content and repeated type selection bring the 36-instance review to 19 matches, retaining all 115 frozen regression instances. All 34,374 source tests and 31,949 overlapping package tests passed. Next review the decimal operand fallback for assert_011 and assert_004. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP77-ADOPTION.md#local-qualification)

## Temporal and chapter defaults checkpoint

Unpublished `0.56.0-beta.11.76` on `feature/inline-lax-suffix` uses base `f5882216f7de7c13fda13f01519d7349a4adf729`. Temporal and chapter defaults bring the 36-instance review to 17 matches, retaining all 115 frozen regression instances. All 34,343 source tests and 31,918 overlapping package tests passed. Next isolate attributes on xs:int extensions before unbounded repetition in assert_014 and alternative selection in typeAlternatives_002. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP76-ADOPTION.md#local-qualification)

## Cast and list assertion checkpoint

Unpublished `0.56.0-beta.11.75` on `feature/inline-lax-suffix` uses base `f3fd747a73b8c100e38b9d4b82357b2ee40a7169`. Cast namespaces and integer list uniqueness bring the 36-instance review to 13 matches, retaining all 115 regression instances. All 34,314 source tests and 31,889 overlapping package tests passed. Next investigate the explicit gYearMonth fallback in cta0014. For cta0009 isolate the single inherited selector owner, branch attributes and implicit fallback. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP75-ADOPTION.md#local-qualification)

## Wildcard and string assertion checkpoint

Unpublished `0.56.0-beta.11.74` on `feature/inline-lax-suffix` uses base `f61f43d5cbea5eee04b98ad057b0b0028165e17d`. Both sessions match all 115 frozen regressions and nine of 36 review instances after extending wildcard fields, inherited string assertions and repeated integer and date interleave. All 34,283 source tests and 31,858 overlapping package tests passed. Next isolate default namespace resolution for unprefixed cast targets in assert-simple003, then integer list uniqueness and extension metadata in assert-simple005. Record adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP74-ADOPTION.md#local-qualification)

## Independent review checkpoint

The review on base `2312ba937749d7fdd65cfdae3fad8c42cfc1f2e0` retains all 115 regression instances and adds 38 public checks. All 34,249 source tests and 31,824 overlapping exact-package tests passed. The unchanged .72 candidate matches two of 36 new instances and signed beta.11 matches one. Begin with idL060 and idL063 through both catalog and direct compilation. Preserve namespace distinctions and record immutable adoption evidence before changing semantics. [Independent review](schema-rc-readiness/FOLLOWUP73.md)

## Composite key checkpoint

Unpublished `0.56.0-beta.11.72` on `feature/inline-lax-suffix` uses base `51cfe7be0453bcaf2c9becced2712a791909ddd8`. Composite attribute keys and scoped decimal references complete the 37-case selection. All 34,211 source and 31,786 overlapping package tests passed. Retain the three samples for regression checks. Select a fresh, disjoint sample from the pinned W3C corpus and record the baseline against signed beta.11 and .72 before extending the profile. Record immutable adoption evidence before semantic changes. [Results and limits](schema-rc-readiness/FOLLOWUP72-ADOPTION.md#local-qualification)

## String reference checkpoint

Unpublished `0.56.0-beta.11.71` on `feature/inline-lax-suffix` uses base `63fde16f440d81b94f6cf116d5a8c38a564123be` with repeated simple content keys and wildcard reference fields. All 34,184 source and 31,759 overlapping package tests passed. The 37 original cases have 34 matches and three unsupported key references. Start with repeated attribute-only rows and composite keys in idH018. For id044, isolate the repeated choice and inner sequence before sharing declarations across independent scopes. Record immutable adoption evidence before semantic changes. Signed beta.11 remains the baseline. [Results and limits](schema-rc-readiness/FOLLOWUP71-ADOPTION.md#local-qualification)

## Numeric record checkpoint

Unpublished `0.56.0-beta.11.70` on `feature/inline-lax-suffix` uses base `5193e07fd00f0ed1352091558590016430d53d8c` with numeric alternatives and nested attribute records. All 34,152 source and 31,727 overlapping package tests passed. The 37 original cases have 30 matches and seven unsupported key references. Start with repeated simple content and parent references in idconstrdefs00204m. Investigate descendant selectors and wildcard field cardinality in idL059 and idL062 separately. Record immutable adoption evidence before semantic changes. Signed beta.11 remains the baseline. [Results and limits](schema-rc-readiness/FOLLOWUP70-ADOPTION.md#local-qualification)

## Integer record checkpoint

Unpublished `0.56.0-beta.11.69` on `feature/inline-lax-suffix` uses base `e5476934a8f1e225ee6d81a802105bcaca7530d6` with integer record extensions and conditional equality assertions. All 34,122 source and 31,697 overlapping package tests passed. The 37 original cases have 29 matches and eight unsupported outcomes. Investigate explicit anySimpleType on local attributes and nested repetition separately before range selection in s3_12ii02. Record immutable adoption evidence before semantic changes. Signed beta.11 remains the baseline. [Results and limits](schema-rc-readiness/FOLLOWUP69-ADOPTION.md#local-qualification)

## Floating alternative checkpoint

Unpublished `0.56.0-beta.11.68` on `feature/inline-lax-suffix` uses base `131c3457349480cc34582b928deadbaacf88aabc` with unconstrained anySimpleType and named floating restrictions. All 34,097 source and 31,672 overlapping package tests passed. The 37 original cases have 28 matches and nine unsupported outcomes. Investigate direct named extension of the polygon base before alternatives and assertions. Test unbounded occurrences separately. Record immutable adoption evidence before semantic changes. Signed beta.11 remains the baseline. [Results and limits](schema-rc-readiness/FOLLOWUP68-ADOPTION.md#local-qualification)

## Repeated record checkpoint

Unpublished `0.56.0-beta.11.67` on `feature/inline-lax-suffix` uses base `c91ad62bee22318cd0bd8a0502a8291cb495a808` with repeated records and inline extension selection. All 34,076 source and 31,653 overlapping package tests passed. The 37 original cases have 27 matches and 10 unsupported outcomes. Investigate anySimpleType assessment and simple content extension separately before adding s3_12v04 selection. Record immutable adoption evidence before semantic changes. Signed beta.11 remains the baseline. [Results and limits](schema-rc-readiness/FOLLOWUP67-ADOPTION.md#local-qualification)

## Nested integer group checkpoint

Unpublished `0.56.0-beta.11.66` on `feature/inline-lax-suffix` uses base `58de9025902c38e5fbee393beff23f09bd0818f7` with nested integer groups and default suffix projection. All 34,050 source and 31,627 overlapping package tests passed. The 37 original cases have 25 matches and 12 unsupported outcomes. Investigate bounded inline extensions in cta0008 independently from unbounded occurrences. For s3_12v04, isolate the anySimpleType base first. Record immutable adoption evidence before semantic changes. Signed beta.11 remains the baseline. [Results and limits](schema-rc-readiness/FOLLOWUP66-ADOPTION.md#local-qualification)

## Suffix inheritance checkpoint

Unpublished `0.56.0-beta.11.65` on `feature/inline-lax-suffix` uses base `c134c5f586d0b6893ffa5a09c09f883c29e90c1d` with suffix inheritance and nested wildcard changes. All 34,032 source and 31,609 overlapping package tests passed. The 37 original cases have 24 matches and 13 unsupported outcomes. Investigate nested all support separately from default suffix projection using the s3_4_1ii01 controls. Record immutable adoption evidence before semantic changes. Signed beta.11 remains the baseline. [Results and limits](schema-rc-readiness/FOLLOWUP65-ADOPTION.md#local-qualification)

## Recursive group and union checkpoint

Unpublished `0.56.0-beta.11.64` on `feature/inline-lax-suffix` uses base `ac407b8c301ee99f35f76e85baac0e16ba014aa2` with recursive group, temporal assertion and interleave changes. All 34,011 source and 31,588 overlapping package tests passed. The 37 original cases now have 20 matches and 17 unsupported outcomes. Investigate inherited suffix placement in open027, nested all extension in s3_4_1v07 and explicit suffix precedence in s3_4_1ii03. Record immutable adoption evidence before semantic changes. Signed beta.11 remains the baseline. [Results and limits](schema-rc-readiness/FOLLOWUP64-ADOPTION.md#local-qualification)

## Integer and attribute checkpoint

Unpublished `0.56.0-beta.11.63` on `feature/inline-lax-suffix` uses base `baa11164e55ad636d734e64de71210f367a00263` with integer, attribute and Boolean selection changes. All 33,974 source and 31,551 overlapping package tests passed. The original 37 cases now have 15 matches and 22 unsupported outcomes. Preserve the direct integer exclusion in M2C3-58. Investigate recursive group replacement in over007, then union assertions in assert-simple006 and interleave on all in open008. Record immutable adoption evidence before semantic changes. Signed beta.11 remains the baseline. [Results and limits](schema-rc-readiness/FOLLOWUP63-ADOPTION.md#local-qualification)

## Date and float checkpoint

Unpublished `0.56.0-beta.11.62` on `feature/inline-lax-suffix` uses base `0d14c1d15d95ecc3797d1971156a35ef735b55ff` with local date, string and alternative changes. All 33,942 source and 31,519 overlapping package tests passed. The independent selection now has ten matches and 27 unsupported cases. Preserve the 37 original inputs. Investigate the parent comparison in assert_013 before addressing over005 and vc_007. Record immutable adoption evidence before semantic changes. Signed beta.11 remains the baseline. [Results and limits](schema-rc-readiness/FOLLOWUP62.md)

## Independent sample checkpoint

Unpublished `0.56.0-beta.11.61` on `feature/inline-lax-suffix` uses base `f1c38792f11624bd0542031209214ba47e1b46b5` with test and evidence changes only. All 33,911 source tests and 31,488 overlapping package tests passed. Both regression suites are green. Keep all 37 new cases frozen. Investigate the over010 date assertion pair first and record specification pins before implementation. Signed beta.11 remains the baseline. [Sample and release review](schema-rc-readiness/FOLLOWUP61.md)

## Mixed group checkpoint

Unpublished `0.56.0-beta.11.60` on `feature/inline-lax-suffix` uses base `2abdacdf0f61cddf5706c722dbf1cd36424b5ec7` plus the mixed group changes. Both sessions match all 43 original cases. All 33,867 source tests and 31,444 overlapping package tests passed. Local release workflow checks passed. Preserve the independent sample as a regression set and select new cases before drawing wider conclusions. Signed beta.11 remains the publication baseline. [Scope and evidence](schema-rc-readiness/MIXED-GROUP-ADOPTION.md)

## Recursive ID checkpoint

Local unpublished `0.56.0-beta.11.59` on `feature/inline-lax-suffix` uses base `9145d6f47c818625756cb52e323e0ff977322fac` plus local .53 through .58 changes. All 33,833 source and 31,411 overlapping package tests passed. Both over008 inputs match. Review the mixed choice and implicit role type in the reduced over030 schemas separately from the XML import and model groups. [Scope and evidence](schema-rc-readiness/RECURSIVE-ID-ADOPTION.md)

## Imported field checkpoint

Local unpublished `0.56.0-beta.11.58` on `feature/inline-lax-suffix` uses base `9145d6f47c818625756cb52e323e0ff977322fac` plus local .53 through .57 changes. All 33,812 source and 31,391 overlapping package tests passed. Both over029 inputs match. Next review the required ID, XML space attribute and partial owner types on the existing recursive sequence route for over008. [Scope and evidence](schema-rc-readiness/IMPORTED-OVERRIDE-ADOPTION.md)

## Repeated identity checkpoint

Local unpublished `0.56.0-beta.11.57` on `feature/inline-lax-suffix` uses base `9145d6f47c818625756cb52e323e0ff977322fac` plus local .53 through .56 changes. All 33,790 source and 31,370 overlapping package tests passed. Both addB050 and idZ007 match on the two sessions. Next isolate replacement type validation and imported element and attribute bindings in over029. [Scope and evidence](schema-rc-readiness/REPEATED-IDENTITY-ADOPTION.md)

## XML defaults checkpoint

Local unpublished `0.56.0-beta.11.56` on `feature/inline-lax-suffix` uses base `9145d6f47c818625756cb52e323e0ff977322fac` plus local .53 through .55 changes. All 33,763 source and 31,343 overlapping package tests passed. Both open044 and open045 pairs now match. Review the repeated A and B particle limits and nested key scope in addB050 next. [Scope and evidence](schema-rc-readiness/XML-DEFAULT-ADOPTION.md)

## Assertion metadata checkpoint

Local unpublished `0.56.0-beta.11.55` on `feature/inline-lax-suffix` uses base `9145d6f47c818625756cb52e323e0ff977322fac` plus the local .53 and .54 changes. All 33,746 source and 31,327 overlapping package tests passed. The vc_001 pair now matches. Next isolate xml:lang assessment under explicit child wildcards before carrying default groups across override and redefine. [Scope and evidence](schema-rc-readiness/ASSERTION-METADATA-ADOPTION.md)

## Scalar reference checkpoint

Local unpublished `0.56.0-beta.11.54` on `feature/inline-lax-suffix` uses base `9145d6f47c818625756cb52e323e0ff977322fac` plus the local .53 date assertion changes. All 33,737 source and 31,318 overlapping package tests passed. Both facades match name00505m1 and zone302. Review versioning namespace rules for vc_001 and XML attribute handling in open045. [Scope and evidence](schema-rc-readiness/SELF-REFERENCE-ADOPTION.md)

## Date assertion checkpoint

Local unpublished `0.56.0-beta.11.53` on `feature/inline-lax-suffix` uses base `9145d6f47c818625756cb52e323e0ff977322fac`. All 33,721 source and 31,302 overlapping package tests passed. Both facades match assert-simple007, assert-simple008 and assert_033. Review scalar self keys in name00505m1 next. [Scope and evidence](schema-rc-readiness/DATE-ASSERTION-ADOPTION.md)

## Date override checkpoint

Local unpublished `0.56.0-beta.11.52` on `feature/inline-lax-suffix` uses base `969478bbc6da9e72a95d8e02ee61517fe4454711`. All 33,700 source and 31,284 overlapping package tests passed. Both facades match over018, over019 and over023. Review the date assertion controls and union member selection next. [Scope and evidence](schema-rc-readiness/DATE-OVERRIDE-ADOPTION.md)

## Sequence budget checkpoint

Local unpublished `0.56.0-beta.11.51` on `feature/inline-lax-suffix` uses base `980fcb37d19596108d1b0175a6f88eef97afbc20`. All 33,689 source and 31,273 overlapping package tests passed. Both facades now match open035 and the two timezone union originals. Review built-in element type references in over018 next. [Scope and evidence](schema-rc-readiness/SEQUENCE-BUDGET-ADOPTION.md)

## Standalone catalog checkpoint

Local unpublished `0.56.0-beta.11.50` on `feature/inline-lax-suffix` uses base `fdae422c30020be2e50ba79669d2cb303bb1c7cf`. All 33,677 source and 31,261 overlapping package tests passed. Both facades now match open201, open202 and s3_4_2_4ii11 through closed catalogs. Review unbounded repetitions in open035 and the timezone unions next. [Scope and evidence](schema-rc-readiness/LOCAL-DEFAULT-ADOPTION.md)

## Delivery review baseline

Local unpublished `0.56.0-beta.11.49` on `feature/inline-lax-suffix` uses base `1ce448f2b1cee9f87d4a376d944edef2f665bb55` plus the uncommitted changes. All 33,670 source and 31,254 overlapping package tests passed, including the 35-case gate and input check. The new sample matches 10 of 43. Investigate catalog assembly for open201 and open202 next. [Delivery review](schema-rc-readiness/DELIVERY49.md)

## Previous delivery candidate

The local s3_12v09 candidate on `feature/inline-lax-suffix` builds on `1ce448f2b1cee9f87d4a376d944edef2f665bb55` and the uncommitted vc008, wild074, s3_12v01 and s3_12v07 changes. Both facades match all 35 broader cases. All 33,634 source and 31,218 overlapping consumer tests passed with local unpublished package `0.56.0-beta.11.48`. All 58 input paths match the frozen manifest. The earlier sample remains at 747 of 748 with the documented notation discrepancy. Preserve the completed cohort and review the cumulative changes before delivery. [Scope and qualification](schema-rc-readiness/S3-12V09-ADOPTION.md)

## Earlier checkpoints

The local s3_12v07 candidate on `feature/inline-lax-suffix` builds on `1ce448f2b1cee9f87d4a376d944edef2f665bb55` and the uncommitted vc008, wild074 and s3_12v01 changes. Both facades now match 34 of 35 broader cases. All 33,605 source and 31,189 overlapping consumer tests passed with local unpublished package `0.56.0-beta.11.47`. Next, qualify the named mixed address base and its optional lax wildcard in s3_12v09. [Qualification and address probes](schema-rc-readiness/S3-12V07-ADOPTION.md)

The local s3_12v01 candidate on `feature/inline-lax-suffix` builds on `1ce448f2b1cee9f87d4a376d944edef2f665bb55` and the uncommitted vc008 and wild074 changes. The original instance now matches through both compilation routes and facades. All 33,580 source and 31,164 overlapping consumer tests passed with local unpublished package `0.56.0-beta.11.46`. The broader sample matches 33 of 35. Next, isolate explicit xs:anySimpleType attributes and their inheritance in s3_12v07. [Qualification and remaining cases](schema-rc-readiness/S3-12V01-ADOPTION.md)

The local wild074 candidate on `feature/inline-lax-suffix` builds on `1ce448f2b1cee9f87d4a376d944edef2f665bb55` and the uncommitted vc008 changes. Both original wild074 instances match through both compilation routes and facades. The broader sample now matches 32 of 35. All 33,563 source tests and 31,147 overlapping consumer tests passed with local unpublished package `0.56.0-beta.11.45`. Next, isolate the mixed title base in s3_12v01. [Scope and evidence](schema-rc-readiness/WILD074-SIBLING-ADOPTION.md)

On `feature/inline-lax-suffix` at base `1ce448f2b1cee9f87d4a376d944edef2f665bb55`, the local candidate assesses both original vc008 instances through direct and closed-catalog compilation. All 33,545 source and 31,129 overlapping package tests passed. The local package is unpublished. The broader sample now matches 30 of 35. Next, isolate default interleave with skip for the named wild074 sequence before implementing sibling exclusions. [Comparison evidence](schema-rc-readiness/VC008-COMPARISON-ADOPTION.md) and [remaining cases](schema-rc-readiness/WILD074-GAP-REVIEW.md).

The vc008 availability preflight was pushed as `7d2a8c84e17a38efd7a75bcb459985119da32961`. On branch `feature/inline-lax-suffix`, both compilation routes now handle empty availability lists. All 33,534 source tests and 31,118 overlapping consumer tests passed against the source and unpublished package `0.56.0-beta.11.43`, respectively. Both original `vc008` instances still return Unsupported at assertion compilation. Next, qualify `@x > 300` on the required untyped attribute, including 300 and an unconvertible value. [Scope and evidence](schema-rc-readiness/VC008-EMPTY-AVAILABILITY-ADOPTION.md)

The broader review and QName preflight were pushed as `cf9df572e31748f1546ee67193850685ea6bf8a2`. The local implementation assesses the original s3_4_1ii04 negative case with its exact QName exclusion. Next, isolate default-open-content preprocessing in s3_4_1ii02. [Scope and evidence](schema-rc-readiness/S3-4-1II04-OPEN-QNAME-ADOPTION.md)

The original wild082 checkpoint was pushed as `a4984d8952590807ada17d9e80580ce1ad331eb9`. The local broader review reproduced the 24-of-35 report and isolated the leading s3_4_1ii04 QName exclusion. [Review and preflight](schema-rc-readiness/S3-4-1II04-OPEN-QNAME-PREFLIGHT.md)

The wild082 typed-global checkpoint was pushed as `ead2d481b4381fc830e36430f0df39bacbe6a58f`. The local implementation admits the original and rejects inconsistent overlap tables. Next, review the 11 remaining broader-sample gaps. [Scope and evidence](schema-rc-readiness/WILD082-ALTERNATIVE-TABLE-ADOPTION.md)

The wild082 typed-prefix checkpoint was pushed as `a019a63c819392f47dc3fdf1a81183bf2cc7f58c`. The local implementation qualifies typed global dispatch with both alternative tables removed. The next slice is local and global table selection and equivalence at the wildcard overlap. [Scope and evidence](schema-rc-readiness/WILD082-TYPED-GLOBAL-ADOPTION.md)

The wild082 strict-local checkpoint was pushed as `7ac6f96ad9a7e3782cc08eedd9edca01c79a2579`. The local implementation qualifies the original typed local prefix. The table-free typed global control reaches the wildcard dispatch refusal. [Scope and evidence](schema-rc-readiness/WILD082-TYPED-PREFIX-ADOPTION.md)

The wild082 lookup and table preflight was pushed as `b746481ca76774627d785f87ae308298963d822b`. The local implementation qualifies strict ##local lookup with implicit anyType declarations. The original advances to the typed-prefix guard. [Scope and evidence](schema-rc-readiness/WILD082-STRICT-LOCAL-ADOPTION.md)

The original cta0013 checkpoint was pushed as `3e9f23772186c5869c2fcf5a69de34ac8440063f`. The local wild082 preflight isolated ##local lookup, typed declaration admission, and local/global table comparison. [Preflight](schema-rc-readiness/WILD082-LOOKUP-TABLE-PREFLIGHT.md)

The two-level cta0013 preflight was pushed as `b53a48936bcb48c105a3d72cad5ac671b253d4b2`. The local implementation admits both original cases and verifies the shared 16-chapter limit. Next, isolate the remaining wild082 requirements. [Scope and evidence](schema-rc-readiness/CTA0013-UNBOUNDED-ADOPTION.md)

The finite cta0013 inheritance checkpoint was pushed as `29acc0edc90c29e04d74d074aa30c02733b58e42`. The local preflight isolates both unbounded occurrence refusals and the combined 16-chapter capacity. [Preflight](schema-rc-readiness/CTA0013-UNBOUNDED-PREFLIGHT.md)

The inline chapter checkpoint was pushed as `250287cf7357016d67cc02a70e6c4b7e58653633`. The local implementation qualifies inherited chapter selection on both finite references, including the original non-inheritable intervening use. Next, isolate the two unbounded references and their combined budget. [Scope and evidence](schema-rc-readiness/CTA0013-INHERITANCE-ADOPTION.md)

The cta0013 reference preflight was pushed as `33651279543fa965d56db09022c4b0e43c50cc3c`. The local implementation supports both original inline chapter types and the explicit error default on finite references. Next, qualify the original ancestor attribute uses. [Scope and evidence](schema-rc-readiness/CTA0013-INLINE-ALTERNATIVE-ADOPTION.md)

The original cta0015 checkpoint was pushed as `9c9ddbebc2622a02d65aa60611bdcb31fd0fe71a`. The local cta0013 preflight isolated its inline chapter table, omitted attribute types, inheritance flags and independently unbounded references. [Preflight](schema-rc-readiness/CTA0013-REFERENCE-ALTERNATIVE-PREFLIGHT.md)

The unbounded cta0015 preflight was pushed as `e16c6d48c95ac6a53dbb5e1bce00ba60c9c3be0f`. The local implementation admits both original cases and enforces the 16-event assessment limit. Next, isolate the remaining cta0013 reference and alternative requirements. [Scope and evidence](schema-rc-readiness/CTA0015-UNBOUNDED-ADOPTION.md)

The finite cta0015 inheritance checkpoint was pushed as `013dd80b30db8c249980c2cdf175e1bbb437eb12`. The local unbounded-reference preflight confirmed the 16-event boundary with the original alternative table, and the unchanged schema reaches the reference occurrence guard. [Preflight](schema-rc-readiness/CTA0015-UNBOUNDED-PREFLIGHT.md)

The isolated branch `feature/inline-lax-suffix` starts from upstream Schema main `89ada6988ed4a34bd1335900d9218a8f22d8a979`. It reuses the bounded nested sequence and suffix evaluator for the unchanged `open001` pair. Both native facades match both originals on direct and catalog compilation. The candidate is local and awaiting source review. [Scope and evidence](schema-rc-readiness/INLINE-LAX-SUFFIX-ADOPTION.md)

The same branch now follows the `open009` preflight with bounded inline `all` counts and explicit and document-default suffix support. Both facades match both unchanged originals on direct and closed-catalog compilation. The two slices are local. [Preflight](schema-rc-readiness/OPEN009-PREFLIGHT.md) · [Adoption and verification](schema-rc-readiness/OPEN009-ADOPTION.md)

The local suffix review found no blocking regression in the exercised scope. The subsequent `open006` slice reuses explicit interleave assessment after projecting a bounded source-document default, and `open016` preserves closed date simple content with an implicit attribute. Both original pairs match through both facades and compilation routes. [Review and follow-up replay](schema-rc-readiness/INLINE-SUFFIX-FOLLOW-UP.md) · [Interleave adoption](schema-rc-readiness/OPEN006-ADOPTION.md) · [Date adoption](schema-rc-readiness/OPEN016-ADOPTION.md)

The local `assert012` candidate qualifies the empty-owner implicit attribute pair and the bounded integer division assertion. Both facades match the unchanged negative fixture on both compilation routes. [Preflight and replay](schema-rc-readiness/ASSERT012-PREFLIGHT.md) · [Adoption](schema-rc-readiness/ASSERT012-ADOPTION.md)

The local `assert012` review passed 15 focused package tests. Both facades agreed on 76 follow-up observations. The subsequent `assert016` candidate qualifies the restricted date owner, repeated reference and assertion context. The cumulative checkpoint was committed and pushed as `b910b05ffa9ac56866d5cab061a5a5d983f35ad3` on `feature/inline-lax-suffix`. [Review and ranked evidence](schema-rc-readiness/ASSERTION-CTA-FOLLOW-UP.md) · [Date assertion adoption](schema-rc-readiness/ASSERT016-ADOPTION.md)

The local `assert005` preflight found agreement across 74 observations. The first slice qualifies finite bounds on the original singleton inner sequence. The following slice qualifies the implicit attributes and the repeated outer reference independently. Both originals still require the assertion forms. [Preflight](schema-rc-readiness/ASSERT005-PREFLIGHT.md) · [Local inner sequence scope](schema-rc-readiness/ASSERT005-INNER-SEQUENCE-ADOPTION.md) · [Attribute and outer reference scope](schema-rc-readiness/ASSERT005-INNER-ATTRIBUTES-OUTER-ADOPTION.md)

The assertion preflight reproduced the original outcomes using Core XPath on 16 detached owners. The negative original fails the preceding assertion only in its third owner. Both bounded assertion forms now qualify in local native Schema, including both unchanged original instances. [Assertion preflight and replay](schema-rc-readiness/ASSERT005-ASSERTION-PREFLIGHT.md) · [Local adoption](schema-rc-readiness/ASSERT005-ASSERTION-ADOPTION.md)

The local `assert005` review passed 27 focused package tests and replayed 70 observations with agreement across both facades. The finite `d4_3_15v10` restriction now applies base and derived assertions independently. The finite checkpoint was pushed as `602b2d5404e685f532a55eb78a26c9af696f5a13`. The unbounded preflight confirmed the 16-child limit on the scalar control and isolated the original anyType compile refusal. [Preflight](schema-rc-readiness/D4-3-15V10-UNBOUNDED-PREFLIGHT.md) The preflight was pushed as `937045e381cc3d9d2fb454097dcddaa60d991da8`. The local implementation admits the original fixture while enforcing the occurrence and value-state limits. The implementation was pushed as `ab0368fe2dd9ad52508c98a78e14c752f8fd630c`. The `cta0015` preflight was pushed as `29411965dcbb7306ea30a88d3c80b7de773c3fe4`. The omitted-type checkpoint was pushed as `e63dd7591a452ad4be4f1c7510fc570ce17a41ff`. The local candidate qualifies inheritance and temporal selection on the finite chain. The original cases now stop at the unbounded event reference. [Scope and evidence](schema-rc-readiness/CTA0015-INHERITANCE-ADOPTION.md) [Scope and evidence](schema-rc-readiness/CTA0015-IMPLICIT-ATTRIBUTE-ADOPTION.md) [Scope and evidence](schema-rc-readiness/D4-3-15V10-UNBOUNDED-ADOPTION.md) [Scope and evidence](schema-rc-readiness/D4-3-15V10-FINITE-ADOPTION.md) [Review and ranked evidence](schema-rc-readiness/ASSERT005-FOLLOW-UP.md)

The isolated local attribute-key candidate now rejects the original idG009 instance for its missing attribute. The source matches 56/79 gap-focused cases and preserves all earlier outcomes. The signed beta.10 publication baseline remains a separate package checkpoint. [Source replay](schema-rc-readiness/LOCAL-ATTRIBUTE-KEY-RC-REPLAY.json)

NuGet published the exact sealed 0.56.0-beta.10 package in run 48327076877. Repository signature, reviewed entries, loaded DLL and all nine Core payloads verify. The signed package reproduces 747/748 earlier and 55/79 gap-focused outcomes. [Publication receipt](schema-rc-readiness/BETA10-PUBLICATION.json)

The exact unpublished 0.56.0-beta.10.local.2 package reproduces 55/79 gap-focused and 747/748 earlier matches. Both facade replays agree, the public API matches signed beta.9, and the original invoice workflow passes. Next review accepted source and controller pins for hosted preparation. [Package qualification](schema-rc-readiness/BETA10-LOCAL2-QUALIFICATION.md)

The scalar self-key candidate admits idL053 and idL055. The exact local 0.56.0-beta.10.local.1 package replays at 747/748 earlier and 51/79 gap-focused matches through both native facades. Next preflight the thirteen assembly refusals sharing the identity-path prefix diagnostic. [Package checkpoint](schema-rc-readiness/BETA10-LOCAL-QUALIFICATION.md)

The idL053 and idL055 preflight isolates the root constraint shape and three occurrence-budget guards. The next implementation should share the row and scalar key budget, then bind the self-key and direct or descendant reference field. [Preflight](schema-rc-readiness/SCALAR-SELF-KEY-PREFLIGHT.md)

The [current XSD 1.1 conformance status](SPECIFICATION_COVERAGE.md#current-conformance-status-14-december-2026) records the signed beta.9 baseline, development replay and remaining gaps. Next preflight idL053 and idL055.

The idH019 preflight is 671b981e. Its unchanged catalog and original instance now match through both native facades. The frozen replay reaches 49 matches in 79 cases. Only idH019 changed outcome. [Adoption and replay](schema-rc-readiness/IDENTITY-TUPLE-ADOPTION.md)

## Suffix instance-type refusal ordering - 28 November 2026

Development 0.54 qualifies correct Unsupported classification for excluded suffix xsi:type before global declaration lookup. All 31,387 source tests (2,226 internal / 29,161 public) and 29,161 overlapping exact-package checks pass. All 31,378 prior names and original fixture bytes remain. 3 authored contracts through both facades plus 3 native proofs add 9 checks. Historical reconciliations: 0 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](suffix-instance-type-refusal/README.md). Earlier entries remain historical.

## Exact upstream dependency closure recovered - 28 November 2026

Recovered the exact upstream dependency closure at 7bc3365c652a322f3d762021b3879eb92dae7e30: 14 original schema files (eight roots plus six dependencies), three original license/notice files and separately hash-recorded linked W3C license text. Git blob SHA1 and SHA256 provenance verify every imported file. One referenced Japanese path is absent at that pin and one import has no original location; neither is guessed. Through both qualified 0.54 facades, all 11 original cases remain Unsupported with recovered catalogs, as in root-only controls; there are zero mismatches or harness errors. Four roots expose chameleon restrictions, one assembles then reaches a version-controlled future facet, one retains the defaultAttributes assembly gap and two retain relative namespace restrictions. Production implementation/API/Core/version/controller are unchanged by this recovery. Full source 31,378 / package 29,155 qualification is reused from the preceding production suffix delivery, not rerun locally here. [Recovery and next contracts](catalog-dependency-recovery/README.md). Earlier entries remain historical.

## Bounded strict suffix open content - 28 November 2026

Development 0.54 qualifies bounded explicit strict suffix open content on original inline root finite atomic sequences. All 31,378 source tests (2,223 internal / 29,155 public) and 29,155 overlapping exact-package checks pass. All 31,260 prior names and original fixture bytes remain. 54 authored contracts through both facades plus 10 native proofs add 118 checks. Historical reconciliations: 0 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](strict-suffix-open-content/README.md). Earlier entries remain historical.

## Strict suffix feasibility and frozen catalog preflight - 28 November 2026

Strict suffix feasibility passes 31,355 isolated source checks: 2,222 internal and 29,133 facade checks. All 31,260 prior names pass without expectation changes; 43 contracts through both facades plus nine native proofs add 95 experimental checks. API 55/663 and nine signed Core 1.86.0 payloads match. All ten unchanged original open-content cases remain Unsupported in production and experiment. Catalog preflight checks eight original roots / 11 case IDs against 687 distinct frozen schema paths through both unchanged production facades; all originals remain Unsupported. Separate included-dependency controls pass and missing-dependency controls refuse. No production source/test/API/Core/version/controller or publication change. [Evidence and next contract](suffix-catalog-feasibility/README.md). Earlier entries remain historical.

## Default-group batch coverage and readiness - 28 November 2026

Development 0.53 remains unpublished. Fresh unchanged-input runs give pilot 21 matches, structural 75 matches / 54 Unsupported and datatype 584 matches / 14 Unsupported, with zero mismatches or harness errors. All 68 remaining original refusals across 53 schema byte sequences are freshly diagnosed: 67 at compile time and 1 at assessment. Full source 31,260 and overlapping package 29,047 qualification are reused from the immediately preceding simple-content delivery, not new full-suite runs. The exact Schema binary and nine signed Core 1.86.0 payloads are freshly checked, and both invoice facades pass. No semantic, product/test/API/Core/version or publication change. Samples are not a normative specification denominator. [Audit and next contracts](default-batch-readiness/README.md). Earlier entries remain historical.

## Default groups on existing noninteger simple-content extensions - 28 November 2026

Development 0.53 qualifies original default-attribute groups on existing noninteger source simple-content extensions, preserving governing complex and actual content identities. All 31,260 source tests (2,213 internal / 29,047 public) and 29,047 overlapping exact-package checks pass. All 31,008 prior names and original fixture bytes remain. 120 authored contracts through both facades plus 12 native proofs add 252 checks. Historical reconciliations: 2 public / 1 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](simple-content-default-groups/README.md). Earlier entries remain historical.

## Default groups on bounded all and choice owners - 28 November 2026

Development 0.52 qualifies original schema default-attribute groups on existing bounded all/choice complex owners without changing model recognition. All 31,008 source tests (2,201 internal / 28,807 public) and 28,807 overlapping exact-package checks pass. All 30,798 prior names and original fixture bytes remain. 98 authored contracts through both facades plus 14 native proofs add 210 checks. Historical reconciliations: 4 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](all-choice-default-groups/README.md). Earlier entries remain historical.

## Closed attributes after a bounded default-group opt-out - 28 November 2026

Development 0.51 qualifies ordinary undeclared-attribute validity on existing empty/finite-sequence complex owners that explicitly opt out of schema defaults, declare no attribute uses and have no wildcard. All 30,798 source tests (2,187 internal / 28,611 public) and 28,611 overlapping exact-package checks pass. All 30,597 prior names and original fixture bytes remain. 96 authored contracts through both facades plus 9 native proofs add 201 checks. Historical reconciliations: 24 public / 1 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](default-optout-attributes/README.md). Earlier entries remain historical.

## Schema default-attribute groups - 28 November 2026

Development 0.50 qualifies schema default-attribute groups on existing empty and finite element-only sequence complex owners. Each source type independently applies original group uses unless explicitly opted out. No instance attributes are inserted. All 30,597 source tests (2,178 internal / 28,419 public) and 28,419 overlapping exact-package checks pass. All 30,298 prior names and original fixture bytes remain; 140 authored contracts through both facades plus 19 native proofs add 299 checks. Six historical public assertions are archived and reconciled. Pilot: 21 matches; structural: 74 matches / 55 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](default-attribute-groups/README.md). Earlier entries remain historical.

## QName length component compatibility - 28 November 2026

Development0.49 qualifies bounded QName length/minLength/maxLength component compatibility. QName values are not measured by prefix spelling, namespace/local-name strings or binary octets; original component inheritance/fixed consistency remains enforced. All30,298 source tests(2,159 internal/28,139 public) and28,139 overlapping exact-package checks pass. All29,913 prior names and original fixture bytes remain;185 authored contracts x2+15native=385new checks. Ten public expectations are archived/reconciled. Pilot21; structural70/59; datatype584/14; zeroerrors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; full XSD1.1/PSVI/C45 acceptance remains pending. [Scope and evidence](qname-length-facets/README.md). Earlier entries remain historical.

## Named integer restriction chains - 28 November 2026

Development 0.48 qualifies bounded named-integer restriction chains through original named type objects and source facets. All 29,913 source tests (2,144 internal / 27,769 public) and 27,769 overlapping exact-package checks pass. All 29,374 prior names and original fixture bytes remain. There are 252 authored contracts through both facades, one unchanged upstream trial through both facades and 33 native proofs: 539 new checks. Four public and one internal expectations are explicitly reconciled. Pilot21; structural 65/64; datatype 583/15; zero errors. API55/663 and nine signed Core1.86.0 payloads remain unchanged. Unpublished; full XSD1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](named-integer-bases/README.md). Earlier entries remain historical.

## Post-anonymous-family coverage review — 28 November 2026

The post-anonymous-family review covers all 80 retained Unsupported cases across 65 distinct schemas. Fresh unchanged-binary checks reproduce 79 compile refusals and 1 assessment refusal, with zero harness errors. Product 0.47, API/Core pins and original fixtures remain unchanged. Full source 29,374 and overlapping package 27,263 counts are reused from PR112 qualification, not new suite runs. Next: bounded named-integer restriction chains, QName length-facet compatibility, then schema default-attribute groups before broader open content/composition. Samples are not a specification denominator; full XSD1.1/PSVI/public Core acceptance remains separate. [Review and next contract](post-anonymous-coverage/README.md). Earlier entries remain historical.

## Anonymous floating restriction bases — 28 November 2026

Development 0.47 qualifies bounded inline anonymous float and double restriction bases. Original unnamed objects, direct base links and facet sources preserve IEEE family mapping/rounding, special values, value/lexical facet ancestry and bounded lifetime rules. All 29,374 source tests (2,111 internal / 27,263 public) and 27,263 overlapping exact-package checks pass. All 28,931 prior names and original test inputs remain; four public expectations are explicitly reconciled and 443 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; broader simple-type/complex-content derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-floating-bases/README.md). Earlier entries remain historical.

## Anonymous URI and text-derived restriction bases — 28 November 2026

Development 0.46 qualifies bounded inline anonymous anyURI, language, Name, NCName, NMTOKEN, ID and IDREF restriction bases. Original unnamed objects, direct base links and facet sources preserve URI/text normalization, lexical families, Unicode scalar lengths, facet ancestry and validation-root identity checks. All 28,931 source tests (2,080 internal / 26,851 public) and 26,851 overlapping exact-package checks pass. All 28,107 prior names and original test inputs remain; 32 public expectations are explicitly reconciled and 824 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; floating/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-text-bases/README.md). Earlier entries remain historical.

## Anonymous binary and QName restriction bases — 28 November 2026

Development 0.45 qualifies bounded inline anonymous hexBinary, base64Binary and QName restriction bases. Original unnamed objects, direct base links and facet namespace scopes preserve exact octets/length, expanded-name QName equality and fixed/enumeration/whitespace/pattern ancestry. All 28,107 source tests (2,044 internal / 26,063 public) and 26,063 overlapping exact-package checks pass. All 27,708 prior names and original test inputs remain; 26 public expectations are explicitly reconciled and 399 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-interchange-bases/README.md). Earlier entries remain historical.

## Anonymous duration restriction bases — 27 November 2026

Development 0.44 qualifies bounded inline anonymous duration, yearMonthDuration and dayTimeDuration restriction bases. Original unnamed objects, direct base links and original facet sources preserve exact month/second values, family grammar, equality/partial ordering and fixed/enumeration/bound/whitespace/pattern ancestry. All 27,708 source tests (2,025 internal / 25,683 public) and 25,683 overlapping exact-package checks pass. All 27,209 prior names and original test inputs remain; six public expectations are explicitly reconciled and 499 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-duration-bases/README.md). Earlier entries remain historical.

## Anonymous Gregorian restriction bases — 27 November 2026

Development 0.43 qualifies bounded inline anonymous gYear, gYearMonth, gMonth, gMonthDay and gDay restriction bases. Original unnamed objects, direct base links and original facet sources preserve existing Gregorian component/value mapping, timezone equality/partial order and fixed/enumeration/bound/whitespace/pattern ancestry. All 27,209 source tests (2,002 internal / 25,207 public) and 25,207 overlapping exact-package checks pass. All 26,412 prior names and original test inputs remain; six public expectations are explicitly reconciled and 797 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-gregorian-bases/README.md). Earlier entries remain historical.

## Anonymous dateTimeStamp restriction bases — 27 November 2026

Development 0.42 qualifies bounded inline anonymous xs:dateTimeStamp restriction bases. Original unnamed base objects, direct derivation links and original facet sources preserve inherited required timezone, exact calendar values and existing fixed/bound/whitespace/pattern ancestry. All 26,412 source tests (1,975 internal / 24,437 public) and 24,437 overlapping exact-package checks pass. All 26,198 prior names and original test inputs remain; two public expectation/kind cases are explicitly reconciled and 214 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-stamp-bases/README.md). Earlier entries remain historical.

## Anonymous dateTime and time restriction bases — 27 November 2026

Development 0.41 qualifies bounded inline anonymous xs:dateTime and xs:time restriction bases. Original unnamed base objects, direct derivation links and exact original facet sources preserve fractional seconds, enumeration equality, partial-order bounds, fixed/timezone/whitespace facets and lexical pattern ancestry. All 26,198 source tests (1,961 internal / 24,237 public) and 24,237 overlapping exact-package checks pass. All 25,834 prior names and original test inputs remain; four public expectations are explicitly reconciled and 364 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; dateTimeStamp, other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-calendar-bases/README.md). Earlier entries remain historical.

## Anonymous date restriction bases — 27 November 2026

Development 0.40 qualifies bounded inline anonymous xs:date restriction bases. Original unnamed base objects, direct derivation links and original facet sources preserve existing date equality, enumeration, partial-order bounds, explicitTimezone and lexical pattern ancestry. All 25,834 source tests (1,939 internal / 23,895 public) and 23,895 overlapping exact-package checks pass. All 25,624 prior names and original test inputs remain; four public expectations are explicitly reconciled and 210 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other calendar/interchange/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-date-bases/README.md). Earlier entries remain historical.

## Anonymous integer and Boolean restriction bases — 27 November 2026

Development 0.39 qualifies bounded inline anonymous integer-family and Boolean restriction bases. Actual unnamed base objects, direct derivation links and original facet sources preserve exact integer bounds/enumeration/digits, numeric patterns and Boolean fixed-collapse/pattern ancestry. All 25,624 source tests (1,925 internal / 23,699 public) and 23,699 overlapping exact-package checks pass. All 25,369 prior names and original test inputs remain; four public expectations are explicitly reconciled and 255 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, assertions, broader named-integer derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-integral-bases/README.md). Earlier entries remain historical.

## Anonymous decimal and string restriction bases — 27 November 2026

Development 0.38 qualifies bounded inline anonymous decimal and xs:string/normalizedString/token restriction bases. Original unnamed base objects, direct derivation links, facet ancestry and original source contexts remain authoritative. All 25,369 source tests (1,910 internal / 23,459 public) and 23,459 overlapping exact-package checks pass. All 25,171 prior names and original test inputs remain; five public expectations and one native case are explicitly reconciled, and 198 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. The preceding empty-union rejection is corrected: an empty union is a valid type with no values. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-scalar-bases/README.md). Earlier entries remain historical.

## Anonymous compound restriction bases — 27 November2026

Development0.37 qualifies inline anonymous list/union restriction bases at admitted simple-type placements. Original unnamed base objects, direct derivation links, item/member identities and facet/source scopes are preserved without synthetic names or declarations. All25,171 source tests(1,898 internal/23,273 public) and23,273 overlapping exact-package checks pass. All24,979 prior names, expectations and original inputs remain unchanged;192 checks added. Pilot21; structural65/64; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; anonymous atomic/complex bases, broader overrides/derivation and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](anonymous-restriction-bases/README.md). Earlier entries remain historical.

## Documentation annotation language — 27 November2026

Development0.36 qualifies xml:lang on admitted xs:documentation wrappers using the dated XML namespace schema union: collapsed valid xs:language or exact empty undeclaration; whitespace-only is Invalid. Payloads stay opaque and original assessment/component/value/nil authority is unchanged. All24,979 source tests(1,884 internal/23,095 public) and23,095 overlapping exact-package checks pass. All24,733 prior names and original inputs remain;246 checks added. Original MK-084 has two explicitly reconciled facade compile expectations. Pilot21; structural64/65; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; other wrapper attributes/locations, inherited metadata and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](annotation-language/README.md). Earlier entries remain historical.

## Bounded anyType nillability — 27 November2026

Development0.35 qualifies nillability on admitted implicit/explicit anyType roots, sequence particles/references and known-lax matches. True nil preserves original anyType/declaration authority with a typed-empty sequence and independent wildcard-attribute assessment; false/omitted nil retains ordinary untypedAtomic values. All24,733 source tests(1,872 internal/22,861 public) and22,861 overlapping exact-package checks pass. All24,501 prior names and original inputs remain;232 checks added. Original AT-055/056 have four explicitly reconciled facade compile expectations. Pilot21; structural63/66; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; general complex/all-choice nil, broader overrides and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](anytype-nillability/README.md). Earlier entries remain historical.

## Abstract global complex types — 27 November2026

Development0.34 qualifies explicit abstract Boolean flags on admitted global named complex types. Frozen original type identities reject abstract actual governing types after admitted instance-type resolution at roots/references/nested/known-lax paths. All24,501 source tests(1,858 internal/22,643 public) and22,643 overlapping exact-package checks pass. All24,313 prior names and original inputs remain;188 checks added. Original AE-089 has two explicitly reconciled facade expectations. Pilot21; structural61/68; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader complex overrides/nillability, local complex abstract and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](abstract-complex-types/README.md). Earlier entries remain historical.

## Global simple-type final controls — 27 November 2026

Development 0.33 qualifies explicit final controls on global named simple types. Restriction, list, union and simple-content extension edges resolve source-bound names and reject prohibited methods before a compiled schema is published. All 24,313 source tests (1,846 internal /22,467 public) and22,467 overlapping exact-package checks pass. All24,147 prior names and original inputs remain unchanged;166 checks added. Pilot21; structural59/70; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader derivation, finalDefault, complex-type final and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](simple-type-final/README.md). Earlier entries remain historical.

## Abstract global element declarations — 27 November 2026

Development 0.32 qualifies abstract Boolean flags on existing admitted global element declarations. Immutable canonical declaration identities enforce direct-use rejection at roots, references and known-lax matches before type/nil selection, without marking shared types or same-name locals abstract. All24,147 source tests(1,840internal/22,307public) and22,307 overlapping package checks pass. All23,953 prior names and original test inputs remain unchanged;194 checks added with no historical expectation changes. Pilot21; structural55/74; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; substitution groups, abstract complex types and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](abstract-elements/README.md). Earlier entries remain historical.

## Text-only anyType choice alternatives — 27 November 2026

Development 0.31 qualifies direct text-only implicit/explicit anyType alternatives in bounded choice roots and named aliases. One selected expanded-name branch may repeat within existing occurrence bounds; mixed alternatives remain Invalid. Original declarations/canonical anyType and actual untypedAtomic text, including empty strings, retain physical order. All23,953 source tests(1,826internal/22,127public) and22,127 overlapping package checks pass. All23,793 prior names remain;160 checks added. Pilot21; structural53/76; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader composition/projection and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](choice-anytype-terminals/README.md). Earlier entries remain historical.

## Text-only anyType all-group members — 27 November 2026

Development 0.30 qualifies direct text-only implicit/explicit anyType members in bounded all-group roots and named aliases. Original local declarations and canonical anyType components remain; actual values are original untypedAtomic text, including empty strings. Unordered matching preserves physical-order facts and typed scalar siblings. All23,793 source tests(1,814internal/21,979public) and21,979 overlapping package checks pass. All23,649 prior names remain;144 checks added. Pilot21; structural50/79; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader composition/projection and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](all-anytype-terminals/README.md). Earlier entries remain historical.

## Empty-owner skip attribute wildcards — 27 November 2026

Development 0.29 qualifies skip attribute wildcards on empty complex owners. Skipped extras have no node declaration, anySimpleType node types and original untypedAtomic values, even when globals exist. Roots with skipped extras project to canonical anyType; no-extra roots retain original empty typing. Explicit uses retain validation. All 23,649 source tests (1,802 internal /21,847 public) and21,847 overlapping package checks pass. All23,485 prior names remain;164 checks are added. Pilot21; structural47/82; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; broader projection, full XSD1.1, PSVI and C45 acceptance remain separate. [Scope and evidence](skip-empty-attributes/README.md). Earlier entries remain historical.

## Empty-owner lax attribute wildcards — 27 November 2026

Development 0.28 qualifies lax attribute wildcards on empty complex owners. Known globals retain their declaration/type constraints. Undeclared attributes at an empty root carry no declaration, anySimpleType node types and untypedAtomic values; partial roots project to canonical anyType while original declared schema components remain. All 23,485 source tests (1,790 internal / 21,695 public) and 21,695 overlapping package checks pass. All 23,313 prior names remain, with 172 checks added. Pilot21; structural44/85; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; broader projection, full XSD1.1, PSVI and C45 acceptance remain separate. [Scope and evidence](lax-empty-attributes/README.md). Earlier entries remain historical.

## Simple-content strict attribute wildcards — 27 November 2026

Development 0.27 qualifies strict attribute wildcards on existing noninteger simple-content extension owners. Original complex governing components and actual scalar values remain distinct, with independent global attribute validation. All 23,313 source tests (1,776 internal / 21,537 public) and 21,537 overlapping fresh package checks pass. All 23,171 prior test names remain; 142 checks are added. The frozen pilot has 21 matches; structural samples have 43 matches / 86 Unsupported; datatype samples have 582 matches / 16 Unsupported, with zero errors. API 55 types / 663 rows and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain separate. [Scope and evidence](simple-content-wildcards/README.md). Earlier entries remain historical.

## Mixed-sequence strict attribute wildcards —26November2026

Development0.26 qualifies strict attribute wildcards on existing finite mixed sequence owners, retaining original mixed types/declarations and raw untypedAtomic aggregates independently from normalized child/attribute values. All23,171source tests(1,764internal/21,407public) and21,407overlapping fresh package checks pass. All23,025prior names retained;146controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; wider models/modes/composition and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](mixed-wildcards/README.md). Earlier entries remain historical.

## All/choice-root strict attribute wildcards —26November2026

Development0.25 qualifies strict attribute wildcards on existing bounded nonempty all/choice root models and named-root aliases. Original particle validation, physical-order values and governing identities remain. All23,025source tests(1,752internal/21,273public) and21,273overlapping fresh package checks pass. All22,843prior names retained;182controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; broader containers/modes/composition and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](group-wildcards/README.md). Earlier entries remain historical.

## Sequence-owner strict attribute wildcards —26November2026

Development0.24 qualifies strict attribute wildcards on finite, direct, nonempty element-only sequence owners, preserving original governing types/declarations and independent child/attribute validation. All22,843source tests(1,740internal/21,103public) and21,103overlapping fresh package consumers pass. All22,704prior names remain;139controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; wider owners/modes/composition and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](sequence-wildcards/README.md). Earlier entries remain historical.

## Strict wildcard exclusions — 26 November 2026

Development 0.23 qualifies bounded notNamespace/notQName exclusions on strict empty-owner attribute wildcards, including source-bound QNames and ##defined. All 22,704 source tests (1,729 internal /20,975 public) and20,975 overlapping fresh package consumers pass. All22,570 prior names remain;134 controls are added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads are unchanged. Unpublished; wider owners/modes/composition and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](wildcard-exclusions/README.md). Earlier entries remain historical.

## Strict attribute wildcards — 26 November 2026

Development 0.22 qualifies bounded strict attribute wildcards on empty complex owners. All 22,570 source tests (1,719 internal / 20,851 public) and 20,851 overlapping fresh package consumers pass. All 22,426 prior names remain; 144 controls are added. Pilot 21 matches; structural 43 matches / 86 Unsupported; datatype 582 matches / 16 Unsupported; zero errors. API 55 types / 663 rows and nine signed Core 1.86.0 payloads are unchanged. Unpublished; broader wildcard modes, negative constraints, inheritance and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](strict-attributes/README.md). Earlier entries remain historical.

## Declaration-absent lax content — 26 November 2026

Development 0.21 qualifies declaration-absent lax elements and application attributes beneath uninterrupted anyType ancestor chains. All 22,426 source tests (1,711 internal / 20,715 public) and 20,715 overlapping fresh package consumers pass. All 22,346 prior names remain; 80 controls are added. Pilot 21 matches; structural 41 matches / 88 Unsupported; datatype 582 matches / 16 Unsupported; zero errors. API 55 types / 663 reflection rows and nine signed Core 1.86.0 payloads are unchanged. This candidate is unpublished; broader wildcards, partial-type projection and full XSD 1.1/PSVI/C45 remain separate. [Scope and evidence](absent-lax/README.md). Earlier entries remain historical.

## Declaration-absent lax contract prepared — 26 November 2026

The [next lax-assessment contract](absent-lax/README.md) distinguishes XDM notKnown annotations (element anyType / attribute anySimpleType) from absence of PSVI properties and requires null declaration provenance. The first proposed candidate admits unknown content only through anyType ancestor chains; strict ancestor projection remains separate. Implementation and all native/package qualification gates are pending. Product source, Core pin and prior evidence remain unchanged.

## Known-declaration anyType lax matches —26November2026

Development0.20 qualifies bounded anyType lax matches against original known global element/attribute declarations. Source22,346/internal1,703/public20,643 and fresh package20,643 overlapping checks pass; all22,198 prior names remain with148 added. Pilot21matches; structural41matches/88Unsupported; datatype582matches/16Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. Unknown/declaration-absent lax nodes remain Unsupported; no publication or fullXSD1.1/PSVI/C45 acceptance. [Contract, guide and evidence](known-lax/README.md). Earlier dated entries remain historical.

## Text-only anyType terminals —26November2026

Development0.19 qualifies text-only implicit/explicit anyType terminals with canonical anyType governing and actual untypedAtomic components. Source22,198/internal1,695/public20,503 and fresh package20,503 overlapping tests pass; all22,030 prior names remain with168 added. Pilot21matches; structural41matches/88Unsupported; datatype582matches/16Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. Wildcard child/application-attribute assessment remains Unsupported; no publication or fullXSD1.1/PSVI/C45 acceptance. [Guide and evidence](anytype-terminals/README.md). Earlier dated entries remain historical.

## Bounded numeric lexical patterns —26November2026

Development0.18 qualifies bounded integer/decimal lexical pattern facets independently from exact numeric normalization. Source22,030/internal1,687/public20,343 and fresh package20,343 overlapping tests pass; all21,870 prior names remain with160 added. Pilot21matches; structural39matches/90Unsupported; datatype582matches/16Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. No publication or fullXSD1.1/PSVI/C45 acceptance. [Guide and evidence](numeric-patterns/README.md). Earlier dated entries remain historical.

## Empty complex owners with attributes — 26 November 2026

Development0.17 qualifies declared attributes on bounded empty complex owners, with original empty typed values and independent attribute/member provenance. Source21,870/internal1,679/public20,191 and fresh package20,191 overlapping tests pass; all21,730 prior names remain with140 added. Pilot21matches; structural39matches/90Unsupported; datatype568matches/30Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. No publication or fullXSD1.1/PSVI/C45 acceptance. [Guide and evidence](empty-owners/README.md). Earlier dated entries remain historical.

## Bounded document identity coverage — 26 November 2026

Development 0.16 qualifies bounded ID/IDREF/IDREFS validation: owner-aware ID bindings, forward references, actual union/list members and assessment-local resolution. Source 21,730 and fresh package 20,059 overlapping tests pass; all 21,544 prior names remain. The frozen datatype sample improves to 558 matches / 40 Unsupported (+21 admissions), with zero errors. Pilot21 and structural39/90 remain unchanged. Public API55 types/663 rows and signed Core1.86.0 are unchanged. No publication or full XSD1.1/C45 acceptance. [Scope and qualification](identity-coverage/README.md). Earlier dated entries below remain historical.

## Original markup and annotation coverage — 26 November 2026

Development0.15 adds original instance comment/PI support and bounded opaque schema annotations before declaration scans/closed assembly. [Guide](markup-coverage/GUIDE.md); [readiness](markup-coverage/BETA-READINESS.md). Source21,544/package19,881overlapping pass; API55names/663rows and signed Core1.86.0 unchanged. Frozen21matches; structural39/90; datatype537/61; zeroerrors. Original invoice workflow passes. Earlier dated entries are historical; publication/fullXSD/C45 remain separate.

## Original markup and annotation coverage — 26 November 2026

Development0.15 adds original instance comment/PI support and bounded opaque schema annotations before declaration scans/closed assembly. [Guide](markup-coverage/GUIDE.md); [readiness](markup-coverage/BETA-READINESS.md). Source21,544/package19,881overlapping pass; API55names/663rows and signed Core1.86.0 unchanged. Frozen21matches; structural39/90; datatype537/61; zeroerrors. Original invoice workflow passes. Earlier dated entries are historical; publication/fullXSD/C45 remain separate.

## Bounded structural coverage â€” 26 November 2026

Development 0.14 adds empty all/optional empty choice and original anonymous attribute simple types on admitted owners. The [guide](structural-coverage/GUIDE.md) records capacities and exclusions; [beta readiness](structural-coverage/BETA-READINESS.md) separates bounded qualification from general XSD1.1/C45 acceptance. All21,358 source/19,701 overlapping package tests pass; API55names/663rows and signed Core1.86.0 are unchanged. Structural sample improves32â†’38 matches; datatype454matches remains co-blocked. Original invoice workflow passes. Earlier dated entries are historical; publication remains separate.

## Evidence-driven coverage checkpoint â€” 26 November 2026

The [current coverage guide](SPECIFICATION_COVERAGE.md) reconciles development 0.13 / signed Core 1.86.0 with historical audits. A separately frozen 598-case datatype sample has 454 matches / 144 Unsupported / zero errors; the structural sample remains 32 / 97. Next are adopted structural fixes and consumer trials within an up-to-400-contract ceiling. Published beta.1 remains narrower; no publication or full-conformance claim. Earlier dated entries below are historical.

## Native Gregorian fragment candidate â€” 26 November 2026

The 0.13 development candidate adds bounded gYear/gYearMonth/gMonth/gMonthDay/gDay with exact nullable components, REC timezone-aware comparisons, finite facets and original typed/member facts on signed Core1.86.0. GR-901â€“GR-1300 track400 behavioral contracts, including the shared equal-exclusive-endpoint schema correction. Qualification passes21,147 source/19,497 overlapping package tests; API55types/663rows adds15 without removals. Frozen21 and expanded32matches/97Unsupported retain zero errors. Existing lifetime/XML and explicit Unsupported boundaries remain. General legacy operators, ID graphs, full XSD1.1/C45 and publication remain separate. [Scope, bounds and example](gregorian-400/GUIDE.md).

## Exact native duration candidate â€” 26 November 2026

The 0.12 development candidate adds bounded duration, yearMonthDuration and dayTimeDuration with exact independent months/seconds, finite facets and original selected-member facts on signed Core 1.86.0. Immutable DurationMonths, DurationSeconds and collapsed DurationValue reads retain owner/lifetime and XML boundaries. DU-701â€“DU-900 track 200 behavioral contracts. Qualification passes17,866 source tests and16,249 overlapping package tests; API55 type names/648 rows adds9 without removals. Frozen21 and expanded32matches/97Unsupported retain zero errors. Partial-order and lexical ambiguity exclusions remain explicit; general legacy duration operators, full XSD1.1/C45 and publication remain separate. [Scope, capacities and example](duration-200/GUIDE.md).

## Native URI and IEEE candidate â€” 26 November 2026

The 0.11 development candidate adds bounded anyURI, float and double validation and immutable typed reads on signed Core1.86.0. URI collapse/ordinal equality and IEEE signed-zero/NaN/rounding semantics retain original nodes, member provenance and owner lifetime. NU-501â€“NU-700 track 200 behavioral contracts, not 200 new specification features. Qualification passes 16,196 source tests and 14,611 overlapping fresh package tests; API adds nine rows with no removals. Frozen 21 and expanded 32 matches / 97 Unsupported have zero errors. All nine signed Core dependencies verify. Reviewed green PR merge and exact-main CI remain delivery gates. Full XSD1.1, general PSVI/C45, augmentation and publication remain separate. [Scope, bounds and example](numeric-uri-200/GUIDE.md).

## Exact native calendars - 25 November 2026

The 0.7 development candidate admits bounded dateTime/time/dateTimeStamp on signed Core 1.86.0 through both native facades, with exact fractional seconds, applicable finite facets, original typed facts and preserved lifetime/capacity gates. All 100 [calendar contracts](calendar-100/README.md) are qualified: 11,024 source tests and 9,516 overlapping package-only public tests pass. API additions are three enum values and CalendarValue; existing exported type names and members are preserved. The frozen pilot is 21/21; the expanded sample remains 19 matches/110 Unsupported/zero errors. This supersedes earlier calendar-refusal/planned notices below. Published beta.1 and its controller remain historical; no Schema publication or general C45/full-XSD acceptance.

## Calendar batch: signed Core 1.86.0 baseline - 25 November 2026

The approved 100-contract [calendar batch](calendar-100/README.md) first qualifies signed Core 1.86.0: all 10,248 source cases and 8,778 overlapping package-only public cases pass; all nine resolved Core DLLs match the verified signed publication. Development dependencies now select one Core baseline, 1.86.0. Existing calendar refusals and public APIs are unchanged at this checkpoint. Historical dossiers, the published beta.1 and its release controller remain unchanged. Ninety native calendar contracts remain planned; no Schema package publication.

## Current XSD 1.1 coverage audit - 25 November 2026

The [current audit](specification-coverage-current/README.md) reconciles 24 areas against qualified source revisions, normative section references and hashed evidence. It distinguishes bounded native support, legacy descriptors, explicit refusals and unpublished Core prerequisites. Selected expanded sample: 19 matches / 110 Unsupported / zero mismatches or harness errors; no conformance percentage. Schema native calendars await signed Core availability and separate adoption. The 19 November matrix remains historical and unchanged.

Last updated: 2026-11-29


The [calendar transport prerequisite assessment](calendar-transport-prerequisites/README.md) completes item 20 of the approved batch. Its 48 handled observations confirm current millisecond precision loss and native dateTime/time/dateTimeStamp refusals against the qualified package. Next is a separately adopted additive exact fractional-second Core contract. No production source/API/pin or publication changes occur; slice 19 qualification is reused without a new execution claim. The batch stops at 20.


## Mixed sequence content - 25 November 2026

Batch slice 19 admits finite sequence mixed content with actual complex governing types and xs:untypedAtomic aggregate facts. Original interleaved text, child order/types/attributes and physical paths remain; invalid children still prevent all fact publication. Empty mixed aggregate is one empty string atom, distinct from nil/Empty/FOTY0012. Existing original-node transport preserves payload annotation and actual atomic provenance. Mixed all/choice/empty/simple-content/assertion/default augmentation/complex nil remain excluded. The16value-bearing budget includes mixed aggregates, each under MaxStringCharacters. REQ-009 remains In Progress; API55types/413rows and signed Core 1.81.17 are unchanged. [Contract and Core transport review](mixed-sequences/README.md).


## Provided attribute default/fixed constraints - 25 November 2026

Batch slice 18 admits provided attribute default/fixed constraints across existing local/global/reference/group owners. Complete-type literals are checked eagerly, effective use/global fixed values compare exactly, and overrides of global fixed require identical values, including date calendar/offset identity. Explicit default+required and fixed+prohibited are Invalid. Provided defaults remain original; optional missing constrained attributes remain Unsupported pending augmented nodes, while required absence stays Invalid. REQ-009 remains In Progress; API55types/413rows and signed Core 1.81.17 are unchanged. [Contract and qualification](attribute-value-constraints/README.md).


## Provided element default/fixed constraints - 25 November 2026

Batch slice 17 admits default/fixed metadata on existing simple element declarations, validates literals against complete actual types/facets and compares provided fixed values with exact family equality. Original provided values and XML remain unchanged; default metadata does not replace provided content. Empty-present default/fixed application remains Unsupported pending augmented XDM text/provenance; optional absent elements remain absent. Nil suppresses default while fixed forbids nil. Complex constraints and reference overrides remain excluded. REQ-009 remains In Progress; API55types/413rows and signed Core 1.81.17 are unchanged. [Contract and qualification](element-value-constraints/README.md).


## Simple nillability and empty typed values - 25 November 2026

Batch slice 16 adds nillability on existing simple-valued element declarations with actual Core IsNilled facts and supported zero-atomic typed values. Any xsi:nil attribute on a nonnillable declaration is Invalid, including false. True nil requires no text/element children; complex nillability and assertion+nillability combinations remain Unsupported. Detached Empty=6, scalar IsRootNilled and node-data IsNilled(path) add three reviewed API rows. Opt-in scalar reads share captured original-node atomization; legacy decimal identity and FOTY0012 boundaries remain. REQ-009 remains In Progress; Core 1.81.17 is unchanged. [Contract and transport review](simple-nillability/README.md).


## Closed named simple-type imports - 25 November 2026

Batch slice 15 extends the explicit catalog overloads with closed imports of named simple-type libraries. Private immutable component namespace metadata preserves actual foreign type/derivation identities and same-local-name distinctions; source QName bindings remain intact. Includes/imports validate expected namespaces even on reused documents. Foreign global elements, complex owners, attributes/groups and no-namespace imports remain Unsupported. Current catalog/component/value bounds apply. All8,788prior outcomes remain unchanged. REQ-009 remains In Progress; public API remains55types/410rows and signed Core 1.81.17 is unchanged. [Contract and qualification](simple-type-imports/README.md).


## Closed schema inclusion - 25 November 2026

Batch slice 14 adds explicit closed schema catalogs to both owned facades through two additive Create overloads. Matching-namespace/context includes resolve relative identifiers and deduplicate cycles/diamonds without external I/O. Original per-source prefix bindings survive private assembly; chameleon conversion, differing effective form/assertion contexts and imports remain Unsupported. Catalog8/32KiB-per-source/64KiB-total/32KiB-aggregate limits apply. All 8,554 prior outcomes remain unchanged; original instance nodes and canonical declaration identities are retained. REQ-009 remains In Progress; nine signed Core 1.81.17 payloads are unchanged. [Contract and API review](closed-includes/README.md).


## Named sequence model groups - 25 November 2026

Batch slice 13 adds closed named sequence groups at owner content roots and inside sequences, with exactly-one group occurrences. Forward/nested groups cache their original source particles; actual local declarations and anonymous types remain shared across owners. Circular model groups are Invalid under the REC; recursive element graphs through groups are separately Unsupported. Current scalar facets, attribute/assertion exclusions, namespaces and finite budgets remain. All 8,260 earlier outcomes are unchanged; 48 authored cases across both facades/three contexts and six native identity controls qualify the candidate. REQ-009 remains In Progress; API and Core 1.81.17 are unchanged. [Contract and qualification](model-groups/README.md).


## Global element references - 25 November 2026

Batch slice 12 adds closed global element reference particles with canonical global declaration identity and independent occurrence bounds. Scalar references work in admitted sequence/all/choice shapes; admitted complex containers and simple-content terminals work in sequences. Forward references and eager globals preserve source-order root selection, original nodes and values. Recursive graphs and broader metadata remain Unsupported. All 7,966 previous tests retain their outcomes; 48 cases across both facades/three contexts plus six native identity controls bring source tests to 8,260. REQ-009 remains In Progress; public API and signed Core 1.81.17 payloads remain unchanged. [Contract and qualification](global-element-references/README.md).


## Attribute-group review correction - 25 November 2026

The corrected candidate preserves the existing nested structural-assertion/application-attribute exclusion for group members. A supported namespace-uri(.) probe reproduced six unintended compile-Valid outcomes; the shared member predicate now retains Unsupported. Original candidate receipts remain sealed, and the final candidate passes7,966source/6,550reviewed package cases. No API/Core/publication change. [Corrected evidence](attribute-groups-review/README.md).


## Attribute groups with component-preserving union - 25 November 2026

Batch slice 11 adds closed acyclic named groups and actual attribute-use set union on existing owners. Repeated/shared diamond components deduplicate by identity; distinct same-name uses are Invalid. Required flags, global/group-local declarations, original facts and private compilation contexts remain intact. Cycles are Unsupported rather than Invalid because XSD1.1 permits circular groups. Nine measured old results are reconciled without input/ID changes: six valid group cases, two Invalid duplicate-use schemas and one refined missing-group refusal reason. REQ-009 remains In Progress; API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](attribute-groups/README.md).


## Global attribute declarations and references - 25 November 2026

Batch slice 10 adds closed typed globals and optional/required reference uses on existing attribute owners. Canonical global declaration handles remain shared across uses; each owner keeps its presence constraint and original node origin. Private per-schema context and lookup avoid ambient state or per-use authoritative copies. One measured old malformed ref+name/type case now returns Invalid with unchanged input. Global namespaces, scalar facets, eager unused declarations and capacities are qualified. REQ-009 remains In Progress; public API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](global-attribute-references/README.md).


## Decimal complex enumeration restriction - 25 November 2026

Batch slice 9 enables local/inherited exact enumeration on the existing attribute/assertion-free decimal complex restriction route, using qualified native base-value validity and narrowing rules. Actual governing complex and anonymous atomic components keep their bases and authority. Fourteen measured old results are reconciled without changing payloads/IDs: six base-invalid schemas are Invalid and eight valid cases compile/assess successfully. Integer/date routes and legacy decimal-only grammar remain unchanged. REQ-009 remains In Progress; API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](decimal-complex-restriction/README.md).


## Named decimal restriction chains - 24 November 2026

Batch slice 8 adds closed named decimal bases and forward references with actual DerivationBase identity, inherited exact enumeration/range/digit constraints and base-valid declaration checks. Bounds and digit facets narrow the base; same-side exclusive endpoint repetition follows the REC exception. Six measured old results are reconciled with unchanged payloads/IDs. The explicit native derivation path leaves the prior complex/legacy route separate until slice 9. REQ-009 remains In Progress; public API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](decimal-chains/README.md).


## Direct decimal enumeration - 24 November 2026

Batch slice 7 adds bounded enumeration on direct decimal restrictions in the opt-in facades. Normalized exact coefficient/scale membership preserves original instance XML and typed values, including signed zero and equivalent lexical forms beyond System.Decimal precision. Sixteen source entries and existing raw numeric/digit/scale limits apply before normalization. Legacy enumeration refusal remains; complex restrictions over enumerated decimal bases are explicitly deferred. Two measured IE-093 results are reconciled with actual Decimal reads and unchanged inputs. REQ-009 remains In Progress; API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](decimal-enumeration/README.md).


## Named Boolean restriction chains - 24 November 2026

Batch slice 6 adds closed named Boolean bases, forward references and facet-free aliases with inherited pattern conjunctions and actual DerivationBase identity. Same-step alternatives, fixed-collapse whitespace, primitive lexical validity and original Boolean/XML facts remain. Automata are compiled once per definition; inherited matching shares the assessment budget/cancellation. Six measured old refusal outcomes are reconciled without changing payloads/IDs. REQ-009 remains In Progress; API and Core 1.81.17 are unchanged. [Contract and qualification](boolean-chains/README.md).


## Direct Boolean restrictions - 24 November 2026

Batch slice 5 adds direct Boolean patterns, facet-free aliases and explicit collapse whitespace on existing scalar placements. Primitive validity and patterns precede original Boolean fact issuance. Boolean enumeration is inapplicable under XSD 1.1 and is Invalid; assertions, named Boolean base chains, fixed attribute syntax and Boolean complex content stay separate. Nine measured original outcomes are reconciled with original payloads/IDs unchanged, including actual Boolean reads in two older catalogs. REQ-009 remains In Progress; Core 1.81.17 and API are unchanged. [Contract and qualification](boolean-patterns/README.md).


## Bounded date patterns - 24 November 2026

Batch slice 4 admits the existing finite pattern grammar on direct, named and bounded complex date restrictions. Same-step alternatives and inherited conjunctions check normalized literals; original date components, timezone presence and XML stay intact. New bounds over a patterned ancestor remain Unsupported pending a separate value-space contract. String/date states and matching work share their respective schema/assessment budgets. Numeric complex patterns retain their existing refusal. REQ-009 remains In Progress; Core 1.81.17 and the public API are unchanged. [Contract and qualification](date-patterns/README.md).


## Beta.1 publication documentation â€” 18 November 2026

## Packaged guidance reconciled after M1 - 19 November 2026

PR16package guidance is reconciled with merged M1. The0.6candidate supports bounded namespaces/form rules, QName assertions and zero-to-eight assertions; published0.5.0-beta.1 is unchanged. Earlier365/53prerelease planning and alpha.0.2example receipts remain historical. Current M1 source qualification is409(315+94), with94minimum-Core and42current-Core package cases. Release packaging remains secondary to specification coverage; no tag/controller/publication change. [Reconciliation](package-readme06-reconciled/README.md).


## M1 namespace candidate - 19 November 2026

The local M1 candidate adds namespace-aware expanded declaration names, qualified/unqualified local forms, QName assertion binding and zero-to-eight assertions within the finite decimal shape. All409source cases pass (315implementation/94public), including41authored clause-mapped cases and three real Core-session controls. Package-only94cases pass with Core1.81.2; a separate42case public lane passes with published Core 1.81.17. Retained124/23/33binary catalogs pass with onlySchema.dll replaced; these lanes overlap. No Core runtime/API/source-wrapper pin, published package, version/tag or release-controller change. [Evidence](m1-namespaces/README.md).


## Shared specification coverage priority - 19 November 2026

Owner priority is specification coverage and useful external application workflows across Bosak and Bosak.Schema. The shared24-area matrix separates bounded native behavior, legacy/descriptor support, refusal and unassessed work;365historical Schema case IDs are indexed without claiming conformance. M1 proposes namespace-aware decimal documents with optional assertions, followed by coherent named-type/attribute/datatype and structural slices. No runtime or release change. [Programme](specification-coverage/PROGRAM.md), [owner requirement](REQ-009-SPECIFICATION-COVERAGE.md).


## Bounded Unsupported-reason candidate - 19 November 2026

The local development candidate adds `NativeDecimalDiagnostic.UnsupportedReason` and the fixed `NativeDecimalUnsupportedReason` enum. Existing stage codes/messages, outcomes and grammar are preserved; categories describe one detected refusal and may be Unspecified. All365source cases pass (312 implementation/53public, including20new controls), as do53package-only cases and retained124/23 unchanged-binary replacement catalogs. These lanes overlap and are not additive. The54release and six workload-integrity controls pass. MinVer minimum advances to0.6 for this additive feature;0.6.0-alpha.0.2 is local/unsigned only. Published0.5.0-beta.1 and allCore1.81.2 pins remain unchanged. No commit/push, tag or publication. [Candidate](unsupported-reasons/README.md).


## Beta.2 gap assessment - 19 November 2026

A public-example beta.2 gap assessment finds no confirmed new beta.1 defect. Namespace support alone would not admit the existing sku/orders schemas. The proposed first bounded slice is clearer Unsupported reason categories, preserving stage codes, input-free diagnostics and current grammar; API/design acceptance and a concrete application priority remain pending. Beta.1 stays current; no implementation or release change. [Assessment](beta2-gap-assessment/README.md).


Base52a4997daba109bc5daec03522e9fe98725b78aa. Owner requested next steps after beta publication/GitHub prerelease. Canonical current-release docs now point to verified0.5.0-beta.1 and explicit accepted scope/exclusions; dated dossiers remain unchanged. Publication44245557198/preparation44244606595, exact hashes and GitHub asset identities are in docs/beta1-publication/RECEIPT.json. No engine/package/workflow/dependency/version changes or additional publication. [Release guide](BETA1_RELEASE.md). Worktree .worktrees/Schema.BetaReleaseDocs / docs/schema-beta1-publication. Commit/push/PR still require explicit instruction under AGENTS. Owner selected the public invoice fixture. The package-only trial passes exact reads/XML, supported violation, namespace/attribute refusal, quota/disposal and pre-cancel recovery; all nine Core signatures/payloads verified. No new engine defect or beta.2 expansion justified. See BETA1_INVOICE_TRIAL.md. Representative coverage is separate from product totals and is not production-user acceptance.



## Beta.1 preparation â€” 17 November 2026

Bounded ADR009/010 acceptance is merged in PR12; source `2a5abf6fb663313dc32bfeca5bbb8740bbe987ae`, main44174792275 green. [Beta.1 preparation](BETA1_PREPARATION.md) records the exact product/tag plan and fresh local beta package.345 source,33 package-only, retained124/23 control/replacement cases and nine signed Core1.81.2 payloads pass;54 release and six runner controls pass separately. The controller candidate requires the reviewed beta tag and both retained lanes. No remote beta tag or NuGet beta publication; controller delivery, hosted preparation and exact hosted-artifact approval remain pending. Accepted bounded application scope does not close general CoreC45/ADR006 or production SLA/full-XSD acceptance.

Worktree .worktrees/Schema.BetaRelease, branch release/schema-beta1-preparation; base2a5abf6. Local packet .guard-tmp/schema-beta1-20261117. No commit/push yet: AGENTS requires explicit request. Local tag is isolated from shared repository refs.

## Owner accepted bounded beta ADR/API decisions â€” 17 November 2026

Owner response: "Approve, please commit and push and open PR" to the explicit bounded ADR009/010 decision and31-file review delivery question. Recorded Accepted status for these application-facing Schema contracts, scoped publicCore1.81.2 consumption and listed exclusions. GeneralCoreC45/ADR006 acceptance, productionSLA, beta tag/artifact and publication remain separate/unapproved. Product/source compatibility package and all prior evidence unchanged. Deliver this31-file accepted-contract review as instructed, run hosted checks, then review/merge/main before exact beta source/tag/controller decisions.

## Bounded beta ADR/API review and package compatibility local â€” 17 November 2026

PR11 merged6d4e1e2bae2ee7889791e9a9dd22a2034cf3ab05/treecad07729d9a568a2524be3dd477b45ba751e799a, equal accepted head; main44158885345 green. Isolated .worktrees/Schema.BetaContract / review/schema-beta-contract; clean detached .worktrees/Schema.BetaCompatibilitySource atsame immutable source. Normal MinVer produces0.5.0-alpha.0.14,93,961bytes,SHA61b2a4b59f780d3d71d2e2676a3443103ee23f37fde0aeb5747f501ef2ce323c, no tag/override; unsigned local compatibility only, not beta artifact.345source and33fresh package-only consumer cases pass; nineCore1.81.2 signatures/payloads match. Retained124legacy and23originalpublic controls/candidates pass with onlySchemaDLLchanged, same catalogs. API40types317rows exactcurrentmatch;4additions/no removalsvsalpha.

[Contract review](BETA_CONTRACT_REVIEW.md) and revised ADR009/010 are concrete Proposed owner decisions, with original Git text/hashes retained in newdossier. No acceptance inferred from scope choice or evidence. Proposed acceptance covers Schema's bounded application facade/consumption of publicCore1.81.2 only, explicitly not generalCoreC45/ADR006/provider acceptance. OperatingSLAs, fullXSD, publicraw authority, perpetual1.0freeze and publication excluded. Source/test/dependency/engine unchanged; earlier sealed dossiers preserved. No commit/push, beta tag/controller change/login/publication. Rawpacket .guard-tmp/schema-beta-contract-20261117. Next explicit bounded ADR/API decision, then reviewed exact beta source/tag/controller and freshartifact qualification/publication approval.

## Bounded beta scope chosen; workload qualification local â€” 17 November 2026

PR10 merged22aa9ad84959f95d92dc82626117955edd1fdb0b/tree031d1fa78a694181c9d99716ad4b35ec1461eb55, identical accepted PR tree; main44147900719 green. Isolated .worktrees/Schema.BetaQualification / qualification/schema-beta-workloads. Owner explicitly chose bounded decimal-session beta with exclusions. Added non-packable public-API workload tool, watchdog/hash-validating parent and six mocked integrity controls; normal CI builds/checks tool but does not gate timing. Product source/tests/dependencies unchanged. [Report](BETA_QUALIFICATION.md), [evidence](beta-qualification/README.md).

Five workflows/20processes:15 first-use samples,150 measured warmed iterations,25 warmups. Final max-input workload uses32KiB/64KiB,16 leaves, eight assertions, mixed256digit integers/255place decimals. All pass proposed local envelopes; exact table/raw JSON retained. .NET10.0.11/SDK10.0.301 on Windowsx64 CoreUltra9 285HX/24logical, workstationGC. Caller-thread allocation is not live/native heap; process peak includes runtime/JIT/setup/warmups. Pre-cancelled calls only in timing; no new mid-work latency or arbitrary scheduler/leak/platform guarantee. Initial integer-only runs remain raw, not pooled.

Full345 product,45 release and6runner controls pass; tool/product builds0warnings/errors. Owner scope accepted, ADR009/010/C45/API freeze and production budgets remain pending. Current release controller still pinned to old alpha/version272cases and cannot prepare beta without separate review. No commit/push, tag, beta artifact or publication. Next bounded ADR/contract decision review and exact beta compatibility/package qualification. Rawpacket .guard-tmp/schema-beta-qualification-20261117; prior dossiers preserved.

## Legacy compile-diagnostic guard local â€” 17 November 2026

PR9 merged88c3a45fa2f7f37980e2105ba0947399dd77af44/tree0eded90c944d922c2cfa28770fddfc109cddf5c3, equal accepted PR tree; main44140782563 green. Isolated .worktrees/Schema.CompileDiagnostics / fix/schema-compile-diagnostics. Validate/ValidateValue/ValidateAlternativeTests now return false with copied original compile findings after null checks and before other model/evaluation work. Clean success remains assertion/facet/static-check scope; unknown-root/no-tests true explicitly tested, not structural validity. [Contract](LEGACY_VALIDATION.md), [evidence](compile-diagnostics/README.md).

Full345pass (312implementation/33external),22+4 new cases,45release controls; zero-warning/error build. API40types317rows identical toPR9. Copied compile diagnostic collections are immutable; no blanket legacy result redaction/immutability promise. Historical dossiers preserved, Core1.81.2/native/profile unchanged. No commit/push, beta/ADR acceptance, tag or publication. Next beta acceptance/checklist and resource-budget work after review; do not silently expand XSD scope. Rawpacket .guard-tmp/schema-compile-diagnostics-20261117.

## Compiler-owned descriptor snapshots local â€” 17 November 2026

PR8 merged as7e16b1609741caa5ac445cf9c81ae1725cf36da3, tree8da044cdb13d29780fd9d8a7cfa0409b86505a69 matches accepted PR head; fresh main44121838200 green. New isolated .worktrees/Schema.DescriptorSnapshots / fix/schema-descriptor-snapshots. Compiler publication now freezes outer and nested bindings/facets/wildcards, preserving shared assertion identity. Public positional constructors/with records unchanged and caller-owned. [Contract](DESCRIPTOR_SNAPSHOTS.md), [evidence](descriptor-snapshots/README.md).

Full319pass (290implementation/29external), ten+three new cases,45 release controls; build0warnings/errors. API40types/317rows identical toPR8; runtime implementation collection types intentionally change. Initial two test failures came from invalid fixture order and were corrected without grammar relaxation. No new engine language semantics, API/pin/version/tag/publication or ADR/beta acceptance. Existing sealed dossiers unchanged; verify at original commits/checkouts. Rawpacket .guard-tmp/schema-descriptor-snapshots-20261117. No commit/push; explicit instruction required. Next legacy compile-diagnostic/result precondition, not full structural validation.

## Restricted schema resolution implemented locally â€” 17 November2026

Same isolated docs/schema-beta-assessment atd82e93d. Added RestrictedSchemaFileResolver and SchemaAwareXslt.CreateRestrictedCompiler, controlled through publishedCore1.81.2 resource authority. Basis recorded before implementation with Core7249d0e/package and immutable platform source review.31 new path/XML/controlled-XSLT controls and three new no-friend consumer cases; full306pass (280/26),45 unchanged release controls. API40types/317rows, four additions/no removals. Build0warnings/errors. [Guide](RESTRICTED_RESOLUTION.md) and [evidence](restricted-resolution/README.md).

Restricts canonical contained local files, root spelling, reparse points, byte cap and full-document DTD/XML; no legacy callback fallback, nested references use Core policy, non-Schema acquisition denies. Existing helpers remain compatible. Stable host-owned filesystem required; no atomic rename/link-race or malicious-filesystem sandbox guarantee. Core may warn for unused denied include: denied receipts tested, required-type failure separately tested. Fixed initial Uri.LocalPath trailing-dot/space normalization gap with OriginalString check. Earlier failed TRX retained raw. No Core source/pin/frozen-gate change, beta acceptance, tag/release or commit/push. Next snapshot immutability and legacy-result decisions remain separate.

# Schema beta assessment â€” 17 November 2026

24 November 2026: authorized batch slice3 adds attribute/assertion-free date complex simple-content restriction with distinct governing/atomic components and exact caller capacities. [Contract](date-complex-restriction/CONTRACT.md). Ten measured old results change without changing fixtures/IDs, including two unused-definition schemas whose string roots remain string-valued. No public API/Core/publication change.

24 November 2026: authorized batch slice2 adds named date restriction chains, closed forward references and inherited facet/timezone validation. [Contract](date-chains/CONTRACT.md). Six measured original results change; original inputs/IDs remain. Core 1.81.17, public API and publication boundaries remain unchanged.

24 November 2026: authorized specification batch slice1 adds bounded date bounds/explicitTimezone on Core 1.81.17. [Contract](date-bounds/CONTRACT.md); 25measured original results reconciled without changing stimuli/IDs. Full XSD1.1 and publication remain separate. Batch commit/push/PR/green-merge authorization persists for up to20slices.

24 November 2026: [final date-enumeration/Core-baseline review](date-enumeration-review/README.md) has no blocking findings. All69packets/4797entries verify; prior4874source/3509package/20native qualification stands. Retained minimum migration124/22/32behavior passes and two full historical old-pin failures are explicit. Ready for commit/push/PR only on explicit owner request; no new source changes or publication.

24 November 2026: [bounded date enumeration production candidate](date-enumeration-implementation/README.md) adopts direct date membership with preserved timezone presence/original values on Core 1.81.17. Source4,874cases, package3,509public/20native, six examples and unchanged55type/408rowAPI qualify. Expanded sample16matches/113Unsupported/zeroerrors. Retained migration passes124/22/32behavior cases; two full historical catalogs retain their explicit old-Core pin assertion failures. REQ-009 remains In Progress; no publication.

24 November 2026: [isolated date-enumeration feasibility](date-enumeration-feasibility/README.md) passes428native controls and4,442regression results after three measured expectation updates. API55types/408rows unchanged; expanded sample16matches/113Unsupported/zero errors. Original container comments are already admitted; scalar comments remain refused. Production enumeration behavior and earlier sealed evidence are unchanged.

24 November 2026: [date-enumeration/value-equality contract](date-enumeration/README.md) prepared for review on the Core 1.81.17 baseline candidate. Proposed direct date restrictions preserve timezone presence and original typed representations; no implementation/adoption or new semantic execution is claimed. REQ-009 remains In Progress.

24 November 2026: the development candidate now requires **Core 1.81.17**. New qualification uses this single baseline; earlier two-pin evidence and published beta.1 remain historical and unchanged. [Dependency adoption](core-18117-baseline/README.md).

Base/current main d82e93d023233eb85b15ed203cb04f964054908d; isolated docs/schema-beta-assessment. Owner prioritizes Schema beta before Braid/XmlDb. [Assessment](beta-readiness/ASSESSMENT.md) inventories supported/refused scope, source findings, blockers B01â€“B06 and proposed acceptance checklist. Recommends explicit bounded-beta versus broader-validator choice and API/ADR review before implementation. No engine/specification/dependency/API/version/tag change, beta acceptance or commit/push. Current alpha publication is verified; earlier dossiers remain historical.

Publication: preparation44102733436/publish44106769923; approvedpackageSHA f3f7107e83106746a2f6a83e5f0a8e39fa8f4187e6378c25fa1140d366807b8c; signedSHA6a11b8980b6f7cca68beec160845bff83edf317b51e27fcfd06775da22f48722. Registry indexed, all entries unchanged except signature; fresh NuGet-only23-case consumer and nineCore1.81.2 signatures/payloads verified. Raw publication receipts remain ignored in Core packet. Native full solution272 and45 release controls are distinct catalogs. ADR009/010 still Proposed; C45/globalprofile/performance remain pending.

Next: owner review beta scope/API contract matrix and proposed ADR acceptance. Commit/push only on explicit request per AGENTS. Original owner checkout and sealed evidence preserved.

---

## Hosted metadata filename mismatch identified; local correction â€” 17 November 2026

PR6 merged as `2e7c0aa5ba30cafabb53d46c001d0a4034223d3e`, main44097747001 green. New first-attempt preparation44098084319 passed product272, repeated package23, nine signed Core1.81.2 payload checks and legacy124 cases per lane, then sealing refused `package/services/metadata/core-properties/nuget.psmdcp`. Rejected archive retained:89,416bytes, SHA-256 `b88a25bdaa8f59294aaac775b3c11c79bb442c858943eb73c629a5d081d03a45`. Its OPC relationship points to that normal metadata file; creator NuGet.Packaging7.9.0.0. NuGet upstream source pinned in [correction evidence](package-metadata-correction/README.md) confirms the exact path. The verifier accepted only the older generated-name form; this is a release-controller defect, not an engine/test failure.

Isolated local `fix/schema-package-metadata` adds only that exact metadata path to the existing allowlist, plus positive/near-name refusal coverage.23Python+22Node controls pass. The actual retained archive and actual hosted TRX/dependency/legacy receipts pass corrected local seal/verify without altering bytes. This rehearsal does not make the failed hosted run admissible. Publisher still refuses failed runs; a new successful preparation and independently reviewed manifest/package are required. Original archives and historical dossiers remain sealed.

No commit/push, new preparation, NuGet login, profile-variable/policy change, tag or publication has occurred for this correction. Next: explicit commit/push/PR approval, review/merge/main validation, new preparation-only run. Product/API/semantic/Core/version scope unchanged; full-schema/API/performance acceptance remains separate.

## First hosted preparation refused; diagnostics prepared â€” 17 November 2026

PR #5 merged as `84c0fc9df3df6f4a97a8a459c2c21fca12d25002`; main run44087274600 passed. Preparation-only [run44087538178](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/44087538178), first attempt, passed controls, product272 cases, package23 cases, nine Core signatures/payload checks and legacy124 cases per lane. Sealing refused `Unexpected package content`. Publish was skipped and no eligible package artifact was uploaded. The unexpected entry is unknown: the original error omitted its name, and rejected package bytes were not retained. Local same-source packaging passed the existing allowlist, so it does not prove the hosted cause.

Isolated local `ci/schema-preparation-diagnostics` at the merge adds offending entry names to the refusal and a failure-only `schema-rejected-package-<run>-<attempt>` artifact with seven-day retention. No allowlist change. Eligible artifact names, success requirement, manual default, source/version pins and publisher remain unchanged. Two new diagnostic controls bring local controls to21 Python plus22 Node. Historical trusted-publishing evidence stays sealed. See [diagnostic evidence](preparation-diagnostics/README.md). This candidate is uncommitted/unpushed pending explicit instruction; no rerun or new preparation has been dispatched.

Next: commit/push/PR approval, review/merge/main validation, then a new preparation run rather than rerunning the failed first attempt. Inspect any retained rejected package before proposing a specific acceptance fix. No NuGet policy/profile variable change, login, publication or tag occurred. Earlier89,520-byte local package SHA-256 remains `d9f3ed5897ce30c6069e72a8e651e3648d132251a3c6ef232d8aa946dd3428d6`.

# Schema trusted-publishing route prepared locally - 17 November 2026

Last updated: 2026-11-19

Owner selected NuGet trusted publishing after metadata inspection found Schema has no secrets/variables/environment or publisher workflow configured. Isolated .worktrees/Schema.TrustedPublishing / ci/schema-trusted-publishing based on merged1783d1a. A [trusted-publishing route](TRUSTED_PUBLISHING.md) is prepared locally following the owner's selection. The new release workflow is manual and preparation-only by default; its publisher verifies a successful same-repository/main/first-attempt preparation, the exact reviewed manifest/package and registry absence before OIDC login and again before one push. Product source/version/Core dependencies are unchanged. No workflow dispatch, policy/account update, login or publication has occurred. A hosted preparation will create its own artifact/digest for review; the earlier local package remains preserved.

Release workflow/controller/tests are uncommitted; explicit commit/push instruction is still required by AGENTS. Product src/tests/global.json and package dependencies unchanged. Build0warnings/errors and272product cases pass;19Python+22Node=41separatecontrol cases pass. Release/build YAML parses;11PowerShell bodies parse without execution. A local rehearsal against the actual preserved89,520-byte0.5alpha0.7package verifies source, package/9Core signatures/payloads,272+23case receipts,124legacy cases per lane,seal/verify andregistryGET. It uses all-zero controller placeholder, has no hosted run, and is explicitly ineligible for publication. PyYAML6.0.3 installed only under ignored Core packet for local syntax validation; no product dependency.

Current source/version allowlist is1783d1a99b37e206b10592c24b3a5fa3ac126969/0.5.0-alpha.0.7, legacybaselinec953ebe, SDK10.0.301, Core1.81.2. Manual publish consumes a first-attempt successful release preparation run and exactmanifesthash; no rebuild, duplicate suppression, broad package glob or long-lived APIkey. VariableNUGET_USER (NuGet profile name) and NuGet policy must be configured by owner/explicit authorized action. Policy fields:ownerFytala-Charles/repoBosak.Schema/workflowrelease.yml/environmentblank, packageBosak.Schema, pushnew+versions scope. See docs/TRUSTED_PUBLISHING.md. No trust-policy/account or GitHub setting changes made; no credential requested/read.

Next: review concrete workflow/source-only evidence payload and request explicit commit/push/PR approval. After merge+checks, dispatch preparation only, download and independently review new hosted artifact/manifest, then ask explicit publication approval for that exact run/hash before login/push. Earlier localpackageSHA d9f3ed5897ce30c6069e72a8e651e3648d132251a3c6ef232d8aa946dd3428d6 remains sealed; hosted rebuild has a distinct provenance/digest and cannot be silently substituted. No tag/release/publication/profilefreeze acceptance. Rawlogs/rehearsal/parser/controllers .guard-tmp/schema-trusted-publishing-20261117; source-only dossier docs/trusted-publishing. Originalownercheckouts andsealedpackets preserved.

---

# Schema0.5 package-delivery review - 17 November 2026

Last updated: 2026-11-17

Isolated .worktrees/Schema.Release05Review / release/schema-0.5-review at clean merged9fd4e6a; original Schema checkout remains untouched. The public owned decimal API is merged in [Schema PR #3](https://github.com/Fytala-Charles/Bosak.Schema/pull/3) at9fd4e6a; its272-case standalone main check passed. Core's optional source consumer is refreshed in [Core PR #503](https://github.com/Fytala-Charles/Bosak/pull/503), mergef7b6c995, with269 current-Core cases and all six main checks passing. Standalone/package dependencies remain Core1.81.2; current-Core 1.81.17 source-consumer evidence is a separate lane. The [0.5 package-delivery review](package-0.5-review/README.md) prepares a local prerelease and a package README correction. No Schema package, tag or registry action has been published; global profile/ADR/API-freeze/performance acceptance remains open.

Clean-source MinVer produced0.5.0-alpha.0.6 without tag/Version override. Original unsigned89782-byte nupkgSHAf41d1909d25ae80969697a3ddba5d083ffd22cfaa973a8ffccf628c3957d0bdb preserved. Staging89515-byteSHA d10b32adc1a00da5a2ba9b35fc9941aab17bf798ba01ab58320a582f5050a1c8 changes only package README/metadata; runtimeDLL/XML/legal identical. Directory.Build.props now selects docs/NUGET_README.md, using only absolute HTTPS and an allowed-domain remote logo. This packaging patch is uncommitted; metadata source9fd4e6a identifies assembly source, not an immutable packaging commit. Do not publish either same-version local archive without resolving the review/commit/preparation gates.

API review32->39exportedtypes/278->313declaredrows, seven new types/35rows, no removed/changed legacy row. Full272source tests and23 package-only cases pass. Old124-case test/host/config binaries pass baseline and with onlySchemaDLL replaced; identical identities/non-Schemabytes/config, not248distinctcases. Core package references stay1.81.2, fresh archive/cache/runtimeDLL verified. Build0warnings/errors. Read-onlyNuGetindex/candidate/stable endpoints404 on17November; no package-ID rights/availability guarantee. ADR009/010 remainProposed; stable0.5.0 not prepared, no globalXSD/compatibility/API-freeze/performance acceptance. Existing source+package counts overlap and must not be added.

Rawcandidate archives/caches/binaries/logs/scanner .guard-tmp/schema-05-package-review-20261117; source-only review dossier docs/package-0.5-review. Offline verification and documentation checks must pass before closing. Next: explicit commit/push approval for package-only README correction and synchronized review docs, hosted source qualification, then a new normal MinVer preparation from immutable accepted source. Registry publication is a separate future decision; no API key, tag, publisher workflow, NuGet push, Git commit or push was executed. AGENTS Git rule still requires explicit commit/push instruction. Historical source/proposal receipts preserved.

---

# Public native decimal entry candidate - 17 November 2026

Last updated: 2026-11-17

Isolated worktree `.worktrees/Schema.PublicDecimal`, branch `feature/public-native-decimal-session`, based on local clean Schema df40a17. Original public checkout preserved. The 17 November public-entry candidate implements `NativeDecimalSession`, `NativeDecimalDocument`, immutable options/context and owned results with fixed bounded stage diagnostics. It keeps Core 1.81.2 and the finite backend grammar unchanged. The 0.5 development line has 272 passing cases: 249 implementation cases (243 retained plus six lifecycle/cleanup controls) and 23 separate public-consumer cases without friend access. The consumer also passes through the locally packed Schema binary and published Core dependencies; this repeats its case catalog and is not additive coverage. [Contract and qualification](NATIVE-DECIMAL-PUBLIC-API.md). Hosted review, overall profile acceptance, API freeze and package publication remain separate.

Implementation not committed/pushed. AGENTS.md Git rule requires explicit commit/push instruction; continuation of implementation does not waive it. Exact source/evidence inventory and review payload live in docs/native-decimal-public/2026-11-17. Raw logs/local nupkg and diagnostic scripts stay in the Core workspace .guard-tmp/schema-public-decimal-20261117, with source-only copies in the dossier. First sandbox restore failed NU1900; network-enabled audited build passes. Package-consumer initial command incorrectly passed --source to dotnet test; separate restore then hit command-line source-path normalization; explicit NuGet.Config corrected the harness, and unchanged product/consumer passes. Original errors remain retained. No engine edits, historical Core135-case rerun, C45/global acceptance, package publication, tag or Braid integration.

Next: explicit commit/push approval for this concrete candidate and predecessor local commits aba6967/939ba9a/df40a17, then hosted review. Do not advance Core optional source pin automatically. Braid PR5 is already merged as9fac4441 and main44034731777 green; a focused native smoke review is the next Braid step after Schema hosted review. New native human acceptance has not been performed.

---

Historical handover entries below retain original dates and scope.

# Bosak.Schema agent handover

Last updated: 2026-11-15

## Current source and dependencies

Schema main includes Core 1.81.2 adoption at mergec953ebe0057bea1616d3e4f891f7b0a5fc4bd99b, from reviewed commit 9d1881ef7ccc52e9c756e864e984a6211ae514cc. Four product PackageReference entries and the test provider reference select1.81.2; MinVer remains on the0.4 development line. No new Schema NuGet release/tag is announced. This documentation checkpoint is the commit containing this entry, based on mergedc953ebe; no product/test C# source changes are introduced.

Core 1.81.2 and extension0.2.6 are published. Core's optional Schema source wrapper is updated in Core merge 18946b3125bf3187090877e00f22ea5a1e746118 ([PR #472](https://github.com/Fytala-Charles/Bosak/pull/472)) and pins merged Schema c953ebe with exact LF/CRLF source/test/fixture/legal hashes.

## Qualification and acceptance boundaries

- Standalone Schema:124 source regression cases; zero build warnings/errors in the dependency-adoption qualification.
- Separately retained unchanged Schema/test/configuration lane:124 cases over nine verified published 1.81.2 replacement DLLs. Same case names, not additive coverage.
- Core optional integration:135 cases, including124 upstream, eight price/assertion and three caller stream/reader ownership cases. Hosted integration and typed-price output pass.
- These establish bounded existing compatibility and input ownership. They do not certify full XSD 1.1 structural validation, native assessor/advisor/session adoption, component-universe interchange, concurrent disposal or performance budgets.

[Adoption and exact receipts](CORE-1.81.2-ADOPTION.md), [architecture](ARCHITECTURE.md), [integration](INTEGRATION.md), [registry](FEATURE_REQUESTS.md) and [roadmap](../ROADMAP.md) agree on this scope. Core's scoped release approval/budget deferral does not complete Schema's broader native provider or performance requirements.

## Preserved local work and history

The original pre-sync checkout was still2009018 with uncommitted compatibility/design notes. All42 local input files are preserved: four original canonical files as [raw snapshots](history/2026-11-09-pre-sync/README.md), plus the original historical review inbox and responses at their existing paths. [Hash inventory](DOCUMENTATION-SYNC-2026-11-09.json). Exact input/response bytes, NotSubmitted draft fields and source/proposal identities are unchanged; no acceptance was manufactured. A local safety snapshot and Git stash also retain the pre-sync work.

The separate public native assessment worktree is not advanced or edited by this documentation task. Never copy private Bosak.Licensing source/history, credentials, billing or deployment material into this repository. Schema remains Apache-2.0 with no activation requirement.

## Next work

Current checkpoint: user-requested adapter commit completed as `939ba9a` (feat: integrate native decimal assessment with Core sessions). Follow-up remains uncommitted: eight additional adapter controls, default lookup-name argument fix, internal NativeDecimalSession owned-facade prototype and eight workflow cases. Total 243 = 124 retained + seven probes + 76 backend + 28 adapter + eight facade. Release build: zero warnings/errors. Official PowerShell 7 docs checker and fresh network-enabled NuGet auditing now pass under required host permissions; previous restricted-shell limitations are historical. [Latest evidence](native-session-facade/2026-11-15/README.md), [public proposal](NATIVE-DECIMAL-PUBLIC-API-PROPOSAL.md) and [proposed ADR-010](ADR-010-owned-native-decimal-facade.md) define the actual scope and next work. No public symbols, package pin/version/tag change or overall P01â€“P12/global acceptance. Next: public result/option/diagnostic and ownership contract implementation with an external consumer; separately qualify close/work races and cleanup-failure policy before permanent API acceptance. Earlier receipts remain unchanged.

Latest checkpoint: user requested commit and continuation; backend/profile/probe work committed as `aba6967` (feat: implement bounded native decimal assessment backend), then internal Core adapter work continued without a second commit. NativeSchemaProvider, NativeSchemaInput, NativeSessionNode and NativeSessionRunner now connect actual native assessment to Core 1.81.2 scalar sessions. Twenty adapter cases and 227 total standalone cases pass; Release build has zero warnings/errors. [Adapter design/acceptance map](NATIVE-SESSION-ADAPTER.md) and [receipt](native-session-adapter/2026-11-15/README.md) record exact scope. Reassessment refuses; issued facts/node/container membership is authenticated; input close revokes guarded access; raw work retains actual host leases through canceled drain waits. One shared runner gates overlapping operations, since raw Core lease counts do not enforce sequential work. Engine data(.) raises InvalidOperationException with FOTY0012; direct root.TypedValue raises XPathErrorException. No public API or package pin/version/tag change. Next: remaining bounded-profile controls and public entry point/external consumer review. Broader compatibility/XSD/concurrent-disposal/performance acceptance stays pending. Official PowerShell 7 docs and NuGet audit limitations remain; prior receipts are unchanged.

Native backend checkpoint, 15 November: implemented internal Assessment/NativeDecimalSchema.cs and NativeDecimalAssertion.cs from the adopted basis, with [finite grammar/byte-counting rules](NATIVE-DECIMAL-GRAMMAR.md). NativeDecimalBackendTests adds 76 cases and three authored golden fixtures. Fresh build: zero warnings/errors. Full standalone: 207 passed, zero failed/skipped (124 retained + seven transport probes + 76 backend). [Backend evidence](native-decimal-backend/2026-11-15/README.md) pins current sources, fixtures, dependencies and logs; earlier probe receipts remain historical and unchanged. No public native entry point, Core adapter, full XSD 1.1, API freeze, performance acceptance, tag or release. Next: implement authority/advisor/input/lifetime adapters and a real scalar consumer, then execute missing P01â€“P12 controls. Base HEAD remains 302d6f6b168b692dc053b0160f4babde8ebfad15; all work is uncommitted. Documentation style and public API conventions are unchanged. NuGet audit and official PowerShell 7 documentation execution remain unverified locally.

15 November follow-up: [published Core scalar transport probe](native-session-probe/2026-11-15/README.md) delivered in NativeSessionProbeTests.cs. All seven focused cases and 131 full standalone cases pass, zero skips, with zero build warnings/errors. Test-only issued decimal via `$value`, default compile options, XPath 3.1/XDM 3.1 environment; no structural assessment. Snapshot retains a host lease after Run until snapshot disposal. [Six hashed W3C bodies](NATIVE-DECIMAL-SPECIFICATION-SOURCES.json) and the [semantic adoption basis](NATIVE-DECIMAL-SPECIFICATION-ADOPTION.md) are recorded before backend implementation. No package pin, product API, runtime standards behavior or release/version change. Retained logs and package/runtime/source hashes are in the probe receipt. The complete 131-case standalone count does not alter the separate historical 135-case Core lane. Next: finalize executable finite grammar and byte-counting rules, implement native structural assessment and P01/P02/P05/P08 controls, then authority/advisor/lifetime adapters. All P01â€“P12 remain unqualified as a whole. Local NuGet audit/documentation execution limitations below remain; no commit/push requested.

The first scope is defined in [schema-native-decimal-session-v1](NATIVE-SESSION-PROFILE.md) and [proposed ADR-009](ADR-009-native-decimal-session-profile.md). The focused scalar probe and specification basis are delivered in the follow-up above. Native structural backend and authority/advisor/lifetime adapters remain next. The twelve paired acceptance groups are planned tests, not completed provider evidence. Positive cross-universe handoff and general XSD 1.1 remain separate tasks.

What was built on 15 November: an uncommitted documentation-only profile definition based on HEAD `302d6f6b168b692dc053b0160f4babde8ebfad15`, inspected published Core 1.81.2 contracts and retained historical requirements. No source/test implementation, API acceptance or release. Historical files remain unchanged. Local review baseline: isolated-output build passed with zero warnings/errors; all 124 tests passed with zero skips. NuGet audit was disabled because nuget.org was unreachable, so vulnerability checking is not qualified. Default obj output failed with access denied. The pwsh alias could not launch; Windows PowerShell 5.1 cannot run the PowerShell 7 documentation check. No commit/push was requested.

Select and qualify the next bounded native provider/session profile using the released Core surface and recorded supported/refused requirements. Keep native runtime/lifetime evidence, broader XSD coverage, numerical budgets and any Schema package publication as explicit separate work. Do not revive obsolete1.26.3 or pre-release statements from archived notes as current pins. Commit/push only on explicit user instruction; this documentation synchronization and delivery were explicitly requested.


17 November2026 follow-up: API-CONTRACT-AUDIT/CONTRACT-DECISIONS/API-INVENTORY classify39 published types/313 unchanged rows. Five caught package-only observations: assertion-only unknown-root success, compile diagnostics not propagated, writable descriptor list, directory parent hint and text-prefix sibling resolution. Only self-created temp files accessed/cleaned. No source changes. Proposed next: explicit restricted resolution contract/tests before immutable descriptors and legacy result preconditions. ADR009/010 remain Proposed. Raw diagnostics `.guard-tmp/schema-beta-contract-20261117`; all exceptions caught.


## M2A scope proposal - 19 November 2026

M1 is merged (Schema PR17/Core PR504), with packaged guidance reconciled in Schema PR16. The next [bounded named-complex-type proposal](m2a-named-types/PLAN.md) defines QName references, component reuse, actual Core identity/atomization and explicit refusal controls. Planning only; no runtime/API/pin/publication change or additional passed-test claim. REQ-009 remains In Progress.


## M2A implementation candidate - 19 November 2026

The [named-complex-type slice](m2a-named-types/README.md) is locally implemented and qualified:465source cases(320implementation/145public),145minimum-Core package cases,52current-Core cases and retained124/23/33binary catalogs pass; scopes overlap. Up to16global types and16root declarations, full expanded-name lookup, eager unused-type checks, shared type identity and original Core facts are supported within the decimal-only profile. No Core engine/API/pin or published package/controller change. REQ-009 remains In Progress; broader M2 datatypes/facets/attributes and official W3C qualification remain pending.


## M2B decimal restriction proposal - 19 November 2026

M2A merged in PR18 at6861c04. The next [named-decimal restriction proposal](m2b-decimal-restrictions/PLAN.md) defines direct xs:decimal simple types, selected range/digit facets, actual Core provenance and distinct capacity/Invalid/refusal gates. Planning only: no new runtime/API, semantic adoption, passed-test count or publication. Broader datatypes and attributes follow in separate slices; REQ-009 remains In Progress.


## M2B implementation candidate - 19 November 2026

The [adopted decimal-restriction slice](m2b-decimal-restrictions/README.md) implements named simple types directly based on xs:decimal and six selected range/digit facets, with named original Core provenance.534source cases(324implementation/210public)pass; source/package/retained qualification is recorded in the dossier with overlapping lanes kept separate. Combined16global type ceiling; explicit facet integer capacity256. Named nondecimal types, restriction chains, other facets and attributes/imports remain excluded. No Core engine/API/pin or release/publication change; REQ-009 remains In Progress.


## M2C datatype and owned-value proposal - 19 November 2026

M2B merged in PR19 atfbb4c13. The [next datatype proposal](m2c-builtin-datatypes/PLAN.md) stages strings with an additive owned scalar facade, then Boolean/integer, followed by selected string facets and attributes. Existing DecimalCount/ReadDecimal semantics stay bounded to decimals. Planning only: no new API, datatype adoption, runtime, passed-test count or release change. Exact surface/contract and published-Core feasibility proof are required before implementation. REQ-009 remains In Progress.


## M2C1 concrete surface and Core feasibility - 19 November 2026

The [API review package](m2c-builtin-datatypes/api-review/README.md) and [proposed ADR011](ADR-011-owned-native-scalar-facade.md) define an additive ten-type string/decimal facade without changing old decimal semantics.14synthetic public transport cases pass separately on signed Core1.81.2 and1.81.17, with18package signatures/source/payload identities verified. No new Schema validation or API implementation/acceptance, engine/pin or publication change. Scalar provenance is snapshot-bound; complete-container views are operation-local. Actual mixed Schema node/facade qualification and exact string semantic adoption remain next; REQ-009 is In Progress.


## M2C1 string/decimal implementation candidate - 19 November 2026

The [adopted string/decimal facade](m2c-string-facade/README.md) adds the ten reviewed public types under explicit opt-in and shares the existing owner/gate/cleanup path.614source cases(334implementation/280public)pass, including47authored string cases,23public contract controls,6mixed lifecycle and4actual Core/writer controls. Primitive string text is preserved with explicit UTF16capacity; typed reads retain original facts internally and bounded export preserves parsed CR references on reopen. NativeDecimalSession remains decimal-only. No Boolean/integer/facet/attribute/import expansion, Core engine/pin or release/publication; REQ-009 and overall API/C45 acceptance remain In Progress.


## M2C2 Boolean implementation candidate - 19 November 2026

M2C1 merged in PR20 at16355ea; fresh main CI passes614source cases and54release controls. The [bounded Boolean candidate](m2c-boolean/README.md) adds Boolean=3 and a checked BooleanValue getter to the opt-in facade, actual Boolean provenance/atomization and a fixed256code-unit lexical ceiling before XML-whitespace collapse.671source cases(340implementation/331public)pass locally, with intentional prior-refusal deltas recorded separately. Legacy decimal facade unchanged; Boolean assertions/restrictions and integer support remain excluded. No Core engine/pin or release/publication change; REQ-009 and overall API/C45 acceptance remain In Progress.

## M2C3 exact integer implementation candidate - 19 November 2026

M2C2 merged in PR21 at20cc520; fresh main CI44602002427 passed671source cases and54release controls. The [bounded integer candidate](m2c-integer/README.md) admits built-in xs:integer (a decimal restriction, not a primitive datatype), checked detached BigInteger values and original integer provenance/atomization.748source cases(347implementation/401public)pass locally. Raw lexical ceiling256UTF16code units; MaxNativeCoefficientDigits includes supplied leading zeroes, excludes sign and is enforced before normalization. Existing separate query digit limits can refuse a read without poisoning export/smaller reads. Legacy decimal facade remains decimal-only. Integer assertions, derived families and named integer restrictions/facets remain excluded. Local qualification is not a new release, official W3C-suite conformance or general API/C45 acceptance; no Core engine/pin/controller/publication change. REQ-009 remains In Progress.

## M2D1 named string restriction candidate - 19 November 2026

M2C3 merged in PR22 at014cb28; fresh main CI44609515923 passed748source cases,54release controls and6workload controls. The [named string candidate](m2d-string-restrictions/README.md) adds opt-in direct xs:string restrictions with length/minLength/maxLength and enumeration.837source cases(355implementation/482public)pass locally. Length counts Unicode scalar values; UTF16leaf/enumeration representation limits stay distinct. Exact ordinal enumeration preserves parsed whitespace and Unicode sequence, including XML-normalized facet attributes; duplicate entries are admitted under a16entry ceiling. Named original typed facts/provenance remain; no public API member change. Legacy decimal facade, decimal sibling constraints and assertions remain unchanged. Pattern/regex, whitespace overrides, restriction chains and string assertions remain excluded. REQ-009 stays In Progress; no Core engine/pin or release/controller/publication change or general API/C45 acceptance.

## M2E1 root attribute contract proposal - 19 November 2026

M2D1 merged in PR23 at098fdaf; fresh main CI44614488088 passed837source cases,54release controls and6workload controls. The [root attribute contract](m2e-attributes/CONTRACT.md) and [ADR012](ADR-012-owned-root-attribute-reads.md) propose required/optional local root attributes with separate AttributeCount/ReadAttribute and detached namespace/local-name/scalar entries, preserving leaf indexes.27public-only synthetic Core probes pass on each signed1.81.2/1.81.17 lane, including original attribute facts/provenance and foreign/lifetime refusals. Those overlapping feasibility controls are not new Schema cases or attribute validation. Product source/API/pins and delivered837suite remain unchanged. New API/semantic adoption, actual native validation/atomization and consumer/retained qualification remain required; general API/C45 acceptance and registry publication are not inferred. REQ-009 stays In Progress.

## M2E1 root attribute implementation candidate - 19 November 2026

The [adopted root attribute slice](m2e-root-attributes/README.md) implements the concrete ADR012 proposal locally on098fdaf.950source cases(372implementation/578public)pass, including all837prior outcomes unchanged. Only opt-in local required/optional root attributes are admitted; separate AttributeCount/ReadAttribute and detached NativeAttributeValue name/scalar entries preserve existing leaf indexes. Declaration-order indexing skips absent optionals, distinguishes false/zero/empty, respects namespace forms/XML normalization and uses original native typed facts/provenance. Scalar representation/query/cache and ownership/cancellation/cleanup/export rules remain. Legacy decimal facade, no-attribute root refusal and leaf-attribute exclusion stay unchanged. Defaults/fixed/global refs/groups/wildcards/attribute assertions remain excluded. Local qualification is not hosted CI/new publication or general API/C45 acceptance; no Core engine/pin/controller change. REQ-009 remains In Progress.

## Decimal simple-content root candidate - 20 November 2026

PR24 merged atd4eca99; main CI44689935935 passed950source/54release/6workload controls. The [adopted decimal simple-content slice](decimal-simple-content/README.md) locally adds HasRootScalar/ReadRootScalar, preserving leaf/attribute indexes.1036source cases(386implementation/650public)pass with all950prior outcomes unchanged. Direct xs:decimal/admitted named decimal bases and current root attributes support the isolated unchanged PriceType; the full orders fixture still refuses its other unsupported definitions. Complex root annotation/governing provenance stays distinct from actual decimal atomic type; complex status is independent of no-typed-value, and root string-value uses schema whitespace collapse. Existing element-only FOTY0012, original facts, capacity/cache/gate/disposal and detached export semantics remain. Restriction/complex-base chains, other base families, nested/mixed content and simple-content assertions remain excluded. REQ-009 stays In Progress; no Core engine/pin, new release or general API/C45 acceptance.


## Bounded nested-sequence proposal - 20 November 2026

PR25 merged at c34e9fe; fresh main CI44695518279 passed 1,036 source cases,
54 release controls and six workload controls. The [nested-sequence proposal](nested-sequences/PLAN.md)
defines acyclic named/anonymous element-only nesting, finite occurrences and an
internal terminal-scalar projection preserving existing flat indexes. Proposed
limits are depth 4, 64 expanded element nodes and 16 terminal scalar occurrences
per root. Root attributes remain separate; nested attributes/simple content,
choice/all, recursion, unbounded repetition and nested-profile assertions remain
excluded. Planning only: no new implementation, API, semantic adoption, passed
feature count, Core pin or publication. REQ-009 remains In Progress.


## Nested transport feasibility and semantic adoption - 20 November 2026

The [nested dossier](nested-sequences/FEASIBILITY.md) records 50 public-only synthetic controls per signed
Core1.81.2/1.81.17 lane (13 new, 37 inherited), 18 package signature/source/payload
checks and an actual pre-implementation Schema refusal. These are transport and
baseline controls, not new product cases or nested validation. A separate exact
Structures/XDM adoption now precedes production changes. All production files,
the 1,036-case source catalog, public API and Core pins remain unchanged. Actual
nested assessment and terminal-only projection implementation are next; REQ-009
remains In Progress. No commit/push or publication.


## Nested-sequence implementation candidate - 20 November 2026

The [adopted nested-sequence candidate](nested-sequences/README.md) locally implements acyclic named/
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
54release controls and six workload controls. The [nested-attribute proposal](nested-attributes/PLAN.md)
and proposed ADR014 define separate descendant reads plus immutable owner-element
paths, preserving existing root/terminal indexes. Reuse current local attribute
semantics on nested element-only complex containers, with64potential attribute
uses including root/optional expansions. Planning only: no runtime/API, semantic
adoption or new passed product case. Nested simple content/leaf attributes remain
excluded. REQ-009 and general API/C45 acceptance remain In Progress; published
beta.1, Core pins and release controller are unchanged.


## Nested attribute feasibility and before-code adoption - 20 November 2026

The [nested attribute evidence](nested-attributes/FEASIBILITY.md) records69public-only controls per signed
Core1.81.2/1.81.17lane (19new/50inherited),18signature/source/payload identities
and four actual pre-implementation Schema/API controls. Exact node/fact binding
rejects authentic same-authority facts swapped across owners. Path prototypes
are detached locators, not facade implementation or authority. Separate dated
Structures/Datatypes/XML/XDM semantic adoption now precedes production edits.
Product source/API and1,125source catalog remain unchanged; broader API/C45,
official suite and publication acceptance remain separate. REQ-009 is In Progress.


## Owner-aware nested attribute candidate - 20 November 2026

The [adopted nested-attribute candidate](nested-attributes/README.md) implements separate descendant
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
54release/sixworkload controls and documentation hygiene. The [next proposal](nested-simple-content/PLAN.md)
and proposedADR015 define complex decimal simple-content terminals in existing
ReadScalar order, original complex/atomic provenance and depth4three-segment
attribute-owner paths, with unchanged root reads/budgets and zero public API delta.
Planning only: no production change, semantic adoption or new passed feature case.
Potential NS-062/NA-046compile admissions need explicit before-code baselines and
instance outcomes. REQ-009/generalAPI/C45 remain In Progress; publishedbeta.1 and
Core pins/controller unchanged.


## Nested decimal simple-content implementation - 20 November2026

The [adopted nested decimal candidate](nested-simple-content/README.md) implements direct decimal/named-decimal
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
[Pilot and gap evidence](conformance-pilot/README.md). REQ-009 remains In Progress.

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
[Adoption and qualification](schema-location-hints/README.md). REQ-009 remains In Progress.

## Pilot and hint delivery review â€” 20 November 2026

Fixed baseline harness refusal of untracked production files; 15 controls pass.
Candidate rerun remains 1 validity match / 20 Unsupported / zero mismatches/errors.
Production/runtime bytes and original sealed packets are unchanged. PR title/body
are prepared; no delivery performed pending explicit commit/push request under
AGENTS Git Rules. [Review](schema-location-hints/delivery-review/README.md).

## Anonymous restriction adoption ? 20 November 2026

PR29 merged at1438f719863d0c13f976f1b0eb683e146a3511e5 with the exact reviewed tree.
Main CI44752564556 passes1,302source cases(415implementation/887public), release
refusal controls, six workload controls and documentation hygiene. The next
anonymous local decimal/string restriction adoption is recorded before production
edits. Anonymous identity/provenance transport requires feasibility qualification;
no implementation or new upstream matches yet. NS-051 and six original upstream
eligibility targets are pinned, preserving integer and other profile exclusions.
[Adoption and qualification plan](anonymous-simple-restrictions/README.md). REQ-009 remains In Progress.

## Anonymous restriction feasibility â€” 20 November 2026

Before-code public Core feasibility passes90controls per separately restored
signed1.81.2/1.81.17lane(13newanonymous/77inherited), with18package signatures
and source/archive/cache/runtime identities verified. Original anonymous simple
type handles survive node atomization/direct reads, repeated/distinct identity,
foreign refusal and expiry. Six separate actual Schema baseline controls pass;
anonymous types still refuse. No production/API/pin/package or upstream outcome
change. Native implementation and source/package/retained qualification remain.
[Before-code evidence](anonymous-simple-restrictions/FEASIBILITY.md). REQ-009 remains In Progress.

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
[Implementation and qualification](anonymous-simple-restrictions/implementation/README.md). REQ-009 remains In Progress.

## Anonymous restriction delivery review â€” 20 November 2026

No blocking self-review findings; six original packets/corpus and candidate
source/runtime hashes verified. No code changes during review; 1,373source
qualification remains applicable. PR title/body prepared with route and evidence
limits explicit. No staging/commit/push/PR pending explicit owner request under
AGENTS Git Rules. [Review and proposed PR](anonymous-simple-restrictions/delivery-review/README.md).

## Specification priorities after PR30 ? 20 November 2026

PR30 is merged at5bfbb1e798cdf18bac6ac7bb15705b1a0e50bc65 with the exact reviewed
a637a5d tree. The remaining frozen14Unsupported cases comprise10schema compile
refusals and4instance refusals; the pilot stays7validitymatches/0mismatches/errors.
Next recommendation is bounded direct integer restrictions, followed by separately
contracted typed-node integration and other ranked gaps. The integer contract is
proposed only: no adoption, engine change or new outcomes. GeneralCoreC45/query
acceptance remains separate; published beta.1 and all Core pins remain unchanged.
[Ranked gaps and next contract](specification-next/README.md). REQ-009 remains In Progress.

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
[Adoption and qualification](integer-restrictions/README.md). REQ-009 remains In Progress.

## Integer restriction delivery review â€” 20 November 2026

No blocking self-review findings. Nine packets, original corpus, candidate hashes
and protected prior payloads verify; no source/runtime change during review.
1,482source qualification remains applicable. Exact PR title/body is prepared
with two opt-in admissions, unchanged legacy M2B-54 and selected9/12pilot limits
explicit. No staging/commit/push/PR pending explicit request under AGENTS Git Rules.
[Review and proposed PR](integer-restrictions/delivery-review/README.md).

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
[Contract, proposed API and qualification](typed-node-contract/README.md). REQ-009 remains In Progress.

## Actual native node-data feasibility â€” 20 November 2026

Actual native original-node data feasibility passes73controls per signed
Core1.81.2/1.81.17lane and eight before-code controls. The isolated two-file
candidate preserves all1,482existing named test outcomes on minimum Core and
API52types/392rows;18Core signatures/payload identities verify. Native nodes need
the guarded original-fact interface in addition to explicit provider mode/context.
Core FOTY0012 is InvalidOperationException; proposed facade mapping/adoption/API
review remain pending. Production source/guards/API/Corepins and frozen9/12pilot
are unchanged; this is native transport feasibility, not new XSD conformance.
[Native evidence and remaining decisions](typed-node-contract/FEASIBILITY.md). REQ-009 remains In Progress.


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
and the existing decimal/scalar facades are unchanged. See [implementation adoption](native-node-data/ADOPTION.md).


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
still pending. Qualification and sealed packets are unchanged. [Review and prepared delivery](native-node-data-review/README.md).


## Bounded ADR-016/API accepted ? 20 November 2026

The owner accepted the reviewed two-type/seven-method owned original-node data
contract and authorized commit, push and PR delivery. This dated acceptance
supersedes historical pending-owner-acceptance wording in the sealed ADR/proposal,
feasibility, implementation and review packets; those originals remain unchanged.
All qualified source/binary identities remain unchanged. General C45/ADR006,
full-XSD/general XPath and release/publication decisions remain separate.
[Owner acceptance](<native-node-data-acceptance/README.md>).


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

See [bounded string assertion evidence](string-assertions/README.md) for adoption, seven explicit authored admissions and qualification.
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
No commit/push has been performed. See [string assertion evidence](string-assertions/README.md).


### String assertion delivery review ? 20 November 2026

Local code/contract review found no blocking implementation issue. The six sealed
packets, qualified source/binary identities, exact seven authored admissions and
unchanged frozen corpus verify. Other 180 rows in the three amended fixture files
are unchanged. PR title/body are prepared; explicit commit/push/PR authorization
is pending. No implementation or qualification result changed in this review.
[Review and prepared delivery](string-assertions-review/README.md).


### String assertion delivery authorized ? 20 November 2026

The owner approved commit, push and open PR for the reviewed bounded slice.
The qualified implementation and sealed evidence are unchanged. Earlier pending
statements are historical; merge and publication remain separate.
[Delivery authorization](string-assertions-delivery/README.md).


### PR33 lifecycle-test correction ? 20 November 2026

The initial hosted run failed two pre-existing lifecycle entry waits under
concurrent blocking-worker load. Dedicated test-only workers now run the same
barrier protocol across eight lifecycle classes; assertions/timeouts are unchanged.
All25focused lifecycle and1,886full source cases pass with unchanged named outcomes.
Product source/API and prior package/pilot/signature evidence are unchanged.
[Original failure and correction](<string-assertions-ci/README.md>).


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
[Contract and qualification plan](<xsi-type-contract/README.md>).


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
[Native feasibility and preserved iterations](<xsi-type-contract/FEASIBILITY.md>).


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
[Implementation qualification](<xsi-type-contract/implementation/README.md>).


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
[Merge receipt, ranked gaps and next contract](<post-xsi-type/README.md>).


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
is Structures3.17.2. [Contract, adoption and receipts](<namespace-form/README.md>).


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
[Merge evidence and contract](<complex-simple-restriction/README.md>).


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
consumer/binary/pilot qualification. [Feasibility and receipts](<complex-simple-restriction/FEASIBILITY.md>).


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
from context-item/inherited assertions. [Implementation and exact receipts](<complex-simple-restriction/IMPLEMENTATION.md>).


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
[Contract and review evidence](<integer-simple-content/README.md>).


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
[Native feasibility and preserved evidence](<integer-simple-content/FEASIBILITY.md>).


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
[Implementation and exact qualification receipts](<integer-simple-content/IMPLEMENTATION.md>).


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
[Proposed assertion contract and review evidence](<contextual-assertions/README.md>).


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
[Native feasibility and preserved evidence](<contextual-assertions/FEASIBILITY.md>).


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
[Implementation and exact qualification receipts](<contextual-assertions/IMPLEMENTATION.md>).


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
[Contract and review evidence](<structural-assertions/README.md>).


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
[Scoped native results and preserved receipts](<structural-assertions/EMPTY-VALUE-FEASIBILITY.md>).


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
[Native feasibility and exact preserved receipts](<structural-assertions/FEASIBILITY.md>).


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
[Implementation and qualification receipts](<structural-assertions/IMPLEMENTATION.md>).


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
[Expanded sample, rankings and exact evidence](<expanded-conformance/README.md>).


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
[Contract, exact review pins and measured Core capability](<string-patterns/README.md>).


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
[Native feasibility and exact preserved receipts](<string-patterns/FEASIBILITY.md>).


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
See the [implementation and qualification](string-patterns/IMPLEMENTATION.md).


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
[Contract and next feasibility gates](simple-typed-roots/README.md).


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
[Feasibility and preserved receipts](simple-typed-roots/FEASIBILITY.md).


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
[Implementation and exact qualification](simple-typed-roots/IMPLEMENTATION.md).


## Simple-root Git delivery review - 22 November 2026

The owner requested commit, push and PR review. Review corrected one comment-only
history version in NativeSchemaDocument from0.8to0.9; no executable code changed.
Original sealed qualification inputs/package remain immutable. The separate
[delivery correction](simple-typed-roots/delivery-review/HEADER-CORRECTION.json)
maps exact qualified/delivered source hashes. PR CI verifies the final source.
Author review found no blocking behavior issue; this is not independent approval.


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
[Contract and next feasibility gates](derived-integer-types/README.md).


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
[Native feasibility and preserved receipts](derived-integer-types/FEASIBILITY.md).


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
[Implementation and exact qualification](derived-integer-types/IMPLEMENTATION.md).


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
[Contract and next feasibility gates](particles/README.md).


### 23 November 2026 â€” merged integer support; isolated choice feasibility

PR #42 merged as `aa07e801ad5f2d89ebccd7299a4f539800e20df1`; main CI `45139587221` passed 3,620 source tests. The [bounded choice experiment](particles/CHOICE-FEASIBILITY.md) passes 119 controls per Core pin and all 3,620 unchanged source tests, with zero public API delta. Production inputs and published packages remain unchanged. Choice production adoption and full qualification are next; `xs:all` remains a separate deferred phase. Earlier pre-merge contract receipts remain historical evidence.


### 23 November 2026 - bounded choice production candidate

The [bounded root choice implementation](particles/IMPLEMENTATION.md) is qualified: 3,739 source tests (1,191 internal / 2,548 public), 2,548 package consumers per Core pin, 65 current-package native controls and retained callers 124/23/33 pass. All 3,620 prior source names/outcomes remain unchanged; 119 controls are added. API 54/401 has zero delta. Frozen pilot stays 21 matches; expanded stays 8 matches / 121 Unsupported / zero errors, with six explicit first-refusal reason changes per pin. Eighteen signed Core identities and signed beta.1 verify. Local unsigned alpha.0.34 only; published beta, pins and controllers unchanged. NuGet advisory endpoints were unavailable; no fresh vulnerability-data assessment is claimed. Choice is bounded and opt-in; xs:all remains excluded and is the next separate phase after review/delivery and merge verification. No commit/push/publication.


### 23 November 2026 - choice merged; separate all-group contract

PR43 merged as `724d834b7e2cf1353bdacf100802ff29866c8c71`; main CI45168029488 passes all 3,739 source tests and supporting checks. Next is the [bounded root all-group proposal](all-particles/README.md): 43 unexecuted XML plans, 20 actual-native gates and three unchanged original co-blocked examples. It explicitly records 18 proposed changes among 23 existing authored refusal controls, preserving payloads and IDs. This is contract review only: all semantics, production source/tests, API, Core pins, packages and release controllers are unchanged. Native feasibility precedes separate production adoption and qualification. No new commit, push or publication.


### 23 November 2026 - isolated all-group feasibility

The [bounded all-group scratch candidate](all-particles/FEASIBILITY.md) passes 146 controls per signed Core pin, with 86 unchanged-production baseline refusals per pin. All 3,739 original source names/stimuli remain: the initial run has exactly 18 predeclared all-refusal failures; scratch-only expected compile reconciliation passes 1,191 internal and 2,548 public tests. Production source/tests remain unchanged. Original physical order, declaration/governing type, optional-group/member rules, FOTY0012, sum budgets and lifetime pass; API54/401zero delta and18signed Core identities verify. Three original all schemas remain Unsupported; no new full corpus/package/retained run or publication. Next is separate production adoption and full qualification, explicitly recording the18authored admissions. No commit/push.


### 23 November 2026 - bounded all-group production candidate

The [bounded all-group implementation](all-particles/IMPLEMENTATION.md) is qualified: 3,885 source tests (1,251 internal / 2,634 public), 2,634 package consumers per Core pin, 60 current-package native controls and retained 124/23/33 pass. All 3,739 previous names/stimuli remain, with 18 explicit measured compile expectation changes and 146 new controls. API 54/401 zero delta; 18 signed Core identities and signed beta.1 verify. Frozen stays 21 matches; expanded stays 8 matches / 121 Unsupported / zero errors, with six explicit first-refusal changes per pin. Exact packaged all/unsignedLong examples pass; advisory checks enabled after network retry. Local unsigned alpha.0.35 only; beta/pins/controllers unchanged. Next: explicit Git delivery/review and merge/main verification, then re-rank remaining specification coverage. No commit/push/publication.


### 24 November 2026 - all groups merged; specification priorities reassessed

PR44 merged as `b08187d5f59f47a068737154ecdd6872506d3a88`; main CI45382084851 passes 3,885 source tests and supporting checks. The [post-particle coverage reassessment](post-particle-coverage/README.md) reuses the qualified 23 November sample: 8 matches / 121 Unsupported / zero errors, with no new corpus run or coverage percentage. Next recommended contract is bounded integer enumeration, followed by date/time transport design and wider Unicode regex support; schema assembly and implicit anyType remain separate dependencies. Source/test/build inputs, API, Core pins and packages are unchanged. Earlier matrices, rankings and seals remain historical; no new semantic adoption, commit/push or publication.


### 24 November 2026 - integer-enumeration contract prepared

The [bounded integer-enumeration contract](integer-enumeration/README.md) proposes value-space membership for existing integer families and placements, with 105 unexecuted XML cases and 18 native gates. Exact specification/source pins distinguish base-type entry validity from sibling intersections, preserve inheritance and define capacities. Static expectation impacts and a retained original-fixture Invalid-only harness assumption are recorded for measured reconciliation; upstream validities and payloads stay unchanged. No semantic adoption or product/API/Core/package change. Next: isolated native feasibility, then separate production adoption and qualification. No commit/push/publication.


### 24 November 2026 - isolated integer-enumeration feasibility

The [isolated candidate](integer-enumeration/FEASIBILITY.md) passes 261 controls per signed Core pin and 210 unchanged-baseline refusals per pin. One authored attribute-only root is retained as Unsupported; IE-073Q explicitly qualifies the supported attribute placement without widening grammar. Initial source regression has 10 measured expectation failures; scratch-only expectation/upstream-validity reconciliation passes all 3,885 prior test names with no removal or rename. Two original schemas compile Valid and their instances match preserved upstream valid/invalid outcomes. API 54/401 has zero delta and 18 signed Core identities verify. Production source/tests and earlier seals remain unchanged. Next: separate production adoption and full qualification; no commit/push/publication.


### 24 November 2026 - integer-enumeration production qualification

The [bounded integer-enumeration implementation](integer-enumeration/IMPLEMENTATION.md) passes 4,146 source tests (1,300 internal / 2,846 public), 2,846 package consumers per Core pin, 49 packaged native controls and retained callers 124/23/33. All 3,885 prior source names remain; 261 controls are added and ten measured expectations plus the original-fixture harness assumption are explicitly reconciled. API54/401 zero delta; 18 signed Core identities and published beta.1 verify. Frozen stays 21 matches; expanded is now 10 matches /119 Unsupported /zero errors, with exactly two original integer-enumeration admissions per pin. Integer membership is bounded to existing types/placements; original IE-073 remains Unsupported and its qualified variant is separate. Local unsigned alpha.0.37 only; no publication, pin/controller change or full XSD/PSVI claim. Next: explicit Git delivery/review and merge verification, then separate date/time transport design.


### 24 November 2026 - PR45 merged; date/time transport proposal

PR45 merged as 2eb999052188a872a54548c71c378d6a05a8cc3c; main CI45407113398 passes 4,146 source tests and supporting checks. The [calendar representation contract](date-time-transport/README.md) and proposed ADR018 recommend xs:date feasibility first, with exact year/month/day and optional timezone; dateTime/time need separate exact fractional-second transport review because both pinned Core carriers store milliseconds. There are 37 unexecuted root XML plans and 18 unexecuted native gates. Nine original calendar cases retain additional obligations; no admission forecast or new corpus execution. All 323 production inputs and earlier seals remain unchanged. No semantic adoption, public API, Core pin, source/test/package change or publication. Next: isolated package-only date transport feasibility and API review before native semantic adoption.


### 24 November 2026 - date transport preflight reaches boundary stop

The [package-only date preflight](date-transport-preflight/README.md) measures32 component round-trips and28 expected formatter results per Core pin; all four long.MinValue/zone combinations throw caught OverflowException. Both actual Schema facades still refuse xs:date. No native facts, detached facade, lifetime or validation success is claimed. The original full-Int64 proposal is preserved; a separate bound revision proposes excluding long.MinValue before the next isolated native experiment. All18 native gates remain pending. Eighteen unchanged Core archives/runtime payloads and two fresh Core signatures verify; all323 production inputs and59 earlier packets stay unchanged. No production/API/pin/package change, semantic adoption, commit/push or publication.


### 24 November 2026 - revised native date feasibility

The [isolated date candidate](native-date-feasibility/README.md) passes 99 uniquely labelled native controls and 4,147 scratch source cases per signed Core pin (1,301 internal / 2,846 public). All 4,146 original logical cases remain, with one explicit expected-outcome display rename and one newly eligible AL-008 identity case. Nine measured semantic failures are reconciled in isolated copies; the current lane additionally adjusts its hard-coded minimum-version assertion. The revised interval excludes long.MinValue; original sealed proposal and formatter failures remain intact. API preserves 401 rows and proposes seven additions (55 types / 408 rows). Eighteen signed Core payloads and two fresh Core signatures verify. All 323 production inputs and 60 prior seals stay unchanged. Native original-node facts, both public facades, ownership, cancellation, export and lifetime are measured; full packaged/retained/corpus qualification remains. Date complex simple content and temporal facets remain excluded. No production adoption, source/API/pin/package change, commit/push or publication. Next: separate production adoption and full qualification.


### 24 November 2026 - bounded native date production candidate

The [native date implementation](native-date-implementation/README.md) passes 4,246 source tests (1,308 internal / 2,938 public), 2,938 package consumers per Core pin, seven packaged native identity controls and retained124/23/33. Original4,146 logical cases remain with one explicit display rename,99 new controls and one newly eligible original AL-008 identity case; measured expectations are reconciled explicitly. API preserves401rows and adds seven (55types/408rows);18signed Core identities and published beta.1 verify. Frozen stays21matches; expanded now12matches/117Unsupported/zeroerrors: two original date admissions and one unchanged wildcard refusal with changed first reason. Exact packaged date/enumeration/all/unsignedLong examples pass; normal advisory checks stay enabled. Year interval excludes only long.MinValue within the signed representation; temporal facets and dateTime/time remain separate. Local unsigned alpha.0.40 only. Earlier61packets stay intact; no publication or Corepin/controller change. Next: explicit Git delivery/review and merge verification, then updated coverage reassessment.


### 24 November 2026 - PR46 merged; calendar gaps reassessed

PR46 merged as 383914562d89d3f7fad3a6a60cf4e29884cce912; main CI45426915018 passes 4,246 source tests. The [post-date reassessment](post-date-coverage/README.md) reuses the qualified sample of 12 matches / 117 Unsupported / zero errors, with no new execution. Nine calendar cases split into two delivered date matches, two date simple-content extensions, two mixed-content cases, two enumerations and one bound. Recommended next contract is bounded date simple-content extension with accurate complex-governing/atomic-date identity and an explicit guard against decimal restriction fallback. Date equality/facets and exact-seconds Core transport remain distinct follow-ups. All 328 production inputs and 62 earlier packets remain unchanged. No semantic adoption, API/source/test/pin/package change, commit/push or publication.


### 24 November 2026 - date simple-content contract prepared

The [bounded date simple-content contract](date-simple-content/README.md) defines named/anonymous roots and terminals, existing attribute uses, distinct complex G versus atomic date A, retained capacities and explicit derivation exclusions. It contains 77 unexecuted XML proposals and 18 native gates plus two unchanged original trials, without an admission forecast. Ordinary extra attributes are Invalid within this proposed date-extension closure even with zero uses; older profile behavior stays unchanged. Date complex restriction must be refused before decimal fallback. Static expectation impacts are recorded; no source/native/corpus execution or semantic adoption occurs. All 328 production inputs and 63 prior packets remain unchanged. Next: separate experimental adoption and isolated native feasibility on both signed Core pins. No API/pin/package change, commit/push or publication.


### 24 November 2026 - date simple-content isolated feasibility

The [isolated date extension candidate](date-simple-content-feasibility/README.md) passes 196 native controls per signed Core pin, including all 77 authored payloads on both facades, actual G/atomic-A identities and both unchanged original upstream trials matching their validities. All 4,246 original source names pass after one measured date-extension expectation correction in scratch copies; the current lane also adjusts its known minimum-version assertion. API remains55types/408rows with zero delta;18signed Core payloads and two fresh Core signatures verify. Three isolated source overlays implement date extension, scoped ordinary attribute closure and the date-restriction fallback guard. An initial nested-operation diagnostic error was corrected without source bypass; all receipts remain. All 328 production inputs and64 earlier packets remain unchanged. No production semantic adoption, source/API/pin/package change or full corpus/package/retained run. Next: separate production adoption and full qualification. No commit/push/publication.


### 24 November 2026 - date simple-content production candidate

The [date extension implementation](date-simple-content-implementation/README.md) passes 4,442 source tests (1,345 internal / 3,097 public), 3,097 package consumers per Core pin, 37 packaged identity controls and retained124/23/33. All4,246 prior source names/stimuli remain;196 controls are added, and the single measured factory refusal is explicitly reconciled. Actual complex G versus atomic date A, scoped closed attributes including zero uses and date-restriction fallback refusal are qualified. API55types/408rows has zero delta;18signed Core identities and published beta.1 verify. Frozen stays21matches; expanded now14matches/115Unsupported/zeroerrors, with exactlytwo original date-extension admissions per pin and no other row changes. Five exact packaged examples pass after a stale README exclusion was corrected without changing the DLL. Local unsigned alpha.0.43 only;65earlier packets intact. No publication/Corepin/controller change. Next: explicit Git delivery/review and merge verification, then separate date-enumeration/equality work.

## Datatype composition candidate â€” 25 November 2026

The 0.8 development candidate qualifies DT-101â€“DT-180: bounded hexBinary/base64Binary/QName values through both native facades, finite facets, original namespace contexts, actual owned Core provenance and detached immutable reads. All 11,848 source tests and 10,308 overlapping fresh package-only tests pass; all nine Core1.86.0 signed archives/DLLs match publication. API review preserves 55 exported type names and all existing members, adding seven reflection rows. The frozen pilot remains 21 matches; expanded samples now have20matches/109Unsupported/zero errors. Lists/unions (DT-181â€“DT-300) remain planned. No Schema publication, public query factory or full-XSD/C45 acceptance. [Scope and evidence](datatypes-200/README.md).

## Native list and union candidate â€” 25 November 2026

All 200 datatype contracts (DT-101â€“DT-300) are qualified in the 0.9 development candidate: binary/QName values plus bounded lists/unions, original member provenance and six immutable item-read methods. All 12,907 source tests (1,551 internal / 11,356 public) and 11,356 overlapping fresh package-only public tests pass; all nine signed Core 1.86.0 archives/DLLs match publication. API review preserves 55 exported type names and all earlier members, adding six item-read methods in this phase. The frozen pilot remains 21 matches; the expanded 129 cases now have 25 matches / 104 Unsupported / zero errors. Prior atomic/calendar packets and original upstream fixtures remain unchanged. These are behavioral contracts; they do not represent 200 new XSD features or complete specification coverage. No registry publication, public query factory or full-XSD/C45 acceptance. [Scope and sealed evidence](datatypes-200/README.md).

## Native text datatype candidate â€” 26 November 2026

The 0.10 development candidate qualifies all 200 text contracts, TX-301â€“TX-500: normalizedString, token, language, XML Name/NCName/NMTOKEN, nonempty NMTOKENS and inherited finite string facets. All 14,548 source tests (1,567 internal / 12,981 public) and 12,981 overlapping fresh package-only public tests pass. Sixteen actual Core proof controls and 25 lifecycle/context controls supplement the 1,600 catalog checks. The public API remains 55 exported type names / 630 reflection rows, with zero additions or removals. All nine Core1.86.0 signed archives/DLLs match publication. Frozen21 and expanded25matches/104Unsupported retain zero mismatches or harness errors. Thirty historical contexts are reconciled with original fixture bytes unchanged. This is bounded behavioral coverage; no full-XSD/C45, public query factory or registry publication. [Scope and evidence](text-200/README.md).

## Conditional inclusion feasibility and chameleon preflight - 28 November 2026

The isolated minVersion/maxVersion experiment passes 31,533 source tests (2,234 internal / 29,299 public), preserving all 31,387 prior names and fixtures. Its 69 authored contracts through both facades plus eight native proofs add 146 experimental checks. Identical authored payloads have 138 passing production-baseline checks with explicit baseline expectations. API 55/663 and nine signed Core 1.86.0 payloads match. The unchanged original vc004/vc003 recovered-catalog case now matches through both experimental facades; shipping production still refuses it. Single-text samples remain pilot 21, structural 75 matches / 54 Unsupported and datatype 584 / 14, with zero mismatches/errors. Production source/tests/API/Core/version/controllers are unchanged; no new full package qualification or publication is claimed. [Scope and evidence](conditional-inclusion-feasibility/README.md). Next is separate production adoption/full qualification, followed by bounded chameleon context feasibility.

## Bounded schema version filtering (29 November 2026)

Development 0.55 applies bounded minVersion and maxVersion filtering at fixed XSD 1.1 before native schema checks and catalog discovery. The local candidate passes 31,533 source tests and 29,299 overlapping exact-package consumer tests. The original recovered vc004 case passes through both catalog facades. Type and facet availability predicates remain Unsupported on retained nodes. API 55/663 and nine signed Core 1.86.0 payloads match the prior qualified identities. [Scope and qualification](version-filtering/README.md). Local candidate based on bf4bb4b. Reviewed delivery and exact-main verification are pending.

## Bounded chameleon source contexts (29 November 2026)

Development 0.56 supports bounded chameleon projection for named scalar restrictions in explicit closed catalogs. The source URI and effective namespace govern reuse. Canonical projected types retain a private original-source coordinate. Version filtering precedes projection, and QName literals retain their source scope. [Scope and adoption](chameleon-context/README.md). The local candidate is based on 83b0279. Reviewed delivery is pending.

## Draft scope for the next beta

1 December 2026. The beta scope draft uses the qualified 0.56 candidate. The initial exact-binary corpus covers invoice, SKU and orders through both catalog facades. [Scope and outcomes](beta-release-scope/README.md)

## Published beta compatibility review

1 December 2026. Exact beta.1 and 0.56 packages have zero removed public reflection rows. The retained invoice caller exposes expanded namespaced decimal admission, which requires review before scope freeze. [Compatibility review](beta-release-scope/COMPATIBILITY.md)

## 0.56.0 qualification gates

1 December 2026. Fresh Release source, exact-package consumer, frozen upstream replay and invoice checks passed. PR #128 has green hosted checks on the scoped candidate. The consumer corpus and packaging designation remain open. [Qualification and release gates](beta-release-scope/RELEASE-056.md)

## Approved 0.56.0 scope

1 December 2026. The owner approved the bounded scope, public invoice gate and observed namespaced decimal behavior. The beta designation remains open. [Approval and release gates](beta-release-scope/RELEASE-056.md)

## Unicode digit escape candidate (1 December 2026)

The Unicode digit escape implementation is in the isolated `experiment/schema-unicode-digit-pattern` worktree at base `c90177d6c524c1063fa521c37495819f38c469b3`. The original SKU moved from Unsupported to Valid in both catalog facades. Frozen pilot, structural and datatype result rows match the prior qualification. [Scope and evidence](unicode-digit-pattern/README.md).

## XSD word escape candidate (1 December 2026)

The XSD word escape candidate follows the package-qualified Unicode digit escape at 17c764e9f698b3da3a7dc46c2d2fa9d4a3bc5dfa. SP-053 moves from Unsupported at compile time to Valid at assessment in both facades. [Scope and evidence](word-pattern-escapes/README.md).

## XSD name and nondigit escape candidate (1 December 2026)

The name and nondigit escape candidate follows a16d30ecf12892f41a79d9d296d1b2dcd1dd74f7. The original SP-052 instance validates in both facades and the original NP-067 instance is rejected at assessment. [Scope and evidence](name-and-nondigit-pattern-escapes/README.md).

## XSD Unicode general-category escape candidate (1 December 2026)

The category escape candidate follows d5536e7eea81210d19bac67be4c7268cdd1fed55. The frozen datatype cohort gains one match, duration_pattern001_1103.v, verified in both catalog facades. [Scope and evidence](unicode-general-category-patterns/README.md).

## XSD Unicode block and class subtraction candidate (1 December 2026)

The block and subtraction candidate follows 0a4459744bc4cc5e226df195c1e1694d6a572806. The frozen cohort outcomes reproduce the previous candidate. SP-049 changes from compile Unsupported to assessment Invalid. [Unicode block evidence](unicode-block-patterns/README.md) ? [Subtraction evidence](character-class-subtraction/README.md).

## Atomic xsi:type selection on anyType roots (1 December 2026)

The anyType scalar root candidate follows the local block and subtraction candidate. Original dtZ86723 is now Invalid in both catalog facades. Nested and user-defined selections stay outside this profile. [Scope and evidence](anytype-root-scalar-selection/README.md).

## Extended sequence terminal occurrences (1 December 2026)

The extended sequence terminal candidate follows 8d8eb775678a70106e90a1a3707222de21010dd1. Both catalog facades match three newly assessed datatype cases. [Scope and evidence](extended-terminal-occurrences/README.md).

## Integer assertion facets (1 December 2026)

The integer assertion facet candidate follows cfb358dd1d9254c7c6155efaa2f6eefa7aa74410. Both catalog facades validate the original IBM equality and modulo cases. [Scope and evidence](integer-assertion-facets/README.md).

## String assertion facets (1 December 2026)

The string assertion facet candidate follows 19b9a072092c13078e19296affc97c794704bb87. Both catalog facades match four original string assertion fixtures. [Scope and evidence](string-assertion-facets/README.md).

## Provided value constraints on xs:anyType (1 December 2026)

The anyType supplied value constraint candidate follows ab7ab09598e89a13646245f812ceb03744e36b5e. Both catalog facades match four original default and fixed cases. [Scope and evidence](anytype-provided-value-constraints/README.md).

## Integer-list simple-content assertions (1 December 2026)

The integer-list assertion candidate follows fde1f36ead256839e9b83e47948bbe5d22c28e8c. Both catalog facades match both original IBM assert_035 cases. [Scope and evidence](integer-list-content-assertions/README.md).

## Global substitution member type inheritance (1 December 2026)

The substitution member type candidate follows 6f41c4359c649eb98b7041768c6cc5d1335db4e4. Both catalog facades match both original typeDef00204m1 cases. [Scope and evidence](substitution-member-root-type/README.md).

## Closed sequence substitution (1 December 2026)

The sequence substitution candidate follows 13c3be19ef3760c7ce93ba390b93978706f91d5e. The frozen results reproduce the baseline. Both catalog facades validate the original authored substitution cases. [Scope and evidence](sequence-substitution-members/README.md).

## Closed choice and all substitution (1 December 2026)

The choice/all substitution candidate follows f1db79d50810340cf172f2f71be34e1014793686. Frozen rows reproduce the baseline, and focused catalog cases verify both facades. [Scope and evidence](choice-all-substitution-members/README.md).

## Explicit block controls on global atomic elements (1 December 2026)

The global element block candidate follows a0ac84f4b4e48bf2bde269e8b38bd3fb45350c8d. Frozen rows reproduce the baseline, and 18 focused catalog observations verify both facades. [Scope and evidence](global-element-substitution-blocks/README.md).

## Substitution-only schema block defaults (1 December 2026)

The substitution block default candidate follows fc3eb2074e4b86b8df8a83b49c0302c1aa049ab1. Frozen rows reproduce the baseline, and six focused catalog observations verify both facades. [Scope and evidence](schema-substitution-block-default/README.md).

## Direct restriction substitution members (1 December 2026)

The direct restriction substitution candidate follows 5a1fed98e402ef3214a6c8eddf76263a8922671d. Frozen rows reproduce the baseline. Both facades pass focused catalog controls. [Scope and evidence](direct-restriction-substitution-members/README.md).

## Atomic restriction-chain substitution (2 December 2026)

The atomic restriction-chain candidate follows 5aa4b55f890c1029f8b6110bc029d8a3d428fd6c. [Scope and evidence](atomic-restriction-chain-substitution/README.md).

## Transitive substitution affiliations (2026-12-02)

The transitive affiliation candidate follows f83735fc1cc6f5839fbe18e0d3bd50996dc599bb. Verification uses both native catalog facades and the existing frozen replays. [Scope and evidence](substitution-affiliation-chains/ADOPTION.md).

## Multiple substitution heads (2026-12-02)

The multiple-head candidate follows 245d2cfe01cbff21af4a39c883f875bf6917c03c. Verification exercises both public catalog facades and the existing frozen replays. [Scope and evidence](multiple-substitution-heads/ADOPTION.md).

## Inline substitution member types (2026-12-02)

The inline substitution member candidate follows 2af61f1d580dc53ff4b31cbb0b2e2cd7278d47a0. Verification exercises both public catalog facades and the existing frozen replays. [Scope and evidence](inline-substitution-member-types/ADOPTION.md).

## Element final for substitution affiliations (2026-12-02)

The explicit element final candidate follows db39ae94b2f33203338ee65636a2ae59685f2312. Verification exercises both public catalog facades and the existing frozen replays. [Scope and evidence](element-substitution-final/ADOPTION.md).

## Integer substitution under decimal heads (2026-12-02)

The integer-to-decimal substitution candidate follows f190664290973d1d924246a021af21ac41228285. Verification exercises both public catalog facades and the existing frozen replays. [Scope and evidence](integer-decimal-substitution/ADOPTION.md).

## Schema-wide element blocking (2026-12-02)

The schema block default candidate follows 8427f2a708e5cacff18ab0fae9a2b5db27250da3. Verification exercises both public catalog facades and the existing frozen replays. [Scope and evidence](schema-block-default/ADOPTION.md).

## Empty substitution-head lists (2026-12-02)

The empty substitution-head list candidate follows 60f6d79d70fe9b34a817224eeb7ea6b8738e8c5b. Verification exercises both public catalog facades and the existing frozen replays. [Scope and evidence](empty-substitution-head-lists/ADOPTION.md).

## List restrictions in substitution groups (2026-12-02)

The list restriction substitution candidate follows 0ee0824413d3d0654987a507daa40dba05ac602a. Verification covers both public catalog facades and the existing frozen replays. [Scope and evidence](list-restriction-substitution/ADOPTION.md).

## Union restrictions in substitution groups (2026-12-02)

The union restriction candidate follows 7282ed37ebead2b1da7b090c4d40ba51433b5ea7. Verification covers both public catalog facades and the existing frozen replays. [Scope and evidence](union-restriction-substitution/ADOPTION.md).

## Union membership in substitution groups (2026-12-02)

The union membership candidate follows 237559868b5aa6f07fee719436d8b6cc5f56eaff. Verification covers both public catalog facades and the existing frozen replays. [Scope and evidence](union-membership-substitution/ADOPTION.md).

## Explicit blocking on list and union elements (2026-12-02)

The compound element controls candidate follows 97f84f4bba17800610dc05441e4d8ef328213e66. Verification covers both public catalog facades and the existing frozen replays. [Scope and evidence](compound-element-substitution-controls/ADOPTION.md).

## Atomic xsi:type selection through union membership (2026-12-02)

The union instance-type candidate follows 055a5cba774fd2a5b22cc8061208eec3acf65313. Verification covers both public facades and the existing frozen replays. [Scope and evidence](union-member-instance-type/ADOPTION.md).

## List xsi:type selection through union membership (2026-12-02)

The list instance-type candidate follows de8317c4ed9bb19867899a48d7e0c925b04bfbb5. Verification covers both public facades and the existing frozen replays. [Scope and evidence](list-member-instance-type/ADOPTION.md).

## Union-valued xsi:type through union membership (2026-12-02)

The nested union instance-type candidate follows 5e1101964d16a917985d89175d7e7280e6bd85d4. Verification covers both public facades and the existing frozen replays. [Scope and evidence](nested-union-instance-type/ADOPTION.md).

## Integer xsi:type on decimal declarations (2026-12-02)

The integer instance-type candidate follows 0e88c4d5b4df7ed630b5884c3c3b5dc8c02940e6. Verification covers both public facades and the existing frozen replays. [Scope and evidence](integer-decimal-instance-type/ADOPTION.md).

## Orders catalog mixed-content occurrences (2026-12-02)

The orders candidate was selected from a clean restore of the published 0.56.0-beta.1 package. The unchanged orders schema and instance advance from Unsupported to Valid in both catalog facades. [Scope and evidence](orders-mixed-occurrences/ADOPTION.md).

## Explicit closed content - 2 December 2026

The explicit closed-content follow-up is based on 4524099427b58692082dfb7632d2c8be8057dfca. It reconciles the malformed closed-content expectation and adds valid and invalid instance cases through both facades. Replay found no frozen admissions. The next conformance target is to isolate the first compiler refusal on an unchanged lax-suffix fixture and qualify it against both facades. [Adoption and verification](closed-open-content/ADOPTION.md)

## Strict suffix on an empty sequence - 2 December 2026

The strict suffix now survives an empty sequence. The follow-up is bounded lax element projection. Qualify undeclared matching leaves and preserve the original type and validation errors for declared matching children before admitting schema default precedence. [Adoption and verification](empty-strict-suffix/ADOPTION.md)

## Lax suffix on an empty sequence - 2 December 2026

The open010 diagnostic copy with only the schema default removed now yields Valid and Invalid for the original instance pair. Next, implement bounded explicit-over-default precedence and replay the unchanged schema through both facades. [Adoption and verification](empty-lax-suffix/ADOPTION.md)

## Explicit open content precedence - 2 December 2026

The unchanged open010 positive and negative inputs now match through both facades. The next frozen pair of schemas is open011 and open012, which distinguish appliesToEmpty true from false on a bare empty sequence. [Adoption and verification](open010-default-precedence/ADOPTION.md)

## Schema default on a bare empty sequence - 2 December 2026

The unchanged open011 and open012 fixtures now match. The next open-content target is open013, where a mixed owner can inherit its schema default even with appliesToEmpty set to false. [Adoption and verification](default-open-empty/ADOPTION.md)

## Schema default suffix on a mixed root - 2 December 2026

The unchanged open013 case now validates through both facades. The next open-content diagnostic is open007, which combines interleave, occurrence counting and implicit anyType particles. [Adoption and verification](default-open-mixed/ADOPTION.md)

## Repeated required sequence particles - 2 December 2026

The open007 diagnostic copies without interleave now compile at the original 5?10 bounds, with implicit anyType and explicit string controls. The next step is bounded interleave with declared-particle priority and preserved wildcard order. [Adoption and verification](required-repeated-particles/ADOPTION.md)

## Explicit interleave on a local sequence - 2 December 2026

The unchanged open007 pair now matches through both facades. The next open-content diagnostic is IBM s3_4_1v03, which combines a named empty complex type, implicit interleave, and a relative target namespace. [Adoption and verification](open007-interleave/ADOPTION.md)

## Implicit lax interleave on a named type - 2 December 2026

The unchanged IBM s3_4_1v03 case now matches. The next open-content cohort case to diagnose is open205, using the recovered import closure and both catalog facades. [Adoption and verification](named-empty-interleave/ADOPTION.md)

## Foreign component isolation for open205 - 2 December 2026

The current catalog assembly rejects the root default attribute group reference. Without that reference, imported complex types and attribute groups separately hit the foreign simple-type whitelist. The next implementation target is closed-catalog resolution of named empty complex types under original source namespaces. [Diagnostic and controls](open205-import-diagnostic/README.md)

## Imported named empty complex types - 2 December 2026

The open205 diagnostic variant retaining only the original foreign complex type now assembles and compiles through both catalog facades. Next, isolate qualified foreign attribute-group uses and source-local defaults. [Adoption and verification](imported-empty-complex/ADOPTION.md)

## Imported attribute groups - 2 December 2026

The open205 diagnostic without the root default now assembles and compiles with both original foreign components. Next, preserve source-local default attributes so the entry default applies to aType and does not apply to the imported bType. [Adoption and verification](foreign-attribute-groups/ADOPTION.md)

## Source-local catalog default attributes - 2 December 2026

The unchanged open205 catalog now matches through both facades. Gather the open-content and catalog stack for integration review and decide on the next 0.56 prerelease after qualifying the merged result. [Adoption and verification](catalog-source-defaults/ADOPTION.md)

## Open-content integration candidate for 0.56 - 2 December 2026

The open-content and catalog stack is ready for consolidated review against main. The qualification dossier records the implementation tree, exact local package identity and catalog replay. [Integration and package evidence](schema-056-open-content-integration/README.md)

## Beta.3 release preparation - 2 December 2026

The open-content and catalog stack merged at af9e89aa and was packaged locally as 0.56.0-beta.3. The next hosted release step uses the matching source tag and this controller revision. [Release qualification](beta-release-scope/RELEASE-056.md)

## Published beta.3 conformance baseline - 3 December 2026

The signed package matched all 806 preparation replay observations. The wild011 pair is the next conformance target. The inline diagnostic isolates chameleon assembly while preserving the original instance bytes. [Published baseline](schema-beta3-published-baseline/README.md)

## Chameleon attribute wildcard - 3 December 2026

The unchanged wild011 pair now matches through both catalog facades. Next isolate the closed-catalog and element-wildcard requirements of wild012. [Adoption and verification](chameleon-wild011/ADOPTION.md)

## Chameleon element wildcard - 3 December 2026

The unchanged wild012 pair now matches. Next qualify ctE018 chameleon projection for named simple-content extensions and local attribute groups. Its inline diagnostic validates through both facades. [Adoption and verification](chameleon-wild012/ADOPTION.md)

## Chameleon simple-content extension - 3 December 2026

The unchanged ctE018 fixture now validates through both catalog facades. Next isolate ctE019 simple-content restriction attribute uses in a single document before widening chameleon projection. [Adoption and verification](chameleon-cte018/ADOPTION.md)

## Text restriction attribute references - 3 December 2026

The ctE019 inline control now validates with both original attributes. Next project the recovered source?s global attribute declarations and extension and restriction references, preserving qualified names and source coordinates. [Adoption and verification](simple-restriction-attributes/ADOPTION.md)

## Chameleon restriction attribute references - 3 December 2026

The unchanged ctE019 catalog now matches. Nine of the eleven original recovered case IDs reach expected outcomes. Review and integrate the chameleon stack before qualifying beta.4. The remaining schE4 and anyURI_a002 cases need separate namespace and catalog policy review. [Adoption and verification](chameleon-cte019/ADOPTION.md)

## Chameleon integration candidate for beta.4 - 3 December 2026

The chameleon stack is ready for consolidated review. The local package replay confirms six new recovered upstream cases through both native facades. [Integration and package evidence](schema-056-chameleon-integration/README.md)

## Beta.4 release preparation - 3 December 2026

The chameleon stack merged at 45c0b1e3. The exact local beta.4 package reproduces the integrated conformance outcomes and uses the reviewed Core dependency pins. [Release qualification](beta-release-scope/RELEASE-056.md)

## Unused location-free imports - 3 December 2026

The unchanged schE4 fixture now validates. Ten of eleven recovered original IDs match. The remaining anyURI_a002 case requires separate review of relative wildcard namespaces and unresolved composition hints. [Adoption and verification](location-free-import/ADOPTION.md)

## Literal relative wildcard namespaces - 3 December 2026

The anyURI_a002 diagnostic retaining the wildcard owner now validates. Review relative imports, unavailable locations, empty redefine, and unused notation as separate contracts before broadening assembly. [Adoption and verification](relative-wildcard-namespace/ADOPTION.md)

## Unused notation declarations - 3 December 2026

Both notation diagnostics validate the original anyURI_a002 instance with either an ASCII public identifier or the original system identifier alone. The unchanged catalog remains unsupported. Review empty redefine as the next independent composition contract, and review the original Unicode public identifier expectation separately. [Adoption and verification](unused-notation/ADOPTION.md)

## Empty redefine - 3 December 2026

The empty redefine control assesses the original anyURI_a002 instance through both native facades. Next review optional unresolved include under the closed-catalog policy. Relative import and the original notation public identifier still need separate review. [Adoption and verification](empty-redefine/ADOPTION.md)

## Unresolved include - 3 December 2026

The isolated anyURI_a002 include control assesses the original instance through both native facades. Review the relative namespace in the unresolved import next. The original Unicode notation public identifier still needs separate review. [Adoption and verification](unresolved-include/ADOPTION.md)

## Unresolved relative import - 3 December 2026

Both native facades validate the original anyURI_a002 instance with full composition when only the notation public identifier is changed or omitted. Review the upstream expectation against the XML public identifier grammar before considering any additional behavior. [Adoption and verification](unresolved-relative-import/ADOPTION.md)

## Schema 0.56.0-beta.5 controller - 3 December 2026

The release controller pins `fec4733ae24507553ab8e61090528ded9125b35e` and 32,099 source and 29,746 public consumer checks. The local beta.5 preview passed package-only qualification and frozen replay. The hosted preparation must produce the independently reviewed manifest before publication. [Release scope](beta-release-scope/RELEASE-056.md)

## Published beta.5 and native conditional type assignment - 3 December 2026

Beta.5 publication and registry identity are recorded. The unchanged typeAlternatives_005 cases are co-blocked by a local scalar alternative and its parent's inheritable attribute. The planned slice includes a negative-integer discriminator that the original fixture pair cannot supply. [Publication](schema-056-beta5/PUBLICATION.json) [Next contract](cta-inherited-scalar/NEXT-CONTRACT.md)

## Inherited scalar type alternatives - 3 December 2026

The first inherited scalar CTA slice qualifies both unchanged typeAlternatives_005 cases. The adjacent typeAlternatives_004 fixtures combine an inherited Boolean cast, an inline complex extension and a structural assertion. Review those contracts independently before extending this route. [Adoption and verification](cta-inherited-scalar/ADOPTION.md)

## Inherited complex type alternative preflight - 4 December 2026

The typeAlternatives_004 probe separates extension and typed-child assertion refusals. Start with the direct integer parity assertion, then qualify assertion-only extension and inherited Boolean selection. [Contract and evidence](cta-inherited-complex/NEXT-CONTRACT.md)

## Integer child parity assertion - 4 December 2026

The direct parity assertion is qualified independently of CTA. Next qualify an assertion-only extension of the named sequence type, preserving its original particle declaration. [Adoption and verification](cta-inherited-complex/PARITY-ADOPTION.md)

## Assertion-only complex extension - 4 December 2026

The isolated assertion-only extension qualifies odd and even cases with shared base particle identity. Next qualify inherited Boolean selection and reuse the extension semantics for the original inline alternative. [Adoption and verification](cta-inherited-complex/EXTENSION-ADOPTION.md)

## Inherited Boolean complex alternative - 4 December 2026

Both typeAlternatives_004 cases now match. The next original inherited CTA candidate, s3_12v11, combines a repeated complex owner, inherited integer comparisons and two anyType alternatives. Isolate those boundaries before widening the implementation. [Adoption and verification](cta-inherited-complex/BOOLEAN-ADOPTION.md)

## Inherited integer alternative preflight - 4 December 2026

The s3_12v11 diagnostics isolate a capacity boundary. With CTA and inheritance removed, finite repeated Meeting owners work through 16, while 17 and unbounded are refused. Qualify bounded assessment of the repeated owner before adding integer selection. [Contract and evidence](cta-inherited-integer/NEXT-CONTRACT.md)

## Extended complex occurrence - 4 December 2026

The repeated complex occurrence slice qualifies the isolated unbounded Meeting owner. Next qualify inherited integer selection on the finite two-Meeting control before combining it with the unbounded original. [Adoption and verification](cta-inherited-integer/OCCURRENCE-ADOPTION.md)

## Finite inherited integer type table - 4 December 2026

The finite integer selector qualifies both branches and missing-value fallback. Next combine the table with the qualified extended complex occurrence and replay the unchanged s3_12v11 case. [Adoption and verification](cta-inherited-integer/FINITE-CTA-ADOPTION.md)

## Extended inherited integer alternatives - 4 December 2026

The inherited CTA batch now matches five original outcomes across typeAlternatives_005, typeAlternatives_004 and s3_12v11. Consolidate the verified stack for review before opening another conformance round. [Adoption and verification](cta-inherited-integer/EXTENDED-CTA-ADOPTION.md)

## Schema 0.56.0-beta.6 controller - 4 December 2026

The controller pins c07077b635756b9b566244504ccb07fed0bf6099 and 32,246 source and 29,886 package-only checks. The local beta.6 preview passed package-only qualification and frozen replay. Hosted preparation and manifest review precede publication. [Release scope](beta-release-scope/RELEASE-056.md)

## Published beta.6 and cta0042 preflight - 4 December 2026

Beta.6 publication is recorded. The next CTA preflight isolates same-name positions, assertion facets and inherited base attribute uses in cta0042. Start with the named string simple-content restriction retaining its original base attribute. [Publication](schema-056-beta6/PUBLICATION.json) [Contract and evidence](cta0042-beta6/NEXT-CONTRACT.md)

## Retained attributes on string restrictions - 4 December 2026

The cta0042 attribute-retention slice qualifies both direct restriction controls. Next qualify castability predicates and attach the resulting assertion facets in a bounded follow-up. [Adoption and verification](cta0042-beta6/ATTRIBUTE-ADOPTION.md)

## String castability predicates - 4 December 2026

Integer and double castability on typed strings is qualified using the existing simple-type assertion path. Next attach these predicates to the cta0042 complex simple-content restrictions while retaining the base attribute. [Adoption and verification](cta0042-beta6/CASTABILITY-ADOPTION.md)

## Complex simple-content castability - 4 December 2026

Both direct cta0042 complex restriction controls qualify with the facet and inherited attribute in place. The local candidate is based on `fd488dd6`. Next qualify the ordered lexical attribute type table on distinct-name positions before verifying the same-name sequence in the upstream case. [Adoption and verification](cta0042-beta6/COMPLEX-CASTABILITY-ADOPTION.md)

## Ordered local lexical type alternatives - 4 December 2026

The local candidate follows pushed commit `1318a762`. Next qualify fixed-one same-name positions whose ordered type tables are equivalent, preserving each physical declaration and checking the unchanged cta0042 fixture. [Adoption and verification](cta0042-beta6/LOCAL-TYPE-TABLE-ADOPTION.md)

## Fixed-one same-name type tables - 4 December 2026

The local candidate follows pushed commit `1184b2dc`. Both facades validate the unchanged cta0042 and the frozen replay records one admission. Next isolate typeAlternatives_006_2 into global Boolean-cast selection and complex-content restriction controls. [Adoption and verification](cta0042-beta6/SAME-NAME-TYPE-TABLE-ADOPTION.md)

## Global Boolean type alternative preflight - 4 December 2026

Using the Schema assembly qualified at `59700979`, both facades confirm separate compile refusals for the global selector and the named complex-content restriction in `typeAlternatives_006_2`. The base and flat derived sequence controls behave as expected. Next qualify the restriction independently. [Contract and evidence](cta-boolean-global/NEXT-CONTRACT.md)

## Named element-only sequence restriction - 4 December 2026

The local sequence restriction candidate follows pushed probe commit `0cdbbd50`. Next qualify global Boolean-cast selection between the named base and restriction, then rerun the unchanged upstream case. [Adoption and verification](cta-boolean-global/RESTRICTION-ADOPTION.md)

## Global Boolean-cast type alternative - 4 December 2026

The local global-selector candidate follows pushed restriction commit `4b463dc6`. Both facades validate the unchanged typeAlternatives_006_2. Next compare the combined CTA changes against the signed beta.6 baseline and run release-readiness qualification. [Adoption and verification](cta-boolean-global/GLOBAL-SELECTOR-ADOPTION.md)

## Local beta.7 package readiness - 4 December 2026

The local beta.7 preview from pushed source commit `91940af1` preserves the reflected API and signed Core dependency closure. Comparing the exact package assemblies admits only cta0042.v01 and typeAlternatives_006_2 in 806 frozen observations. [Readiness and remaining controller work](schema-056-beta7-readiness/README.md)

## Beta.7 controller draft - 5 December 2026

Readiness evidence is on the source branch at `88c03ec6`. The separate release-controller draft pins the qualified source at `91940af1` and adopts the measured test counts. Hosted preparation requires the source and controller on main and the reviewed source tag. [Readiness and controller gates](schema-056-beta7-readiness/README.md)

## Hosted beta.7 preparation - 5 December 2026

Source PR 172 and controller PR 173 merged into main. The source tag `v0.56.0-beta.7` points to `91940af1`. Preparation-only run 47484932981 passed and its manifest was independently reproduced. The next publication review must use this run and the exact manifest SHA-256 in the receipt. [Hosted preparation receipt](schema-056-beta7-readiness/HOSTED-PREPARATION.json)

## Published beta.7 package - 5 December 2026

The verified beta.7 registry package is published. A fresh download passed NuGet repository-signature verification and matched all reviewed package entries. The publication receipt records both run IDs, the sealed manifest hash and the signed archive hash. [Publication receipt](schema-056-beta7-readiness/PUBLICATION.json)

## Integer uniqueness preflight - 5 December 2026

Both facades reproduce the native compile refusal for s3_11_2v01i and s3_11_2ii01i on signed beta.7. Removing only the root unique constraint admits the existing sequence and XML. Next qualify a direct QName selector and self field over already typed integer values. [Probe evidence and contract](schema-identity-unique-preflight/NEXT-CONTRACT.md)

## Root integer uniqueness - 5 December 2026

The local integer uniqueness slice qualifies both unchanged W3C cases on the beta.7 baseline. Next review the remaining unique fixtures and isolate which can reuse this check with additional selector namespace bindings. [Adoption and verification](schema-identity-unique-preflight/ADOPTION.md)

## Compound uniqueness preflight - 5 December 2026

The pinned W3C test set has three remaining unique cases with compound fields. Both facades isolate two prerequisites before tuple comparison, namely attributes on integer simple-content extensions and bounded processing of repeated named simple-content elements. Start with the integer extension and finite controls. [Compound probe evidence and contract](schema-identity-unique-preflight/COMPOUND-NEXT-CONTRACT.md)

## Optional attributes on named integer content - 5 December 2026

The local attributed-integer candidate follows pushed probe commit `547de335`. Next qualify the sole unbounded named simple-content particle under the existing node, scalar and attribute budgets before implementing compound uniqueness. [Adoption and verification](schema-identity-unique-preflight/INTEGER-ATTRIBUTE-ADOPTION.md)

## Extended named content occurrence - 5 December 2026

The local named repetition slice follows pushed commit `bffc7138`. All three original compound cases now reach the unique constraint check. Next qualify two-field tuples over the selected children, starting with the two attribute fields. [Adoption and verification](schema-identity-unique-preflight/NAMED-REPETITION-ADOPTION.md)

## Root uniqueness with two attribute fields - 5 December 2026

The local two-attribute uniqueness slice follows pushed repetition commit `d05eac96`. The two unchanged attribute-tuple cases qualify. Next add the integer attribute and integer self pair for s3_11_2ii03i. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-TUPLE-ADOPTION.md)

## Root uniqueness with an integer attribute and self field - 5 December 2026

The local mixed-field uniqueness candidate follows pushed commit `909ce3b4`. Both facades now match all five original unique fixtures in the pinned set. Next compare the combined slice against signed beta.7, including the three compound originals, before changing key or keyref behavior. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-SELF-ADOPTION.md)

## Combined unique qualification - 5 December 2026

The local beta.8 preview from pushed source commit `427a32df` matches all five original unique outcomes through both native facades. Exactly two of 806 frozen observations changed against signed beta.7. The first key controls isolate extended occurrence of a named element-only particle with two scalar children. [Comparison and next contract](schema-identity-unique-preflight/COMBINED-QUALIFICATION.md)

## Extended named two-child occurrence - 5 December 2026

The local two-child repetition candidate follows pushed qualification commit `437394f3`. Both key prerequisites validate when only the key declaration is removed. Next qualify a root key selector and required child fields against the original W3C cases. [Adoption and verification](schema-identity-unique-preflight/KEY-REPETITION-ADOPTION.md)

## Root keys over required scalar children - 5 December 2026

The local root key slice follows pushed repetition commit `a41a8765`. Next isolate mixed child and attribute keys in s3_11_2v04i and s3_11_2ii05i before adding keyref. [Adoption and verification](schema-identity-unique-preflight/ROOT-KEY-ADOPTION.md)

## Mixed child-and-attribute key preflight - 5 December 2026

Both facades isolate the mixed key attribute-field rejection in catalog assembly and the optional integer attribute restriction on the unbounded named particle. The finite controls verify that the attribute is optional before the key is applied. Next qualify the repeated attributed particle. [Probe evidence and contract](schema-identity-unique-preflight/MIXED-KEY-NEXT-CONTRACT.md)

## Extended named two-child occurrence with an optional attribute - 5 December 2026

The local attributed repetition candidate follows pushed probe commit `6e659cc4`. Next allow a direct unqualified integer attribute through the key field binder, pair it with the required integer child on the same owner, and enforce key field presence. [Adoption and verification](schema-identity-unique-preflight/MIXED-KEY-REPETITION-ADOPTION.md)

## Root key over a child and attribute - 5 December 2026

The local mixed-key candidate follows pushed repetition commit `9070a876`. Next isolate s3_11_2v05i and s3_11_2ii06i, whose root has two unbounded named particles, two keys and a keyref. [Adoption and verification](schema-identity-unique-preflight/MIXED-KEY-ADOPTION.md)

## Department and employee keyref preflight - 5 December 2026

Both facades qualify the isolated finite department and employee sequences. The originals require shared budgeting for multiple unbounded named particles, root binding of two keys, and keyref resolution. Start with shared occurrence budgeting. [Probe evidence and contract](schema-identity-unique-preflight/KEYREF-NEXT-CONTRACT.md)

## Shared occurrence budget for two named sequences - 5 December 2026

The local shared occurrence candidate follows pushed probe commit `07f7941f`. Next qualify two independently scoped root keys over the department and employee integer fields before binding their keyref. [Adoption and verification](schema-identity-unique-preflight/SHARED-REPETITION-ADOPTION.md)

## Independent keys on the shared root sequence - 5 December 2026

The local two-root-key candidate follows pushed shared occurrence commit `a402a743`. Next bind the employee keyref to the named department key and validate employee department membership. [Adoption and verification](schema-identity-unique-preflight/SHARED-ROOT-KEYS-ADOPTION.md)

## Root key reference on the shared sequence - 5 December 2026

The local root keyref candidate follows pushed two-root-key commit `756402d5`. Next isolate `s3_11_2v06i` and `s3_11_2ii07i` to qualify the additional attribute-backed key and second reference on the same root. [Adoption and verification](schema-identity-unique-preflight/ROOT-KEYREF-ADOPTION.md)

## Attribute-backed key and second reference preflight - 5 December 2026

The root keyref slice is pushed at `2f0d8022`. Both facades agree on the new probes. First qualify the expanded shared sequence with the optional department attribute and the extra employee integer, then bind the attribute key and second reference. [Probe evidence and contract](schema-identity-unique-preflight/ATTRIBUTE-KEYREF-NEXT-CONTRACT.md)

## Expanded shared occurrence for department and employee - 5 December 2026

The local expanded shared sequence follows pushed preflight commit `457379aa`. Next bind the third root key to the original department attribute declaration, enforce its presence for every selected owner and check typed duplicates. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-SHARED-SEQUENCE-ADOPTION.md)

## Attribute-backed key on the shared root - 5 December 2026

The local attribute-backed root key follows pushed shared occurrence commit `d75c64aa`. Next allow both root references and replay the unchanged W3C pair, including the missing employee ID reference to 22. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-ROOT-KEY-ADOPTION.md)

## Two references on the expanded shared root - 5 December 2026

The local two-reference candidate follows pushed attribute-key commit `22b85cfa`. All 13 pinned identity-constraint cases now match through both facades. Next qualify a fresh local beta.8 package against signed beta.7 and use a broader pinned inventory to identify the next unsupported family. [Adoption and verification](schema-identity-unique-preflight/DUAL-ROOT-KEYREF-ADOPTION.md)

## Identity-constraint package qualification - 5 December 2026

The two-reference implementation is pushed at 88b998f9. The fresh local beta.8 preview passes 30,262 package-only tests, retains the signed beta.7 public surface and reproduces all 13 expected pinned identity-constraint outcomes. Next qualify the constraint-free structure of the unsupported nested idZ008 case before binding the cross-scope keyref. [Package and probe evidence](schema-identity-unique-preflight/DUAL-ROOT-KEYREF-PACKAGE-QUALIFICATION.md)

## Bounded five-level sequence for nested identity constraints - 5 December 2026

The local idZ008 structural candidate follows pushed package qualification commit `a1846313`. Next isolate the scoped key on the outer optional container and verify its field semantics before implementing the reference on the inner container. [Adoption and verification](schema-identity-unique-preflight/NESTED-KEYREF-STRUCTURE-ADOPTION.md)

## Outer key preflight for idZ008 - 5 December 2026

The bounded five-level structure is pushed at 02bb72ca. The original key field is governed by xs:anyType, and the nested reference cannot see the ancestor key table. Next qualify the outer key with both an empty selection and an explicitly typed positive control. [Specification and probe evidence](schema-identity-unique-preflight/OUTER-KEY-NEXT-CONTRACT.md)

## Outer key on the bounded five-level sequence - 6 December 2026

The local outer-key implementation follows pushed preflight commit `b78227be`. Next bind the nested reference and demonstrate that a typed equal-value reference cannot see the ancestor key table. [Adoption and verification](schema-identity-unique-preflight/OUTER-KEY-ADOPTION.md)

## Nested keyref scope for idZ008 - 6 December 2026

The local nested reference follows pushed outer-key commit `f51edba4`. Next rerun the recovered structural inventory and isolate the unresolved complex type in ctE018 and ctE019. [Adoption and verification](schema-identity-unique-preflight/SCOPED-KEYREF-ADOPTION.md)

## Recovered catalog gap review - 6 December 2026

The scoped keyref is pushed at badcaee2. Both ctE018 and ctE019 already validate with their recovered catalogs. The remaining recovered case reaches a notation public identifier outside the XML repertoire, despite its positive W3C label. Next rank the remaining pinned datatype and structural refusals and review the notation fixture expectation separately. [Current gap review](catalog-dependency-recovery/CURRENT-GAP-REVIEW.md)

## NOTATION datatype preflight - 6 December 2026

The recovered-catalog review is pushed at c3f3743f. Both facades reproduce the shared scalar restriction guard on seven pinned NOTATION cases. Start with a declared-notation enumeration on a scalar root, then qualify the derived attribute pair. [Specification and probe evidence](coverage-driven-400/NOTATION-NEXT-CONTRACT.md)

## Direct NOTATION enumeration - 6 December 2026

The local direct NOTATION enumeration follows pushed preflight commit `465b79eb`. Next qualify derived enumeration on the nested attribute pair NOTATION_enumeration003 and NOTATION_enumeration004. [Adoption and verification](coverage-driven-400/NOTATION-ENUMERATION-ADOPTION.md)

## Derived NOTATION enumeration on nested attributes - 6 December 2026

The local derived NOTATION slice follows pushed direct-enumeration commit `9776ca19`. Next isolate NOTATION_pattern001 and qualify lexical pattern matching over the enumerated base before considering length facets. [Adoption and verification](coverage-driven-400/NOTATION-DERIVED-ADOPTION.md)

## Lexical NOTATION pattern over an enumeration - 6 December 2026

The local NOTATION pattern slice follows pushed derived-enumeration commit `2b4e6717`. Next qualify the four deprecated NOTATION length-facet fixtures using the established QName component-consistency rules. [Adoption and verification](coverage-driven-400/NOTATION-PATTERN-ADOPTION.md)

## Deprecated NOTATION length facets - 6 December 2026

The local NOTATION length slice follows pushed pattern commit `e2bb3324`. Next isolate ID_test64335, whose original combines a repeated choice, abstract complex-content extension chains and inherited ID attributes. [Adoption and verification](coverage-driven-400/NOTATION-LENGTH-ADOPTION.md)

## Product ID fixture preflight - 6 December 2026

The NOTATION length slice is pushed at 33afc68b. The product ID probes isolate repetition and complex-content extension as separate blockers. Start with a bounded repeated choice using flattened types and verify document-wide ID uniqueness. [Probe evidence](coverage-driven-400/PRODUCT-ID-NEXT-CONTRACT.md)

## Bounded repeated choice of product records - 6 December 2026

The local bounded product choice follows pushed preflight commit `db51c935`. Next qualify the direct Apparel extension of the abstract Product type and confirm that the optional ID retains its original declaration. [Adoption and verification](coverage-driven-400/PRODUCT-CHOICE-ADOPTION.md)

## Direct extension of the abstract product type - 6 December 2026

The local direct Apparel extension follows pushed choice commit `9d3ca4ee`. Next qualify the abstract MediaItem chain and its concrete string/date extensions, then replay unchanged ID_test64335. [Adoption and verification](coverage-driven-400/PRODUCT-EXTENSION-ADOPTION.md)

## Concrete string and date extensions of the abstract media type - 6 December 2026

The local media extension follows pushed direct extension commit `ba25ad96`. The datatype cohort reaches 597 matches out of 598. Next qualify a fresh local beta.8 package against signed beta.7 and summarize the residual catalog discrepancy. [Adoption and verification](coverage-driven-400/PRODUCT-MEDIA-ADOPTION.md)

## Datatype and product package qualification - 6 December 2026

The media extension is pushed at 1f28f7b1. The fresh local beta.8 passes 30,392 package-only consumer tests and has 11 expected frozen admissions relative to signed beta.7. The datatype cohort reaches 597 of 598 expected outcomes. Next review the beta.8 release scope and prepare the release notes and publication evidence. [Qualification report](coverage-driven-400/DATATYPE-PACKAGE-QUALIFICATION.md)

## Beta.8 release preparation - 6 December 2026

The package qualification is pushed at 91b45f9e. The local release draft records the qualified source, package identities and proposed controller pins. The scratch controller passed 33 Python and 22 Node checks. Next review the source merge into main and prepare a hosted release run with publication disabled. [Release preparation](schema-056-beta8-readiness/README.md)

## Beta.8 source merge and controller draft - 6 December 2026

PR #175 merged into main at c9c57fc3 and preserves the exact qualified source pin. The controller update is prepared locally with beta.8 and the verified test totals. The reviewed source tag and hosted preparation are pending. [Release preparation](schema-056-beta8-readiness/README.md)

## Beta.8 hosted preparation verification - 6 December 2026

The release controller merged at ac8d7f99. Hosted preparation 47647990333 passed with publication disabled, and the independently reproduced manifest and exact package replay are recorded. Publication remains pending a separate decision. [Hosted preparation receipt](schema-056-beta8-readiness/HOSTED-PREPARATION.json)

## Bosak.Schema beta.8 published - 6 December 2026

NuGet publication run 47649903920 published the reviewed beta.8 archive. The downloaded registry package passes repository-signature verification and matches all sealed entries. The public GitHub prerelease uses the reviewed source tag. [Publication receipt](schema-056-beta8-readiness/PUBLICATION.json)

## Published beta.8 package consumer verification - 6 December 2026

The beta.8 publication record is pushed at 8c7499c4. A clean NuGet-only consumer restore passed 30,392 tests and verified the loaded Schema assembly and all nine Core archives. Next isolate wild080, the pinned case where a skip wildcard follows a date particle and matches a name with a distinct global declaration. [Registry consumer receipt](schema-056-beta8-readiness/REGISTRY-CONSUMER.json)

## wild080 skip-wildcard preflight - 6 December 2026

The registry consumer receipt is pushed at f46c8d18. The wild080 probes isolate two compile blockers. First qualify the date and required local skip particle, then qualify the separate global unconditional type alternative. [Preflight and evidence](expanded-conformance/WILD080-NEXT-CONTRACT.md)

## Required local skip particle after a date - 6 December 2026

The local skip particle follows pushed preflight commit `ea012d3d`. Next qualify the global unconditional integer type alternative and replay the unchanged wild080 fixture. [Adoption and verification](expanded-conformance/WILD080-SKIP-ADOPTION.md)

## Global unconditional integer type alternative - 6 December 2026

The local alternative implementation follows pushed skip-particle commit `1d856ce7`. Next isolate the positive and negative valueConstraint00801m1 fixtures, which combine a fixed implicit-anyType root with a named empty mixed complex type. [Adoption and verification](expanded-conformance/WILD080-ALTERNATIVE-ADOPTION.md)

## Fixed implicit anyType and named mixed type preflight - 6 December 2026

The wild080 alternative is pushed at d5ef1db1. Both fixed-value fixtures stop at the named mixed type compile guard. The fixed implicit xs:anyType control already accepts matching text and rejects mismatched text across both facades. Next qualify a directly declared particle-free mixed type, then replay both originals. [Preflight and evidence](expanded-conformance/FIXED-ANYTYPE-NEXT-CONTRACT.md)

## Named mixed types without explicit particles - 7 December 2026

The fixed-value preflight is pushed at 1db258ae. The local mixed type implementation reuses the bounded nested sequence assessment and preserves original mixed type identity. Both original W3C instances reach assessment and remain Unsupported at named xsi:type selection from xs:anyType. The next slice should qualify that selection and enforce the fixed constraint against the effective mixed type. [Adoption and fixture replay](expanded-conformance/PARTICLE-FREE-MIXED-ADOPTION.md)

## Fixed anyType roots with a named mixed xsi:type - 7 December 2026

The particle-free named mixed type is pushed at 392d37a7. The local override candidate matches both original W3C fixed-value fixtures through both facades. Next isolate ST_targetNS00101m, whose schema declares a named restriction without a global element declaration. [Adoption and fixture replay](expanded-conformance/FIXED-ANYTYPE-MIXED-ADOPTION.md)

## Type-only patterned xsi:type preflight - 7 December 2026

The fixed anyType mixed override is pushed at 60b62909. The ST_targetNS00101m originals assemble and stop at the required root declaration guard. Declared-root controls verify the original relative namespace and distinguish the existing pattern and derived xsi:type evaluation. Next qualify selection of a named string restriction as the governing type with no element declaration. [Preflight and evidence](expanded-conformance/TYPE-ONLY-PATTERN-NEXT-CONTRACT.md)

## Patterned string types on undeclared validation roots - 7 December 2026

The type-only preflight is pushed at 44e248dc. The local candidate matches both original ST_targetNS00101m instances through both facades. Two additional type-only positives also match in the frozen replay. Next refresh the residual gap inventory using the closed catalogs to account for the original dependencies. [Adoption and verification](expanded-conformance/TYPE-ONLY-PATTERN-ADOPTION.md)

## Remaining catalog gaps - 7 December 2026

The type-only implementation is pushed at 5932ab78. The refreshed 748-case inventory gives 744 matches and four Unsupported outcomes after catalog replay. Next isolate the separate self-key and self-unique owners in name00504m1 and name00504m3. [Gap inventory and evidence](expanded-conformance/REMAINING-CATALOG-GAPS.md)

## Self-selecting global identity constraint preflight - 7 December 2026

The refreshed catalog inventory is pushed at c96da21d. The name00504m probes reproduce native compilation refusal with either constraint owner alone. Next bind self keys and unique constraints to their original global declarations and verify the actual governing type when the owner is assessed. [Preflight and evidence](expanded-conformance/SELF-IDENTITY-NEXT-CONTRACT.md)

## Self-selecting global identity constraints - 7 December 2026

The identity-constraint preflight is pushed at 49d4ef9e. The local candidate matches both original name00504m positives and all direct-owner controls. The 748-case replay with retained catalogs now has two Unsupported outcomes. Next isolate fixed-value compilation and empty-instance assessment in isDefault076.v. [Adoption and verification](expanded-conformance/SELF-IDENTITY-ADOPTION.md)

## Optional mixed sequence and fixed-value preflight - 7 December 2026

The self-identity implementation is pushed at 4a711e81. The isDefault076 controls isolate three boundaries: optional group compilation, fixed constraints on mixed types, and application to empty content. First qualify the optional sequence as a unit with the fixed constraint removed from diagnostic controls. [Preflight and evidence](expanded-conformance/OPTIONAL-MIXED-FIXED-NEXT-CONTRACT.md)

## Optional mixed sequence - 7 December 2026

The fixed-value preflight is pushed at bc63e794. The local candidate validates the optional sequence as a unit and preserves all frozen and retained-catalog outcomes. The original isDefault076.v still stops at the mixed fixed declaration. Next qualify fixed declarations on this emptiable mixed type with supplied character content. [Adoption and verification](expanded-conformance/OPTIONAL-MIXED-SEQUENCE-ADOPTION.md)

## Fixed mixed value with supplied content - 7 December 2026

The optional-sequence implementation is pushed at b3d40181. The local candidate accepts the fixed declaration and enforces exact matching for supplied character content. The original isDefault076.v now compiles and reaches the empty-content application guard. Next qualify application of the fixed value with original-node provenance and export behavior. [Adoption and verification](expanded-conformance/OPTIONAL-MIXED-FIXED-ADOPTION.md)

## Applied fixed value on an empty optional mixed root - 7 December 2026

The supplied-content implementation is pushed at 1b38e455. The local candidate validates isDefault076.v, exposes its schema-supplied value, and exports an augmented copy. Next qualify a prerelease candidate against published beta.8 and document the outstanding notation expectation. [Adoption and verification](expanded-conformance/OPTIONAL-MIXED-FIXED-APPLICATION-ADOPTION.md)

## Beta.9 local candidate qualification - 7 December 2026

The fixed-value application is pushed at e8924938. The local beta.9 archive is built from that commit. It improves the frozen catalog-adjusted comparison from 737 to 747 matches with the same public signatures and signed Core archives as beta.8. Next review the source for main and prepare the controller for hosted qualification. [Candidate qualification](schema-056-beta9-readiness/README.md)

## Beta.9 hosted preparation - 7 December 2026

Source PR #177 and controller PR #178 merged. The v0.56.0-beta.9 tag points to the exact qualified source. Preparation-only run 47822269505 passed and the hosted seal, frozen replay, API and dependency identities were independently verified. Publication is a separate decision against the recorded run and manifest hash. [Hosted qualification](schema-056-beta9-readiness/README.md)

## Beta.9 NuGet publication - 7 December 2026

Publication run 47826327124 used the approved beta.9 preparation run and manifest. The registry repository signature and all sealed package entries verify. [Publication and verification](schema-056-beta9-readiness/README.md)

## Release-candidate readiness sample - 7 December 2026

The beta.9 receipts are pushed at f9534572 and the public GitHub prerelease links to NuGet. A fresh 79-case replay against the signed package records seven matches and 72 Unsupported outcomes with agreement across both facades. Next qualify schema default application on the original empty xs:string root in valueConstraint00301m1 before reconsidering an RC. [Readiness evidence](schema-rc-readiness/README.md)

## Empty string-root default - 7 December 2026

The signed-package RC audit is pushed at c5dfe9e2. The local candidate validates valueConstraint00301m1 with its declared default, and only that result changes in the 79-case fresh replay. Next isolate elemQ022.v to separate the referenced child and anonymous type from child default application and export. [Adoption and verification](schema-rc-readiness/STRING-ROOT-DEFAULT-ADOPTION.md)

## Referenced string child default preflight - 7 December 2026

The empty string-root implementation is pushed at 90c2babd. The elemQ022.v controls show that original reference and anonymous restriction already compile, and an empty child with a default still reports Unsupported with either local or referenced declaration. Next qualify schema-supplied value facts and detached child export while preserving the original global and anonymous type identities. [Preflight and evidence](schema-rc-readiness/REFERENCED-DEFAULT-NEXT-CONTRACT.md)

## Referenced string child default - 7 December 2026

The referenced-child preflight is pushed at f4108859. The local candidate validates elemQ022.v, preserves the original anonymous type and referenced declaration, and exports its schema-supplied value without changing the captured tree. Next isolate floating-point xsi:type and value-constraint interactions in valueConstraint01101m2 and valueConstraint00501m5. [Adoption and verification](schema-rc-readiness/REFERENCED-DEFAULT-ADOPTION.md)

## Floating-point override value-constraint preflight - 7 December 2026

The referenced-child default implementation is pushed at 7837596c. Both original floating-point override fixtures compile and report Unsupported on empty content. The supplied controls already enforce the selected bounds and pattern. Next preserve the schema lexical form and qualify the selected-type compatibility check for valueConstraint01101m2 before applying compatible values. [Preflight and evidence](schema-rc-readiness/FLOATING-OVERRIDE-CONSTRAINT-NEXT-CONTRACT.md)

## Floating-point override value-constraint compatibility - 7 December 2026

The floating-point preflight is pushed at e637d3e2. The local candidate rejects the original valueConstraint01101m2 under the selected type through both facades. The fresh source audit reaches ten matches in 79 cases. Next qualify application for valueConstraint00501m5, carrying its schema lexical form independently of the typed float so detached export still validates under the selected pattern. [Adoption and verification](schema-rc-readiness/FLOATING-OVERRIDE-CONSTRAINT-ADOPTION.md)

## Compatible floating-point child defaults under instance overrides - 7 December 2026

The floating-point compatibility check is pushed at 560ebf14. The local candidate validates the original valueConstraint00501m5 through both facades and retains its schema lexical text for detached export. The fresh source audit reaches eleven matches in 79 cases. Next qualify compatible fixed-value application on the same empty-child route while retaining the rejection of valueConstraint01101m2 and fixed-value checks for supplied content. [Adoption and verification](schema-rc-readiness/FLOATING-OVERRIDE-DEFAULT-ADOPTION.md)

## Compatible floating-point child fixed values under instance overrides - 7 December 2026

The floating-point default application is pushed at 9810e412. The local fixed-value candidate qualifies compatible empty children and preserves rejection of the original valueConstraint01101m2. Next isolate omissions in isDefault055 using the original root and single-attribute controls for xs:int, xs:string and xs:boolean. [Adoption and verification](schema-rc-readiness/FLOATING-OVERRIDE-FIXED-ADOPTION.md)

## Optional fixed attribute omission preflight - 7 December 2026

The floating-point fixed application is pushed at 61c41da3. The local isDefault055 preflight confirms all three optional fixed attributes independently reach the omission guard. Next qualify schema-supplied attribute facts and detached export on the original empty root while preserving requiredness and supplied-value checks. [Controls and evidence](schema-rc-readiness/FIXED-ATTRIBUTE-OMISSION-NEXT-CONTRACT.md)

## Optional fixed attributes on empty validation roots - 7 December 2026

The omission preflight is pushed at 8604dd1e. The local candidate validates isDefault055 in both facades and raises the fresh source audit to twelve matches in 79 cases. Next isolate memberType024 by checking supplied union values against omissions on the original simple-content child, including which original union member each literal selects. [Adoption and verification](schema-rc-readiness/FIXED-ATTRIBUTE-OMISSION-ADOPTION.md)

## Union attribute default preflight - 8 December 2026

The fixed-attribute implementation is pushed at 482ac463. The local memberType024 preflight isolates omitted defaults on the original simple-content child and confirms supplied union value kinds and ordering through both facades. Next qualify omitted child attribute facts with original named-member provenance and detached export. [Controls and evidence](schema-rc-readiness/UNION-ATTRIBUTE-DEFAULT-NEXT-CONTRACT.md)

## Optional union defaults on simple-content children - 8 December 2026

The union-default preflight is pushed at 83d9f6f8. The local candidate validates memberType024 and the fresh source audit reaches thirteen matches in 79 cases. Next isolate isDefault075 against the existing optional mixed fixed-value route with supplied text, empty content and present particles. [Adoption and verification](schema-rc-readiness/UNION-ATTRIBUTE-DEFAULT-ADOPTION.md)

## Optional mixed-root default preflight - 8 December 2026

The union-default implementation is pushed at 67ae203f. The local isDefault075 preflight isolates the default declaration from the already supported mixed sequence. Next qualify default application on empty or markup-only roots while preserving supplied content and the group boundary. [Controls and evidence](schema-rc-readiness/OPTIONAL-MIXED-DEFAULT-NEXT-CONTRACT.md)

## Defaults on empty optional mixed roots - 8 December 2026

The mixed-default preflight is pushed at 2daa6ef7. The local candidate validates isDefault075 and raises the fresh source audit to fourteen matches in 79 cases. Next isolate the xs:anySimpleType value-constraint compile refusal in valueConstraint00401m9 using the original root and controls for the unused global declaration. [Adoption and verification](schema-rc-readiness/OPTIONAL-MIXED-DEFAULT-ADOPTION.md)

## Direct xs:anySimpleType declaration preflight - 8 December 2026

The mixed-default implementation is pushed at 2513fd81. The local valueConstraint00401m9 preflight isolates a direct xs:anySimpleType declaration gap even without the constraint. Next qualify a bounded declaration route with original type identity and an explicit value representation contract. [Controls and evidence](schema-rc-readiness/ANY-SIMPLE-TYPE-DEFAULT-NEXT-CONTRACT.md)

## Direct global xs:anySimpleType declarations - 8 December 2026

The direct anySimpleType preflight is pushed at cf32226f. The local candidate validates valueConstraint00401m9 without losing the unused declaration or assigning a typed default. The fresh audit reaches fifteen matches in 79 cases. Next isolate the compile-time refusal on the paired positive and negative id010 identity-containing value-constraint fixtures. [Adoption and verification](schema-rc-readiness/ANY-SIMPLE-TYPE-DEFAULT-ADOPTION.md)

## ID default and referenced occurrence preflight - 8 December 2026

The direct anySimpleType implementation is pushed at 9cdf4f14. The local id010 replay isolates the identity default from an independent unbounded reference refusal. Next qualify the latter with the default removed before working on schema-supplied ID bindings. [Controls and evidence](schema-rc-readiness/ID-DEFAULT-NEXT-CONTRACT.md)

## Unbounded references to simple-content children with optional IDs - 8 December 2026

The id010 preflight is pushed at ec3b9283. The local candidate admits the unbounded reference with the default removed and keeps both originals at the ID-default compile boundary. Next qualify schema-supplied ID facts and validation-root uniqueness against the original positive and negative instances and the two-omission control. [Adoption and verification](schema-rc-readiness/ID-UNBOUNDED-REFERENCE-ADOPTION.md)

## Optional local ID defaults on referenced simple-content children - 8 December 2026

The unbounded-reference implementation is pushed at d69de1b3. The local candidate validates the positive id010 original and rejects the negative original through both facades. The fresh audit reaches seventeen matches in 79 cases. Next isolate s3_3_4ii23 with controls that supply or omit the root ID and vary the child IDREF. [Adoption and verification](schema-rc-readiness/ID-ATTRIBUTE-DEFAULT-ADOPTION.md)

## Named-root ID default preflight - 8 December 2026

The referenced-child ID-default implementation is pushed at ea430df6. The local s3_3_4ii23 preflight isolates the named-root compile and omission guards while confirming existing supplied IDREF validation. Next qualify a root-owned schema-supplied ID and replay both matching and unbound child references. [Controls and evidence](schema-rc-readiness/ROOT-ID-DEFAULT-NEXT-CONTRACT.md)

## Optional local ID defaults on named validation roots - 8 December 2026

The named-root preflight is pushed at 9244c905. The local candidate reports Invalid for the original s3_3_4ii23 and validates the control whose child reference matches the default. The fresh audit reaches eighteen matches in 79 cases. Next isolate the two root attribute defaults in s3_3_4v27. [Adoption and verification](schema-rc-readiness/ROOT-ID-DEFAULT-ADOPTION.md)

## Paired root ID and IDREF defaults preflight - 8 December 2026

The named-root ID implementation is pushed at 7ac86a7a. The local s3_3_4v27 preflight isolates both identity defaults and confirms the existing supplied-attribute binding behavior. Next qualify the paired defaults on the named empty root and verify the original and the unbound controls. [Controls and evidence](schema-rc-readiness/ROOT-ID-IDREF-DEFAULT-NEXT-CONTRACT.md)

## Paired optional ID and IDREF defaults on named empty roots - 8 December 2026

The paired-default preflight is pushed at 7918f4d6. The local candidate validates s3_3_4v27 and rejects controls with unbound references. The fresh audit reaches nineteen matches in 79 cases. Next isolate the xs:IDREFS list default in idZ012 and compare omitted and supplied list values. [Adoption and verification](schema-rc-readiness/ROOT-ID-IDREF-DEFAULT-ADOPTION.md)

## List-valued root IDREFS default preflight - 8 December 2026

The paired-default implementation is pushed at bbcba3de. The local idZ012 replay isolates list-valued default compilation and root omission while confirming existing supplied list checks. Next apply the compiled list as a root-owned fact and qualify both the original unbound case and a matching-ID control. [Controls and evidence](schema-rc-readiness/IDREFS-DEFAULT-NEXT-CONTRACT.md)

## Optional local IDREFS defaults on anonymous empty roots - 8 December 2026

The IDREFS preflight is pushed at 567a80e6. The local candidate reports Invalid for the original idZ012 and validates the control with the matching supplied ID. The fresh audit reaches twenty matches in 79 cases. Next isolate the multiple ID defaults and nested IDREF bindings in s3_3_4ii25. [Adoption and verification](schema-rc-readiness/IDREFS-DEFAULT-ADOPTION.md)

## Multiple nested ID defaults preflight - 8 December 2026

The IDREFS implementation is pushed at 1c78c6f6. The local s3_3_4ii25 replay isolates multiple nested ID defaults from existing supplied-ID and child-reference checks. Next qualify defaulted ID facts on the original child owner and replay the matching and unbound references. [Controls and evidence](schema-rc-readiness/NESTED-MULTIPLE-ID-DEFAULT-NEXT-CONTRACT.md)

## Multiple local ID defaults on a named nested owner - 8 December 2026

The nested-ID preflight is pushed at 7252bdb8. The local candidate reports Invalid for the original s3_3_4ii25 and validates the control with matching child references. The fresh audit reaches twenty-one matches in 79 cases. Next isolate the named mixed-content fixed-value declaration in ctZ013b. [Adoption and verification](schema-rc-readiness/NESTED-MULTIPLE-ID-DEFAULT-ADOPTION.md)

## Named mixed fixed-value preflight - 8 December 2026

The nested-ID implementation is pushed at ef00a498. The local ctZ013b preflight isolates the fixed declaration from its already supported named mixed type and optional child. Next qualify the fixed declaration with the original named type and supplied character content. [Controls and evidence](schema-rc-readiness/NAMED-MIXED-FIXED-NEXT-CONTRACT.md)

## Supplied fixed values on qualified named mixed roots - 8 December 2026

The named mixed fixed-value preflight is pushed at 1d097c07. The local candidate validates ctZ013b and preserves the original named type. The fresh audit reaches twenty-two matches in 79 cases. Next qualify schema-supplied fixed content and detached export for empty instances on this same type. [Adoption and verification](schema-rc-readiness/NAMED-MIXED-FIXED-ADOPTION.md)

## Fixed values on empty qualified named mixed roots - 8 December 2026

The supplied fixed-value implementation is pushed at 7fa4ffb0. The local candidate validates empty and markup-only controls for the same named type. The fresh audit stays at twenty-two matches in 79 cases. Next isolate the declared-type and choice-shape boundaries in attP011 and attP018. [Adoption and verification](schema-rc-readiness/NAMED-MIXED-FIXED-APPLICATION-ADOPTION.md)

## Implicit attribute type and nested choice preflight - 8 December 2026

The empty named mixed fixed-value implementation is pushed at 4dfba707. The local attP011 and attP018 replay isolates implicit typing from the named complex choice branch. Next qualify the choice route with explicit types before implementing the original xs:anySimpleType attribute behavior. [Controls and evidence](schema-rc-readiness/IMPLICIT-ATTRIBUTE-TYPE-NEXT-CONTRACT.md)

## Single required choice over a named empty complex child - 8 December 2026

The implicit-type and choice preflight is pushed at c4c855f7. The local candidate qualifies the explicit xs:string choice controls, and the original attP011 and attP018 fixtures remain at the implicit-type boundary. Next qualify their canonical xs:anySimpleType declarations and bounded fixed-value comparison. [Adoption and verification](schema-rc-readiness/SINGLE-COMPLEX-CHOICE-ADOPTION.md)

## Implicit xs:anySimpleType on qualified local fixed attributes - 8 December 2026

The complex choice implementation is pushed at 6c53f645. The local candidate validates attP011 and rejects attP018 with original attribute type identity. The fresh audit reaches twenty-four matches in 79 cases. Next qualify omission of the optional fixed attribute through schema-supplied facts and detached export. [Adoption and verification](schema-rc-readiness/IMPLICIT-FIXED-ATTRIBUTE-ADOPTION.md)

## Omitted optional implicit fixed attributes on named children - 8 December 2026

The supplied implicit fixed-attribute implementation is pushed at 73a54294. The local candidate validates optional omission and exports the qualified attribute on its child while preserving the original fixture outcomes. Next isolate omitted attribute types from group, reference and choice handling in attLb005. [Adoption and verification](schema-rc-readiness/IMPLICIT-FIXED-ATTRIBUTE-APPLICATION-ADOPTION.md)

## Grouped attributes and named choice preflight - 8 December 2026

The optional implicit fixed-attribute implementation is pushed at 2d70f4b7. The local attLb005 replay isolates omitted type resolution and the grouped named choice branch. Next qualify the explicitly typed choice controls with original group and global reference identities preserved. [Controls and evidence](schema-rc-readiness/ATTRIBUTE-GROUP-CHOICE-NEXT-CONTRACT.md)

## Grouped attributes on a single named choice branch - 8 December 2026

The attLb005 preflight is pushed at ea6fdd00. The local candidate validates the explicitly typed choice controls and preserves the original reference identities. Next qualify implicit xs:anySimpleType on the original direct and grouped attribute declarations. [Adoption and verification](schema-rc-readiness/ATTRIBUTE-GROUP-CHOICE-ADOPTION.md)

## Implicit xs:anySimpleType in grouped choice attributes - 8 December 2026

The explicitly typed grouped-choice implementation is pushed at ca736d44. The local candidate reports Invalid for the original attLb005 and validates the three matching controls. The fresh audit reaches twenty-five matches in 79 cases. Next qualify the omitted optional grouped fixed value and qualified detached export. [Adoption and verification](schema-rc-readiness/GROUPED-IMPLICIT-ATTRIBUTE-ADOPTION.md)

## Omitted optional grouped fixed attributes on named children - 8 December 2026

The grouped implicit-type implementation is pushed at 1ce92f97. The local candidate validates omitted optional grouped fixed values and exports the attribute on its original child. Next isolate the unbounded nested item sequence and country fixed attributes in addD001. [Adoption and verification](schema-rc-readiness/GROUPED-FIXED-ATTRIBUTE-APPLICATION-ADOPTION.md)

## Nested purchase-order item sequence preflight - 8 December 2026

The grouped fixed-value application is pushed at b475267c. The local addD001 replay isolates unbounded particle admission, the aggregate ceiling and country omission. Next qualify a bounded two-item representation on the original two-address shape with both country values supplied. [Controls and evidence](schema-rc-readiness/PURCHASE-ORDER-ITEMS-NEXT-CONTRACT.md)

## Bounded two-item purchase-order sequence - 8 December 2026

The addD001 preflight is pushed at 04bddaa7. The local candidate validates the finite two-item controls with both addresses and supplied country values. The original unbounded fixture remains at its occurrence guard. Next qualify that original declaration with explicit assessed capacity. [Adoption and verification](schema-rc-readiness/PURCHASE-ORDER-BOUNDED-ITEMS-ADOPTION.md)

## Unbounded purchase-order items with explicit assessment capacity - 8 December 2026

The finite two-item implementation is pushed at dc9b4309. The local candidate validates the original addD001 with its unbounded occurrence and a two-item assessment capacity. The fresh audit reaches twenty-six matches in 79 cases. Next qualify omitted country fixed values on the original nested addresses. [Adoption and verification](schema-rc-readiness/PURCHASE-ORDER-UNBOUNDED-ITEMS-ADOPTION.md)

## Omitted optional fixed country on purchase-order addresses - 8 December 2026

The unbounded item implementation is pushed at d80170ce. The local candidate validates omitted country controls and exports each fixed value on its original address. The fresh audit stays at twenty-six matches in 79 cases. Next isolate document-scoped suffix default open content in open040. [Adoption and verification](schema-rc-readiness/PURCHASE-ORDER-COUNTRY-FIXED-ADOPTION.md)

## Document-scoped suffix default open content preflight - 8 December 2026

The two-level integer redefine is pushed in 29bc195e and brings the frozen sample to 45 matches in 79 cases. The local attZ001 probe isolates the prohibited attribute and unbounded global-reference choice across 48 observations. Next qualify the explicit prohibition under a separately named restriction. [Controls and next contract](schema-rc-readiness/REDEFINE-PROHIBITED-ATTRIBUTE-NEXT-CONTRACT.md)

## idH019 preflight

The next bounded case is idH019. The original constraint order and tuple shape are refused, and two occurrence limits are visible with the constraints removed. [Preflight](schema-rc-readiness/IDENTITY-TUPLE-PREFLIGHT.md)
