# XSD 1.1 implementation coverage

<a id="current-conformance-status-14-december-2026"></a>

## Current conformance status (27 December 2026)

On 27 December 2026, #346, #347 and #348 merged. Main at
2281b2410edf96dd2d612500e2a3dba7f12f9e82 includes traversal
cancellation and retains three child indexes. [Draft #349](https://github.com/Fytala-Charles/Bosak.Schema/pull/349)
targets main. Its candidate at cf4fa592 adds the optional fourth
index and fifth recursive choice level within 18 elements.
The [package review](schema-rc-readiness/path-memory/README.md) confirmed three
reflected additions, unchanged default JSON and matching default
managed memory medians across both runs. No schema coverage changes.
The [default workload comparison](schema-rc-readiness/path-workloads/README.md)
at 7686edb9 passed all five local workloads on both packages and
all eight price pairs. The [matched latency study](schema-rc-readiness/path-latency/README.md)
measured 960 documents. Four-step medians were about 994 ms per
document with 14 typed reads on both routes. Production latency
remains unqualified.
The [typed read comparison](schema-rc-readiness/path-reads/README.md) verified
224 documents. Immediate repeats still took about 51 ms per integer.
Preserve ownership and cancellation checks.
Managed thread samples frequently included monitor entry during
atomization. Four separate single-session runs recorded zero monitor
contentions. Keep the existing monitor and lifetime checks.
In the [validation timing study](schema-rc-readiness/path-stages/README.md),
six stored-value validations accounted for about 68% of first-read
time and 96% of repeat-read time. No single site dominated.
Keep the existing lease loop. The [two-member experiment](schema-rc-readiness/path-lease-loop/README.md)
showed inconsistent timing changes when process order was reversed.
All 1,408 callback controls passed in temporary builds.
ADR-065 and production workload budgets remain open. Signed beta.12
remains the baseline and RC promotion stays on hold.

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

The [signed beta.12 replay](schema-rc-readiness/BETA12-PUBLICATION.md) retained 79/79 gap-focused matches and 747/748 earlier matches. Both native sessions agreed on the independent sample of 196 instances. They returned 65 correct verdicts and 131 Unsupported outcomes. These results cover selected valid schemas with bounded inputs.

The [bounded XSLT comparison](schema-rc-readiness/xslt-beta12/README.md) adds an authored recursive choice accepted by the existing XSLT consumer and refused by both native sessions. The [price assessment](schema-rc-readiness/price-beta12/README.md) uses a nonrecursive catalog. The frozen sample totals exclude both diagnostics.

### Optional group attributes in 0.57 development

[Group admission](schema-rc-readiness/optional-group-attributes/README.md) now covers groups consisting entirely of
optional unqualified local declarations with omitted types and no children
or constraints. The signed figures above remain the published baseline.

### Earlier development evidence

Both sessions pass the 151 frozen regression instances on unpublished .97. In the 41-instance review, .97 matches 29 at the Unix epoch and 1 January 2001 UTC, and 30 at 1 January 2026 UTC. Only assert_034 differs by date. All three runs retain 11 Unsupported. Signed beta.11 matches four. These samples do not estimate overall conformance. [Results and limits](schema-rc-readiness/FOLLOWUP97-ADOPTION.md#local-qualification)

The [separate release review](schema-rc-readiness/audit-97/README.md) retained the 61 beta.11 matches and added four in 196 new instances. Both sessions returned Unsupported for the remaining 131. The review does not cover rejection of invalid schemas.

The local candidate matches the original `open009`, `open006` and
`open016` pairs, the original `assert012` negative case, the original
`assert016` positive case, and the original `assert005` pair.
The original `d4_3_15v10` case and its finite variants match across both facades and compilation routes. [Scope and evidence](schema-rc-readiness/D4-3-15V10-UNBOUNDED-ADOPTION.md)

Both original `cta0015` instances match through direct and closed-catalog compilation. [Scope and evidence](schema-rc-readiness/CTA0015-UNBOUNDED-ADOPTION.md)

Both original `cta0013` instances match through direct and closed-catalog compilation. [Scope and evidence](schema-rc-readiness/CTA0013-UNBOUNDED-ADOPTION.md)

The original `wild082` case matches through both compilation routes. [Scope and evidence](schema-rc-readiness/WILD082-ALTERNATIVE-TABLE-ADOPTION.md)

The original `s3_4_1ii04` negative case matches through both compilation routes. [Scope and evidence](schema-rc-readiness/S3-4-1II04-OPEN-QNAME-ADOPTION.md)

The original `s3_4_1ii02` negative case matches through both compilation routes. [Scope and evidence](schema-rc-readiness/S3-4-1II02-DEFAULT-INTERLEAVE-ADOPTION.md)

The original `open024` positive case matches through both compilation routes. [Scope and evidence](schema-rc-readiness/OPEN024-SUFFIX-RESTRICTION-ADOPTION.md)

The original `d4_3_15ii12` negative case returns Invalid through both compilation routes. [Scope and evidence](schema-rc-readiness/D4-3-15II12-RECURSIVE-ASSERTION-ADOPTION.md)

Both original `vc008` instances match through both compilation routes after [empty-list filtering](schema-rc-readiness/VC008-EMPTY-AVAILABILITY-ADOPTION.md) and [numeric comparison](schema-rc-readiness/VC008-COMPARISON-ADOPTION.md).

Both original `wild074` instances match through both compilation routes. [Skip interleave and sibling exclusions](schema-rc-readiness/WILD074-SIBLING-ADOPTION.md)

The original `s3_12v01` instance matches through both compilation routes. [Finite mixed alternatives](schema-rc-readiness/S3-12V01-ADOPTION.md)

The original `s3_12v07` instance matches through both compilation routes. [Integer constructor alternatives](schema-rc-readiness/S3-12V07-ADOPTION.md)

The original `s3_12v09` invoice matches through both compilation routes. [Mixed lax sequences and nested alternatives](schema-rc-readiness/S3-12V09-ADOPTION.md)

Both facades match 35 of 35 broader sample cases,
79 of 79 gap-focused cases, and 747 of 748 earlier cases. The earlier sample retains the [notation discrepancy](unused-notation/EARLIER-SAMPLE-DISPOSITION.md). These frozen samples cover selected workflows. Overall XSD 1.1 conformance and full PSVI remain open.
[Inline all suffix](schema-rc-readiness/OPEN009-ADOPTION.md) · [Default interleave](schema-rc-readiness/OPEN006-ADOPTION.md) · [Date simple content](schema-rc-readiness/OPEN016-ADOPTION.md) · [Attribute assertion](schema-rc-readiness/ASSERT012-ADOPTION.md) · [Date assertion](schema-rc-readiness/ASSERT016-ADOPTION.md) · [Inner-owner assertions](schema-rc-readiness/ASSERT005-ASSERTION-ADOPTION.md)

## Conformance checkpoint (11 December 2026)

The local inline lax suffix candidate matches the original `open001` pair.
Both facades match 8 of 35 broader sample cases, 79 of 79 gap-focused cases,
and 747 of 748 earlier cases. The signed release results below still apply.
[Local qualification](schema-rc-readiness/INLINE-LAX-SUFFIX-ADOPTION.md)

## Conformance checkpoint (10 December 2026)

Bosak.Schema implements bounded XSD 1.1 profiles. Full XSD 1.1 conformance and full PSVI remain open. The selected fixtures measure supported workflows within their recorded scope.

| Frozen replay | Signed beta.9 | Signed beta.10 | Signed beta.11 |
| --- | ---: | ---: | ---: |
| Earlier sample with retained catalogs | 747 of 748 | 747 of 748 | 747 of 748 |
| Gap-focused sample | 7 of 79 | 55 of 79 | 79 of 79 |
| Package-only consumer tests | 30,442 | 30,684 | 30,879 |

Both facades agree on all 827 signed beta.11 observations. The notation public identifier accounts for the single earlier nonmatch. The signed beta.11 DLL reproduces both sealed reports byte for byte. It preserves 55 public types and 663 reflected member rows from signed beta.10. [Beta.11 publication](schema-rc-readiness/BETA11-HOSTED-PREPARATION.md#registry-publication) [Earlier-sample disposition](unused-notation/EARLIER-SAMPLE-DISPOSITION.md)

The local candidate admits named types with a required all group and lax suffix or interleave, including an overlapping wildcard such as `##any`. It also admits bounded closed all-to-all extension, explicit lax interleaved extension over an unrestricted lax suffix, and closed all restriction of an interleaved integer all base. The latter two can govern a required singleton local member of an inline root sequence. On both facades, the unchanged s3_4_1v08 instance is Valid and the unchanged s3_4_1ii05 instance is Invalid as expected. The broader sample moves from 4 of 35 on signed beta.11 to 6 of 35 on the candidate. [Broader preflight and candidate results](schema-rc-readiness/BETA11-BROADER-PREFLIGHT.md)

The local open-content package passed 30,916 package-only consumer tests and reproduced the source candidate's broader replay at 6 of 35. All 55 exported types and 663 reflected member entries match signed beta.11. [Package qualification receipt](schema-rc-readiness/BETA11-OPEN-ALL-LOCAL-PACKAGE-QUALIFICATION.json)

## Beta.10 conformance checkpoint (9 December 2026)

Bosak.Schema implements bounded XSD 1.1 profiles. Full XSD 1.1 conformance and full PSVI remain open. The selected fixtures measure supported workflows and do not provide an overall specification denominator.

| Frozen replay | Signed beta.9 | Signed beta.10 |
| --- | ---: | ---: |
| Earlier sample with retained catalogs | 747 of 748 | 747 of 748 |
| Gap-focused sample | 7 of 79 | 55 of 79 |
| Package-only consumer tests | 30,442 | 30,684 |

Both facades agree across all 827 beta.10 cases, with zero mismatches or harness errors. The earlier cohort has one Unsupported case in the notation review. The later sample is disjoint from the earlier cohorts and uses the same pinned upstream revision. The signed beta.10 DLL matches the exact hosted DLL used for both replays. [Signed beta.9 baseline](schema-056-beta9-readiness/README.md) [Signed beta.10 verification](schema-rc-readiness/BETA10-HOSTED-REVIEW.md#published-beta10-package) [Frozen sample selection](schema-rc-readiness/README.md)

| Frozen sample stratum | Matches | Assembly Unsupported | Compile Unsupported |
| --- | ---: | ---: | ---: |
| include | 2 | 6 | 0 |
| import | 0 | 6 | 0 |
| redefine | 6 | 1 | 0 |
| override | 12 | 0 | 0 |
| key | 3 | 4 | 0 |
| unique | 2 | 5 | 0 |
| keyref | 5 | 0 | 2 |
| element-default | 6 | 0 | 0 |
| element-fixed | 6 | 0 | 0 |
| attribute-default | 7 | 0 | 0 |
| attribute-fixed | 6 | 0 | 0 |
| **Total** | **55** | **22** | **2** |

Of the 22 assembly refusals, nine share the identity-path prefix diagnostic and six involve import scope. The two compile refusals are in the keyref stratum. Choose the next assembly slice by checking shared mechanisms against representative consumer catalogs. Broader composition, identity-constraint paths and scopes, PSVI and Core C45 acceptance remain separate work.


## Unicode digit escape candidate (1 December 2026)

The isolated Unicode digit escape candidate implements XSD 1.1 Datatypes Appendix G `\d` semantics within the bounded pattern grammar. The original SKU catalog gap closes in both facades. The frozen pilot, structural and datatype sample counts reproduce the prior qualification. [Scope and evidence](unicode-digit-pattern/README.md).


Updated 28 November 2026. [Current 28-area matrix](suffix-instance-type-refusal/CURRENT-MATRIX.json); earlier dossiers remain historical.

Development 0.54 qualifies correct Unsupported classification for excluded suffix xsi:type before global declaration lookup. All 31,387 source tests (2,226 internal / 29,161 public) and 29,161 overlapping exact-package checks pass. All 31,378 prior names and original fixture bytes remain. 3 authored contracts through both facades plus 3 native proofs add 9 checks. Historical reconciliations: 0 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending.

Conditional inclusion, chameleon assembly, relative namespace policy, broader open content and full XSD 1.1/PSVI/C45 remain separate gaps. Samples are not exhaustive; no overall specification percentage is justified.

## Experimental assembly review

The [updated matrix with separate experimental evidence](conditional-inclusion-feasibility/CURRENT-MATRIX.json) preserves shipping 0.54 coverage. Conditional version filtering is qualified only in an isolated source experiment; chameleon handling is a context preflight. Neither advances production conformance or establishes a specification denominator. [Findings and next adoption](conditional-inclusion-feasibility/README.md).

## Bounded schema version filtering (29 November 2026)

Development 0.55 applies bounded minVersion and maxVersion filtering at fixed XSD 1.1 before native schema checks and catalog discovery. The local candidate passes 31,533 source tests and 29,299 overlapping exact-package consumer tests. The original recovered vc004 case passes through both catalog facades. Type and facet availability predicates remain Unsupported on retained nodes. API 55/663 and nine signed Core 1.86.0 payloads match the prior qualified identities. [Scope and qualification](version-filtering/README.md).

## Bounded chameleon source contexts (29 November 2026)

Development 0.56 supports bounded chameleon projection for named scalar restrictions in explicit closed catalogs. The source URI and effective namespace govern reuse. Canonical projected types retain a private original-source coordinate. Version filtering precedes projection, and QName literals retain their source scope. [Scope and adoption](chameleon-context/README.md). The bounded profile carries no general XSD 1.1 conformance claim.

## XSD word escape candidate (1 December 2026)

The bounded regex candidate implements XSD 1.1 Datatypes Appendix G.4.2.5 word and nonword escapes. SP-053 is an added authored admission. [Scope and evidence](word-pattern-escapes/README.md).

## XSD name and nondigit escape candidate (1 December 2026)

The bounded regex candidate covers all ten multi-character escapes defined by XSD 1.1 Datatypes Appendix G.4.2.5. General Unicode category and block escapes and character-class subtraction are separate grammar gaps. [Scope and evidence](name-and-nondigit-pattern-escapes/README.md).

## XSD Unicode general-category escape candidate (1 December 2026)

The bounded regex candidate implements XSD 1.1 Datatypes general-category syntax and scalar membership. The frozen datatype cohort now has 585 matches and 13 Unsupported. Unicode blocks and character-class subtraction remain open. [Scope and evidence](unicode-general-category-patterns/README.md).

## XSD Unicode block and class subtraction candidate (1 December 2026)

The bounded regex candidate adds Unicode block escapes and nested character-class subtraction under the existing finite pattern profile. The frozen datatype cohort remains at 585 matches and 13 Unsupported. [Unicode block evidence](unicode-block-patterns/README.md) ? [Subtraction evidence](character-class-subtraction/README.md).

## Atomic xsi:type selection on anyType roots (1 December 2026)

The original dtZ86723 case advances from Unsupported to its expected Invalid result. The frozen datatype cohort now has 586 matches and 12 Unsupported. [Scope and evidence](anytype-root-scalar-selection/README.md).

## Extended sequence terminal occurrences (1 December 2026)

The frozen datatype cohort now has 589 matches and nine Unsupported. Three original sequence-particle cases moved from compile Unsupported to assessment Invalid. [Scope and evidence](extended-terminal-occurrences/README.md).

## Integer assertion facets (1 December 2026)

The bounded integer assertion facet candidate adds two structural sample matches from XSD 1.1 Datatypes ?4.3.15. Other datatype families and general XPath expressions remain open. [Scope and evidence](integer-assertion-facets/README.md).

## String assertion facets (1 December 2026)

The frozen structural cohort now has 81 matches and 48 Unsupported. Four original string assertion cases moved to their expected assessment outcome. [Scope and evidence](string-assertion-facets/README.md).

## Provided value constraints on xs:anyType (1 December 2026)

The frozen structural cohort now has 85 matches and 44 Unsupported after admitting provided-content constraints on supported anyType declarations. [Scope and evidence](anytype-provided-value-constraints/README.md).

## Integer-list simple-content assertions (1 December 2026)

The frozen structural cohort now has 87 matches and 42 Unsupported after admitting bounded assertions on integer-list simple content. [Scope and evidence](integer-list-content-assertions/README.md).

## Global substitution member type inheritance (1 December 2026)

The frozen structural cohort now has 89 matches and 40 Unsupported after admitting bounded global substitution member type inheritance. [Scope and evidence](substitution-member-root-type/README.md).

## Closed sequence substitution (1 December 2026)

The native profile implements direct same-type substitution for non-overlapping sequence references. Frozen structural counts remain at 89 matches and 40 Unsupported. [Scope and evidence](sequence-substitution-members/README.md).

## Closed choice and all substitution (1 December 2026)

The native profile implements direct same-type substitution for supported non-overlapping sequence, choice and all references. Frozen structural counts stay at 89 matches and 40 Unsupported. [Scope and evidence](choice-all-substitution-members/README.md).

## Explicit block controls on global atomic elements (1 December 2026)

The native profile implements explicit block controls on supported global atomic-typed elements. Frozen structural counts stay at 89 matches and 40 Unsupported. [Scope and evidence](global-element-substitution-blocks/README.md).

## Substitution-only schema block defaults (1 December 2026)

The native profile implements substitution-only schema block defaults and explicit local atomic block overrides. Frozen structural counts stay at 89 matches and 40 Unsupported. [Scope and evidence](schema-substitution-block-default/README.md).

## Direct restriction substitution members (1 December 2026)

The native profile implements direct atomic restriction substitutions across supported sequence, choice and all references. Frozen structural counts stay at 89 matches and 40 Unsupported. [Scope and evidence](direct-restriction-substitution-members/README.md).

## Atomic restriction-chain substitution (2 December 2026)

The native profile implements transitive recorded atomic type restrictions for direct same-namespace substitution affiliations. [Scope and evidence](atomic-restriction-chain-substitution/README.md).

## Transitive substitution affiliations (2026-12-02)

The native profile implements transitive substitution affiliation matching for closed same-namespace chains with one head per member. It applies the referenced head?s blocking and validates using the matched member?s declaration. [Scope and evidence](substitution-affiliation-chains/ADOPTION.md).

## Multiple substitution heads (2026-12-02)

The native profile implements nonempty, ordered head lists for bounded same-namespace substitution affiliations and checks type eligibility against every direct head. [Scope and evidence](multiple-substitution-heads/ADOPTION.md).

## Inline substitution member types (2026-12-02)

The native profile implements inline simple-type precedence over substitution-head inheritance for admitted atomic restriction chains. [Scope and evidence](inline-substitution-member-types/ADOPTION.md).

## Element final for substitution affiliations (2026-12-02)

The native profile implements explicit element final exclusions for direct, bounded atomic affiliations. The transitive matching rule uses the existing block checks. [Scope and evidence](element-substitution-final/ADOPTION.md).

## Integer substitution under decimal heads (2026-12-02)

The native profile includes the built-in integer-to-decimal restriction edge when validating affiliations and applying head restriction controls. [Scope and evidence](integer-decimal-substitution/ADOPTION.md).

## Schema-wide element blocking (2026-12-02)

The native profile implements schema block defaults for admitted substitution-group matching and atomic instance-type selection. Complex derivation remains outside this slice. [Scope and evidence](schema-block-default/ADOPTION.md).

## Empty substitution-head lists (2026-12-02)

The native profile treats a zero-item substitutionGroup QName list as an empty affiliation set within the existing declaration and lexical bounds. [Scope and evidence](empty-substitution-head-lists/ADOPTION.md).

## List restrictions in substitution groups (2026-12-02)

The native profile implements substitution across recorded list restrictions and applies schema restriction blocking when matching a head particle. [Scope and evidence](list-restriction-substitution/ADOPTION.md).

## Union restrictions in substitution groups (2026-12-02)

The native profile implements affiliation through recorded union restriction ancestry. The separate transitive union-membership rule remains outside this slice. [Scope and evidence](union-restriction-substitution/ADOPTION.md).

## Union membership in substitution groups (2026-12-02)

The native profile implements direct and transitive unfaceted union membership for substitution affiliation. Instance-type override through union membership remains outside this slice. [Scope and evidence](union-membership-substitution/ADOPTION.md).

## Explicit blocking on list and union elements (2026-12-02)

The native profile implements explicit element block and final for admitted list and union declarations. [Scope and evidence](compound-element-substitution-controls/ADOPTION.md).

## Atomic xsi:type selection through union membership (2026-12-02)

The native profile implements atomic xsi:type overrides through unfaceted union membership. List and union selections through membership remain outside this slice. [Scope and evidence](union-member-instance-type/ADOPTION.md).

## List xsi:type selection through union membership (2026-12-02)

The native profile implements list xsi:type overrides through unfaceted union membership. Union-valued selections through membership remain outside this slice. [Scope and evidence](list-member-instance-type/ADOPTION.md).

## Union-valued xsi:type through union membership (2026-12-02)

The native profile implements atomic, list, and union xsi:type overrides through unfaceted union membership within the existing native bounds. [Scope and evidence](nested-union-instance-type/ADOPTION.md).

## Integer xsi:type on decimal declarations (2026-12-02)

The native profile implements integer-family xsi:type selection on built-in decimal declarations and compares explicit integer content with fixed decimal values exactly. [Scope and evidence](integer-decimal-instance-type/ADOPTION.md).

## Orders catalog mixed-content occurrences (2026-12-02)

The native profile can assess the original orders catalog within the existing scalar budget. Extended sole scalar sequences under mixed parents reserve one of the 16 slots for the parent. [Scope and evidence](orders-mixed-occurrences/ADOPTION.md).

## Explicit closed content - 2 December 2026

The explicit mode="none" follow-up adds coverage for closed inline root atomic sequences and leaves all 748 frozen case observations unchanged. [Adoption and verification](closed-open-content/ADOPTION.md)

## Strict suffix on an empty sequence - 2 December 2026

The empty-sequence strict suffix slice adds authored coverage. The 748 frozen case observations retain their previous outcomes. [Adoption and verification](empty-strict-suffix/ADOPTION.md)

## Lax suffix on an empty sequence - 2 December 2026

The empty-sequence lax suffix adds authored coverage. The 748 unchanged frozen observations retain their previous outcomes. [Adoption and verification](empty-lax-suffix/ADOPTION.md)

## Explicit open content precedence - 2 December 2026

The original open010 pair now compiles and reaches the expected valid and invalid assessments. The existing frozen fixture bytes are retained. [Adoption and verification](open010-default-precedence/ADOPTION.md)

## Schema default on a bare empty sequence - 2 December 2026

The original open011 and open012 positive and negative instances now compile and reach their expected assessments. Their original fixture bytes are retained. [Adoption and verification](default-open-empty/ADOPTION.md)

## Schema default suffix on a mixed root - 2 December 2026

The original open013 positive case now compiles and validates with its original mixed XML. Other frozen observations retain their outcomes. [Adoption and verification](default-open-mixed/ADOPTION.md)

## Repeated required sequence particles - 2 December 2026

The required-occurrence change adds authored minimum and maximum coverage. All 748 frozen case observations retain their previous outcomes. [Adoption and verification](required-repeated-particles/ADOPTION.md)

## Explicit interleave on a local sequence - 2 December 2026

Both original open007 cases now compile and reach the expected valid and invalid assessments. The other frozen observations retain their outcomes. [Adoption and verification](open007-interleave/ADOPTION.md)

## Implicit lax interleave on a named type - 2 December 2026

The original IBM s3_4_1v03 case now compiles and validates. Other frozen observations retain their outcomes. [Adoption and verification](named-empty-interleave/ADOPTION.md)

## Imported named empty complex types - 2 December 2026

The imported empty complex-type slice adds authored catalog coverage. The frozen observations retain their previous outcomes. [Adoption and verification](imported-empty-complex/ADOPTION.md)

## Imported attribute groups - 2 December 2026

The foreign group import slice adds authored catalog coverage while retaining the existing frozen case outcomes. [Adoption and verification](foreign-attribute-groups/ADOPTION.md)

## Source-local catalog default attributes - 2 December 2026

Both original open205 instances now reach their expected assessments through the recovered catalog. The single-text replay retains its existing results for the same cases because it cannot supply the import. [Adoption and verification](catalog-source-defaults/ADOPTION.md)

## Chameleon attribute wildcard - 3 December 2026

Both original wild011 instances now compile and reach the expected assessments through the recovered catalog. The single-document outcomes remain unchanged. [Adoption and verification](chameleon-wild011/ADOPTION.md)

## Chameleon element wildcard - 3 December 2026

Both original wild012 instances now reach their expected assessments through the recovered catalog. Other frozen outcomes match the preceding candidate. [Adoption and verification](chameleon-wild012/ADOPTION.md)

## Chameleon simple-content extension - 3 December 2026

The original ctE018 fixture now reaches the expected valid assessment through its recovered catalog. Other frozen outcomes match the preceding candidate. [Adoption and verification](chameleon-cte018/ADOPTION.md)

## Text restriction attribute references - 3 December 2026

The ctE019 inline control qualifies restriction attribute uses. Original frozen case outcomes remain unchanged pending chameleon projection. [Adoption and verification](simple-restriction-attributes/ADOPTION.md)

## Chameleon restriction attribute references - 3 December 2026

The original ctE019 instance now reaches the expected valid assessment through its recovered catalog. Other frozen outcomes match the preceding candidate. [Adoption and verification](chameleon-cte019/ADOPTION.md)

## Unused location-free imports - 3 December 2026

The original schE4 valid case now matches through both facades and both recovered-catalog trial modes. [Adoption and verification](location-free-import/ADOPTION.md)

## Literal relative wildcard namespaces - 3 December 2026

The wildcard slice adds authored relative-namespace coverage. Original frozen case outcomes remain unchanged. [Adoption and verification](relative-wildcard-namespace/ADOPTION.md)

## Unused notation declarations - 3 December 2026

The 806 frozen observations retain their validation outcomes. Seven NOTATION datatype observations change first-refusal reason from DeclarationShape to ValueType. The original anyURI_a002 catalog remains unsupported. [Adoption and verification](unused-notation/ADOPTION.md)

## Empty redefine - 3 December 2026

The 806 frozen observations match the notation candidate exactly. The unchanged anyURI_a002 catalog remains unsupported. [Adoption and verification](empty-redefine/ADOPTION.md)

## Unresolved include - 3 December 2026

Across 806 frozen observations, 16 move from assembly refusal to compilation refusal. Compile and assessment outcomes retain their prior values. [Adoption and verification](unresolved-include/ADOPTION.md)

## Unresolved relative import - 3 December 2026

The 806 frozen observations retain their compile and assessment outcomes. Four anyURI_a002 observations advance from assembly refusal to compilation refusal at the notation public identifier. [Adoption and verification](unresolved-relative-import/ADOPTION.md)

## Native conditional type assignment preflight - 3 December 2026

Both original typeAlternatives_005 cases remain unsupported on published beta.5 through both native facades. Independent declaration controls expose support needed for a scalar child alternative and an inheritable parent attribute. The implementation contract records a selector-sensitive control in addition to the upstream outcomes. [Scope and evidence](cta-inherited-scalar/NEXT-CONTRACT.md)

## Inherited scalar type alternatives - 3 December 2026

Across 806 frozen observations, both typeAlternatives_005 cases now match. Two typeAlternatives_004 cases remain Unsupported and move from DeclarationShape to ValueType. All other outcomes and first-refusal reasons match. [Adoption and verification](cta-inherited-scalar/ADOPTION.md)

## Inherited complex type alternative preflight - 4 December 2026

Both original typeAlternatives_004 outcomes still stop at the scalar alternative type check. The isolated controls identify independent limits in complex extension, assertion grammar, and inheritable attribute handling. [Contract and evidence](cta-inherited-complex/NEXT-CONTRACT.md)

## Integer child parity assertion - 4 December 2026

The direct parity controls now match through both facades. The 806 frozen replay observations retain their previous results, including the original typeAlternatives_004 refusal. [Adoption and verification](cta-inherited-complex/PARITY-ADOPTION.md)

## Assertion-only complex extension - 4 December 2026

The named extension controls match through both facades and all 806 frozen observations agree with the preceding parity candidate. [Adoption and verification](cta-inherited-complex/EXTENSION-ADOPTION.md)

## Inherited Boolean complex alternative - 4 December 2026

The frozen set of 806 observations adds two original matches for typeAlternatives_004. Authored controls verify the selected extension and declared fallback independently. [Adoption and verification](cta-inherited-complex/BOOLEAN-ADOPTION.md)

## Inherited integer alternative preflight - 4 December 2026

The original s3_12v11 remains Unsupported through both native facades. Independent controls isolate the CTA owner check, inheritable attribute refusal, and complex occurrence limit. [Contract and evidence](cta-inherited-integer/NEXT-CONTRACT.md)

## Extended complex occurrence - 4 December 2026

The isolated repeated owner control now validates through both facades and the 806 frozen observations match the Boolean CTA candidate. [Adoption and verification](cta-inherited-integer/OCCURRENCE-ADOPTION.md)

## Finite inherited integer type table - 4 December 2026

The finite control verifies threshold behavior and independent owner context. All 806 frozen observations retain their previous outcomes. [Adoption and verification](cta-inherited-integer/FINITE-CTA-ADOPTION.md)

## Extended inherited integer alternatives - 4 December 2026

The unchanged s3_12v11 case becomes Valid. The other 805 frozen observations match the finite-selector candidate. [Adoption and verification](cta-inherited-integer/EXTENDED-CTA-ADOPTION.md)

## cta0042 preflight - 4 December 2026

The original remains Unsupported through both beta.6 facades. Isolated controls identify same-name position and attributed simple-content restriction gaps. [Contract and evidence](cta0042-beta6/NEXT-CONTRACT.md)

## Retained attributes on string restrictions - 4 December 2026

The isolated cta0042 restrictions without assertion facets compile and validate. The original fixture retains its refusal and the 806 frozen observations match beta.6. [Adoption and verification](cta0042-beta6/ATTRIBUTE-ADOPTION.md)

## String castability predicates - 4 December 2026

The string castability controls cover lexical, scope and capacity boundaries. All 806 frozen observations match the previous candidate. [Adoption and verification](cta0042-beta6/CASTABILITY-ADOPTION.md)

## Complex simple-content castability - 4 December 2026

Both native facades validate the castable controls and reject the noncastable controls. The original cta0042 remains Unsupported and all 806 frozen observations match the previous candidate. [Adoption and verification](cta0042-beta6/COMPLEX-CASTABILITY-ADOPTION.md)

## Ordered local lexical type alternatives - 4 December 2026

Both native facades select the integer and double branches, preserve lexical fallback and honor first-match ordering. The original fixture remains Unsupported at the same-name guard and all 806 frozen observations match. [Adoption and verification](cta0042-beta6/LOCAL-TYPE-TABLE-ADOPTION.md)

## Fixed-one same-name type tables - 4 December 2026

The original cta0042 validates with equivalent XML through both native facades. Exactly one of 806 frozen observations changed. Authored controls verify positional identity, branch-sensitive failure, conflicting tables, missing and excess children, and the optional-position refusal. [Adoption and verification](cta0042-beta6/SAME-NAME-TYPE-TABLE-ADOPTION.md)

## Global Boolean type alternative preflight - 4 December 2026

Both facades confirm independent compile gaps for global Boolean-cast selection and named complex-content restriction. The original `typeAlternatives_006_2` stops at the restriction. [Contract and evidence](cta-boolean-global/NEXT-CONTRACT.md)

## Named element-only sequence restriction - 4 December 2026

Both native facades qualify the isolated complex-content restriction and reject an added particle or omission of a required base particle. The original typeAlternatives_006_2 reaches the global selector refusal and all 806 frozen observations match. [Adoption and verification](cta-boolean-global/RESTRICTION-ADOPTION.md)

## Global Boolean-cast type alternative - 4 December 2026

Both native facades validate the original typeAlternatives_006_2 with equivalent XML. It is the only change in 806 frozen observations relative to the preceding restriction candidate. Authored controls verify both branches and the profile boundaries. [Adoption and verification](cta-boolean-global/GLOBAL-SELECTOR-ADOPTION.md)

## Root integer uniqueness - 5 December 2026

Both original integer uniqueness cases are admitted. The frozen replay changes exactly those two observations out of 806, and the authored controls cover lexical aliases, selector binding and sequence capacity. [Adoption and verification](schema-identity-unique-preflight/ADOPTION.md)

## Optional attributes on named integer content - 5 December 2026

Both attributed integer controls qualify through both native facades. All 806 frozen observations match the preceding candidate and the unchanged compound fixtures stop at extended occurrence. [Adoption and verification](schema-identity-unique-preflight/INTEGER-ATTRIBUTE-ADOPTION.md)

## Extended named content occurrence - 5 December 2026

Both native facades qualify the isolated repeated-content controls, including sixteen attributed values, capacity refusal at seventeen and schema maximum enforcement. All 806 frozen observations match. [Adoption and verification](schema-identity-unique-preflight/NAMED-REPETITION-ADOPTION.md)

## Root uniqueness with two attribute fields - 5 December 2026

Both native facades match the original two-attribute outcomes. The authored controls verify actual integer comparison, ordinal string comparison, missing fields, and owner separation. The existing 806 frozen observations match the previous candidate. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-TUPLE-ADOPTION.md)

## Root uniqueness with an integer attribute and self field - 5 December 2026

Both native facades reject the original s3_11_2ii03i duplicate. Controls confirm that integer aliases collide in both positions, different values remain distinct, and fields from an incomplete tuple are omitted. The 806 frozen observations match the previous candidate. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-SELF-ADOPTION.md)

## Extended named two-child occurrence - 5 December 2026

Both native facades qualify the isolated repeated two-child controls and distinguish schema occurrence violations from native capacity. All 806 frozen observations match. [Adoption and verification](schema-identity-unique-preflight/KEY-REPETITION-ADOPTION.md)

## Root keys over required scalar children - 5 December 2026

Both native facades accept s3_11_2v03i and reject the duplicate in s3_11_2ii04i. Controls cover typed duplicate comparison, omitted required fields, catalog QName binding and selector scope. All 806 frozen observations match. [Adoption and verification](schema-identity-unique-preflight/ROOT-KEY-ADOPTION.md)

## Extended named two-child occurrence with an optional attribute - 5 December 2026

Both native facades qualify the isolated repeated attributed particle. All 806 frozen observations match, and the unchanged original mixed keys still reach the attribute field refusal. [Adoption and verification](schema-identity-unique-preflight/MIXED-KEY-REPETITION-ADOPTION.md)

## Root key over a child and attribute - 5 December 2026

Both native facades match the original mixed-key outcomes. The controls verify integer alias comparison, field order, required attribute presence and the catalog boundary. All 806 frozen observations match. [Adoption and verification](schema-identity-unique-preflight/MIXED-KEY-ADOPTION.md)

## Shared occurrence budget for two named sequences - 5 December 2026

Both native facades qualify the isolated unbounded particle pair, distinguish schema validity from native capacity, and retain all 806 frozen observations. [Adoption and verification](schema-identity-unique-preflight/SHARED-REPETITION-ADOPTION.md)

## Independent keys on the shared root sequence - 5 December 2026

Both native facades match the key-only controls, isolate duplicates to their own key and preserve the original QName binding. All 806 frozen observations match. [Adoption and verification](schema-identity-unique-preflight/SHARED-ROOT-KEYS-ADOPTION.md)

## Root key reference on the shared sequence - 5 December 2026

The unchanged `s3_11_2v05i` and `s3_11_2ii06i` fixtures, pinned at W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`, now assess as Valid and Invalid respectively through both facades. All 806 frozen observations are unchanged. [Adoption and verification](schema-identity-unique-preflight/ROOT-KEYREF-ADOPTION.md)

## Expanded shared occurrence for department and employee - 5 December 2026

The expanded sequence structure from the W3C `s3_11_2v06i` and `s3_11_2ii07i` fixtures is admitted with identity constraints removed. The unchanged fixtures still require the additional root key and reference bindings. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-SHARED-SEQUENCE-ADOPTION.md)

## Attribute-backed key on the shared root - 5 December 2026

Both facades qualify the three root keys from `s3_11_2v06i` and `s3_11_2ii07i` with keyrefs removed. An absent attribute or a duplicate typed attribute key invalidates the instance. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-ROOT-KEY-ADOPTION.md)

## Two references on the expanded shared root - 5 December 2026

The unchanged W3C `s3_11_2v06i` and `s3_11_2ii07i` fixtures now assess as Valid and Invalid respectively through both facades at xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. [Adoption and verification](schema-identity-unique-preflight/DUAL-ROOT-KEYREF-ADOPTION.md)

## Bounded five-level sequence for nested identity constraints - 5 December 2026

The W3C idZ008.i instance is admitted when both schema identity constraints are removed. The original schema still requires local identity constraints and reference lookup across scopes. [Adoption and verification](schema-identity-unique-preflight/NESTED-KEYREF-STRUCTURE-ADOPTION.md)

## Outer key on the bounded five-level sequence - 6 December 2026

The key-only idZ008 variant now rejects its selected anyType field. The positive controls qualify an empty selection and an explicitly typed string field. The unchanged original still requires the nested reference. [Adoption and verification](schema-identity-unique-preflight/OUTER-KEY-ADOPTION.md)

## Nested keyref scope for idZ008 - 6 December 2026

The unchanged W3C idZ008.i fixture is now a matching invalid assessment. It is the only changed outcome among the 806 frozen observations relative to the preceding candidate. [Adoption and verification](schema-identity-unique-preflight/SCOPED-KEYREF-ADOPTION.md)

## Direct NOTATION enumeration - 6 December 2026

The native profile implements bounded direct NOTATION enumeration with declaration lookup and QName identity. The seven original W3C facet fixtures still require derived restrictions. [Adoption and verification](coverage-driven-400/NOTATION-ENUMERATION-ADOPTION.md)

## Derived NOTATION enumeration on nested attributes - 6 December 2026

The unchanged W3C NOTATION_enumeration003 instance now assesses as Invalid and NOTATION_enumeration004 as Valid. These are the only two changes among 806 frozen observations. [Adoption and verification](coverage-driven-400/NOTATION-DERIVED-ADOPTION.md)

## Lexical NOTATION pattern over an enumeration - 6 December 2026

The unchanged W3C NOTATION_pattern001 fixture now assesses as Valid. It is the only changed outcome among 806 frozen observations relative to the preceding candidate. [Adoption and verification](coverage-driven-400/NOTATION-PATTERN-ADOPTION.md)

## Deprecated NOTATION length facets - 6 December 2026

The four unchanged NOTATION length fixtures now assess as Valid. The datatype cohort has 596 matching observations out of 598, with ID_test64335 and anyURI_a002_1337 remaining Unsupported. [Adoption and verification](coverage-driven-400/NOTATION-LENGTH-ADOPTION.md)

## Bounded repeated choice of product records - 6 December 2026

The original product instance now validates against the flattened choice control. The unchanged schema still requires its abstract complex-content extension chains. [Adoption and verification](coverage-driven-400/PRODUCT-CHOICE-ADOPTION.md)

## Direct extension of the abstract product type - 6 December 2026

The isolated Apparel extension control now validates while retaining the original inherited declarations. The unchanged product catalog still requires the concrete media extensions. [Adoption and verification](coverage-driven-400/PRODUCT-EXTENSION-ADOPTION.md)

## Concrete string and date extensions of the abstract media type - 6 December 2026

The unchanged ID_test64335 fixture now assesses as Valid. The pinned datatype cohort has 597 matches out of 598. The remaining case is the previously reviewed anyURI_a002_1337 notation discrepancy. [Adoption and verification](coverage-driven-400/PRODUCT-MEDIA-ADOPTION.md)

## Required local skip particle after a date - 6 December 2026

The wild080 date-plus-skip controls now validate with the global declaration removed or with an explicit integer type. The original unconditional type alternative remains unsupported. [Adoption and verification](expanded-conformance/WILD080-SKIP-ADOPTION.md)

## Global unconditional integer type alternative - 6 December 2026

The original W3C wild080 fixture now yields its expected valid assessment. It is the only change among 806 frozen observations relative to the preceding candidate. [Adoption and verification](expanded-conformance/WILD080-ALTERNATIVE-ADOPTION.md)

## Local beta.10 package checkpoint (9 December 2026)

Local candidate 0.56.0-beta.10.local.1 matches 747 of 748 earlier cases with retained catalogs and 51 of 79 gap-focused cases through both facades. The candidate admits idL053 and idL055. The largest remaining first-refusal group is thirteen identity paths stopped by the catalog prefix guard. [Package qualification](schema-rc-readiness/BETA10-LOCAL-QUALIFICATION.md)

## Local key and unique development checkpoint

The native source replay now matches 53 of 79 gap-focused cases, with 24 assembly refusals and two compile refusals. The earlier cohort remains at 747 of 748. The two new matches are idG008 and idF005. [Source replay](schema-rc-readiness/LOCAL-IDENTITY-PATH-RC-REPLAY.json)

## Local string self-key development checkpoint

The source replay now matches 54 of 79 gap-focused cases, with 23 assembly refusals and two compile refusals. The earlier cohort remains at 747 of 748. The newly admitted idL026 case uses a repeated string reference and a local self field. [Source replay](schema-rc-readiness/LOCAL-STRING-SELF-KEY-RC-REPLAY.json)

## Typed local self-unique development checkpoint

The source replay now matches 55 of 79 gap-focused cases, with 22 assembly refusals and two compile refusals. The earlier cohort remains at 747 of 748. The newly admitted idF012 case retains distinct Boolean and Decimal values from its nested anyType instance type requests. [Source replay](schema-rc-readiness/TYPED-SELF-UNIQUE-RC-REPLAY.json)

## Second local beta.10 package checkpoint

The exact local 0.56.0-beta.10.local.2 package reproduces 747 of 748 earlier and 55 of 79 gap-focused matches through both facades. The older cohort retains the notation-related refusal, and the gap-focused sample has 22 assembly and two compile refusals. [Package qualification](schema-rc-readiness/BETA10-LOCAL2-QUALIFICATION.md)

## Local attribute-key development checkpoint

The source candidate matches 56 of 79 gap-focused cases, with 21 assembly refusals and two compile refusals. All 748 earlier outcomes are preserved, including one Unsupported. The added match is idG009. [Exact source replay](schema-rc-readiness/LOCAL-ATTRIBUTE-KEY-RC-REPLAY.json)

## Qualified named-table unique candidate

The isolated source candidate reaches 57 of 79 gap-focused matches, with 20 assembly refusals and two compile refusals. All 748 earlier outcomes are preserved. The added match is idL004. [Scope and qualification](schema-rc-readiness/QUALIFIED-TABLE-UNIQUE.md)

## Standalone local table tuple uniqueness candidate

The isolated source candidate reaches 58 of 79 gap-focused matches. The added match is idF021, and all 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/LOCAL-TABLE-TUPLE-UNIQUE.md)

## Foreign selector on a bounded qualified table candidate

The isolated source candidate reaches 59 of 79 gap-focused matches. The added match is idF023, and all 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/FOREIGN-TABLE-UNIQUE.md)

## Schema-default namespace integer key candidate

The isolated source candidate reaches 61 of 79 gap-focused matches. The two added matches are the unchanged valid and invalid id051 instances. All 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/SCHEMA-DEFAULT-INTEGER-KEY.md)

## Repeated scalar choice union self-key candidate

The combined id051 and idL091 source candidate reaches 62 of 79 gap-focused matches. Relative to the id051 review head, only idL091 changes. All 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/SCALAR-CHOICE-UNION-KEY.md)

## Integer simple-content uniqueness candidate

The isolated source candidate reaches 64 of 79 gap-focused matches. The two added matches are the unchanged unique001 instances. All 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/COMPLEX-INTEGER-FIELD-UNIQUE.md)

## Strict repeated catalog choice candidate

The source candidate reaches 66 of 79 gap-focused matches. The two added matches are the original schC3 and schC4 catalogs and instances. All 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/STRICT-REPEATED-CATALOG-CHOICE.md)

## String minLength redefine with strict scalar choice candidate

The isolated source candidate reaches 67 of 79 gap-focused matches. The added match is the original schP2, and all 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/STRING-MINLENGTH-REDEFINE.md)

## Chameleon anyType sequence restriction candidate

The source candidate reaches 68 of 79 gap-focused matches, adding the unchanged particlesIc007 instance. All 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/CHAMELEON-ANYTYPE-RESTRICTION.md)

## Chameleon model group with bounded recursive attribute use

The isolated source candidate reaches 69 of 79 gap-focused matches. The added match is the original xsd024, and all 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/CHAMELEON-RECURSIVE-GROUP.md)

## Chameleon recursive child-path assertion candidate

The isolated source candidate reaches 71 of 79 gap-focused matches. The two added matches are the unchanged valid and invalid assert020 instances. All 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/CHAMELEON-RECURSIVE-ASSERTION.md)

## Named strict wildcard restriction with a closed import

The isolated candidate validates unchanged particlesJe004, particlesJf015, particlesJj010 and particlesJk015 through both facades. The frozen gap sample reaches 75 of 79 matches, and all 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/NAMED-STRICT-WILDCARD-RESTRICTION.md)

## Leading element before a named strict wildcard

The local source candidate reaches 76 of 79 gap-focused matches by resolving the unchanged particlesR016 closure, including its no-namespace global element. The 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/LEADING-ELEMENT-STRICT-WILDCARD.md)

## Nested named choice with reciprocal import

The isolated source candidate reaches 77 of 79 gap-focused matches by compiling the unchanged particlesDa001 closure and rejecting its instance. All 748 earlier outcomes are preserved. [Scope and qualification](schema-rc-readiness/NESTED-NAMED-CHOICE.md)

## Bounded nested lax element sequence

The local candidate matches both unchanged idc006.nogen originals through both facades and reaches 79 of 79 on the frozen gap-focused sample. The earlier cohort reproduces byte for byte. [Scope and qualification](schema-rc-readiness/NESTED-LAX-SEQUENCE.md)

## Earlier-sample notation expectation discrepancy

The unchanged earlier sample remains at 747 of 748. The recorded expectation for anyURI_a002_1337 disagrees with the XML public identifier constraint, as isolated in five controls through both facades. [Disposition and evidence](unused-notation/EARLIER-SAMPLE-DISPOSITION.md)

The separate post-beta.11 preflight covers assertions, type alternatives, and explicit and default open content on the signed package. It finds four matches and 31 Unsupported cases and identifies named open content over an all group as the next diagnostic target. [Broader preflight](schema-rc-readiness/BETA11-BROADER-PREFLIGHT.md)
