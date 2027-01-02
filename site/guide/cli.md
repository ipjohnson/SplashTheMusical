# The `stm` command

`stm` renders, checks and formats Mermaid files from a shell. It comes in two builds that run one command. .NET's `stm`
is a native AOT build of `src/SplashTheMusical.Cli`, so it starts at once and needs no .NET runtime. The npm package
`splash-the-musical-cli` runs it in node. The command itself is `src/SplashTheMusical.Commands`, which InauguralSwim
transpiles, so both builds take the same options and give the same output, messages, exit codes and files. Both draw
the icons of `SplashTheMusical.IconPacks`, which the npm `stm` takes from the npm package `splash-the-musical-icons`.

```console
$ stm render diagram.mmd -o diagram.svg --theme dark
$ stm render plans.mockup -o plans.png
$ stm parse diagram.mmd
$ stm format diagram.mmd
$ stm animate --check diagram.mmd
$ stm render --animated diagram.mmd -o diagram
$ stm mockup --check plans.mockup
$ stm figure --check life.figure
```

## Install

No package ships .NET's `stm` yet, so publish it from a clone of the repository. npm installs the node build, which
needs node 22:

::: code-group

```console [C#]
$ dotnet publish src/SplashTheMusical.Cli
$ .artifacts/publish/SplashTheMusical.Cli/release/stm version
```

```console [TypeScript]
$ npm install --global splash-the-musical-cli
$ stm version
```

:::

`stm version` prints the STM version and the mermaid.js version STM is checked against. `npx splash-the-musical-cli`
runs the node build without installing it. Dart has no `stm`.

## Input and output

Each command reads one `.mmd`, `.mockup` or `.figure` file, or standard input when the file is missing or `-`. `render` and
`format` write to standard output unless `-o` names a file. `stm` exits with 0 on success, 1 when the diagram or a file
is refused, and 2 on a usage error, after which it prints its usage. `stm help` prints the usage.

## render

`stm render` parses the diagram and writes its SVG, or its PNG. Its diagnostics go to standard error.

| Option | What it does |
|---|---|
| `--look <name>` | Draws in one of STM's [looks](/guide/looks): `stm`, the default, `mermaid`, which draws what mermaid.js draws, `calm`, `calm-dark`, `paper`, `paper-dark`, `soft`, `soft-dark`, `lift`, `studio`, `midnight` or `neon`. It wins over a `%% @look` comment of the source |
| `--theme <name>` | Names a mermaid theme, such as `dark` or `forest` |
| `--config <file>` | Reads a JSON file of mermaid's site config, as `mermaid.initialize` takes it. `--theme` overrides its theme |
| `--attributes` | Writes the [attribute output](/guide/attribute-output) for viewers without CSS, such as flutter_svg |
| `--animated` | Writes an [animated diagram](/guide/animation) for a player without CSS to the folder `-o` names: `base.svg`, a `layer-<n>.svg` per layer and `manifest.json`. Of an animation with endings, each ending it does not play goes to the folder `ending-<n>` |
| `--bundle` | Writes the manifest with each SVG's text inlined, as one JSON document |
| `--ending <name>` | Plays the named ending of the animation block instead of the first |
| `--png` | Writes a PNG to the file `-o` names. An `-o` that ends in `.png` writes one without it |
| `--scale <n>` | The pixels of the PNG per unit of the SVG, 2 by default |
| `--font <file>` | A font file to draw the PNG's text in, given once for each face. Without it, .NET's `stm` draws in the Liberation Sans it carries and the npm `stm` in the system's fonts |

`--animated` and `--bundle` write the attribute output, and exit with 1 when the diagram does not animate.

### A PNG

`stm render plans.mockup -o plans.png` writes a PNG of a mockup, and an `-o` of a Mermaid diagram that ends in `.png`
writes its PNG. It draws the attribute output, whether `--attributes` is given or not, and needs no browser. The PNG is
the SVG's viewBox times `--scale`. `stm` exits with 1 when the PNG would have more than 64 megapixels, and a smaller
scale then fits. A PNG is not written with `--animated` or `--bundle`.

.NET's `stm` draws the PNG with the package `SplashTheMusical.Raster` and SkiaSharp. It sets the text in Liberation
Sans, the font STM measures every label with, so each line sits where the SVG puts it, and it carries the font's
regular and bold faces. `dotnet publish` puts SkiaSharp's native library, `libSkiaSharp`, beside `stm`, which needs it
to write a PNG. The npm `stm` draws the PNG with resvg and carries no font, so without `--font` it draws in the
system's fonts, whose widths can differ from those STM measured. In both, `--font` draws the text in the font files it
names instead.

### A mockup's presets and libraries

A `.mockup` file names its preset with `preset` and its component libraries with `use`. `stm` reads them from files
and builds a `MockupRegistry` of them, as a host does:

```console
$ stm render plans.mockup --preset base=design/base.mockup --library app=design/app.mockup --default-preset base
```

| Option | What it does |
|---|---|
| `--preset <name>=<file>` | Gives the preset `name` from the file, once for each name |
| `--library <name>=<file>` | Gives the library `name` from the file, once for each name |
| `--default-preset <name>` | The preset of a source that names none, instead of `wireframe` |
| `--default-library <name>` | A library every source gets without `use`, once for each library |

`render`, `parse`, `format` and `mockup` take them. A problem of one of the files is printed with its path, line and
column, as `design/app.mockup:5:9: error UnknownTag: ...`, and `stm` exits with 1.

