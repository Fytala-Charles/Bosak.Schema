# Scope review of the 131 unsupported instances

17 December 2026 | [Case table](cases.csv) | [Frozen audit](../audit-97/README.md) | [Replay](replay.py)

**Keep RC promotion on hold.** The current build reproduced all 196 public
observations byte for byte. Both native sessions agreed on 41 expected
valid results, 24 expected invalid results and 131 unsupported instances.
All refusals preceded instance assessment. The 81 expected valid and 50
expected invalid instances among them therefore have no validity verdict.

## Where the first refusal occurred

Each instance appears once in the [case table](cases.csv). The review
groups the 40 original diagnostics by the first construct that stopped
processing. These families differ from the original sampling categories.
Groups can contain more than one instance. A first refusal cannot predict
how many cases a future change would resolve.

| First refusal family | Groups | Assembly | Compilation | Total | Expected valid | Expected invalid |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Particles and occurrences | 26 | 0 | 31 | 31 | 15 | 16 |
| Identity paths | 19 | 19 | 0 | 19 | 11 | 8 |
| Catalog composition | 14 | 14 | 0 | 14 | 11 | 3 |
| Attribute type resolution | 11 | 0 | 11 | 11 | 9 | 2 |
| Namespace URI policy | 8 | 11 | 0 | 11 | 7 | 4 |
| Derivation and facets | 7 | 0 | 9 | 9 | 7 | 2 |
| Wildcards | 6 | 0 | 8 | 8 | 3 | 5 |
| Declaration structure | 5 | 1 | 6 | 7 | 5 | 2 |
| Mixed content and alternatives | 7 | 0 | 7 | 7 | 4 | 3 |
| Schema attributes | 7 | 3 | 4 | 7 | 5 | 2 |
| Assertions and version conditions | 5 | 2 | 3 | 5 | 3 | 2 |
| Recursive types | 1 | 0 | 1 | 1 | 1 | 0 |
| Identity value constraints | 1 | 0 | 1 | 1 | 0 | 1 |
| **Total** | **117** | **50** | **81** | **131** | **81** | **50** |

## What the diagnostic messages hide

- **Attribute types.** In all 11 “Malformed type QName” cases the
  [resolver](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs#L997-L1006)
  received an empty token for an attribute with no explicit type. Matching
  original declarations had no inline children either. Review the handling
  of omitted types separately from malformed supplied names. The trace
  gives no basis for treating an omitted type as a string.
- **Attribute restrictions.** Of 17 “Unsupported schema attribute” cases,
  five refused a sequence occurrence bound and five refused a wildcard
  namespace. The other seven involved simpleContent/@id (three), inheritable,
  element type, xml:lang and finalDefault. The case table assigns the first
  ten to particles and wildcards respectively.
- **Identity paths.** The 17 prefixed-child messages include seven simple
  unprefixed selector paths, six wildcard paths and four other field forms.
  Two further single-step messages concern a self field and a wildcard.
  Prefix handling alone cannot explain this family.
- **Assertions.** The decimal diagnostic in d4_3_15v13 came from the token
  `current-date` in a schema assertion. No instance decimal was assessed.

## Scope decisions

The [price consumer](../price-beta12/README.md) already passes with an explicitly
typed currency attribute. It does not require omitted-type support.
The [quantity consumer](../xslt-beta12/README.md) has a confirmed gap for
recursive choice. The recursive refusal here concerns suntest/xsd003a,
a different schema with a redefine directive. Track those fixtures separately.
The 11 URI refusals encountered relative namespace strings at the catalog
boundary. Keep the existing admission policy until a required workload and
a namespace-resolution review justify a change.

Prioritize a focused review of the 11 omitted-type cases. They share a
specific resolver input and include both expected validity outcomes. Before
changing behavior, record immutable specification adoption evidence and
test how default typing affects typed values and declaration identity.
For the remaining families, request representative consumer schemas before
making any of them release requirements. The [original notation discrepancy](../../unused-notation/EARLIER-SAMPLE-DISPOSITION.md)
remains a separate issue. The [release review](../POST-512-READINESS.md)
still requires workload and coverage decisions.

## Verification

The source is Schema [322348ab](https://github.com/Fytala-Charles/Bosak.Schema/commit/322348aba2eccf76d3c3a2c588e9e9ba8e30396f).
The input is the [original frozen request](../audit-97/FREEZE.json) at
[W3C xsdtests 7bc3365](https://github.com/w3c/xsdtests/tree/7bc3365c652a322f3d762021b3879eb92dae7e30).
No new tests were selected. The [consumer](Program.cs) uses the test friend
assembly to inspect assembly and compilation alongside both public sessions.
The second temporary build appends details to six internal messages only.
Both public output SHA-256 values matched the [beta.12 receipt](../BETA12-PUBLICATION.json).
Every diagnostic and the assembly count reconcile with the
[original refusal inventory](../audit-97/REFUSALS.json).

From the Schema root, the first two commands check the mapping and
exercise rejection controls offline. The third requires the .NET SDK and the original request file,
which can also be regenerated using the [audit instructions](../audit-97/REPLAY.md).

```powershell
python -B docs/schema-rc-readiness/audit-scope/replay.py
python -B docs/schema-rc-readiness/audit-scope/test_mapping.py
python -B docs/schema-rc-readiness/audit-scope/replay.py --request $request
```

The LF SHA-256 of cases.csv is
`54d5baeb7076ad3ad1690cdc0b42a598d4679c2edffdd752750ba2116d6f57e9`.
