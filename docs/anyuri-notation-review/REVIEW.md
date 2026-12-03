# Review of the anyURI_a002 notation fixture

The current W3C xsdtests default branch `master`, fetched on 3 December 2026 at `7bc3365c652a322f3d762021b3879eb92dae7e30`, still marks both the schema and instance valid. Its metadata describes a test of non-ASCII URI values across several schema constructs. The fetched metadata, schema, and instance match the frozen local copies after line-ending normalization. [Upstream schema](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/datatypes/Facets/anyURI/anyURI_a002.xsd) [Upstream metadata](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/msMeta/DataTypes_w3c.xml) [Recorded hashes and replay](REVIEW-EVIDENCE.json)

XSD 1.1 Structures section 3.14.2 gives the notation's `public` attribute the representation type `token` and maps its value to the component's public identifier. Section 3.14.1 defines that component property by reference to XML's public-identifier grammar. XML 1.0 and XML 1.1 production 13 both limit the character repertoire to specific ASCII characters. The fixture's first four public-identifier characters are U+540D, U+524D, U+7A7A and U+9593. The `system` attribute is the notation's `anyURI` field. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) [XML 1.0 production 13](https://www.w3.org/TR/2008/REC-xml-20081126/#NT-PubidChar) [XML 1.1 production 13](https://www.w3.org/TR/2006/REC-xml11-20060816/#NT-PubidChar)

## Proposed upstream correction

Set only the notation's `public` attribute to `image/jpeg`. Preserve the non-ASCII `system` value, the other URI fields, the instance, and both valid expectations. This retains the original URI coverage and brings the public identifier within XML's character repertoire.

Both Bosak native facades assembled the freshly fetched original schema and returned Unsupported at its notation public identifier. With the proposed single-attribute edit, both compiled the complete catalog, validated the original instance, and exported equivalent XML. These are local observations on the recorded candidate binary. [Recorded hashes and replay](REVIEW-EVIDENCE.json)

Retain the frozen test and current engine behavior while seeking upstream agreement. Refresh the upstream default branch again before any submission, as required by the contribution workflow. [W3C test-suite process](https://github.com/w3c/xsdtests/tree/7bc3365c652a322f3d762021b3879eb92dae7e30#process)

## Prepared patch

The local contribution branch `fix/anyuri-a002-public-id` starts at the refreshed W3C default revision recorded above. The patch changes one line in the schema, passes the Git diff and reverse-application checks, and reproduces the corrected schema hash from both facade replays. [Upstream patch](UPSTREAM.patch)

The patch has zero context lines so it carries no unrelated upstream whitespace. Check it from the pinned upstream tree with `git apply --unidiff-zero --check UPSTREAM.patch`.
