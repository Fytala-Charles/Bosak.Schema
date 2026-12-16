<div align="center">
  <img src="assets/logos/fytala-logo-color-dark.svg" width="100" alt="Fytala Bosak.Schema roadmap">
  <h1>Bosak.Schema Roadmap</h1>
  <p>Specification coverage guided by unchanged upstream examples and application needs.</p>
</div>

## 1. Current Direction

Develop broad, explicit XSD 1.1 coverage shared with Bosak while retaining actual component identity, original-node provenance, owner lifetime and bounded resource behavior. The [current matrix](docs/SPECIFICATION_COVERAGE.md) describes implemented profiles and remaining gaps. Signed beta.11 is the current release baseline. The [conformance status](docs/SPECIFICATION_COVERAGE.md#current-conformance-status-16-december-2026) records published and development replay results.

## 2. Next Work

1. Use signed beta.11 for source and package conformance comparisons. The frozen samples measure 79 of 79 gap-focused matches and 747 of 748 earlier matches. [Publication](docs/schema-rc-readiness/BETA11-HOSTED-PREPARATION.md#registry-publication)
2. Keep new Schema features paused for the [release-readiness review](docs/schema-rc-readiness/audit-97/README.md). The [compiler memory review](docs/schema-rc-readiness/audit-97/profile/README.md) reduced startup overhead. Keep the [beta.12](docs/schema-rc-readiness/BETA12-LOCAL-QUALIFICATION.md) publication decision separate. Check [SDK and build reproducibility](docs/schema-rc-readiness/PREPARATION-SDK.md) on the next hosted preparation. Use XSLT consumer cases to prioritize further work.

Use smaller reviewed implementation checkpoints. A behavioral-contract ceiling is a limit, not a target to fill with repetitive tests. The [structural checkpoint](docs/markup-coverage/README.md) and [readiness assessment](docs/markup-coverage/BETA-READINESS.md) record the current evidence.

## 3. Acceptance Boundaries

No overall conformance percentage is claimed without an exhaustive normative denominator. Selected W3C samples, authored tests, package consumers and repeated lanes must remain distinguishable. Keep historical adoption evidence and sealed receipts intact; record changed expectations separately. See [development history](docs/DEVELOPMENT_HISTORY.md) for earlier checkpoints.

*Last updated: 2026-12-16*

## Document identity and remaining specification work

Bounded ID/IDREF/IDREFS validation is qualified in development 0.16; see [scope and limits](docs/identity-coverage/GUIDE.md). Next, rank remaining original facet/regex and structural application refusals before a separately adopted implementation. General key/keyref/unique, augmentation, wildcards/open content, type alternatives, assertion breadth and public Core integration remain separate work.

## Empty owners and next specification priorities

Development0.17 qualifies declared attributes on bounded empty complex owners. See [scope and limits](docs/empty-owners/GUIDE.md). Next, rank remaining original regex/facet and structural application gaps before adopting the next bounded contract. Wildcards/open content, complex inheritance, general identity constraints, augmentation and public Core integration remain separate.

## Numeric lexical patterns and next priorities

Development0.18 qualifies bounded integer/decimal pattern facets on original collapsed spelling. See [scope and limits](docs/numeric-patterns/GUIDE.md). Next, rank remaining original datatype/structural refusals against application needs before adopting another bounded contract. Broader regex/facets, complex inheritance, wildcard/open content, augmentation and public Core integration remain separate.

## anyType terminals and wildcard boundaries

Development0.19 qualifies text-only implicit/explicit anyType at roots and sequence/global-reference terminals with original anyType/untypedAtomic facts. See [scope and limits](docs/anytype-terminals/GUIDE.md). Next is a separately adopted lax wildcard/provenance contract; known declarations, namespace constraints, child/attribute facts and PSVI must not be silently ignored. Broader anyType substitution/nillability/constraints, explicit wildcard grammar and public Core integration remain separate.

## Known lax matches and declaration-absent provenance

Development0.20 qualifies known global element/attribute matches through builtin anyType lax wildcards, with actual validation and original components. See [scope and limits](docs/known-lax/GUIDE.md). Unknown nodes remain Unsupported. Next is a separate declaration-absent/untyped provenance contract and feasibility review before unknown lax content or general wildcard grammar is admitted. Namespace/notQName/UPA, skip/strict modes, complete PSVI and public Core integration remain separate.

## Declaration-absent lax checkpoint

Development 0.21 qualifies declaration-absent lax elements and application attributes beneath uninterrupted anyType ancestor chains. All 22,426 source tests (1,711 internal / 20,715 public) and 20,715 overlapping fresh package consumers pass. All 22,346 prior names remain; 80 controls are added. Pilot 21 matches; structural 41 matches / 88 Unsupported; datatype 582 matches / 16 Unsupported; zero errors. API 55 types / 663 reflection rows and nine signed Core 1.86.0 payloads are unchanged. This candidate is unpublished; broader wildcards, partial-type projection and full XSD 1.1/PSVI/C45 remain separate. Next: evidence-based review of explicit wildcard modes and strict-ancestor partial-assessment type projection; select one coherent contract before implementation. [Current scope](docs/absent-lax/GUIDE.md).

## Strict attribute wildcard checkpoint

Development 0.22 qualifies bounded strict attribute wildcards on empty complex owners. All 22,570 source tests (1,719 internal / 20,851 public) and 20,851 overlapping fresh package consumers pass. All 22,426 prior names remain; 144 controls are added. Pilot 21 matches; structural 43 matches / 86 Unsupported; datatype 582 matches / 16 Unsupported; zero errors. API 55 types / 663 rows and nine signed Core 1.86.0 payloads are unchanged. Unpublished; broader wildcard modes, negative constraints, inheritance and full XSD1.1/PSVI/C45 remain separate. Next: review remaining original wildcard schemas and strict-ancestor partial projection, then adopt one coherent contract. [Guide](docs/strict-attributes/GUIDE.md).

## Strict wildcard exclusion checkpoint

Development 0.23 qualifies bounded notNamespace/notQName exclusions on strict empty-owner attribute wildcards, including source-bound QNames and ##defined. All 22,704 source tests (1,729 internal /20,975 public) and20,975 overlapping fresh package consumers pass. All22,570 prior names remain;134 controls are added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads are unchanged. Unpublished; wider owners/modes/composition and full XSD1.1/PSVI/C45 remain separate. Next: original-example review and a separately adopted strict-owner extension or partial-projection design. [Guide](docs/wildcard-exclusions/GUIDE.md).

## Strict sequence-owner wildcard checkpoint

Development0.24 qualifies strict attribute wildcards on finite, direct, nonempty element-only sequence owners, preserving original governing types/declarations and independent child/attribute validation. All22,843source tests(1,740internal/21,103public) and21,103overlapping fresh package consumers pass. All22,704prior names remain;139controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; wider owners/modes/composition and fullXSD1.1/PSVI/C45 remain separate. Next: original-example review and a separately adopted owner extension before broader modes and partial projection. [Guide](docs/sequence-wildcards/GUIDE.md).

## Strict all/choice root wildcard checkpoint

Development0.25 qualifies strict attribute wildcards on existing bounded nonempty all/choice root models and named-root aliases. Original particle validation, physical-order values and governing identities remain. All23,025source tests(1,752internal/21,273public) and21,273overlapping fresh package checks pass. All22,843prior names retained;182controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; broader containers/modes/composition and fullXSD1.1/PSVI/C45 remain separate. Next: original-example review before a separately adopted owner/container or broader-mode extension. [Guide](docs/group-wildcards/GUIDE.md).

## Strict mixed-sequence wildcard checkpoint

Development0.26 qualifies strict attribute wildcards on existing finite mixed sequence owners, retaining original mixed types/declarations and raw untypedAtomic aggregates independently from normalized child/attribute values. All23,171source tests(1,764internal/21,407public) and21,407overlapping fresh package checks pass. All23,025prior names retained;146controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; wider models/modes/composition and fullXSD1.1/PSVI/C45 remain separate. Next: original-example review then a separately adopted simple-content or bounded container/mode extension. [Guide](docs/mixed-wildcards/GUIDE.md).

## Strict simple-content wildcard checkpoint

Development 0.27 qualifies strict attribute wildcards on existing noninteger simple-content extension owners. Original complex governing components and actual scalar values remain distinct, with independent global attribute validation. All 23,313 source tests (1,776 internal / 21,537 public) and 21,537 overlapping fresh package checks pass. All 23,171 prior test names remain; 142 checks are added. The frozen pilot has 21 matches; structural samples have 43 matches / 86 Unsupported; datatype samples have 582 matches / 16 Unsupported, with zero errors. API 55 types / 663 rows and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain separate. [Guide](docs/simple-content-wildcards/GUIDE.md). Next: original-example review and separately adopted bounded nested compositor or partial-projection work.

## Lax empty-owner wildcard checkpoint

Development 0.28 qualifies lax attribute wildcards on empty complex owners. Known globals retain their declaration/type constraints. Undeclared attributes at an empty root carry no declaration, anySimpleType node types and untypedAtomic values; partial roots project to canonical anyType while original declared schema components remain. All 23,485 source tests (1,790 internal / 21,695 public) and 21,695 overlapping package checks pass. All 23,313 prior names remain, with 172 checks added. Pilot21; structural44/85; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; broader projection, full XSD1.1, PSVI and C45 acceptance remain separate. [Guide](docs/lax-empty-attributes/GUIDE.md). Next: separately review skip attribute wildcards or broader ancestor projection.

## Skip empty-owner wildcard checkpoint

Development 0.29 qualifies skip attribute wildcards on empty complex owners. Skipped extras have no node declaration, anySimpleType node types and original untypedAtomic values, even when globals exist. Roots with skipped extras project to canonical anyType; no-extra roots retain original empty typing. Explicit uses retain validation. All 23,649 source tests (1,802 internal /21,847 public) and21,847 overlapping package checks pass. All23,485 prior names remain;164 checks are added. Pilot21; structural47/82; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; broader projection, full XSD1.1, PSVI and C45 acceptance remain separate. [Guide](docs/skip-empty-attributes/GUIDE.md). Next: separately review ancestor projection or a bounded compositor extension against original examples.

## AnyType all terminal checkpoint

Development 0.30 qualifies direct text-only implicit/explicit anyType members in bounded all-group roots and named aliases. Original local declarations and canonical anyType components remain; actual values are original untypedAtomic text, including empty strings. Unordered matching preserves physical-order facts and typed scalar siblings. All23,793 source tests(1,814internal/21,979public) and21,979 overlapping package checks pass. All23,649 prior names remain;144 checks added. Pilot21; structural50/79; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader composition/projection and fullXSD1.1/PSVI/C45 remain separate. [Guide](docs/all-anytype-terminals/GUIDE.md). Next: separately contract anyType choice terminals.

## AnyType choice terminal checkpoint

Development 0.31 qualifies direct text-only implicit/explicit anyType alternatives in bounded choice roots and named aliases. One selected expanded-name branch may repeat within existing occurrence bounds; mixed alternatives remain Invalid. Original declarations/canonical anyType and actual untypedAtomic text, including empty strings, retain physical order. All23,953 source tests(1,826internal/22,127public) and22,127 overlapping package checks pass. All23,793 prior names remain;160 checks added. Pilot21; structural53/76; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader composition/projection and fullXSD1.1/PSVI/C45 remain separate. [Guide](docs/choice-anytype-terminals/GUIDE.md). Next: original-example review, then a separately adopted nested compositor/reference extension.

## Abstract global element checkpoint

Development 0.32 qualifies abstract Boolean flags on existing admitted global element declarations. Immutable canonical declaration identities enforce direct-use rejection at roots, references and known-lax matches before type/nil selection, without marking shared types or same-name locals abstract. All24,147 source tests(1,840internal/22,307public) and22,307 overlapping package checks pass. All23,953 prior names and original test inputs remain unchanged;194 checks added with no historical expectation changes. Pilot21; structural55/74; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; substitution groups, abstract complex types and fullXSD1.1/PSVI/C45 remain separate. [Guide](docs/abstract-elements/GUIDE.md). Next: review remaining original declaration/type constraints before separate adoption.

## Global simple-type final checkpoint

Development 0.33 qualifies explicit final controls on global named simple types. Restriction, list, union and simple-content extension edges resolve source-bound names and reject prohibited methods before a compiled schema is published. All 24,313 source tests (1,846 internal /22,467 public) and22,467 overlapping exact-package checks pass. All24,147 prior names and original inputs remain unchanged;166 checks added. Pilot21; structural59/70; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader derivation, finalDefault, complex-type final and full XSD1.1/PSVI/C45 remain separate. [Guide](docs/simple-type-final/GUIDE.md). Next: rank remaining original type/declaration constraints before separate adoption.

## Abstract global complex-type checkpoint

Development0.34 qualifies explicit abstract Boolean flags on admitted global named complex types. Frozen original type identities reject abstract actual governing types after admitted instance-type resolution at roots/references/nested/known-lax paths. All24,501 source tests(1,858 internal/22,643 public) and22,643 overlapping exact-package checks pass. All24,313 prior names and original inputs remain;188 checks added. Original AE-089 has two explicitly reconciled facade expectations. Pilot21; structural61/68; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader complex overrides/nillability, local complex abstract and full XSD1.1/PSVI/C45 remain separate. [Guide](docs/abstract-complex-types/GUIDE.md). Next: rank remaining original specification gaps before separate adoption.

## Bounded anyType nillability checkpoint

Development0.35 qualifies nillability on admitted implicit/explicit anyType roots, sequence particles/references and known-lax matches. True nil preserves original anyType/declaration authority with a typed-empty sequence and independent wildcard-attribute assessment; false/omitted nil retains ordinary untypedAtomic values. All24,733 source tests(1,872 internal/22,861 public) and22,861 overlapping exact-package checks pass. All24,501 prior names and original inputs remain;232 checks added. Original AT-055/056 have four explicitly reconciled facade compile expectations. Pilot21; structural63/66; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; general complex/all-choice nil, broader overrides and full XSD1.1/PSVI/C45 remain separate. [Guide](docs/anytype-nillability/GUIDE.md). Next: rank remaining original specification gaps before separate adoption.

## Documentation annotation language checkpoint

Development0.36 qualifies xml:lang on admitted xs:documentation wrappers using the dated XML namespace schema union: collapsed valid xs:language or exact empty undeclaration; whitespace-only is Invalid. Payloads stay opaque and original assessment/component/value/nil authority is unchanged. All24,979 source tests(1,884 internal/23,095 public) and23,095 overlapping exact-package checks pass. All24,733 prior names and original inputs remain;246 checks added. Original MK-084 has two explicitly reconciled facade compile expectations. Pilot21; structural64/65; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; other wrapper attributes/locations, inherited metadata and full XSD1.1/PSVI/C45 remain separate. [Guide](docs/annotation-language/GUIDE.md). Next: separately contract anonymous restriction bases with original unnamed authority.

## Anonymous compound restriction base checkpoint

Development0.37 qualifies inline anonymous list/union restriction bases at admitted simple-type placements. Original unnamed base objects, direct derivation links, item/member identities and facet/source scopes are preserved without synthetic names or declarations. All25,171 source tests(1,898 internal/23,273 public) and23,273 overlapping exact-package checks pass. All24,979 prior names, expectations and original inputs remain unchanged;192 checks added. Pilot21; structural65/64; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; anonymous atomic/complex bases, broader overrides/derivation and full XSD1.1/PSVI/C45 remain separate. [Guide](docs/anonymous-restriction-bases/GUIDE.md). Next: rank remaining original gaps before a separately adopted extension.

## Anonymous scalar restriction base checkpoint

Development 0.38 qualifies bounded inline anonymous decimal and xs:string/normalizedString/token restriction bases. Original unnamed base objects, direct derivation links, facet ancestry and original source contexts remain authoritative. All 25,369 source tests (1,910 internal / 23,459 public) and 23,459 overlapping exact-package checks pass. All 25,171 prior names and original test inputs remain; five public expectations and one native case are explicitly reconciled, and 198 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. The preceding empty-union rejection is corrected: an empty union is a valid type with no values. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Guide](docs/anonymous-scalar-bases/GUIDE.md). Next: re-rank original remaining gaps before separate adoption.

## Anonymous integer and Boolean restriction base checkpoint

Development 0.39 qualifies bounded inline anonymous integer-family and Boolean restriction bases. Actual unnamed base objects, direct derivation links and original facet sources preserve exact integer bounds/enumeration/digits, numeric patterns and Boolean fixed-collapse/pattern ancestry. All 25,624 source tests (1,925 internal / 23,699 public) and 23,699 overlapping exact-package checks pass. All 25,369 prior names and original test inputs remain; four public expectations are explicitly reconciled and 255 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, assertions, broader named-integer derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Guide](docs/anonymous-integral-bases/GUIDE.md). Next: re-rank original remaining gaps before separate adoption.

