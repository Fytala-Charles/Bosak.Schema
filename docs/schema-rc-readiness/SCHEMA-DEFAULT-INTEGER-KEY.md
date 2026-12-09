# Schema-default namespace integer key

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.11.2–3.11.4, 3.11.6.2–3.11.6.3 and 3.13 (XPath expression namespace context). The original id051 schema and two instances are pinned to W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

The experiment accepts a root key with one direct unprefixed owner selector and one direct unprefixed integer field, when a literal schema XPath default namespace equals the target namespace. The owner is a repeated named sequence containing a required string, required key integer, and optional trailing integer. Compare exact integer values using the captured key declaration, and enforce the existing static expanded representation budget of up to five owners for this shape. Other XPath defaults, field paths and repeated sequence shapes are outside this experiment.

The candidate is based on accepted main at `b5d179748d2fa4e46bb46847f70b00a0589bc460`. PR #185 preserved the tested prerequisite tree `dd00f481c46a0d404d0dbaf8c411f261da3af74e`. Both native facades reject the original id051.n01.xml and validate id051.v01.xml. The frozen gap sample reaches 61 of 79 matches, with only those two outcomes changing. The earlier cohort stays at 747 of 748 with every outcome preserved.

Sixteen direct/catalog boundary controls pass through both facades. They cover interleaved optional managers, exact integer equivalence across lexical forms, missing required fields, five and six owners, a different XPath namespace, and incorrect selector and field names.

The complete Release suite passed all 33,148 existing tests (2,412 internal and 30,736 public-consumer). Repository documentation validation also passed.

Eight permanent consumer tests cover both native facades through direct and catalog compilation. They verify the schema XPath default against a different XML default namespace, exact integer equality with optional manager rows, missing required children, wrong path bindings, and the five-owner bound.

The Release suite with the permanent tests passed all 33,156 tests (2,412 internal and 30,744 public-consumer). Repository documentation validation passed.

The prospective merge of PR #185 against current remote main reproduces the tested prerequisite tree `dd00f481c46a0d404d0dbaf8c411f261da3af74e`. A separate replay rerun reproduced both qualified outputs byte for byte.

After moving onto accepted main, a fresh zero-warning Release build and all eight focused tests passed. Both frozen replay outputs were byte-identical to the qualified candidate.
