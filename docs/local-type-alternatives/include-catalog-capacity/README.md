# Conditional type tables at the closed catalog limit

The bounded conditional catalog uses the assembler’s existing eight-document limit for same-namespace include trees. The supplied catalog must contain exactly the reachable documents, and there must be one active include edge per nonroot document. Each component retains its original namespace bindings.

The authored trials exercise an eight-document tree with both nested and sibling includes, a nine-document tree, and an eight-document catalog with one unreachable entry. The Release control also reaches the document limit before checking refusal at nine documents.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
