# Two foreign simple-type imports in a conditional catalog

The experimental profile accepts up to two direct foreign simple-type imports. Every supplied schema must be reachable and every composition directive must import a distinct document directly from the catalog root. The original local declarations and their named complex alternatives remain in the root.

The authored case imports two named integer restrictions with the same local name in different namespaces. The instance exercises the selector and fallback, with both imported restrictions applied to their own attributes. The refusal controls exercise an invalid second attribute and a transitive import.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
