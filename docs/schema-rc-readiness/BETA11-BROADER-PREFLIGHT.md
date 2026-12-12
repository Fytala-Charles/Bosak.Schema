# Signed beta.11 broader conformance preflight

The signed Bosak.Schema 0.56.0-beta.11 DLL was used for both facade replays. The two release samples retain their published results. The eleven retained orders and SKU consumer controls passed against the signed package.

A separate sample selects 24 groups and 35 original instances from W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30. The sample uses the prior catalog selector's eligibility and verified Git blob rules. It excludes groups from the earlier and gap-focused frozen samples, selects at most six distinct groups per stratum, and uses the salt post-beta11-v1. The strata are selected in the order shown. [Selection and hashes](BETA11-BROADER-SAMPLE-MANIFEST.json) [Replay](BETA11-BROADER-SAMPLE-REPLAY.json)

| Stratum | Cases | Matches | Assembly Unsupported | Compile Unsupported |
| --- | ---: | ---: | ---: | ---: |
| Assertions | 8 | 0 | 2 | 6 |
| Type alternatives | 8 | 0 | 0 | 8 |
| Explicit open content | 8 | 2 | 0 | 6 |
| Default open content | 11 | 2 | 7 | 2 |
| Total | 35 | 4 | 9 | 22 |

Both facades agree on all 35 results. Every nonmatch is Unsupported. The diagnostic records the first refusal and can hide further requirements.

## Next preflight

Start with named open content over an all group. The original s3_4_1v08 uses a named lax suffix base with two required integer elements and extends it with interleaved lax content and a third required integer. The original s3_4_1ii05 uses a named lax interleave base with the same two-element all shape, then restricts it to closed content. Both stop at the named open-content shape guard. The third occurrence of that diagnostic, open024, uses a sequence and a skip-to-lax restriction.

Qualify the named base alone through both facades, with a reordered all group, a wildcard child, and a missing required member. Then isolate extension and restriction separately before deciding which original case to implement first.

## Named open content over an all group

Both facades agreed on 28 signed beta.11 controls. The base-only schemas retain the two required integer members of the original shared shape. The main matrix uses a wildcard restricted to a foreign namespace so named and wildcard particles are distinct. Additional controls separate the admitted empty and inline routes.

| Control family | Observed result |
| --- | --- |
| Closed named all group | Accepts reordered members. Rejects extra, missing or duplicate particles and invalid integer text. |
| Named all group with lax suffix or interleave | Stops at compilation for all twelve controls. |
| Inline all group with lax suffix or interleave | Stops at the inline atomic sequence guard. |
| Named lax suffix with explicit empty sequence | Compiles and accepts the foreign child. |
| Named lax interleave with mode omitted and no explicit particle | Compiles and accepts the foreign child. |
| Named lax interleave with mode omitted and a nonempty all group | Stops at the named empty-content guard. |

The controls isolate the missing combination of named open content and an admitted nonempty all group. The shared diagnostic also appears on some sequence cases, so the first refusal alone does not establish a common implementation shape. Start the engine experiment with the named lax suffix and the existing all-group validator. Verify required members and typed values, then check foreign children at the end and refuse them before the all group is complete. Interleave, extension, and restriction then need separate controls. [Executed results](BETA11-NAMED-OPEN-ALL-CONTROLS.json)

## Bound for the lax suffix experiment

The experiment uses sections 3.4.4.2, 3.8.4.1.3, and 3.10.4 of the immutable 5 April 2012 XSD 1.1 Structures Recommendation. It qualifies a named element-only type with one required all group of required singleton direct scalar members and a lax suffix whose name set is disjoint from those members. Required members must be complete before the suffix starts. The suffix uses the existing bounded global-declaration lookup and undeclared leaf handling. Interleave, derivation, nested all owners and overlapping wildcard names require separate qualification. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Local candidate results

Both facades agree on the six authored suffix controls. Reordered required members and trailing foreign elements are valid. A foreign element between members, a missing member, a duplicate member, and invalid integer text are invalid. Permanent tests also cover invalid declared wildcard values, unexpected namespaces, and XML round trips.

