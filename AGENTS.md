# Agent configuration

## Project

SplashTheMusical (STM) parses, generates and renders Mermaid diagrams in .NET. The design is
[docs/mermaid-parity-plan.md](docs/mermaid-parity-plan.md). Work on a diagram type follows
[docs/adding-a-diagram-type.md](docs/adding-a-diagram-type.md), its checklist, shared files and definition of done.

## Build and test

`global.json` pins the .NET 10 SDK and selects Microsoft.Testing.Platform for `dotnet test`. `mise install` provides
the SDK. The tasks are:

```bash
mise run build    # dotnet build SplashTheMusical.slnx
mise run test     # dotnet test --solution SplashTheMusical.slnx
mise run format   # dotnet format SplashTheMusical.slnx
mise run check    # fail on formatting drift
mise run ci       # what CI runs: build, test and the formatting check
mise run oracle   # mermaid.js facts for tools/oracle/cases, written to .artifacts/oracle
mise run oracle-test
mise run oracle-roundtrip  # fail when mermaid.js reads STM's written text of a corpus case differently, or refuses a random document
mise run oracle-explore [seed]  # the random documents of another seed through the oracle, refusals listed in .artifacts/oracle-explore/report.md
mise run colors            # rewrite corpus/colors.txt, khroma's results on mermaid's theme colours
mise run curves            # rewrite corpus/curves.txt and corpus/markers.txt, d3-shape's curves and mermaid's edge paths and markers
mise run treemaps          # rewrite corpus/treemaps.txt, d3-hierarchy's treemaps with mermaid's tiling and padding
mise run venn              # rewrite corpus/venn-layouts.txt, @upsetjs/venn.js's circles and text centres on the venn cases
mise run sankey-fixture    # rewrite tests/SplashTheMusical.Tests/Fixtures/Sankey/layouts.txt, d3-sankey's layouts of the sankey cases
mise run rough-fixture     # rewrite tests/SplashTheMusical.Tests/Fixtures/Rough/ops.txt, paths.txt and fills.txt, roughjs's drawables of the calls RoughTests, RoughPathTests and RoughFillTests check
mise run cose-fixture      # rewrite tests/SplashTheMusical.Tests/Fixtures/Cose, cytoscape-cose-bilkent's layouts, V8's Math.log and Math.pow and Chromium's Math.sin and Math.cos
mise run fcose-fixture     # rewrite tests/SplashTheMusical.Tests/Fixtures/Fcose, cytoscape-fcose's spectral layouts and layouts of the architecture graphs
mise run d3-format-fixture # rewrite tests/SplashTheMusical.Tests/Fixtures/D3Format/formats.txt, the d3-format mermaid bundles on D3FormatTests' specifiers
mise run api               # rewrite docs/api/SplashTheMusical.txt, the core's public API
mise run parity            # .artifacts/parity/<type>.md, each type's parity from the corpus, the ledgers and corpus/l4
mise run baseline          # .artifacts/layered-layout/elk-baseline.md, the dagre port and Mermaider's Sugiyama scored against ELK
mise run elk-survey        # .artifacts/layered-layout/elk-survey.md, the ELK options and graph features of the .elk.txt files
mise run elk-probe [options] <graph file>  # the pinned elkjs's layout of a graph file in the .elk.txt format; --help names the stage pins
mise run elk-diff [graphs] [seed] [--engine dagre|layered|S0..S8|E] [--nested <share>]  # seeded random graphs, flat and nested, through ELK and the dagre port or the layered engine's stages, smallest differing graphs in .artifacts/elk-diff
mise run stages            # a file per type in .artifacts/layered-layout/stages, each stage measure of docs/layered-layout/design.md on its recordings
mise run stage-totals      # the stage scores of .artifacts/layered-layout/stages added up over every type
mise run screenshots <cases>  # mermaid.js and STM side by side as PNGs of the named corpus cases, written to .artifacts/screenshots
mise run flutter-probe <svg folder>  # draw SVG files through flutter_svg 2.3.0, fail when it discards an element; needs flutter on PATH
mise run flutter-probe-corpus  # draw STM's attribute output of the cases in tools/flutter-svg-probe/cases through flutter_svg; needs flutter on PATH
mise run raster            # L4: rasterize both SVGs of every corpus case and rewrite corpus/l4/<type>.txt
mise run stm-attribute-svg # STM's attribute output of every corpus case, written to .artifacts/stm/attribute-svg
mise run same-picture [cases]  # fail when STM's attribute output of a case draws other than its stylesheet output in Chromium, and the case is not in tools/oracle/same-picture-exceptions.txt
mise run same-picture-looks    # the same on the diagrams LookSvgsTests draws in the tests' look, STM's own looks and colour schemes
mise run same-picture-animation [cases]  # fail when Chromium draws an animated diagram of AnimationSvgsTests, paused at a sampled time or a step's end, other than STM's FrameAt or FrameAtStep
mise run look-sheets       # a sheet per look of STM's own beside mermaid.js, in Chromium and flutter_svg, in .artifacts/look-sheets/sheets; needs flutter on PATH
mise run same-picture-compact [cases]  # fail when a case's output with the look option CompactOutput draws other than without it, in either output
mise run flutter-probe-compact # draw the compact attribute output of the cases in tools/flutter-svg-probe/cases through flutter_svg; needs flutter on PATH
mise run cascade-fixture   # rewrite tests/SplashTheMusical.Tests/Fixtures/Cascade/computed.txt, Chromium's computed styles of the cascade cases
mise run marker-fixture    # rewrite tests/SplashTheMusical.Tests/Fixtures/Markers/ends.txt, Chromium's end points and directions of the marker cases
mise run text-fixture      # rewrite tests/SplashTheMusical.Tests/Fixtures/Text/baselines.txt, Chromium's baselines of the text cases
mise run conformance-aot   # run the conformance tests under JIT and native AOT, and fail when their corpus results or attribute outputs differ
mise run fuzz-crash [sources] [seed]  # fail on a crash or missed deadline of 100,000 mutated sources per type, finds in .artifacts/fuzz/crash
mise run fuzz-diff [seconds] [seed]   # minimized sources STM and mermaid.js differ on, written to .artifacts/fuzz/differential
mise run fuzz-add [finds]             # add finds of fuzz-diff to the corpus with their oracle files
mise run bench             # STM's stages on corpus/benchmarks/cases.txt, JIT and AOT, written to .artifacts/bench
mise run bench-compare     # fail when a run is more than 10% worse than docs/benchmarks/stm.md
mise run bench-budget [--paired]  # fail when STM's parse or render rows are slower or allocate more than docs/benchmarks/mermaider-baseline.md or their row of docs/benchmarks/over-budget.txt, or a render is off its lines of docs/benchmarks/own-budget.txt
mise run bench-mermaider   # rewrite docs/benchmarks/mermaider-baseline.md, the budget STM is held to
mise run bench-dagre       # rewrite docs/benchmarks/dagre.md, the dagre port on graphs of 2 to 5, 10, 100 and 1,000 nodes
mise run bench-layered     # rewrite docs/benchmarks/layered.md, the layered engine and each of its stages beside the dagre port
mise run layered-budget [--bytes-only]  # fail when the layered engine takes longer or allocates more than the dagre port on a graph both lay out
mise run size              # print the sizes of SplashTheMusical.dll and the AOT stm
mise run site-playground   # publish site/wasm, STM for the browser, into site/public/playground for the site's playground page
mise run site-animation    # rewrite site/public/animation/*.svg, the animation guide's examples, with stm render
mise run pack              # pack the src projects to .artifacts/package, then publish and run the sample with AOT from them
mise run upstream-generate <checkout>          # rewrite src/SplashTheMusical/Config/Generated from mermaid's config schema
mise run upstream-generate <checkout> --check  # fail when the generated files differ from the committed ones
mise run upstream-fonts            # rewrite src/SplashTheMusical/Text/Generated from the fonts in tools/oracle/fonts
mise run upstream-compatibility    # rewrite src/SplashTheMusical/Generated from the mermaid version in tools/oracle/package-lock.json
mise run upstream-bump <version>   # move the oracle to another mermaid and write .artifacts/upstream/after/upstream-delta.md
```

`upstream-bump` runs `tools/upstream/bump.sh`. It clones the old and new mermaid tags into `.artifacts/upstream`, each
from the repository npm names for that version, and runs the conformance tests. It installs the new mermaid in
`tools/oracle`, re-extracts the corpus, rewrites the oracle files, `colors.txt`, `MermaidConfig`, `MermaidCompatibility`
and `docs/api/SplashTheMusical.txt`, runs the conformance tests again, and rewrites `corpus/l4`. `DeltaReport` in `tools/SplashTheMusical.Upstream` then compares the two sides. A bump to the version already pinned
changes no file. Each parser source under `src/SplashTheMusical/Diagrams` starts with one
`// Upstream grammar: <path in mermaid-js/mermaid>` line per grammar file it implements, so the report names the parser
of a changed grammar. `GrammarHeaderTests` fails when a parser source has none.

`.github/workflows/upstream-watch.yml` runs `upstream-bump` daily when npm's `latest` mermaid is not the pin, and opens
a pull request with the delta report. `.github/workflows/upstream-canary.yml` runs it weekly against the newest
pre-release and posts the report to the issue "mermaid.js pre-release canary". `tools/upstream/versions.mjs` picks the
versions, and `node --test tools/upstream/versions.test.mjs` tests it. [docs/upstream-updates.md](docs/upstream-updates.md)
describes the process.

`SplashTheMusical`, `SplashTheMusical.Layout` and `SplashTheMusical.Layout.Sugiyama` ship as packages, at the
`VersionPrefix` and `VersionSuffix` of `Directory.Build.props`. `tools/packages/pack.sh`, which CI's `packages` job runs,
packs them, fails when one is missing, and fails unless `samples/SplashTheMusical.Sample` publishes with native AOT from
them alone and runs. The sample renders a flowchart with `layout: sugiyama`, and runs the README's snippets of
cancellation and limits, of `SvgOutput.Attributes` and of STM's own looks. Pushing a
tag `v<version>` of a commit on main runs `.github/workflows/release.yml`, which publishes them to nuget.org through
trusted publishing as the nuget.org user in the repository variable `NUGET_USER`. Raise the version before each release,
because nuget.org refuses a version it has.

`MermaidCompatibility.MermaidJsVersion` is generated by `upstream-compatibility`, and `MermaidCompatibilityTests` fails
when it differs from the oracle's lock file. Run it after a mermaid upgrade.

The `stm` command is `StmCommand` in `src/SplashTheMusical.Cli`, which parses its arguments by hand. CI publishes it,
the sample and the conformance runner with native AOT and `-warnaserror` on Linux x64, macOS arm64 and
Windows x64. The `Test` step and the native conformance runner each write the corpus results to the file
`STM_RESULTS_FILE` names, and `AttributeOutputCorpusTests` writes the SHA-256 of each case's attribute output to the
file `STM_ATTRIBUTE_RESULTS_FILE` names. CI fails when the JIT and native files differ. A test that holds a layout or
render to the wall-clock `ResourceLimits.Default.RenderDeadline` is in the TUnit category `Deadline`, and the Windows
and macOS jobs' two test steps leave that category out, because their Debug builds miss the deadline. Linux runs it.
A test that checks text lifts the deadline, as `RoundTripPropertyTests.WithoutDeadline` does. CI also publishes `stm`
with `-p:StmReflectionProbe=true`,
which compiles `Probe/ReflectionProbe.cs` with the analyzers off, and fails unless ILC refuses it.

