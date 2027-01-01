# Protobuf corpus

The cases of the diagram type `protobuf`, STM's own, which draws a `.proto` file one level at a time. STM reads the type
and does not draw it yet. mermaid.js has no such type, so a case has no oracle files, and the conformance harness, which
reads `.mmd` cases, does not read these. Every file is written for this corpus. A `.proto` file is read after the keyword
line `protobuf`.

| File | What it is |
|---|---|
| `orders.proto` | proto3: a service with each kind of stream, options with a value in braces, a map, a oneof, reserved numbers and names, nested types, a comment in each place, and keywords as the names of fields |
| `library.proto` | proto2 without a syntax line: required fields, defaults, groups, extension ranges, `extend` in the file and in a message, and an enum with an alias |
| `museum.proto` | Edition 2024: features, `import option`, `export` and `local`, and reserved names without quotes |

`ProtobufReaderTests` in `tests/SplashTheMusical.Tests/Protobuf` holds what STM reads of each case, and
`ProtobufProblemTests` there each problem.
