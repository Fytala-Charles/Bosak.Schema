# XML namespace defaults on composed empty types

Recorded before implementation on 15 December 2026 against Schema base `9145d6f47c818625756cb52e323e0ff977322fac` plus the [unpublished .55 candidate](ASSERTION-METADATA-QUALIFICATION.json).

The [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.2.4-5, 3.4.2, 3.4.4-5 and 3.10 govern attribute assessment, defaults, derivation and wildcard matching. Sections 4.2.4-5 and appendix F.2 govern redefine and override. A replacement in an override takes the target document context. A redefining restriction uses the entry defaults and must narrow the original wildcard.

The [21 March 2017 XDM 3.1 Recommendation](https://www.w3.org/TR/2017/REC-xpath-datamodel-31-20170321/) has SHA-256 `a157e098f0de2fefd81ce95bb934762ff5a1f616a4745854f0340d177082acd3`. Sections 3.3.1.1 and 3.3.1.2 govern partial type projection and typed values. Retain the original declaration and node. A partially validated owner and its mixed ancestor project to anyType. An undeclared lax attribute projects to anySimpleType with an untypedAtomic value.

Limit composition to a no-namespace entry with one mixed sequence of required named empty types, one XML-only lax default group and one direct override or redefine. Limit new XML special attribute assessment to xml:lang. Other special attributes and general partial ancestor chains remain outside this change. Preserve bare empty-content validity, original text and the existing resource bounds.

The [unchanged inputs](DELIVERY49-REQUEST.json) use w3c/xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. The [prior replay](ASSERTION-METADATA-REPLAY.json) and [flat schema diagnostics](ASSERTION-METADATA-XML-RESULTS.json) precede implementation.

## Local qualification

The unpublished 0.56.0-beta.11.56 [qualification receipt](XML-DEFAULT-QUALIFICATION.json) covers 33,763 source tests including 31,343 public tests repeated against the package. All passed. Public API comparisons with .55 and signed beta.11 retain 55 types and 663 members.

Both sessions match 36 of 43 [unchanged cases](XML-DEFAULT-REPLAY.json). Seven stop during assembly and none disagree with an expected assessment. Only the four open044 and open045 outcomes changed from .55. The 35-case and 79-case samples remain green. The earlier sample retains its [single notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md).

| Owner | Redefine in open044 | Override in open045 |
|---|---|---|
| Entry root | XML default applies | XML default applies |
| Unchanged target type | Closed | Closed |
| Replacement type | XML default narrows the original foreign wildcard | Closed in the target context |

The [flat controls](ASSERTION-METADATA-XML-PROBES.json) and [results](XML-DEFAULT-FLAT-RESULTS.json) isolate explicit child behavior. The child with the wildcard admits xml:lang. Its closed sibling and closed parent reject that attribute. Flat groups, explicit lax root wildcards and unrelated XML attributes remain outside this extension. The original cases and authored controls are counted separately.

## Remaining cases

The [sixteen diagnostic variants](XML-DEFAULT-NEXT.json) retain the original instances and change schema inputs. Their [results](XML-DEFAULT-NEXT-RESULTS.json) identify separate implementation needs.

- **addB050** still fails on the two-step root key selector after removing the nested reference. Removing both tables exposes the limit on repeated particles. Check repetition and selector scope independently before validating the original negative case.
- **idZ007** needs schema metadata handling, a repeated choice and tables over optional child values. Removing the metadata and tables leaves the unbounded choice unsupported.
- **over008** needs a wildcard attribute group and recursive section references. Inlining the ID attribute alone leaves the recursion unsupported. Both instances use xml:space.
- **over029** separately rejects the foreign element and foreign attribute in the two isolated import variants.
- **over030** still rejects the imported XML namespace when the replacement group is moved directly into the target.
