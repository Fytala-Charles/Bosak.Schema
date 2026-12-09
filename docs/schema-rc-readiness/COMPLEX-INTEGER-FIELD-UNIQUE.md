# Integer simple-content uniqueness experiment

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.2.2, 3.4.2, 3.11.4 and 3.11.6.2–3.11.6.3. The two original unique001 cases use W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

This experiment admits one local root unique over repeated anonymous owners. Each owner has exactly one required anonymous element with xs:integer simple content and one optional unqualified implicit-anySimpleType attribute. The selector and field are direct local names. The uniqueness check compares the original field's captured integer value independently of the attribute. The existing nested representation ceiling allows sixteen owners. General XPath, other simple-content layouts, general attribute extension support and PSVI identity tables are outside this slice.

The candidate is based on accepted main at `a0f62503c3532ef713b7423bdff99580b666a1e9`. PR #187 preserved the tested prerequisite tree `60c1340f2a2b8faf8dd6418c9b47c942671eed30`. Both native facades reject unique001.n1.xml and validate unique001.v1.xml. The frozen gap sample reaches 64 of 79 matches, with only those two outcomes changing. The earlier cohort stays at 747 of 748 with every outcome preserved.

Twenty-six direct/catalog controls verify exact integer equality across lexical forms, independent attribute values, optional and undeclared attributes, required field validation, supported paths and occurrence limits. A public readback on the valid original verifies both integer values at the original element paths, the descendant attribute values, and unchanged XML export.

The complete Release suite passed all 33,171 existing tests (2,412 internal and 30,759 public-consumer). Repository documentation validation also passed.

Thirteen permanent consumer tests cover both native facades. They verify exact integer equality independently of attribute values, optional and undeclared attributes, required field validation, supported paths and occurrence limits. A readback test verifies the integer and attribute values at their original paths and compares parsed exported XML.

The Release suite with the permanent tests passed all 33,184 tests (2,412 internal and 30,772 public-consumer), and documentation validation passed. On accepted main, a fresh zero-warning build and all thirteen focused tests passed. Both frozen replay outputs were byte-identical.
