# XSD Unicode block escapes

The bounded matcher now resolves positive and complement block escapes against an embedded Unicode 17.0.0 block table. It also recognizes the historical Greek, CombiningMarksforSymbols and PrivateUse names listed in the XSD Recommendation. Syntactically valid unknown blocks match any scalar for both escape forms, as specified by XSD's default. The native matcher emits no optional warning for an unknown name.

The Unicode data and license are embedded in the assembly, and the NuGet archive includes the data license. Tests exercise block edges, case sensitivity, supplementary-plane matching, historical names, and block membership in a subtraction. [Specification and data pins](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json)

All 748 frozen conformance cases and eight release-scope observations reproduced the category-escape baseline. The local package smoke replay verified Valid and Invalid instances for block and subtraction patterns through both public catalog facades. [Package smoke results](PACKAGE-SMOKE.json)

All 31,629 Release source tests passed (2,324 internal and 29,305 public). Both projects and the frozen replay used the same Schema DLL SHA-256 recorded in the replay summary.
