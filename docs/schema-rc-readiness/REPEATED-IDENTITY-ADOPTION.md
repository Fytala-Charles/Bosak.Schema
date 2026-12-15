# Identity constraints on repeated rows

Recorded before implementation on 15 December 2026 against Schema base `9145d6f47c818625756cb52e323e0ff977322fac` plus the [unpublished .56 candidate](XML-DEFAULT-QUALIFICATION.json).

The [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.8.4 and 3.9.4 govern choice and sequence occurrences. Sections 3.11.2 through 3.11.6 govern selector and field paths, uniqueness, key references and node tables. Under 3.11.4 clause 4.3 and 3.11.5 a child keyref cannot consult an ancestor key table. Section 3.17 covers schema representation and foreign attributes. The [5 April 2012 XSD 1.1 Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) has SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`. Sections 3.3.1, 3.4.13 and 4.3.3 govern strings, integers and maxLength.

Admit two bounded profiles. In a no-namespace repeated choice compare optional string child values across one root unique and keyref pair. Validate the schema ID and ignore foreign dataset metadata only on this shape. In a qualified sequence of two repeated named owners, check integer keys on the second owner's children and a local keyref on the first. Missing key fields fail. Absent unique and reference fields do not participate. Use a sixteen-row and sixteen-leaf assessment budget, preserving typed values, original owners and the existing public limits. General descendant paths, arbitrary XPath and cross-scope joins remain unsupported.

The [original request](DELIVERY49-REQUEST.json) uses w3c/xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. The [prior replay](XML-DEFAULT-REPLAY.json) and [diagnostic variants](XML-DEFAULT-NEXT-RESULTS.json) precede this work.

## Local qualification

The unpublished 0.56.0-beta.11.57 [qualification receipt](REPEATED-IDENTITY-QUALIFICATION.json) covers 33,790 source tests including 31,370 public tests repeated against the package. All passed. Public API comparisons with .56 and signed beta.11 retain 55 types and 663 members.

Both sessions match 38 of 43 [unchanged cases](REPEATED-IDENTITY-REPLAY.json). Five stop during assembly and none disagree with an expected assessment. Only addB050 and idZ007 changed from .56. The 35-case and 79-case samples remain green. The earlier sample retains its [single notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md).

The [authored controls](REPEATED-IDENTITY-CONTROLS.json) cover 26 instances on direct and catalog routes. All 52 [results](REPEATED-IDENTITY-RESULTS.json) agree with expectations on both facades. In addB050 even an equal number cannot resolve an ancestor key. Omitting the reference permits otherwise valid keys. The integer values 1 and +01 collide. In idZ007 a later target satisfies an earlier reference, and absent fields differ from empty string values.

Three idZ007 variants in each of the [earlier metadata probes](REPEATED-IDENTITY-PRIOR.json) and [recent diagnostics](REPEATED-IDENTITY-NEXT.json) now pass. Original pre-change receipts remain separate.

## Override diagnostics

Nine [authored variants](REPEATED-IDENTITY-OVERRIDES.json) change schema inputs and, where needed, instance namespaces or XML attributes. These [diagnostic outcomes](REPEATED-IDENTITY-OVERRIDE-RESULTS.json) do not count as original matches.

- In over029 the direct local type with local fields rejects the misplaced gift element and accepts the ordered input. Moving that type into override stops assembly even without imports. Review replacement validation before adding the original foreign declarations.
- In over008 a finite local sequence with ID attributes and no xml:space distinguishes the duplicate from the valid document. Changing ID to string accepts both. Restoring xml:space alone leaves both unsupported. Recursion, wildcard assessment and group replacement remain open.
- In over030 the original model group choices remain unsupported after removing XML imports, the common attribute group and local role attributes.
