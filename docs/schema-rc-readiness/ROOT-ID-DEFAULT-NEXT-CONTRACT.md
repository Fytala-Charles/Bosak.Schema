# Root ID default and child IDREF in s3_3_4ii23

The pinned original declares a default of zxc on an optional local xs:ID attribute of a named complex root. Its required child supplies the IDREF abc, which does not resolve. Both facades agree across 28 observations over the original and 13 diagnostic controls. Assembly succeeds throughout. [Replay inputs](ROOT-ID-DEFAULT-PROBE-REQUEST.json) [Replay outcomes and binary hash](ROOT-ID-DEFAULT-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Original default retained, with a matching or nonmatching child reference, or with a supplied ID | Compile Unsupported at the identity-containing constraint guard |
| Default removed, root ID supplied and reference matches | Valid, including whitespace normalization on the reference |
| Default removed, ID is omitted or differs from the reference | Invalid |
| Default removed, ID or IDREF is malformed, or the required child is absent | Invalid |
| Default type changed to xs:string and the attribute is omitted | Compile Valid, then assessment Unsupported, including when the child type is also changed to xs:string |
| Default type changed to xs:string and a matching spelling is supplied as the root attribute | Invalid with the child still typed as xs:IDREF |

The controls isolate both the constraint compilation guard and the omission guard on the named root. Existing identity checking already resolves a supplied ID and rejects an unbound reference. A matching string attribute does not create an ID binding.

Next qualify an omitted optional local xs:ID default on the admitted named root shape with one required xs:IDREF child. The original must report Invalid for its unbound reference. A child referencing zxc must validate and retain a root-owned ID fact that appears in detached export and survives reassessment. Keep a supplied ID authoritative when present and preserve the captured input. [XSD 1.1 Structures, validation-root ID and IDREF rules](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-id)
