# Patterned named string types on undeclared validation roots

Adopts XSD 1.1 Structures sections 3.3.4.1, 3.3.4.4, 3.3.4.6 and 5.2 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). The instance-specified type can govern validation of the root when the schema supplies no governing element declaration. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile admits closed type-only schemas containing named string restrictions and requires a recognized schema-defined xsi:type at the validation root. General lax fallback, built-in xsi:type selection on undeclared roots, instance nil, and other content families remain outside this slice. An unknown type name in the closed schema is invalid. The resulting assessment keeps the original element name, named type and string value with no governing declaration.

Both original ST_targetNS00101m instances now match through both facades at W3C fixture revision 7bc3365c652a322f3d762021b3879eb92dae7e30. The declared-root controls retain their outcomes, and the explicit anyType override control remains unsupported. In 150 frozen pilot and expanded-cohort observations, only four cases changed. The original matching and mismatching pair and the ST_targetNS00201m1_p and ST_name00401m1_p positives now match their catalog expectations. [Probe and frozen replay](TYPE-ONLY-PATTERN-REPLAY.json)

Refresh the remaining conformance gap inventory using the closed catalogs. The frozen single-schema runner still reports compilation refusals that earlier catalog integration work resolved with the original dependencies.

All 32,802 Release tests passed (2,373 internal and 30,429 public consumer). The internal provenance test checks that the original named type governs the string value and that the root has no declaration.
