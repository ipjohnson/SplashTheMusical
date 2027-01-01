# The protobuf diagram type

STM draws a Protocol Buffers file, the text of a `.proto` file, one level at a time. The top level lists the services,
messages and enums of the package. A service lists its RPCs, an RPC opens its request and its response, and a message
lists its fields, each of which opens its type. A type that is already on the trail goes back up to it. The frame, the
breadcrumbs, the focus, the pages and the animation are those of [the OpenAPI type](openapi.md).

The type is STM's own. mermaid.js has no such type, so a file has no oracle and no L-level ledger. Its cases are in
[corpus/protobuf](../corpus/protobuf/README.md). The design is ipjohnson/SplashTheMusical#1164, and the rules are those of
the language specifications of [proto2](https://protobuf.dev/reference/protobuf/proto2-spec/),
[proto3](https://protobuf.dev/reference/protobuf/proto3-spec/) and
[editions](https://protobuf.dev/reference/protobuf/edition-2024-spec/).

## Contents

- [The module](#the-module)
- [How a file is known](#how-a-file-is-known)
- [The levels](#the-levels)
- [An RPC's row](#an-rpcs-row)
- [A field's row](#a-fields-row)
- [How a type's name is looked up](#how-a-types-name-is-looked-up)
- [Descriptions and options](#descriptions-and-options)
- [Problems](#problems)
- [The protobuf block](#the-protobuf-block)
- [What is not drawn](#what-is-not-drawn)
- [Decisions](#decisions)
- [Where the code is](#where-the-code-is)

## The module

`Mermaid.CoreModules` does not have this type, so a web page that draws no `.proto` file does not load its code. A host
adds `SchemaModules.Protobuf`, or every module of `SchemaModules.All`. .NET's `stm` and the npm `stm` have all of them.

```csharp
var stm = new Mermaid(modules: [SchemaModules.Protobuf]);
```

In TypeScript the module is the export `protobuf` of the subpath `splash-the-musical/schema-modules`, and in Dart it is
`SchemaModules.protobuf`. [docs/avro.md](avro.md#the-module) says why TypeScript has a subpath.

A source of this type in a host without the module is an error at the keyword line that names the module to add.

## How a file is known

The keyword line `protobuf` stands before the file, which starts on the next line.

```
protobuf
syntax = "proto3";

message Order {
  string id = 1;
}
```

`stm` gives a file that ends in `.proto` the keyword line, unless its first line is a keyword line already. A problem's
line is its line in the file, and `stm format` writes the file back without the keyword line.

```bash
stm render orders.proto -o orders.svg
stm render orders.proto --focus 'OrderService > Watch' -o watch.svg
stm render orders.proto --focus Order -o order.svg
```

## The levels

| Level | Its rows |
|---|---|
| The top level, whose title is the package | The services, the messages, the enums and the `extend` blocks, each with its number of RPCs, fields or values and its description. Then `imported files` and `file options`, when the file has any. The note is the syntax, such as `proto3` or `edition 2024`, and the description of the package |
| A service | A [row per RPC](#an-rpcs-row) |
| An RPC | `request` and `response`, which open their messages, with the chip `stream` on a side that streams. Then a row per option, such as `(google.api.http)` with its value |
| A message | A [row per field](#a-fields-row). Then `reserved`, with every reserved number and name, and `extensions`, with the numbers that other files may use. Then the messages, the enums and the `extend` blocks declared inside it |
| An enum | A row per value with its number, and then `reserved` |
| An `extend` block | A row per field it adds, and then `extended message`, which opens the message |
| `imported files` | The path of each file, with `public`, `weak` or `option` at the right |
| `file options` | Each option with its value |

A focus names a row by its name, or a level by the path of its type within the package. Each of these opens `Order`, and
the last its enum `State`:

```bash
stm render orders.proto --focus Order
stm render orders.proto --focus 'OrderService > Watch > response'
stm render orders.proto --focus 'OrderService > Watch > Order'
stm render orders.proto --focus 'Order > Order.State'
```

The second `extend` block of one message has the focus `extend Book 2`.

Messages may name each other. A viewer's click on a type that is on the trail goes back up to it, so the trail never grows
with a cycle.

## An RPC's row

| Cell | What it shows |
|---|---|
| Name | The RPC's name |
| The chip `stream` after the name | The client sends a stream of requests |
| Text | The type of the request, and then the description |
| The badge `stream` at the right | The server answers with a stream |
| Type | The type of the response |

The name is cut before the chip is, so a long row still shows which sides stream.

## A field's row

| Cell | What it shows |
|---|---|
| Number | The field's number, in a column before the names. A hexadecimal or an octal number is shown in decimal. The column is as wide as the widest number of the level, on every page |
| Name | The field's name, with a red `*` when it is `required`, and struck through when it is `deprecated` |
| `= -1` | The `default` of proto2 |
| Text | The description, and then the other options in brackets |
| Type | The type as it is written, after `optional`, `repeated` or `group`. A map reads `map<string, Line>` and opens the type of its values. A name that starts with the file's own package is shown without it |

The fields of a `oneof` stand together under a row with its name, the text `one of 2 fields` and the type `oneof`. A line
joins them, and it goes on when they run over to the next page.

## How a type's name is looked up

The rules are those of [name resolution](https://protobuf.dev/programming-guides/proto3/#name-resolution) in the language
guide. A name is looked up in the innermost message first, then in the one around it, and so on through each part of the
package to the root. A name that starts with a dot is looked up from the root alone.

A name with dots, such as `Box.Lid`, is looked up by its first part. The innermost scope with a message, an enum, a
service or a part of the package of that name is the only one the rest is looked up in, as `protoc` does. So
`Box.Lid` names nothing when the innermost `Box` has no `Lid`, also when one further out does.

A type that the file does not declare, such as `google.protobuf.Timestamp` of an import, shows its name and opens nothing.
It is no problem, because STM does not read the imported files and cannot tell a missing type from an imported one.

## Descriptions and options

The comment right above a declaration is its description, and so is the one after it on its line. When it has both, the
one above comes first. A row and a note show the first paragraph, as one line.

An option is shown as it is written. STM gives a meaning to two: `default`, and `deprecated = true`. The note of a service,
a message or an enum ends with its options in brackets.

## Problems

Every problem has its line and column.

| Severity | What |
|---|---|
| Error | What the grammar refuses, one for each statement. A name that one scope declares twice |
| Warning | What the file's syntax does not allow and a level can show, such as `required` in proto3. A name that is also the name of a value of an enum beside it |

An error leaves nothing to draw. STM does not check that the numbers of two fields differ, that a number is not
reserved, or that the first value of an enum is 0.

## The protobuf block

The config's `protobuf` block has the keys `focus`, `width`, `height` and `rows` of
[the openapi block](openapi.md#the-openapi-block). A `drill` step and the presets `tour` and `auto` work as
[on a spec](openapi.md#animation), from the top level.

## What is not drawn

- The types of an imported file.
- A descriptor set, which is the binary form of a file.
- What a custom option means.
- The fields that an `extend` block adds, in the message it extends. The block has a level of its own.
- The paragraphs of a comment after the first.

## Decisions

| # | Decision | Choice |
|---|---|---|
| 1 | Where the type is | Outside `Mermaid.CoreModules`, as [avro](avro.md) is |
| 2 | What an RPC opens | A level of its own, because its request and its response both open levels |
| 3 | How a row shows the request | As text after the name and not as a chip. A name such as `GetOrderHistoryRequest` seldom fits beside its response, and a text is cut where a chip is left out |
| 4 | Where the numbers of fields stand | In a column of their own before the names, as `LevelRow.Number` gives them, because they are what a message is on the wire |
| 5 | How a `oneof` reads as one choice | A row with its name, and a line along its fields, which `LevelRow.IsChoice` marks |
| 6 | A type declared inside a message | A row after the fields, because no field of the message needs to use it |
| 7 | A type that the file does not declare | Its name, with no badge and no warning. Most files use types of their imports |
| 8 | The order of the top level | Services, messages, enums and `extend` blocks, each in the order of the file |

## Where the code is

| File | What it does |
|---|---|
| `src/SplashTheMusical/Diagrams/Protobuf/ProtobufLexer.cs` | Reads the tokens and the comments |
| `src/SplashTheMusical/Diagrams/Protobuf/ProtobufReader.cs`, `ProtobufReader.Types.cs` | Read the declarations and find the problems |
| `src/SplashTheMusical/Diagrams/Protobuf/ProtobufDocument.cs`, `ProtobufDeclarations.cs` | The document and its declarations |
| `src/SplashTheMusical/Diagrams/Protobuf/ProtobufNames.cs` | Looks up the name of a type |
| `src/SplashTheMusical/Diagrams/Protobuf/ProtobufLevels.cs` | Maps the file onto levels |
| `src/SplashTheMusical/Diagrams/Protobuf/ProtobufModule.cs` | The module: detects, reads and writes a file, and gives its levels |
