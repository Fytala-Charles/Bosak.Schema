# Omitted union attribute defaults in memberType024

The pinned original defines a simple-content child with three optional attributes of the same named union. The original omits all three attributes. Both facades agree across 30 observations over the original and 14 controls. All inputs assemble and compile. [Replay inputs](UNION-ATTRIBUTE-DEFAULT-PROBE-REQUEST.json) [Replay outcomes](UNION-ATTRIBUTE-DEFAULT-PROBE-RESULTS.json)

| Control | Assessment |
| --- | --- |
| Original, any one default omitted, or any of the single-declaration omissions | Unsupported |
| All three values supplied or any single-declaration value supplied | Valid |
| All omitted after removing defaults | Valid |
| All omitted with built-in boolean, int and string replacing the union | Unsupported |

Both facade readers return Boolean false, Integer 5 and String abc when supplied with the original default spellings. In the original union order, the overlapping tokens 0 and 1 return Boolean false and true, and +5 returns Integer 5. Moving the integer member before the boolean member changes supplied 0 to Integer 0. These reads establish value kinds and ordering for supplied attributes. The public readers do not identify the original named member component. [Typed reads from the same assembly](UNION-ATTRIBUTE-DEFAULT-TYPED-READS.json)

The next implementation should apply omitted optional local union defaults on the admitted simple-content child shape. Preserve the actual named member selected in declaration order, the original attribute declaration and owner path, and the schema lexical form for detached export. Add an internal provenance check for the original named members and verify the exported XML through both facades. Retain the captured input and the existing handling for other omission routes.
