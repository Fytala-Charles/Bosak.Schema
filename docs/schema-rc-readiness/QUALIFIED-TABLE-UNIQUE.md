# Qualified named-table uniqueness candidate

The original W3C idL004 fixture now validates through both native facades in the isolated candidate. The gap-focused replay reaches 57 of 79 matches, up from 56 at the idG009 source checkpoint. Only idL004 changes. All 748 earlier outcomes are preserved, with 747 matches.

The bounded profile admits one root unique constraint over a repeated named global table. The owner and the sole built-in string row are namespace-qualified. A direct or descendant owner selector binds the same table in this topology. The field accepts a qualified child name with or without the explicit child axis. Duplicate string values and multiple selected rows per owner are Invalid. Whitespace remains significant. The established shared budget allows at most sixteen owners and sixteen total rows.

This candidate uses the dated [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.11.2, 3.11.4, 3.11.6.2 and 3.11.6.3. The original fixture is pinned at [W3C xsdtests revision 7bc3365](https://github.com/w3c/xsdtests/tree/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/identityConstraint). The profile excludes wider XPath selections, XPath default namespaces, other table shapes, general schema ID processing and PSVI identity tables.

Thirteen permanent consumer tests cover both native facades through direct and catalog compilation. They verify the accepted path spellings, expanded-name binding, refusal of unsupported paths and XPath defaults, ordinal uniqueness, field cardinality, required row validation and both occurrence limits.

The candidate is based on accepted main at `2e2e795b41f191c1cd4d5935121ddb4e559eefb6`. The merge of PR #182 preserves the exact tested prerequisite tree `152b4bf4bd6ce05c1626676c5b2ede4d9df72b5d`.

The complete Release suite passed 33,120 tests (2,412 internal and 30,708 public-consumer). Repository documentation validation also passed.