All 33,301 Release source tests passed, including 2,412 internal tests and 30,889 public consumer tests. The public suite includes ten new cases that each exercise both facades.

The candidate reproduces the earlier and gap-focused replays byte for byte at 747 of 748 and 79 of 79. The broader sample stays at 4 of 35 with 31 Unsupported. The diagnostic for s3_4_1v08 now identifies its overlapping `##any` wildcard. That base overlaps the group's named particles, and the original also requires interleaved extension.

The next experiment can isolate `##any` on the base type. Compare repeated member names before and after the group completes, and verify local type assessment inside the group and lax lookup in the suffix before adding derivation.

## Overlapping suffix wildcard adoption

The immutable 5 April 2012 XSD 1.1 Structures Recommendation governs this change through sections 3.4.4.3 (suffix boundary), 3.4.4.4 (attribution), and 3.10.4.1 (wildcard matching). An unused singleton member still takes its local declaration. After the required group is complete, subsequent children are attributed to the suffix even if their names match exhausted particles. A duplicate before completion cannot start a valid suffix. The existing required direct singleton and bounded lax-assessment constraints apply. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-complex-content)

The base-only diagnostic preserves the original type `c` from s3_4_1v08, including its omitted wildcard namespace, and binds it directly to the root. Both facades agree on all six authored instances. The ordered pair, reordered pair followed by a repeated name, and a complete pair followed by a foreign child are valid. An early repeat, an early foreign child, and malformed content on the local integer member are invalid. The permanent controls also place a global boolean declaration and a local integer declaration at the same expanded name. A valid local integer followed by a valid global boolean passes, and a trailing integer that fails global boolean validation is invalid.

The frozen earlier and gap-focused replays are byte-identical to signed beta.11. The broader sample remains at 4 matches and 31 Unsupported. Only the diagnostic of the original s3_4_1v08 changed. It now reaches “Expected an element-only sequence and root attributes.” Next, isolate the derived interleave behavior with the original extension's added required member.

All 33,309 Release source tests passed: 2,412 internal and 30,897 public consumer tests, including eight new overlap cases exercised through both facades.

## Interleaved extension isolation

Both facades agreed on 31 observations against the local overlapping-suffix candidate. Each authored variant had five instances covering ordered and reordered members, a foreign child between members, a missing third member, and an invalid integer value on the third member. All schemas assembled.

| Schema variant | Compilation and assessment |
| --- | --- |
| Original fixture with the nested owner | Unsupported at the element-only sequence guard. |
| Original base and extension with the derived type bound directly to the root | Unsupported at the same element-only sequence guard. |
| Closed base with explicit interleaved extension | Unsupported at the sequence, attributes and assertions guard. |
| Suffix base with extension inheriting its open content | Unsupported at the element-only sequence guard. |
| Closed base and closed extension | Unsupported at the sequence, attributes and assertions guard. |
| Flat named interleave over the combined three-member all group | Unsupported at the named empty-content guard. |
| Flat closed named type with the same three-member all group | Compiles. Both orderings pass. A foreign child, a missing member and an invalid integer value each fail. |

The direct-root result isolates the derived type from its original nested owner. The flat and closed controls show two gaps independently: named interleave over a nonempty all group and extension of an all group. Implement the flat named interleave first. Its controls should show that a foreign child can occur between required members, a missing member remains invalid, and an unused locally declared member still takes precedence over the lax wildcard. Then qualify closed all extension and preserve the original base and derived type identities before combining the routes.

The diagnostic used candidate DLL SHA-256 `95031d9262a06ddd419d27bd3b883f6b4819d4cf53344426f2e6b3880a573bbd`. The request SHA-256 is `f76599d0ea88a7b44ffcc12bf8d33754d9ca47c3232719a82a4704ec455ebe50` and the replay SHA-256 is `139f838711819d11c5fc50fad9299749cab313b92a5972492327177395494e9c`. This step only adds diagnostic evidence.

