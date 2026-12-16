# Empty-owner attribute assertion preflight

The qualified `open016` package was replayed on eight schema variants
through direct and closed-catalog compilation and both native facades.
The facades agreed on all 34 observations. Eight observations matched
their expected assessment outcomes, and 26 were Unsupported. The
unchanged `assert012` fixture remains Unsupported on both routes. Its
schema and instance match the frozen Git blob and SHA-256 identities.
[Package qualification](OPEN016-QUALIFICATION.json) ·
[Fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) ·
[W3C fixture terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT)

| Isolation | Result on both routes |
| --- | --- |
| Original and original schema with authored instances | Unsupported at the empty-owner attributes/assertions guard. |
| Assertion removed, implicit types retained | Unsupported at attribute type resolution. |
| Assertion removed, both attributes explicitly typed as strings | Valid with both attributes present. Missing required `x` and an unexpected child are Invalid. |
| Explicit string attributes, with either the original expression or an existing namespace assertion | Unsupported at the same owner guard. |
| Constant division by zero, with both attributes removed | Unsupported at the assertion grammar guard. |
| Existing namespace assertion, with both attributes removed | Compiles and matches the authored valid instance. |

Diagnostics in the table come from the closed-catalog route. The
`x="1"`, `x="2"`, negative, negative-zero, malformed integer and
whitespace controls on the original schema reached compilation only.
[Replay request](ASSERT012-PREFLIGHT-REQUEST.json) ·
[Replay results](ASSERT012-PREFLIGHT-REPLAY.json)

## Proposed implementation order

1. Qualify required and optional implicit local attribute uses on the
   bounded empty owner. Retain the original declaration, lexical value and
   required-attribute behavior. Reuse the canonical `xs:anySimpleType`
   and native `xs:untypedAtomic` representation used by the date slice.
2. Qualify a bounded integer cast and division comparison against the
   actual attribute value. Resolve the constructor QName in the original
   assertion context. Distinguish a false comparison, a malformed cast,
   division by zero and a capacity refusal. Assess the first three as
   Invalid when the applicable instance otherwise reaches the assertion.
   Include a passing `x="1"` control and the exact boundary `x="2"`.
3. Replay the unchanged fixture on both compilation routes and compare
   the frozen reports. Keep unsupported assertion forms outside the
   proposed grammar.

The adoption record should use the dated XSD 1.1 Structures
Recommendation, particularly §3.2.2 and §3.13.4. XPath 2.0 Functions and
Operators §6.2.4 defines integer division's result type and dynamic
divide-by-zero error.
[XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) ·
[XPath 2.0 Functions and Operators](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/#func-numeric-divide)
