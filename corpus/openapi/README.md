# OpenAPI corpus

The cases of the diagram type `openapi`, STM's own, which draws an OpenAPI 3.0 or 3.1 spec one level at a time.
mermaid.js has no such type, so a case has no oracle files, and the conformance harness, which reads `.mmd` cases, does
not read these.

| File | What it is |
|---|---|
| `plans.yaml` | A small spec of paths, operations, parameters, bodies and responses, with `$ref`s to each kind of component and error responses that fold |
| `plans.json` | The same spec in JSON, written from `plans.yaml` |
| `long-lists.yaml` | A spec whose Paths level, parameters and responses are longer than the frame, so they page |
| `cells.yaml` | A schema with a field of each kind: required, readOnly, writeOnly, deprecated, an enum of more than 10 values, an enum schema, two of the ways 3.1 writes nullable, a format, an array, and inline objects that drill |
| `composition.yaml` | A 3.0 spec of `allOf`, `oneOf` and `anyOf`, with a discriminator, its mapping, an inline member and `nullable: true` |
| `cycle.yaml` | Schemas that refer to each other in cycles: a plan and its steps, a step and the next, and a team and its parent |
| `form-bodies.yaml` | A shop whose request bodies are forms: one by `$ref`, inline ones, a choice under a discriminator, and two with no form |
| `drill.yaml` | A spec whose animation drills from the paths through an operation and a response to two schemas, and back up |

`OpenApiCorpusTests` in `tests/SplashTheMusical.Tests/OpenApi` draws a level of each kind of each case in every look
and both SVG outputs, holds the JSON twin to the YAML's drawing, and writes each case back to its own text.
`OpenApiLevelsTests` there holds the rows of each path and operation level, and `OpenApiSchemaLevelsTests` the rows of
each schema level. `OpenApiDrillAnimationTests` holds the animation's `drill` steps in both players.

`MockupFromSpecTests` in `tests/SplashTheMusical.Tests/Mockups` writes the form of each body of each case as a mockup,
which has no problem in a light and a dark look.