## parse

`stm parse` prints the diagnostics of the diagram to standard output, one per line in the form
[Parsing and diagnostics](/guide/parsing) describes. It exits with 1 when the diagram does not parse, so a CI job can
check a folder of diagrams with it. Of a `.mockup` file, it prints the diagnostics to standard error and the mockup's
source in its canonical form to standard output.

## format

`stm format` parses the diagram and writes it back as Mermaid text, as `Mermaid.Write` does. The
[generating page](/guide/generating) shows what it writes.

## animate

`stm animate` reads the front matter's `animation:` block, which the [animated diagrams](/guide/animation) page
describes. It takes one mode:

| Mode | What it prints |
|---|---|
| `--expand` | The source with its preset, steps or highlights replaced by the tracks and marks they become |
| `--resolve` | The resolved steps and tracks as JSON, with absolute times and the elements each track names |
| `--check` | Each problem of the block as a compiler prints it, and exits with 1 on an error. `--json` prints the problems as a JSON array instead |

`--expand` and `--resolve` print the block's problems to standard error.

A block's preset is one of the five stories `walk`, `build`, `tour`, `point` and `flow`, or `auto`, which picks one
by the diagram's type. `--expand` prints the tracks a preset becomes on the diagram, and `--check` reports another word
as an error that names the presets.

## mockup

`stm mockup` is for a `.mockup` file, a picture of a screen in STM's own format. It takes one mode:

| Mode | What it prints |
|---|---|
| `--reference` | The format on one page: the file, the forms of an element, every tag, attribute, selector and property the parser takes with their values, the presets' classes, the defaults and a worked example. A host puts it in an agent's instructions. `Mockup.Reference` is the same text |
| `--check` | Each problem of the file as a compiler prints it, `<file>:<line>:<column>: <severity> <code>: <message>`, with the warnings of a render of every state after the problems of the parse. It exits with 1 on an error. `--json` prints the problems as a JSON array of their `code`, `severity`, `message`, `line` and `column` instead, with the `file` of a problem in a preset or a library |
| `--components` | Each component of the libraries the [file options](#a-mockup-s-presets-and-libraries) give, with its library, its props and their defaults, its named slots, and whether a use's children are drawn. A host hands it to an agent, so the agent writes names and props that exist. `--json` prints them as a JSON array of their `name`, `library`, `props` with each `name` and `default`, `null` for a prop a use must give, `slots` and `children` instead. `MockupRegistry.Components` is the same list |
| `--from-html` | The mockup a one-file HTML prototype converts to, with `--width` as its canvas's width, 800 when left out. Each tag, attribute, rule, selector or declaration outside the subset is dropped, and printed on standard error as a warning with its line and column in the HTML. It exits with 1 when the HTML holds no element. `Mockup.FromHtml` is the same conversion |
| `--from-schema` | The mockup of the form a JSON Schema describes, or a body or schema of an OpenAPI 3.0 or 3.1 spec, with `--width` as its canvas's width, 480 when left out. `--focus` names the body or the schema, as in `stm render`. Each problem is printed on standard error with its line and column. It exits with 1 on an error, such as a focus that names no schema, or a spec without `--focus`, which lists its bodies. [Schema documents](/guide/schema-documents#a-form-from-a-schema) shows a form. `Mockup.FromSchema` is the same conversion |

```console
$ stm mockup --check plans.mockup
plans.mockup:3:8: error UnknownProperty: 'float' is not supported. A box is a flex container: use flex-direction: row and justify-content.
```

```console
$ stm mockup --from-html prototype.html > prototype.mockup
prototype.html:12:5: warning UnknownSelector: The at-rule '@media' is dropped with what it holds. A mockup draws one canvas of one size, so it takes no media query, and STM fetches no import or font.
```

```console
$ stm mockup --from-schema shop.yaml --focus '/orders > POST > body' > order.mockup
$ stm render order.mockup -o order.svg
```

```console
$ stm mockup --components --library app=design/app.mockup
PlanCard, library app
  prop title, required
  prop steps = ""
  prop status = "info"
  slot actions
  takes children
```

## figure

`stm figure` is for a `.figure` file, a picture of STM's own that explains how something works. `render`, `parse` and
`format` take the file too. It takes one mode:

| Mode | What it prints |
|---|---|
| `--reference` | The language on one page: when to write a figure and when a Mermaid type, its lines, the forms of a block, a hop, an edge, a question, a line of a track, a line of a lane, a part of a map, a step of a route and a block of a nest, the tones and six worked examples. A host puts the whole page in an agent's instructions |
| `--check` | Each problem of the file as a compiler prints it, `<file>:<line>:<column>: <severity> <code>: <message>`. It exits with 1 on an error. `--json` prints the problems as a JSON array of their `code`, `severity`, `message`, `line` and `column` instead |
| `--from-flowchart` | The figure that a Mermaid flowchart converts to, for you to finish. Its longest chain from a start to an end is the path. On standard error it prints what it does not keep, such as a colour or a subgraph, and then the problems `--check` gives the figure, such as each block with no sentence |

```console
$ stm figure --check life.figure
life.figure:4:3: warning NoSentence: The block 'queued' has no sentence. Say in one sentence what happens here.
```

The `SplashTheMusical` package carries an agent skill, `skills/splashthemusical-figure/SKILL.md`, which tells an agent
when to write a figure and when a Mermaid type, and how to write a figure from what a reader would ask.
