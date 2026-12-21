# Fixed integers on named and grouped owners

21 December 2026. Pre-implementation scope based on the
[nested omission review](../nested-fixed-integers/README.md)
at 9383f5182681bfb22fa2a54f199ce76ffdf97233 and main at 24b40778f0bbc42e360521bf7d672bd963b3aa00.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.4, 3.5 and 3.6 for attribute value constraints, schema contributions and group uses.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the extension to empty complex owners with one to three optional unqualified local uses. One has a fixed xs:int and the rest are unconstrained int, string or implicit anySimpleType uses. Preserve existing rules for explicit input, named component identity and anonymous owners. No new defaults, wildcard, global reference, nil, assertion or multiple-constraint support.

## Qualification

The root and nested paths share the same bounded admission check.
Both use the existing fixed-value reader. The provenance test checks
two occurrences of a named type with a group, including declaration
identity, owner positions, schema spelling and unchanged source XML.

The [48-schema matrix](fixed_controls.py) covers 288 observations.
All 24 fixed omissions now supply the expected value. The 13 gains
comprise three anonymous grouped roots, six named roots and four
nested named owners. All 24 unconstrained omissions preserve absence.
The [readback probe](FixedProbe.cs) checks typed values and XML export
in both sessions, including 37 earlier catalog augmentations.

The 3,800-observation catalog comparison also identified 120 newly
assessed omissions across 20 modified attgC025 and attgC026 schemas.
The [verifier](verify.py) checks the supplied attribute names against
the local declarations on testElem and the referenced car group.
These controls use valid lexical values and omit attFix. Both sessions
accept 55 instances and reject 65 with undeclared attributes. The
verifier restores the earlier refusal markers in memory after checking
each verdict and requires the original catalog digest. The original
receipts and schemas remain unchanged.

All 1,597 frozen outcomes match the [previous package](../nested-fixed-integers/package-replay.json).
The 196-case audit still has 93 expected valid results, 61 expected
invalid results and 42 unsupported cases. The new observations are
diagnostic variants outside that audit.

Release built with zero warnings and errors. All 2,458 internal and
32,869 public tests passed. The isolated package passed the same
32,869 public tests. No tests were skipped. The archive matched the
restored package, the assemblies matched across all test hosts and
all nine Core dependency hashes matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.47.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ng-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ng-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ng-feed" "-p:RestorePackagesPath=$PWD/obj/ng-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/named-grouped-fixed-integers/verify.py $payload
```
