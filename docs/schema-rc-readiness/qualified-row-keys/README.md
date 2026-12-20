# Qualified two-field row keys

20 December 2026. Pre-implementation scope based on the
[identity constraint review](../identity-constraint-review/README.md)
at bf68282337c6a83c681c4e833834ef6ae6f6abea and the child-axis candidate
at e2858bd56618c41c0415fa5f379e66a797116bb0.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.11.4 and 3.11.6 for key completeness, tuple uniqueness
and selector and field paths. Test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit this change to a qualified table with a single unbounded global
reference to a named type having one required qualified string child
and one optional string attribute. Admit a descendant owner name,
a matching namespace wildcard or all descendants. Bind the attribute
field first and the child field second. Preserve existing table budgets
and local XPath defaults. Broader XPath, substitution groups, multiple
attribute declarations and general typed equality remain outside scope.

## Qualification

The two public sessions reject idL085 and idL087 because their wildcard
selectors also select the string leaf, which lacks the required child
field. They accept idL088 because its selector reaches only the owner
and the qualified wildcard matches the sole declared attribute.
Only these three of 1,597 frozen outcomes changed from e2858bd5.
The 196-case audit has 82 expected valid, 58 expected invalid and 56
unsupported outcomes.

The [identity replay](../identity-constraint-review/README.md) checks
478 observations in each session. Six newly compiled variants account
for 36 changes. The named selectors distinguish duplicate pairs from
repetition of either component. The earlier idL054 outcomes remain
valid. The direct and catalog tests also check namespace binding,
significant spaces and the 16-owner ceiling.

The Release build reported zero warnings and errors. All 2,453 internal
and 32,789 public tests passed. The isolated package passed all 32,789
consumer tests. No tests were skipped. The restored package matched
the feed archive, both source test hosts matched its assembly, and
all nine Core dependencies matched their pins. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.35.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/rk-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/rk-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/rk-feed" "-p:RestorePackagesPath=$PWD/obj/rk-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/qualified-row-keys/verify.py $payload
```
