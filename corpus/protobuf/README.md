# Protobuf corpus

The cases of the diagram type `protobuf`, STM's own, which draws a `.proto` file one level at a time. mermaid.js has
no such type, so a case has no oracle files, and the conformance harness, which reads `.mmd` cases, does not read these.
Every file is written for this corpus. A `.proto` file is read after the keyword line `protobuf`, as `stm` reads it.

| File | What it is |
|---|---|
| `orders.proto` | proto3: a service with each kind of stream, options with a value in braces, a map, a oneof, reserved numbers and names, nested types, a comment in each place, and keywords as the names of fields |
| `library.proto` | proto2 without a syntax line: required fields, defaults, groups, extension ranges, `extend` in the file and in a message, and an enum with an alias |
| `museum.proto` | Edition 2024: features, `import option`, `export` and `local`, and reserved names without quotes |
| `nested.proto` | proto3: types inside messages with the names of outer ones, a name from the root, a name with a part of the package, and messages that name each other |
| `long-rows.proto` | Names, types, descriptions and options longer than their rows, the longest numbers, a oneof that goes on over the page, and an RPC with the name of its request or of the chip `stream` |
| `drill.txt` | A whole source, whose animation drills from an RPC through its response to a line of the order, and back up |

`ProtobufCorpusTests` in `tests/SplashTheMusical.Tests/Protobuf` draws every level of each case in every look and both SVG
outputs, and writes each case back to its own text. `ProtobufLevelsTests` there holds the rows of the levels,
`ProtobufReaderTests` what STM reads of the first three cases, and `ProtobufProblemTests` each problem.
