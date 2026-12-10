# Bosak.Schema beta.11 hosted preparation

Preparation run 48518129623 completed successfully on its first attempt with publication disabled. The controller is accepted commit 85638b1678f1656d25a7d485826bf10aec51e89c from PR #199. The annotated tag v0.56.0-beta.11 identifies the reviewed source commit 212d8a063df04ccc9e19d1e367bbfdced79a80a2 and tree 1ddcd901bf1b2648ff7bb13b84137e6b49f9012f. [Preparation run](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/48518129623)

Independent verification reproduced the sealed manifest byte for byte from the hosted archive and qualification receipts. All nine signed Core 1.86.0 dependency archives match the local qualification. Reflection against signed beta.10 shows the same 55 exported types and 663 public member rows. The hosted run passed 33,291 source tests, 30,879 package-only consumers, and the retained compatibility lanes.

Both frozen replay reports match the local qualification byte for byte using the DLL extracted from this exact hosted archive. Both facades agree on 79 of 79 gap-focused matches and 747 of 748 earlier matches. The notation expectation discrepancy retains its recorded outcome. [Earlier-sample disposition](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md)

| Artifact | SHA-256 |
| --- | --- |
| Release manifest | `7463e9250f3bf20d99696e71fd4b507bd8f212b07453d10d9937fbcfc5f6da9e` |
| NuGet package | `6debcc8ae5fec94050c0c23783870ec6a38a61cda004229f38621cc98b274847` |
| Bosak.Schema DLL | `d3f61c6911870400f1b9687d594e1c5fb71db846ee6f2f0e58b4276727fd8d33` |

Publication requires approval of this exact preparation run and manifest hash. [Hosted receipt](BETA11-HOSTED-PREPARATION.json) [Local qualification](BETA11-LOCAL-QUALIFICATION.md)

## Registry publication

NuGet accepted the sealed archive in publication run 48521368100. The hosted publisher used preparation run 48518129623 and the approved manifest hash above. The public download verifies with the NuGet repository signature. Every sealed package entry matches byte for byte, and both frozen samples replay identically on the signed archive DLL. [NuGet package](https://www.nuget.org/packages/Bosak.Schema/0.56.0-beta.11) [Publication run](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/48521368100)

Signed registry archive SHA-256 `bd317cf092eae7aa7f27801c23d54d02998672d2182a91aad82026e804d1eb02`.

A fresh NuGet.org restore selected the exact signed package and the same nine Core archives. All 30,879 package-only consumer tests passed with the same test inventory as the local qualification. [Publication receipt](BETA11-PUBLICATION.json)
