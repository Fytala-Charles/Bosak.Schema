# Fixed value application on an empty optional mixed root

Adopts XSD 1.1 Structures sections 3.3.4.3 clause 5.1 and 3.3.5.5 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). On an empty, non-nilled instance of the already qualified optional mixed root, the assessed value comes from the fixed declaration. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native facades expose the schema-supplied value as the mixed root's existing untypedAtomic value, with the original declaration, governing type and captured node. An internal fact records schema-supplied provenance. Facade export appends the value to a detached copy of the root after any original comments or processing instructions. The captured tree and its node identities are preserved. Other value-constraint shapes retain their existing application boundaries.

The original isDefault076.v now validates through both facades at W3C fixture revision 7bc3365c652a322f3d762021b3879eb92dae7e30. Reopening its export returns abc as supplied text. Regression coverage verifies markup preservation, original-node identity, empty CDATA and retry after a bounded export failure. The original fixture is the only changed outcome in the 748-case replay, which reaches 747 matches with retained catalogs. [Replay results](OPTIONAL-MIXED-FIXED-APPLICATION-REPLAY.json)

The remaining frozen refusal is anyURI_a002_1337.v, tracked in the existing notation expectation review. The next step is a prerelease readiness pass against the published beta.8 package, including package-only consumer verification and a conformance delta. [Earlier notation review](../catalog-dependency-recovery/CURRENT-GAP-REVIEW.md)

All 32,818 Release tests passed (2,376 internal and 30,442 public consumer).
