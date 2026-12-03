# Bosak.Schema chameleon integration candidate

The integration contains the six commits from the published baseline through the ctE019 fix. The base is main at 5495164097f2fa84e8c5c0d624ff19ef1a18833d. The tested implementation is 139b1cd81bf6de018ed7478191b9c8250807671b, tree 83b9985c0537a53dd8092f87de7ee014c75ec6b7. Its source suite passed 31,979 Release tests. The dependency pins and public API declarations are unchanged.

The exact local 0.56.0-beta.3.7 package matched the implementation across 756 single-document and beta-scope observations and 50 recovered-catalog observations. Compared with published beta.3, the only outcome changes are six newly admitted original cases through both facades. They cover wild011, wild012, ctE018 and ctE019. Nine of eleven recovered original IDs now match through both facades. The two remaining cases, schE4 and anyURI_a002, require separate relative-namespace and catalog resolution review.

The package-only restore verified exact Schema bytes and all nine Core 1.86.0 dependency signatures and loaded payloads. [Package identity and catalog admissions](PACKAGE-SUMMARY.json) [Replay totals](REPLAY-SUMMARY.json)

After integration, the exact beta.4 candidate requires a build and qualification from the merged commit.

All 29,626 Release package-consumer tests passed against the exact local archive.
