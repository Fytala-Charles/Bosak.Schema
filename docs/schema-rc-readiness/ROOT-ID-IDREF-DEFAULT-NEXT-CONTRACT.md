# Paired root ID and IDREF defaults in s3_3_4v27

The pinned original uses an empty named complex root with optional local xs:ID and xs:IDREF attributes, both defaulting to zxc. Both facades agree across 36 observations over the original and 17 controls. All inputs assemble. [Replay inputs](ROOT-ID-IDREF-DEFAULT-PROBE-REQUEST.json) [Replay outcomes and binary hash](ROOT-ID-IDREF-DEFAULT-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Both defaults retained, including with one or both values supplied | Compile Unsupported at the identity-containing constraint guard |
| Only the ID default or only the IDREF default retained | Compile Unsupported at the same guard |
| Both defaults removed, supplied values match | Valid, including values that match after whitespace collapse |
| Both defaults removed, supplied reference is unbound or either supplied value is malformed | Invalid |
| Both defaults removed, both omitted or only the ID supplied | Valid |
| Both attribute types replaced with xs:string | Compiles. Omitted values report Unsupported, and supplied values validate |

The prior named-root ID slice requires a child xs:IDREF, so it leaves this empty-root shape outside compilation. The string controls reproduce the root omission boundary independently of identity typing.

Next qualify the two optional local defaults on the admitted named empty-root shape. Both values should participate in the existing validation-root ID table under the original owner. The original should validate, an IDREF default alone should be unbound, and overriding either default with a different supplied value should make the pair invalid. Verify typed value provenance, detached export with both attributes and successful reassessment through both facades. [XSD 1.1 Structures, validation-root ID and IDREF rules](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-id)
