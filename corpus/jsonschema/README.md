# JSON Schema corpus

The cases of the diagram type `jsonschema`, STM's own, which draws a JSON Schema one level at a time. mermaid.js has no
such type, so a case has no oracle files, and the conformance harness, which reads `.mmd` cases, does not read these.

| File | What it is |
|---|---|
| `user.schema.json` | A schema of draft 2020-12 with a field of each kind: constraints, formats, nullable, readOnly, writeOnly, deprecated, an enum, an inline object, and a `$ref` and an array of one |
| `draft-04.json` | What draft 4 writes its own way: `id`, `definitions`, a boolean `exclusiveMinimum`, `items` as a list, and `dependencies` with a list and with a schema |
| `draft-07.yaml` | Draft 7's `const`, and `if`, `then` and `else` beside a second `if` in an `allOf` |
| `draft-2019-09.json` | Draft 2019-09's `$anchor`, keywords beside a `$ref`, `dependentRequired`, `dependentSchemas`, `unevaluatedProperties` and `$recursiveRef` |
| `draft-2020-12.yaml` | Draft 2020-12's `prefixItems`, boolean schemas, `patternProperties`, `propertyNames`, `contains`, `not`, and a `$ref` to a schema out of the document, which is a warning |
| `definitions.yaml` | A root that holds only `$defs`, more of them than a page shows |
| `cycle.json` | A schema that references itself through two others |
| `keyword.yaml` | A schema with no `$schema`, which the keyword line `jsonschema` names |
| `constraints.yaml` | Constraints that a row cuts: a long `pattern` of a field, of an array's items, of a member and beside a `$ref`, one over several rows, and a row with no room for a short one |
| `drill.yaml` | A schema whose animation drills from the root through two schemas, and back up |

`JsonSchemaCorpusTests` in `tests/SplashTheMusical.Tests/JsonSchema` draws every level of each case in every look and
both SVG outputs, and writes each case back to its own text. `JsonSchemaLevelsTests` there holds the rows of the levels,
`JsonSchemaConstraintsTests` the levels of cut constraints, `JsonSchemaReferenceTests` how a `$ref` resolves in each
draft, and `JsonSchemaDetectionTests` which documents are schemas.
