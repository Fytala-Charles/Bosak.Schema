# Repeated directives in conditional include catalogs

Two include directives in the same source can resolve to one canonical catalog URI. The assembler reuses the original document and its components, including the named type used by a conditional alternative. Active traversal still detects a cycle, and the supplied catalog contains one entry per canonical URI.

The authored replay uses two spellings of the same relative location and rechecks a shared-document case and a separate cycle. The Release control also tests a self-include alongside an equivalent repeated directive.

[Experimental adoption](ADOPTION.json) · [Reused request](../include-shared-document/REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
