# Recovered catalog gap review

At source commit `badcaee2`, both native facades match 10 of the 11 original instance expectations when given the recovered catalogs. The one remaining refusal is `anyURI_a002_1337.v`. The W3C inputs are pinned at xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. [Recovered fixture sources](LICENSING.md) [Probe input](CURRENT-GAP-PROBE-REQUEST.json) [22 facade observations](CURRENT-GAP-PROBE-RESULTS.json)

| Case or control | Result through both facades |
| --- | --- |
| `ctE018` and `ctE019`, root-only | Compilation is Unsupported because the included complex type is absent. |
| `ctE018` and `ctE019`, recovered catalog | The unchanged instances validate and preserve equivalent XML. |
| `anyURI_a002_1337.v`, unchanged | Catalog assembly succeeds. Compilation is Unsupported at the notation public identifier. |
| Replace the notation public identifier with ASCII, retain just the system identifier, or remove the unused notation | The original instance validates. |
| Retain just the system identifier and use a value outside the enumeration | Instance assessment is Invalid. |
| Remove the unresolved location directives alone | The notation public identifier still blocks compilation. |

XSD 1.1 Structures §§3.14.1 and 3.14.6 constrain the notation component’s public identifier to the XML public identifier repertoire. The source fixture uses Japanese characters outside the XML `PubidChar` production. The schema-for-schemas representation uses a token, while the component rule imposes the additional repertoire constraint. The positive catalog label and the normative component requirement therefore appear to disagree. Retain the original label and observed Unsupported result in the replay. A bounded schema-invalid classification would require separate review of the public outcome contract. [XSD 1.1 Structures §3.14](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cNotation_Declarations) [XML 1.0 §2.3](https://www.w3.org/TR/REC-xml/#sec-common-syn)

The next implementation candidate should come from the remaining pinned datatype or structural refusals with a specification-backed expected outcome. Keep this catalog case available for upstream expectation review.
