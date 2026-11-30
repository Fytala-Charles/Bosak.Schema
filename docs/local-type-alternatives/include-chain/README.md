# Conditional type tables across an include chain

Both catalog facades support the existing bounded conditional tables across up to two consecutive same-namespace includes. The supplied catalog contains exactly the visited documents. Branching, cycles, imports, chameleon projection and catalog default groups stay outside this profile. When namespace isolation is needed, the wrapper uses a shared XML Schema binding and each component keeps its source bindings.

The authored trials use a relative include from a subdirectory and three different source namespace contexts. They also exercise a branching catalog with the same documents and a bare type QName that would resolve only if the leaf incorrectly inherited the catalog root’s default namespace.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
