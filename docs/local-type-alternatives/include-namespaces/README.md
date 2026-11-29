# Included schema namespace prefixes

The isolated single-include profile permits extra prefixes declared by the included schema root. Assembly copies those bindings onto the included components, preserving their original context for conditional type tables. Every binding declared by the catalog root must also be present with the same value on the included root. Default namespace declarations must match.

The authored controls assess the sequence from either document with an included-only prefix. They also check refusal when the catalog root introduces a conflicting prefix or one missing from the included root.

A separate authored catalog uses a prefix declared only on the included root to resolve the declared and selected type QNames. Both facades assess it successfully and export equivalent XML. [Request](QUALIFIED-REQUEST.json) · [Baseline](QUALIFIED-BASELINE.json) · [Results](QUALIFIED-RESULTS.json)

[Experimental adoption](ADOPTION.json) · [Single-include baseline](../single-include/README.md) · [Qualification](QUALIFICATION.json)