## Flat named interleave adoption

The immutable 5 April 2012 XSD 1.1 Structures Recommendation governs this change through sections 3.4.4.3 (interleave path), 3.4.4.4 (attribution), 3.8.4.1.3 (all groups), and 3.10.4.1 (wildcard matching). An unused matching singleton always takes its local declaration. Otherwise the child must match the lax wildcard. All required members must still occur. Admission uses the existing direct required scalar singleton bounds and lax assessment limits, with explicit interleave and the default mode supported. Derived and nested all owners require separate qualification. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-complex-content)

The five flat interleave controls now match both facades. They accept ordered and reordered members and a foreign child between members. They reject a missing third member and invalid integer text on that member. The permanent controls also cover namespace boundaries, global lax lookup for duplicate names, precedence of the unused local declaration, and XML round trips.

All 33,318 Release source tests passed, including 2,412 internal tests and 30,906 public consumer tests. Nine new interleave cases exercise both facades.

Both frozen release replays match signed beta.11 byte for byte. The broader sample still has 4 matches and 31 Unsupported. Only the diagnostic for the original s3_4_1ii05 changed, from the named empty-content guard to “Expected an element-only sequence and root attributes.” Its original restriction and the extension in s3_4_1v08 still require derivation support. Qualify closed all-to-all extension next and verify the base and derived type identities before combining it with interleave.

## Closed all-to-all extension adoption

The immutable 5 April 2012 XSD 1.1 Structures Recommendation governs this change through sections 3.4.2 (complex-type mapping), 3.4.6.2 (extension validity), 3.8.4.1.3 (all groups), and 3.9.6.2 (particle extension). This candidate admits one named closed extension over a bare named closed all group. Each side must have required direct atomic singleton members with distinct expanded names, and the combined group is bounded to 16 members. The derived type keeps the original base type and inherited declarations. Open content, mixed content, nested owners, and extension chains require separate qualification. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

Both facades matched all five closed-extension controls. They accept both tested orders and reject a foreign child, a missing appended member, and invalid integer text on that member. The native identity proof confirms the derived type points to the same named base object used by an element declared with the base type. It also confirms that both inherited declaration objects are shared and that a duplicate inherited name is rejected at compile time.

The two frozen beta.11 replays match byte for byte. The broader replay also matches the previous flat interleave candidate byte for byte at 4 matches and 31 Unsupported. The original s3_4_1v08 still requires the open-content extension and its nested owner. Qualify the explicit interleaved extension over the suffix base at a direct root before admitting the nested owner.

All 33,320 Release tests passed against the final candidate, comprising 2,414 internal tests and 30,906 public consumer tests.

## Direct-root interleaved extension adoption

The immutable 5 April 2012 XSD 1.1 Structures Recommendation governs this change through sections 3.4.2 (complex-type mapping), 3.4.4.3 (interleave path), 3.4.6.2 (extension validity), 3.9.6.2 (particle extension), and 3.10.6.3 (wildcard union). This slice combines the named lax suffix and closed all extension routes with explicit lax interleave on the extension. Both wildcards must be unrestricted, so their union is unrestricted. The combined group retains the existing required direct atomic singleton and capacity bounds. Nested all owners remain outside this slice. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The direct-root control preserves the original named base and derived definitions of s3_4_1v08. Both facades agree on all five instances. Ordered and reordered members pass, as does a foreign child between members. Omitting the appended member or giving it malformed integer text is invalid. The native identity proof confirms that the extension still references the original named base and reuses both inherited declarations. The same proof checks that the original base retains suffix behavior while the derived type interleaves.

Both frozen release replays match signed beta.11 byte for byte. The broader sample remains at 4 matches and 31 Unsupported. Only the original s3_4_1v08 diagnostic changes, to “Nested all containers are outside the first phase.” The next qualification can admit this bounded derived type under the original local element in a sequence, then replay the unchanged W3C instance through both facades.

