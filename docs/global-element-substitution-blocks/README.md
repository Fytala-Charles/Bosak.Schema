# Explicit block controls on global atomic elements

Supported global atomic-typed element declarations now retain an explicit block setting. A head with substitution blocked keeps its own name in sequence, choice and all reference particles and excludes direct member alternatives. Affiliation and independent member assessment still work. Restriction blocks otherwise admitted restricted xsi:type overrides on the actual declaration, including when it is reached through a particle reference. Selecting the declared type itself remains valid.

The native parser recognizes the standard block tokens and #all. The extension flag has no effect in the admitted atomic override profile. Tests distinguish the effects of individual and combined tokens, verify direct member assessment, and reject malformed token lists.

The catalog checks confirm that a blocked head reference admits its head, an independently assessed member still validates, and a member in the blocked particle is invalid through both facades and all three supported compositors. All 748 frozen case rows and eight release-scope observations reproduced the previous candidate. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Catalog replay](CATALOG-REPLAY.json)

Schema block defaults and block attributes on local, complex or compound elements remain outside the bounded profile.

All 31,709 Release source tests passed (2,329 internal and 29,380 public).
