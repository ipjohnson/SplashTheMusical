# Data documents

A data document is STM's own diagram type `data`, which draws a JSON, YAML or TOML document one level at a time in a
frame of fixed size under breadcrumbs. mermaid.js has no such type, so it has no oracle and no ledger. Its design is
ipjohnson/SplashTheMusical#1055. The code is in `src/SplashTheMusical/Diagrams/Data`, and the drawing is the level
model's in `src/SplashTheMusical/Levels`, which knows nothing of the format.

## Source

A source is a keyword line, `json`, `yaml` or `toml`, then the document. The keyword line holds the keyword alone,
and the document starts on the next line. Front matter, directives and `%%` comments may come before the keyword, as
in any diagram.

````text
```mermaid
toml
[package]
name = "splash"
version = "1.2.0"

[[bin]]
name = "stm"
path = "src/main.rs"
```
````

Each format has its reader in `src/SplashTheMusical/Parsing`: `JsonReader`, `YamlReader` with anchors, aliases and
streams of documents, and `TomlReader`. A problem names its line and column in the diagram. A key that repeats in a
JSON object is a warning, and both rows show. The other problems are errors, and each reader stops at its first.

`DataDocument.Text` keeps the document as it is written, with each line ending in LF, so `Mermaid.Write` writes the
keyword and the text back with their comments and layout.

## Levels

`DataReader` maps the tree of each reader onto one tree of `DataNode`, and `DataLevels` maps that onto the level model.

- The top level is the document's root, titled `root`. Its note names the format, the root's type and its preview.
  A root that is a scalar is a level of one row, `value`.
- A map is a level whose rows are its keys, in the order of the source. A list is a level whose rows are its items,
  keyed from 0.
- A row shows its key, its type and a preview: `{ 5 keys }` for a map, `[ 12 items ]` for a list, and the value for
  a string, number, boolean, null, date or time. An empty string's preview is `""`.
- A row that holds a map or a list with entries drills into it. An empty map or list is a leaf.
- A string longer than 60 characters, or of more than one line, is cut with `…`, and its row drills to a level of
  its own: its lines, each broken at a space into rows of at most 72 characters. Its note gives its length.
- A level's title is the key that opened it, and its note is its type and preview, such as `table · { 3 keys }`.
- A level with more rows than the frame holds pages, as `1–8 of 20`, and the frame keeps its size.

### Types

Each type is named as its format names it.

| Format | Maps | Lists | Scalars |
|---|---|---|---|
| JSON | `object` | `array` | `string`, `number`, `boolean`, `null` |
| YAML | `mapping` | `sequence` | `string`, `number`, `boolean`, `null`, resolved by js-yaml's `JSON_SCHEMA` as front matter is |
| TOML | `table`, `inline table` | `array`, `array of tables` | `string`, `integer`, `float`, `boolean`, `offset date-time`, `local date-time`, `local date`, `local time` |

A table that dotted keys make is a `table`. A YAML number shows as JavaScript writes it, with `.inf`, `-.inf` and
`.nan` as YAML writes them. A TOML integer shows in decimal, and a TOML float as TOML writes it, such as `2.0`, `inf`
and `nan`. A date or time shows as the source writes it.

A `$ref` string in JSON is a string. Only the types of schema documents, such as `openapi`, resolve `$ref`.

### YAML anchors, aliases and documents

A node with an anchor has a teal badge `&name` on its row. An alias is a row with a badge `*name`, the anchored node's
type and preview, and a reference to the anchored node: a drill opens the anchored node's level, titled `&name`, so a
document that reuses a block draws it once. An alias of a scalar, or of an empty map or list, is a leaf. An anchor
whose name was given before in the document, or in an earlier document of the stream, is a definition of its own,
named `&name (2)`, `&name (3)` and so on.

A YAML file with more than one document, separated by `---`, has a top level that lists them. Each row is a
document, keyed from 0, with its root's type and preview, and it drills to a level titled `document n` whose crumb is
`n`. A file of one document draws that document as the top level, and an empty file draws an empty top level.

## Focus and frame