## Anonymous date restriction base checkpoint

Development 0.40 qualifies bounded inline anonymous xs:date restriction bases. Original unnamed base objects, direct derivation links and original facet sources preserve existing date equality, enumeration, partial-order bounds, explicitTimezone and lexical pattern ancestry. All 25,834 source tests (1,939 internal / 23,895 public) and 23,895 overlapping exact-package checks pass. All 25,624 prior names and original test inputs remain; four public expectations are explicitly reconciled and 210 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other calendar/interchange/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Guide](docs/anonymous-date-bases/GUIDE.md). Next: rank remaining original gaps before separate adoption.

## Anonymous dateTime and time restriction base checkpoint

Development 0.41 qualifies bounded inline anonymous xs:dateTime and xs:time restriction bases. Original unnamed base objects, direct derivation links and exact original facet sources preserve fractional seconds, enumeration equality, partial-order bounds, fixed/timezone/whitespace facets and lexical pattern ancestry. All 26,198 source tests (1,961 internal / 24,237 public) and 24,237 overlapping exact-package checks pass. All 25,834 prior names and original test inputs remain; four public expectations are explicitly reconciled and 364 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; dateTimeStamp, other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Guide](docs/anonymous-calendar-bases/GUIDE.md). Next: rank original remaining gaps before separate adoption.

