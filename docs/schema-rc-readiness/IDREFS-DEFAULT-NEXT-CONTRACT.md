# List-valued root IDREFS default in idZ012

The pinned original declares an optional xs:IDREFS attribute with default abc on an anonymous empty validation root. The root has no ID binding, so the case expects Invalid. Both facades agree across 30 observations over the original and 14 controls. All inputs assemble. [Replay inputs](IDREFS-DEFAULT-PROBE-REQUEST.json) [Replay outcomes and binary hash](IDREFS-DEFAULT-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Original default retained, a list supplied, or an optional matching or nonmatching ID supplied | Compile Unsupported at the identity-containing constraint guard |
| Default removed and list omitted | Valid |
| Default removed and supplied list contains an unbound item, is empty, or has malformed lexical content | Invalid |
| Default removed and all supplied items reference the supplied ID, including repeated tokens with whitespace | Valid |
| Replace xs:IDREFS with xs:string | Compiles. Omission reports Unsupported, and a supplied string validates |

The controls isolate default compilation and root omission handling from the existing list parsing and binding checks. Validation-root identity checking already visits each item in a supplied list. The string control reaches the general omission guard independently of identity typing.

Next retain the compiled list and schema lexical form for the optional local xs:IDREFS default on this empty-root shape. Apply the default as root-owned list facts before reference checking. The original should report Invalid for its unbound item. The matching-ID control should validate, expose list items through both facades, and export the retained lexical form for reassessment. Keep a supplied list authoritative. [XSD 1.1 Structures, validation-root ID and IDREF rules](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-id)
