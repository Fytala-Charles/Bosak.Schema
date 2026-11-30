# Foreign simple types in a conditional catalog

The experimental profile accepts one direct import in a two-document closed catalog. The imported schema contributes named simple types only. The original local declarations and their named complex alternatives belong to the root document. Each schema's namespace bindings are preserved when the catalog is assembled.

The authored trials import an integer restriction for the attribute used by a type selector. A raw value of `02` uses the fallback and passes the imported restriction. A value of `3` also uses the fallback and fails the imported restriction. Adding a foreign complex type keeps the catalog outside the conditional profile.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