## Anonymous dateTimeStamp restriction base checkpoint

Development 0.42 qualifies bounded inline anonymous xs:dateTimeStamp restriction bases. Original unnamed base objects, direct derivation links and original facet sources preserve inherited required timezone, exact calendar values and existing fixed/bound/whitespace/pattern ancestry. All 26,412 source tests (1,975 internal / 24,437 public) and 24,437 overlapping exact-package checks pass. All 26,198 prior names and original test inputs remain; two public expectation/kind cases are explicitly reconciled and 214 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Guide](docs/anonymous-stamp-bases/GUIDE.md). Next: rank original remaining gaps before separate adoption.

## Anonymous Gregorian restriction base checkpoint

Development 0.43 qualifies bounded inline anonymous gYear, gYearMonth, gMonth, gMonthDay and gDay restriction bases. Original unnamed objects, direct base links and original facet sources preserve existing Gregorian component/value mapping, timezone equality/partial order and fixed/enumeration/bound/whitespace/pattern ancestry. All 27,209 source tests (2,002 internal / 25,207 public) and 25,207 overlapping exact-package checks pass. All 26,412 prior names and original test inputs remain; six public expectations are explicitly reconciled and 797 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Guide](docs/anonymous-gregorian-bases/GUIDE.md). Next: rank original remaining gaps before separate adoption.

