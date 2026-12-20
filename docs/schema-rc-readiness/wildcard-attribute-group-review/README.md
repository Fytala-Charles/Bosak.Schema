# Repeated strict wildcards and included attribute groups

20 December 2026. [Draft PR 240](https://github.com/Fytala-Charles/Bosak.Schema/pull/240)
at 440ba97df89777228b34e70aa2753c4cac5f2fdc supplies the
[strict singleton package](../strict-singleton-wildcard/package-replay.json).
The frozen [W3C xsdtests revision](https://github.com/w3c/xsdtests/tree/7bc3365c652a322f3d762021b3879eb92dae7e30)
and the [prior investigation](../remaining-68-review/README.md) remain unchanged.

**Start with attgC026, then add the extra declarations from attgC025.**
The fixed integer comparison already handles both supplied values in
reduced schemas. The two originals share compilation limits around an
untyped local attribute and an extension that adds an attribute group.
The larger library has an additional extension. Keep wildG010 separate
because it also needs two kinds of import and repeated wildcard dispatch.

## Frozen results

Both public sessions reproduced the same 196-case output, including 78
expected valid results, 55 expected invalid results and 63 compile refusals.
The three originals still stop during compilation. This investigation changes
no production behavior, release version or admission count.

| Original | Expected | First observed refusal |
| --- | --- | --- |
| wildG010 | Valid | The import without a namespace is outside the current catalog profile. |
| attgC025 | Invalid | The local model attribute lacks an explicit or inline type. |
| attgC026 | Valid | The local model attribute lacks an explicit or inline type. |

## wildG010

The instance alternates an unqualified bar and an XHTML foo five times.
The schema allows one to ten children from those two namespaces. The
owner and XHTML library both declare foo and b in different namespaces.
A lookup that uses only the local name could select the owner recursively
or use the wrong b declaration.

The 40 variants cross four catalogs with five namespace constraints and
two maxima. Each runs the original XML and 13 probes.

| Catalog | Variants | Result |
| --- | ---: | --- |
| Both imports or only the no-namespace import | 20 | The no-namespace import stops assembly. |
| Only the XHTML import | 10 | Foreign global element declarations stop assembly. |
| No imports | 6 | The namespace list or a maximum of ten exceeds singleton support. |
| No imports | 4 | Four single-namespace or ##any singletons compile. |

Only the target-namespace b probe passed, once under ##targetNamespace
and once under ##any. The other 54 assessed inputs were invalid. Removing
an import removes its declarations, so those results cannot establish
the original ten-child behavior.

A future change should first bind the two supplied catalogs by expanded
name, including the absent target namespace. Verify missing and mismatched
libraries, collisions and declaration identity. Then implement the positive
namespace list and one-to-ten bounds. Check both orders, ten and eleven
children, unknown names, owner recursion and the existing resource limits.

## attgC025 and attgC026

Both entries include car and extend foo, inheriting currency. The group
declares model without a type, age as xs:int and attFix as xs:int fixed
at 37. The negative supplies 38 and the positive supplies 37. The larger
attgC025 library also declares a global model, truck, Address and Address1.

The 180 variants cross five library selections across the two cases with
three model treatments, three owner shapes, two numeric types and fixed
versus unconstrained attFix. Every variant runs the original instance and
17 probes. The altered schemas are diagnostics. Substituting xs:string
for an omitted type, removing declarations or flattening an extension
does not preserve all schema semantics.

| First observed result | Variants |
| --- | ---: |
| Implicit local model type refused | 60 |
| Attribute-only extension reaches the element sequence restriction | 40 |
| Address1 extension reaches the abstract product base restriction | 16 |
| Compiled | 64 |

With the derived attributes placed directly on testElem and model typed
as a string or removed, deleting only Address1 enabled all 16 corresponding
attgC025 variants. Address, truck and the global model could remain.
A production implementation must check the unused declarations and retain
the original derivation and attribute identities.

All 32 compiled variants with fixed attFix accepted 37 and +0037 and
rejected 38 and malformed input. With the constraint removed, 38 passed.
Omitting attFix yielded Unsupported in the 32 fixed variants and Valid
in the 32 unconstrained variants. A supplied 37 also isolated the age
boundary. All 32 xs:int variants rejected 2147483648 and all 32 xs:integer
variants accepted it. The original instances supply attFix, so omitted
fixed-value projection can be tested independently.

Before changing semantics, record the immutable specification revisions,
sections and deliberate limits. Start with group-local implicit anySimpleType
and the attribute-only extension in attgC026. Preserve inherited currency,
the distinction between local model and global model, and fixed-value
comparison. Qualify the separate Address1 sequence extension for attgC025
and replay both unmodified catalogs before claiming either admission.

## Verification

The [replay](replay.py) checks the pinned input, harness, configuration,
assembly and frozen output hashes. It verifies catalog closure, unchanged
original variants, case identity and public session agreement. It reuses
the [isolated scalar tracer](../remaining-68-review/Trace.cs) for the first
observed compiler exception. Later limits can remain hidden. The
[report](review.json) records each schema result and the individual
assessment outcomes where compilation succeeded.

Of 3,800 observations per session, 2,592 stopped at compilation. The
remaining 1,208 yielded 426 valid, 574 invalid and 208 unsupported
assessments. The controls include the three unchanged originals.

Set `$payload` to the signed beta.12 replay directory and `$library`
to the exact Bosak.Schema.dll from 0.57.0-alpha.31.local. Use Python
3.10 or later and the .NET 10 SDK.

```powershell
python -B docs/schema-rc-readiness/wildcard-attribute-group-review/test_review.py
python -B docs/schema-rc-readiness/wildcard-attribute-group-review/replay.py $payload $library
```
