# Native typed assertion facets

This isolated experiment supports a bounded assertion grammar on existing named or inline integer and string restrictions. It evaluates the parsed typed value without constructing an XPath focus. Native integer predicates compare and compute remainders exactly within the existing numeric limits. String predicates use ordinal equality and suffix comparison, with XML whitespace collapsed only when the datatype or explicit normalize-space requires it.

Inherited assertions run before local assertions. Ordinary facets still apply, including base constraints on enumeration values. Function prefixes resolve in the original assertion scope. Unsupported grammar, zero divisors, wrapper metadata and representation limits refuse explicitly. Missing tests and assessed values that fail an admitted predicate yield Invalid. Governing type and original value evidence remain intact.

All six frozen integer and string originals match their expected outcomes through both facades. The CTA case remains Unsupported at its independent inline/named type boundary. Both authored no-facet controls still pass. The original files and expected validities are unchanged.

- [Immutable experimental adoption](ADOPTION.json)
- [Original identities](ORIGINAL-INPUTS.json) and [trial results](NATIVE-RESULTS.json)
- [Original admissions by facade](ORIGINAL-ADMISSIONS.json)
- [Qualification](QUALIFICATION.json)
- [Typed transport preflight](../typed-assertion-preflight/README.md)
- [Original fixture notices](../expanded-conformance/UPSTREAM-NOTICE.md)

The experiment is isolated on its research branch. The descriptor helper and public API have no changes. Production adoption requires a separate review and fresh package qualification.

All 31,555 Release source tests passed. The two frozen structural cohorts independently gave 81 matches and 48 Unsupported outcomes in each facade, with zero mismatches or harness errors. The only changes are the six original assertion facet admissions. [Structural comparison](STRUCTURAL-COMPARISON.json)