## Anonymous duration restriction base checkpoint

Development 0.44 qualifies bounded inline anonymous duration, yearMonthDuration and dayTimeDuration restriction bases. Original unnamed objects, direct base links and original facet sources preserve exact month/second values, family grammar, equality/partial ordering and fixed/enumeration/bound/whitespace/pattern ancestry. All 27,708 source tests (2,025 internal / 25,683 public) and 25,683 overlapping exact-package checks pass. All 27,209 prior names and original test inputs remain; six public expectations are explicitly reconciled and 499 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Guide](docs/anonymous-duration-bases/GUIDE.md). Next: rank original remaining gaps before separate adoption.

## Anonymous binary and QName restriction base checkpoint

Development 0.45 qualifies bounded inline anonymous hexBinary, base64Binary and QName restriction bases. Original unnamed objects, direct base links and facet namespace scopes preserve exact octets/length, expanded-name QName equality and fixed/enumeration/whitespace/pattern ancestry. All 28,107 source tests (2,044 internal / 26,063 public) and 26,063 overlapping exact-package checks pass. All 27,708 prior names and original test inputs remain; 26 public expectations are explicitly reconciled and 399 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Guide](docs/anonymous-interchange-bases/GUIDE.md). Next: rank original remaining gaps before separate adoption.

