# Identity-constraint package qualification

A fresh local unsigned 0.56.0-beta.8 package was built from source commit 88b998f9d7cfab6ae62407dc93529974f8c8f14e. The baseline is the official NuGet repository-signed 0.56.0-beta.7 archive, verified against the publication receipt. The candidate retains all 55 exported types, 663 declared public member signatures, and nine previously verified signed Core 1.86.0 dependency archives. [Package qualification receipt](DUAL-ROOT-KEYREF-PACKAGE-QUALIFICATION.json) [Published beta.7 receipt](../schema-056-beta7-readiness/PUBLICATION.json)

All 30,262 package-only consumer tests passed. The candidate retains all 30,010 published beta.7 test cases and adds 252. Catalog comparison reconciles the known literal and escaped encodings of one non-BMP digit in a test display name. The consumer restored the package without project references, and the assembly it loaded matches the candidate package entry.

The exact package DLL reproduces the source candidate on all 806 frozen observations. Against signed beta.7, the only frozen outcome changes are the two expected xs:unique admissions. In the complete pinned identity-constraint set, signed beta.7 refused all 13 fixtures during compilation. The candidate matches all 13 expected outcomes through both assessment facades. [Pinned test metadata](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmMeta/xpathDefaultNSonKeyKeyRefUnique.testSet)

## Next conformance gap

The expanded structural inventory still records MS-IdentityConstraint2006-07-15/idZ008/idZ008.i as Unsupported. Its key is scoped to an ancestor and its keyref to a nested element. Both facades reject the original, an equal-value control and the key-only variant while compiling the inline complex declaration. Removing both constraints reaches the existing nested representation ceiling, so the first prerequisite is to qualify the unchanged constraint-free structure and its implicit anyType leaves under explicit depth and state bounds. Then qualify key scope and cross-scope reference lookup using the negative original and equal-value control. [Local fixture](../expanded-conformance/upstream/msData/identityConstraint/idZ008.xsd) [Probe input](NESTED-KEYREF-PROBE-REQUEST.json)

The beta.8 archive is a local preview.
