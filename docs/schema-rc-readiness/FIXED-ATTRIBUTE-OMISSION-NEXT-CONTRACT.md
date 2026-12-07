# Optional fixed attribute omission in isDefault055

The original isDefault055 instance is an empty root. Its schema declares optional local fixed attributes of type xs:int, xs:string and xs:boolean. The pinned fixture and 16 diagnostic controls compiled through both facades, with all 34 assessment observations in agreement. [Inputs](FIXED-ATTRIBUTE-OMISSION-PROBE-REQUEST.json) [Results and candidate identity](FIXED-ATTRIBUTE-OMISSION-PROBE-RESULTS.json)

| Control | Assessment |
| --- | --- |
| Original, any one omission, or any of the single-declaration omissions | Unsupported |
| All fixed values supplied, including equivalent alternate lexical forms | Valid |
| Any supplied value mismatches its fixed constraint | Invalid |
| All omitted after removing the constraints | Valid |
| Required fixed attribute omitted | Invalid |

The root assessment loop checks requiredness first and calls `RequireUnconstrainedAttributeAbsence` for missing optional uses. That helper explicitly refuses any effective value constraint. Supplied attributes already go through typed assessment and fixed-value equality. The independent single-declaration controls identify the common omission boundary across the three types.

The next bounded implementation should carry the declaration identity, typed value and schema-supplied provenance for missing optional local fixed attributes on this empty-root shape. Verify both facades, retain the original captured tree, and include the attributes in detached export with successful reassessment. Keep missing required attributes and mismatches invalid. Qualify the original fixture and replay the fresh and frozen samples before widening the route.
