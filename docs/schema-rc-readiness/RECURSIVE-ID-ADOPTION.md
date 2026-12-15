# Recursive attribute group override

Recorded before implementation on 15 December 2026 against Schema base `9145d6f47c818625756cb52e323e0ff977322fac` plus the [unpublished .58 candidate](IMPORTED-OVERRIDE-QUALIFICATION.json).

The [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.2, 3.3.4-5, 3.4.4-5, 3.6, 3.9, 3.10, 4.2.5 and F.2 govern attribute assessment, document ID binding, group use and override, recursive particles and wildcard matching. The [5 April 2012 XSD 1.1 Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) has SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`. Sections 3.3.3 and 3.4.8 govern decimal and ID values.

The [21 March 2017 XDM 3.1 Recommendation](https://www.w3.org/TR/2017/REC-xpath-datamodel-31-20170321/) has SHA-256 `a157e098f0de2fefd81ce95bb934762ff5a1f616a4745854f0340d177082acd3`. Sections 3.3.1.1 and 3.3.1.2 govern partial assessment and typed values. Project partially assessed ancestors to anyType, retain the original declaration, and expose the undeclared attribute as anySimpleType with an untypedAtomic value.

Extend the existing no-namespace recursive sequence with one required string child, one required decimal and an overridden attribute group with a required ID and lax foreign wildcard. Bound the group replacement to an empty original group. Preserve existing depth and value limits. Allow xml:space on this route. General recursive models, XML imports and arbitrary group replacements remain outside this extension.

The [original request](DELIVERY49-REQUEST.json) uses w3c/xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. The [prior replay](IMPORTED-OVERRIDE-REPLAY.json) and [recursion controls](IMPORTED-OVERRIDE-NEXT-RESULTS.json) precede implementation.

## Local qualification

The unpublished 0.56.0-beta.11.59 [qualification receipt](RECURSIVE-ID-QUALIFICATION.json) covers 33,833 source tests including 31,411 public tests repeated against the package. All passed. Public API comparisons with .58 and signed beta.11 retain 55 types and 663 members.

Both sessions match 42 of 43 [unchanged cases](RECURSIVE-ID-REPLAY.json). The remaining over030 instance stops during assembly. Only the two over008 instances changed from .58. The 35-case and 79-case samples remain green. The earlier sample retains its [single notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md).

The original negative document repeats the ID b. Its positive partner supplies c. Both include xml:space. Removing that attribute preserves the validity distinction. The [local group replay](RECURSIVE-ID-LOCAL.json) changes only the two local-group controls in the [earlier diagnostics](XML-DEFAULT-NEXT.json).

The native check uses a wildcard on the middle sibling to verify projection of the owner and root. Both other siblings keep their original types. The initial four-character test budget rejected the eight-character preserve attribute before examining the aggregate text. The corrected test admits eight characters and checks refusal of nine aggregate characters.

## Remaining override

The [eight diagnostic variants](RECURSIVE-ID-NEXT.json) retain the original over030 document. Their [results](RECURSIVE-ID-NEXT-RESULTS.json) are separate from conformance counts.

| Schema change | Observed outcome |
|---|---|
| Local mixed sequence with optional emphasis | Valid |
| Local mixed choice | Unsupported during compilation |
| Local sequence with implicit role attribute type | Unsupported during compilation |
| XML ID or XML attribute group import | Unsupported during assembly |
| Named optional mixed sequences replacing choices | Unsupported during compilation |

The original document still needs nested model group choices, mixed recursive references, an XML namespace library and group replacement. A valid reduced document alone cannot establish support for that schema.
