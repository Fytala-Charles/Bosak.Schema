# Release-candidate readiness sample

On 27 December 2026, #346, #347 and #348 merged. Main at
2281b2410edf96dd2d612500e2a3dba7f12f9e82 includes traversal
cancellation and retains three child indexes. [Draft #349](https://github.com/Fytala-Charles/Bosak.Schema/pull/349)
targets main. Its candidate at cf4fa592 adds the optional fourth
index and fifth recursive choice level within 18 elements.
The [package review](path-memory/README.md) confirmed three
reflected additions, unchanged default JSON and matching default
managed memory medians across both runs. No schema coverage changes.
The [default workload comparison](path-workloads/README.md)
at 7686edb9 passed all five local workloads on both packages and
all eight price pairs. The [matched latency study](path-latency/README.md)
measured 960 documents. Four-step medians were about 994 ms per
document with 14 typed reads on both routes. Production latency
remains unqualified.
The [typed read comparison](path-reads/README.md) verified
224 documents. Immediate repeats still took about 51 ms per integer.
Preserve ownership and cancellation checks.
Managed thread samples frequently included monitor entry during
atomization. Four separate single-session runs recorded zero monitor
contentions. Keep the existing monitor and lifetime checks.
In the [validation timing study](path-stages/README.md),
six stored-value validations accounted for about 68% of first-read
time and 96% of repeat-read time. No single site dominated.
Keep the existing lease loop. The [two-member experiment](path-lease-loop/README.md)
showed inconsistent timing changes when process order was reversed.
All 1,408 callback controls passed in temporary builds.
ADR-065 and production workload budgets remain open. Signed beta.12
remains the baseline and RC promotion stays on hold.

[#345](https://github.com/Fytala-Charles/Bosak.Schema/pull/345)
merged at ac7ad4dd7f995e8d9a3d74d663e7d2c481450809. Draft #346 now
targets main and #347 targets #346. The [cancellation fix](path-cancellation/README.md)
checks child traversal and selection in all five node operations.
All 42 injected cancellations preserved token identity and permitted
reuse. The three-step limit and public signatures are unchanged.
Signed beta.12 remains the baseline and RC promotion stays on hold.

[#344](https://github.com/Fytala-Charles/Bosak.Schema/pull/344)
merged at 06952db56f9f05ad7e65b7b2ae2bb91e96aaa29a with the qualified
18-element tree. Draft #345 at c48243ab targets main and #346 at
06630380 targets #345. The [path API review](path-qualification/README.md)
found 42 late cancellation cases in 98 probes. Temporary resolver
checks propagated all 98. Omitting the false option preserved default
JSON. Review cancellation precedence separately before adopting the
option. Production retains three child indexes. Signed beta.12 remains
the baseline and RC promotion stays on hold.

[#343](https://github.com/Fytala-Charles/Bosak.Schema/pull/343)
merged at 1544f10b3ecd977865b8218f0ef135b464e6aa49. Draft #344 at
f0167c77 includes main and passed fresh qualification. Draft #345
at cddb2bbc targets #344. The [isolated session option](node-path-opt-in/README.md)
preserved the default results for previously compiled and explicitly
disabled clients. Enabled sessions read all 318 values per route.
The option remains experimental. Main retains 16 elements and #344
allows 18. Both retain three-step node paths and 196/196 audit results.
Signed beta.12 remains the release baseline and RC promotion stays on hold.

[#342](https://github.com/Fytala-Charles/Bosak.Schema/pull/342)
merged at 717ff791e90feba8e5bac317454d7a774fcbde8f. Draft #343 at
dd7e6d78 targets main and #344 at e7fbbdd1 targets #343. The
[compatibility and integration review](node-path-compatibility/README.md)
confirmed all 196 audit results and all 13 frozen hashes on main.
A temporary four-step resolver changed behavior for existing keyed
documents. Preserve the three-step default. Main supports four levels
and 16 elements in recursive int choices. The width candidate supports
18 elements. Signed beta.12 remains the release baseline and RC promotion
stays on hold.

[#341](https://github.com/Fytala-Charles/Bosak.Schema/pull/341)
merged at 6b89f45e7fdbfdf05dbb37b46b31e1fbba08b1be. Draft #342 at
4d9fb6aa targets main and #343 at 01797e6e targets #342. The
[width candidate](recursive-choice-width/README.md) admits 18 elements
at four levels. Both sessions reproduced 69 cases and 257 reads each.
The [path contract](recursive-choice-width/NODE-PATH-REVIEW.md)
remains at three indexes. All 13 frozen hashes and the 196/196 audit
are unchanged. Keep the existing XSLT route for deeper inputs.
Signed beta.12 remains the release baseline and RC promotion stays on hold.

[#340](https://github.com/Fytala-Charles/Bosak.Schema/pull/340)
merged at 4419ab6c847737217f44959c3d1a38e58af601f9. Draft #341 at
603ebd64 targets main and #342 at 1d25924d targets #341. The
[capacity and price review](recursive-capacity-review/README.md)
found 61 inaccessible node values with five levels. Next qualify
four levels and 18 elements separately. The #342 limits remain
four levels and 16 elements. Both native routes passed two rounds
of local price regression checks. Production budgets remain open
and RC promotion stays on hold.

[#339](https://github.com/Fytala-Charles/Bosak.Schema/pull/339)
merged at 5fd3a54139a132f6ef88eab984b66f26261bc1a1. Its tree matches
the qualified 196/196 candidate. Draft #340 at 7561100b targets main
and #341 at d753554c targets #340. Both native sessions now accept the
[bounded recursive quantity choice](recursive-int-choice/README.md)
on the development branch. Three larger inputs still require the
existing XSLT path. All 13 frozen output hashes are unchanged.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

After [#338](https://github.com/Fytala-Charles/Bosak.Schema/pull/338)
merged at 5d531e2f, main covers 195/196 audit cases. The #339 draft
at 6f0ea7f0 covers 196/196. The [recursive choice review](recursive-choice-review/README.md)
uses the #339 package and identifies separate recursion, branch type
and occurrence restrictions across nine schemas. Keep the existing
XSLT route and release hold. The #340 review at 4088b7ab retains
the earlier main qualification.

The [26 December readiness review](post-audit-review/README.md)
records the integrated main result after #337 at 609ebd2f (194/196)
and the #339 candidate (196/196). Both packages reproduced the signed
baseline consumer outcomes. Native recursive choice coverage and price
workload budgets remain open. Keep RC promotion on hold.

The [17 December readiness review](POST-512-READINESS.md) confirms signed-package compatibility. RC promotion remains on hold pending coverage and workload decisions.

See the [signed beta.12 results and RC decision](BETA12-PUBLICATION.md) for the current review. The [XSLT comparison](xslt-beta12/README.md) records the first consumer workload. The [price example](price-beta12/README.md) adds typed value and resource measurements. The [typed-read profile](price-profile/README.md) narrows the performance investigation. The [stored container experiment](price-guard-experiment/README.md) records the first isolated comparison. The [issuer review](price-guard-experiment/issuer-review/README.md) rejected the candidate. The [consumer comparison](price-consumer/README.md) measures selective reads with the existing APIs. The original sample and its successive checkpoints follow. The [pair experiment](price-pair/README.md) tests a single operation for both values. The [two-field workload](price-targets/README.md) records proposed targets and an unchanged control. The [sibling comparison](price-siblings/README.md) varies document size at a fixed path. The [read-order study](price-first-read/README.md) isolates first access to each field. The [stage breakdown](price-stages/README.md) accounts for the extra fact checks. The [timing study](price-stage-time/README.md) compares stage durations with matched control runs. The [validation map](price-validation/README.md) traces each of the six shared checks. The [revocation study](price-revocation/README.md) tests ownership loss at count and transport. The [final callback study](price-final-validation/README.md) tests the last registered check. The [advisor contract review](price-advisor-contract/README.md) reproduces the window with signed Core and a custom public advisor. The [Core contract proposal](price-advisor-proposal/README.md) includes 32 regression cases and an API assessment. The [156-case extension](price-advisor-sequences/README.md) checks complete ordered sequence delivery for both spellings. The [Core decision brief](CORE-ADVISOR-ADOPTION-DECISION.md) summarizes the proposed rule, compatibility and regression requirements. The [Core patch](core-advisor-patch/README.md) packages the proposed remarks and regression tests. The [owner decision](CORE-ADVISOR-OWNER-DECISION.md) records submission and merge into Core main.

The public beta.9 prerelease points to the repository-signed NuGet package. The broader replay uses that exact Schema DLL and the nine reviewed Core assemblies. [GitHub prerelease](https://github.com/Fytala-Charles/Bosak.Schema/releases/tag/v0.56.0-beta.9) [Registry verification](../schema-056-beta9-readiness/REGISTRY-CONSUMER.json)

The sample was frozen before running the engine. A deterministic selector chose 66 groups and 79 original instances across 11 feature strata at W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30. It excludes groups from the earlier frozen cohorts and selects up to one accepted valid and one accepted invalid instance per group. It supplies explicit local dependency closures, verifies selected bytes against pinned Git blobs, and skips unavailable or external composition references. [Selector](select.py) [Selection and hashes](MANIFEST.json)

| Feature | Instances | Match | Assembly Unsupported | Compile Unsupported | Assessment Unsupported |
| --- | ---: | ---: | ---: | ---: | ---: |
| include | 8 | 0 | 6 | 2 | 0 |
| import | 6 | 0 | 6 | 0 | 0 |
| redefine | 7 | 0 | 7 | 0 | 0 |
| override | 12 | 0 | 0 | 12 | 0 |
| key | 7 | 1 | 6 | 0 | 0 |
| unique | 7 | 0 | 7 | 0 | 0 |
| keyref | 7 | 0 | 0 | 7 | 0 |
| element-default | 6 | 1 | 0 | 2 | 3 |
| element-fixed | 6 | 4 | 0 | 1 | 1 |
| attribute-default | 7 | 0 | 0 | 6 | 1 |
| attribute-fixed | 6 | 1 | 0 | 4 | 1 |
| Total | 79 | 7 | 32 | 34 | 6 |

Both facades agreed on all 79 cases. There were zero mismatches or harness errors. The new sample deliberately targets composition, identity constraints and schema-supplied values that the earlier frozen sample did not cover in these groups. Its results describe this sample. The earlier baseline remains 747 matches in 748 cases with retained catalogs. [Exact signed-package replay](REPLAY.json) [Earlier conformance comparison](../schema-056-beta9-readiness/CONFORMANCE.json)

Keep beta.9 as the baseline and defer an RC while evaluating these gaps. Thirteen identity cases fail the catalog assembler's prefixed-child path requirement. The selected fixtures include several selector and field forms, so they need their own preflight before widening support. Composition gaps include redefinition, override and import profiles.

The smallest demonstrated next implementation is schema default application on an empty xs:string validation root. Both facades compile the original valueConstraint00301m1 schema and report Unsupported on its unchanged empty instance. Removing the default permits the empty instance. Supplying the default text, different text or a space also succeeds. The fixed-empty control reaches the same Unsupported stage and is outside the proposed string-default slice. Next qualify the original default value, schema-supplied provenance, and detached export and reassessment through both facades. [Default-value probe inputs](DEFAULT-REQUEST.json) [Probe results](DEFAULT-RESULTS.json) [XSD 1.1 Structures Recommendation, section 3.3.4.3](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The notation fixture remains tracked in the upstream expectation review. [Notation expectation review](../catalog-dependency-recovery/CURRENT-GAP-REVIEW.md)

## Empty string-root default candidate

The subsequent source candidate validates the original valueConstraint00301m1 fixture. The fresh source replay changes only that case and raises the RC sample matches from seven to eight. The table above retains the signed beta.9 package baseline. [Adoption and verification](STRING-ROOT-DEFAULT-ADOPTION.md)

## Referenced child default candidate

The next source candidate validates the original elemQ022.v fixture and changes only that case in the fresh sample. The running source comparison reaches nine matches. [Adoption and verification](REFERENCED-DEFAULT-ADOPTION.md)

## Floating-point override compatibility candidate

Both facades now reject the original valueConstraint01101m2 as Invalid. It is the only change in the fresh audit, bringing the running source comparison to ten matches. The signed beta.9 package baseline remains seven matches. Next qualify application and export for valueConstraint00501m5 using its schema lexical text under the selected type's pattern. [Adoption and verification](FLOATING-OVERRIDE-CONSTRAINT-ADOPTION.md)

## Compatible floating-point child default candidate

Both facades now validate the original valueConstraint00501m5 and export its schema-supplied lexical form. The fresh source audit reaches eleven matches in 79 cases. The signed beta.9 package baseline remains seven matches. [Adoption and verification](FLOATING-OVERRIDE-DEFAULT-ADOPTION.md)

## Compatible floating-point child fixed-value candidate

The compatible empty fixed control now validates and exports the applied value through both facades. The fresh source audit stays at eleven matches in 79 cases. Next isolate fixed-attribute application on the original isDefault055 fixture, which compiles and reports Unsupported when its optional fixed attributes are omitted. [Adoption and verification](FLOATING-OVERRIDE-FIXED-ADOPTION.md)

## Optional fixed attribute omission preflight

The isDefault055 preflight isolates omitted optional fixed attributes as the next application gap. Both facades already accept matching supplied values and reject mismatches. The original, each individual omission and each single-declaration omission report Unsupported. [Controls and next implementation contract](FIXED-ATTRIBUTE-OMISSION-NEXT-CONTRACT.md)

## Optional fixed attribute candidate

Both facades now validate the original isDefault055 with its three schema-supplied fixed attributes. This is the only change in the fresh audit, which reaches twelve matches in 79 cases. The signed beta.9 baseline remains seven matches. Next isolate memberType024, whose omitted union-typed defaults are on a simple-content child. [Adoption and verification](FIXED-ATTRIBUTE-OMISSION-ADOPTION.md)

## Union attribute default preflight

The original memberType024 and all single-omission controls report Unsupported. Supplied controls validate and select union members in declaration order through both facade readers. Built-in attribute types reproduce the omission refusal on the same child shape. [Controls and next implementation contract](UNION-ATTRIBUTE-DEFAULT-NEXT-CONTRACT.md)

## Union attribute default candidate

The original memberType024 now validates through both facades and detached export includes its three defaults. The fresh source audit reaches thirteen matches in 79 cases. Next isolate the compile-time refusal for isDefault075, which declares a default on an empty mixed root with an optional sequence. [Adoption and verification](UNION-ATTRIBUTE-DEFAULT-ADOPTION.md)

## Optional mixed-root default preflight

The isDefault075 preflight isolates the compile-time refusal to the default declaration. Removing the constraint exercises the already admitted optional sequence, and the equivalent fixed control applies its value to empty content. [Controls and next implementation contract](OPTIONAL-MIXED-DEFAULT-NEXT-CONTRACT.md)

## Optional mixed-root default candidate

The original isDefault075 now validates through both facades and detached export contains its default. The fresh source audit reaches fourteen matches in 79 cases. Next isolate valueConstraint00401m9, where an unused global declaration with an xs:anySimpleType default blocks compilation of an otherwise separate root. [Adoption and verification](OPTIONAL-MIXED-DEFAULT-ADOPTION.md)

## Direct xs:anySimpleType declaration preflight

The valueConstraint00401m9 controls show that removing the default alone still leaves a compile-time refusal. Removing the unused declaration or using xs:string permits assessment of the original root. [Controls and next implementation contract](ANY-SIMPLE-TYPE-DEFAULT-NEXT-CONTRACT.md)

## Direct xs:anySimpleType declaration candidate

The original valueConstraint00401m9 now compiles and validates through both facades. Direct assessment using the xs:anySimpleType declaration remains Unsupported pending typed-value mapping. The fresh source audit reaches fifteen matches in 79 cases. Next isolate identity-containing value constraints using the paired positive and negative id010 inputs. [Adoption and verification](ANY-SIMPLE-TYPE-DEFAULT-ADOPTION.md)

## ID default and referenced occurrence preflight

The paired id010 fixtures expose separate compile guards for identity-containing constraints and the unbounded element reference. Bounded controls confirm existing supplied-ID lexical validation and uniqueness. [Controls and next implementation contract](ID-DEFAULT-NEXT-CONTRACT.md)

## Unbounded optional-ID reference candidate

The id010 controls now compile and validate the unbounded reference with the default removed. Both original fixtures still stop at the ID-default guard. The fresh source audit stays at fifteen matches in 79 cases. Next qualify omitted ID attribute defaults and their participation in validation-root uniqueness. [Adoption and verification](ID-UNBOUNDED-REFERENCE-ADOPTION.md)

## Optional ID attribute default candidate

The original id010 pair now matches the expected valid and invalid outcomes through both facades. The fresh source audit reaches seventeen matches in 79 cases. Next isolate s3_3_4ii23, which combines a default ID on a named complex root with a supplied IDREF child. [Adoption and verification](ID-ATTRIBUTE-DEFAULT-ADOPTION.md)

## Named-root ID default preflight

The s3_3_4ii23 replay confirms that supplied root IDs already resolve matching child references. A declared ID default is refused at compilation, and a string default reaches the root omission guard. [Controls and next implementation contract](ROOT-ID-DEFAULT-NEXT-CONTRACT.md)

## Named-root ID default candidate

The original s3_3_4ii23 now reports Invalid through both facades and the control whose reference matches the default validates. The fresh source audit reaches eighteen matches in 79 cases. Next isolate s3_3_4v27, which places both an ID and an IDREF default on the same empty root. [Adoption and verification](ROOT-ID-DEFAULT-ADOPTION.md)

## Paired root ID and IDREF defaults preflight

The s3_3_4v27 replay confirms that either identity default independently triggers the compile guard. Without defaults, the existing attribute binding checks accept matching supplied values and reject unbound references. [Controls and next implementation contract](ROOT-ID-IDREF-DEFAULT-NEXT-CONTRACT.md)

## Paired root ID and IDREF defaults candidate

The original s3_3_4v27 now validates through both facades and detached export contains both default attributes. The fresh source audit reaches nineteen matches in 79 cases. Next isolate idZ012, which uses a list-valued xs:IDREFS default on an empty root. [Adoption and verification](ROOT-ID-IDREF-DEFAULT-ADOPTION.md)

## List-valued root IDREFS default preflight

The idZ012 controls confirm existing xs:IDREFS list parsing and item-by-item reference checks. The default declaration reaches the identity constraint compile guard, while the string control isolates the root omission guard. [Controls and next implementation contract](IDREFS-DEFAULT-NEXT-CONTRACT.md)

## List-valued root IDREFS default candidate

The original idZ012 now reports Invalid through both facades and the matching-ID control validates with the retained list default. The fresh source audit reaches twenty matches in 79 cases. Next isolate s3_3_4ii25, whose nested element has multiple ID defaults and IDREF children. [Adoption and verification](IDREFS-DEFAULT-ADOPTION.md)

## Multiple nested ID defaults preflight

The s3_3_4ii25 replay isolates the compile and nested omission guards. Without defaults, both facades bind matching child references to the original owner through supplied IDs and reject unmatched references. [Controls and next implementation contract](NESTED-MULTIPLE-ID-DEFAULT-NEXT-CONTRACT.md)

## Multiple nested ID defaults candidate

The original s3_3_4ii25 now reports Invalid through both facades and the control whose references match the defaults validates. The fresh source audit reaches twenty-one matches in 79 cases. Next isolate ctZ013b, where a global element has a fixed value and refers to a named mixed-content type. [Adoption and verification](NESTED-MULTIPLE-ID-DEFAULT-ADOPTION.md)

## Named mixed fixed-value preflight

The ctZ013b controls confirm the named mixed type and optional xs:byte child already assess when the fixed declaration is removed. The fixed declaration reaches the complex value-constraint guard before assessment. [Controls and next implementation contract](NAMED-MIXED-FIXED-NEXT-CONTRACT.md)

## Named mixed supplied fixed-value candidate

The original ctZ013b now validates through both facades using its original named mixed type. The fresh source audit reaches twenty-two matches in 79 cases. Next qualify fixed-value application when this same named mixed root has empty or markup-only content. [Adoption and verification](NAMED-MIXED-FIXED-ADOPTION.md)

## Named mixed empty fixed-value candidate

Empty and markup-only instances of the admitted named mixed root now validate and export the fixed content through both facades. The fresh source audit stays at twenty-two matches in 79 cases. Next isolate attP011 and attP018, which declare fixed attributes without explicit types under nested choice content. [Adoption and verification](NAMED-MIXED-FIXED-APPLICATION-ADOPTION.md)

## Implicit attribute type and nested choice preflight

The attP011 and attP018 controls expose two independent compile blockers. An omitted attribute type yields the malformed QName diagnostic. An explicit type exposes the choice restriction on named complex branches. Equivalent sequence controls already enforce supplied fixed values. [Controls and next implementation contract](IMPLICIT-ATTRIBUTE-TYPE-NEXT-CONTRACT.md)

## Single named complex choice branch candidate

The attP011 and attP018 controls with an explicit xs:string attribute now assess through the required choice branch. The originals still report Unsupported at the implicit attribute type. The fresh source audit stays at twenty-two matches in 79 cases. Next qualify canonical xs:anySimpleType on the original attributes and the bounded comparison of their fixed values. [Adoption and verification](SINGLE-COMPLEX-CHOICE-ADOPTION.md)

## Implicit fixed attribute candidate

The original attP011 and attP018 now match their expected valid and invalid outcomes through both facades. The fresh source audit reaches twenty-four matches in 79 cases. Next qualify omitted optional fixed attributes on this admitted child route, with canonical xs:anySimpleType and detached export. [Adoption and verification](IMPLICIT-FIXED-ATTRIBUTE-ADOPTION.md)

## Optional implicit fixed attribute candidate

Both facades now apply an omitted optional fixed attribute on the admitted child route and export it on its original qualified name. The fresh source audit stays at twenty-four matches in 79 cases. Next isolate attLb005, which combines omitted attribute types with group uses, global references and a named choice child. [Adoption and verification](IMPLICIT-FIXED-ATTRIBUTE-APPLICATION-ADOPTION.md)

## Grouped attributes and named choice preflight

The attLb005 controls isolate omitted type resolution from the named choice branch. The explicit sequence controls already enforce the group fixed value and the root and child global references. [Controls and next implementation contract](ATTRIBUTE-GROUP-CHOICE-NEXT-CONTRACT.md)

## Grouped attributes and named choice candidate

The explicitly typed attLb005 choice controls now assess through both facades. The original remains at the omitted-type guard and the fresh source audit stays at twenty-four matches in 79 cases. Next qualify implicit xs:anySimpleType on its direct and grouped attributes. [Adoption and verification](ATTRIBUTE-GROUP-CHOICE-ADOPTION.md)

## Grouped implicit attribute candidate

The original attLb005 now reports Invalid through both facades for its unequal supplied grouped fixed value. The fresh source audit reaches twenty-five matches in 79 cases. Next qualify omission of the optional grouped fixed attribute and detached export on its original owner. [Adoption and verification](GROUPED-IMPLICIT-ATTRIBUTE-ADOPTION.md)

## Grouped optional fixed attribute candidate

Both facades now apply omitted grouped fixed values on the original child and export the qualified attribute. The fresh source audit stays at twenty-five matches in 79 cases. Next isolate addD001, which combines an unbounded nested item sequence and omitted country fixed attributes. [Adoption and verification](GROUPED-FIXED-ATTRIBUTE-APPLICATION-ADOPTION.md)

## Nested purchase-order item sequence preflight

The addD001 controls distinguish extended particle admission, the aggregate representation ceiling, and optional fixed country omission. The original supplies both country values. [Controls and next implementation contract](PURCHASE-ORDER-ITEMS-NEXT-CONTRACT.md)

## Bounded purchase-order item candidate

Both facades now validate the two-address purchase order with a finite two-item declaration and supplied country values. The fresh source audit stays at twenty-five matches in 79 cases. Next qualify the original unbounded item declaration under an explicit assessed capacity. [Adoption and verification](PURCHASE-ORDER-BOUNDED-ITEMS-ADOPTION.md)

## Unbounded purchase-order item candidate

Both facades now validate the original addD001 and retain the unbounded declaration under a two-item assessment capacity. The fresh source audit reaches twenty-six matches in 79 cases. Next qualify omitted optional fixed country values on the original address owners. [Adoption and verification](PURCHASE-ORDER-UNBOUNDED-ITEMS-ADOPTION.md)

## Purchase-order country fixed-value candidate

Both facades now apply omitted optional fixed country attributes on their original address owners. The fresh source audit stays at twenty-six matches in 79 cases. Next isolate open040, whose suffix default open content must remain scoped to the schema document that declares it. [Adoption and verification](PURCHASE-ORDER-COUNTRY-FIXED-ADOPTION.md)

## Document-scoped suffix default open content preflight

The open040 controls show that the include and closed named types already assess. Default open content is refused during compilation, and an equivalent explicit suffix exposes a separate named-type shape restriction. [Controls and next implementation contract](DOCUMENT-SCOPED-OPEN-CONTENT-NEXT-CONTRACT.md)

### Explicit lax suffix on a named empty-sequence type

The bounded implementation shares wildcard assessment with existing open content. Four regression cases exercise both public facades with a closed included sibling, a matching wildcard child, absence of wildcard content and namespace mismatch. The original open040 cases still require source-document defaults. [Contract and specification pin](DOCUMENT-SCOPED-OPEN-CONTENT-NEXT-CONTRACT.md)

### Document-scoped default lax suffix

Closed same-namespace catalogs now bind a bounded default suffix before combining source documents. Both facades accept the unchanged open040 positive instance and reject the unchanged negative instance. Seventeen original and diagnostic inputs plus two root suffix-order controls pass through both facades. [Scope and specification pin](DOCUMENT-SCOPED-OPEN-CONTENT-NEXT-CONTRACT.md)

### Frozen source replay after document-scoped suffix support

The 79-case replay of dd7ba60e has 28 matches, up from 26 in the preceding source replay. Both facades agree across 158 observations, with zero expectation mismatches and zero harness errors. The two unchanged open040 cases account for both gains. Of the 51 remaining refusals, 34 occur during assembly and 17 during compilation. The two open043 refusals moved from compilation to assembly because the source-default ordering guard encounters xs:override. Every other case retains its previous observations. [Replay, source and binary hashes](DOCUMENT-SCOPED-OPEN-CONTENT-RC-REPLAY.json)

The next focused preflight is open043. Compare its original catalog with controls that isolate override replacement and the source of the default applied to the replacement type.

### Override and default open-content preflight

The original open043 pair remains unsupported. In 13 diagnostic controls, materializing the replacement in the target makes the original empty beta shape assess and exposes which schema default applies. A different target wildcard namespace distinguishes the two possible default sources. [Controls and next implementation contract](OVERRIDE-OPEN-CONTENT-NEXT-CONTRACT.md)

### Direct named complex-type override

The bounded same-namespace override now matches both original open043 outcomes. The frozen candidate replay has 30 matches in 79 cases, with 42 assembly refusals and seven compile refusals. The next preflight is over012, which replaces a complex type with a three-integer sequence used by an unbounded particle. Materialize the replacement in the target to distinguish sequence compilation and occurrence limits from override assembly. [Replay and binary hashes](OVERRIDE-OPEN-CONTENT-RC-REPLAY.json)

### Repeated typed replacement preflight

The over012 replacement type validates with a finite occurrence limit. Both APIs reject the original invalid integer text and accept the original valid content. The unbounded form remains compile Unsupported even when the replacement is materialized in the target. [Controls and next implementation contract](OVERRIDE-TYPED-SEQUENCE-NEXT-CONTRACT.md)

### Repeated typed replacement through direct override

The original over012 pair now matches through both facades. The frozen source replay reaches 32 matches in 79 cases, with 40 assembly refusals and seven compile refusals. The next preflight is over028, which replaces an integer simple type with a bounded integer restriction. [Replay and binary hashes](OVERRIDE-TYPED-SEQUENCE-RC-REPLAY.json)

### Integer simple-type override preflight

The over028 originals reach the complex-type-only override guard. The materialized replacement accepts 16 and rejects 18 through both public facades. A prefix-shadowing control confirms that the replacement's QName binding must survive the copy. [Controls and next implementation contract](OVERRIDE-INTEGER-FACET-NEXT-CONTRACT.md)

### Integer-bound simple-type replacement through direct override

The unchanged over028 pair now matches through both facades. The frozen source replay reaches 34 matches in 79 cases, with 38 assembly refusals and seven compile refusals. Next isolate over004 by materializing its replacement global element and testing the repeated date reference separately. [Replay and binary hashes](OVERRIDE-INTEGER-FACET-RC-REPLAY.json)

### Global date element override preflight

The original over004 pair stops at the named-type override guard. The materialized replacement uses the existing unbounded global reference to validate the timezone-free date and reject the zoned date, including on a later occurrence. [Controls and next implementation contract](OVERRIDE-GLOBAL-DATE-NEXT-CONTRACT.md)

### Global date element replacement through direct override

The unchanged over004 pair now matches through both facades. The frozen source replay reaches 36 matches in 79 cases, with 36 assembly refusals and seven compile refusals. Next isolate over006 by materializing its replacement global element and testing the recursive reference and required decimal attribute separately. [Replay and binary hashes](OVERRIDE-GLOBAL-DATE-RC-REPLAY.json)

### Recursive global section override preflight

The over006 original pair stops at assembly. The materialized replacement reaches the recursive global reference guard even with a finite occurrence limit. A one-level local control matches the original pair and enforces the required decimal attribute on both root and child. [Controls and next implementation contract](OVERRIDE-RECURSIVE-SECTION-NEXT-CONTRACT.md)

### Recursive global section through direct override

The unchanged over006 pair now matches through both facades. The frozen source replay reaches 38 matches in 79 cases, with 34 assembly refusals and seven compile refusals. Next isolate over015 by materializing its replacement declarations and testing the NOTATION and content-model requirements independently. [Replay and binary hashes](OVERRIDE-RECURSIVE-SECTION-RC-REPLAY.json)

### NOTATION and choice override preflight

The over015 materialized controls separate working NOTATION values from two choice compile guards. A finite sequence with the expanded enumeration matches the original pair. Even a single-occurrence choice still refuses the named complex branch. [Controls and next implementation contract](OVERRIDE-NOTATION-CHOICE-NEXT-CONTRACT.md)

### Finite choice of repeated records or a NOTATION scalar

The materialized over015 choice now assesses through both facades with the record branch capped at two occurrences. Both select the same branch and enforce the record attribute values at their original positions. The frozen sample remains at 38 matches in 79 cases. Next qualify the unbounded branch with an explicit assessment budget before applying all four replacements. [Finite choice verification](OVERRIDE-NOTATION-CHOICE-NEXT-CONTRACT.md)

### Unbounded record branch under the NOTATION choice budget

The materialized over015 choice now assesses with its original unbounded branch. The current budget accepts up to five records and refuses a sixth as Unsupported. The frozen sample remains at 38 matches in 79 cases. Next qualify the direct replacement of the two notations, the named NOTATION restriction and the root declaration in one override. [Verification](OVERRIDE-NOTATION-CHOICE-NEXT-CONTRACT.md)

### Direct multi-declaration NOTATION override

The unchanged over015 pair now matches through both facades. The frozen source replay reaches 40 matches in 79 cases, with 32 assembly refusals and seven compile refusals. Next isolate open042, where the composition refusal precedes a self-base restriction and default open-content mapping. [Replay and binary hashes](OVERRIDE-NOTATION-CHOICE-RC-REPLAY.json)

### Redefinition and restricted open-content preflight

The open042 controls separate the nonempty redefine guard, the original interleave type and the default on a complex-content restriction. The original instances alone cannot distinguish the base's broader wildcard under beta. An unrelated foreign namespace provides that check. [Controls and next implementation contract](REDEFINE-OPEN-CONTENT-NEXT-CONTRACT.md)

### Named lax interleave on the original empty-sequence base

The open042 base compiles through the include control with its original empty sequence. It retains the broader wildcard needed to test restriction later. The frozen sample remains at 40 matches in 79 cases. Next qualify a separately named restriction of the base and verify that the source default narrows its wildcard. [Scope and verification](REDEFINE-OPEN-CONTENT-NEXT-CONTRACT.md)

### Empty restriction under a source-document suffix default

The materialized open042 restriction now accepts the original valid instance and rejects the original invalid instance. Its wildcard narrows the named interleave base, which retains its original identity. The frozen sample remains at 40 matches in 79 cases. Next bind the actual redefine's self-base to the original included type and replay the unchanged schema pair. [Scope and verification](REDEFINE-OPEN-CONTENT-NEXT-CONTRACT.md)

### Empty open-content restriction through direct redefine

Both unchanged open042 fixtures now match through both facades. The frozen source replay reaches 42 matches in 79 cases, with 30 assembly refusals and seven compile refusals. Next isolate attgC037, which combines a self-reference to the original attribute group with a second group declared in the redefining schema. [Replay and binary hashes](REDEFINE-OPEN-CONTENT-RC-REPLAY.json)

### Attribute-group redefinition preflight

The attgC037 controls confirm that the original and added attribute groups work together once the self-reference binds to the original uses. Binding it to the redefined group instead reaches the circular-group guard. [Controls and next implementation contract](REDEFINE-ATTRIBUTE-GROUP-NEXT-CONTRACT.md)

### Direct attribute-group redefine with an added group

The unchanged attgC037 fixture now matches through both facades. The frozen source replay reaches 43 matches in 79 cases, with 29 assembly refusals and seven compile refusals. Next isolate stZ032, where a single simple-type redefine narrows an integer enumeration. [Replay and binary hashes](REDEFINE-ATTRIBUTE-GROUP-RC-REPLAY.json)

### Integer enumeration redefine preflight

The stZ032 controls confirm that the original relative namespace works and that the materialized integer restriction narrows its actual base enumeration. The original nonempty redefine still stops during assembly. [Controls and next implementation contract](REDEFINE-INTEGER-ENUMERATION-NEXT-CONTRACT.md)

### Direct redefinition of an integer enumeration

The unchanged stZ032 fixture now matches through both facades. The frozen source replay reaches 44 matches in 79 cases, with 28 assembly refusals and seven compile refusals. Next isolate stZ034's two-level redefinition and verify that both restrictions retain their original ordering and inherited facets. [Replay and binary hashes](REDEFINE-INTEGER-ENUMERATION-RC-REPLAY.json)

### Chained integer enumeration redefine preflight

The stZ034 controls confirm that the middle restriction is essential. Both roots use the final enumeration when the chain is materialized, and schema compilation rejects widening at either level. [Controls and next implementation contract](REDEFINE-INTEGER-CHAIN-NEXT-CONTRACT.md)

### Two-level integer enumeration redefine

The unchanged stZ034 fixture now matches through both facades. The frozen source replay reaches 45 matches in 79 cases, with 27 assembly refusals and seven compile refusals. Next isolate attZ001 by testing prohibited attribute use and the unbounded choice over a global reference independently. [Replay and binary hashes](REDEFINE-INTEGER-CHAIN-RC-REPLAY.json)

### Prohibited attribute and unbounded choice preflight

The original attZ001 stops at redefine assembly. The controls independently isolate the explicit attribute prohibition and the unbounded choice over a complex global element reference. Both facades agree across all 48 observations. [Controls and next implementation contract](REDEFINE-PROHIBITED-ATTRIBUTE-NEXT-CONTRACT.md)

### Explicit prohibition in a named empty restriction

Both facades qualify the isolated attribute prohibition at the root and through a finite sequence. Next qualify a repeated choice over the complex global element reference, then wire both shapes into the original redefine. [Adoption and verification](REDEFINE-PROHIBITED-ATTRIBUTE-NEXT-CONTRACT.md)

### Unbounded singleton choice over the named empty restriction

Both facades assess an inline root choice over a single global reference to the qualified named empty restriction. The occurrence remains unbounded in the schema and assessment is bounded. Next qualify original complex-type base binding in redefine and replay attZ001. [Adoption and verification](REDEFINE-REPEATED-REFERENCE-NEXT-CONTRACT.md)

## Direct redefine of the prohibited attribute in attZ001

Both catalog facades compile the unchanged schema and reject the unchanged invalid instance. The frozen sample has 46 matches, 26 assembly refusals and seven compile refusals across 79 cases. [Adoption](REDEFINE-PROHIBITED-ATTRIBUTE-ADOPTION.md) [Replay](REDEFINE-PROHIBITED-ATTRIBUTE-RC-REPLAY.json)

## Identity-constraint pair preflight

The original idH021 and idK010 cases assemble. The preflight isolates the root constraint pair and unbounded sequence as independent compilation gaps. [Controls and results](IDENTITY-PAIR-PREFLIGHT.md)

### Single-field identity constraints over two unbounded references

Both unchanged idH021 and idK010 instances now assess Valid through both facades. The frozen replay reaches 48 matches in 79 cases, with 26 assembly refusals and five compile refusals. [Adoption and controls](IDENTITY-PAIR-SEQUENCE-ADOPTION.md) [Exact replay](IDENTITY-PAIR-RC-REPLAY.json)

## Two-field identity constraint preflight

The idH019 preflight separates the original constraint pair from the two unbounded particle ceilings. [Controls and results](IDENTITY-TUPLE-PREFLIGHT.md)

### Two-field key and forward keyref over one repeated table

The original idH019 instance now assesses Valid through both facades. The frozen replay reaches 49 matches in 79 cases, with 26 assembly refusals and four compile refusals. [Adoption and replay](IDENTITY-TUPLE-ADOPTION.md)

## Scalar self-key and named table preflight

Both idL053 and idL055 assemble. The preflight isolates the constraint pair and three occurrence guards. [Controls and results](SCALAR-SELF-KEY-PREFLIGHT.md)

## Scalar self-key and named table candidate

Both original cases now match against the exact local beta.10 package. The gap-focused sample reaches 51 matches in 79 cases. [Package checkpoint](BETA10-LOCAL-QUALIFICATION.md)

## Beta.10 hosted review and local identity path preflight

The local beta.10 source checkpoint is pushed. Hosted preparation requires source acceptance and updated controller pins. The paired preflight isolates the prefixed-child guard and both occurrence limits in idG008 and idF005. [Hosted review](BETA10-HOSTED-REVIEW.md) [Paired preflight](LOCAL-IDENTITY-PATH-PREFLIGHT.md)

## Local single-field key and unique candidate

The original idG008 and idF005 cases now match both facades. The gap-focused source replay reaches 53 matches in 79 cases. [Scope and replay](LOCAL-IDENTITY-PATH-ADOPTION.md)

## Local self-field preflight

The string occurrence route already works without its key. The anyType route additionally refuses the original occurrence and nested type overrides. [Paired preflight](LOCAL-SELF-FIELD-PREFLIGHT.md)

## Local string self-key candidate

The original idL026 fixture now matches both facades. The gap-focused source replay reaches 54 matches in 79 cases. [Scope and replay](LOCAL-STRING-SELF-KEY-ADOPTION.md)

## Typed anyType self-unique candidate

The original idF012 case now matches through both facades. The gap-focused source replay reaches 55 matches in 79 cases. [Scope and replay](TYPED-SELF-UNIQUE-ADOPTION.md)

## Second local beta.10 package checkpoint

The exact local package reproduces the 55 gap-focused source matches and the 747 earlier matches. Both facades agree. [Qualification](BETA10-LOCAL2-QUALIFICATION.md)

## Local attribute key over a repeated nillable owner

Both facades now reject the unchanged idG009 instance for its missing key attribute. The gap-focused source replay reaches 56 matches in 79 cases. [Scope and replay](LOCAL-ATTRIBUTE-KEY-ADOPTION.md)

## Qualified named-table unique candidate

The isolated source candidate validates the original idL004 instance through both native facades. The gap sample reaches 57 matches, 20 assembly refusals and two compile refusals. [Scope and qualification](QUALIFIED-TABLE-UNIQUE.md)

## Standalone local table tuple uniqueness candidate

The original idF021 now validates through both native facades in the isolated candidate. The gap sample reaches 58 of 79 matches. [Scope and qualification](LOCAL-TABLE-TUPLE-UNIQUE.md)

## Foreign selector on a bounded qualified table

The isolated idF023 candidate validates the original fixture through both facades and raises the gap sample to 59 of 79 matches. [Scope and qualification](FOREIGN-TABLE-UNIQUE.md)

## Schema-default namespace integer key

The isolated id051 candidate matches both unchanged original instances. The gap sample reaches 61 of 79 matches. [Scope and qualification](SCHEMA-DEFAULT-INTEGER-KEY.md)

## Repeated scalar choice union self-key candidate

The combined id051 and idL091 source candidate reaches 62 of 79 gap-focused matches. Relative to the id051 review head, only idL091 changes. All 748 earlier outcomes are preserved. [Scope and qualification](SCALAR-CHOICE-UNION-KEY.md)

## Integer simple-content uniqueness candidate

The isolated unique001 candidate matches both unchanged originals and raises the gap sample to 64 of 79 matches. [Scope and qualification](COMPLEX-INTEGER-FIELD-UNIQUE.md)

## Strict repeated catalog choice candidate

The isolated candidate validates the original schC3 and schC4 catalogs and instances through both facades. The gap sample reaches 66 of 79 matches. [Scope and qualification](STRICT-REPEATED-CATALOG-CHOICE.md)

## String minLength redefine with strict scalar choice

The isolated schP2 candidate matches the unchanged original and raises the gap sample to 67 of 79 matches. [Scope and qualification](STRING-MINLENGTH-REDEFINE.md)

## Chameleon anyType sequence restriction

The isolated particlesIc007 candidate validates the unchanged original and raises the gap sample to 68 of 79 matches. [Scope and qualification](CHAMELEON-ANYTYPE-RESTRICTION.md)

## Chameleon model group with bounded recursive attribute use

The isolated xsd024 candidate validates the unchanged original and raises the gap sample to 69 of 79 matches. [Scope and qualification](CHAMELEON-RECURSIVE-GROUP.md)

## Chameleon recursive child-path assertion

The isolated assert020 candidate matches both unchanged originals and raises the gap sample to 71 of 79 matches. [Scope and qualification](CHAMELEON-RECURSIVE-ASSERTION.md)

## Named strict wildcard restriction with a closed import

The isolated candidate validates unchanged particlesJe004, particlesJf015, particlesJj010 and particlesJk015 through both facades. The frozen gap sample reaches 75 of 79 matches, and all 748 earlier outcomes are preserved. [Scope and qualification](NAMED-STRICT-WILDCARD-RESTRICTION.md)

## Leading element before a named strict wildcard

The isolated particlesR016 candidate validates the unchanged original through both facades and reaches 76 of 79 on the frozen gap-focused sample. All 748 earlier outcomes are preserved. [Scope and qualification](LEADING-ELEMENT-STRICT-WILDCARD.md)

## Nested named choice with reciprocal import

The isolated particlesDa001 candidate rejects the unchanged original as Invalid through both facades and raises the frozen gap-focused sample to 77 of 79. All 748 earlier outcomes are preserved. [Scope and qualification](NESTED-NAMED-CHOICE.md)

## Bounded nested lax element sequence

The local candidate matches both unchanged idc006.nogen originals. The frozen gap-focused sample reaches 79 of 79, with all earlier outcomes preserved. [Scope and qualification](NESTED-LAX-SEQUENCE.md)

## Earlier-sample notation expectation discrepancy

The unchanged earlier sample remains at 747 of 748. The remaining observation is the upstream expectation for anyURI_a002_1337, whose unused notation has a public identifier outside the XML repertoire. [Disposition and evidence](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md)

## Local beta.11 package qualification

The exact unsigned local package from accepted main reproduces 79 of 79 gap-focused matches and 747 of 748 earlier matches with both facades. All 30,879 package-only consumer tests pass. [Package qualification](BETA11-LOCAL-QUALIFICATION.md)

## Hosted beta.11 preparation

Hosted run 48518129623 succeeded with publication disabled. The sealed package reproduces 79 of 79 gap-focused matches and 747 of 748 earlier matches through both facades. [Hosted qualification and seal](BETA11-HOSTED-PREPARATION.md)

## Published beta.11

NuGet serves the signed 0.56.0-beta.11 package with the exact contents sealed in preparation. The fresh package-only run passed all 30,879 consumer tests. [Publication evidence](BETA11-HOSTED-PREPARATION.md#registry-publication)

## Signed beta.11 broader preflight

A separate 35-case replay measures assertions, type alternatives, and explicit and default open content against signed beta.11. [Selection, results, and next preflight](BETA11-BROADER-PREFLIGHT.md)
