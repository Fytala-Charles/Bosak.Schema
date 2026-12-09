# Standalone local table tuple uniqueness candidate

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.11.2–3.11.4 and 3.11.6.2–3.11.6.3. The original fixture is idF021 in W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Admit a single root unique over the existing bounded no-namespace table with an anonymous global owner, one required repeated built-in string row, and one optional built-in string attribute. A direct or descendant owner name selects the same nodes in this topology. The two ordered fields are the direct row and owner attribute. Compare complete tuples by ordinal string value. Ignore incomplete tuples for uniqueness, while treating multiple field matches as Invalid even when the attribute is absent. Preserve the existing key and same-tuple keyref requirements and the sixteen-owner and sixteen-total-row ceilings. Other field layouts, XPath defaults and general PSVI identity tables are outside this slice.

The isolated candidate is based on accepted main at `dc9cb48f19e3ca63a64bf7d7026614301255e9ca`. PR #183 preserved the exact prerequisite tree `898b604d7ab1800e9e720c5fc7194dc572916dd4` used for qualification. It validates the original idF021 and raises the frozen gap-focused replay from 57 to 58 matches in 79 cases. Only idF021 changes. The earlier cohort stays at 747 matches in 748 cases, with every outcome preserved.

Twenty-six targeted direct and catalog controls pass through both facades. They cover complete and incomplete tuples, empty and missing attributes, duplicate tuples, significant whitespace, multiple selected rows, namespace/path guardrails and the table capacity.

The complete Release suite passed 33,120 tests (2,412 internal and 30,708 public-consumer), and documentation validation passed. The Release build also passed again after moving onto accepted main.

Sixteen permanent consumer tests cover both native facades through direct and catalog compilation. They verify complete and incomplete tuples, empty and missing attributes, duplicate complete tuples, ordinal whitespace-sensitive comparison, field cardinality, name binding and the shared owner and row limits. Both frozen replay results are byte-identical after rebuilding on accepted main.

The final Release suite passed 33,136 tests (2,412 internal and 30,724 public-consumer), including all sixteen permanent additions. Repository documentation validation passed.
