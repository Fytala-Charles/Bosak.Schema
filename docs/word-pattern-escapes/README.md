# XSD word and nonword escapes

The existing SP-053 string-pattern case refused a schema using \w. Its original schema and XML instance are preserved. Both public facades now compile the schema and assess the instance as Valid, retaining its string value.

The matcher uses Unicode Letter, Mark, Number and Symbol categories for \w and their complement for \W. The tests include a supplementary-plane letter, a combining mark, a superscript number, an emoji, a connector punctuation character, a separator and a format character. Both escapes use the automaton's existing Unicode scalar iteration and budget accounting. [Specification adoption](ADOPTION.md) · [Frozen replay](REPLAY-SUMMARY.json)

All 31,559 Release source tests passed, including 2,254 internal and 29,305 public tests. The 748 frozen conformance cases and eight release-scope observations reproduced the digit-escape baseline results with zero errors.