Text is measured through `ITextMeasurer`. The default, `FontTableTextMeasurer`, reads the advance widths and kerning in
`src/SplashTheMusical/Text/Generated/FontTables.g.cs`, which only `upstream-fonts` writes. `FontTableWriter.Families`
lists the families and their aliases. The tables also hold the outline box of each printable ASCII glyph, which
`FontTableTextMeasurer` gives through the internal `ITextInkMeasurer`, because Chromium unites an SVG text's `getBBox`
with its glyphs' outlines. `TreeViewLayoutStep.Box` reads it. `TextMeasurementTests` compares the measured widths with the oracle's label
boxes, and `FontTableTextMeasurerTests` fails when the generator's output differs from the committed tables. A host
that draws in its own font builds a `FontFileTextMeasurer` from the bytes of its font files. It and the generator read
fonts with `OpenTypeFont` in `src/SplashTheMusical/Text`, whose `FontData` throws `InvalidDataException` on a read past
a table's end. `TextMeasurementTests` holds it, built from the Liberation Sans files, to the default measurer's metrics,
and `FontFileTextMeasurerTests` measures Libre Franklin, from `tests/SplashTheMusical.Tests/Fixtures/fonts`, and reads
truncated and corrupted fonts.

`upstream-generate` takes a checkout of mermaid-js/mermaid at the tag of the mermaid `tools/oracle` pins. `ConfigSource`
finds the schema in packages/mermaid/src/schemas for mermaid 12 and in packages/core/schema for a mermaid-js/mermaid-v13
checkout of mermaid 13. The files in
`src/SplashTheMusical/Config/Generated` are only written by it. It also writes `ConfigKeys.g.cs` from the `name` lines of
`corpus/config.txt`, so run `mise run corpus-oracle` first after a mermaid upgrade. `DefaultConfigTests` compares the
default `MermaidConfig` with the oracle's `corpus/config.txt`. `AppliedConfigTests` compares the config
`MermaidConfig.Resolve` applies to each corpus case with the oracle's `config` facts. `ThemeTests` compares each
theme of `src/SplashTheMusical/Themes` with `corpus/themes.txt`, and the theme variables of each case that sets
`themeVariables` with the oracle's `theme-variable` facts. `StylesheetTests` compares the stylesheet
`MermaidStylesheet` builds and `SvgWriter` writes with `corpus/styles.txt`, for a quadrant chart and a flowchart in each
theme and for flowcharts with `classDef`, `style`, `class` and `linkStyle`. A module gives its type's rules through
`IDiagramStyles`, from the config alone, and a layout gives the diagram's classes and element rules through
`DiagramLayout`. A selector names the SVG's id with `CssSelector.SvgId`. mermaid.js writes `style`, `classDef` and `linkStyle` declarations as `style`
attributes, which the writer refuses, so `FlowchartStyles.ElementRules` writes them as rules keyed by an `stm-style-N`
class on the element. `FlowchartStyleTests` compares the style text of each flowchart node, cluster and edge with the
`element` lines of `corpus/styles.txt`.

Icons come from an `IIconProvider`, by default `IconRegistry.Default`, which holds mermaid's built-in
`mermaid-architecture` pack. A host registers other packs with `IconRegistry.With` and `IconPack.FromIconifyJson`, which
reads Iconify JSON with `Utf8JsonReader`. A `MermaidIcon` sanitizes its body when it is made: `IconContent` turns safe
`style` declarations into attributes and keeps only what `SvgWriter` writes. `FlowchartPictures` draws an icon node's icon
as a nested `svg`, or mermaid's unknown icon with a warning, and an image node's `img` through `SvgWriter.WriteImage`: a
`data:` PNG or SVG always, an `http` or `https` URL only with `AllowRemoteImages`, and otherwise a warning in
`RenderOptions.Diagnostics`. STM never fetches an image. `IconTests` and `ImageNodeTests` cover them.

Stylesheets are built only from the typed rules of `src/SplashTheMusical/Rendering`. `CssDeclaration` refuses a
property outside its allowlist and a value outside its grammar, so a value from the source or the config cannot hold
`;`, a brace or `url(`.

Renderers write SVG only through `SvgWriter`. It throws on an element or attribute outside `SvgValues.WriterElements`
and `SvgValues.WriterAttributes`, which are subsets of `SvgSanitizer`'s lists, and on a paint or marker value outside
the sanitizer's grammar. A test that writes a document goes through `tests/SplashTheMusical.Tests/Rendering/SvgDocuments.cs`,
which fails unless `SvgSanitizer.SanitizeRendererOutput` returns the output unchanged. The writer's lists are built from
`SvgValues.Elements` and `SvgValues.Attributes`, so a renderer that needs a new element or attribute adds it there.
The writer reads each name as an `SvgName`, made once per name of those lists, which carries its UTF-8 and the lists
that hold it. A renderer writes a value of numbers as an interpolated string, such as `$"translate({x}, {y})"`, which
`SvgValueHandler` formats into the writer's buffer, or as an `ISvgValue` such as `SvgTranslate` or `SvgPoints`, and not
as a string of `JsNumber.ToString`.

`MermaidOptions.Output` and `RenderOptions.Output` choose the `SvgOutput`. `SvgOutput.Stylesheet`, the default, is
mermaid.js's stylesheet. In `SvgOutput.Attributes`, which [docs/looks-and-svg-writers.md](docs/looks-and-svg-writers.md)
designs for flutter_svg, `SvgWriter` writes no `style` element. It holds each start tag until its first child, text or
end, and `AttributeStyles` matches the element against the `CssRule`s with `CompiledSelector` and writes what the
cascade gives as presentation attributes. That mode takes only the names of `SvgValues.AttributeOutputElements` and
`AttributeOutputAttributes`, and of `AttributeOutputFoldedElements` and `AttributeOutputFoldedAttributes`, which it
reads and does not write, and it writes only those of the first two. It writes no `filter` and no animation, which a
renderer asks through `SvgWriter.WritesAnimation`, and writes a nested `svg` as a clipped `g`. It writes no `marker`:
it keeps each one as a `RecordedMarker`, and after a `path`, `line` or `polyline` with `marker-start` or `marker-end`
writes a `g` of the marker's shapes at the end `MarkerEnds` reads, clipped to the marker's viewport. It refuses
`marker-mid`. It writes no `dominant-baseline`, `alignment-baseline` or `dy` on text: `TextPlacement` moves each
`text` and `tspan` to the `y` of its alphabetic baseline with the metrics of the render's `ITextMeasurer`, including
`TextMetrics.XHeight`, and writes `SvgOutput.FontFamily` on every `text` and `font-family` nowhere else. A `tspan`
inside a `tspan`, which flutter_svg moves by its transforms twice, is written as its text, and one that carries a
style of its own throws. The mode's state, `SvgWriter.AttributeOutput`, lives in the render's `RenderScratch`, so a
render reuses the last one's. A `CssDocument` holds every attribute value as a range of one character buffer, which
`CssElement`, the compiled rules' span lookups and `ResolvedAttributes` read without a string per value, and it keeps
ended `CssElement`s and `ComputedStyle`s for the next elements. A render in this mode allocates no more than the same
render in the stylesheet output, as the `render` and `render-attributes` rows of `docs/benchmarks/stm.md` show, and
[docs/render-performance.md](docs/render-performance.md) records how. `AttributeOutputTests` compares the cascade with Chromium's computed styles in
`tests/SplashTheMusical.Tests/Fixtures/Cascade`, `MarkerTests` compares the ends with Chromium's in
`Fixtures/Markers`, which `mise run marker-fixture` rewrites, `TextBaselineTests` compares the baselines with
Chromium's in `Fixtures/Text`, which `mise run text-fixture` rewrites, and `mise run same-picture` compares the two
outputs' rasters of every accepted case. `tools/flutter-svg-probe/cases/<type>.txt` names 20 accepted cases of each
type STM draws, and `mise run flutter-probe-corpus` draws their attribute output through flutter_svg.

