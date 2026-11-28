# Pinned upstream catalog dependency recovery

Recovered the exact upstream dependency closure at 7bc3365c652a322f3d762021b3879eb92dae7e30: 14 original schema files (eight roots plus six dependencies), three original license/notice files and separately hash-recorded linked W3C license text. Git blob SHA1 and SHA256 provenance verify every imported file. One referenced Japanese path is absent at that pin and one import has no original location; neither is guessed. Through both qualified 0.54 facades, all 11 original cases remain Unsupported with recovered catalogs, as in root-only controls; there are zero mismatches or harness errors. Four roots expose chameleon restrictions, one assembles then reaches a version-controlled future facet, one retains the defaultAttributes assembly gap and two retain relative namespace restrictions. Production implementation/API/Core/version/controller are unchanged by this recovery. Full source 31,378 / package 29,155 qualification is reused from the preceding production suffix delivery, not rerun locally here.

- [Recovery provenance](RECOVERY.json), [upstream commit](UPSTREAM-COMMIT.json), [original cases/status](ORIGINAL-CASES.json)
- [Catalog trials](CATALOG-TRIALS.json), [findings](FINDINGS.md), [current matrix](CURRENT-MATRIX.json)
- [Licensing and attribution](LICENSING.md), [guide](GUIDE.md), [next contract](NEXT-CONTRACT.md)
- [Evidence basis](EVIDENCE-BASIS.json), [review pins](REVIEW-PINS.json), [review](REVIEW.json)

Run `python docs/catalog-dependency-recovery/validate.py` offline. Original frozen cohorts and earlier dossiers remain immutable. Trial counts repeat both facades and two catalog configurations; they are not a specification denominator. This recovery adopts no new engine semantics and publishes no package.
