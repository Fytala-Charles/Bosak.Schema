# Closed import of foreign attribute groups

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.2.2, 3.6.2.1, 3.6.2.2 and 4.2.6 govern local attribute qualification, named group definitions and references, and imports. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native closed catalog imports nonempty named groups of direct typed attribute declarations. The private projection carries the group's original namespace and materializes its declaring document's attribute form where no override was written. Foreign attribute references, group nesting, value constraints, wildcards, chameleon groups and schema-default application remain outside this slice.

The 24-row open205 diagnostic replay shows that the catalog assembles and compiles through both facades after removing only the root defaultAttributes declaration. The unchanged catalog still stops at assembly, and both instances under the diagnostic variant still report Unsupported at assessment. The positive original applies the foreign group's attributes to the local aType owner. The negative original also supplies them on the foreign bType owner, which has no schema default. Preserve that source-local distinction in the next slice. [Diagnostic replay](OPEN205-DIAGNOSTIC.json)

An additional control adds an explicit reference to the imported group on aType after removing the schema default. Both facades accept the original positive instance and export equivalent XML. Both report Unsupported on the original negative instance, which supplies the attributes on bType. The next acceptance gate must require Invalid for that negative instance.

## Verification

All 31,945 Release tests passed (2,333 internal and 29,612 public). The new controls verify group-name collisions, qualified source defaults, explicit unqualified overrides, typed values, round-tripping and required-attribute rejection through both facades. All 756 conformance and beta-scope replay observations matched the baseline. [Replay summary](REPLAY-SUMMARY.json)
