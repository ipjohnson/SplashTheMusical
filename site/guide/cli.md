# The `stm` command

`stm` renders, checks and formats Mermaid files from a shell. It is a native AOT build of `src/SplashTheMusical.Cli`, so
it starts at once and needs no .NET runtime.

```console
$ stm render diagram.mmd -o diagram.svg --theme dark
$ stm parse diagram.mmd
$ stm format diagram.mmd
$ stm animate --check diagram.mmd
$ stm render --animated diagram.mmd -o diagram
```

## Build it

No package ships `stm` yet. Publish it from a clone of the repository:

```console
$ dotnet publish src/SplashTheMusical.Cli
$ .artifacts/publish/SplashTheMusical.Cli/release/stm version
```

`stm version` prints the STM version and the mermaid.js version STM is checked against.

## Input and output

Each command reads one `.mmd` file, or standard input when the file is missing or `-`. `render` and `format` write to
standard output unless `-o` names a file. `stm` exits with 0 on success, 1 when the diagram or a file is refused, and 2
on a usage error, after which it prints its usage. `stm help` prints the usage.

## render

`stm render` parses the diagram and writes its SVG. Its diagnostics go to standard error.

| Option | What it does |
|---|---|
| `--look <name>` | Draws in one of STM's [looks](/guide/looks): `calm`, `calm-dark`, `paper`, `paper-dark`, `soft`, `soft-dark`, `lift`, `studio`, `midnight` or `neon`. Without it the diagram is drawn in mermaid.js's look |
| `--theme <name>` | Names a mermaid theme, such as `dark` or `forest` |
| `--config <file>` | Reads a JSON file of mermaid's site config, as `mermaid.initialize` takes it. `--theme` overrides its theme |
| `--attributes` | Writes the [attribute output](/guide/attribute-output) for viewers without CSS, such as flutter_svg |
| `--animated` | Writes an [animated diagram](/guide/animation) for a player without CSS to the folder `-o` names: `base.svg`, a `layer-<n>.svg` per layer and `manifest.json`. Of an animation with endings, each ending it does not play goes to the folder `ending-<n>` |
| `--bundle` | Writes the manifest with each SVG's text inlined, as one JSON document |
| `--ending <name>` | Plays the named ending of the animation block instead of the first |

`--animated` and `--bundle` write the attribute output, and exit with 1 when the diagram does not animate.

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
