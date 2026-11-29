# Shared prefix bindings across a single include

The bounded single-include profile permits a shared prefix to resolve to different namespace URIs in the two documents. The included components retain the included document’s binding, so declared and alternative type QNames resolve in their original context. The included root must declare every prefixed binding present on the catalog root. The default namespace declarations must match.

The authored catalog gives the shared prefix different values and uses it to resolve the declared and selected types in the included sequence. Both facades compile and assess it as Valid and export equivalent XML. The prior candidate refuses both trials.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
