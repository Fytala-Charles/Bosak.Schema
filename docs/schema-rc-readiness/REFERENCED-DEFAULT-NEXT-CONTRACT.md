# Referenced string child default preflight

The pinned W3C elemQ022.v instance has an empty fooTest child. The root requires a reference to the global fooTest declaration, whose anonymous restriction of xs:string carries the default Hello. The unchanged schema and instance hashes match the frozen RC sample. [Sample and source hashes](MANIFEST.json)

| Control | Assessment in both facades |
| --- | --- |
| Original referenced anonymous child, empty or comment-only | Unsupported |
| Referenced anonymous child, remove default | Valid |
| Referenced anonymous child, supply matching text, different text or a space | Valid |
| Omit the required referenced child | Invalid |
| Referenced built-in string child, empty with default | Unsupported |
| Local anonymous or built-in string child, empty with default | Unsupported |
| Referenced built-in string child or either local child, with supplied text | Valid |
| Validate the anonymous global owner directly as an empty root | Unsupported |
| Validate the built-in string global owner directly as an empty root | Valid, exported XML contains the default |

Both facades agreed on all 30 observations. All 15 schemas assembled and compiled. Valid controls preserve equivalent XML except for the root control that already applies its default. The results isolate default application during assessment even when the child is declared locally or has the built-in string type. The original does not require extending catalog or schema compilation. [Probe requests](REFERENCED-DEFAULT-PROBE-REQUEST.json) [Probe results](REFERENCED-DEFAULT-PROBE-RESULTS.json)

Next qualify the empty referenced child from the unchanged fixture. Keep the referenced global declaration and anonymous governing type on the original node, and expose Hello as the schema-supplied value. The current bounded writer reads only the root's schema-supplied text. To export the applied child value, qualify a detached copy that preserves original element paths, sibling and markup order, and bounded export behavior. Include supplied text and absence of the required child as controls. XSD 1.1 Structures sections 3.3.4.3 and 3.3.5.5 define empty element value application and its assessment provenance. [XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
