# GraphQL corpus

The cases of the diagram type `graphql`, STM's own, which draws a GraphQL schema one level at a time. mermaid.js has no
such type, so a case has no oracle files, and the conformance harness, which reads `.mmd` cases, does not read these.
Every schema is written for this corpus. A `.graphql` file is read after the keyword line `graphql`, as `stm` reads it.

| File | What it is |
|---|---|
| `shop.graphql` | A schema with every kind of type: fields with and without arguments, defaults, descriptions, deprecated fields, an interface, a union, types that name each other, and an input that names itself |
| `library.graphql` | Operations whose types have other names, an extension of each kind, one of them before its definition, an interface of an interface, directives with their definitions, and an argument named `returns` |
| `split.graphql` | One file of a schema that is split over several, so the definitions of some names are missing. It reads with warnings |
| `long-rows.graphql` | Names, types, defaults, descriptions, directives and lists of arguments longer than their rows, and arguments and values with the name of their row |
| `drill.txt` | A whole source, whose animation drills from a query through the type it returns to that type's customer, and back up |

`GraphQLCorpusTests` in `tests/SplashTheMusical.Tests/GraphQL` draws every level of each case in every look and both SVG
outputs, and writes each case back to its own text. `GraphQLLevelsTests` there holds the rows of the levels and each
warning, and `GraphQLReaderTests` and `GraphQLProblemTests` what the reader keeps and refuses.
