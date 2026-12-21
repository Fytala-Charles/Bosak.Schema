# Global attribute references in string extensions

21 December 2026. Pre-implementation scope based on the
[remaining 33 review](../remaining-33-review/README.md)
at 5ac17b964318e9ce1a491ebd6e3c9f022d241a42 and main at acde7ce9f7475db2fc75735de90333ceeedc7045.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2.2, 3.4.2 and 3.5 for attribute typing, complex type representation and attribute uses.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Comparison point [local type availability](../local-type-unavailable/README.md)
at d5af089ae8d007644f58476b8635174bf7eb838e.
Admit a single optional reference to one unconstrained global attribute
in a named xs:string extension used by the sole root in a no-namespace
schema. Preserve the canonical xs:anySimpleType for omitted and explicit
anySimpleType. Keep explicit xs:string distinct. Ignore foreign metadata
on this named complex type only. Keep unqualified, schema, versioning,
XML and instance namespace controls subject to existing validation.
No new defaults, imports, inheritance or general wildcard support.

## Qualification

The original ctA049 schema names a string extension xmlns and attaches
foreign metadata to that complex type. Its optional attribute reference
resolves to an untyped global declaration. Both public sessions accept
the original instance. The internal adapter verifies global declaration
identity, canonical anySimpleType and the untypedAtomic value with its
original whitespace. The previous optional-reference diagnostic is now
an acceptance test. A required reference retains the omission diagnostic.

The [verifier](verify.py) compares three type choices with and without
metadata on eight instances each. The original form, absence, empty
value and whitespace pass. Unknown and namespace-qualified attributes,
an instance copy of the metadata and a child element fail. The two
explicit ctA049 variants in the older 309-observation review now pass.
Their previous refusal states are restored in memory to check the
historical digest. The original receipts remain unchanged.

Only MS-ComplexType2006-07-15/ctA049 changes among 1,597 frozen outcomes.
Restoring the previous refusal in memory reproduces the
[prior audit digest](../local-type-unavailable/package-replay.json).
The audit now has 101 expected valid results, 65 expected invalid
results and 30 unsupported cases.

Release built with zero warnings and errors. All 2,467 internal
and 33,079 public tests passed. The isolated package passed all
33,079 public tests. No tests were skipped. The feed and restored
archive matched, all three test hosts used the packaged assembly
and the nine Core dependency hashes matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.61.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ct61-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ct61-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ct61-feed" "-p:RestorePackagesPath=$PWD/obj/ct61-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/implicit-global-attribute/verify.py $payload
```