A static drawing shows the level its focus names. The focus is a trail of row keys from the top level down, separated
by `>`, such as `bin > 0` or `1 > spec > canary`, as `LevelTrail.Resolve` reads it. A `>` or a `\` in a key is escaped
with `\`. A segment may also name a reference row by its definition, such as `&base`. `RenderOptions.Focus` comes
first, then the `focus` of the config's `data` block. A focus that names no level is a warning, and the top level is
drawn. `RenderOptions.LevelPage` names the page drawn, from 0, and the first page is drawn without it.
`Mermaid.Level` gives a host the level a render draws, with its crumbs, rows and page, as it gives an OpenAPI spec's.
A data level has no filters.

`LevelConfig` reads the `data` block, as it reads the block of every type drawn one level at a time, which the type's id
names. `LevelBlock` checks the frame.

The config's `data` block sets the frame and the focus. mermaid.js drops the block, and STM keeps only these keys.

| Key | Type | Default | What it sets |
|---|---|---|---|
| `width` | number | 640 | The width of the frame |
| `height` | number | 360 | The height of the frame, breadcrumbs, title and pager included |
| `rows` | whole number | 8 | The rows of a page |
| `focus` | string | none | The level drawn, unless `RenderOptions.Focus` names one |

A frame narrower than 240, or whose rows would be lower than 20 under the 100 of breadcrumbs, title and pager, is a
warning, and the default frame is drawn. So is a `rows` that is not a whole number of at least 1.

mermaid's `sanitize` drops a directive's string that holds `>`, and STM keeps the `data` block's focus whole. A key of
the site config's `secure` list is dropped from the block, as from any other.

```yaml
---
config:
  data:
    rows: 6
    focus: services > web
---
yaml
services:
  web: { image: web:1.4 }
```

## Animation

The front matter's `animation:` block plays on a data document as [docs/animation.md](animation.md) gives it. A step's
`drill` names a level by its trail, as a focus does, and moves to it:

```yaml
---
animation:
  steps:
    - drill: branches
    - drill: branches > harbour > hours
    - label: Back to the root
      drill: ""
---
yaml
branches:
  harbour:
    hours: { weekdays: 10-18, saturday: 10-14 }
```

The animation starts at the root, whatever the focus says, and `drill: ""` goes back up to it. `tour`, which `auto`
plays, shows the root, then drills into each of its rows that opens a level. The slide, the layers and what each output
draws are those of an OpenAPI spec, which [openapi.md](openapi.md#animation) describes, because `LevelModule` in
`src/SplashTheMusical/Diagrams` plays the steps of both types.

A file that `stm` adds a keyword line to holds no front matter, so an animated document is written with its keyword line
in a `.mmd` or `.data` file, as [corpus/data/yaml-drill.data](../corpus/data/yaml-drill.data) is.

## stm

`stm render`, `stm parse` and `stm format` read a `.json`, `.yaml`, `.yml` or `.toml` file as a data document of its
format: the file's text gets a keyword line before it is read, unless its first line is already `json`, `yaml` or
`toml`. A problem's line is its line in the file. `stm format` writes the file back without the keyword line.
`stm render` prints the warnings of a data document's frame and focus to stderr.

A `.yaml`, `.yml` or `.json` file that is an OpenAPI spec or an AsyncAPI document, as `DocumentKey.IsFirst` finds it, or
a JSON Schema, as `JsonSchemaDetector.IsSchema` finds it, is read as it is, and the type `openapi`, `asyncapi` or
`jsonschema` draws it, which [openapi.md](openapi.md), [asyncapi.md](asyncapi.md) and [json-schema.md](json-schema.md)
describe. A file that ends in `.avsc` is an [Avro schema](avro.md), and one that ends in
`.graphql`, `.graphqls` or `.gql` a [GraphQL schema](graphql.md). One that ends in `.proto` is a [Protocol Buffers file](protobuf.md). A file with no `$schema`
at its top level that ends in `.schema.json` or `.schema.yaml` is a JSON Schema too. `FileKeywords` in
`src/SplashTheMusical.Commands` holds the table of file endings and decides. `stm render --focus` names the level as the config's `focus` does.

## Tests and corpus

`corpus/data` holds one case per format, one with an alias, one that pages, one with several YAML documents and one whose
animation drills, each a `.data` file with its keyword line. `.data` keeps them out of the `.mmd` cases the oracle reads. `DataCorpusTests`
holds each case to reading without a problem, writing back to its own text and drawing in both outputs.
`DataDocumentTests` covers the mapping, the focus and the frame, `DataDrillAnimationTests` the `drill` steps,
`StmDataFileTests` the command, and `DataGenerator`
gives `RoundTripPropertyTests` random documents of each format.

## Not done

- A viewer's drill, a crumb's step up and paging by click are the viewers' work, in `<stm-diagram>` and `StmDiagram`.
- The benchmarks do not measure data documents.
