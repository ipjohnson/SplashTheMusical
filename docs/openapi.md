# The openapi diagram type

STM draws an OpenAPI 3.0 or 3.1 spec, in YAML or JSON, one level at a time. A drawing is one level of the spec, a list
in a frame of fixed size under breadcrumbs that show the way down to it. The top level lists the paths. A path's level
lists the paths below it and its operations, an operation's level lists its parameters, body and responses, and a
schema's level lists its fields. A field that references a schema opens that schema's level, and a field that
references a schema already on the trail goes back up to it, so a cycle of references never deepens the trail. `RenderOptions.Focus`, `stm render --focus` and the config's
`openapi.focus` name the level a static drawing shows, and an animation's `drill` steps walk a trail, a level at a
step.

The type is STM's own. mermaid.js has no such type, so a spec has no oracle, no L-level ledger and no case in the
conformance harness. Its cases are in [corpus/openapi](../corpus/openapi/README.md). The design is
ipjohnson/SplashTheMusical#1054, and the level model it draws with is shared with the data documents of #1055.

## Contents

- [What an author and a host get](#what-an-author-and-a-host-get)
- [The levels](#the-levels)
- [Schema levels](#schema-levels)
- [The focus](#the-focus)
- [The openapi block](#the-openapi-block)
- [Animation](#animation)
- [Decisions](#decisions)
- [What is not built](#what-is-not-built)
- [Where the code is](#where-the-code-is)

## What an author and a host get

A spec draws unchanged. STM knows it by its first key: YAML whose first key is `openapi`, after any comment lines, or a
JSON object with an `openapi` key. No keyword line goes before it, and front matter is optional. A YAML spec that starts
with the document marker `---` needs front matter before it, because Mermaid reads a first `---` as the start of front
matter. `Mermaid.Write` writes a spec back as it is, and puts the front matter `{}` before a spec that starts with `---`
when there is none.

```bash
stm render plans.yaml -o plans.svg
stm render plans.json --focus '/plans/{id}/steps > POST > 201 > Step' -o step.svg
stm render plans.yaml --focus '/plans/{id}/steps > POST > 201 > Step > plan' -o plan.png
```

`stm render` of a `.json`, `.yaml` or `.yml` file with no keyword line draws an OpenAPI spec. An AsyncAPI document is
drawn as [asyncapi.md](asyncapi.md) says, and a JSON Schema as [json-schema.md](json-schema.md) says. A file of other
content is drawn as a data document, which [data-documents.md](data-documents.md) describes. `--focus`
applies to every type drawn one level at a time, a spec and a data document, and `stm render` exits with 1 when it is given for another diagram. Each warning of the render, such as a focus that names no level, is
printed to stderr.

A host gives the focus with `RenderOptions.Focus`:

```csharp
var svg = Mermaid.Default.RenderSvg(spec, new RenderOptions { Focus = "/plans/{id}/steps > POST > 201 > Step" });
```

`RenderOptions.LevelPage` names the page of the level's rows, from 0, and a page past either end draws the nearest.
`RenderOptions.LevelFilter` names a filter of a schema's switch, such as `required`, and a name the level's switch has
not is a warning. `Mermaid.Level` gives the level a render with the same options draws, as a `DiagramLevel`: its
trail, its crumbs, its rows with the focus each opens, its switch, its page and the frame's size. A viewer reads it to
drill, as [Drill through levels](viewers.md#drill-through-levels) says.

The SVG is the frame's size, 640 by 360 by default, whatever the level holds. It draws in every look, in the stylesheet
output and in the attribute output for flutter_svg. Each crumb, filter, row and pager arrow has an id, as
`LevelRenderer`'s remarks list, so a viewer's hit index can find it.

## The levels

`OpenApiLevels` maps a spec onto a `LevelTree` of `src/SplashTheMusical/Levels`, and `LevelRenderer` draws one level.

| Level | Its rows |
|---|---|
| Paths | The first segments of the paths, then the operations of `/`. A row shows the segment, each `{param}` as a dark pill, the methods of the path's operations as chips (GET blue, POST green, PUT orange, PATCH teal, DELETE red) and a count such as `2 operations · 8 below`. A segment with no operations and one child merges into its child, so `/teams/{id}/members` is one row. |
| A path | The segments below it, then a row per operation: its method, its summary and its main response, the first 2xx, else `default`, else the first. |
| An operation | The parameters, as `1 path, 2 query` with their names as chips, the body with its media types, and a row per response with its status badge: 2xx green, 3xx grey, 4xx amber and 5xx red. Error responses of one class that share one schema fold into one row, such as `4xx  400 404 422, one schema`. |
| Parameters | A row per parameter of the path item and the operation, the operation's replacing one of the same name and place. |
| A body or a response | A row per media type, which refers to its schema, or drills to an inline one. |
| A fold | A row per response the fold holds. |
| A schema | A row per field, as the next section says. |

A list longer than the frame pages, as in `‹ 1–8 of 16 ›`, and the frame never grows. A static drawing shows the first
page.

## Schema levels

`SchemaLevels` maps a schema onto a level of its fields. A field's row shows:

| Cell | When |
|---|---|
| The name, struck through | The field is `deprecated`. |
| `*` after the name | The schema's `required` lists it. |
| The type at the right | Always: a referenced schema's name, an array as its items' type and `[]`, such as `Step[]`, a primitive's type with its `format`, such as `string <date-time>`, `object`, or `allOf`, `oneOf` or `anyOf`. |
| `┃null` after the type | The type is nullable, written as 3.0's `nullable: true`, 3.1's `type: [string, 'null']`, or a `oneOf` or `anyOf` of a schema and `type: 'null'`. |
| `R` and `W` | The field is `readOnly` or `writeOnly`. |
| Chips | The values of its `enum`, or of its referenced schema's or items' `enum`, up to 10, then `+n`. A `const` is one chip. |
| The description | The field's own, or an inline schema's. |
| `›` | The field opens a level: a referenced schema's, or an inline object's, array of objects' or composition's. |
| `↑` | The field references a schema on the trail above the level shown, and goes back up to it. |

A field that references a schema of `components.schemas`, or is an array of one, refers to the tree's definition of
it. Every reference to a name opens the same level. A reference to a schema on the trail above goes back up to that
level, as a click on its crumb does, with the page and filter it showed. So from `Step`, `Step.plan` opens `Plan`, and
`Plan.steps` goes back up to `Step`. A reference to the schema shown, such as `Team.parent` on `Team`, opens nothing.
This is the focus a row gives in `Mermaid.Level` and what a viewer does with it. A focus that names a cycle, such as
`… > Step > plan > steps`, still resolves to the level it names. An inline schema's level is titled with the schema and the field, such as `Step.checks`, and its crumb is the
field's name. An `additionalProperties` schema is a row of that name.

The members of `allOf`, `oneOf` and `anyOf` are rows before the fields that read `and`, `or` and `and/or`, each with
its member's type. A member that references a schema refers to it and is named by it in a focus. An inline member is
named by its word and place, such as `and/or 3`, and drills to a level of its own. An inline member of `allOf` is part
of the schema it is in, so its fields and its `required` join the level instead.

Under a `discriminator`, each member's row has a teal badge of the value that selects it, such as `kind: circle`, from
the mapping, or the schema's name when the mapping does not name it. The field the discriminator names has the badge
`discriminator`.

A level with fields has the switch of four filters: `required`, `all`, `request` and `response`. It shows `all` first.
`request` leaves out readOnly fields, and `response` leaves out writeOnly ones. The rows of members show under every
filter. A schema that is not an object lists the values of its `enum`, one row each, or one row `value` of its type.

## The focus

A focus is a trail of row keys from the Paths level down, with `>` between them, such as
`/plans/{id}/steps > POST > 201 > Step`. A segment names a row of the level reached so far by its key: a path's
segments, a method, a status, a fold's class such as `4xx`, `parameters`, `body`, a media type or a field's name. A
reference row is also named by the schema it refers to, so `Step` names the `application/json` row that refers to
`Step`. One segment names several path levels, so `/plans/{id}/steps` names the level of that path through `/plans`,
`{id}` and `/steps`. A `>` or a `\` in a key is escaped with `\`.

A focus that names no level is a warning, and the Paths level is drawn. The warning says where the trail stops, such as
`The focus '/plans > PUT' names no level, so the top level is shown. /plans has no row 'PUT'.`

`LevelTrail.Focus` writes the focus of any level, and `LevelTrail.Resolve` reads it back to the same level.

## The openapi block

The config's `openapi` block sets the level a static drawing shows and the frame's size. A host's site config, the
front matter's `config:` and a `%%{init}%%` directive set it as they set any block, and `MermaidOptions.LockedKeys`
keeps a site's value of `openapi`, or of `focus`.

```yaml
---
config:
  openapi:
    focus: /plans/{id}/steps > POST > 201 > Step
    width: 800
    height: 420
    rows: 10
---
openapi: 3.1.0
info:
  title: Plans API
  version: 1.4.0
paths:
  ...
```

| Key | Value | Default |
|---|---|---|
| `focus` | A trail, as `RenderOptions.Focus` takes it. `RenderOptions.Focus` and `stm render --focus` replace it. | The Paths level |
| `width` | The frame's width, from 240. | 640 |
| `height` | The frame's height, which leaves each row at least 20 under the 100 of breadcrumbs, title and pager. | 360 |
| `rows` | The rows of a page, a whole number from 1. | 8 |

A frame that cannot be drawn is a warning, and the frame of 640 by 360 with 8 rows is drawn. mermaid.js drops a string
with `<` or `>` from a diagram's config. The block's `focus` keeps its `>`, because it is matched against the keys of
rows and is never drawn, and the block keeps nothing else but numbers.

## Animation

The front matter's `animation:` block is the one [docs/animation.md](animation.md) designs. A step's `drill` names a
level by its trail, as a focus does, and moves to it:

```yaml
---
animation:
  steps:
    - drill: /plans
    - drill: '/plans/{id}/steps > POST'
    - drill: '/plans/{id}/steps > POST > 201 > Step'
    - label: Back to the paths
      drill: ''
---
openapi: 3.1.0
...
```

- **The levels.** The animation starts at the Paths level, whatever the focus says. A step without `drill` keeps the
  level of the step before it, and `drill: ''` names the Paths level. A step's label is its `label`, or else the
  level's title.
- **The slide.** The level a step names fades in over 0.3 s, or the step when it is shorter, while it slides 32 units
  from the right into its place, and the level before fades out to the left. A level no deeper than the one before
  comes in from the left, so a step back up slides the other way.
- **The layers.** Each level a step names is a layer, and the top level is one too. Its animation id is `level:` and
  its focus as `LevelTrail.Focus` writes it, such as `level:/plans/{id}/steps > POST`, and `level:` for the Paths
  level. Two trails of one level are one layer: `> 201 > Step` is written `> 201 > application/json`, the key of the
  row that refers to `Step`. The manifest names a layer by the level's title. A track of the block names a level by
  that id, as `stm animate --expand` writes it.
- **What each output draws.** The stylesheet output and the layers draw every level a step names over each other, and
  the still attribute output draws the level the animation ends in. The level shown at the end keeps the ids
  `LevelRenderer` gives, and each other level has `-level-<n>` after the SVG's id, with `n` its place among the levels
  drawn, so no id repeats. A render with `RenderOptions.Focus`, `stm render --focus` or the animation off draws one
  level, as a static drawing does.
- **The presets.** `tour`, which `auto` plays, shows the Paths level, then drills into each of its rows that opens a
  level, one step each. `build`, `walk`, `point` and `flow` have nothing to play on a spec.

A `drill` that names no level is `UnknownTarget`, with where the trail stops, and a `drill` on another type is
`PropertyNotApplicable`.

## Decisions

The owner's words are quoted as #1054 gives them, of Dec 23, 2026. The Program Manager's picks are those of the
plan's brief of the same day, for the choices #1054 left open. The others are this document's, and a review of it can
change any of them.

| # | Decision | Choice | Whose |
|---|---|---|---|
| 1 | The design | Only the paths, drilled one level at a time with breadcrumbs, down to the schemas | The owner's: "Let's try just the paths, where we drill in each level and we show just one level at a time with breadcrumbs. Then when you get to the end you can click into a schema." |
| 2 | How far to build it | The design of #1054 as it is written | The owner's, of #1054: "open api - we build out with the design we see here" |
| 3 | The designs it replaces | A path tree beside a graph of schema cards, and a path view that swaps to a schema view, both dropped because their canvas grew | #1054's record of the two tries before the owner's choice |
| 4 | Where the code is | `src/SplashTheMusical/Diagrams/OpenApi`, over the level model of `src/SplashTheMusical/Levels`, which knows nothing of OpenAPI | The Program Manager's |
| 5 | How a spec is known | By its first key, YAML's `openapi` or a JSON object's `openapi`, with front matter optional and needed before a spec that starts with `---` | The Program Manager's |
| 6 | The file types | `stm render` of a `.json`, `.yaml` or `.yml` file with no keyword line draws a spec as OpenAPI, and any other document as a data document | The Program Manager's |
| 7 | The frame | 640 by 360 with 8 rows by default, set by a config key of the type. A longer list pages, and the frame never grows | The Program Manager's |
| 8 | The focus | `RenderOptions.Focus`, `stm render --focus` and a `focus` config key, a trail with `>` between crumbs, the root by default, and a warning with the root for an unknown trail | The Program Manager's |
| 9 | The animation action | `drill`, not `focus` as #1054 wrote, because `focus` is an attention action of docs/animation.md | The Program Manager's |
| 10 | What is left out | Swagger 2.0, specs across files, webhooks, callbacks, links, security schemes and examples | The Program Manager's, from #1054's list |
| 11 | The config keys | One block, `openapi`, with `focus`, `width`, `height` and `rows`, as mermaid's types each have a block | This document's |
| 12 | The order of the focus | `RenderOptions.Focus`, then the block's `focus`, then the Paths level | This document's |
| 13 | A frame the block sets that cannot be drawn | A warning, and the default frame | This document's |
| 14 | An inline member of `allOf` | Its fields join the level, since they are fields of the schema it is in. A referenced member is an `and` row | This document's |
| 15 | The mark of a discriminator | A badge `property: value` on each member's row, and the badge `discriminator` on the field it names | This document's |
| 16 | The switch | Shown on a level with fields, `all` first. Rows of members show under each filter | This document's |
| 17 | A primitive's `format` | After its type in a field's row, as `string <uuid>` | This document's |
| 18 | `--focus` for another diagram | An error with exit code 1, as `--state` is for a file that is not a mockup | This document's |
| 19 | How a drill moves | A slide of 32 units with a crossfade of 0.3 s, so the level before and the next stay inside the frame and a player needs no clip | This document's |
| 20 | Where an animation starts | At the Paths level, so a step's trail reads the same with or without a focus | This document's |
| 21 | What `tour` and `auto` play | The Paths level, then each of its rows that opens a level | This document's |
| 22 | A reference to a schema on the trail | Goes back up to that level, marked `↑`, and a reference to the schema shown opens nothing, so a cycle never deepens the trail | The step back is the owner's, of Dec 27, 2026: "How do we have it step back instead of moving forward, instead of looping." The mark and the reference to the schema shown are the Program Manager's, of ipjohnson/SplashTheMusical#1103 |

## What is not built

- A page or a filter for `stm render` and the config. `stm render` and a static drawing without
  `RenderOptions.LevelPage` and `RenderOptions.LevelFilter` show the first page and the filter a level shows first.
- Swagger 2.0, a `$ref` to another file, which is an error that names the file, the top-level `webhooks` of 3.1,
  callbacks, links, security schemes and examples.
- JSON, YAML and TOML documents that are not specs, which #1055 draws, AsyncAPI documents, which
  [asyncapi.md](asyncapi.md) describes, and JSON Schemas, which [json-schema.md](json-schema.md) describes.

## Where the code is

| File | What it does |
|---|---|
| `src/SplashTheMusical/Schemas/DocumentKey.cs` | Knows a spec by its first key, and writes it back |
| `src/SplashTheMusical/Schemas/SchemaSource.cs` | Reads YAML or JSON with the place of each value, and checks each `$ref` |
| `src/SplashTheMusical/Diagrams/OpenApi/OpenApiReader.cs` | Reads a spec into an `OpenApiDocument`, and checks the version and the paths |
| `src/SplashTheMusical/Mockups/MockupFromSchema.cs` | Writes [the form of a body or a schema](mockup.md#a-body-of-an-openapi-spec), which a level's `Level.Schema` gives it, for `stm mockup --from-schema` |
| `src/SplashTheMusical/Diagrams/OpenApi/OpenApiSpec.cs` | Says that the named schemas are those of `components.schemas`, and gives the switch its four filters |
| `src/SplashTheMusical/Diagrams/OpenApi/OpenApiLevels.cs` | Maps the paths, operations, parameters, bodies and responses onto levels |
| `src/SplashTheMusical/Diagrams/OpenApi/OpenApiModule.cs` | The module: detects, reads and writes a spec, and gives its levels |
| `src/SplashTheMusical/Diagrams/LevelModule.cs` | The base of the module of a type drawn one level at a time: reads the type's block and the focus, checks the frame, and draws the level, or each level an animation drills to as a layer |
| `src/SplashTheMusical/Schemas/SchemaLevels.cs` | Maps a schema of any type onto a level of its fields, and gives a schema's type |
| `src/SplashTheMusical/Schemas/SchemaReferences.cs` | Resolves a `$ref` within its document |
| `src/SplashTheMusical/Schemas/SchemaNames.cs` | Names the schemas of the places its caller gives, such as `#/components/schemas` or `#/$defs` |
| `src/SplashTheMusical/Schemas/SchemaFilter.cs` | One filter of the switch of a schema's level |
| `src/SplashTheMusical/Config/LevelConfig.cs` | The block of a type drawn one level at a time, which the type's id names, such as `openapi` |
| `src/SplashTheMusical/Levels` | The level model, the trail and its focus, and the drawing |
| `src/SplashTheMusical/Levels/LevelDrill.cs` | The levels an animation's `drill` steps walk, and their animation ids |
| `src/SplashTheMusical/Animations/AnimationReader.Basic.cs` | Reads a step's `drill` and writes the slide's tracks, in `SlideLevels` |
