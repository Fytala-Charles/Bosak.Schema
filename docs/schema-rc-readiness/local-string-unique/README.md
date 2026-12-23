# Local string uniqueness on a repeated sequence

23 December 2026. Pre-implementation adoption against main
fce7d6defea91296c47e91c890166579b5d80c90 and the
[fields00203m5 review](../fields00203m5-review/README.md) at
f6091fa2b47a32350046373a12e18518dbbe1734.

Use [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 2.7.1, 3.3, 3.8, 3.9 and 3.11 for instance type selection,
local declarations, repeating particles, selector and field paths and
unique values. Use [XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
sections 3.2 and 3.3.1 for anySimpleType and string. Both are the
5 April 2012 Recommendations. The W3C test revision is
7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the addition to one standalone global root, one unbounded sequence
with a single required unqualified local anySimpleType child and one
unique constraint. Accept a matching unprefixed direct selector with
or without ./ and a self field. Use the existing 16-item assessment
limit and require an explicit xs:string instance type on each child.
Compare ordinal strings after assessment, retaining case and whitespace.
Preserve declaration and effective type separately. No wider instance
override, selector, nil, mixed-type or identity support is implied.

## Qualification

The original schema compiles in both sessions. Its duplicate string
pair now receives the expected invalid instance verdict. The other
1,596 frozen results match the Boolean simple-content package.
The audit contains 114 valid, 70 invalid and 12 unsupported outcomes.
The remaining five assembly and seven compilation refusals retain
their earlier reasons.

The [verifier](verify.py) checks all 1,952 observations against the
review. Four variants now compile across namespace arrangements and
selector spellings. Distinct strings, numeric lookalikes, differences
in case and whitespace and ten distinct items validate. Empty pairs,
nonadjacent duplicates and the original pair fail. Unselected and
non-string types remain unsupported. All other variants retain their
compilation and assessment outcomes. Both sessions agree on 229 ordered
values and 100 XML exports each.

Internal tests verify the duplicate diagnostic and original declaration,
effective type and assessment identity. Public tests cover both selector
spellings, malformed instance type bindings, unsupported type requests,
namespace mismatch and the 16/17 capacity boundary. The Release build
passed 2,495 internal and 33,256 consumer tests. All 33,256 consumer
tests also passed against the isolated package. Signed beta.12 remains
the release baseline and RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.79.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/fi79-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/fi79-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/fi79-feed" "-p:RestorePackagesPath=$PWD/obj/fi79-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/local-string-unique/verify.py $payload
```
