# Branching foreign integer import trees

The bounded conditional catalog supports branching foreign integer import trees within the eight-document limit. Each document has a distinct target namespace. Every supplied document is reachable, and the import graph has one active edge per nonroot document. Foreign declarations remain named integer restrictions with inclusive bounds.

The authored controls branch from an intermediate library and exercise bounds inherited from its imported schemas. They also check that one branch cannot bind another branch’s namespace without a direct import. The Release control separately branches from the catalog root.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
