# Independent sibling includes alongside direct imports

The experimental mixed catalog supports multiple same-namespace includes alongside direct foreign simple-type imports. Each supplied dependency must be referenced once directly from the root. Each included schema contributes only named restrictions of `xs:integer` with inclusive bounds. The original local declarations and complex alternatives remain in the root.

The authored cases assess a catalog with two included schemas and a foreign simple-type import. Both facades enforce a bound from the second included schema and refuse its attempt to use a type imported only by the root.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
