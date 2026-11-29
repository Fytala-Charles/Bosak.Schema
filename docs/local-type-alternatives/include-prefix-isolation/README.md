# Catalog-root-only prefixes across a single include

The bounded single-include profile keeps catalog-root-only prefixes on the original root components. Included components therefore resolve QNames using their own source bindings. The two schema roots must have matching default namespace declarations. When a catalog-root-only prefix must be isolated, the assembled wrapper uses a shared XML Schema namespace binding.

Both catalog facades compile and assess the authored catalog where an original root component references a type through a catalog-root-only prefix. Both facades return Unsupported when an alternative in the included schema attempts to use that undeclared prefix.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
