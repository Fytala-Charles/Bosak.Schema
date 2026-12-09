# Named strict wildcard restriction with a closed import

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.4.6.4 and 3.10.2.1�3.10.4 for complex restriction and wildcard validation, and 4.2.5 for import. The unchanged original fixture closures are pinned at W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

The candidate compiles a named strict wildcard base with a single particle, a named sequence restriction with one referenced implicit-anyType global element, and a singleton local choice branch governed by the restricted type. It compares occurrence intervals and expanded names and preserves the actual base type and referenced declaration.

A two-document closed catalog can resolve the referenced global from one direct named import. The projected global retains its foreign expanded name in native lookup and assessment. The three unused foreign declarations in the original closures must match a bounded, internally resolved shape before the projection can omit them. Root or wildcard lookup for an unprojected declaration in that foreign namespace returns Unsupported. Transitive and no-namespace imports, broader foreign declaration shapes, and wider restriction models require separate qualification.

Both facades validate the unchanged particlesJe004, particlesJf015, particlesJj010 and particlesJk015 fixtures. The gap-focused source sample rises from 71 to 75 of 79, with only those four rows changing. The earlier cohort remains 747 of 748 and reproduces byte for byte.

Ten same-namespace controls cover direct assessment of the base, namespace and occurrence constraints, and use of the required restriction. Nineteen import controls cover missing or inconsistent catalog inputs, duplicate declarations, unsupported unused declarations, colliding local names, required element presence, incorrect expanded names, and a narrowed wildcard. Both facades agree with all expectations.

Native readback confirmed the foreign expanded name and canonical declaration, the local governing restriction, and its original base in all four unchanged closures. Eight permanent public-consumer tests exercise both facades and cover XML round-trip, missing or duplicate children, expanded-name collisions, invalid occurrence widening, and refusal when root or wildcard lookup needs omitted foreign declarations.

The remaining gap-focused cases are particlesDa001, particlesR016, and both idc006.nogen instances. The first requires reciprocal imports and additional wildcard handling. The second requires a no-namespace import and a different particle restriction. The idc006.nogen pair reaches native compilation after successful assembly.

The final candidate passed all 33,257 Release tests, including 2,412 internal and 30,845 public-consumer tests, with zero failures or skips. Documentation validation and Git whitespace checks passed.
