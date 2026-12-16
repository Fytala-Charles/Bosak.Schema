# Replaying the .97 review

Run from the Schema repository root. The stored checks need Python 3.11 or later. They check internal consistency and the retained release identities. The optional raw check also reads the original selector and consumer outputs.

```powershell
$review = "docs/schema-rc-readiness/audit-97"
python "$review/verify.py"
python "$review/verify.py" --raw out/rc-audit97
```

## Regenerating the inputs

Use a clean checkout of the [pinned W3C test repository](https://github.com/w3c/xsdtests/tree/7bc3365c652a322f3d762021b3879eb92dae7e30) for the upstream argument. The following commands create a separate selector and leave the historical source untouched. Set `$upstream` to the checkout path. Use a fresh output directory. The working directory must contain the ten historical manifests at the reviewed revision.

```powershell
$out = "out/rc-audit97"
New-Item -ItemType Directory -Force $out | Out-Null
python -c "from pathlib import Path; Path('$out/select.py').write_bytes(Path('docs/schema-rc-readiness/select-delivery49.py').read_text(encoding='utf-8').encode())"
git apply --directory=$out "$review/selector.patch"
python -c "from pathlib import Path; p=Path('$out/select.py'); p.write_bytes(p.read_text(encoding='utf-8').encode())"
Get-FileHash "$out/select.py"
python -B "$out/select.py" --review87 --upstream $upstream --output "$out/frozen"
Get-FileHash "$out/frozen/*.json"
```

Compare both hashes with [the frozen identities](FREEZE.json) before assessment. Use [the complete review binary inventory](BINARIES.json) for exact reproduction. The local .97 archives are unpublished and have distinct identities. Access to the retained files is needed for an exact binary replay. A fresh compilation may change binary hashes.

## Public consumer

The comparison used a single .NET 10 console consumer with implicit usings, assembly name `Compare`, originally built against local 0.56.0-beta.11.95. Each directory below holds the same consumer, runtime metadata and nine Core DLLs plus the specified Schema DLL. The consumer catches per-group exceptions. Treat any error row, timeout, nonzero exit, missing result or changed hash as a failed verification. Use a 150-second timeout per process. The output filenames match the verifier.

```python
from pathlib import Path
import subprocess

out = Path("out/rc-audit97")
for lane in ("beta11", "candidate", "reviewed"):
    subprocess.run(["dotnet", str(out / lane / "Compare.dll"),
                    str(out / "frozen/REQUEST.json"), str(out / (lane + ".json")), "2026"],
                   check=True, timeout=150)
```

The consumer source is reproduced below for inspection. It includes a direct-input branch. The frozen audit requests use only the closed-catalog route.

```csharp
using System.Text.Json;
using Bosak.Schema;

using var request = JsonDocument.Parse(File.ReadAllText(args[0]));
var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
var context = new NativeSchemaAssessmentContext(args.Length == 3 && args[2] is "2001" or "2026" ? new DateTimeOffset(int.Parse(args[2]),1,1,0,0,0,TimeSpan.Zero) : DateTimeOffset.UnixEpoch, 0);
var rows = new List<object>();
foreach (var trial in request.RootElement.EnumerateArray())
{
    var id = trial.GetProperty("id").GetString();
    var root = trial.GetProperty("rootUri").GetString()!;
    var catalog = trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
    try
    {
        var rootOnly = trial.TryGetProperty("rootOnly", out var direct) && direct.GetBoolean();
        var scalar = rootOnly ? NativeSchemaSession.Create(catalog[root], options) : NativeSchemaSession.Create(root, catalog, options);
        var node = rootOnly ? NativeSchemaNodeDataSession.Create(catalog[root], options) : NativeSchemaNodeDataSession.Create(root, catalog, options);
        using var scalarSession = scalar.Value;
        using var nodeSession = node.Value;
        foreach (var test in trial.GetProperty("cases").EnumerateArray())
        {
            var caseId = test.GetProperty("id").GetString();
            var xml = test.GetProperty("instance").GetString()!;
            var expected = test.TryGetProperty("expected", out var exp) ? exp.GetString() : null;
            var scalarAssessment = scalarSession?.Assess(xml, context);
            var nodeAssessment = nodeSession?.Assess(xml, context);
            using var scalarValue = scalarAssessment?.Value;
            using var nodeValue = nodeAssessment?.Value;
            rows.Add(new { id, caseId, expected,
                scalarCompile = scalar.Outcome.ToString(), nodeCompile = node.Outcome.ToString(),
                scalarAssessment = scalarAssessment?.Outcome.ToString(), nodeAssessment = nodeAssessment?.Outcome.ToString() });
        }
    }
    catch (Exception error)
    {
        rows.Add(new { id, error = error.ToString() });
    }
}
File.WriteAllText(args[1], JsonSerializer.Serialize(rows, new JsonSerializerOptions { WriteIndented = true }));
```