All 33,321 Release tests passed, including 2,415 internal and 30,906 public consumer tests.

## Nested interleaved extension adoption

The immutable 5 April 2012 XSD 1.1 Structures Recommendation governs this change through sections 3.3.4 (element validation), 3.4.4.3 (interleave path), 3.4.4.4 (attribution), and 3.9.4.2 (particle validation). A singleton local element in an inline root sequence can use the qualified named interleaved all extension as its declared type. The nested assessment uses the existing all-group validator and preserves document order in the emitted facts. The existing wildcard leaf and occurrence bounds still apply. The containing root sequence is limited to this one required local member. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The original s3_4_1v08 schema and instance now compile and assess Valid through both facades at the originally pinned W3C revision. This single change raises the broader replay to 5 matches and 30 Unsupported. The earlier and gap-focused replays still match signed beta.11 byte for byte at 747 of 748 and 79 of 79. The candidate replay SHA-256 is `e36fb9cca1fc138e25f03a63e5355a4ceb815941f9daee3df21d10714a194eda`. [Candidate replay](BETA11-NESTED-EXTENSION-CANDIDATE-REPLAY.json)

The four new controls cover reordered members with interleaved untyped text, missing and malformed required members, and the existing refusal of undeclared wildcard subtrees. Both facades preserve the original XML in the valid case, and the node-data facade preserves typed member and wildcard reads at their original paths.

All 33,325 Release tests passed, including 2,415 internal and 30,910 public consumer tests.

The next upstream case is s3_4_1ii05. Isolate its named restriction of an interleaved all base, confirming that the derived closed type retains the required members and rejects extra children.

## Closed restriction isolation for s3_4_1ii05

Both facades agreed on 22 observations against the nested-extension candidate. All schema variants assembled. The original source uses explicit interleave on type `c`. Type `d` declares a closed restriction with its own all group and the same two required integer names. The original invalid instance contains an extra `z` child.

| Variant | Result |
| --- | --- |
| Unchanged W3C schema and instance | Compilation remains Unsupported at the element-only sequence guard. |
| Original base type bound directly to the root | Both member orders, foreign children in the middle or at the end, and a repeated name attributed to the wildcard are Valid. Missing and malformed required members are Invalid. |
| Original derived type bound directly to the root | All seven controls stop at the same compilation guard as the unchanged fixture. |
| Standalone closed type retaining the restriction's original particle | Both member orders are Valid. Missing and malformed required members, both foreign-child placements, and the repeated name are Invalid. |

Binding the derived type directly to the root isolates restriction compilation as the first blocker. The controls support a narrow next slice: compile the named closed restriction with the same required, direct integer members as its interleaved base. Verify the base-type link, the derived type's own local declarations, and closed instance behavior at the direct root before qualifying the original nested owner.

The candidate DLL SHA-256 is `e5ac3c07ec33e1208b911471580fcb55fc3895ec9c2b4a18930a46769a62b8fe`. The request SHA-256 is `a2db08ca5598261047126440c0d073892c3c62de4a43f072e5c11ce4aca5bda5`, and the replay SHA-256 is `aea51cc27fa81d51270ed0721062ed2ebe4efba24b187b947b4267887ea1cf96`. [Restriction preflight replay](BETA11-CLOSED-RESTRICTION-PREFLIGHT-REPLAY.json)

## Direct-root closed restriction adoption

The immutable 5 April 2012 XSD 1.1 Structures Recommendation governs this change through sections 3.4.2 (complex-type mapping), 3.4.6.3 and 3.4.6.4 (restriction validity), and 3.8.4.1.3 (all groups). This candidate admits a named closed all restriction of a bare named lax interleaved all base when both groups have the same required direct singleton integer names. It keeps the original named base link and the derived type's own declarations. Nested owners and changes to member types or occurrences require separate qualification. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

All seven direct-root controls now match through both facades. Both orders are valid. A missing or malformed member, either placement of a foreign child, and a repeated member are invalid. The native proof confirms that the derived type links to the original base and uses distinct local declarations that share the original integer type. The base still accepts foreign children through interleave. The control replay SHA-256 is `c889e63d46e4cf31b128a7ac1a33e8edfa8604957658c7688c31d5e9af9bbd24`.

