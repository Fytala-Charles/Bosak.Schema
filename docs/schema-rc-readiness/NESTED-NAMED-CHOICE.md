# Named leaf choice inside a local sequence

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.3.4, 3.8.4.1.1 and 3.8.4.1.2, and 3.9.4 for element, sequence, choice, and particle validation. The particlesDa001 fixture closure is pinned at W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

The first candidate admits a required singleton qualified local element governed by a named required singleton choice. The choice has two to eight required singleton qualified direct anyType leaf alternatives in the same namespace. The candidate reuses choice validation and preserves the local owner and named governing type. Application attributes, nested leaf content, instance type overrides, and foreign declaration projection require separate qualification.

The reciprocal catalog stage uses sections 4.2.6 and 3.17.6.2 for import and expanded-name lookup, section 3.4.4.2 for attributes, and sections 3.10.2 to 3.10.4 for lax wildcards at the same pin. The qualified two-document cycle may project an element governed by the entry choice, an attribute-only global with bounded optional string and int uses, and a distinct imported choice type whose only particle is one lax wildcard in its source namespace. The projection preserves both namespace-qualified type names and the original element namespaces. General import graphs and instance type selection are outside this stage.

Both native facades compile the unchanged particlesDa001 closure and reject its unchanged instance. The frozen gap-focused replay reaches 77 of 79 against accepted main at 08176216. Only the original particlesDa001 row changes. The earlier cohort remains 747 of 748 and reproduces byte for byte.

Both facades match 16 nested-choice and 19 reciprocal-catalog controls. The latter cover the original rejection, a valid entry-namespace branch, direct alias and attribute-only roots, known and unknown lax children, and refusal of broader import shapes. Fourteen permanent public-consumer tests also cover the qualified owner, distinct import behavior, and equivalent XML export.

The final two cases in the frozen gap-focused sample are the valid and invalid idc006.nogen instances.

Native readback confirmed two distinct types named A, the foreign alias bound to the entry type, unqualified attributes on the foreign record, and the original choice leaf's governing facts. The original instance failed specifically because no choice alternative matched its expanded name.

The final candidate passed all 33,282 Release tests, including 2,412 internal and 30,870 public-consumer tests, with zero failures or skips. Documentation validation and Git whitespace checks passed.
