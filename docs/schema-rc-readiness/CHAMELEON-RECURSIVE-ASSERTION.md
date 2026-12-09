# Chameleon recursive child-path assertion

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.13 (assertion namespace context and satisfaction), 4.2.3 and Appendix F.1 (chameleon inclusion). The original assert020 closure is pinned at W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

The experiment admits a single projected global element with optional repeated references to itself and one unprefixed three-step child-path emptiness assertion resolved with the effective target default. Its document root contains only optional repeated references to that declaration. Preserve original declaration and owner paths. Evaluate the child-path assertion on original expanded names, and bound total recursive elements independently at sixteen. Multiple assertion expressions, other paths, and wider recursive schemas are outside this slice.

The candidate is based on accepted main at `867d7394612c37c7a405d98bc28b88f4d29ebbb7`. PR #192 preserved the tested prerequisite tree `8ac4be2537e11b36f1bc2103a26527ae6577c956`. Both facades reject assert020.n1.xml and validate assert020.v1.xml. The frozen gap sample reaches 71 of 79 matches, with only those two outcomes changing. The earlier cohort stays at 747 of 748 with every outcome preserved.

Fourteen controls cover branched trees, missing or malformed content, wrong names and namespaces, the four-level assertion witness, independent total-node limits, direct assessment at the projected root, and unsupported XPath defaults and paths. Readback confirms the projected source origin and equivalent parsed XML export. The native diagnostic confirms that the invalid original reaches the assertion failure.

The complete Release suite passed all 33,236 existing tests (2,412 internal and 30,824 public-consumer). Repository documentation validation also passed.

Thirteen permanent consumer tests cover both native facades. They verify the three-step failure, branch and namespace handling, the node budget under each document root, refusal of unsupported XPath defaults and paths, and equivalent XML export.

The full Release suite passed all 33,249 tests (2,412 internal and 30,837 public-consumer). Qualification on accepted main built with zero warnings and errors, passed all 25 focused tests, and reproduced both frozen replay reports byte for byte.
