# Combined uniqueness qualification against signed beta.7

The unsigned local `0.56.0-beta.8` preview packages source commit `427a32df`. The comparison uses the NuGet repository-signed `0.56.0-beta.7` package whose archive hash matches the publication receipt. The preview retains all 55 exported types, 663 declared public member rows and nine signed Core 1.86.0 dependency archives. [Published package receipt](../schema-056-beta7-readiness/PUBLICATION.json) [Package comparison](SIGNED-BETA7-COMPARISON.json)

Both native facades match the expected outcomes for all five unchanged `xs:unique` fixtures in the pinned W3C test set. Two of these fixtures are in the 806-observation frozen baseline and are its only changed observations. The other three are in the focused comparison. The remaining eight cases use key or keyref and retain their compile refusals. [Pinned test metadata](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmMeta/xpathDefaultNSonKeyKeyRefUnique.testSet)

All 30,084 package-only consumer tests passed. The preview retains all 30,010 beta.7 test cases and adds 74. Catalog comparison reconciles the two display encodings of one unchanged non-BMP digit test name. This is a local package qualification. [Package, API, dependency and catalog receipt](COMBINED-PACKAGE-QUALIFICATION.json)

## Next key prerequisite

The first two key cases to isolate are `s3_11_2v03i` and `s3_11_2ii04i`. Both have a sole repeated named element-only particle with two required scalar children, one integer and one string. After removing the key, both facades accept the original instances with a finite maximum of eight. With the original unbounded maximum, the same control reaches the extended occurrence guard. Qualify this particle first under the existing node, scalar and attribute budgets. Then address root-scoped key selection and the required-field rule. [Eight control observations](KEY-CONTROL-PREFLIGHT.json)
