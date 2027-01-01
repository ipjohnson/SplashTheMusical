# The asyncapi diagram type

STM draws an AsyncAPI 2.x or 3.x document, in YAML or JSON, one level at a time. The top level lists the channels. A
channel's level lists its operations, messages and parameters, an operation's level lists its messages and its reply,
and a message's level lists its payload, headers, content type and correlation id. The payload and the headers open the
levels of their schemas, as in [the openapi type](openapi.md#schema-levels).

The type is STM's own. mermaid.js has no such type, so a document has no oracle, no L-level ledger and no case in the
conformance harness. Its cases are in [corpus/asyncapi](../corpus/asyncapi/README.md). The design is
ipjohnson/SplashTheMusical#1160, and the rules are those of the
[AsyncAPI 2.6](https://github.com/asyncapi/spec/blob/v2.6.0/spec/asyncapi.md),
[3.0](https://github.com/asyncapi/spec/blob/v3.0.0/spec/asyncapi.md) and
[3.1](https://github.com/asyncapi/spec/blob/v3.1.0/spec/asyncapi.md) specifications and of the
[migration notes to 3.0](https://www.asyncapi.com/docs/migration/migrating-to-v3).

## What an author and a host get

A document draws unchanged. STM knows it by its first key: YAML whose first key is `asyncapi`, after any comment lines,
or a JSON object with an `asyncapi` key. No keyword line goes before it, and front matter is optional. A YAML document
that starts with `---` needs front matter before it, as an OpenAPI spec does. `stm` reads a `.yaml` file with front
matter as a stream of YAML documents, so a document with front matter goes in a `.mmd` file. `Mermaid.Write` writes a
document back as it is.

```bash
stm render events.asyncapi.yaml -o channels.svg
stm render events.asyncapi.yaml --focus 'orderPlaced > announceOrder > OrderPlaced > payload' -o order.svg
```

The first command draws the channels. The second names a trail of rows, and draws the level at its end. In a 2.x
document a channel's name is its address, so the trail starts with it: `'shop.orders.{region}.placed > announceOrder'`.

Any minor version of 2 or 3 is read. Another version is an error at its value that names the versions STM reads.

`Mermaid.CoreModules` lists the type, so every host of STM draws it, and the viewers drill through it.
`RenderOptions.Focus`, `LevelPage`, `LevelFilter`, `Mermaid.Level` and the animation's `drill` steps work as they do
[for a spec](openapi.md#what-an-author-and-a-host-get).

## The levels

`AsyncApiReader` reads a document into an `AsyncApiModel`: channels, each with its operations, messages and parameters.
The model does not show the version of AsyncAPI it came from. `AsyncApiLevels` maps the model onto a `LevelTree`.

| Level | Its rows |
|---|---|
| Channels | A row per channel: its address with each `{param}` as a dark pill, a green `send` chip and a blue `receive` chip for the actions of its operations, and a count such as `2 operations · 2 messages`. An address too long for the row is cut, and the chips stay. A channel whose address is `null` or missing shows its name and the badge `no address`. A channel with no operation has no chip. |
| A channel | A row per operation: its name, its action, its summary, the name of its message or how many it has, and the badge `reply` when it has one. Then `messages` and `parameters`, with the names as chips. |
| An operation | A row per message, then `reply`. The title is the action and the address, such as `send shop.orders`. |
| A reply | A row per message, then the `channel` it is on and the `address` that a message gives for it. |
| Messages | A row per message: its name, its summary and its payload's type. |
| Parameters | A row per parameter: its name, the values of its `enum` as chips, its type, its description and its `location`. A parameter of 2.x with a schema of `components` opens it. |
| A message | `payload`, `headers`, `content type` and `correlation id`, each when the message has it. A content type from the document's `defaultContentType` has the badge `default`. |
| A schema | Its fields, with the switch of two filters, `required` and `all`. |

A summary is the first line of the object's `summary`, or else of its `title`, or else of its `description`.

## The rules of 3.x

- **Channels and operations.** An operation's `channel` is a `$ref` to one of the document's `channels`. A `$ref` to a
  channel of `components` that one of them is a `$ref` to names the same channel. Any other is an error.
- **Messages.** An operation's `messages` are `$ref`s to messages of its channel. An operation without the key has all
  the messages of its channel, and `messages: []` is none, as 3.1 says. A reply follows the same rule with its own
  channel. A `$ref` straight to `components.messages`, which the specification does not allow, is read as the message
  it names.
- **Pointers through a `$ref`.** `#/channels/orders/messages/Placed` resolves when the channel `orders` is itself a
  `$ref`.
- **Traits.** The traits of an operation or a message merge in their order with JSON Merge Patch, and the object merges
  last, so a trait never replaces what the object says. The fields of a trait's headers join the message's own.
- **Schema formats.** A payload or headers may be an object of `schemaFormat` and `schema`. AsyncAPI's own format, JSON
  Schema and OpenAPI's schema open their levels. Any other format is a row with the format's name, `Avro`, `Protobuf`,
  `RAML` or its media type, and the `schemaFormat` as the document writes it. The row opens nothing.
- **References to a file.** A `$ref` to another file is an error that names it. A `$ref` inside a schema of a format STM
  does not read is part of that schema, so it is no error.
- **Discriminator.** AsyncAPI's `discriminator` is the name of a field. That field has the badge `discriminator`.

## The rules of 2.x

The 2.x reader fills the same model, so the same API draws the same chips, operations and messages in either version.
`corpus/asyncapi/shop-2.yaml` is `shop.yaml` in 2.6, and `AsyncApiTwoTests` holds the two to each other.

- **Publish and subscribe.** They say what others do on the channel, and the chips say what the application does. So
  `publish` is a `receive`, because the specification calls its messages "consumed by the application from the channel".
  `subscribe` is a `send`, because its messages are "produced by the application and sent to the channel".
- **Channels.** A channel's key is its address, which is also its name.
- **Operations.** An operation's name is its `operationId`, or else the word `publish` or `subscribe`. They are listed
  in the document's order.
- **Messages.** An operation's `message` is one message, or several in a `oneOf`. A message's name is its `messageId`,
  or else its name in `components.messages`, or else its `name`, or else `message`. A second message of one name on the
  channel is `message 2`. A channel's messages are those of its two operations, and one that both use is listed once.
- **Traits.** They merge with JSON Merge Patch as in 3.x, and the other way round: a trait replaces what the object
  says. The migration notes describe this under "New trait behavior".
- **Schema formats.** `schemaFormat` is a key of the message or its trait and says how the payload is written. The
  headers are always AsyncAPI's own schema. A `$ref` in a payload of a format STM does not read is not checked, so one
  to an Avro file is no error.
- **Parameters.** A parameter has a `schema`, which gives its type and its `enum`.
- **Replies.** 2.x has none.

## The focus

A focus is a trail of row keys from the Channels level down, with `>` between them. A channel's key is its name in the
document and not its address, so `orderPlaced > announceOrder` still names its level when the address changes. An
operation's and a message's key is its name too. A `>` or a `\` in a name is written `\>` or `\\`. When a document names
an operation `messages` or a message `reply`, the row of that name that STM adds has the key `messages 2` or `reply 2`.

## The asyncapi block

The config's `asyncapi` block sets the level a static drawing shows and the frame's size, with the keys `focus`,
`width`, `height` and `rows` of [the openapi block](openapi.md#the-openapi-block).

```yaml
---
config:
  asyncapi:
    focus: orderPlaced > announceOrder
    rows: 10
---
asyncapi: 3.0.0
...
```

## Decisions

The owner's words are of Dec 31, 2026: "OpenApi documents I think turned out really well. What other schema document
types can we parse easily to build these type of mockups or diagrams?" The Program Manager's picks are those of #1160
and the plan it is part of. The others are this document's, and a review of it can change any of them.

| # | Decision | Choice | Whose |
|---|---|---|---|
| 1 | The top level | The channels, by address, with a chip per action | The Program Manager's |
| 2 | How a document is known | By its first key, `asyncapi`, as `openapi` is | The Program Manager's |
| 3 | A channel's key in a focus | Its name, not its address | The Program Manager's |
| 4 | A payload in another schema format | A row that names the format and opens nothing | The Program Manager's |
| 5 | A `$ref` to another file | An error that names it | The Program Manager's |
| 6 | A `$ref` to a file inside an Avro or other schema | Not read, because the row opens nothing. The specification's own Avro example has one | This document's |
| 7 | JSON Schema's and OpenAPI's formats | Open their levels, because `SchemaLevels` reads their words | This document's |
| 8 | A channel's messages and parameters | One row each that opens the list, because an operation and a message often have one name, and a focus names a row by it | This document's |
| 9 | The colours of the actions | `send` green as POST, `receive` blue as GET | This document's |
| 10 | The switch of a schema | `required` and `all`. A message has no request and response | This document's |
| 11 | `publish` and `subscribe` of 2.x | `receive` and `send`, as the application does them | The Program Manager's |
| 12 | The name of a message of 2.x | `messageId` first, because 3.0's migration makes it the message's key | This document's |

## What is not built

- Bindings, servers, security schemes, tags, examples and external documentation.
- Operations, channels and messages of `components` that no channel uses.

## Where the code is

| File | What it does |
|---|---|
| `src/SplashTheMusical/Diagrams/AsyncApi/AsyncApiReader.cs` | Reads a document into the model, and checks the version and every `$ref` |
| `src/SplashTheMusical/Diagrams/AsyncApi/AsyncApiMapper.cs` | What the two versions share: the channels, and the errors of a value of the wrong shape |
| `src/SplashTheMusical/Diagrams/AsyncApi/AsyncApi2Mapper.cs` | Maps a 2.x document onto the model |
| `src/SplashTheMusical/Diagrams/AsyncApi/AsyncApi3Mapper.cs` | Maps a 3.x document onto the model |
| `src/SplashTheMusical/Diagrams/AsyncApi/AsyncApiModel.cs` | The channels, operations, messages, parameters and replies |
| `src/SplashTheMusical/Diagrams/AsyncApi/AsyncApiObject.cs` | An operation or a message with its traits merged |
| `src/SplashTheMusical/Diagrams/AsyncApi/AsyncApiSchema.cs` | A payload or headers, and the schema formats |
| `src/SplashTheMusical/Diagrams/AsyncApi/AsyncApiLevels.cs` | Maps the model onto the levels |
| `src/SplashTheMusical/Diagrams/AsyncApi/AsyncApiModule.cs` | The module: detects, reads and writes a document, and gives its levels |
| `src/SplashTheMusical/Schemas/DocumentKey.cs` | Knows a document by its first key, shared with `openapi` |
| `src/SplashTheMusical/Schemas/SchemaSource.cs` | Reads YAML or JSON with the place of each value, and checks each `$ref`, shared with `openapi` |
