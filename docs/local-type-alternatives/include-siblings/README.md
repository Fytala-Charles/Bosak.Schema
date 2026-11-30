# Conditional type tables across sibling includes

Both catalog facades support the existing bounded conditional tables when the root directly includes two same-namespace schemas. The catalog contains exactly three reachable documents and two active include edges. A repeated include through an equivalent URI exceeds that edge count. Each component retains the namespace bindings of its original document.

The Release control locates the sequence and its named alternative types in different included documents. The authored replay exercises sibling roots with different namespace declarations and repeats an include with a relative URI that resolves to an already visited document.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
