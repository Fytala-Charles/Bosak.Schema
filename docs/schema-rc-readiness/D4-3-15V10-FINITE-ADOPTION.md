# Finite named restriction and inherited assertion adoption

Recorded before implementation on 12 December 2026 against Schema
`b910b05ffa9ac56866d5cab061a5a5d983f35ad3` and the qualified local
`assert005` checkpoint. [Baseline qualification](ASSERT005-ASSERTION-QUALIFICATION.json)

The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
This slice applies §3.4.2 (complex type mapping and inherited assertions),
§3.4.6.3 (complex restriction), §3.9 (particle validity), and §3.13.4
(assertion validation) with the dated [XPath 2.0 Recommendation](https://www.w3.org/TR/2010/REC-xpath20-20101214/).

The finite scope is a no-target-namespace, named element-only base and
named restriction with one local anyType particle and one optional
unqualified string attribute. The base particle has minimum zero and
finite maximum one through four. The restriction preserves both names
and types and may only narrow the particle bounds. The compiled shape
retains the original declarations and derived-to-base type relation.

The single optional base assertion checks the presence of the original
attribute, including an empty lexical value. The optional derived
assertion is the fixture's attribute comparison and zero-child-count
form, with a zero-child-count-only form to test inheritance independently.
The base assertion applies before the derived assertion. Names bind to
the qualified declarations with an empty assertion default namespace.
Original unbounded occurrences and general XPath remain separate.
[Preflight and pinned fixture](ASSERT005-FOLLOW-UP.md)

## Qualification

The exact local package reproduced all 30 finite observations across scalar
and node assessment via direct and closed-catalog compilation. The count-only
control accepts an empty root on its own and rejects it with the inherited
presence assertion. The original unbounded case remains unsupported on both
compilation routes. The gap, earlier and broader sample reports and the
`assert005` replay match the prior checkpoint byte-for-byte.

[Replay request](D4-3-15V10-FINITE-REQUEST.json) ? [Replay results](D4-3-15V10-FINITE-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,401 source
tests and all 30,985 consumer tests against the local `0.56.0-beta.11.12`
package passed. The source and package public test inventories match, and
the public API remains at 55 types and 663 members.

[Qualification receipt](D4-3-15V10-FINITE-QUALIFICATION.json)
