# XSD corpus

The cases of the diagram type `xsd`, STM's own, which draws an XML Schema one level at a time. mermaid.js has no such
type, so a case has no oracle files, and the conformance harness, which reads `.mmd` cases, does not read these. Every
schema is written for this corpus. An `.xsd` file is read after the keyword line `xsd`, as `stm` reads it.

| File | What it is |
|---|---|
| `orders.xsd` | XML Schema 1.0 with the prefix `xs`: each kind of component, each derivation, types in place, substitution, occurrence, wildcards and annotations |
| `library.xsd` | XML Schema as the default namespace, with an `include`, two `import`s and a `redefine`, whose names are in other files |
| `garden.xsd` | The target namespace as the default one, a declared encoding that is not UTF-8, a name that is not ASCII, and what STM reads past: a notation and XML Schema 1.1's open content, assertions and alternatives |
| `nested.xsd` | Types in place, an element that holds itself, groups in groups deeper than a level shows, a chain of extensions, a restriction that changes a part of an attribute group, and an element and a type of one name |
| `long-rows.xsd` | Names, types, descriptions, values and numbers longer than their rows, a choice that goes on over the page, and elements with the names of badges and of their own first value |
| `drill.txt` | A whole source, whose animation drills from an order through an extended type to a simple type, and back up |

`XsdCorpusTests` in `tests/SplashTheMusical.Tests/Xsd` draws every level of each case in every look and both SVG outputs,
and writes each case back to its own text. `XsdLevelsTests` there holds the rows of the levels, `XsdReaderTests` what STM
reads of the first three cases, and `XsdProblemTests` each problem.
