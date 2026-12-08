# attZ001 prohibited attribute preflight

The unchanged catalog case stops at assembly when the redefine restriction contains an explicit attribute prohibition. Both facades agreed on all 48 observations across the original and 23 controls. The controls ran against the candidate recorded in the results, with zero harness errors.

| Control | Result |
| --- | --- |
| Original base with the unbounded choice | Compile refuses the unbounded occurrence. |
| Original base with a finite choice over the same global element | Compile refuses the complex element reference in the scalar compositor. |
| Original base with a finite sequence or the referenced element as root | Both the attributed and attribute-free instances validate. |
| Separately named restriction with explicit prohibition | Assembly passes. Compilation refuses the complex-content declaration shape, including for the referenced element as root and under a finite sequence. |
| Closed empty replacement type at the root or under a finite sequence | The attribute-free instance validates. The attributed instance returns Unsupported at assessment. |

First qualify a separately named attribute-only complex-content restriction over the original optional local attribute. Verify that the absent attribute validates and the explicitly prohibited attribute makes the instance Invalid through both facades, at the root and through a finite sequence with a global reference. Then qualify the unbounded choice over the complex global reference before wiring the supported shapes into redefine and replaying the unchanged original.

The prospective specification source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), particularly the complex-type restriction and particle rules. This probe records observed behavior. The implementation step needs its own adoption record.

[Probe request](REDEFINE-PROHIBITED-ATTRIBUTE-PROBE-REQUEST.json) · [Probe results and hashes](REDEFINE-PROHIBITED-ATTRIBUTE-PROBE-RESULTS.json)
