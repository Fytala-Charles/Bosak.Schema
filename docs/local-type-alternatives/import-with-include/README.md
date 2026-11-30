# A bounded include alongside direct simple-type imports

The experimental conditional catalog accepts one direct same-namespace include alongside direct foreign simple-type imports. The included document contributes named restrictions of `xs:integer` with minimum or maximum inclusive bounds. The original local declarations and their named complex alternatives remain in the root.

The authored cases apply an included integer bound and an imported integer bound in the same assessment. They also verify that an included restriction cannot use a foreign type available only through the catalog root’s import.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
