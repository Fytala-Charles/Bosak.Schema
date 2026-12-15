# Default suffixes on nested integer groups

Recorded before implementation on 15 December 2026 on Schema revision `58de9025902c38e5fbee393beff23f09bd0818f7`.

The [5 April 2012 XML Schema 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.2 and 3.4.4.3 cover default open content mapping, explicit overrides and suffix placement. Sections 3.8, 3.9 and 3.10 govern unordered groups, required particles and lax or strict processing. Apply the default separately to the enclosing sequence and named all type. Preserve explicit strict suffixes on named sequences. Each group must consume its required members before its suffix.

Limit this extension to a single inline root sequence of required local children referring to named integer groups. Admit bare unordered groups with closed or unrestricted lax suffix content and ordered groups with an explicit strict suffix. Retain the shared 16-value budget and text-only wildcard leaves. General nested models, optional particles and unrestricted recursion remain outside this extension.

The [fixture manifest](FOLLOWUP61-MANIFEST.json) at W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30` and [authored diagnostics](FOLLOWUP65-NEXT.json) are separate from adoption evidence.

## Local qualification

Unpublished package `0.56.0-beta.11.66` matches 25 of the [37 original instances](FOLLOWUP66-REPLAY.json) through both session types. The original s3_4_1ii01 schema now compiles and both sessions reject the instance with premature wildcard children. All eight selected open content cases match. The remaining 12 unsupported instances comprise five type alternative and seven key reference cases.

All [60 authored controls](FOLLOWUP66-CONTROLS.json) reached assessment and matched their expected outcomes. Public readback verified integer values in physical order and XML export on the clean, inner suffix and outer suffix variants. In the [earlier diagnostics](FOLLOWUP66-PRIOR.json), only the three flat nested all variants changed. Declared members and trailing wildcard content assessed as valid, while the premature wildcard assessed as invalid.

The [qualification receipt](FOLLOWUP66-QUALIFICATION.json) covers 34,050 passing source tests. The 31,627 public tests passed again against the isolated package, including 18 new tests. The API comparison found no public changes. Signed beta.11 remains the publication baseline.

## Type alternative diagnostics

The [60 new controls](FOLLOWUP66-NEXT.json) are separate from the W3C sample. Six bounded publication controls without alternatives reached assessment and matched their expected outcomes. The other [54 controls](FOLLOWUP66-NEXT-RESULTS.json) returned Unsupported. Start with a single publication and an inline extension selected by the kind attribute. Test repeated publications and authors independently before combining them in cta0008. The lexical selection probes for s3_12v04 already fail at the anySimpleType base without either floating-point branch.
