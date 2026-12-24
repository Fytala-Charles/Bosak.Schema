# Named sequence wildcard with explicit exclusions

23 December 2026. Before implementation we pinned [XSD 1.1 Structures,
5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
at SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
Sections 3.3, 3.4, 3.8, 3.9 and 3.10 govern global declarations,
complex content, sequences, particle occurrences and wildcard matching.
The [original review](../s3-10-1v02-review/README.md) separately pins
W3C fixtures at `7bc3365c652a322f3d762021b3879eb92dae7e30`.

This bounded profile targets one named sequence containing a single
lax wildcard with notNamespace and explicit notQName exclusions.
Only one-or-more is admitted, with a processing limit of 16 children.
Larger inputs remain unsupported. Known children use global integer
declarations. Unknown children retain the existing lax leaf limits.
No general wildcard, recursive content or public API extension is intended.

## Name resolution and occurrence bounds

The wildcard stays attached to its original declaration while the
compiler resolves excluded names. In the fixture, the default schema
namespace is the XML Schema namespace. The unprefixed exclusion b
therefore leaves the instance child `{a}b` available. The two prefixed
names exclude `{a}a` and `{a}c`. The two namespace tokens b and c
exclude all children in either namespace, regardless of local name.

Use one global element of the named type in a nonempty target namespace.
The other global elements must have type xs:integer. All declarations
are bare name/type pairs. Each child is checked against both exclusion
lists before lax assessment. A known child uses its canonical global
declaration. An unknown text leaf has no declaration. Empty content is
invalid. A seventeenth child exceeds the implementation capacity.

## Evidence

The [replay](verify.py) verifies the 96 original diagnostic catalogs.
Four named one-or-more variants with both exclusions now compile,
covering relative and absolute forms of the target and excluded
namespaces independently. All other variants retain their previous
results. Both sessions agree on 1,584 observations, 41 ordered values
and 33 XML exports each. Six additional probes cover inherited,
rebound and aliased exclusions and the 0, 16 and 17 child boundaries.

The [earlier 25-case review](../remaining-25-review/review.json) also
reuses this schema. The first replay stopped at its historical
unsupported expectation. The new verifier checks all 24 assessments
for that schema explicitly. Empty content, excluded names and invalid
integer content fail. Known allowed integers and unknown lax leaves
pass at one and two occurrences. The other 592 checks retain the
expectations used by the prior package. The old receipt is unchanged.

The original instance validates with integer value 1. The other
1,596 frozen outcomes stay unchanged. The sample reaches 186/196
(94.9%) with 115 valid and 71 invalid matches. Four cases stop during
assembly and six during compilation with unchanged reasons.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

The Release build passed 2,499 internal tests and 33,256 consumer tests.
The isolated local package passed the same 33,256 consumer tests.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.81.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/wc81-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/wc81-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/wc81-feed" "-p:RestorePackagesPath=$PWD/obj/wc81-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/named-sequence-wildcard/verify.py $payload
```
