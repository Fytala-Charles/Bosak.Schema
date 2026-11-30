# Repeated imports in transitive integer catalogs

Equivalent repeated import directives can resolve to one original integer-base library within an acyclic transitive catalog. Each directive still resolves its own location and checks the expected target namespace before the assembler reuses the document. The transitive profile remains import-only and preserves source-local namespace visibility.

The authored controls use equivalent relative URIs in one intermediate library. They also cover a mismatched namespace, a missing location and a cycle in a graph that contains repeated directives.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
