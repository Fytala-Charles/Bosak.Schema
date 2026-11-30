# Cycles in conditional include catalogs

The bounded conditional include profile accepts self-includes and same-namespace multi-document cycles. The visited set assembles each original document once. XSD 1.1 permits include cycles and defines their component set by omitting the edge that closes the cycle. [XSD 1.1 Structures §4.2.3](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#src-include)

Both catalog facades assess the authored self-include and multi-document cycle. A missing catalog location still returns Unsupported, even when other edges in the graph form a cycle.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
