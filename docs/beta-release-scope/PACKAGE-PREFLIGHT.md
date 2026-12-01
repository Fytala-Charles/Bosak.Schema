# 0.56.0 package preparation preflight

The qualification overlay package records predecessor `83b0279` in NuGet repository metadata. Keep it as historical qualification evidence. The final package needs a repository commit that matches the exact merged source used for the build.

A clean local rehearsal packed pushed head `d3bfa3a093874f01c8913d538b9f02207bd9772c` with that exact repository commit. MinVer produced `0.56.0-alpha.0.118` despite the attempted version override. The archive contained the four direct Core 1.86.0 dependencies, legal files, package README, XML API documentation and one Schema DLL. A fresh offline restore verified the Schema DLL and all nine Core DLLs and passed both invoice facades. The rehearsal is local. [Artifact and smoke receipt](PACKAGE-PREFLIGHT.json)

## Inputs to the hosted preparation

| Input | Requirement |
|---|---|
| Product source | Merged, reviewed source for the bounded profile. Verify the archive repository commit against it. |
| Version | Decide whether to use a beta tag after the consumer and compatibility review. Confirm the actual packed version against the approved tag. |
| Controller | Prepare and review a new controller revision with the selected source, tag, version, dependency baseline and qualification counts. The existing workflow and verifier are pinned to beta.1 and Core 1.81.2. |
| Consumer and compatibility | The owner approved the public invoice gate and the observed namespaced decimal behavior. |
| Artifact | Run hosted preparation against the approved inputs, review the exact package and manifest hashes, and approve publication separately. |

[Full release gates](RELEASE-056.md) · [Publication precedent](../BETA1_RELEASE.md)
