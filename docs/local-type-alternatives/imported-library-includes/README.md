# Includes within imported simple-type libraries

The bounded conditional catalog supports same-namespace includes inside a directly imported foreign simple-type library. Simple types in the included document retain their original namespace. Every import directive still originates at the catalog root, and the existing catalog and component limits apply.

The authored controls resolve a relative include beneath an imported library and apply the included integer restriction to an instance attribute. They also exercise a mismatched target namespace and an indirect import.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
