# Qualified choices and imported globals in particlesDb006

23 December 2026. Before implementation we pinned [XSD 1.1 Structures,
5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
at SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
Sections 3.3, 3.4, 3.8, 3.9 and 4.2 govern declaration identity,
complex content, choice, particle occurrences and supplied imports.
The [original review](../particlesdb006-review/README.md) pins the W3C
fixtures separately at `7bc3365c652a322f3d762021b3879eb92dae7e30`.

Scope is a named single choice of two qualified implicit anyType elements,
one optional and one required, and a supplied bare foreign global alongside
two ordered references to entry globals. Other nullable models and broader
import graphs remain outside this extension. Existing anyType terminal
limits apply. No network resolution or public API change.

## Behavior

For the supported choice the empty sequence satisfies the optional
alternative. If content is present, one qualified child selects a
branch. Both alternatives together, repeats and a foreign child fail.
The compiler retains the per-branch occurrence bounds and marks the
group as accepting empty input.

In the two-document catalog the entry declares an inline sequence
followed by its two bare globals in reference order. Each reference
must expand to its corresponding entry name. The library contributes
one bare global. An optional named choice and trailing element remain
in the compiled entry. The imported declaration can govern its own
root. Even when the local names match, it cannot satisfy an entry
reference. An unbound alias in this imported shape now stops during
assembly with an undefined prefix. Additional, duplicate and typed
library elements remain outside the new profile.

## Qualification

The original instance supplies the imported elem1 before the entry
elem2. Both sessions compile the schema and reject the instance. The
local pair validates with the original prefix or an alias. An internal
test checks the canonical declaration on the assessed first child.

The [replay](verify.py) compares 76 catalogs with the earlier local
pair and optional-group controls. It checks 2,052 observations, 302
ordered child values and 152 XML exports per session. In ten controls
with a bare foo and a populated library, a foreign a1 under foo remains
unsupported. These controls are separate from the named choice, where
a foreign a1 is invalid.

The other 1,596 frozen outcomes stay unchanged. The 196-case sample
now has 114 valid and 71 invalid matches (185/196, 94.4%). Four cases
stop during assembly and seven during compilation. All eleven retain
their earlier refusal reasons. Signed beta.12 remains the release
baseline. RC promotion stays on hold.

The Release build passed 2,497 internal tests and 33,256 consumer tests.
The isolated local package passed the same 33,256 consumer tests.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.80.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/pd80-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/pd80-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/pd80-feed" "-p:RestorePackagesPath=$PWD/obj/pd80-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/particlesdb006/verify.py $payload
```
