# Leading element before a named strict wildcard

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.4.6.4, 3.8.4.2, and 3.10.2.1 to 3.10.4 for complex restriction, sequence validation, and wildcard mapping and validation. The original particlesR016 closure is pinned at W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

The first slice admits a required local implicit-anyType particle before a strict singleton wildcard. The named restriction retains the leading particle's expanded name, governing type and occurrence interval. A required or optional singleton reference can replace the wildcard if its namespace and interval are allowed. The controls use a same-namespace global reference and a direct sequence in the restriction. The original singleton choice wrapper and no-namespace import were evaluated in separate control runs.

The singleton choice control uses sections 3.8.4 and 3.9.4 at the same specification pin. A choice with one referenced element and group bounds of exactly one preserves that element's own occurrence interval. The experiment retains the original reference and the required leading particle and refuses wider wrapper shapes.

The no-namespace import uses sections 4.2.6 and 3.17.6.2 at the same specification pin. It requires a named entry schema, one explicit catalog location on an import without a namespace attribute, and a two-document closure. The imported source must declare exactly the referenced bare global element and no target namespace. The reference keeps its absent namespace and its own declaration identity.

Both native facades validate the unchanged particlesR016 schema closure and instance. The frozen gap-focused replay reaches 76 of 79 against PR #194 at ea57d80d, with only particlesR016 changing. The 747 of 748 earlier cohort reproduces byte for byte.

Both facades match 16 leading-particle controls, five wrapper controls, and 14 import controls. Native readback verifies the original sequence order, absent namespaces, original imported global, named base, and assessed governing type. Eleven permanent consumer tests cover both facades and verify instance order and cardinality, name collisions, direct root selection, refusal of larger imported schemas, and equivalent XML export.

The remaining gaps in the frozen gap-focused sample are particlesDa001 and the valid and invalid idc006.nogen instances.

The final candidate passed all 33,268 Release tests, including 2,412 internal and 30,856 public-consumer tests, with zero failures or skips. Documentation validation and Git whitespace checks passed.

PR #194 passed hosted CI and merged as 0d91eb0eac467ea1f5503f35b0cd7378456f4a07. The accepted tree matches the reviewed prerequisite exactly. Qualification on that base built with zero warnings or errors, passed all 19 focused tests, and reproduced both frozen replay reports byte for byte.
