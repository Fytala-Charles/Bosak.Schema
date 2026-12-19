# Required local lax wildcard after two integers

19 December 2026. Pre-implementation adoption against f351bac2 following
the [wild064 review](../wild064-review/README.md).

Adopt the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3.4.6, 3.3.6, 3.4.4.1, 3.4.4.2 clause 5, 3.8.4,
3.8.6.3, 3.9.4 and 3.10.4.1 for governing declarations, substitution,
local type compatibility, sequence attribution and wildcard validation.
Use [Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
sections 3.3.3 and 3.4.13 through 3.4.25 for decimal, integer and byte.
The fixture revision 7bc3365c652a322f3d762021b3879eb92dae7e30 is separate.

Limit recognition to a standalone named type without a target namespace,
two required local integer particles and exactly one required lax ##local
wildcard. Keep global declarations to plain numeric built-ins and the
owner. Use the existing text-only lax leaf limits. Exclude instance type
overrides, general derivation, repeated wildcards and nested wildcard content.

## Behavior

The required integer particles consume one child each. The wildcard
then consumes exactly one unqualified child, even when its name repeats
the second particle. The first two particles are local, so a substitution
member of a same-name global cannot replace either of them.

For wild064, global e has type decimal and local e has type integer.
The broader decimal type is incompatible even if the final e contains
93. In contrast, g is assessed under its own global byte declaration.
A final g with 6 passes and one with 128 fails. If a global is absent,
a same-name local type still governs assessment without supplying an
element declaration. An unrelated undeclared local leaf retains its
untyped value.

The [investigation](../wild064-review/README.md) matrix changes 50
observations in each session. All five named local lax variants compile.
Of those 50 instances, 19 are valid and 31 invalid. The 764 other
observations retain their previous results. The controls include
declarations without substitution, a global integer in place of the
decimal and a schema with no global numeric declarations.

## Qualification

The Release build completed without warnings or errors. All 2,451 internal
and 32,656 public consumer tests passed. The isolated local package
0.57.0-alpha.25.local passed the same 32,656 consumer tests. No tests
were skipped. Nothing was published.

The [verifier](verify.py) reproduced the [package receipt](package-replay.json)
and matched both test hosts and the Release assembly. Nine Core dependencies
match signed beta.12. Across 1,597 results only the two wild064 instances
changed since PR 233. All 2,860 earlier controls retained their outcomes.
The frozen audit has 73 expected valid results, 47 expected invalid results
and 76 refusals across 72 groups.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.25.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/w64-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/w64-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/w64-feed" "-p:RestorePackagesPath=$PWD/obj/w64-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/local-lax-tail/verify.py $payload
```
