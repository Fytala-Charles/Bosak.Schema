# Strict repeated catalog choice experiment

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.8.4 (model-group validation), 3.10.1 and 3.10.4 (strict wildcard assessment), and 4.2.3 (inclusion). The schC3 and schC4 fixture closures are pinned at W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

The experiment accepts include ID metadata on the strict-choice catalog route, the explicit sequence default minimum on the two admitted named types, and one nonempty repeated strict wildcard choice over their global declarations. The children are resolved by expanded name in the assembled catalog and validated in input order. Each admitted declaration has one required int and one required boolean child and no application attributes. The existing sixteen-scalar budget limits the wildcard to eight children. Recursive wildcard matches, instance type overrides and other complex catalogs remain outside this bounded profile.

The candidate is based on accepted main at `75cc453b3faa86b2afb1be49604685e6f1a53972`. PR #188 preserved the tested prerequisite tree `1299f1a63beb32d210f0dd77d090381530e94c4b`. Both facades validate the original schemas and instances. The frozen gap sample reaches 66 of 79 matches, with only schC3 and schC4 changing. The earlier cohort stays at 747 of 748 with every outcome preserved.

Twenty-six controls cover both namespace configurations, strict declaration lookup, content validation, child order, repeated choices, the eight-child budget and include ID validation. Public readback confirms original child paths, typed integer and boolean values in physical order, and equivalent exported XML.

The initial full run found six failures for the existing include-metadata control. Scoping include-ID admission to the strict-choice source restored the prior refusal. The revised gap, earlier and boundary replay outputs are byte-identical.

The corrected Release suite passed all 33,184 existing tests (2,412 internal and 30,772 public-consumer), including all six presentations of the include-metadata control. Documentation validation passed.

Fifteen permanent consumer tests cover both native facades, both catalog namespace configurations, declaration lookup, content validation, invalid include IDs and the eight-child ceiling. The readback controls verify original child paths, typed values in document order and equivalent XML export.

The Release suite with the permanent tests passed all 33,199 tests (2,412 internal and 30,787 public-consumer), and documentation validation passed. A fresh replay build on accepted main reproduced both frozen results byte for byte.
