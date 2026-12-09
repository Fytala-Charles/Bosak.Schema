# Grouped attributes and named choice in attLb005

The pinned original combines a qualified fixed attribute declared in an attribute group, other local attributes with omitted types, and global integer attribute references on the root and its named child. The instance supplies 123 for the grouped fixed attribute whose declaration says abc. Both facades agree across 32 observations over the original and 15 controls. All inputs assemble. [Replay inputs](ATTRIBUTE-GROUP-CHOICE-PROBE-REQUEST.json) [Replay outcomes and binary hash](ATTRIBUTE-GROUP-CHOICE-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Original, only group types supplied, only child-local types supplied, or sequence with omitted types | Compile Unsupported with the malformed QName diagnostic |
| All types explicit under the original choice, including after removing either global reference by itself | Compile Unsupported at the scalar choice branch boundary |
| Choice reduced to one direct qualified fixed attribute | Valid for matching supplied content |
| All types explicit under the equivalent sequence | Valid for matching text and valid supplied references, Invalid for unequal fixed text or an invalid integer reference |
| Equivalent explicit sequence with optional grouped fixed attribute omitted | Assessment Unsupported at the omitted constraint boundary |
| Equivalent explicit sequence with the fixed attribute spelling in the wrong namespace | Assessment Unsupported |

The controls isolate omitted attribute typing from the named child choice shape. The existing sequence route already retains enough group and reference information to validate the supplied positive and negative controls. The existing single-attribute choice route also remains available.

Next qualify the explicitly typed single-branch choice with the original named child attribute group and global references. Check the original qualified attribute ownership and typing at both levels and preserve supplied fixed equality. Then address implicit xs:anySimpleType on these direct and group-origin attribute declarations. The original attLb005 instance must ultimately report Invalid for its unequal supplied fixed value.
