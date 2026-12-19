# Optional local attribute on a named string extension

19 December 2026. Recorded before implementation on Schema
[2b50e8b9](https://github.com/Fytala-Charles/Bosak.Schema/commit/2b50e8b9b98d7e01d56b359109b3f537e1d3815b)
following the [omission review](../omitted-types/AFTER-224.md).

## Adoption and scope

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.2.2, 3.2.4.1, 3.4.2 and 3.5.4 for attribute declaration,
assessment, extension and use. The retained Structures SHA-256 is
5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a.
Use [XSD 1.1 Datatypes REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#anySimpleType)
section 3.2.1 and [XDM 3.1 REC 2017-03-21](https://www.w3.org/TR/2017/REC-xpath-datamodel-31-20170321/)
section 3.3.1.2 for xs:anySimpleType and the xs:untypedAtomic projection.
The [fixture freeze](../audit-97/FREEZE.json) is separate from adoption.

Extend the 0.57 development profile only for a standalone schema without
a target namespace containing one global element and one named complex
type extending xs:string. Admit one optional unqualified local attribute
with no type, inline content, reference, value constraint or inheritable
setting. Preserve the existing text limit and the absence of an omitted
attribute. No expansion for groups, nested or anonymous owners, wildcards,
explicit xs:anySimpleType or schema default attributes. Keep the general
scalar fallback unchanged. The two target originals are ctA047 and ctA048.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

## Implementation and compatibility

The [simple content compiler](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs)
passes the single eligible declaration to the existing implicit attribute
resolver. Applications that previously saw Unsupported for this shape
can now receive a valid or invalid assessment. No public API changed.

The [internal tests](../../../tests/Bosak.Schema.Tests/OmittedAttributeTypeDiagnosticTests.cs)
check declaration identity, original assessment evidence and untyped
atomic text. The [consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/OptionalGroupAttributeTests.cs)
exercise both session types through direct and catalog creation. They
cover whitespace, empty and absent values, the 1,024-character limit,
unknown attributes, child elements and excluded attribute declarations.
The former direct omission refusal now checks acceptance. A required
omission still exercises the same diagnostic fallback.

## Local qualification

The Release build had zero warnings and errors. All 38 focused tests,
2,446 internal tests and 32,512 public tests passed without skips.
The isolated 0.57.0-alpha.15.local package passed all 32,512 public
tests again. No package was published.

The [verifier](verify.py) checked the archive, both source test hosts,
the restored package consumer and nine signed Core dependencies. Two
runs verified the [receipt](package-replay.json) and identical archive
hash. Only the two original cases changed across 1,597 results since
PR 224. The same two changed in the 55 historical omission controls.
The source audit matched the package result. Both sessions returned 61
expected valid and 34 expected invalid outcomes. The 101 refusals across
88 groups include 37 at assembly and 64 at compilation.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.15.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/localattr-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/localattr-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/localattr-feed" "-p:RestorePackagesPath=$PWD/obj/localattr-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/local-implicit-string-attribute/verify.py $payload
```
