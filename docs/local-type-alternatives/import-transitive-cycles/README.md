# Document cycles in transitive integer catalogs

The bounded transitive integer profile accepts cycles in import directives. The catalog assembler visits each original source once. The existing resolver independently refuses circular simple-type derivations. Each source retains its direct-import visibility and the existing catalog limits apply.

The authored controls assess a cyclic import graph, enforce an inherited bound, and then make the type bases circular to exercise the resolver’s refusal.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