## Anonymous URI and text-derived restriction base checkpoint

Development 0.46 qualifies bounded inline anonymous anyURI, language, Name, NCName, NMTOKEN, ID and IDREF restriction bases. Original unnamed objects, direct base links and facet sources preserve URI/text normalization, lexical families, Unicode scalar lengths, facet ancestry and validation-root identity checks. All 28,931 source tests (2,080 internal / 26,851 public) and 26,851 overlapping exact-package checks pass. All 28,107 prior names and original test inputs remain; 32 public expectations are explicitly reconciled and 824 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; floating/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Guide](docs/anonymous-text-bases/GUIDE.md). Next: rank original remaining gaps before separate adoption.

## Anonymous floating restriction base checkpoint

Development 0.47 qualifies bounded inline anonymous float and double restriction bases. Original unnamed objects, direct base links and facet sources preserve IEEE family mapping/rounding, special values, value/lexical facet ancestry and bounded lifetime rules. All 29,374 source tests (2,111 internal / 27,263 public) and 27,263 overlapping exact-package checks pass. All 28,931 prior names and original test inputs remain; four public expectations are explicitly reconciled and 443 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; broader simple-type/complex-content derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Guide](docs/anonymous-floating-bases/GUIDE.md). Next: rank original remaining gaps before separate adoption.

