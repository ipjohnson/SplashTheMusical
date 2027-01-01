# XSD corpus

The cases of the diagram type `xsd`, STM's own, which draws an XML Schema one level at a time. STM reads the type and
does not draw it yet. mermaid.js has no such type, so a case has no oracle files, and the conformance harness, which
reads `.mmd` cases, does not read these. Every schema is written for this corpus. An `.xsd` file is read after the
keyword line `xsd`.

| File | What it is |
|---|---|
| `orders.xsd` | XML Schema 1.0 with the prefix `xs`: each kind of component, each derivation, types in place, substitution, occurrence, wildcards and annotations |
| `library.xsd` | XML Schema as the default namespace, with an `include`, two `import`s and a `redefine`, whose names are in other files |
| `garden.xsd` | The target namespace as the default one, a declared encoding that is not UTF-8, a name that is not ASCII, and what STM reads past: a notation and XML Schema 1.1's open content, assertions and alternatives |

`XsdReaderTests` in `tests/SplashTheMusical.Tests/Xsd` holds what STM reads of each case, and `XsdProblemTests` there
each problem.
