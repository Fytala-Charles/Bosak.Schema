# Bounded scalar keys and references

19 December 2026. Pre-implementation adoption against
31a6766237baac0a88d6fc6e7b99471ead28a154 following the
[scalar investigation](../scalar-reference-review/README.md).

Adopt the 5 April 2012 Recommendations for
[XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3.4, 3.8.4, 3.9.4 and 3.11.2 through 3.11.6 for element
validation, choice, sequence, occurrence and identity constraints and
[XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
sections 2.2, 3.3.1 and 3.3.3 for string and decimal value equality.
The W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30
identifies fixtures separately.

Limit admission to two qualified local decimal alternatives or two ordered
unqualified string particles with required minima. Support a single key
and optional reference with child or descendant selectors and self fields.
Resolve references after all values are available. Keep the 16-child
capacity and exact decimal limits. Exclude general XPath, tuples, nested
scopes, nillable values, substitution groups and arbitrary repetitions.

## Behavior and evidence

For suntest/identitytestsuitetest001, the two qualified decimal particles
are local to a repeated choice. Key +0 collides with -0, while reference
5.0 matches key 5. Repeated references are legal. Only the key selector
determines which values must be unique.

For MS-IdentityConstraint2006-07-15/idL052, a repeated string reference
particle precedes a repeated string key particle. Both are required.
The first particle can use a global declaration or a local one. The
original instance has no matching key for b. Ordinal comparison preserves
case, whitespace and the distinction between 1 and 01.

The assessment retains the original child order. It reads all scalar
values before testing uniqueness and membership. The two particles share
one capacity of 16 children. A seventeenth child returns Unsupported.
Within capacity a finite maximum violation returns Invalid.

Both sessions matched all 554 investigation outcomes across 44 variants,
including 250 valid and 304 invalid results. The 506 newly assessed
controls include both original decimal instances and the original string
instance. The [verifier](verify.py) reconstructs the PR 232 output digest
by reversing just those three changes across the 1,597 frozen results.
It also replays the previous 2,306 controls. The frozen audit now has
72 expected valid results, 46 expected invalid results and 78 refusals
across 73 groups.

## Qualification

The Release build completed without warnings or errors. All 2,451 internal
and 32,634 public consumer tests passed. The isolated local package
0.57.0-alpha.24.local passed the same 32,634 consumer tests. No tests
were skipped. The [package receipt](package-replay.json) reproduced
on a second replay. The restored assembly matches both source test hosts
and the Release build. Nine Core dependencies match signed beta.12.
No package was published.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.24.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/pair-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/pair-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/pair-feed" "-p:RestorePackagesPath=$PWD/obj/pair-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/scalar-references/verify.py $payload
```
