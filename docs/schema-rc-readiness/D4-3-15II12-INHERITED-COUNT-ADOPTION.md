# Descendant count inherited from a named base

Recorded before implementation on 14 December 2026 at Schema commit `ccffa2c0`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.2 and 3.13.4.1 govern inheritance of assertions and evaluation against the current owner. The [XPath 2.0 Recommendation](https://www.w3.org/TR/2010/REC-xpath20-20101214/) defines path evaluation in §3.2.

The finite named base binds one supported descendant count to its original local string particle. An empty named extension retains that same compiled assertion, inherited particle and base-type identity. The assertion retains the base's namespace context and runs on each derived element's own subtree. Combined local and inherited assertions, arbitrary expressions and recursion remain outside this checkpoint.

## Replay results

Both facades match all 30 finite controls across direct and catalog compilation. The assertion runs separately for each derived owner. A matching name outside the owner does not satisfy its assertion. The qualified cases bind the name through the base assertion's default namespace. Six native checks confirm the original base-type identity and the inherited particle's attribution.

Six inherited-assertion observations move from Unsupported to their expected assessments in both the preflight and the preceding extension replay. The unchanged original remains Unsupported at the occurrence guard. The broader sample stays at 27 of 35 matches.

[Replay request](D4-3-15II12-INHERITED-COUNT-REQUEST.json) and [replay results](D4-3-15II12-INHERITED-COUNT-REPLAY.json).

## Next checkpoint

Qualify an assertion-free named-type cycle at finite bounds. Test finite traversal and capacity refusal before adding the original optional unbounded references or evaluating assertions across that structure.

## Qualification

The Release build completed with zero warnings and errors. All 33,496 source tests and all 31,080 consumer tests against the exact local 0.56.0-beta.11.36 package passed. The source and package public inventories match and retain all 31,074 prior test names. All eight frozen regression replays are byte-identical. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](D4-3-15II12-INHERITED-COUNT-QUALIFICATION.json)
