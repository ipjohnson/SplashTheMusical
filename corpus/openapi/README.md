# OpenAPI corpus

The cases of the diagram type `openapi`, STM's own, which draws an OpenAPI 3.0 or 3.1 spec one level at a time.
mermaid.js has no such type, so a case has no oracle files, and the conformance harness, which reads `.mmd` cases, does
not read these.

| File | What it is |
|---|---|
| `plans.yaml` | A small spec of paths, operations, parameters, bodies and responses, with `$ref`s to each kind of component and error responses that fold |
| `plans.json` | The same spec in JSON, written from `plans.yaml` |
| `long-lists.yaml` | A spec whose Paths level, parameters and responses are longer than the frame, so they page |

`OpenApiCorpusTests` in `tests/SplashTheMusical.Tests/OpenApi` draws a level of each kind of each case in every look
and both SVG outputs, holds the JSON twin to the YAML's drawing, and writes each case back to its own text.
`OpenApiLevelsTests` there holds the rows of each level.
