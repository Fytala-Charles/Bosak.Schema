# Earlier-sample notation expectation discrepancy

The frozen earlier sample records the W3C instance `anyURI_a002_1337.v` as expected Valid. The unchanged schema and instance come from W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. Both Bosak.Schema facades assemble the closed catalog and return Unsupported during compilation with the diagnostic “Notation public identifier is outside the XML repertoire.”

XSD 1.1 Structures sections 3.14.1 and 3.14.6 require the notation's public identifier to be an XML publicID. XML 1.0 Fifth Edition production 13 defines the permitted characters. The fixture's Japanese public identifier falls outside that repertoire. The system identifier and anyURI enumeration have their own rules. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cNotation_Declarations) [XML 1.0 PubidChar](https://www.w3.org/TR/2008/REC-xml-20081126/#NT-PubidChar)

## Verification

The source reviewed in PR #197 at `e510c4f3cd693bdda280ca59c091770fe3620a85` reproduces the earlier report byte for byte. The original is the sole nonmatch among 748 cases. Both facades agree on the following controls.

| Schema or instance | Compilation | Assessment |
| --- | --- | --- |
| Original | Unsupported | Unavailable |
| ASCII public identifier | Valid | Valid |
| System identifier only | Valid | Valid |
| Unused notation omitted | Valid | Valid |
| ASCII public identifier and unlisted anyURI value | Valid | Invalid |

The control results isolate the disagreement to the original public identifier. Dataset metadata, original fixture bytes, the public-identifier guard, and the historical **747/748** count are preserved. Changing the upstream expectation or the fixture requires separate review. [Executed replay](EARLIER-SAMPLE-CONTROLS.json) [Prior adoption evidence](ADOPTION.md)

Earlier frozen replay SHA-256 `f980e4bc8d85603171914d5d1641e0b7f82f4cecc834c13cb3d4e25a77e0634f`. Diagnostic request SHA-256 `702c034eb98a21c33a73dc3a09f2d6dc6e4239cb4e5af22968d6efadf8d42170`.

PR #197 passed hosted CI and merged as f51b5f27f98bdafc9bd5a7db0bd8420b65df159f. Accepted main exactly matches the reviewed source tree, with 79 of 79 on the frozen gap-focused sample and 747 of 748 on the earlier sample. [Source review](https://github.com/Fytala-Charles/Bosak.Schema/pull/197)
