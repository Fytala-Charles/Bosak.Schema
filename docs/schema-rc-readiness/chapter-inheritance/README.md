# Inline chapter defaults and inherited selectors

22 December 2026. Pre-implementation scope based on the
[cta0012 review](../cta0012-review/README.md)
at cb3e3507a2f7356fbdc52472a3424e8504ba752f and main at 490dbf3a023e1fa6349e657c81b3a9a6a922fced.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.3.4, 3.5 and 3.12 for attribute declarations and uses, inherited attributes and ordered type selection.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the extension to the existing no-namespace chapter profile.
Admit a final inline default containing one required local anyType child.
For a global string or language selector, retain declaration identity and
use its inheritable value unless the reference explicitly overrides it.
Preserve existing error and implicit defaults, budgets and override limits.
General inheritance and arbitrary alternative expressions remain outside scope.

## Qualification

The original cta0012 document validates in both sessions. Its reference
disables inheritance, so both chapters require the English default child.
The selected default has its own registered plan. Empty chapters,
unrelated children and repeated default children fail validation.
The reference retains the original declaration while its explicit flag
takes precedence over the declaration flag.

The other 1,596 frozen results match the conditional error package.
The audit now has 105 valid, 66 invalid and 25 unsupported cases.
All 72 review schemas compile. The replay verifies 1,872 assessments,
including both override directions, omitted flags, invalid language
values, repeated chapters and both previous fallback modes.

Release passed 2,467 internal and 33,148 consumer tests. All 33,148
consumer tests passed with the isolated package. Nine dependency hashes
match signed beta.12. RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.66.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ch66-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ch66-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ch66-feed" "-p:RestorePackagesPath=$PWD/obj/ch66-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/chapter-inheritance/verify.py $payload
```
