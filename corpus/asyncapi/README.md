# AsyncAPI corpus

The cases of the diagram type `asyncapi`, STM's own, which draws an AsyncAPI 2.x or 3.x document one level at a time.
mermaid.js has no such type, so a case has no oracle files, and the conformance harness, which reads `.mmd` cases, does
not read these. Every document is written for this corpus.

| File | What it is |
|---|---|
| `shop.yaml` | A shop's events: a channel that is sent to and received from, one that is a `$ref`, one with no address, one with no operation, a reply, parameters, traits and a default content type |
| `shop.json` | The same document in JSON, written from `shop.yaml` |
| `shop-2.yaml` | The same API in AsyncAPI 2.6, without what 2.x cannot say: the reply, the channel without an address and the messages of a channel with no operation |
| `formats.yaml` | A payload in each kind of schema format: Avro inline, of the components and in a file, Protocol Buffers, a custom one, JSON Schema and AsyncAPI's own. Its item has a `discriminator` |
| `long-lists.yaml` | Channels, operations, messages and fields that page, with addresses, summaries and names longer than their rows |
| `drill.yaml` | A document whose animation drills from a channel to the schema of a payload's field, and back up |
| `drill-2.yaml` | The same in AsyncAPI 2.4, whose channels are addresses: a `oneOf` of messages, operations and messages with no id, a payload in an Avro file, a parameter with a schema and a trait that replaces a content type |

`AsyncApiCorpusTests` in `tests/SplashTheMusical.Tests/AsyncApi` draws a level of each kind of each case in every look
and both SVG outputs, holds the JSON twin to the YAML's drawing, and writes each case back to its own text.
`AsyncApiLevelsTests` there holds the rows of each level, and `AsyncApiReaderTests` the model, the traits and each error.
`AsyncApiTwoTests` holds the rules of 2.x, and `shop-2.yaml`'s chips, operations and messages to `shop.yaml`'s.
