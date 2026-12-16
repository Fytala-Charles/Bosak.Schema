# Descendant count and preceding-axis preflight

The original assertions were extracted from the pinned `assert005`
schema and evaluated separately with the qualified Core 1.86.0 XPath
engine. They ran on detached copies of each original or authored
`inner` element. The existing Schema package separately checked the
same documents with the assertions removed. The original XML and schema
bytes match the fixture manifest, and five Core DLL identities match
the qualified dependency archives. [Fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) ·
[Schema and Core qualification](ASSERT005-INNER-ATTRIBUTES-OUTER-QUALIFICATION.json)

The two original expressions are `count(.//b) le 4` and
`not(a[preceding::a[not(b)]])`. In the negative original, the counts
are zero for all three inner owners. The preceding assertion fails
only on the third owner, which has two empty `a` children. In the
positive original, both assertions pass on both owners. Evaluating with
the attached document as a contrast also rejects the second owner in the
negative original, because it can see the first owner's empty `a`.
The authored cross-owner control isolates the same difference with a
valid later owner. Assertion evaluation must use the owner as the root
of its context tree. [XSD 1.1 Structures §3.13.4.1](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-assertion) ·
[XPath 2.0 axes](https://www.w3.org/TR/2010/REC-xpath20-20101214/#axes)

| Authored control | Descendant count | Preceding assertion |
| --- | --- | --- |
| Four leaves across two containers | Pass | Pass |
| Five leaves across two nonempty containers | Fail | Pass |
| Empty container before a nonempty one | Pass | Fail |
| Trailing empty container | Pass | Pass |
| Single empty container or no containers | Pass | Pass |
| Three leaves in each of two owners | Pass independently | Pass independently |
| Early empty container and five leaves later in the same owner | Fail | Fail |

Across 11 documents and 16 owners, both detached XPath results agree
with a proposed bounded traversal. The same results reproduce the
two original document outcomes. Both Schema facades agree on 34
compilation and assessment observations. All 22 assertion-free runs
validate, and all 12 assertion-bearing compilations remain Unsupported,
including the count-only and preceding-only schema variants.
[XPath request](ASSERT005-ASSERTION-ORACLE-REQUEST.json) ·
[XPath results](ASSERT005-ASSERTION-ORACLE-RESULTS.json) ·
[Schema request](ASSERT005-ASSERTION-SCHEMA-REQUEST.json) ·
[Schema replay](ASSERT005-ASSERTION-SCHEMA-REPLAY.json) ·
[Oracle source](ASSERT005-ASSERTION-ORACLE.cs.txt) ·
[Oracle project](ASSERT005-ASSERTION-ORACLE.csproj.txt)

## Proposed implementation order

1. Record adoption for the two exact expression forms and their original
   name bindings on the already qualified owner. Retain the existing
   owner, leaf and representation checks.
2. Qualify descendant counting independently, then the owner-local
   preceding assertion. In the qualified shape, all selected `a`
   elements are direct children, and each `b` is a direct leaf child
   of one `a`. The two expressions therefore reduce to a leaf count
   and requiring that no later `a` follow an `a` with no `b`.
   Keep that reduction scoped to the qualified shape.
3. Replay the combined schema against the authored controls and both
   unchanged originals on both facades and compilation routes.
   Compare the frozen reports and qualify the exact package.
