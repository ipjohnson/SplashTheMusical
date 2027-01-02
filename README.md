![Splash The Musical: a mermaid holding C# above the New York skyline. An AgentDriver original.](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/artwork/01-poster-classic-480.png)

[![Main](https://github.com/ipjohnson/SplashTheMusical/actions/workflows/main.yml/badge.svg)](https://github.com/ipjohnson/SplashTheMusical/actions/workflows/main.yml)
[![NuGet](https://img.shields.io/nuget/v/SplashTheMusical)](https://www.nuget.org/packages/SplashTheMusical)
[![npm](https://img.shields.io/npm/v/splash-the-musical)](https://www.npmjs.com/package/splash-the-musical)
[![MIT](https://img.shields.io/badge/license-MIT-blue)](https://github.com/ipjohnson/SplashTheMusical/blob/main/LICENSE)

**Mermaid diagrams without a browser: parsed, drawn and animated in .NET, Dart and TypeScript.**

SplashTheMusical (STM) reads Mermaid text and writes SVG or PNG. It needs no browser, no Node and no JavaScript engine.
It draws mermaid.js's diagram types in ten looks of its own, plays a diagram as a story step by step, and adds ten
diagram types mermaid.js does not have: a mockup of a screen, an OpenAPI spec, an AsyncAPI document, a JSON Schema, an
Avro schema, a GraphQL schema, a Protocol Buffers file, an XML Schema, the tables of a SQL file and a JSON, YAML or
TOML document.

[Try it in your browser](https://ipjohnson.github.io/SplashTheMusical/playground) ·
[Read the guide](https://ipjohnson.github.io/SplashTheMusical/guide/getting-started) ·
[Compare it with mermaid.js](https://ipjohnson.github.io/SplashTheMusical/compare/)

![A flowchart of an order, from the shopper through the storefront and the order service to inventory, payments, the warehouse and email. A dot carries each request along its edge, and marks and badges land on the nodes as each step ends.](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/checkout.svg)

The figure above is one SVG file, and no script runs in it. `stm render` wrote it from
[a flowchart with an `animation:` block](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/readme/sources/checkout.mmd),
in the look `neon`.

## Quick start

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

The npm package is the same code transpiled to TypeScript, with no dependency:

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

From a shell, the `stm` command does the same work. npm installs it for node 22:

```bash
npm install --global splash-the-musical-cli
stm render order.mmd --look calm -o order.svg
stm render order.mmd -o order.png --scale 2
```

## What STM draws

### Mermaid's diagram types

Flowchart, sequence, class, state, ER, gantt, git graph, mindmap, timeline, user journey, kanban, pie, XY chart,
quadrant chart, radar, sankey, treemap, tree view, packet, block, architecture, C4, requirement, ZenUML, Venn, use
case, swimlane, Ishikawa, Wardley map, Cynefin, railroad, event modeling and agentflow. STM follows mermaid.js 12.3.0,
with its front matter, directives, themes and config.

| Sequence | XY chart |
|---|---|
| ![A sequence diagram of a page, a worker and STM, in the look midnight](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-sequence.svg) | ![A bar chart of renders per day, in the look midnight](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-xychart.svg) |
| **Class** | **ER** |
| ![A class diagram of IMermaid, Mermaid and IDiagramModule, in the look midnight](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-class.svg) | ![An ER diagram of customers, orders and lines, each a card with its columns, in the look midnight](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-er.svg) |
| **State** | **Git graph** |
| ![A state diagram of editing, parsing and drawing, in the look midnight](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-state.svg) | ![A git graph of a feature branch merged into main, in the look midnight](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/type-gitgraph.svg) |

### Ten looks

With no look named, STM draws in the look `stm`, which has mermaid.js's colours, and its shapes in every type but the
gantt chart, the sequence diagram, the ER diagram, the XY chart, the user journey and the git graph, which have a layout
of STM's own. The look `mermaid` draws what mermaid.js draws in every type. `RenderOptions.Look`, `stm render --look` or the comment
`%% @look calm` at the top of a source names one of these:
`calm`, `paper` and `soft`, each in a light and a dark palette, and `lift`, `studio`, `midnight` and `neon`, which add
shadows, glows and sheens. Every look holds text to a contrast of at least 4.5 to 1, and gives the classes `done`,
`active`, `idle` and `blocked` their own colours. A host adds its own look or colour scheme.
[The looks guide](https://ipjohnson.github.io/SplashTheMusical/guide/looks) shows all ten.

| Look | One flowchart |
|---|---|
| `calm` | ![A flowchart of four steps in the look calm](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/look-calm.svg) |
| `paper` | ![The same flowchart in the look paper](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/look-paper.svg) |
| `studio` | ![The same flowchart in the look studio](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/look-studio.svg) |
| `neon` | ![The same flowchart in the look neon](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/look-neon.svg) |

### Animation

An `animation:` block in the front matter tells the diagram as a story. Each step has a caption and actions, such as a
dot that travels an edge, a mark on a node or a counter that runs up:

```yaml
---
animation:
  steps:
    - label: The shopper places the order
      travel: Shopper -> Storefront "POST /orders"
    - label: The payment provider is slow today
      travel: Orders -> Payments "charge $48"
      count: { at: Payments, from: 120, to: 2400, unit: ms, as: warn }
---
flowchart LR
  Shopper([Shopper]) --> Storefront[Storefront]
  Storefront --> Orders[Order service]
  Orders --> Payments[Payment provider]
```

`animation: auto` is the short form. It picks the story that fits the diagram's type: it walks a flowchart or a
sequence diagram, builds a class diagram or a mindmap, and points at a chart's biggest entry. Every diagram type
animates. mermaid.js and GitHub ignore the block and draw the finished diagram, so an animated source is still a
Mermaid source.

The SVG plays in a browser with CSS alone. For a player without CSS, such as Flutter, `Mermaid.Render` gives the layers
and a manifest of the steps, and `stm render --animated` writes them as files. The stylesheet plays the story once, and
a player repeats it and steps through it, so the figure at the top is set to repeat.
[The animation guide](https://ipjohnson.github.io/SplashTheMusical/guide/animation) plays an example of each story.

### Mockups

A `mockup` is a picture of a screen, written as a tree of tags in YAML or in HTML and styled with a subset of CSS. It
has named states, data that fills a repeat, components, and built-in components with Material Design 3's names. It
draws in every look and animates like any diagram.

![Three states of a Team screen side by side: an empty page with an Invite people button, an Invite people dialog over the list, and the list of three teammates](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/mockup.svg)

In YAML, the key `body` holds the tree, one element to a line:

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

In HTML, the key `html` holds the same tree in place of `body`:

```yaml
mockup
canvas: { width: 460 }
html: |
  <div class="toolbar">
    <h2>Team</h2>
    <div class="spacer"></div>
    <button class="primary">Invite people</button>
  </div>
  <p>Nobody else is here yet. Invite your team to work together.</p>
```

The two sources draw the same SVG, a toolbar over a line of text.
[The figure's source](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/readme/sources/team.mockup) adds the
states, the table and its data.

The format suits an agent. `stm mockup --reference` prints it on one page for an agent's instructions.
`stm mockup --check` reports each problem with its line and column, `stm mockup --from-html` converts a one-file HTML
prototype, and `stm mockup --from-schema` writes the form of a JSON Schema or an OpenAPI request body.
[docs/mockup.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/mockup.md) is the reference. The type is
experimental, so its syntax and API may still change.

### OpenAPI specs, AsyncAPI documents, JSON, Avro, GraphQL, Protobuf and XML schemas, and data documents

STM draws an OpenAPI 3.0 or 3.1 spec as it is, one level at a time: the paths, then a path's operations, then an
operation's parameters, body and responses, then a schema's fields. It draws an AsyncAPI 2.x or 3.x document from its
channels down to a payload's fields, a JSON Schema or an Avro schema from its root's fields down, a GraphQL schema from
its queries down to its types, a `.proto` file from its services down to its messages, and an XML Schema from its
elements down to their types. A drawing is one level under its breadcrumbs, so a large spec never becomes a large drawing. A JSON, YAML or TOML document is drawn as an outline with
its branches open as far as the frame has rows, and a branch that does not fit is cut with `…`. `--focus` names the level,
or the branch, to draw, and the viewers drill down on a click.

```bash
stm render plans.yaml --focus '/plans/{id}/steps > POST' -o post.svg
stm render user.schema.json --focus address -o address.svg
stm render order.avsc --focus customer -o customer.svg
stm render shop.graphql --focus 'Query > order' -o order.svg
stm render orders.proto --focus 'OrderService > Watch' -o watch.svg
stm render order.xsd --focus order -o order.svg
stm render orders.wsdl --focus 'OrderService > OrdersPort' -o port.svg
stm render package.toml -o package.svg
```

| An OpenAPI spec | A TOML document |
|---|---|
| ![The POST operation of /plans/{id}/steps: its parameters, its body and its 201 and 404 responses, under breadcrumbs](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/openapi.svg) | ![A TOML document as an outline: its package table open with its name, version, license and keywords, its dependencies closed, and its bin open](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/docs/readme/data.svg) |

[docs/openapi.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/openapi.md),
[docs/asyncapi.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/asyncapi.md),
[docs/json-schema.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/json-schema.md),
[docs/avro.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/avro.md),
[docs/graphql.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/graphql.md),
[docs/protobuf.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/protobuf.md),
[docs/xsd.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/xsd.md) and
[docs/data-documents.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/data-documents.md) describe the
nine types. A host adds the Avro, GraphQL, Protobuf, XML Schema and WSDL types with `SchemaModules.Avro`,
`SchemaModules.GraphQL`, `SchemaModules.Protobuf`, `SchemaModules.Xsd` and `SchemaModules.Wsdl`, and `stm` has them
already.

### SQL files

STM draws the `CREATE TABLE` statements of a `.sql` file as an ER diagram, in the words of PostgreSQL, MySQL, SQLite or
SQL Server. Each table lists its columns with their keys, and each foreign key is a line that ends at the row of its
column. The ends say whether it may be null and whether it is unique.

```bash
stm render schema.sql -o schema.svg
```

[docs/sql.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/sql.md) describes it. A host adds the type
with `SchemaModules.Sql`, and `stm` has it already.

### PNG without a browser

`SplashTheMusical.Raster` draws any render as a PNG with SkiaSharp, and `stm render -o diagram.png` does it from a
shell. The text is set in Liberation Sans, the font STM measures labels with, so each line sits where the SVG puts it.

```csharp
using SplashTheMusical;
using SplashTheMusical.Raster;

string svg = Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes });
byte[] regular = File.ReadAllBytes("LiberationSans-Regular.ttf");
byte[] bold = File.ReadAllBytes("LiberationSans-Bold.ttf");
byte[] png = RasterImage.Png(svg, new RasterOptions { Fonts = [regular, bold] });
```

## More than a renderer

**Parse and report.** `TryParse` reads a source into the typed document of its diagram type. It never throws on a bad
source, and each diagnostic has a line and a column:

```csharp
if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
{
	foreach (var diagnostic in diagnostics)
	{
		Console.WriteLine(diagnostic); // 4:1: error: Parse error on line 4: ...
	}
}
```

**Change a diagram in code.** Parse a diagram, change its document, and write it back as Mermaid text that mermaid.js
reads as the same diagram:

```csharp
using SplashTheMusical.Diagrams.Flowchart;

var chart = (FlowchartDocument)Mermaid.Default.Parse("""
	flowchart LR
	  A[Order placed] --> B{In stock?}
	""");
chart.Nodes.Add(new FlowchartNode("C") { Label = "Ship", Shape = "square" });
chart.Edges.Add(new FlowchartEdge("B", "C", "B-C") { Label = "yes" });

string text = Mermaid.Default.Write(chart);
```

`text` is:

```text
flowchart LR
    A[Order placed]
    B{In stock?}
    C[Ship]
    A --> B
    B -->|yes| C
```

**Show it in a page or an app.** The custom element `<stm-diagram>` of `splash-the-musical-viewer` and the Flutter
widget `StmDiagram` draw a source with no .NET and no server. The reader pans, zooms and fits the diagram, plays, pauses and steps its animation, and
drills through an OpenAPI spec. The web viewer also opens and closes a flowchart's groups. Each viewer has an editor
that colours STM source: a CodeMirror 6 language for the web, which also marks the diagnostics, and `StmSourceEditor`
for Flutter.

**Draw for viewers without CSS.** `SvgOutput.Attributes` writes SVG with no `style`, `marker` or `filter` element,
which `flutter_svg` draws as a browser draws the default output.

**Extend it.** A host adds its own layout engine, text measurer, icons, theme provider, look and colour scheme.
`SplashTheMusical.IconPacks` bundles icons cut from Material Symbols, SVG Logos and Font Awesome.

## Built for a host

- **Native AOT from the start.** STM uses no reflection, no regex and no runtime code generation. CI publishes the
  `stm` command and a sample host with native AOT on Linux, macOS and Windows, and fails when their results differ from
  the JIT run. STM also runs in WebAssembly, as the playground shows.
- **One dependency.** The core package references only `Microsoft.Extensions.DependencyInjection.Abstractions`.
- **Safe for input you did not write.** Every call has a deadline and size limits, and a `CancellationToken` stops it.
  The SVG is written through an allowlist of elements, attributes and CSS values. STM never fetches an image or a font.
- **Checked against mermaid.js, not against itself.** Every change is tested on a corpus of cases whose expected
  results come from the pinned mermaid.js running in Chromium.
- **One implementation in three languages.** The TypeScript and Dart packages are STM's C# transpiled, and each release
  holds them to the SVGs that the .NET package draws.

## Where it runs

| For | Package | How to get it |
|---|---|---|
| .NET 10 | `SplashTheMusical`, the parsers, writers, renderers and layout engines | `dotnet add package SplashTheMusical` |
| .NET 10 | `SplashTheMusical.Raster`, the PNG writer | `dotnet add package SplashTheMusical.Raster` |
| .NET 10 | `SplashTheMusical.IconPacks`, the bundled icons, which keep their own licences | `dotnet add package SplashTheMusical.IconPacks` |
| .NET 10 | `SplashTheMusical.Layout.Sugiyama`, the layout `sugiyama`, which a host registers itself | `dotnet add package SplashTheMusical.Layout.Sugiyama` |
| A shell | `stm`, as `splash-the-musical-cli` for node 22, or as a native AOT build that needs no runtime | `npm install --global splash-the-musical-cli`, or `dotnet publish src/SplashTheMusical.Cli` in a clone |
| Dart and Flutter | `splash_the_musical`, the library, `splash_the_musical_viewer`, the widget `StmDiagram`, and `splash_the_musical_icons` | By git at the tag `dart-v<version>` of a release, as [the Dart page](https://ipjohnson.github.io/SplashTheMusical/guide/hosting/dart) shows |
| TypeScript | `splash-the-musical`, the library | `npm install splash-the-musical` |
| A web page | `splash-the-musical-viewer`, the element `<stm-diagram>` | `npm install splash-the-musical-viewer` |
| A web page | `splash-the-musical-editor`, the CodeMirror 6 editor | `npm install splash-the-musical-editor` |
| TypeScript | `splash-the-musical-icons`, the bundled icons, for node and a web page | `npm install splash-the-musical-icons` |

Every package is MIT licensed, apart from the icons the icon packages hold.

## How close it is to mermaid.js

Each corpus case is compared at five levels: L0 accepts and refuses the same sources, L1 parses the same model, L2
draws the same elements, L3 places them in the same boxes within tolerance, and L4 compares the rasters of the two
SVGs. The [parity report](https://ipjohnson.github.io/SplashTheMusical/parity) gives each diagram type's rates, and the
[comparison](https://ipjohnson.github.io/SplashTheMusical/compare/) shows mermaid.js's drawing and STM's of every case
side by side. Both are rebuilt from the corpus on every push to main.

The graph diagrams, such as flowcharts, class and state diagrams, are where STM's drawing can differ most. Their
default layout is `elk`, and STM has no ELK engine of its own. A host can give it one through `IElkLayoutEngine`.
Without one, STM lays `elk` out with its own engine, the layout `dread`, which draws every edge at right angles and does
not reproduce mermaid.js's layout. `layout: dagre` picks STM's port of the dagre that mermaid.js uses.
[Layout engines](https://ipjohnson.github.io/SplashTheMusical/guide/layout-engines) describes the choices.

## Documentation

The [documentation site](https://ipjohnson.github.io/SplashTheMusical/) has the guide:

- [Getting started](https://ipjohnson.github.io/SplashTheMusical/guide/getting-started), in C#, TypeScript and Dart
- [Parsing and diagnostics](https://ipjohnson.github.io/SplashTheMusical/guide/parsing)
- [Generating and writing documents](https://ipjohnson.github.io/SplashTheMusical/guide/generating)
- [The `stm` command](https://ipjohnson.github.io/SplashTheMusical/guide/cli)
- [Limits for untrusted input](https://ipjohnson.github.io/SplashTheMusical/guide/untrusted-input)
- [Layout engines](https://ipjohnson.github.io/SplashTheMusical/guide/layout-engines) and
  [strict styling](https://ipjohnson.github.io/SplashTheMusical/guide/strict-styling)
- Hosting in [.NET](https://ipjohnson.github.io/SplashTheMusical/guide/hosting/dotnet),
  [TypeScript](https://ipjohnson.github.io/SplashTheMusical/guide/hosting/typescript) and
  [Dart and Flutter](https://ipjohnson.github.io/SplashTheMusical/guide/hosting/dart)
- [Looks](https://ipjohnson.github.io/SplashTheMusical/guide/looks) and
  [labels in your own font](https://ipjohnson.github.io/SplashTheMusical/guide/fonts)
- The [stylesheet output](https://ipjohnson.github.io/SplashTheMusical/guide/stylesheet-output), the
  [attribute output](https://ipjohnson.github.io/SplashTheMusical/guide/attribute-output) for viewers without CSS, and
  the [compact output](https://ipjohnson.github.io/SplashTheMusical/guide/compact-output)
- [Animated diagrams](https://ipjohnson.github.io/SplashTheMusical/guide/animation)
- [Extending STM](https://ipjohnson.github.io/SplashTheMusical/guide/extending/)
- [Performance](https://ipjohnson.github.io/SplashTheMusical/guide/performance): the style cache and `MermaidBufferPool`

The repository holds the designs:

- [The mockup type](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/mockup.md) and
  [its built-in components](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/mockup-components.md)
- [The viewers for the web and Flutter](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/viewers.md)
- [The PNG package](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/raster.md)
- [The parity plan](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/mermaid-parity-plan.md), STM's design
- [Adding a diagram type](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/adding-a-diagram-type.md)
- [Moving to another mermaid version](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/upstream-updates.md)
- [The artwork collection](https://github.com/ipjohnson/SplashTheMusical/blob/main/artwork/README.md), with all six logo concepts and the selected NuGet icon

STM is MIT licensed. Code derived from other projects is listed in
[THIRD-PARTY-NOTICES.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/THIRD-PARTY-NOTICES.md).
