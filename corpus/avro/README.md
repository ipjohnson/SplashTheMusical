# Avro corpus

The cases of the diagram type `avro`, STM's own, which draws an Avro schema one level at a time. mermaid.js has no such
type, so a case has no oracle files, and the conformance harness, which reads `.mmd` cases, does not read these. Every
schema is written for this corpus. An `.avsc` file is read after the keyword line `avro`, as `stm` reads it.

| File | What it is |
|---|---|
| `order.avsc` | A record with a field of each kind: logical types, a record of another namespace, an array of records, an enum, a union with and without `null`, a map, a fixed type, defaults, aliases and orders |
| `names.avsc` | Names looked up in the namespace around them: one that is inherited, one that a dot gives, two types of one name in two namespaces, and the null namespace |
| `category.avsc` | A record that names itself, and one that names the record around it |
| `events.avsc` | A root that is a union, with records that share a type, an array, a map of unions, a logical type and `null` |
| `list.avsc` | A root that is an array, whose items may be `null` |
| `country.avsc` | A root that is an enum, with more symbols than a page shows, a default and two aliases |
| `long-rows.avsc` | Names, defaults, docs, aliases and namespaces longer than their rows, more fields than a page shows, a record with no fields and a default that a double does not hold |
| `drill.txt` | A whole source, whose animation drills from a record through two others and back up |

`AvroCorpusTests` in `tests/SplashTheMusical.Tests/Avro` draws every level of each case in every look and both SVG
outputs, and writes each case back to its own text. `AvroLevelsTests` there holds the rows of the levels,
`AvroReaderTests` the names and each problem, and `SchemaModulesTests` what a host without the module gets.