`MermaidOptions.Look` and `RenderOptions.Look` name an `IDiagramLook` of `src/SplashTheMusical/Looks`, one of the
looks `Mermaid` takes as a constructor argument and `Services` registers from the container, or `MermaidJsLook`, which
every `Mermaid` knows and draws in when none is named. `MermaidOptions.DiagramLook` and `RenderOptions.DiagramLook`
give a look object instead, and setting both on one options record throws. `Mermaid` resolves a given look it does
not know once and keeps it in its `ResolvedLookCache`, bounded as `MermaidStyleCache` is, which compares an `StmLook`
by its `LookDesign`, a `ColorSchemeLook` by value and any other look by reference. `PassedLookTests` holds it. A look gives config defaults, which `ConfigMerge.UnderSite`
puts under the site config, themes over the `IThemeProvider`'s, classes that join the diagram's where it has no
`classDef` of the name, and the `LookOptions` of `DiagramRenderContext.Look`. A module never reads the look's name. A
core look gives its own stylesheet through the internal `ILookRules`, because `CssRule` is internal. `LookTests` covers
them with `tests/SplashTheMusical.Tests/Looks/TestLook.cs`, and `LookSvgsTests` in the conformance project, which
compiles that file and `LookCases.cs` too, writes flowcharts and the diagrams of `LookCases` in it for
`mise run same-picture-looks`. A type adds its look case in `LookCases.<Type>.cs` and its fixed theme colours in
`TestLook.<Type>.cs`, through the partial hooks of the shared files section of
[docs/adding-a-diagram-type.md](docs/adding-a-diagram-type.md#shared-files), and the conformance project compiles them
by a wildcard. `LookOptions.OpaqueEdgeLabels` gives the six graph types' renders an opaque box behind
every edge label through `EdgeLabelBackground.InLook`, and C4's relation texts one through `C4Renderer`, and `LookOptions.SeparateEdgeLabels` moves a label off the
labels and nodes it overlaps with `FlowchartLabelSeparation.Apply`, after the layout and before the canvas is measured.
Both are off in `MermaidJsLook` and on in `TestLook`, and `LookOptionsTests` holds them. `LookOptions.CornerRadius`
rounds the square outlines of nodes, groups, sequence participants and notes and packet blocks through
`FlowchartStyle.CornerRadius`, `SequenceLayout.CornerRadius` and `PacketLayout.CornerRadius`, and `LookOptions.LayeredSpacing` multiplies the spacings of the layered engine's
input in `FlowchartElk.EngineInput`. `LookOptions.CompactOutput`
makes `SvgWriter` write the document to `CompactOutput.Held` and copy it to the output at the root's end without the
definitions no `url(#id)` names and the empty groups, with coordinates to 2 decimals, scale factors to 6 and each class
name once, and in the attribute output one clip per marker. It is off in `MermaidJsLook`, and the renderers write
their markers through the writer when it is on, so a compact render reads no cached marker bytes. `CompactLook` in
`tests/SplashTheMusical.Tests/Looks`, which the conformance project compiles too, is the mermaid.js look with it on.
`CompactOutputTests` holds it, `mise run same-picture-compact` and CI's `l4` job hold each corpus case's compact
outputs to the outputs without it at 0.99 with no exceptions, and
`dotnet run --project tests/SplashTheMusical.Benchmarks -c Release -- svg-sizes` prints the sizes.
`LookOptions.Shadow` and `LookOptions.Sheen`, both `null` in `MermaidJsLook`, draw a `LookShadow` under each node of
the six graph types, a glow under a node of class `active`, and a `LookSheen` gradient over each fill, through
`FlowchartEffects` and `FlowchartStyle`, and under and over a sequence diagram's participant boxes and notes through
`SequenceLayout.Shadow` and `Sheen`. Both are copies of the outline with no `filter`, so both outputs draw them. The
shadow of a node is written just before the node's `g`, inside its layer mark and its group of `stm-anim-N` classes,
so an animation shows and moves it with the node. Where `FlowchartEffects.ShadowOverlapsANode` holds for a root,
because a shadow could reach what an earlier node draws, `FlowchartEffects.WriteShadows` writes every shadow of the
root in one `g.stm-shadows` before its nodes, each still in its node's layer and in a group of its node's classes.
`AnimatedSvgTests`, `AnimationStylesheetTests` and `LookEffectsTests` hold both orders. A
look with a sheen sets `ConfigSite.LookSheen`, and `MermaidStyles` adds `MermaidStylesheet.LookSheen` after the look's
rules, for any look. `LookEffectsTests` holds them.

`StmLook` is a look made from a public `LookDesign`, a `LookPalette`, a `LookShape`, a `Dark` flag and the effects,
by `LookDesign.ToLook`, and its statics are STM's own looks: `calm`, `paper` and `soft`, each with a `-dark` look, and
`lift`, `studio`, `midnight` and `neon`, which have effects. `Mermaid.CoreLooks` lists them
after `MermaidJsLook`, so every `Mermaid` knows them. `StmLooks` holds their palettes and shapes. Each sets a theme of
its name, `look: classic` and spacing in its config defaults, colours the classes `idle`, `active`, `done` and
`blocked`, turns on the five options and its design's effects, and adds rules through `ILookRules.TypeRules`, which `MermaidStyles` puts after
the type's own rules and `ConfigSite.LookRules` keys. `StmLookTests` holds their contrast, their classes and their
lack of filters and of gradients but the sheen's, and `StmLookSnapshotTests` holds their attribute output over `LookSpread` to
`tests/SplashTheMusical.Tests/Fixtures/Looks`, which `STM_WRITE_LOOKS=1` rewrites. `LookSvgsTests` adds `LookSpread`
in each look to `mise run same-picture-looks`, and writes each also with `CompactOutput` off, to `plain-svg` and
`plain-attribute-svg`, which the task and CI's `l4` job hold the compact outputs to. `stm render --look <name>` names
a look.

`ColorSchemeLook` derives every colour from a public `ColorScheme`: a background, a foreground and an optional accent,
line and muted colour, each checked by `SchemeColor.Parse` as a site config's theme variable is, and opaque.
`SchemePalette` mixes the fills and moves the label colour and node outlines to a contrast of 4.5 to 1 on them,
`ColorSchemeTheme` hands the variables `base` derives from to mermaid's `base` theme, and `StatusClasses` gives the
classes `idle`, `active`, `done` and `blocked` of a scheme. `StmLook` colours its own from `StmLooks`.
`ColorSchemeLook.BuiltIn` holds Mermaider's 15 palettes as `scheme-zinc-light` to `scheme-one-dark`, which every
`Mermaid` resolves on first use after its own looks. `ColorSchemeLookTests` holds the contrast of each text and fill
variable, the four classes apart, the colour checks, and two schemes and the mermaid.js look from one `Mermaid` in both
outputs. `LookSvgsTests` also writes `SchemeCases`, a flowchart, sequence, state, ER, class and block diagram, in four
built-in schemes and one of two colours. [docs/looks-and-svg-writers.md](docs/looks-and-svg-writers.md#colour-schemes)
says what is left out.

CI holds the attribute output to the stylesheet output. Its `stm-svg` job writes both outputs of every corpus case and
of the test look's diagrams, and its `l4` job runs `tools/oracle/same-picture.mjs` on them on macOS, which fails on an
accepted case that scores under 0.99. A case that cannot reach it
is a line of `tools/oracle/same-picture-exceptions.txt` with its cause and its issue, and the run fails on a line
without them and on a listed case that scores 0.99 or more, so a fix removes its line. The `l4` job runs the script
again on the test look's diagrams, with no exceptions. The weekly
`.github/workflows/flutter-probe.yml`, which also runs on `workflow_dispatch`, installs the Flutter SDK and draws the
attribute output of the cases of `tools/flutter-svg-probe/cases` through flutter_svg with
`tools/flutter-svg-probe/corpus.sh`, and fails on `unhandled element`, a warning or a file it cannot draw.
`tools/flutter-svg-probe/pubspec.yaml` pins flutter_svg and the `vector_graphics` packages to AgentDriver's versions,
and dependabot proposes their bumps. The README's "SVG for viewers without CSS" and `site/guide/attribute-output.md`
tell a host how to choose the attribute output and which font to bundle.

The core reads XML only with `SvgMarkup` in `src/SplashTheMusical/Rendering`, which `SvgSanitizer` and `IconContent`
share. `System.Xml` doubled the native AOT `stm` and `Uri` added to it, so the core uses neither. `SvgMarkup`
accepts a subset of what `XmlReader` accepts, so the sanitizer's fuzz tests can still read its output with `XDocument`.

`tests/SplashTheMusical.Tests/Allocations.cs` asserts the exact bytes one call allocates.
`dotnet run --project tests/SplashTheMusical.Benchmarks -c Release -- render-split [case]` prints the bytes of each
benchmark case's parse, its layout with a pooled scratch, its drawing in each output into a buffer with room, and its
render to a string and to a buffer, and `render-types <case> <stage>` the types the runtime's allocation ticks name
during one stage. `layout-types <case> <stage>` does the same for a `LayoutCases` case laid out with a reused
`DagreScratch`, by the dagre port (`dagre`), the layered engine (`layered`) or one stage of `LayeredStages`, and
`layout-time <case> <stage> <seconds>` runs that layout for the seconds given, for `dotnet-trace` to sample.

`StmBenchmarks.Stages` measures parse, layout, render and write on the benchmark cases of the types in
`StmBenchmarks.Measured`, and `mise run bench` writes them. `render-attributes` is `render` in the attribute output,
and `write-svg` and `write-svg-attributes` measure only the SVG writing of a laid-out diagram in each output.
`docs/benchmarks/stm.md` holds the committed run. `mise run bench-select` picks the cases with `BenchmarkSet.Select`. Where a type has one, it picks cases Mermaider draws:
`MermaiderDrawing` requires that Mermaider renders the case and, for a measured type, that the `text` elements of its SVG
hold every word of the labels STM's document model has for the diagram. Mermaider has no row of a case it does not draw,
so STM's rows of that case are held only to `docs/benchmarks/stm.md`. A case Mermaider draws can still be one it does
not draw alike: `MermaiderDrawing.Unlike` gives the first of `MermaiderDrawing.UnlikeReasons` that holds for the config
STM resolves for the case, now only `HandDrawn`, a resolved `look` of `handDrawn`, which STM draws through the rough.js
port and Mermaider as plain shapes. `bench-select` keeps such a case, and `mise run bench-mermaider` writes its `parse`
row, because parsing is alike, and no `render` row, as `MermaiderVerdict.HasRow` says, and lists it under "Cases
Mermaider draws unlike STM". `MermaiderDrawingTests` fails when a case with a row in
`docs/benchmarks/mermaider-baseline.md` does not pass the rule for that row's stage.
`Budget` holds the `parse` and `render` rows, `Budget.Stages`, of each measured type to Mermaider's row in
`docs/benchmarks/mermaider-baseline.md`: no slower, and not one byte more. A row that is still over is a line of
`docs/benchmarks/over-budget.txt` with its limit, a paired ratio or exact bytes, and its issue. It fails when it is
worse than its limit, by more than `Budget.Noise` for time or by one byte, and it fails once it is under the budget, by
more than the noise for time, so a fix removes its line. A `render-attributes` row is held to STM's `render` of the
same case and job: not one byte more, and at most `Budget.AttributeTimeFactor` of its time. A type Mermaider has no
row for, such as ZenUML, is held only to `docs/benchmarks/stm.md` by `mise run bench-compare`.
The `render` of a benchmark case of any type that `MermaiderDrawing.Unlike` covers is held to a budget of STM's own,
`docs/benchmarks/own-budget.txt`, which `Budget.ReadOwn` reads: a `bytes` line, the bytes one call allocates, and a
`time` line, the median paired ratio of STM's render to `ClassicLook.Mermaid`'s render of the same source, a `Mermaid`
whose site config sets `look: classic` and locks `look` with mermaid's default `secure` keys. A bytes line fails at one
byte over or under, so the budget moves down only by a change to its line, and a time line fails more than
`Budget.Noise` over or under its limit. A case of the rule without both lines for a job fails, and so does a line of a
case or job the rule does not cover. The file's header says how a pull request rewrites a line.
`BudgetTests` holds the committed files' bytes to these rules. It judges no time, because the files' times come from
separate processes, and their ratio swings past 1 on rows the paired measurement puts well under it. CI's `budget` job, on every pull request, runs `budget <baseline> --paired --jobs <job>`
for JIT and AOT on macOS runners: it measures every held row of the committed baseline with `PairedRuns` and needs no
BenchmarkDotNet run. CI's `benchmarks` job, which runs on the weekly schedule, on `workflow_dispatch` and on a pull request labelled `benchmarks`,
runs STM and Mermaider on one macOS runner, holds STM's rows to that run's Mermaider rows the same way,
and uploads the two files as its `benchmarks` artifact. Its `budget --paired`
judges every held row with `PairedRuns`, not with the two files, because a shared runner can run one
benchmark process 30% slower than another for its whole run. `PairedRuns` publishes
`tests/SplashTheMusical.Benchmarks.Paired` once framework-dependent for `JIT` and once with native AOT for `AOT`.
Its `PairedTiming` times STM and Mermaider on a case in 300 alternating rounds of 5 ms, in a process of its own for each
row as BenchmarkDotNet's, after a warmup that lasts until the JIT has compiled nothing for `PairedTiming.JitQuiet`, and the row fails
when the median of the rounds' ratios of STM's time to Mermaider's is over 1. It also counts the bytes one call of each
allocates, exactly, and a row that allocates a byte more than Mermaider's fails at once. Its `render-attributes` stage
times the attribute output against STM's own `render`, and its `render-classic` stage, `Budget.OwnStage`, times STM's
`render` against `ClassicLook.Mermaid`'s for a line of `own-budget.txt`, under JIT with `PairedRuns.WithoutDynamicPgo`,
because with dynamic PGO the bytes of one call differ between processes. `STM_BENCH_PARAMETERS` limits a run, the
budget's included, to the `case/stage` parameters it lists, and an own-budget row is its case's `render`. The committed
files come from that artifact, because a local machine runs other work while it measures.

`.github/workflows/main.yml` builds and tests every push to main on Linux with no concurrency group, and the README's
badge is its badge. GitHub's badge shows a cancelled run as failing, and CI's concurrency group cancels a run of main that
waits behind another when a newer push arrives.

Nothing compares the binaries' sizes with a committed value, because they grow with each feature. Each runner of CI's
`build` job writes the sizes of `SplashTheMusical.dll` and its AOT `stm` to the job summary with
`tools/benchmarks/sizes.sh`, which `mise run size` runs.

No committed file restates what the corpus and the code already show, so a branch that adds corpus cases rewrites no
report and two such branches do not conflict. The reports `mise run parity`, `stages`, `baseline` and `elk-survey`
write go to `.artifacts`, and no test compares them with a committed file. No test holds a count of corpus cases. `mise run parity` writes `.artifacts/parity/<type>.md`, the type's row and no total, with a README.
`tools/site/parity.mjs` adds the rows up for the site's parity page, and `.github/workflows/site.yml` runs the task
before it builds the site. `mise run raster` writes `corpus/l4/<type>.txt`, one file per type, which `RasterOutcomes`
reads. The count of `bug` entries of a type is counted from its ledger in `corpus/ledger/<type>.txt` where it is used. `.gitattributes` merges `THIRD-PARTY-NOTICES.md` with `union`,
because branches only append to it.

`src/SplashTheMusical.Layout/Dagre` ports dagre-d3-es 7.0.14, the dagre mermaid 12.3.0 uses. Its `Graph` iterates
nodes and edges in graphlib's order, which is JavaScript's object key order: names that are array indexes, such as
`"2"`, come first in numeric order. `DagreRecords` in `tests/SplashTheMusical.Conformance` reads the oracle's
`.dagre.txt` files. `DagreRankReplayTests` replays every recorded layout and compares the ranks with the recorded
positions, and `DagreOrderReplayTests` compares the order of the nodes in each rank with them.
`DagrePositionReplayTests` runs every recorded layout, with its clusters and self edges, through all the phases and
compares the size, the node boxes, including the clusters', the edge points and the edge label positions with the recorded output, within 0.01. The expected lines
of `DagreRankTests.cs`, `DagreOrderTests.cs` and `DagrePositionTests.cs` in `tests/SplashTheMusical.Tests/Layout` are
dagre-d3-es's own output.
`JsSort` reproduces V8's `Array.prototype.sort`, which dagre's `sort` relies on when a barycenter is NaN.
Where dagre redoes work the port only updates, as in `NetworkSimplex.ExchangeEdges`, `FeasibleTree.TightTree` and
`LayerGraph.NodesByRank`, the port gives the same values, and the replay tests hold it to that. `DagreGraphs` in
`tests/SplashTheMusical.Benchmarks.Layouts` makes seeded flowchart-shaped graphs of any size. `DagreLimitTests` lays out one of
5,000 nodes inside `ResourceLimits.Default.RenderDeadline`, `DagreBenchmarks` measures 2 to 5, 10, 100 and 1,000 nodes, with new buffers and with a reused `DagreScratch`, and
`dotnet run --project tests/SplashTheMusical.Benchmarks -c Release -- dagre-layout <nodes>` prints the time of each
phase group and a checksum of the positions, so two builds can be compared on graphs the corpus lacks.
`dagre-phases <dagre file>...` prints the bytes each phase group allocates on each recorded layout of the files, with
new buffers and with a reused `DagreScratch`.

A `DagreScratch` holds the graphs, the order phase's objects and the position phase's arrays a layout uses, and the
next layout with it uses them again. A layout's graphs stay valid until the next layout starts with the same scratch.
`Graph.Reset` empties a graph and keeps its buffers, and a list of handles `Graph` returns is shared until the graph
changes, so a caller never writes to one. `NodeEdges`, `Neighbors` and the `Walk` methods of `Graph` read the keys in
place for a loop that does not change the graph, and throw when it changes. `KeyOrder` keeps its array index keys
sorted and merges in only the keys added since its last sort. A graph made from another, such as `Util.Simplify`'s,
the spanning tree and the order phase's `LayerGraph` and `ConstraintGraph`, adds its nodes with `Graph.AddNode` and
the other's `ArrayIndex` and maps handles with a `HandleMap`, and a graph puts names in its lookup only when a caller
asks by name. `SpanningTree` keeps the network simplex's low, lim, parent and cut values in arrays by handle.
`DagreScratchReplayTests` lays out every recording with new buffers and
twice through one shared scratch, and requires the same values to the bit. `FlowchartDagre` builds the layout graph with
`DagreLayout.StartLayoutGraph`, `AddNode` and `AddEdge` and reads the result by handle. It records each call's
`DagreInput` only when `DiagramRenderContext.RecordDagreInputs` asks, which the tests that read `DagreInputs` set.

`MermaidBufferPool` is the one place buffers are kept between calls. A render rents a `RenderScratch`, which holds
the output buffer of the overloads that return a string, `SvgWriter`'s stacks, the builder of edge paths and a
`DagreScratch`, and returns it when it ends. A render that throws does not return it. A returned scratch that keeps
more than `MaxRetainedBytes` is cut back, and the pool keeps at most `MaxRetained`. `Mermaid` takes the pool as a
constructor argument, `Services` registers a default a host can replace, and `MermaidBufferPool.None` keeps nothing.
`MermaidBufferPoolTests` holds these rules and renders from many threads at once.
[docs/render-performance.md](docs/render-performance.md) records the decisions.

`ElkLayoutComparer` in `tests/SplashTheMusical.Conformance` scores a `CandidateLayout` of a recorded ELK input graph
against ELK's result in the `.elk.txt` file: same layers and same order in each layer, read from the coordinates along
the layout direction, boxes overlapping by 80% with the canvas within 5%, and the same bends per edge. A layout that
has layers but no coordinates gives them in `CandidateLayout.Layers`. `mise run baseline` scores the dagre port,
Mermaider's `Sugiyama`, with the options Mermaider passes it, and the layered engine on every recording with
`ElkBaseline`, and writes `.artifacts/layered-layout/elk-baseline.md` and `engine-failures.md`, the first difference of
each case the engine fails. `SugiyamaOnElkInput.Commit` names the mermaider commit of the pinned package.

`src/SplashTheMusical.Layout.Sugiyama` is the layout `sugiyama`, a package of its own that references the core and the
`Sugiyama` package. `SugiyamaLayoutEngine` maps a `LayoutGraph` to `HierarchicalLayout.Compute` with `SugiyamaInput`
and writes the result back with `SugiyamaResult`, and `SugiyamaServices.AddSugiyamaLayout` registers it. Its README
says what the mapping drops. It claims no parity with mermaid.js, so it has no ledger entries and no L3 or L4 rows.
`SugiyamaCorpusTests` in `tests/SplashTheMusical.Conformance` lays out every flowchart, state, class, ER, requirement
and agentflow case STM draws with it under `ResourceLimits.Default`, and fails on an exception, two node boxes that overlap, or two
renders that differ. `SugiyamaLayoutEngineTests` in `tests/SplashTheMusical.Tests` holds the mapping and the registration.
`dotnet run --project tests/SplashTheMusical.Benchmarks -c Release -- sugiyama` writes `.artifacts/bench/sugiyama.md`,
`SugiyamaBenchmarks`' `render` rows of the benchmark set's flowcharts with `elk` and with `sugiyama`. No budget holds them.

`tools/oracle/elk-probe.mjs` runs the pinned elkjs on a graph file, a recording or a graph written in its input lines,
and prints ELK's layout in the `.elk.txt` format with the layer and position of each leaf node. A root without
`elk.algorithm` gets mermaid's flowchart options. `--keep-layers` and `--keep-order` set ELK's `INTERACTIVE` layering
and crossing minimization, which keep the layers and order the input's coordinates give, and `--place-from-result`
gives a recording ELK's own coordinates. The probe imports elkjs and reads its result. It opens no file of elkjs, and
prints only the message of an exception elkjs throws. `elk-probe.test.mjs` checks it, and `--check` on a recording fails
when its input or result differs from the recorded one. `ElkDifferentialTests.RunsWhenAsked`, which `mise run elk-diff`
runs, sends seeded random graphs from `ElkDifferential.Generate` to the probe through `ElkProbeProcess` and to an
`ElkDiffTarget`, and shrinks each graph they differ on with `Minimizer.DeltaDebug`. `--nested <share>` sets the share
of graphs that get containers, as `FlowchartElk` writes them, with cross-border edges and edges that end on a
container. A graph that stays flat is the one the seed gave before nested graphs were added. `--engine dagre`, the
default, scores the dagre port with `ElkLayoutComparer`. `--engine layered` scores each stage entry of
`ElkEngineEntries` through `ElkStageCase`, which holds ELK's earlier stages still, and `--engine S5` scores one stage.

[docs/layered-layout/design.md](docs/layered-layout/design.md) is the engine's design: its stages, each stage's
measure, floor and target, and the rollout steps. `ElkStageComparer` in `tests/SplashTheMusical.Conformance` holds one
measure per stage. A measure builds the stage's input from ELK's recorded result through `ElkStageCase`, so the stages
before it are held still, and scores the stage's output alone. An `ElkStageEntry` is one approach to a stage.
`ElkStageSpikes.Entries` holds the design's spikes, and each rollout step adds its engine stage as an entry.
`mise run stages` writes a file per type to `.artifacts/layered-layout/stages`, the entries' scores on that type's
recordings, and no totals. `ElkStageComparerTests` fails when the design's appendix does not list `ElkStageSpikes.Entries`. `mise run stage-totals` runs
`tools/layered-layout/stage-totals.mjs`, which adds the types up. The probe graphs the design learned rules
from are in `tests/SplashTheMusical.Conformance/Fixtures/elk-probes`.

The engine is `src/SplashTheMusical.Layout/Layered`. `LayeredEngine.Run` takes a `LayeredInput` and returns a
`LayeredLayout`, or throws `LayeredException`. Each stage is a static class that reads and writes a `LayeredGraph`.
`ConnectedComponents` is S0, `CycleBreaking` S1 and `Layering` S2, which ranks with the dagre port's `NetworkSimplex`.
`Ordering` is S3. It gives each long edge a dummy per layer it crosses in `LayeredGraph.Dummies`, and fills
`LayeredGraph.Layers` with barycenter sweeps and the bilayer crossing count of Barth, Jünger and Mutzel.
`Ports` is S4. It spreads the ends of the edges on each side of a node in the order of their other ends, or centres
them half the base value apart on a node with `LayeredNode.CenterPorts`, which usecase's
`elk.portAlignment.default` `CENTER` sets, and `Placement.Vertices` calls it. `Placement` is S5. It places the layers' vertices across the layout direction with
balanced Brandes–Köpf on the edges' ends, and along it with gaps that grow by the tracks of jogging edges and by head
and tail labels. It returns a `Placement.Geometry`, which `Routing`, S6, routes the edges through: straight where the
ends line up, else across on a track of the gap, with the tracks of `Routing.Tracks` after Sander (2003).
`SelfLoops`, S7, routes each self loop on the side before its node with 2 bends, nested in model order, and `Labels`,
S8, places the labels of the other edges: a centre label on its dummy, centred on its layer's span in
`Placement.Geometry.Spans`, and a head or tail label beside its end, stacked past the labels it would overlap.
`Hierarchy`, S9, lays out a nested graph as a `Hierarchy.Run` per node with children: a cluster is one node of its
parent's run, and an edge that crosses its border enters its run through a port in a layer of its own before the first
layer or after the last. `Runs`, `BreakCycles`, `Layer` and `Order` are S1 to S3 on each run, and `Sketch` places the
nodes, packing the components of a `SeparateChildren` container in rows, until S5 places nested graphs.
`SeparateRuns`, also S9, lays out a nested graph where no edge crosses a `SeparateChildren` container's border, as
`SeparateRuns.Fits` says: each container is a run of its own through S1 to S8, deepest first, and then one node of its
parent's run. An edge into an `IncludeChildren` container runs through the container's run to a `LayeredPort` node in
a layer of its own before the first layer or after the last, which S5 places as a dummy, and the port's place fixes
the edge's end in the parent's run through `LayeredGraphEdge.SourceOffset` and `TargetOffset`. An edge from a node to
a container that holds it, as `SeparateRuns.LeavesToHolder` finds it, is in no run: its node sits at the far side of
its layer, and it runs straight on to the container's border. A centre label whose text is white space takes a layer
though it has no size, as `LayeredLabel.Blank` says. A separate container's run has no
`LayeredGraph.ModelOrder`, so parallel edges there go in reverse edge order. `EdgeFreePlacement` lays out a graph
without edges. `LayeredEngine.Run` sends a graph without edges to `EdgeFreePlacement`, a nested graph that `Fits` to
`SeparateRuns`, and every other graph through `SeparateRuns.Flat`, S1 to S8, where `LayeredGraph.LeafOf` ends an edge to
a container on the container's first leaf. It refuses only the graphs `LayeredGraph.Build` refuses.
`LayeredLayeringTests` in `tests/SplashTheMusical.Tests/Layout` holds the cases of S1 and S2,
`LayeredOrderingTests` those of S3, `LayeredPlacementTests` those of S5, `LayeredRoutingTests` those of S4 and S6, `LayeredLabelTests` those of S7 and S8, `LayeredNestedTests` those of S9 and `LayeredSeparateTests` those of
`SeparateRuns`.
`ElkLayeredInput` in
`tests/SplashTheMusical.Conformance` builds the
input from a recording, and `ElkEngineEntries` lists the engine's entries of `mise run stages`. Its measure `E` is the
comparer's "All four" on the calls the entry lays out, and `ElkEngineEntries.Assembled` scores it on every call with
no stage held still. The S5 entry lays out a nested graph through `SeparateRuns` with each run's layers and order
held to ELK's. `ElkEngineEntriesTests` holds the shares the rollout steps
reached and counts no cases. It fails when an ER, requirement, agentflow or usecase case whose S5 boxes and canvas
differ from ELK's is missing from `Fixtures/elk-placement.txt`, and when a listed case no longer differs. It also holds
the baseline's "Same order" to `Fixtures/elk-order.txt`, which lists each case the engine orders differently from ELK
under its cause, and fails on an unlisted difference and on a listed case that gets ELK's order.
`LayeredEngineTests` in `tests/SplashTheMusical.Tests/Layout` holds the engine's own cases.

`LayeredEngine.Run` takes the caller's `DagreScratch`. `LayeredGraph.Build` takes its collections from
`DagreScratch.Layered`, and `Layering` its network simplex graph from the scratch, so a render's pooled scratch serves
both engines. `LayeredScratchTests` requires the same values to the bit with new buffers and with a shared scratch.
`tests/SplashTheMusical.Benchmarks.Layouts` holds the graphs both engines are measured on: `LayoutCases` gives each
`DagreGraphs` graph, its nodes without edges, and the recorded dagre and ELK inputs of the benchmark set's three
flowcharts, and `LayeredStages` runs each stage alone on the graph the stages before it left. A rollout step adds its
stage there. `mise run bench-layered` writes `docs/benchmarks/layered.md`, and gives the engine's whole layout a row
only on a case it lays out. `mise run layered-budget` holds the engine to the dagre port on every such case, by exact
bytes and by the median ratio of the paired program's `layout` mode, which times both in alternating rounds as
`PairedTiming` does. The paired program's `stages` mode prints the exact bytes of each stage of `LayeredStages` with a
reused scratch and their sum beside the dagre port's, under JIT or, published, under AOT, and its `dump` mode writes
every value the stages give each graph of `LayoutCases` and of the `.elk.txt` recordings, so two builds of the engine
can be diffed to the bit. A row of `docs/benchmarks/layered-over-budget.txt` is held to its limit instead, and fails once it
is within the budget. CI's `layered-budget` job counts the bytes on every pull request, and the `benchmarks` job also
holds the time. `LayeredBudgetTests` covers the rules, and the cost section of `docs/layered-layout/design.md` sets them.

`FlowchartElk` in `src/SplashTheMusical/Diagrams/Flowchart` ports mermaid's `buildElkGraphFromLayoutData`: it measures
a module's layout data as `createGraphWithElements` does, with group labels unwrapped, and builds the `ElkGraph`
mermaid.js gives ELK. The flowchart, state, class, ER, requirement, agentflow and usecase layouts give it through their
`ElkInput` methods. `ElkInputComparer` in `tests/SplashTheMusical.Conformance` compares that graph with the input lines of every
recording but the hand-drawn ones. `ElkInputTests` fails when a case differs that `Fixtures/elk-inputs.txt` does not
list under its issue, when a listed case no longer differs, and when a type falls below its share. The input match is
the first row of each file `mise run stages` writes.

`FlowchartElk.Draw`, in `FlowchartElkOutput.cs`, ports the output side of mermaid's `render.ts`: it places a
`LayeredLayout` as `applyElkLayoutResult` does, paints it with `FlowchartDagre`'s `InsertCluster`, `NodeDrawing` and
`SkipIntersectEdge`, and draws crossings with `LineJumps` in `src/SplashTheMusical.Layout/Paths`, the port of
`lineJump.ts`. `FlowchartModule.LayoutFromElk` draws a flowchart from the layout a function gives its `ElkGraph`.

`GraphLayoutChoice.For` in `src/SplashTheMusical/Diagrams` picks the engine from the resolved `layout`, as mermaid's
`getRegisteredLayoutAlgorithm` does: `elk`, the default, goes to the layered engine, and `dagre` to the dagre port. Any
other name, and `elk` with a `config.elk` value outside the engine's scope, goes to the dagre port with a warning in
`RenderOptions.Diagnostics`. `GraphDrawing` in the same folder is the layout step of the graph diagrams:
`GraphDrawing.Choose` asks `GraphLayoutChoice` and reports its warning, and `GraphDrawing.Engine` lays out with the
engine through `FlowchartElk.LayOut`, which builds the engine's `LayeredInput` from the `ElkGraph` with
`FlowchartElk.EngineInput`. `FlowchartModule.Layout` chooses, with `elk` for `flowchart-elk`, and draws through
`LayoutFromElk` or `LayoutWithDagre`. The `Run` of `StateLayoutStep`, `ClassLayoutStep`, `ErLayoutStep`,
`RequirementLayoutStep`, `AgentflowLayoutStep` and `UsecaseLayoutStep` draws through `GraphDrawing.Draw`, which takes an ELK result in the engine's place when the tests
give one. A test that reads `DagreInputs` calls `LayoutWithDagre` or sets `layout: dagre`, as
`StmFactsProvider.OracleDagreSite` and `tests/SplashTheMusical.Tests/Diagrams/DagreSite.cs` do. `LayeredEngine.Run`
takes the render's `LayoutCheck`, which its stages tick through `LayeredScratch.Check`, so the token and the deadline
stop it. `GraphLayoutChoiceTests` covers the choice. `FlowchartRenderer` draws an edge's terminal labels, such as a class
relation's cardinalities, as `g.edgeTerminals`, at the centre the ELK output gives or by `calcTerminalLabelPosition`'s
port, `FlowchartDagre.TerminalLabelPosition`.
`ElkDrawingTests` in `tests/SplashTheMusical.Conformance` draws every flowchart, state, class, ER, requirement, agentflow
and usecase recording through `ElkDrawing`, from ELK's recorded result and from the engine's layout as the type's module draws it,
compares L0 to L3 with the oracle's, and fails below the share each type reached. With `STM_ELK_SVG_DIR` it writes the
SVGs to its `recorded` and `engine` subfolders, which `node tools/oracle/raster.mjs` scores at L4 with
`STM_RASTER_CASES` set to the recordings, and with `STM_ELK_DRAWING_REPORT` each case's differences to that file with
the type and `.recorded` or `.engine` added.

A host's `ILayoutEngine` that answers to the resolved `layout` comes before the built-in engines:
`GraphLayoutChoice.HostEngine` finds it, `FlowchartModule.Layout` and `GraphDrawing.Draw` ask it first, so an engine
named `dagre` or `elk` replaces the built-in. `FlowchartElk.LayOutWith`, in `FlowchartElkHost.cs`, builds the public
`LayoutGraph` from the `ElkGraph` of `FlowchartElk.Input`, calls the engine under `MaxNodesAfterLayout`, the token and
the deadline, refuses a value that is not finite, and draws the result with `FlowchartElk.DrawPlaced`, which places
what the engine gave without the ELK renderer's changes. The built-in engines never go through `LayoutGraph`.
`HostLayoutEngineTests` covers it with `GridLayoutEngine`, an engine of the tests that places nodes on a grid.
`FlowchartElkOutputTests` and `LineJumpsTests` in `tests/SplashTheMusical.Tests` hold the ported functions.

`src/SplashTheMusical.Layout/Swimlane` ports mermaid 12.3.0's swimlane layout. `SwimlaneLayout.Place` takes the
`SwimlaneGraph` `runSwimlaneLayoutCore` reads, with the default lane and the edge label nodes added and every node
measured, and gives every node, group and lane its box: the Sugiyama phases of `SwimlaneLayering`,
`SwimlaneMultitree`, `SwimlaneOrdering` and `SwimlaneCoordinates`, the write-back, and the LR, RL or BT transform of
`SwimlaneDirections`. mermaid's orders call `localeCompare`, which `JsCollation` reproduces for ASCII.
`SwimlaneLayout.Run` also routes the edges top to bottom with `SwimlaneRouter`, before the transform, and after it moves
each route's ends onto its nodes' faces and anchors the edge labels on the routes. `SwimlaneRouter` keeps only the router's choice of faces, its sibling side split
and its port spreading. The rest of the orthogonal router and the edge cleanup passes of `postProcessSwimlaneLayout`
are not ported, and the cases they change are L3 entries of `corpus/ledger/swimlanes.txt`. `SwimlaneTitleBands.Apply`,
its last passes, grows the lanes off the routed edges. The oracle records each swimlane layout in
`<name>.swimlane.txt`, and `SwimlaneReplayTests` in `tests/SplashTheMusical.Conformance` holds every box after the
transform, and every node and lane box at the end given mermaid's routes, to it within 0.01. `SwimlaneLayoutTests` in
`tests/SplashTheMusical.Tests/Layout/Swimlane` holds the collation and small layouts. `FlowchartModule.Layout` draws the
`layout` `swimlane` through `SwimlaneDrawing` in `src/SplashTheMusical/Diagrams/Swimlane`, which adds the default lane
and the edge label nodes to the flowchart's layout data, runs `SwimlaneLayout.Run`, and draws each lane with its title
band as `clusters/swimlane.js` does. `SwimlaneDrawingTests` in `tests/SplashTheMusical.Tests/Diagrams/Swimlane` covers it.

`src/SplashTheMusical.Layout/Paths` turns edge points into SVG paths. `CurveWriter` ports d3-shape 3.2.1's curves for
the 13 `curve` values of mermaid 12.3.0's schema, listed in `CurveNames`, and writes through `PathWriter`, which rounds
as d3-path does. `EdgePath` adds `insertEdge`'s corner fix and marker offsets. `src/SplashTheMusical.Layout/Markers`
holds mermaid's edge markers and marker ids. The rounded curve prints numbers in full, so `JsMath` reproduces V8's
`Math` on macOS arm64, fdlibm with fused multiply-adds. `CurveTests` and `EdgeMarkerTests` compare them with
`corpus/curves.txt` and `corpus/markers.txt`. `PathSampler` gives a written path's length and its points by length,
as a browser's `getTotalLength` and `getPointAtLength` do, and `PathSamplerTests` holds it.

A flowchart draws mermaid.js's three edge animations, as [docs/animation.md](docs/animation.md#what-mermaidjs-has-today)
says: an edge's `edge-animation-*` class, a `classDef` or `style` `animation`, which `CssDeclaration` takes only as a
name of `MermaidStylesheet.KeyframeNames` with a duration, a timing keyword and an iteration count, and a `step` edge's
dot, highlight and badge. `FlowchartStepBadges` places the badges as `chooseBadgePosition` does, and the stylesheet's
`CssReducedMotionRule` hides the dots for a viewer who asks for less motion. `SvgValues` takes `animateMotion` and
`animateTransform`, and `attributeName` only as `transform`. The oracle records the animations as the facts of
[the oracle README](tools/oracle/README.md#edge-animation-facts), `FlowchartAnimationFacts` reads the same facts from
STM's SVG, and `EdgeAnimationTests` and `FlowchartAnimationTests` hold them. `Mermaid.Render` plays them in the
layers of `RenderedSvg.Animation`: `FlowchartEdgeAnimations.MayAnimate` reads the source without a layout, so a
flowchart without them is drawn once, `FlowchartEdgeAnimations.Of` reads the edges the layout drew, and `EdgeAnimations.With` adds a `flow` per edge
whose dashes move and a `travel` per step edge to the document's animation, where the block's tracks win. The parsed
document and the stylesheet output are unchanged, and `EdgeAnimationModelTests` holds them.

`MermaidDocument.Animation` is the front matter's `animation:` block as `AnimationReader` in
`src/SplashTheMusical/Animations` reads it, which [docs/animation.md](docs/animation.md) designs. `AnimationReader.Basic.cs`
expands a preset or steps into the tracks and marks of the advanced syntax, along the natural order a module gives
through `IAnimationOrder`, and the reader reads them as it reads the block's own. `Mermaid.ExpandAnimation` writes the
expansion into the source, and `stm animate --expand`, `--resolve` and `--check` print it, the resolved model and the
problems. `AnimationModelTests`, `AnimationProblemTests` and `AnimationBasicTests` hold the model, the last of them
against the steps and tracks of `tests/SplashTheMusical.Tests/Fixtures/Animation`, and `StmAnimateTests` the command.

`Mermaid.Render` is the one call a host makes for every diagram. Its `RenderedSvg`, a struct, holds the SVG
`RenderSvg` gives and, when the diagram animates, its layered attribute output, an `AnimatedSvg`, so a still diagram
allocates no more than `RenderSvg`, as `AnimatedSvgTests` holds. A second render writes the layers unless the SVG is
already the attribute output without compact output and the animation has no state or message actions, which the
layers draw and the still attribute output does not. A renderer marks the
elements of each element an animation can name with `SvgWriter.BeginLayer`, `BeginMessageLayer` and `EndLayer`, which
do nothing unless the render's `SvgWriter.AttributeOutput` holds a `LayerRecording`. `FlowchartRenderer` marks nodes,
subgraphs, edge paths and edge labels, and `SequenceRenderer` participants and messages. The recording keeps where each
mark's elements are in the document, and the shape, paint and transform of each layer a painter redraws.
`LayeredDocument` in `src/SplashTheMusical/Animations` scans the still's elements and cuts it in its own order into the
base and the layers: a run of one marked element's elements, or a `static:<n>` run of untouched ones, so the base and
the layers stacked in manifest order draw the still. It writes the manifest of `docs/animation/manifest.schema.json` with `Utf8JsonWriter`, and writes `FrameAt` as the still
with each layer's values at a time. `AnimatedSvgTests` holds them to the fixtures' manifests and to the schema's rules
with `ManifestRules`, which checks the schema's rules by hand, and `StmRenderAnimatedTests` holds
`stm render --animated` and `--bundle`. A change of the fixtures or the schema is a change of the contract AgentDriver
builds against, and its pull request says why.

A block's `endings` are outcomes after its shared `steps`. `AnimationReader.ReadEndings` reads each as a whole animation
with a reader of its own, reports a problem the endings share once, and holds them to the limits together, and
`DiagramAnimation.Endings` holds them, the block's own steps and tracks being the first's. `AnimationEndings.Played`
picks the ending `AnimationOptions.Ending` names, which `Mermaid`'s render plays in place of the document's animation,
and `Render` renders each other ending into `AnimatedSvg.Endings` and the manifest's `endings`.
`AnimationEndingTests` holds them.

The stylesheet output draws the animation of a module that implements `IAnimatedRenderer`, the flowchart and the
sequence diagram. `AnimationStylesheet` in `src/SplashTheMusical/Animations` builds it after the layout, only when
`SvgWriter.WritesAnimation` and `AnimationOptions.Enabled` hold, so the attribute output and a document without a block
are unchanged. It gives each element a track names a class `stm-anim-N`, which the renderer puts on a `g` around each
part it draws, one scoped `@keyframes` rule per element and property, named `<svg id>-stm-anim-<k>`, a dot and a
highlight per travel, which `AnimationStylesheet.WriteTravels` writes after the path with `aria-hidden`, a
reduced-motion rule, a `CssPrintRule` that pauses at the last step's end, and the JSON of the root's `metadata`
element. `AnimationStylesheet.Description` adds a line per step label to the root's `desc` after the `accDescr`. `CssDeclaration.Animated` makes the `animation-*`, `offset-path`,
`offset-distance`, `transform-box`, `transform-origin`, `translate` and `scale` declarations, which neither a theme nor
the source can give. Each key's percentage is the millionth under its time, so a seek to a step's end lands past it. `AnimationStylesheetTests` holds the rules and the metadata against the fixtures.

`AnimationSvgsTests` in `tests/SplashTheMusical.Conformance` writes the stylesheet output of the fixtures and of more
flowcharts and sequence diagrams to the folder `STM_ANIMATION_SVG_DIR` names, with `FrameAt` at sampled times and
`FrameAtStep` at each step. `tools/oracle/same-picture-animation.mjs` draws each in Chromium, pauses every animation of
`svg.getAnimations({ subtree: true })`, seeks STM's to each time and to each step's end of the `metadata` element, with
and without `prefers-reduced-motion: reduce`, and draws it unsought in the media type `print` against the last step's
still. It fails when a frame scores under 0.99 against the still, when the
windows the animation changes score under 0.97, or when the travel dots differ. `mise run same-picture-animation` runs
both, and CI's `l4` job runs the script with no exceptions file.

`src/SplashTheMusical.Layout/Venn` ports @upsetjs/venn.js 2.0.0's layout and the fmin 0.0.4 optimizers it bundles.
`VennLayout.Chart` computes what mermaid's `VennDiagram` chart draws and `VennLayout.Layout` what its `layout()` gives
the text nodes: the circles of each set and the text centre of each area. Nelder–Mead carries a difference in the last
bit into the result, so the port keeps venn.js's order of operations, its sorts through `JsSort`, JavaScript's key
order through `JsObject`, and V8's `Math` through `JsMath`. venn.js starts its layout of four sets and more from
`Math.random`, which mermaid.js leaves unseeded, so the caller passes the random source, such as `Mulberry32`.
`mise run venn` runs `tools/oracle/venn.mjs`, which writes venn.js's results on the renderer's inputs of every accepted
venn case, and of documents of four to six sets, to `corpus/venn-layouts.txt` with `Math.random` seeded.
`VennLayoutTests` in `tests/SplashTheMusical.Conformance` compares the port with it within 0.01.

`src/SplashTheMusical.Layout/Treemaps` ports d3-hierarchy 3.1.3's treemap for the treemap diagram. A caller builds
`TreemapNode`s with their own values, and `Treemap.Sum`, `Treemap.SortByValue` with mermaid's comparator through
`JsSort`, and `Treemap.Layout` with `treemapSquarify` and a `TreemapPadding` set each node's value and rectangle as
mermaid's renderer gets them. `Treemap.Descendants` and `Treemap.Leaves` give d3's orders. `mise run treemaps` writes
`corpus/treemaps.txt` with `tools/oracle/treemaps.mjs`, which reads each source through mermaid's parser and db and
runs d3-hierarchy's treemap as mermaid's renderer configures it, and `TreemapTests` in
`tests/SplashTheMusical.Conformance` holds every rectangle to it within 0.01.

`src/SplashTheMusical.Layout/Cose` ports cytoscape-cose-bilkent 4.1.0 with cose-base 1.0.3 and layout-base 1.0.2, the
layout mindmap gets by default. `CoseLayout.Run` takes `CoseInputNode`s, each with its `Parent`, `Padding` and `Id`,
edges as index pairs, `CoseOptions`, whose `Mermaid` is what mermaid passes, and a `CoseRandom`, and returns each
node's centre. `CoseGraph.cs` holds layout-base's graph model with its compound nodes, `CoseGeometry` its `IGeometry`
functions and `CoseTiling` cose-base's tiling of nodes without edges, whose groups go in JavaScript's key order of
their ids through `JsObject`. A `CoseRandom` holds layout-base's `RandomSeed.seed`, which a layout moves on and mermaid
never resets, and the stand-in for `Math.random`, which cose-base calls when it puts back a pruned tree node. The
arithmetic keeps the JavaScript's order, and `Math.log` goes through `JsMath`. `Math.sin`, `Math.cos` and the
cooling's `Math.pow` are Chromium 157's V8's, where the oracle's mermaid.js runs: `JsMath.ChromiumSin` and
`JsMath.ChromiumCos`, which give the correctly rounded result as Chromium's libm functions do, and .NET's `Math.Pow`,
the platform's `pow` Chromium calls. With `CoseOptions.NodeMath` they are Node 22's V8's: fdlibm's `JsMath.Sin` and
`JsMath.Cos`, and `JsMath.Pow`, which keeps V8's change to fdlibm's last step. The two round some sines and cosines
apart, and the spring embedder grows that last bit into a different layout. `CoseBilkentLayout.Execute` is mermaid's
glue: it builds the graph from the layout data's nodes and edges by id and gives each node's position and each straight
edge's start, middle and end on cytoscape's default 30 by 30 ellipse, and refuses parallel edges and loops, which
cytoscape draws as curves. `mise run cose-fixture` writes `tests/SplashTheMusical.Tests/Fixtures/Cose` with
`tools/oracle/cose-fixture.mjs`, which runs cytoscape-cose-bilkent headless in Node as mermaid configures it, on
graphs with and without compound nodes and tiled groups. `CoseLayoutTests` holds every position to it within 0.01,
with the seed each layout ends on and its `Math.random` calls, and holds a tree of 1,000 nodes to the render deadline.
`JsMathLogPowTests` holds `JsMath.Log` and `JsMath.Pow` to V8's bits, and `JsMathChromiumTrigTests` holds
`JsMath.ChromiumSin` and `JsMath.ChromiumCos` to the bits of the oracle's Chromium. The oracle records each mindmap's layout in
`<name>.cose.txt`, and `CoseReplayTests` in `tests/SplashTheMusical.Conformance` holds every node position and edge
point to it within 0.01. `MindmapLayoutStep` in `src/SplashTheMusical/Diagrams/Mindmap` lays a mindmap out with it
unless the site config or the document sets `layout`, measuring each node with the shape library and rounding its size
to a float as `getBBox` does, and `FlowchartRenderer` draws the result. `CoseReplayTests.MindmapsGiveTheLayoutTheRecordedInput`
holds that input to each recording to the bit, because the layout carries a difference in the last bit into every
position.

`src/SplashTheMusical.Layout/Sankey` ports d3-sankey 0.12.3, the layout mermaid 12.3.0's sankey renderer runs.
`SankeyLayout.Run` lays out a `SankeyGraph` with `SankeyOptions` in place, reads JavaScript's `undefined` as NaN, sorts
with `JsSort`, and throws `SankeyException` with d3-sankey's message on a circular link. `SankeyCorpusTests` in
`tests/SplashTheMusical.Conformance` reads each accepted sankey case's records and config as mermaid does and compares
the node and flow boxes with the oracle's within 0.01. `SankeyLayoutTests` in `tests/SplashTheMusical.Tests/Layout`
compares every value with d3-sankey's own layouts in `Fixtures/Sankey/layouts.txt`, which `mise run sankey-fixture`
rewrites from the oracle's d3-sankey.

`src/SplashTheMusical.Layout/Rough` ports roughjs 4.6.6, the library mermaid 12.3.0 draws its `handDrawn` look and
some classic shapes through. `RoughRandom` is its `Random`, the Park–Miller generator on 32-bit integers, and a seed of
0 draws from `Math.random`, which the caller gives as `RoughOptions.Unseeded`. A `RoughOptions` holds the generator's
defaults and, like roughjs's options object, the `Randomizer` its first draw makes, so each call takes options of its
own, and `EndSeed` is the seed the call leaves. `RoughRenderer` holds the renderer's `line`, `linearPath`, `polygon`,
`rectangle`, `ellipse`, `arc` and `curve` with roughness, bowing, multiple strokes and `preserveVertices`, and
`RoughGenerator` the generator's methods of the same shapes and `circle`, which return a `RoughDrawable` of
`RoughOpSet`s, with the fill before the outline. Each draw and each sum keeps roughjs's order, so a seeded call gives
roughjs's ops. `RoughGenerator.Path` draws an SVG
path's `d` as roughjs's `path` does, with `RoughRenderer.SvgPath` and `RoughOptions.Simplification`. It reads the `d`
with `PathData`, the port of path-data-parser 0.1.0, which turns relative commands absolute and arcs, quadratic and
smooth curves into cubic ones, and flattens it with `PointsOnPath` and `PointsOnCurve`, the ports of points-on-path
0.2.1 and points-on-curve 0.2.0. It throws `FormatException` on a `d` roughjs cannot read or never finishes reading,
and `ArgumentException` where points-on-curve recurses without end, on a curve that never gets flat or a negative
distance.
`mise run rough-fixture` writes `tests/SplashTheMusical.Tests/Fixtures/Rough/ops.txt` and `paths.txt` with
`tools/oracle/rough-fixture.mjs`, which calls the pinned roughjs's generator on each method over seeds, options and
fills, and its `path` on the `d` of mermaid's shapes and on every command, with `Math.random` as mulberry32 from seed 1
for each call. `RoughTests` and `RoughPathTests` in `tests/SplashTheMusical.Tests/Layout` hold every op and flattened
point to them within 0.01, and the seed each call ends on exactly. `src/SplashTheMusical.Layout/Rough/Fill` holds the
pattern fills: `HachureFill` ports hachure-fill 0.5.2's `hachureLines`, which rotates the polygons in place as
hachure-fill does, and `RoughFiller` roughjs's `getFiller`, `polygonHachureLines` and the `hachure` and `cross-hatch`
fillers, with `ZigZagFiller`, `DotFiller`, `DashedFiller` and `ZigZagLineFiller`. `RoughRenderer.PatternFillPolygons`
and `PatternFillArc` call them, and `RoughGenerator` fills a rectangle, an ellipse, a polygon, a closed arc and a path
in every style. It refuses a curve's pattern fills. The dots draw from `Math.random` whatever the seed, and
`RoughOptions.NodeMath` chooses Node's or Chromium's `Math.sin` and `Math.cos` for the fills, as
`CoseOptions.NodeMath` does. `RoughSvg.Draw` gives the attributes of the paths `RoughSVG.draw` makes, with
`fillWeight` and `fillLineDash` on a pattern fill. The fixture script also writes `Fixtures/Rough/fills.txt`, each
style on a rectangle, an ellipse, a polygon, a closed arc and the point sets of a path, which `RoughFillTests` in
`tests/SplashTheMusical.Tests/Layout/Rough` holds within 0.01 with Node's functions. `ShapeElement.Bounds` measures a
rough circle with `PathBounds.Measure` on the drawable of
`RoughGenerator.Circle` at roughness 0, as the classic look draws it.

`src/SplashTheMusical.Layout/Fcose` ports the spectral layout of cytoscape-fcose 2.2.0, with layout-base 2.0.1's
`Matrix` and `SVD`, the start fcose gives its spring embedder when `randomize` is true. `FcoseSpectral.Run` takes a
`FcoseGraph` of `FcoseNode`s and `FcoseEdge`s in cytoscape's orders, `FcoseSpectralOptions`, whose `Mermaid` is what
mermaid's architecture renderer passes, and the `Math.random`, which `FcoseSpectral.MermaidRandom` gives from the
config's `seed` as mermaid's `withSeededRandom` does. It returns the position of each node of fcose's `nodeIndexes`,
its dummy nodes included, and throws `FcoseException` with V8's message where fcose's JavaScript throws, such as on a
group whose id is a key of `Object.prototype`. The arithmetic keeps the JavaScript's order and gives fcose's values to
the bit. `mise run fcose-fixture` writes `tests/SplashTheMusical.Tests/Fixtures/Fcose/spectral.txt` with
`tools/oracle/fcose-fixture.mjs`, which builds the cytoscape graph of every accepted architecture case and of generated
sources from mermaid's parser and db as the renderer does, and runs fcose's own `spectralLayout` on it.
`FcoseSpectralTests` holds every position to it within 0.01, with the number of `Math.random` calls.

`FcoseLayout.Run` is one run of fcose's layout with cose-base 2.2.0, as mermaid's architecture renderer calls it:
quality `proof`, no tiling or packing, and the `FcoseConstraints` mermaid gives, alignments and relative placements.
It takes the `FcoseGraph`, whose `FcoseEdge`s carry what mermaid's `idealEdgeLength` and `edgeElasticity` give, which
`FcoseLayout.MermaidEdge` computes, the `FcoseLayoutOptions`, the `Math.random`, and the centre of cytoscape's
bounding box of the elements before the run, and returns each node's centre. It starts from the nodes' positions, or
from `FcoseSpectral` with the Procrustes transform when `randomize` is on, enforces the constraints with
`ConstraintHandler`'s port in `FcoseConstraintHandler.cs`, runs the incremental spring embedder with the constraints
held at each move, and moves the result's box onto the centre. It reuses `CoseGraph.cs`, whose nodes and edges carry
layout-base 2.0.1's `nodeRepulsion` and `edgeElasticity`, and throws `FcoseException` with V8's message where fcose
throws, such as `Invalid array length` when contradicting placements leave a position infinite. mermaid runs it twice,
the second time on the first's `layoutstop` from its positions with `Math.random` seeded again, and the caller does the
same. The fixture script also writes `tests/SplashTheMusical.Tests/Fixtures/Fcose/layouts.txt`, each run of fcose's
own layout through headless cytoscape with mermaid's constraints, and `FcoseLayoutTests` holds every run to it within
0.01, with its `Math.random` calls, and both runs chained.

`src/SplashTheMusical/Rendering/Shapes` ports mermaid's node shapes. `NodeShapes` lists one `NodeShape` per drawing
function of the shape table, and `NodeShapes.Handler` maps every name mermaid's `shapes` map accepts. A shape takes a
`ShapeNode`, whose `IShapeLabelMeasurer` measures the label at the width the shape sets, and returns a `ShapeGeometry`:
the elements of its outline, the label's box and translate, the intersect, and the size `insertMeasuredNode` gives
dagre, which is the box of the elements and the label together. `ShapeTests` in `tests/SplashTheMusical.Conformance`
fails when a `shape` line of `corpus/shapes.txt` has no entry or a `key` line maps elsewhere, and compares the sizes
with the node sizes of the flowchart `.dagre.txt` files within 0.01.

The generation tests of the plan's section 7 need no code per type except a generator. `RoundTripTests` in
`tests/SplashTheMusical.Conformance` writes every accepted corpus case of each module of `Mermaid.CoreModules` and
compares the written text's facts, boxes and SVG with the case's. `DocumentGenerators` in
`tests/SplashTheMusical.Tests/Generation` lists one CsCheck generator per type with a writer, and
`RoundTripPropertyTests` round trips 10,000 random documents of each, comparing them with `DocumentDump`.
`RoundTripPropertyTests.EveryCoreModuleHasAGenerator` fails when a module has none. `mise run oracle-roundtrip`, which
CI's `oracle-roundtrip` job runs on Linux, has the oracle read STM's text of every accepted case and 100 random documents per generator. A
written case whose facts differ from the committed ones is compared with the oracle's facts of the original case on the
same machine, so fonts that wrap differently off macOS do not fail it. `OracleSampleTests` writes the random documents
with the seed in `STM_ORACLE_SEED`, and with `OracleSampleTests.DefaultSeed` when it is not set, so every run on a
commit writes the same documents. The set changes only when a generator or a writer changes, and that pull request's
`oracle-roundtrip` job shows whether mermaid.js accepts it. The job prints the seed, and a refused random document's problem line
names it, so `STM_ORACLE_SEED=<seed> mise run oracle-roundtrip` writes the same documents again.
`mise run oracle-explore [seed]` runs `tools/oracle/roundtrip-explore.sh`, which writes the random documents of another
seed, the current time by default, has the oracle read them and lists the refused ones in
`.artifacts/oracle-explore/report.md` without failing. mermaid.js 12.3.0's renderer refuses some labels that hold a
line of only spaces or tabs between two HTML line breaks, so the sequence, C4 and class generators leave those lines
out through `GenText.WithoutBlankBreaks`.

The fuzzing of the plan's section 7 is in `tests/SplashTheMusical.Conformance/Fuzzing`, and `FuzzRunTests` runs it when
its environment variables are set. `CrashFuzzer` feeds sources `Mutator` makes from the corpus to the parser and the
renderer under `ResourceLimits.Default`, and keeps a crash, an exception other than `MermaidParseException` and a missed
render deadline. CI's `crash-fuzz` job runs 100,000 sources per type with seed 1 on a pull request and the run id
otherwise, and a find is reproducible with `mise run fuzz-crash 100000 <seed>`. `DifferentialRunner` sends mutated
sources and sentences of the pinned tag's grammars to `tools/oracle/serve.mjs` and to STM, and `Minimizer` shrinks each
source they differ on. `tools/fuzz/differential.sh` runs it, and `.github/workflows/fuzz-differential.yml` runs that
daily on macOS, or says in the run's summary that it found none. `tools/oracle/add.mjs` adds a find to the corpus.
`tools/fuzz/add-finds.sh` runs it on a run's finds, lists each new difference under `bug #286` and rewrites the files
the new cases change. The workflow runs it and opens one pull request from `fuzz/main` through `tools/fuzz/pull-request.sh`,
or adds the finds to that pull request while it is open. It pushes with the secret `FUZZ_PR_TOKEN`, so that CI runs on
the pull request, and otherwise with `GITHUB_TOKEN` and a `workflow_dispatch` of `ci.yml`. `corpus/ledger/README.md`
says how the entries move from `bug #286` to an issue per cause. `BrokenRuleReplayTests` replays a recorded run against a flowchart parser with the thick link
rule broken. Its fixture is re-recorded with `STM_FUZZ_RECORD=1` when the mutator, the minimizer or the flowchart corpus
changes the run's sources.

`Mermaid` is the public entry point. It implements `IMermaid`, and `Mermaid.CoreModules` lists one `IDiagramModule` per
supported diagram type. A type that has no module yet has an `Add<Type>` partial hook there, and in
`StmFactsProvider`, `DocumentGenerators`, `StmBenchmarks` and `CancellationTests`, which it implements in files of its
own, as the shared files section of [docs/adding-a-diagram-type.md](docs/adding-a-diagram-type.md#shared-files) says,
so it does not edit those five files. `DiagramDetector` picks the type as mermaid.js's detectors do, and `DetectionTests` checks it
against the oracle's `type` fact of every accepted corpus case. `StmFactsProvider` runs STM for the conformance report,
so a new module changes the ledgers and `corpus/l4`. `PublicApiTests` fails when the
public API differs from `docs/api/SplashTheMusical.txt`, which `mise run api` rewrites.

A render reads what does not depend on the diagram from a `MermaidStyles`, through `DiagramRenderContext.Styles`. It
holds the resolved config for one `MermaidStyleKey`: the diagram type, the site config, the theme provider and the
config `PreambleConfig.Resolve` gives the document. `Mermaid` gets it from `RenderOptions.Styles` when the key is
equal, and otherwise from its `IMermaidStyleCache`, by default a `MermaidStyleCache` of its own. `ConfigSite` computes
what `ConfigMerge.Initialize` gives a site config once, and the site's theme only when a diagram uses it.
`MermaidStyleKey` holds the module that draws the type, compared by reference. `MermaidStyles` also makes, on first
use, the stylesheet as a `ScopedStylesheet` of `ScopedMarkup` parts, the escaped UTF-8 that `SvgWriter.ScopeStyle`
writes with the SVG's id left out, the rules compiled for the attribute output, the marker definitions
`SvgWriter.RecordFragment` records, and the flowchart's `FlowchartStyle`. The parts before and after the type's own
rules depend on the theme variables alone, and `ConfigSite.ThemeStyles` keeps their text and compiled selectors once per theme. A render writes
its own id into them with `SvgWriter.WriteStyle(MermaidStyles, ...)` and `WriteFragment`. `StyleCacheTests` in
`tests/SplashTheMusical.Tests` covers the cache, `StyleContentsTests` renders under two ids from one instance, and the
one in `tests/SplashTheMusical.Conformance` draws every corpus case with and without it. `StyleMemoryTests` walks what
an entry holds with `RetainedSize` and fails when one holds more than 30 KB or a theme shares more than 75 KB;
`STM_STYLE_MEMORY=<folder>` writes its report there. [docs/render-performance.md](docs/render-performance.md) records
the design.

The documentation site is VitePress in `site`, and [site/README.md](site/README.md) describes it. `mise run site-dev`
serves it, `mise run site-build` builds it and `mise run site-test` tests `tools/site`. Its comparison section shows
mermaid.js's and STM's raster of every corpus case with their L4 score and the history of each case. On a push to main,
CI's `l4` job runs `raster.mjs` with `STM_RASTER_DIR` and uploads the rasters and scores as the `comparison` artifact.
`.github/workflows/site.yml` then adds them as a snapshot with `tools/site/snapshot.mjs` to the data in the ref
`refs/site-data`, which is not a branch so that clones do not fetch it, and deploys the site to GitHub Pages. A case's
"Report a difference" button opens `.github/ISSUE_TEMPLATE/comparison.yml` filled in, and
`.github/workflows/comparison-issue.yml` labels the issue `comparison:<type>` and starts its title with the case.

The site's playground page draws a source with STM and with mermaid.js in the browser. `site/wasm` is STM as a
`browser-wasm` project, which `mise run site-playground` publishes into `site/public/playground`. The site's `mermaid`
package is pinned to the oracle's, and `tools/site/playground.test.mjs` fails when they differ.

`site/.vitepress/theme/animation/controller.js` plays, pauses, seeks and steps an SVG of the stylesheet output through
its `metadata` element and the Web Animations API, as docs/animation.md's stylesheet output section sets out. It
imports nothing, so AgentDriver's React viewer can copy it, and `tools/site/animation.test.mjs` tests it against a
stub of that API. `AnimationBar.vue` is its control bar, which the playground puts under STM's drawing and
`site/guide/animation.md` under each example of `site/public/animation`, whose SVGs `mise run site-animation` writes.

`mise install` also provides Node 22.23 for the oracle. `tools/oracle/README.md` describes its outputs.
`facts.mjs`, `raster.mjs` and `same-picture.mjs` draw on one page per core and reuse each case's result while the hash
of its inputs is unchanged, as the README's section on the per-case caches says. CI's `l4` job on macOS and its
`oracle-roundtrip` job on Linux restore the newest of those caches, and a push to main saves them.
[docs/ci-speed.md](docs/ci-speed.md) records where CI's time goes.

Without mise:

```bash
dotnet build SplashTheMusical.slnx
dotnet test
dotnet run --project tests/SplashTheMusical.Tests   # one test project
dotnet publish src/SplashTheMusical.Cli             # native AOT build of the stm command
```

Build output goes to `.artifacts/`.

## Layout

| Project | Purpose |
|---|---|
| `src/SplashTheMusical` | Core: model, parsers, writers, config, themes, renderers, and `Services`, which registers STM in DI. |
| `src/SplashTheMusical.Layout` | Graph layout engines. No reference to the core and no knowledge of Mermaid. |
| `src/SplashTheMusical.Layout.Sugiyama` | The layout `sugiyama`: Mermaider's `Sugiyama` package as an `ILayoutEngine`, a package of its own that references the core. |
| `src/SplashTheMusical.Cli` | The `stm` command, published with native AOT. |
| `samples/SplashTheMusical.Sample` | A host that registers STM with `Services.AddSplashTheMusical` and the layout `sugiyama`. CI publishes it with native AOT and runs it. |
| `site/wasm` | STM for the browser, which the site's playground page runs in a worker. |
| `tests/SplashTheMusical.Tests` | Unit tests. |
| `tests/SplashTheMusical.Conformance` | The harness that compares STM with the mermaid.js oracle. |
| `tests/SplashTheMusical.Benchmarks` | BenchmarkDotNet. |
| `tools/SplashTheMusical.Upstream` | Generates code: the `MermaidConfig` classes from a mermaid checkout's `config.schema.yaml`, and the font width tables from font files. |
| `tools/oracle` | Node: runs the pinned mermaid.js in headless Chromium and writes the facts STM is compared against. |

## Rules

These come from sections 3 and 6 of the plan. The build and the tests enforce what they can.

- The core's only package dependency is `Microsoft.Extensions.DependencyInjection.Abstractions`, at the lowest
  version that serves `net10.0`. `ServicesTests` fails on any other `PackageReference` in
  `src/SplashTheMusical/SplashTheMusical.csproj`.
- The layout project does not reference the core.
- Every project under `src` sets `IsAotCompatible` to `true` through `Directory.Build.props`. Trim, AOT and
  single-file warnings are errors.
- No regex. Parsers lex spans in one pass and do not split the source into line strings.
- No reflection, no `dynamic`, no `Activator` and no runtime code generation.
- No global mutable state. Lookup tables are static read-only data, and diagram modules are listed explicitly.
  A cache object that holds only results of pure functions of immutable inputs, and publishes each entry atomically,
  is one of the two allowed forms of shared mutable state, as `MermaidStyleCache` and `ConfigSite` are. The other is a
  `MermaidBufferPool`, where the buffers that calls reuse live: an explicit object a `Mermaid` is given or makes, and
  `Mermaid.Default` owns a default one. Nothing else in STM keeps buffers between calls. A parser may rent an array
  from `ArrayPool<T>.Shared` for the span of one method, as `PooledList` does, and give it back before it returns.
- Package versions live only in `Directory.Packages.props`. A `PackageReference` never carries a `Version`.
- STM does not port ELK. The layered layout engine that reproduces mermaid.js's ELK layouts is written under
  [docs/layered-layout/clean-room.md](docs/layered-layout/clean-room.md), which lists what a session may and may not
  read. Never read ELK's Java source or any file under `node_modules/elkjs`, and never paste them into a prompt. A pull
  request that changes the engine names the papers and recordings each algorithm came from.

Tests may use reflection to check these rules.

## Conventions

- .NET 10 (`net10.0`), C# latest, nullable enabled, implicit usings, warnings as errors.
- Tabs, Allman braces, file-scoped namespaces and `var`. `.editorconfig` holds the full rules, and `mise run check`
  enforces them.
- `_camelCase` private instance fields, PascalCase static and constant fields.
- TUnit for tests, VerificationGlue for assertions and CsCheck for property tests. Both test projects reference
  VerificationGlue and VerificationGlue.Mocks, pinned in `Directory.Packages.props`, and their `GlobalUsings.cs` imports
  the fluent checks from `VerificationGlue.Fluent` and `Throws`, `ThrowsAsync`, `Single`, `NotNull`, `Fail` and
  `VerifyEquivalent` from `VerificationGlue.VerifySyntax`. The checks take their text, file and line from the compiler,
  so their messages are the same under JIT and under the native AOT that `tests/SplashTheMusical.Conformance` publishes
  with.
- Write a check with the call that names the relation, such as `cases.Should().HaveCount(9)`, `width.Should().Be(80)`
  or `svg.Should().Contain(text)`, so the failure shows both values, also in a TUnit test body. Use
  `condition.Should().BeTrue()` only where no fluent call fits. A check does not tell the compiler that a value is not
  null, so write `NotNull(value)` where the next lines rely on it. `VerifyEquivalent` compares lists in order and
  refuses a lazy sequence, so compare two collections without order as sets: `VerifyEquivalent(seen.ToHashSet(),
  expected.ToHashSet())`. A check on a list of problems joins them in its reason:
  `problems.Should().BeEmpty($"{string.Join('\n', problems)}")`. Compare lines with `LineAssert.Equal`, whose failure
  names the first differing line with both values. A test with no `await` is a `void` method.
- In test files, `Assembly` is ambiguous with TUnit's `HookType.Assembly`. Write `System.Reflection.Assembly`.
- Code derived from another project is listed in `THIRD-PARTY-NOTICES.md` with its license.
- A pull request that changes what STM draws shows it. `mise run screenshots <cases>` writes mermaid.js's raster and
  STM's side by side to `.artifacts/screenshots/<case>.png` for each named corpus case, passing or not. Add each PNG
  with the driver's `add_figure` tool and paste its `figure:v1` link under the template's Screenshots heading. Pick the
  cases the change affects, and for a change to existing output also run the task on the base branch for a before
  image. A pull request that draws nothing differently says so there.
