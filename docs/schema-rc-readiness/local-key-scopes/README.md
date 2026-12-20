# Owner-scoped local keys and six-level assessment

20 December 2026. Pre-implementation scope based on the
[idZ006 review](../local-key-scope-review/README.md) at
811eeab843e3bb9c8b39208c4ca01bdc57df673d and main at
2fee82d3c36713ddfaaa40a41951505573cca030.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3, 3.4, 3.8, 3.11.4 and 3.11.6 for local element declarations,
complex content, sequence occurrences, key completeness and uniqueness,
and selector and field syntax. W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the addition to one no-namespace global element, a closed acyclic
graph of at most six named complex types and at least one local key.
Admit direct child selectors and single local string attribute fields,
one key per element use. Keep sets per actual owner. Limit sequences
to one or two local elements, with an unbounded maximum only on the
sole outer particle. Limit actual documents to six levels, 64 elements
and 64 application attributes. No change to keyless budgets, general
XPath, recursive schemas, instance type overrides or typed key equality.

## Qualification

Both public sessions accept the original idZ006 instance. It has 35
elements and 20 application attributes across six levels. Each key
belongs to the declaring particle. Each owner occurrence checks its own
set of ordinal string values. The shared type does not inherit keys
from other uses. Missing fields fail, empty values count and whitespace
is significant. The selector on a selects no children in this model.

Only idZ006 changed across 1,597 frozen outcomes relative to the
[mixed row package](../redefined-mixed-key/package-replay.json).
All eight reviewed identity cases match. The audit now has 86 expected
valid results, 58 expected invalid results and 52 unsupported cases.

The [diagnostic matrix](../local-key-scope-review/README.md) contains
100 schemas with 25 observations each. All 78 keyed variants now
compile. Of their 1,950 observations, 471 valid and 1,401 invalid
results agree with the independent comparator. All 78 inputs with
65 elements return Unsupported. All 550 observations on 22 keyless
variants retain their previous outcomes.

Public tests exercise repeated owners, keyed and unkeyed uses of one
type, declared maxima, the 64-element boundary and descendant selector
refusal. XML exports retain all six levels. Direct node-data reads
retain the three-step path limit.

Release built with zero warnings and errors. All 2,454 internal and
32,807 public tests passed. All 32,807 isolated package tests passed.
No tests were skipped. The restored archive matched the feed, both
source test hosts matched the packaged assembly and all nine Core
dependencies matched their pins. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.39.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/zk-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/zk-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/zk-feed" "-p:RestorePackagesPath=$PWD/obj/zk-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/local-key-scopes/verify.py $payload
```
