# Bounded nested lax element sequence

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.9.4 and 3.10.2.1 to 3.10.4. The original IDC closure is pinned at W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

This stage tests one lax wildcard with a finite occurrence limit under a required local element in a document sequence. It retains undeclared wrappers and resolves known descendants by expanded name. It uses identity-free controls with a nonrecursive global declaration. The first stage leaves the original recursive global and identity constraints for later controls.

The candidate is based on accepted main at b90974e5 after PR #196. Both facades agree on ten identity-free controls. The finite wildcard accepts one to four direct children. The scoped six-level input bound accepts a declared b below three undeclared wrappers and refuses the seven-level control. A same-local-name foreign element remains undeclared. The original b is checked for its own attributes and content.

Native readback confirmed the three undeclared wrappers, the canonical b declaration and governing type, and the id string value and five-step owner path. The frozen gap-focused replay remains 77 of 79 and the earlier replay remains 747 of 748. Both reports are byte-identical to accepted main.

The subsequent structural controls below qualify the optional recursive b and the unbounded occurrence bounds.

All 33,282 Release tests passed, with zero failures or skips. Documentation validation and Git whitespace checks passed.

The recursive record step uses sections 3.3.4, 3.9.4 and 3.17.6.2 of the same Recommendation. It qualifies a global declaration with one optional singleton self-reference and one unqualified optional string attribute. A direct unbounded string series after the lax owner and an unbounded wildcard are subject to runtime count ceilings. These controls omit identity constraints.

Twelve structural controls pass through both facades. Both unchanged instance documents validate against the schema with only the key and keyref declarations removed. The controls also confirm rejection of duplicate self-children, incorrect expanded names, and incorrect sequence order. The unbounded wildcard admits at most four direct children and the string series admits at most sixteen occurrences within the existing aggregate resource limits. Overflow on the unbounded routes returns Unsupported.

Native readback preserves the canonical b for both recursive nodes and the distinct four-step and five-step id owner paths. An independent XPath union check selects id1 and id2 once each in the deep instance and finds one unresolved reference in the shallow instance. The native identity selector path still requires implementation. Both frozen reports stay byte-identical to accepted main at 77 of 79 and 747 of 748.

The recursive-record and occurrence candidate passed all 33,282 Release tests, with zero failures or skips.

The selector stage adopts sections 3.11.4 and 3.11.6.2 through 3.11.6.3 of the pinned Recommendation. It compiles bounded child-path unions with an optional leading descendant step, matches original expanded names, and checks each selected node once. A selected key must have its assessed string attribute. A self-field reference must have an assessed string value. Distinct selected key nodes with the same string fail.

Both native facades now match both original idc006.nogen instances using the unchanged schema. The shallow instance fails with an unresolved string keyref, and the deep instance validates with both key values. All 79 cases in the frozen gap-focused sample match. Only these two rows differ from accepted main. The earlier cohort remains 747 of 748 and reproduces byte for byte.

Fifteen identity diagnostics and nine permanent public-consumer tests cover repeated union branches, duplicate and absent key values, unresolved references, namespace mismatches, unsupported XPath syntax, and equivalent XML export. The supported grammar is limited to the bounded nested lax record and string series profile. General identity XPath, other field types, and identity constraints on nested roots require separate qualification.

The final candidate passed all 33,291 Release tests, including 2,412 internal and 30,879 public-consumer tests, with zero failures or skips. Documentation validation and Git whitespace checks passed.
