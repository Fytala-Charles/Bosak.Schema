# Override sequences with imported scalar fields

Recorded before implementation on 15 December 2026 against Schema base `9145d6f47c818625756cb52e323e0ff977322fac` plus the [unpublished .57 candidate](REPEATED-IDENTITY-QUALIFICATION.json).

The [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 4.2.5, 4.2.6 and F.2 govern overriding, imports and replacement transformation. Sections 3.2, 3.3, 3.5, 3.8 and 3.9 cover declaration identity, attribute uses, ordered groups and particle occurrences. The [5 April 2012 XSD 1.1 Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) has SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`. Sections 3.3.1, 3.4.13 and 3.4.20 cover string, integer and nonNegativeInteger.

Admit a single direct replacement of a named complex type containing a bounded sequence of local scalar fields and one attribute. Permit an optional last element reference and an attribute reference bound to one explicit closed import of a global string element and a global nonNegativeInteger attribute. Preserve the original expanded names, typed values and declaration links. A local-only variant needs no import. Recursive overrides, wider import graphs, foreign type definitions and wildcard groups remain outside this extension.

The [original request](DELIVERY49-REQUEST.json) uses w3c/xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. The [prior replay](REPEATED-IDENTITY-REPLAY.json) and [local variants](REPEATED-IDENTITY-OVERRIDE-RESULTS.json) precede implementation.

## Local qualification

The unpublished 0.56.0-beta.11.58 [qualification receipt](IMPORTED-OVERRIDE-QUALIFICATION.json) covers 33,812 source tests including 31,391 public tests repeated against the package. All passed. Public API comparisons with .57 and signed beta.11 retain 55 types and 663 members.

Both sessions match 40 of 43 [unchanged cases](IMPORTED-OVERRIDE-REPLAY.json). Three stop during assembly and none disagree with an expected assessment. Only the two over029 instances changed from .57. The 35-case and 79-case samples remain green. The earlier sample retains its [single notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md).

The optional foreign gift element follows the local product fields. The original negative document places it first. The attribute keeps its imported nonNegativeInteger declaration and original owner. The native proof rebinds the foreign prefix on the override and checks two same-named children in different namespaces. The [local-only control replay](IMPORTED-OVERRIDE-VARIANTS.json) changes only the replacement pair in the [prior variants](REPEATED-IDENTITY-OVERRIDES.json).

## Remaining overrides

The [nine authored variants](IMPORTED-OVERRIDE-NEXT.json) and [diagnostic outcomes](IMPORTED-OVERRIDE-NEXT-RESULTS.json) isolate further requirements. They are separate from the unchanged sample.

- In over008 the recursive sequence with only its required decimal attribute accepts both inputs after ID and xml:space are removed. Adding xml:space to the input alone is unsupported. Adding the wildcard to the schema stops compilation. A separate variant with a second required ID attribute and no wildcard hits the recursion limit during compilation.
- In over030 replacing model groups with direct references exposes the mixed choice restriction. Even a single nonrecursive inline branch remains unsupported. A full solution must retain choices, groups and the XML namespace import.
