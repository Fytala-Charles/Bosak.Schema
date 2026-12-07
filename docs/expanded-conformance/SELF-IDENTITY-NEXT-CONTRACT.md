# Self-selecting identity constraints on separate global elements

The pinned W3C name00504m1 and name00504m3 schemas each declare a bare root and two separate implicit-anyType globals. The first schema assigns a key to each global and the second assigns a unique constraint. In both schemas, the selector and the sole field are the self step. Both original instances use the bare root.

Both facades agree on all 56 observations across the two originals and 26 authored controls. All catalogs assemble. The unchanged originals, the variants with only one constraint owner and every direct-owner instance with its constraint retained stop at compilation with "Unexpected schema child structure." Removing both constraints allows both the bare root and direct text-only owner instances to validate and export equivalent XML. [Probe requests](SELF-IDENTITY-PROBE-REQUEST.json) [Probe results](SELF-IDENTITY-PROBE-RESULTS.json)

| Direct-owner instance with the original constraint | Expected after implementation | Current result |
| --- | --- | --- |
| Implicit anyType with supplied text | Invalid field type | Compile Unsupported |
| Implicit anyType with empty content | Invalid field type | Compile Unsupported |
| Built-in string override with supplied text | Valid | Compile Unsupported |
| Built-in string override with empty content | Valid | Compile Unsupported |

XSD 1.1 Structures sections 3.3.4.3 and 3.11.4 apply each constraint to its declaring element. A self field on an assessed element requires a simple governing type or a complex type with simple content. Selecting the implicit anyType owner itself violates that field rule even for unique. A successful xs:string override supplies one qualified value, including the empty string. These direct-owner expectations are authored controls, while the two unchanged fixtures preserve the original upstream expectations. [XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The next implementation should bind a single self-selecting key or unique to its original global declaration, assess it against the effective governing type when the owner is used, and qualify the validation-root path through both the anyType and scalar-override assessment branches. Include a control for a constrained owner encountered below the validation root, with an explicit refusal if that route remains outside the slice. Replay both original fixtures and the direct-owner controls before recording admissions.
