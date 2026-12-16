# Mixed empty restrictions and default suffixes on derived all groups

Recorded before implementation on 15 December 2026 at Schema revision `8e8030149efcb7ca78e57213f59af1e484bdd350`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.4.2, 3.4.4 and 3.4.6 for mixed complex content, default open content and derivation, 3.8 and 3.9 for unordered groups and emptiable sequences, and 3.10 for wildcard matching and lax assessment. Apply [XDM 3.1, 21 March 2017](https://www.w3.org/TR/2017/REC-xpath-datamodel-31-20170321/) section 3.3.1.2 for the typed value of mixed content.

* Restrict a mixed named base with an entirely optional sequence and a disjoint lax suffix to mixed text and an empty sequence. Permit suffix or interleave only with a contained namespace set. Preserve text and original element order.
* Project an unrestricted lax default suffix on the enclosing sequence and on a derived integer all group without replacing explicit base open content. Require all declared members before suffix attribution. Check direct and closed-catalog loading.
* Preserve the bounded assessment model. General wildcard composition, arbitrary particles and general mixed restrictions are outside this change.

[Original cases](FOLLOWUP73-MANIFEST.json) and [separate controls](FOLLOWUP82-NEXT.json) supply the fixture evidence. Keep both dated review contexts.

## Local qualification

Unpublished `0.56.0-beta.11.83` matches 32 of 36 original instances in the [Unix epoch replay](FOLLOWUP83-EPOCH.json), up from 29. The date comparison in d4_3_15ii11 returns valid at the epoch and invalid as expected in the [1 January 2001 UTC replay](FOLLOWUP83-REPLAY.json), bringing the latter count to 33. Both sessions agree. Three cases return Unsupported in both contexts.

All [64 controls](FOLLOWUP83-CONTROLS.json) match. XML export and typed readback verified open021 with mixed text and child values 42 and 97, plus nested integer and suffix values in s3_4_1v05 and s3_4_1v06. Mixed content reserves one of the 16 assessed values for its aggregate string. Inner and outer suffix values share the same assessment budget in the derived group cases.

The [qualification receipt](FOLLOWUP83-QUALIFICATION.json) records 34,579 passing source tests including 34 new checks. All 32,154 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain. The public API is unchanged. Signed beta.11 remains the publication baseline.

## Identity constraint diagnostics

Of [90 separate probes](FOLLOWUP83-NEXT.json), [15 match and 75 return Unsupported at compilation](FOLLOWUP83-NEXT-RESULTS.json). Plain string sequences work with finite and unbounded occurrence limits. Adding constraints fails with either selector spelling. Start with idK005 and distinguish string values such as 01 and 1 when matching keys to references.

For addB047, plain finite integer cases match. Inline constraints on named types and unbounded integer sequences remain unsupported. Test numeric equality across lexical forms separately. For idH028, the catalog path requires a bare restriction where the schema uses an extension. Expanded reverse references also encounter structural or occurrence limits.
