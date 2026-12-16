# Descendant count introduced by a named extension

Recorded before implementation on 14 December 2026 at Schema commit `0530a270`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.2 and 3.13.4.1 govern extension and assertion evaluation on the owner subtree. The [XPath 2.0 Recommendation](https://www.w3.org/TR/2010/REC-xpath20-20101214/) defines the path expression in §3.2.

The qualified named extension adds one descendant-count assertion to an otherwise closed named base with one finite local string particle. Both existing path forms bind the unprefixed name in the extension's assertion namespace. Assessment preserves the original inherited particle and base-type identity and applies the count separately to each derived owner. Base assertion inheritance and recursive occurrence models remain outside this checkpoint.

## Replay results

Both facades match all 20 extension-local controls across direct and catalog compilation. Two sibling owners assess independently. A counted name in the surrounding sequence cannot satisfy an empty owner. Four native checks confirm the original base-type reference, governing derived type and inherited particle attribution.

Six preflight outcomes move from Unsupported to their expected assessments. The original fixture and six inherited-assertion controls remain Unsupported. The broader sample stays at 27 of 35 matches.

[Replay request](D4-3-15II12-EXTENSION-COUNT-REQUEST.json) and [replay results](D4-3-15II12-EXTENSION-COUNT-REPLAY.json).

## Next checkpoint

Move the count into the finite named base, then assess an extension that contributes no local assertions. The inherited control should preserve the original assertion's namespace context and apply it to each derived owner. Keep the outside-name and sibling controls so a misplaced assertion cannot pass by counting the surrounding document.

## Qualification

The Release build completed with zero warnings and errors. All 33,490 source tests and all 31,074 consumer tests against the exact local 0.56.0-beta.11.35 package passed. The source and package public inventories match and retain all 31,068 prior test names. All eight frozen regression replays are byte-identical. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](D4-3-15II12-EXTENSION-COUNT-QUALIFICATION.json)