## Next specification work after anonymous families

Start with [named-integer restriction chains](docs/post-anonymous-coverage/NEXT-CONTRACT.md), then QName facet compatibility and schema default-attribute groups. Broader open content/composition follows the [evidence-based ranking](docs/post-anonymous-coverage/RANKING.md). Product remains 0.47; every new semantic slice needs separate immutable adoption and full qualification.

## Named integer restriction checkpoint

Development 0.48 qualifies bounded named-integer restriction chains through original named type objects and source facets. All 29,913 source tests (2,144 internal / 27,769 public) and 27,769 overlapping exact-package checks pass. All 29,374 prior names and original fixture bytes remain. There are 252 authored contracts through both facades, one unchanged upstream trial through both facades and 33 native proofs: 539 new checks. Four public and one internal expectations are explicitly reconciled. Pilot21; structural 65/64; datatype 583/15; zero errors. API55/663 and nine signed Core1.86.0 payloads remain unchanged. Unpublished; full XSD1.1, PSVI and C45 acceptance remain pending. [Guide](docs/named-integer-bases/GUIDE.md). Next: QName length compatibility, then default-attribute groups.

## QName length component checkpoint

Development0.49 qualifies bounded QName length/minLength/maxLength component compatibility. QName values are not measured by prefix spelling, namespace/local-name strings or binary octets; original component inheritance/fixed consistency remains enforced. All30,298 source tests(2,159 internal/28,139 public) and28,139 overlapping exact-package checks pass. All29,913 prior names and original fixture bytes remain;185 authored contracts x2+15native=385new checks. Ten public expectations are archived/reconciled. Pilot21; structural70/59; datatype584/14; zeroerrors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; full XSD1.1/PSVI/C45 acceptance remains pending. [Guide](docs/qname-length-facets/GUIDE.md). Next: schema default-attribute groups.

