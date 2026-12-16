# Repeated base particles and derived suffix content

Recorded before implementation on 15 December 2026 at Schema revision `91b47c186741d8b34bed2d6036fd106033059b58`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.4.4 and 3.4.6 for complex content, open content and derivation, 3.8 and 3.9 for sequence order and occurrence ranges, and 3.10 for wildcard matching and lax assessment.

* Admit an unqualified named sequence with a required repeating local anyType particle followed by two distinct optional singleton anyType siblings. Preserve the declared maximum and bound the whole sequence to 16 assessed children, including suffix elements.
* A restriction may retain a single required occurrence of the first particle and remove both optional siblings. When a lax suffix is retained its namespace set must be contained in the base wildcard.
* An extension of a closed base may append one optional, distinct anyType element and a lax suffix. The wildcard must be disjoint from all declared particles. Preserve document order and existing lax assessment limits. General particle derivation, overlapping wildcards and interleaving remain outside this change.

[Original cases](FOLLOWUP73-MANIFEST.json) and [separate controls](FOLLOWUP81-NEXT.json) supply the fixture evidence. Keep both dated review contexts. The original open015 instance contains a removed sibling and is expected to be invalid.

## Local qualification

Unpublished `0.56.0-beta.11.82` matches 29 of 36 original instances in the [Unix epoch replay](FOLLOWUP82-EPOCH.json), up from 27. Six return Unsupported. The date comparison in d4_3_15ii11 still differs from its invalid expectation at the Unix epoch. In the [1 January 2001 UTC replay](FOLLOWUP82-REPLAY.json) it fails as expected, bringing the match count to 30. Both sessions agree. Signed beta.11 gives identical results at both times.

All [64 controls](FOLLOWUP82-CONTROLS.json) match. The original open015 instance is invalid because the restriction removes b from the sequence and the wildcard excludes its namespace. A separate valid control omits b. XML export and typed readback verified that control and the original open028 extension, including the final suffix values. The shared limit counts every direct child, including wildcard matches.

The [qualification receipt](FOLLOWUP82-QUALIFICATION.json) records 34,545 passing source tests. All 32,120 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain, with 32 new checks. The public API is unchanged. Signed beta.11 remains the baseline.

## Mixed and default suffix diagnostics

The [64 separate probes](FOLLOWUP82-NEXT.json) isolate the remaining mixed restriction and default suffix cases. Both sessions [stop at compilation](FOLLOWUP82-NEXT-RESULTS.json) in all cases. For open021, all 48 mixed cases report an unsupported schema attribute. This holds with either placement of mixed, both suffix and interleave modes and both leading maxima.

For s3_4_1v05 and s3_4_1v06 the other 16 probes compare direct and closed-catalog loading. Catalog assembly expects a bare sequence when applying the default suffix. Direct loading also refuses both derived xs:all shapes. Check the two paths separately and retain controls for missing required members and premature wildcard elements.
