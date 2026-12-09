# attZ001 complex-type redefine

## Implementation adoption

Use the immutable 5 April 2012 XSD 1.1 Structures Recommendation sections 4.2.4 and 3.4.6.4 for direct complex-type redefinition and attribute restriction.

The bounded catalog path covers a no-namespace entry and target, one redefined named empty complex type and one matching unqualified optional built-in string attribute removed by prohibition. The restriction base binds to a private original type identity. Other references keep resolving to the public replacement. Removing a required base attribute is invalid. The profile continues to refuse broader complex-type redefine shapes, source defaults on this route and chained complex-type redefinition.

[Specification](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Verification

The original catalog assembles and both native facades compile it. Both reject the unchanged invalid instance. The frozen 79-case replay yields 46 matches, 26 assembly refusals and seven compile refusals. Both facades agree on all cases. [Replay and hashes](REDEFINE-PROHIBITED-ATTRIBUTE-RC-REPLAY.json)