## Schema default-attribute group checkpoint

Development 0.50 qualifies schema default-attribute groups on existing empty and finite element-only sequence complex owners. Each source type independently applies original group uses unless explicitly opted out. No instance attributes are inserted. All 30,597 source tests (2,178 internal / 28,419 public) and 28,419 overlapping exact-package checks pass. All 30,298 prior names and original fixture bytes remain; 140 authored contracts through both facades plus 19 native proofs add 299 checks. Six historical public assertions are archived and reconciled. Pilot: 21 matches; structural: 74 matches / 55 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Guide](docs/default-attribute-groups/GUIDE.md). Next: the measured zero-use opt-out attribute refusal, then broader owner/composition gaps under separate contracts.

## Closed attributes after a bounded default-group opt-out checkpoint

Development 0.51 qualifies ordinary undeclared-attribute validity on existing empty/finite-sequence complex owners that explicitly opt out of schema defaults, declare no attribute uses and have no wildcard. All 30,798 source tests (2,187 internal / 28,611 public) and 28,611 overlapping exact-package checks pass. All 30,597 prior names and original fixture bytes remain. 96 authored contracts through both facades plus 9 native proofs add 201 checks. Historical reconciliations: 24 public / 1 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Guide](docs/default-optout-attributes/GUIDE.md). Next in this authorized batch: separately adopt default groups on bounded all/choice owners, then existing simple-content extensions, followed by coverage and consumer/beta-readiness reassessment.

## Default groups on bounded all and choice owners checkpoint

Development 0.52 qualifies original schema default-attribute groups on existing bounded all/choice complex owners without changing model recognition. All 31,008 source tests (2,201 internal / 28,807 public) and 28,807 overlapping exact-package checks pass. All 30,798 prior names and original fixture bytes remain. 98 authored contracts through both facades plus 14 native proofs add 210 checks. Historical reconciliations: 4 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Guide](docs/all-choice-default-groups/GUIDE.md). Next in this authorized batch: default groups on existing noninteger simple-content extension paths, then fresh coverage and consumer/beta-readiness reassessment.

## Default groups on existing noninteger simple-content extensions checkpoint

Development 0.53 qualifies original default-attribute groups on existing noninteger source simple-content extensions, preserving governing complex and actual content identities. All 31,260 source tests (2,213 internal / 29,047 public) and 29,047 overlapping exact-package checks pass. All 31,008 prior names and original fixture bytes remain. 120 authored contracts through both facades plus 12 native proofs add 252 checks. Historical reconciliations: 2 public / 1 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Guide](docs/simple-content-default-groups/GUIDE.md). Next and final scope in this authorized batch: fresh coverage/gap and consumer/beta-readiness reassessment.

## Post-default-group next direction

Complete bounded suffix-open-content feasibility, frozen catalog preflight and typed assertion contracts before wider feature batches. Review a named supported profile/API and exact prerelease scope/version separately. [Fresh evidence and proposal](docs/default-batch-readiness/NEXT-CONTRACT.md).

## Strict suffix feasibility checkpoint

Strict suffix feasibility passes 31,355 isolated source checks: 2,222 internal and 29,133 facade checks. All 31,260 prior names pass without expectation changes; 43 contracts through both facades plus nine native proofs add 95 experimental checks. API 55/663 and nine signed Core 1.86.0 payloads match. All ten unchanged original open-content cases remain Unsupported in production and experiment. Catalog preflight checks eight original roots / 11 case IDs against 687 distinct frozen schema paths through both unchanged production facades; all originals remain Unsupported. Separate included-dependency controls pass and missing-dependency controls refuse. No production source/test/API/Core/version/controller or publication change. Next: separate bounded production adoption/qualification and exact upstream dependency closure recovery before broader composition. [Contract](docs/suffix-catalog-feasibility/NEXT-CONTRACT.md).

