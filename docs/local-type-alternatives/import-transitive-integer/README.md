# A transitive foreign integer base in conditional catalogs

The bounded conditional catalog supports a three-document import chain. The root imports an intermediate library that derives inclusive integer restrictions from a terminal library. The terminal library uses `xs:integer` as its base. The root leaves the terminal namespace unbound, so its original namespace declarations cannot refer to the indirectly imported base.

The authored controls assess valid content, reject an attribute that violates an inherited bound, and refuse a root reference to the indirectly imported type.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
