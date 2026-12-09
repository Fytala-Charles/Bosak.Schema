# String minLength redefine with strict scalar choice

Specification pins are the W3C XSD 1.1 Recommendations of 5 April 2012. The [Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) supplies the redefine and strict wildcard rules in sections 4.2.4 and 3.10. The [Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) supplies the string minLength rule in section 4.3.2.3. The original schP2 closure is pinned at W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

The experiment admits a single string minLength redefinition over an unfaceted xs:string restriction. It preserves the original type as an anonymous base and binds both element declarations to the effective named type. The strict choice resolves two global scalar declarations sharing that string restriction. It validates their typed values in document order within sixteen scalar occurrences. Chained string redefine, other facet layouts and arbitrary wildcard catalogs are outside the profile.

The candidate is based on accepted main at `7fd08f0dae526e3b97ca3f84a748e994f3148ed4`. PR #189 preserved the tested prerequisite tree `e347ea38c05dc5565e279e639f24166bc9659e82`. Both native facades validate the original schP2 catalog and instance. The frozen gap sample reaches 67 of 79 matches, with only schP2 changing. The earlier cohort remains at 747 of 748 with every outcome preserved.

Fourteen catalog controls pass through both facades. They cover short values in both declarations, Unicode scalar length, independent child order, unknown or mismatched names, malformed child content, the sixteen-scalar ceiling, and unsupported redefine sources. Public readback confirms both original string values, paths and equivalent XML export.

The complete Release suite passed all 33,199 existing tests (2,412 internal and 30,787 public-consumer). Repository documentation validation also passed.

Twelve permanent consumer tests cover both native facades. They verify the effective string facet through both the local and included declarations, Unicode scalar length, strict declaration lookup, content validation, the sixteen-child ceiling, and original typed values and document order.

The Release suite with the permanent tests passed all 33,211 tests (2,412 internal and 30,799 public-consumer), and documentation validation passed.

After moving onto accepted main, a fresh zero-warning Release build, all 27 focused strict-choice and schP2 tests, and byte-identical frozen replays passed.
