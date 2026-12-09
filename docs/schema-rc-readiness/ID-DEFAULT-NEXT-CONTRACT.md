# Identity defaults and referenced occurrence in id010

The two original id010 instances share a schema that declares an optional xs:ID attribute with a default on a referenced simple-content child. The negative instance supplies the same ID on the second child. The positive instance supplies a distinct ID. Both facades agree across 40 observations from the two originals and 18 controls. All inputs assemble. [Replay inputs](ID-DEFAULT-PROBE-REQUEST.json) [Replay outcomes and binary hash](ID-DEFAULT-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Both originals, supplied attributes with the ID default still declared, or two omitted IDs | Compile Unsupported at the identity-containing constraint guard |
| Remove the default or change the ID to xs:string while keeping the unbounded reference | Compile Unsupported at the element-reference occurrence guard |
| Bound the reference to two and remove the default | Compile Valid. Distinct or omitted IDs validate. Duplicate supplied IDs and malformed ID text are invalid |
| Bound the reference to two and retain the ID default | Compile Unsupported at the identity-containing constraint guard |
| Bound the reference to two and substitute an xs:string default | Compile Valid, then assessment Unsupported on omission |

There are two independent compile blockers in the original fixture and a separate assessment boundary for omitted child defaults. First qualify the unbounded reference to the original simple-content child shape with the default removed, preserving the original global declaration, order and capacity limits. Then qualify the directly declared ID default on that child so it participates in the existing validation-root ID table under the original owner. Replay both originals, including the collision with a supplied ID and the collision between two omitted defaults. [XSD 1.1 Structures, validation-root ID and IDREF rules](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-id)
