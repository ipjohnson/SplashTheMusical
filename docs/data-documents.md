# Data documents

A data document is STM's own diagram type `data`, which draws a JSON, YAML or TOML document as an outline whose rows
open in place. The frame is as tall as the rows it shows, up to a limit. What does not fit is cut with `…`, and a
[focus](#focus-and-frame) on the cut list draws it as the top, under breadcrumbs. mermaid.js has no such type, so it has
no oracle and no ledger. Its design is ipjohnson/SplashTheMusical#1055 for the levels and ipjohnson/SplashTheMusical#1177
for the outline. The code is in `src/SplashTheMusical/Diagrams/Data`, and the drawing is the level model's in
`src/SplashTheMusical/Levels`, which knows nothing of the format.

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

## The outline

```text
root  JSON · object · 6 keys
     name     "shop"
     open     true
  –  address  2 keys
          street  "12 Harbour Rd"
          city    "Lund"
  –  orders   140 items
       ›  0   { id: 1041, total: 18.5, items: [ "espresso", "scone" ] }
       ›  1   { id: 1042, total: 7.25, items: [ "tea" ] }
       ›  2   { id: 1043, total: 31, items: [ "beans", "filter" ] }
       ›  …   137 more
  ›  tags     [ "books", "coffee" ]
  ›  staff    { ada: { role: "owner", since: 2019 }, ben: { role: "barista" } }
```

`LevelOutlineRenderer` draws it, in every look and both SVG outputs, with the crumbs, the pager and the shapes of
`LevelRenderer`:

- **The head** is one line: the title of the top, then its note, such as `JSON · object · 6 keys`.
- **The crumbs** show only when the top is below the root.
- **A row** is its indent, its mark, its name, its badges and its [preview](#previews), cut with `…` at the end of the
  row. The previews of one level's rows start at one x. There is no type column, because a value shows its type: a
  string is quoted.
- **An open row** shows the size of its level, such as `2 keys`, and not the content that is under it.
- **A `…` row** counts the rows that do not fit, as `… 137 more`.
- **The pager** shows only when the rows of the top fill more than one page.

The mark says what a click on the row does in a viewer:

| Mark | What it does |
|---|---|
| `+` | Opens the row in place |
| `–` | Closes the row, whose level is open in place |
| `›` | Makes the row's level the top of the frame. A row has it when no rows are left for it or it is three indents deep. On a `…` row, the level it cuts becomes the top |
| `↑` | Goes up to a level on the row's own way down from the root, which the row refers to |
| none | The row opens nothing |

The drawing and its view box are as tall as what is shown: 44 for the head, 28 for the crumbs, 28 for the pager and the
height of each row. They are never taller than the frame's `height`.

The ids of the parts, after the SVG's id, are what a viewer's hit index finds:

| Id | Part |
|---|---|
| `row-{i}` | The row at index `i` of the rows shown, from 0, rows open in place and `…` rows included |
| `crumb-{d}` | The crumb of the level at depth `d` of the trail, with `crumb-0` the root. None at the root |
| `page-previous`, `page-next` | The pager's arrows. An arrow that cannot move has the class `stm-level-pager-off` |

A browser draws the default font family in Trebuchet MS where it has that font, which is up to 8% wider than the
Liberation Sans that STM measures with. So a preview is cut before the end of its row by that much.

### The open rows

`RenderOptions.OpenRows` is the ordered list of open rows, each a trail of keys from the root as a
[focus](#focus-and-frame) writes it. The `data` block's `open` is the same list, and the options come first.

- `null`, or a block without `open`, opens what fits: the rows of the top in the order of the document, then each indent
  below. So a small document draws whole.
- An empty list opens no row.
- The rows of the list take the rows the frame has left in the list's order, so the same list always gives the same
  drawing.
- A trail that names no row is a warning. A trail of a row that is not shown, or of a row that opens nothing, is none.

A list of a diagram replaces the site config's list.

### One level at a time

The block's `view: levels` draws a data document with `LevelRenderer`, as [openapi.md](openapi.md) describes: one level
in a frame of fixed size, 640 by 360 with 8 rows, under breadcrumbs. Each row has its type at the right, a string is not
quoted, and the note writes its count as `{ 6 keys }`. The view ignores the open rows. `view: outline` is the default,
and another value is a warning.

## What a host reads

`Mermaid.Level` gives a host the level a render with the same options draws, as a `DiagramLevel`: its crumbs, its page
and the rows shown, each at the index of its `row-{i}` with the focus that makes its level the top. A data level has no
filters. `DiagramLevel.Outline` tells the rest of the outline, so a host plans a click and its motion without reading the
SVG. It is `null` with `view: levels`, and for every type that is not drawn as an outline.

| `DiagramOutline` | What it gives |
|---|---|
| `Rows` | The rows shown, from the top down, at the indexes of `DiagramLevel.Rows` |
| `OpenRows` | The list of open rows the drawing was made with, which draws it again. A trail that names a row shown is written as the row's `Trail`. Without a list, the rows that opened |
| `Head` | The box of the head |
| `Height` | The height drawn. `DiagramLevel.Height` is the frame's, the most the drawing is tall |

| `DiagramOutlineRow` | What it gives |
|---|---|
| `Name` | The row's name, and `…` for a `…` row |
| `Trail` | The row's trail from the root, as a focus and the open rows write it. A `…` row has the trail of the branch it cuts |
| `Indent` | The number of rows open in place above it |
| `Mark` | `None`, `Open`, `Close`, `Top`, `Up`, or `More` for a `…` row |
| `Id` | The id of its part, `{SvgId}-row-{i}` |
| `Box` | The band it is drawn in, as wide as the frame |
| `Focus` | The focus a click asks for. `null` for `None`, `Open` and `Close` |

- The host owns the list of open rows. A click on `Open` adds the row's `Trail` to the end of its list, and a click on
  `Close` takes it out. `DrillState` of the viewer kernel does this, as [viewers.md](viewers.md#open-rows-in-place) says.
- A row has the same trail in every drawing that shows it. The trail and whether the mark is `More` name a row together,
  apart from the rows of one level that share a key.
- The boxes are in the view box's coordinates. The head's box ends where the first row's starts, and each row's ends where
  the next starts. What is between the last row and `Height` is the pager.
- `Mermaid.Level` describes a still drawing. An animation whose steps drill draws its levels as
  [Animation](#animation) says, and `Mermaid.Level` does not follow its steps.

## Levels

`DataReader` maps the tree of each reader onto one tree of `DataNode`, and `DataLevels` maps that onto the level model.
The outline opens these levels in place.

- The root is the document, titled `root`. Its note names the format, the root's type and its count. A root that is a
  scalar is a level of one row, `value`.
- A map is a level whose rows are its keys, in the order of the source. A list is a level whose rows are its items,
  keyed from 0.
- A row that holds a map or a list with entries opens its level. An empty map or list is a leaf.
- A string longer than 60 characters, or of more than one line, is cut with `…`, and its row opens a level of its own:
  its lines, each broken at a space into rows of at most 72 characters. Its note gives its length.
- A level's title is the key that opened it, and its note is its type and count, such as `table · 3 keys`.
- A top with more rows than the frame holds pages, as `1–12 of 20`.

### Previews

The preview of a map or a list is its first entries, such as `{ street: "12 Harbour Rd", city: "Lund" }` and
`[ "books", "coffee" ]`. `DataLevels.Preview` writes it, and a row builds it only when it is drawn.

- Content goes two levels deep. A map or a list below them is its count, `{ 5 keys }` or `[ 12 items ]`. An empty map
  is `{}` and an empty list `[]`.
- A string is quoted, and a `"`, a `\`, a tab or a carriage return in it is written with a `\`. A long string is cut in
  its quotes, as its own row cuts it. With `view: levels`, a string that is a row's own value is not quoted.
- A number, a boolean, a null, a date or a time is written as the row of its own writes it, so a TOML date is bare.
- A key is bare. It is quoted when it is empty, starts or ends with a space, or holds one of `" \ , : { } [ ]`, a tab or
  a line break.
- A YAML alias is its name, such as `*base`, and not the content it repeats. The row of an alias itself shows its
  anchored node's content.
- A preview longer than 200 characters stops there with `…`. The drawing cuts it with `…` at the row's width.

### Types

Each type is named as its format names it, in a level's note and in the type column of `view: levels`.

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
preview, and a reference to the anchored node. It opens in place as any row does, and a focus on it draws the anchored
node's level, titled `&name`. An alias of a scalar, or of an empty map or list, is a leaf. An anchor
whose name was given before in the document, or in an earlier document of the stream, is a definition of its own,
named `&name (2)`, `&name (3)` and so on.

A YAML file with more than one document, separated by `---`, has a root that lists them. Each row is a
document, keyed from 0, with its root's preview, and it opens a level titled `document n` whose crumb is
`n`. A file of one document draws that document as the top level, and an empty file draws an empty top level.

## Focus and frame

A static drawing shows as its top the level its focus names. The focus is a trail of row keys from the root down,
separated by `>`, such as `bin > 0` or `1 > spec > canary`, as `LevelTrail.Resolve` reads it. A `>` or a `\` in a key is
escaped with `\`. A segment may also name a reference row by its definition, such as `&base`. `RenderOptions.Focus` comes
first, then the `focus` of the config's `data` block. A focus that names no level is a warning, and the root is drawn.
`RenderOptions.LevelPage` names the page drawn, from 0, and the first page is drawn without it.

`LevelConfig` reads the `data` block, as it reads the block of every type drawn one level at a time, which the type's id
names. `LevelBlock` checks the frame and the view.

The config's `data` block sets the view, the frame, the focus and the open rows. mermaid.js drops the block, and STM
keeps only these keys.

| Key | Type | Default | What it sets |
|---|---|---|---|
| `view` | `outline` or `levels` | `outline` | How the document is drawn |
| `width` | number | 640 | The width of the frame |
| `height` | number | 436, or 360 for `levels` | The most height of the outline, or the height of the frame of `levels`, breadcrumbs, title and pager included |
| `rows` | whole number | 12, or 8 for `levels` | The most rows shown, and the rows of a page |
| `focus` | string | none | The level drawn as the top, unless `RenderOptions.Focus` names one |
| `open` | list of strings | what fits | The [open rows](#the-open-rows), unless `RenderOptions.OpenRows` names them |

A row is as tall as the frame gives it: `height` less the 100 of breadcrumbs, title and pager, over `rows`. So an outline
of more rows needs more `height`, one of less `height` than 340 needs fewer `rows`, and `100 + 28 × rows` keeps the row
height of the default. A frame narrower than 240, or whose rows would be lower than 20, is a warning, and the default
frame is drawn. So is a `rows` that is not a whole number of at least 1.

mermaid's `sanitize` drops a directive's string that holds `>`, and STM keeps the `data` block's focus and open rows whole. A
key of the site config's `secure` list is dropped from the block, as from any other.

```yaml
---
config:
  data:
    focus: services
    open:
      - services > web
---
yaml
services:
  web: { image: web:1.4 }
  worker: { image: worker:1.4 }
```

## The outline rule

`LevelOutline` in `src/SplashTheMusical/Levels` is the rule of an outline whose rows open in place. It knows no format
and draws nothing. A type's module chooses the outline with `LevelModule.HasOutline`, and only `DataModule` does. `LevelOutline.Of` takes the trail of the top, a page, the list of open rows and the limit of rows, and
gives the rows shown, each with its trail, its indent and its mark.

- The top shows a page of its rows. Each open row takes its rows from the rows left, in the order of the list. A level
  that does not fit shows what fits and a `…` row that counts the rest.
- A row opens in place when it opens a level, it is less than three indents deep, and at least 2 rows are left, or 1
  when its level has one row.
- An open row is named by its trail from the root, as a focus writes it. A trail that names no row shown, or a row that
  gets no rows, changes nothing. A row under a closed one takes its turn once that one has opened.
- Without a list, every row that can open does: the rows of the top in the order of the document, then each indent
  below. `LevelOutline.OpenRows` gives them as a list, which draws the same outline.
- The mark is what a click does: `Open` in place, `Close`, `Drill`, which makes the row's level the top, or `Up` to a
  level on the row's own way down. A reference to the top itself has no mark, because the frame shows it already.
- A row that no trail names, such as the second of two rows with one key, has `Drill`.

A level is built only when its rows are shown. `LevelRow.LevelRows` gives the rule the number of rows of a closed level,
which it needs when one row is left.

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
plays, shows the root, then drills into each of its rows that opens a level. Each level is drawn as an outline of that
top with the rows that open without a list, whatever `open` or `RenderOptions.OpenRows` says. The layers lie over each
other, so each is drawn in a frame of the full `height`, and a level of few rows has empty space under them. The slide, the layers and what each output
draws are those of an OpenAPI spec, which [openapi.md](openapi.md#animation) describes, because `LevelModule` in
`src/SplashTheMusical/Diagrams` plays the steps of both types.

A file that `stm` adds a keyword line to holds no front matter, so an animated document is written with its keyword line
in a `.mmd` or `.data` file, as [corpus/data/yaml-drill.data](../corpus/data/yaml-drill.data) is.

## stm

`stm render`, `stm parse` and `stm format` read a `.json`, `.yaml`, `.yml` or `.toml` file as a data document of its
format: the file's text gets a keyword line before it is read, unless its first line is already `json`, `yaml` or
`toml`. A problem's line is its line in the file. `stm format` writes the file back without the keyword line.
`stm render` prints the warnings of a data document's view, frame, focus and open rows to stderr.

A `.yaml`, `.yml` or `.json` file that is an OpenAPI spec or an AsyncAPI document, as `DocumentKey.IsFirst` finds it, or
a JSON Schema, as `JsonSchemaDetector.IsSchema` finds it, is read as it is, and the type `openapi`, `asyncapi` or
`jsonschema` draws it, which [openapi.md](openapi.md), [asyncapi.md](asyncapi.md) and [json-schema.md](json-schema.md)
describe. A file that ends in `.avsc` is an [Avro schema](avro.md), and one that ends in
`.graphql`, `.graphqls` or `.gql` a [GraphQL schema](graphql.md). One that ends in `.proto` is a
[Protocol Buffers file](protobuf.md), one that ends in `.xsd` an [XML Schema](xsd.md), one that ends in `.wsdl` a [WSDL](xsd.md#wsdl), and one that ends in `.sql` a [SQL file](sql.md). A file with no `$schema`
at its top level that ends in `.schema.json` or `.schema.yaml` is a JSON Schema too. `FileKeywords` in
`src/SplashTheMusical.Commands` holds the table of file endings and decides. `stm render --focus` names the level as the config's `focus` does.

## Tests and corpus

`corpus/data` holds one case per format, a small document that draws whole, a list cut with `…`, rows three indents deep,
a list of open rows, `view: levels`, an alias, a list that pages, several YAML documents and an animation that drills, each a `.data` file with its keyword line. `.data` keeps them out of the `.mmd` cases the oracle reads. `DataCorpusTests`
holds each case to reading without a problem, writing back to its own text and drawing in both outputs.
`DataDocumentTests` covers the mapping, the previews, the focus and the frame, `DataOutlineTests` the outline, its view and
its open rows, `DataOutlineLevelTests` what `DiagramLevel.Outline` gives against the SVG drawn, `LevelOutlineTests` the outline rule, `LevelOutlineRendererTests` its drawing,
`DataDrillAnimationTests` the `drill` steps,
`StmDataFileTests` the command, and `DataGenerator`
gives `RoundTripPropertyTests` random documents of each format.

## Not done

- `StmDiagram` does not open or close a row in place yet, and a step of ipjohnson/SplashTheMusical#1177 has it play the
  kernel's moves and their motion as `<stm-diagram>` does, as [viewers.md](viewers.md#open-rows-in-place) says. The site's
  playground makes the moves, without the motion.
- No budget holds the time of a data document. `DataBenchmarks` measures one, a generated JSON document of 10,000 lines:
  `dotnet run --project tests/SplashTheMusical.Benchmarks -c Release -- data` writes `.artifacts/bench/data.md` with the
  time and the allocation of reading it and of drawing its root, a page of its list of records and one record.