## Bounded strict suffix open content checkpoint

Development 0.54 qualifies bounded explicit strict suffix open content on original inline root finite atomic sequences. All 31,378 source tests (2,223 internal / 29,155 public) and 29,155 overlapping exact-package checks pass. All 31,260 prior names and original fixture bytes remain. 54 authored contracts through both facades plus 10 native proofs add 118 checks. Historical reconciliations: 0 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Guide](docs/strict-suffix-open-content/GUIDE.md). After this reviewed merge/exact-main: recover the missing original upstream dependency closure at its exact pinned revision into a new provenance/licensing dossier, then re-run closed-catalog routes and rank actual semantic blockers.

## Dependency closure recovery checkpoint

Recovered the exact upstream dependency closure at 7bc3365c652a322f3d762021b3879eb92dae7e30: 14 original schema files (eight roots plus six dependencies), three original license/notice files and separately hash-recorded linked W3C license text. Git blob SHA1 and SHA256 provenance verify every imported file. One referenced Japanese path is absent at that pin and one import has no original location; neither is guessed. Through both qualified 0.54 facades, all 11 original cases remain Unsupported with recovered catalogs, as in root-only controls; there are zero mismatches or harness errors. Four roots expose chameleon restrictions, one assembles then reaches a version-controlled future facet, one retains the defaultAttributes assembly gap and two retain relative namespace restrictions. Production implementation/API/Core/version/controller are unchanged by this recovery. Full source 31,378 / package 29,155 qualification is reused from the preceding production suffix delivery, not rerun locally here. Next: version-control preprocessing contract, chameleon context/provenance preflight and source-local catalog defaults/import context before broader assembly. [Evidence](docs/catalog-dependency-recovery/README.md).

## Suffix instance-type refusal ordering checkpoint

Development 0.54 qualifies correct Unsupported classification for excluded suffix xsi:type before global declaration lookup. All 31,387 source tests (2,226 internal / 29,161 public) and 29,161 overlapping exact-package checks pass. All 31,378 prior names and original fixture bytes remain. 3 authored contracts through both facades plus 3 native proofs add 9 checks. Historical reconciliations: 0 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Guide](docs/suffix-instance-type-refusal/GUIDE.md). Review conditional-inclusion preprocessing first, then chameleon include assembly, using the exact recovered upstream closure. Prepare separate bounded contracts/adoption before semantics; do not forecast original admissions.

## Conditional inclusion feasibility and chameleon preflight - 28 November 2026

Next: separately adopt and fully qualify bounded version preprocessing, then prototype context-preserving chameleon includes. Availability predicates and broader assembly remain separate. [Reviewed sequence](docs/conditional-inclusion-feasibility/NEXT-CONTRACT.md). Shipping 0.54 is unchanged by the experiment.

## Bounded schema version filtering (29 November 2026)

Development 0.55 applies bounded minVersion and maxVersion filtering at fixed XSD 1.1 before native schema checks and catalog discovery. The local candidate passes 31,533 source tests and 29,299 overlapping exact-package consumer tests. The original recovered vc004 case passes through both catalog facades. Type and facet availability predicates remain Unsupported on retained nodes. API 55/663 and nine signed Core 1.86.0 payloads match the prior qualified identities. [Scope and qualification](docs/version-filtering/README.md). Isolated chameleon feasibility follows reviewed delivery and main verification.

## Bounded chameleon source contexts (29 November 2026)

Development 0.56 supports bounded chameleon projection for named scalar restrictions in explicit closed catalogs. The source URI and effective namespace govern reuse. Canonical projected types retain a private original-source coordinate. Version filtering precedes projection, and QName literals retain their source scope. [Scope and adoption](docs/chameleon-context/README.md).
