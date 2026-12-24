# Included integer substitution member and local element identity

24 December 2026. Before implementation we pinned [XSD 1.1 Structures,
5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
at SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
Sections 3.3, 3.4, 3.8, 3.9 and 4.2 govern substitution affiliation,
declaration scope, content matching and inclusion. The [fixture review](../elemz021f-review/README.md)
pins W3C tests separately at `7bc3365c652a322f3d762021b3879eb92dae7e30`.

Limit the new projection to one supplied xs:int member with a prefixed
affiliation in the effective namespace. Limit implicit anyType head
support to one direct integer member and a qualified single-child
sequence. Preserve original namespace bindings and catalog provenance.
Local elements retain their own types and names. Broader substitution,
type derivation and catalog support remain outside this change.

## Resolution and assessment

[Assembly](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
resolves type and affiliation on the supplied library element before
copying it into the target namespace. The two-document catalog must
supply a single bare xs:int member in the no-target-namespace include.
The projected declaration keeps its source URI, ordinal and effective
namespace. A collision with an entry global is invalid. The compiler
rejects an absent head. An unbound affiliation prefix is unsupported
even if the including document happens to bind it.

The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
admits a bare implicit head, one xs:int member and one qualified owner
with a single required particle. The particle is either a global head
reference or a same-name local xs:string declaration. A local string
preserves whitespace and rejects the member name. A global reference
selects the actual member and checks its integer range. The member
also validates as a document root. Existing simple-head rules still
govern explicit numeric heads.

## Qualification

The [replay](verify.py) checks 132 catalogs. An additional 33 now compile,
including 24 projected variants, eight variants with an implicit head
in the entry or a matching targeted include and one prefix alias.
The unbound prefix now reports an undefined type prefix during assembly.
The two-member duplicate library remains outside the singleton profile.
The separate entry collision test checks the invalid duplicate diagnostic.

Both sessions agree on 2,640 observations, 249 child values and 249
XML exports each. The original schema compiles and both sessions reject
the original e1 under the local e particle. A global reference accepts
the affiliated e1 and yields integer 123. Internal tests check projected
origin and canonical declaration identity.

The other 1,596 frozen outcomes stay unchanged. Sample coverage reaches
188/196 (95.9%) with 116 valid and 72 invalid matches. Three cases stop
during assembly and five during compilation with unchanged reasons.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

The Release build passed 2,505 internal tests and 33,256 consumer tests.
The isolated local package passed the same 33,256 consumer tests.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.83.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ez83-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ez83-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ez83-feed" "-p:RestorePackagesPath=$PWD/obj/ez83-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/elemz021f/verify.py $payload
```