The earlier and gap-focused replays match signed beta.11 byte for byte. The broader sample stays at 5 matches and 30 Unsupported. Its only change is the s3_4_1ii05 diagnostic, which now reaches the nested all guard. Next, qualify the closed restriction under its original required local owner and replay the unchanged invalid instance.

All 33,326 Release tests passed, including 2,416 internal and 30,910 public consumer tests.

## Nested closed restriction adoption

The immutable 5 April 2012 XSD 1.1 Structures Recommendation governs this change through sections 3.3.4 (element validation), 3.4.4.3 (closed content path), 3.4.6.4 (content restriction), and 3.9.4.2 (particle validation). The qualified named closed all restriction may govern a required singleton local member of an inline root sequence under the same owner limits as the interleaved extension. Assessment uses the restriction's declared particles and preserves their document order. Instance type overrides remain outside this nested route. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The unchanged s3_4_1ii05 schema compiles and both facades assess the original instance as Invalid, as expected. This is the only outcome change from the previous candidate. The broader sample now has 6 matches and 29 Unsupported. The earlier and gap-focused replays match signed beta.11 byte for byte at 747 of 748 and 79 of 79. The candidate replay SHA-256 is `5f93d69e6d456596ab7e3c94beea6a34dd0214ea9aeea839b0c31fd1ebaf32d0`. [Candidate replay](BETA11-NESTED-RESTRICTION-CANDIDATE-REPLAY.json)

Six permanent controls exercise both facades. Reordered members retain their typed reads and round-trip XML. Extras between or after the named members, duplicates, missing members, and malformed integer values are Invalid. The next checkpoint is exact-package and API compatibility verification for the complete extension and restriction changes before another conformance slice.

All 33,332 Release tests passed, including 2,416 internal and 30,916 public consumer tests.

## Exact local package qualification

The open-content candidate was packed from the working tree as `Bosak.Schema 0.56.0-beta.11.local.2`, a local qualification version. The package SHA-256 is `fc118392af97452759723df132cd5ea004ffbea4a8d93f88c42e2b6bb76a21c3`, and the extracted Schema DLL SHA-256 is `f89345e346d92390b85e28731fd532cb601fe951c425885b0d3e30fc5d0fd82f`.

The extracted DLL matches all 55 exported types and 663 reflected member entries from signed beta.11. The dependency declarations and packaged license and notice documents also match. The earlier and gap-focused replays on the extracted DLL match the signed release reports byte for byte. The broader replay matches the source candidate report byte for byte at 6 of 35. This package is unsigned and local to the qualification workspace.

All 30,916 consumer tests passed against the restored package, retaining all 30,879 signed beta.11 test names and adding 37. The restore used a fresh cache, contained only package references, and reproduced the candidate archive and DLL hashes. All nine resolved Bosak 1.86.0 dependency archives matched the previously recorded signed archive hashes. The receipt records the accepted source base and hashes of the modified source and test files used for this local build. [Package qualification receipt](BETA11-OPEN-ALL-LOCAL-PACKAGE-QUALIFICATION.json)

## Inline lax suffix follow-up

The named `all`-group checkpoint merged as `89ada698` in PR #201 and passed hosted main CI. The subsequent local inline lax suffix candidate matches both unchanged `open001` cases, bringing the broader sample to 8 matches and 27 Unsupported cases. The earlier and gap-focused replays retain every previous row. [Hosted main CI](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/48588414602) [Inline suffix scope and evidence](INLINE-LAX-SUFFIX-ADOPTION.md)

The local inline `all` suffix candidate then matches both unchanged
`open009` cases, bringing the broader sample to 10 matches and 25 Unsupported
cases. The earlier and gap-focused rows are identical to the preceding checkpoint.
[Inline all-group scope and evidence](OPEN009-ADOPTION.md)
