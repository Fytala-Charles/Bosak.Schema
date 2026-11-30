# Default namespaces across a single include

The bounded conditional type catalog preserves the original default namespace for each document in a single same-namespace include. When the defaults differ, the assembled wrapper uses a shared explicit XML Schema prefix and leaves the original default declarations on their components.

The authored cases cover distinct nonempty defaults, an absent included default and a bare type reference that would succeed only if it incorrectly inherited the catalog-root default. The Release controls also cover an explicitly empty included default.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
