# Recursive choice investigation

26 December 2026. Recorded against 4088b7ab3afce4dbfcb38a1265a7d75c00a5156b
before running the diagnostic. This review leaves production semantics,
the frozen audit and the [signed workload](../xslt-beta12/README.md) unchanged.

## Reference and scope

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.3, 3.4, 3.8, 3.9 and 4.2.2 cover local declarations,
complex types, choices, particles and inclusion. [XSD 1.1 Datatypes,
5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.4 covers derived datatypes including int. The fixture comes from the
[existing comparison](../xslt-beta12/plan.json), source revision
8430f069f86a9b903d3e5d9508267bdaaf3ce770. Test the original include
and stylesheet, vary the branch types and occurrence bounds separately,
then compare empty, nested, repeated and invalid input across paths.
No new support is adopted here.

## Findings

The [retained #339 package](../recursive-root-group/package-replay.json)
reproduced the original gap. Strict XSLT copied
`<quantity><bundle><item>1</item></bundle></quantity>`. Both public
native sessions returned CompileUnsupported before instance assessment.
The [internal diagnostic](Trace.cs.txt) assembled all nine catalogs.
The original fails while resolving the active named complex type again.

The table reports the first native stop for each schema. Every column
keeps the minimum at zero. In the scalar control both alternatives use
xs:int. In the record control the bundle has a separate named type
containing one required int item. The original XML is valid for both
the recursive and record variants. The scalar control supplies an integer
directly inside the bundle.

| Bundle type | Unbounded maximum | Maximum 2 | Maximum 1 |
| --- | --- | --- | --- |
| Quantity itself | Recursive complex type | Recursive complex type | Local type must be scalar |
| Independent record | Product record restriction | Product record restriction | Local type must be scalar |
| xs:int | Occurrence parser requires a bounded integer | Outer choice occurrence | Valid |

The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
dispatches a repeated choice containing a named complex branch to
`CompileRepeatedProductChoice`. Compiling its particles revisits the
active type. Removing the cycle still leaves a record and a scalar,
which fail the product branch requirements. Changing only the maximum
to one selects a different path that expects scalar alternatives.
The [root group](../recursive-root-group/README.md) handles a single
global reference in a sequence. Its traversal would lose the distinction
between a local bundle and the global quantity declaration here.

## Instance checks

The [24 comparisons](results.json) include 16 instances of the original
model and eight schema controls. Both native paths agree on all cases.
Only the singleton scalar control reaches native assessment. The other
eight schemas account for 23 compilation refusals per session.

Strict XSLT accepted ten original inputs, including nested bundles,
both int endpoints and 17 sibling items. Six others raised XTTE1510
for overflow, fractional text, unexpected text, a wrong element name,
a foreign namespace or an undeclared attribute. Across all 24 cases
there were 17 unchanged copies, six validation errors and one Changed
comparison. Both `<quantity></quantity>` and `<quantity/>` serialize
as `<quantity/>`. The original harness uses XNode.DeepEquals, which
distinguishes the two empty-element representations in this run.

## Proposed next experiment

Isolate a named choice with one local self-typed branch and one xs:int
leaf. Keep the existing cycle guard for other definitions. Bind the
local bundle declaration separately from the root, preserve ordered
child paths, and verify typed int values at every depth. Exercise a
shared element budget and depth limit with explicit Unsupported outcomes
beyond capacity. The 17-item and deep examples expose any differences
from strict XSLT. No production capacity or routing decision follows
from this experiment. Keep the existing XSLT path and the
[release hold](../post-audit-review/README.md).

## Reproduction

The [verifier](verify.py) needs the retained local archive, .NET 10,
Python and the reviewed dependencies in the local NuGet cache. Run
from the repository root.

```powershell
python -B docs/schema-rc-readiness/recursive-choice-review/verify.py obj/rg103-feed/Bosak.Schema.0.57.0-alpha.103.local.nupkg
```

It verifies the archive, Schema assembly, nine Core dependencies and
original plan. It builds the unchanged public comparison program and
a separate diagnostic using the existing test assembly identity for
internal access. The diagnostic uses the assembled schema text for
these no-namespace includes. Public results are checked independently.
Recorded outcomes are regression observations for this package.
