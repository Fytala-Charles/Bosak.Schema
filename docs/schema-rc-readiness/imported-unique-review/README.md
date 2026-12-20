# Imported uniqueness field in idF029

20 December 2026. This review uses the [nested reference package](../nested-qualified-keyref/package-replay.json)
from d89283666c3e6a70aa5b94eb94b15dca43d293f1 and the signed beta.12 audit
inputs at W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.
It extends the [identity review](../identity-constraint-review/README.md).

The original has an unqualified table and a required global string
element in the supplied import. The selector `.//t` selects the local
owners and the field `import:r` selects the foreign child. Namespace
names and document locations serve different purposes.

## Results

The 196 original outcomes matched the prior receipt. Both sessions
agreed on all 352 observations. Of 32 schemas, 28 stopped at compilation.
The four compiled variants yielded 24 valid, 18 invalid and two
unsupported assessments. The [report](review.json) records the first
observed profile exception, which may hide other limitations.

| Catalog | Result |
| --- | --- |
| Relative import | All eight stop at the absolute namespace check. |
| Absolute import | Four with uniqueness stop at the selector. Four without it refuse the foreign declaration. |
| Local global reference | Only the capped singleton without uniqueness compiles. |
| Inline local declaration | The same capped singleton and both unbounded repeated-child controls compile. |

The inline unbounded pair isolates uniqueness. With the constraint,
equal child strings under different owners are invalid even with
different val attributes. Distinct strings with the same attribute,
including strings differing only in spaces, are valid. Two values in
one field are invalid. Removing uniqueness admits duplicates and
multiple values. Both variants accept 16 owners and refuse 17.

The next candidate can reuse the string comparison and table budgets.
Limit assembly to the exact supplied declaration and bind the local
selector and prefixed field in their original namespace contexts.
Keep the single required reference and its global declaration identity.
Changing namespace spelling alone does not resolve the case.

## Reproduction

Use Python 3.10+ and the .NET 10 SDK. Set `$payload` to the signed
replay directory and `$library` to the qualified 0.57.0-alpha.36.local DLL.

```powershell
python -B docs/schema-rc-readiness/imported-unique-review/replay.py $payload $library
```
