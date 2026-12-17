# Revocation between count, transport and return

16 December 2026 | [Protocol](PROTOCOL.md) | [Case results](results.json) | [Validation map](../price-validation/README.md)

**Keep the transport and final checks.** When the diagnostic issuer revoked container ownership during the trailing input callback at Count, GetTransport refused the read. When the same change occurred at GetTransport, the runtime retrieved the transport internally and the final check refused the read. No injected case returned a value to the public caller.

## What ran

The [consumer](Program.cs) assessed one price per owner. It checked the decimal and currency separately through the scalar and node APIs, both on first access and after warming that field. These eight combinations passed on the signed beta.12 payload and with a forwarding issuer on a rebuilt Core Runtime. Missing currency and malformed sibling inputs still yielded Invalid without a document.

The [diagnostic wrapper](inject.py) calls the original guarded issuer. It requires the underlying container answer to be true. In immediate cases it changes the ninth container answer to false. In late cases it accepts that answer and revokes ownership in the following input callback. The underlying input and origin answers remain true. The wrapper denies subsequent container questions for that read. It leaves the original validation sequence intact.

| Injection | First refusal | Internal transport retrieved | Public values delivered |
|---|---|---:|---:|
| Count, immediate | Count, question 9 | 0/8 | 0/8 |
| Count, late | GetTransport, question 1 | 0/8 | 0/8 |
| GetTransport, immediate | GetTransport, question 9 | 0/8 | 0/8 |
| GetTransport, late | Final check, question 1 | 8/8 | 0/8 |

Each injected read raised `ArgumentException` with the message `Unissued typed container.` None reached the [atomization return marker](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs#L201-L204). Each subsequent read on a fresh document succeeded after resetting the wrapper. The diagnostic makes no claim about retrying the affected owner.

## How to read the traces

Sites 4, 5 and 6 label Count, GetTransport and the final registered check. In both late cases, after revocation the issuer answered input and origin positively, then answered both positively again inside the next validation. The first container question there observed the loss. The `transport` marker records successful return from the internal getter, before the final check. The trace records selected wrapper events only.

Two fresh instrumented processes produced byte-identical results. The table counts distinct cases once. The test simulates a mutable issuer at the internal interface. It does not show that the signed Schema provider changes ownership mid-read. The tests establish where these cases stop in the current implementation. No check was removed, and no faster implementation was qualified.

The remaining boundary to examine is the trailing callback inside site 6 itself. The [source](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs#L128-L133) checks original facts and type ownership after the final registered check. This experiment did not inject there. Review that boundary separately before generalizing the result.

## Replay

From the public Schema checkout use Python 3.11 or later, .NET 10, a public Core clone containing the [pinned revision](../price-beta12/plan.json) and a populated NuGet cache.

```powershell
python -B docs/schema-rc-readiness/price-revocation/replay.py $core --cache $cache
```

The [runner](replay.py) checks ten DLL identities, runs the signed [consumer project](RevokePrice.csproj), rebuilds only Runtime in temporary storage and checks the full matrix, traces, exceptions and recovery against the receipt. Add `--output fresh.json` for another receipt.
