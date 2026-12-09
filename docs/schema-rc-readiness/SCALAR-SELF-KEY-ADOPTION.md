# Scalar self-key and table keyref in idL053 and idL055

## Implementation adoption

Use sections 3.8, 3.9.4.2, 3.11.2 through 3.11.4 and 3.11.6 of the immutable 5 April 2012 XSD 1.1 Structures Recommendation. A bare root sequence admits an unbounded global reference to a closed named string table, followed by one unbounded local string key particle. Table owners have one unbounded local string row particle and an optional unqualified string attribute. Owners, rows and keys are in the same nonempty namespace. The schema preserves all three maxima. Assessment shares the sixteen-scalar budget across rows and keys and permits up to sixteen table owners.

The key selects the local string particle and reads the selected element itself. Its same-root keyref selects the table owner and reads a single direct or descendant name step. Under the admitted grammar, either path reaches only the original row declaration. Multiple matching rows, duplicate keys and unresolved references are Invalid. String comparison preserves whitespace. Instance type overrides on selected fields and XPath default-namespace overrides remain outside this slice.

[Specification](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Verification

The unchanged idL053 and idL055 catalogs compile and their instances assess Valid through both facades. They are the only outcome changes in the 79-case gap-focused replay. Eight additional controls verify direct and descendant references, preserved string whitespace, duplicate keys, missing references, multiple field matches, and the shared scalar budget.

[Package replay and exact identities](BETA10-LOCAL-QUALIFICATION.json)
