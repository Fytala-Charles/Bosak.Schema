# Fixed integer attributes in a named choice branch

19 December 2026. Pre-implementation adoption against
6a08b6a90dc06ecfb106da874ace894ca83bdf06 following the
[attribute group investigation](../attribute-group-redefine-review/README.md).

Use [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2.2, 3.2.4, 3.4.5.1, 3.5.4, 3.6, 3.8.4 and 4.2 for fixed
values, attribute uses, group identity, choice and namespace projection.
Use [XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.4 for int lexical and value spaces. Both revisions are the
5 April 2012 Recommendations.

Limit the new choice and self-only redefine paths to three optional
unqualified local attributes, one fixed int and two unconstrained strings.
Preserve existing bounds on composition and closed catalog lookup. Supply
the omitted fixed value and compare supplied integers in value space.
General redefine, extension, wildcards and defaults remain outside this change.

## Behavior

For a self-only redefine the closed catalog must resolve one dependency
without a target namespace containing just the matching group. The
resolver checks the self-reference and projects the original declaration.
It retains the existing restrictions on two-reference redefinitions.
A matching group may also be local or included. The named empty type
can occur under a single-branch choice or an existing sequence.

Both sessions supply the omitted fixed integer before checking for
unexpected attributes. Export includes the supplied value. Explicit
integer spellings are preserved when they match in value space.
attgD035 fails because x:att is unexpected even after local att is supplied.
attgD036 succeeds with local att equal to 37.

## Qualification

The Release build had no warnings or errors. All 2,451 internal tests
and 32,573 public consumer tests passed. The isolated local package
0.57.0-alpha.19.local passed the same 32,573 public tests. Neither
run skipped tests. No package was published.

The [verifier](verify.py) reproduced the [local package receipt](package-replay.json)
and matched both source test assemblies' Schema dependency to the package
and restored consumer copy. Nine Core dependencies match signed beta.12.
The source audit and package replay have the same digest. Only attgD035
and attgD036 changed across 1,597 results since PR 228. The 196-case
audit has 65 expected valid results, 38 expected invalid results and
93 refusals across 81 groups.

Both replays also checked 432 attribute group observations across six
composition variants with fixed and plain integers, choice and sequence.
The earlier 38 model group, 430 repeated choice and 224 nested choice
observations still pass. No signed package or frozen fixture changed.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.19.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/fixint-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/fixint-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/fixint-feed" "-p:RestorePackagesPath=$PWD/obj/fixint-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/fixed-integer-attribute-group/verify.py $payload
```
