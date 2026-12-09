# Foreign selector on a bounded qualified table

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.11.2–3.11.4 and 3.11.6.2–3.11.6.3. The original idF023 fixture is from W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

The experiment admits the fixture's qualified global table owner with an anonymous complex type, its required unqualified repeated string row, and one optional unqualified string attribute. A bound foreign selector with the owner's local name selects no nodes: the only descendants are the qualified owner and its unqualified string children. Reuse the standalone unique evaluator and the established sixteen-owner and sixteen-total-row ceilings. The experiment requires a single unqualified row field and treats an unbound selector prefix as invalid. Other selectors on this new table shape, XPath defaults and general identity path evaluation are outside this slice.

The candidate is based on accepted main at `0737800095c416364ead803d15f7d7fc6c711a01`. PR #184 preserved the tested prerequisite tree `4db3ccdd1581cc7d7d6b928c4c815be3ad42023b`. Both native facades validate the original idF023. The frozen gap sample reaches 59 of 79 matches, with only idF023 changing. The earlier cohort remains at 747 of 748 matches and preserves every outcome.

Twenty-four controls cover direct and catalog compilation, repeated row text, multiple rows under an unselected owner, required and unqualified rows, owner and row ceilings, unresolved prefixes, unsupported paths and XPath defaults.

The complete Release suite passed all 33,136 existing tests (2,412 internal and 30,724 public-consumer). Repository documentation validation also passed.

Twelve permanent consumer tests cover both native facades through direct and catalog compilation. They verify empty selection, required and unqualified row validation, supported namespace bindings and paths, and both occurrence limits. A fresh build on accepted main reproduced both frozen replay outputs byte for byte.

The final Release suite passed 33,148 tests (2,412 internal and 30,736 public-consumer), including all twelve permanent additions. Repository documentation validation passed.
