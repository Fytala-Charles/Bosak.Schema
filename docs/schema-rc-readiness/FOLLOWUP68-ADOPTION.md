# Unconstrained anySimpleType and floating alternatives

Recorded before implementation on 15 December 2026 on Schema revision `131c3457349480cc34582b928deadbaacf88aabc`.

- [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.3.4, 3.4.2, 3.4.4, 3.4.6 and 3.12 cover element validation, simple content derivation, inherited attributes and ordered alternative selection.
- [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/), SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`. Sections 3.2.1, 3.3.4 and 3.3.5 cover anySimpleType, float and double.
- [XDM 3.1, 21 March 2017](https://www.w3.org/TR/2017/REC-xpath-datamodel-31-20170321/), SHA-256 `a157e098f0de2fefd81ce95bb934762ff5a1f616a4745854f0340d177082acd3`. Sections 2.7 and 6.2 cover type annotation and typed value. Preserve the declared component and project unconstrained text to untypedAtomic without guessing a primitive from its spelling.

Limit extensions to one optional unqualified string attribute. Admit bounded local sequences with exact string comparisons and named restrictions to bare float or double. Keep direct defaults, fixed values and instance overrides outside this assessment profile. Retain the [earlier default decision](ANY-SIMPLE-TYPE-DEFAULT-ADOPTION.md) and existing scalar limits. General XPath tests and arbitrary derivation chains remain excluded.

The [fixture manifest](FOLLOWUP61-MANIFEST.json) at W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30` and [authored controls](FOLLOWUP67-NEXT.json) are separate from adoption evidence.

## Local qualification

Unpublished package `0.56.0-beta.11.68` matches 28 of the [37 original instances](FOLLOWUP68-REPLAY.json) through both session types. The original s3_12v04 instance uses exact float and double selectors despite the fixture comment. Both APIs read positive infinity at the respective precisions for 1E104 and 1E971. Separate controls check case differences and trailing spaces. Two type alternative and seven key reference instances remain unsupported.

All [60 simple content controls](FOLLOWUP68-CONTROLS.json) match. Two internal tests verify declared component identity, actual untypedAtomic evidence and preserved whitespace. The [earlier controls](FOLLOWUP68-PRIOR.json) now match 40 of 60 cases. Twelve named publication extensions and eight inline floating restrictions remain unsupported.

The [qualification receipt](FOLLOWUP68-QUALIFICATION.json) covers 34,097 passing source tests. The 31,672 public tests passed again against the isolated package, including 19 new tests. The API comparison found no public changes. Signed beta.11 remains the publication baseline.

## Polygon diagnostics

The [60 new controls](FOLLOWUP68-NEXT.json) separate the base, direct extension, equality selection, disjunction and conditional assertions. Eight bounded base controls match. The other [52 controls](FOLLOWUP68-NEXT-RESULTS.json) return Unsupported. A single concrete extension already fails without alternatives. The base also fails independently with unbounded occurrences. Qualify these two paths separately before adding selection and conditional comparisons.
