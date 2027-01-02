![Splash The Musical: a mermaid holding C# above the New York skyline. An AgentDriver original.](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/artwork/01-poster-classic-480.png)

[![Main](https://github.com/ipjohnson/SplashTheMusical/actions/workflows/main.yml/badge.svg)](https://github.com/ipjohnson/SplashTheMusical/actions/workflows/main.yml)
[![NuGet](https://img.shields.io/nuget/v/SplashTheMusical)](https://www.nuget.org/packages/SplashTheMusical)
[![npm](https://img.shields.io/npm/v/splash-the-musical)](https://www.npmjs.com/package/splash-the-musical)
[![MIT](https://img.shields.io/badge/license-MIT-blue)](https://github.com/ipjohnson/SplashTheMusical/blob/main/LICENSE)

**A re-imagining of Mermaid, your diagrams, and your data.**

SplashTheMusical (STM) turns text into pictures that explain themselves, as SVG or PNG, with no browser. It runs in
.NET, TypeScript and Dart, and from a shell.

- **[Mermaid, re-imagined.](#mermaid-re-imagined)** The Mermaid you already have draws in layouts that say more.
  Comments add who, how long and why, and the source still draws on GitHub.
- **[Your diagrams.](#your-diagrams)** For what Mermaid has no diagram for, STM has types of its own. A `figure` explains
  how something works, and a `mockup` shows a screen.
- **[Your data.](#your-data)** Hand STM the file itself: an OpenAPI spec, a `.proto`, a SQL schema, a JSON document and
  more. The file is the diagram, and nobody redraws it.

[Try it in your browser](https://ipjohnson.github.io/SplashTheMusical/playground) ·
[Get started](#get-started) ·
[Read the guide](https://ipjohnson.github.io/SplashTheMusical/guide/getting-started)

![A flowchart of an order, from the shopper through the storefront and the order service to inventory, payments, the warehouse and email. A dot carries each request along its edge, and marks and badges land on the nodes as each step ends.](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/checkout.svg)

This is one SVG file, and no script runs in it. It is
[a Mermaid flowchart with an `animation:` block](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/readme/sources/checkout.mmd).

## Mermaid, re-imagined

[One plain gantt chart](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/readme/sources/plan.mmd), drawn twice from the same source:

| As mermaid.js draws it, with `--look mermaid` | As STM draws it |
|---|---|
| ![A gantt chart in mermaid.js's drawing: each task's name is inside its bar, over coloured bands](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/plan-mermaid.svg) | ![The same gantt chart in STM's layout: names in a column, a legend, a line from each task to the one that starts after it, and a sign on each critical task](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/plan-stm.svg) |

**Comments say the rest.** A line such as `%% @owner Mei` adds a detail to the statement under it:

```mermaid
  %% @owner Mei @progress 45% @planned 10d
  %% @note The bank changed its message format.
  Card payments :active, crit, pay, after orders, 16d
  %% @wait The bank tests our messages.
  Approval :crit, bank, after pay, 5d
```

![The gantt chart with its comments drawn: owners in a column, the card payments 45% done and 6 days over the outline of their plan, a hatched wait for the bank, and a line at January 27](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/plan-comments.svg)

mermaid.js ignores comments, so [the source](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/readme/sources/plan-comments.mmd) still draws anywhere Mermaid
does. A misspelt word is a warning with its line, and never stops a drawing.

| Sequence: phases, times, failures and retries | XY chart: targets, events and callouts |
|---|---|
| ![A sequence diagram of a room booked at the second try, in two phases, with the time of each message, a failed message in red and the retry that worked in green](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-sequence.svg) | ![A chart of books lent per month with a target line, the month the opening hours changed and the highest value called out](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-xychart.svg) |
| **User journey**: quotes and fixes | **Git graph**: what each branch is for, and when |
| ![A user journey as a curve with a face at each step, a quote at the lowest one and the fix for it](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-journey.svg) | ![A git graph on a time scale: a search branch and a fix branch, each with a sentence, and a note at the fix](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-gitgraph.svg) |
| **Treemap as bars**: `%% @view bars` | **Flowchart as a matrix**: `%% @view matrix` |
| ![What fills a disk, as sorted bars with their sizes and shares](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-treemap.svg) | ![The references between 25 projects as a matrix, with the cell that closes a cycle marked](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-matrix.svg) |

Gantt, sequence, ER, XY chart, user journey and git graph draw in STM's layouts with nothing to turn on. Every other
Mermaid type keeps mermaid.js's layout, and takes a title, a subtitle, notes and sources from its comments.
[The enhanced layouts](https://ipjohnson.github.io/SplashTheMusical/guide/looks#the-default-and-mermaid-js-s-drawing) shows each type, and
[every word](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/enhanced-diagrams.md#each-types-words) is listed by type.

**Every type of Mermaid 12.3 is here**: flowchart, sequence, class, state, ER, gantt, git graph, mindmap, timeline,
user journey, kanban, pie, XY chart, quadrant chart, radar, sankey, treemap, tree view, packet, block, architecture,
C4, requirement, ZenUML, Venn, use case, swimlane, Ishikawa, Wardley map, Cynefin, railroad, event modeling and
agentflow, with front matter, directives, themes and config. To get mermaid.js's drawing of any of them, write `%%
@look mermaid` in the source or pass `--look mermaid`.

## Your diagrams

### Figure: how something works

A `figure` is for a picture that Mermaid has no type for. You write what it says, in plain lines. STM decides where
everything goes, and the source has no colour, size or position.

```text
lane Ramp: One lane, moved by a motor
  lowered 08:40 .. 08:52
  jammed [stuck] .. 09:03: A strap of a trailer is in the hinge.
  lowered .. 09:11
  fail at 08:52 -> Crew: the alarm sounds
  starts at 09:03 -> Ferry: the ramp is free
```

![Why a ferry left eleven minutes late: the ferry, the ramp and the crew as lanes on one clock, with an arrow wherever one of them set off something in another](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/figure/late-ferry-calm.svg)

Those six lines are the middle lane of [this figure's source](https://github.com/ipjohnson/SplashTheMusical/blob/main/corpus/figure/late-ferry.figure). A figure has one of
six arrangements, by the question it answers:

| The reader asks | Write |
|---|---|
| What is the usual way, and what happens off it? | [`path:`](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/figure.md#a-path-with-blocks-beside-it), a life cycle with what goes wrong beside it |
| Which case leads where? | [`questions:`](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/figure.md#questions-over-outcomes) over their outcomes |
| How do several processes differ? | [`track`](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/figure.md#tracks-on-shared-stages), each process on the same stages |
| How do things hold each other up? | [`lane`](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/figure.md#lanes-on-one-clock), on one clock |
| Which parts does a system have? | [`map:`](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/figure.md#a-map-with-a-route), with numbered routes |
| What sits inside what? | [`nest`](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/figure.md#nesting) |

| A life cycle | Three processes on the same stages |
|---|---|
| ![The life cycle of a pull request: its main path down the middle, with what sends it back and what closes it at the sides](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/figure/pull-request-calm.svg) | ![Three ways a parcel reaches a customer, as three columns over shared stages, with a table of what each takes and costs](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/figure/parcel-ways-calm.svg) |

### Mockup: what a screen looks like

A `mockup` is a screen written as a tree of tags, in YAML or in HTML, and styled with a subset of CSS. It has named
states, data that fills a repeat, and built-in components with Material Design 3's names.

![Three states of a Team screen side by side: an empty page with an Invite people button, an Invite people dialog over the list, and the list of three teammates](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/mockup.svg)

```yaml
mockup
canvas: { width: 460 }
body:
  - .toolbar:
      - h2: Team
      - .spacer:
      - button.primary: Invite people
  - p: Nobody else is here yet. Invite your team to work together.
```

`stm mockup --from-html` converts a one-file HTML prototype, and `stm mockup --from-schema` writes the form of a JSON
Schema or an OpenAPI request body. [The reference](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/mockup.md) has the rest.

### Made for agents too

Both types are short to write and say what is wrong with them. `stm figure --reference` and `stm mockup --reference`
print the language for an agent's instructions, and `--check` reports each problem with its line and column. STM has
[skills](https://github.com/ipjohnson/SplashTheMusical/blob/main/src/SplashTheMusical/skills) that say when to write a figure and how to animate a diagram.

Both types are new, and their syntax may still change. STM does not draw the lines of a map's routes
yet, and writes their steps under the map.

## Your data

Point `stm` at the file you have. It needs no Mermaid around it and no conversion:

```bash
stm render orders.proto --focus OrderService -o service.svg
```

| An OpenAPI operation | A Protocol Buffers service |
|---|---|
| ![The POST operation of /plans/{id}/steps: its parameters, its body and its 201 and 404 responses, under breadcrumbs](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/openapi.svg) | ![The service OrderService with its four calls, each with its request, what it does and its response, under breadcrumbs](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/protobuf.svg) |
| **A GraphQL type** | **A TOML document** |
| ![The type Order of a GraphQL schema, with its fields and their types, under breadcrumbs](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/graphql.svg) | ![A TOML document as an outline: its package table open with its name, version, license and keywords, its dependencies closed, and its bin open](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/data.svg) |

| The file | What you see |
|---|---|
| [OpenAPI](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/openapi.md) 3.0 and 3.1 | Paths, operations, parameters, bodies, responses and schemas |
| [AsyncAPI](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/asyncapi.md) 2.x and 3.x | Channels, operations, messages and payloads |
| [GraphQL](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/graphql.md) schema | Queries, mutations and types |
| [Protocol Buffers](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/protobuf.md) | Services, calls and messages |
| [WSDL](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/xsd.md#wsdl) 1.1 | Services, ports, operations and messages |
| [JSON Schema](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/json-schema.md), [Avro](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/avro.md) and [XML Schema](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/xsd.md) | Fields with their types and constraints, down to the last one |
| [SQL](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/sql.md) of PostgreSQL, MySQL, SQLite or SQL Server | The `CREATE TABLE` statements as an ER diagram |
| [JSON, YAML and TOML](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/data-documents.md) | The document as an outline |

**A large file never becomes a large drawing.** A spec or a schema draws one level at a time, and an outline opens as
many rows as its frame holds. `--focus` names the level to draw, and in the viewers a click goes down to it. SQL draws
whole, with each foreign key ending at its column:

![A library's SQL file as an ER diagram: authors, books, members, cards and loans, each a card with its columns, and a line for each foreign key](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/sql.svg)

## The same for all three

### Looks

Ten looks restyle any diagram: `calm`, `paper` and `soft`, each light and dark, and `lift`, `studio`, `midnight` and
`neon`. Each holds text to a contrast of at least 4.5 to 1. A host adds a look or a colour scheme of its own.
[The looks guide](https://ipjohnson.github.io/SplashTheMusical/guide/looks) shows them all.

| Look | One flowchart |
|---|---|
| `calm` | ![A flowchart of four steps in the look calm](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/look-calm.svg) |
| `paper` | ![The same flowchart in the look paper](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/look-paper.svg) |
| `studio` | ![The same flowchart in the look studio](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/look-studio.svg) |
| `neon` | ![The same flowchart in the look neon](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/look-neon.svg) |

### Animation

One line of front matter plays a Mermaid diagram as a story, such as a walk through a flowchart or the biggest slice of
a pie:

```yaml
---
animation: auto
---
```

To tell the story yourself, give it steps with captions. Mockups and schema documents play too. The SVG plays with CSS
alone, and mermaid.js ignores the block. [The animation guide](https://ipjohnson.github.io/SplashTheMusical/guide/animation) plays each kind.

### Viewers and editors

The element `<stm-diagram>` for web pages and the widget `StmDiagram` for Flutter pan, zoom, play and drill down, with
no server. Each has an editor that colours STM source, and the web one marks its problems.

### Diagrams as code

Parse a Mermaid diagram into a typed document, change it, and write it back as Mermaid. A bad source gives diagnostics
with a line and a column, and `TryParse` never throws on one:

```csharp
using SplashTheMusical;
using SplashTheMusical.Diagrams.Flowchart;

var chart = (FlowchartDocument)Mermaid.Default.Parse("""
	flowchart LR
	  A[Order placed] --> B{In stock?}
	""");
chart.Nodes.Add(new FlowchartNode("C") { Label = "Ship", Shape = "square" });
chart.Edges.Add(new FlowchartEdge("B", "C", "B-C") { Label = "yes" });

string text = Mermaid.Default.Write(chart);
```

## Get started

**From a shell**, with node 22:

```bash
npm install --global splash-the-musical-cli
stm render order.mmd --look calm -o order.svg
stm render order.mmd -o order.png --scale 2
```

**In .NET 10:**

```bash
dotnet add package SplashTheMusical
```

```csharp
using SplashTheMusical;

string svg = Mermaid.Default.RenderSvg("""
	flowchart LR
	  A[Order placed] --> B{In stock?}
	  B -->|yes| C[Ship]
	  B -->|no| D[Back-order]
	""", new RenderOptions { Look = "calm" });
```

A host that uses dependency injection registers `IMermaid` with `services.AddSplashTheMusical()`.

`stm` knows a data file by its name. The library gets only text, so start the text with a line that names the type,
such as `sql`, `graphql`, `protobuf` or `json`. OpenAPI, AsyncAPI and JSON Schema documents need no such line. For
Avro, GraphQL, Protocol Buffers, SQL, XML Schema and WSDL, also pass `SchemaModules.All` as the `modules` of a
`Mermaid`.

**In TypeScript**, with no dependency:

```bash
npm install splash-the-musical
```

```ts
import { renderSvg } from 'splash-the-musical';

const svg = renderSvg(`
flowchart LR
  A[Order placed] --> B{In stock?}
  B -->|yes| C[Ship]
  B -->|no| D[Back-order]
`);
```

**In Dart and Flutter**, by git, as [the Dart page](https://ipjohnson.github.io/SplashTheMusical/guide/hosting/dart) shows.

### Every package

| For | Package |
|---|---|
| .NET | [`SplashTheMusical`](https://www.nuget.org/packages/SplashTheMusical), the library |
| .NET | `SplashTheMusical.Raster`, PNG with SkiaSharp |
| .NET | `SplashTheMusical.IconPacks`, icons from Material Symbols, SVG Logos and Font Awesome |
| .NET | `SplashTheMusical.Layout.Sugiyama`, one more layout engine |
| A shell | `splash-the-musical-cli`, the `stm` command. `dotnet publish src/SplashTheMusical.Cli` in a clone builds it with native AOT |
| TypeScript | [`splash-the-musical`](https://www.npmjs.com/package/splash-the-musical), the library, and `splash-the-musical-icons` |
| A web page | `splash-the-musical-viewer`, the element `<stm-diagram>`, and `splash-the-musical-editor`, a CodeMirror 6 editor |
| Dart and Flutter | `splash_the_musical`, `splash_the_musical_viewer` and `splash_the_musical_icons` |

## Built for a host

- **Native AOT from the start.** STM uses no reflection, no regex and no runtime code generation. CI publishes the
  `stm` command and a sample host with native AOT on Linux, macOS and Windows, and fails when their results differ from
  the JIT run. STM also runs in WebAssembly, as the playground shows.
- **One dependency.** The core package references only `Microsoft.Extensions.DependencyInjection.Abstractions`.
- **Safe for input you did not write.** Every call has a deadline and size limits, and a `CancellationToken` stops it.
  The SVG is written through an allowlist of elements, attributes and CSS values. STM never fetches an image or a font.
- **Extensible.** A host adds its own layout engine, text measurer, icons, theme provider, look and colour scheme.
- **One implementation in three languages.** The TypeScript and Dart packages are STM's C# transpiled, and each release
  holds them to the SVGs that the .NET package draws.

## Compatible with Mermaid

STM follows mermaid.js 12.3.0. Every change is tested on a corpus of cases whose expected results come from that
mermaid.js running in Chromium. [The comparison](https://ipjohnson.github.io/SplashTheMusical/compare/) shows both drawings of every case side by side, and
[the parity report](https://ipjohnson.github.io/SplashTheMusical/parity) gives each type's rates in the look `mermaid`.

Graph diagrams, such as flowcharts, class and state diagrams, are where the look `mermaid` can differ most, because STM
lays mermaid's `elk` layout out with an engine of its own. `layout: dagre` picks STM's port of the dagre that
mermaid.js uses. [Layout engines](https://ipjohnson.github.io/SplashTheMusical/guide/layout-engines) describes the choices.

## Read more

The [documentation site](https://ipjohnson.github.io/SplashTheMusical/) has the guide, with every example in C#, TypeScript and Dart:

- **Draw**: [getting started](https://ipjohnson.github.io/SplashTheMusical/guide/getting-started), [the `stm` command](https://ipjohnson.github.io/SplashTheMusical/guide/cli),
  [looks](https://ipjohnson.github.io/SplashTheMusical/guide/looks), [animation](https://ipjohnson.github.io/SplashTheMusical/guide/animation) and [schema documents](https://ipjohnson.github.io/SplashTheMusical/guide/schema-documents)
- **Build on it**: [parsing](https://ipjohnson.github.io/SplashTheMusical/guide/parsing), [generating and writing](https://ipjohnson.github.io/SplashTheMusical/guide/generating),
  [extending STM](https://ipjohnson.github.io/SplashTheMusical/guide/extending/) and [layout engines](https://ipjohnson.github.io/SplashTheMusical/guide/layout-engines)
- **Host it**: [.NET](https://ipjohnson.github.io/SplashTheMusical/guide/hosting/dotnet), [TypeScript](https://ipjohnson.github.io/SplashTheMusical/guide/hosting/typescript),
  [Dart and Flutter](https://ipjohnson.github.io/SplashTheMusical/guide/hosting/dart), [limits for untrusted input](https://ipjohnson.github.io/SplashTheMusical/guide/untrusted-input) and
  [performance](https://ipjohnson.github.io/SplashTheMusical/guide/performance)
- **Output**: [the stylesheet output](https://ipjohnson.github.io/SplashTheMusical/guide/stylesheet-output), [SVG for viewers without CSS](https://ipjohnson.github.io/SplashTheMusical/guide/attribute-output),
  [compact output](https://ipjohnson.github.io/SplashTheMusical/guide/compact-output), [strict styling](https://ipjohnson.github.io/SplashTheMusical/guide/strict-styling) and
  [labels in your own font](https://ipjohnson.github.io/SplashTheMusical/guide/fonts)

The repository holds the designs: [enhanced Mermaid](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/enhanced-diagrams.md), [figure](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/figure.md),
[mockup](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/mockup.md), [the viewers](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/viewers.md), [PNG](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/raster.md),
[adding a diagram type](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/adding-a-diagram-type.md) and [the artwork](https://github.com/ipjohnson/SplashTheMusical/blob/main/artwork/README.md).

STM is MIT licensed. The icon packages' icons keep their own licences, and
[THIRD-PARTY-NOTICES.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/THIRD-PARTY-NOTICES.md) lists the code derived from other projects.
