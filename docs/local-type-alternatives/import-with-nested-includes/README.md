# Nested independent includes alongside direct imports

The bounded mixed catalog allows independent same-namespace includes to be nested alongside foreign simple-type imports. Every foreign library remains a leaf reached by a direct import from the root. Included declarations remain named restrictions of `xs:integer` with inclusive bounds. Every supplied document is reachable, with one active edge per nonroot document.

The authored catalog resolves a nested relative include and enforces its bound after conditional type selection. Moving a foreign import from the root to an included schema exercises the refusal boundary.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
