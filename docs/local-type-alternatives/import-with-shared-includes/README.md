# Shared and cyclic includes alongside direct imports

The bounded mixed catalog assembles an original same-namespace include once when it is reached by shared paths, repeated directives or a cycle. Included schemas contribute only named restrictions of `xs:integer` with inclusive bounds. Each foreign simple-type library remains a leaf reached by exactly one direct import from the root.

The authored controls cover a shared include, equivalent repeated includes, a same-namespace cycle and a duplicate foreign import. Both catalog facades pass the include cases and continue to refuse the duplicate foreign import.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
