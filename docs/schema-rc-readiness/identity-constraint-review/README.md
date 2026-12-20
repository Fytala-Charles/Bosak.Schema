# Eight remaining identity constraints

20 December 2026. [Draft 241](https://github.com/Fytala-Charles/Bosak.Schema/pull/241)
targets main. [Draft 242](https://github.com/Fytala-Charles/Bosak.Schema/pull/242)
builds on it. This review uses the [qualified package](../imported-repeated-wildcard/package-replay.json)
from 25591514999b4e1989567979dc31bc0bddfcc790 and the signed beta.12
audit inputs at test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

All eight originals were unsupported. The 196 audit outcomes matched
the receipt. Of 118 schema variants, 106 stopped at compilation and
12 compiled. The two public sessions agreed on all 478 observations.
42 assessments returned valid. A valid assessment after removing a
constraint says nothing about whether the original satisfies that constraint.

| Case | What the controls isolate |
| --- | --- |
| idL054 | Shortening child::myNS:row to myNS:row alone yields the expected valid result. Start here. |
| idH030 | With both constraints removed and occurrences capped at four, the table compiles. The nested qualified attribute field still needs independent binding. |
| idL085 and idL087 | Descendant wildcards also select row elements without complete keys. Narrowing to named steps alone does not compile. Preserve the expected invalid outcomes. |
| idL088 | Capping the reference and dropping the key admits the table. Preserve qualified attribute matching and two-field equality. |
| idZ006 | Removing local constraints exposes the expanded representation limit even at four. Preserve separate key scopes. |
| idG019 | Flattening the redefinition exposes path and mixed-content limits. No variant compiled. |
| idF029 | The relative import fails first. Only the local, capped control without the unique constraint compiles. |

The [trace report](review.json) records the first observed profile
exception, which can hide later restrictions. The controls change
individual declarations, limits and paths or combine those changes.
Flattening idF029 also localizes the instance names. Controls are
diagnostics and do not replace the original W3C inputs.

Use Python 3.10+ and the .NET 10 SDK. Set `$payload` to the signed
replay directory and `$library` to the qualified 0.57.0-alpha.33.local DLL.

```powershell
python -B docs/schema-rc-readiness/identity-constraint-review/replay.py $payload $library
```
