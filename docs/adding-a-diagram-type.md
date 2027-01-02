# Adding a diagram type

Every diagram type issue follows this checklist and this definition of done. They come from the flowchart work of
ipjohnson/SplashTheMusical#21, and the flowchart files are the worked example throughout. `info` is the smallest
complete module, in `src/SplashTheMusical/Diagrams/Info`.

[The parity plan](mermaid-parity-plan.md) is the design. Sections 3, 6 and 7 hold the rules this playbook applies.
`<Type>` below stands for the type's class prefix, such as `State`, and `<type>` for its corpus folder, such as
`state`. A path with either placeholder is one you create. Every other path exists in this repository, except paths
under `packages/` and upstream file names such as `flow.jison`, which are in mermaid-js/mermaid.

## Before you start

- Read the type's rows in [upstream-map.md](upstream-map.md): the detector id, the grammar files, the renderer, the
  layout, the label mode and the default look. Read the upstream code at the version
  `src/SplashTheMusical/Generated/MermaidCompatibility.g.cs` names.
- Read the type's extractor in `tools/oracle/extract.mjs` and its rows in the tables of `tools/oracle/README.md`. They
  say which facts and boxes STM has to produce.
- Read the type's row in `.artifacts/parity/<type>.md`, which `mise run parity` writes, its ledger in `corpus/ledger`
  and its cases in `corpus/<type>`.
  Before the type is supported, its ledger lists every case under `bug #13` at every level.
- Check that the type does not need a shared part that does not exist yet, such as a layout port (#23, #24, #25), the
  icons (#22) or a look (#61, #62). A missing shared part is its own step, done before the type's render step.

## Where each part lives

Each type gets a folder under `src/SplashTheMusical/Diagrams`, and its namespace is
`SplashTheMusical.Diagrams.<Type>`.

| Part | Flowchart | What it does |
|---|---|---|
| Document | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartDocument.cs` | Derives from `MermaidDocument`. Plain and mutable, with `List<T>` properties and `init`, so object initializers build it. It keeps what the source said: shape names as written, edge types and lengths, statement order where order changes the result |
| Lexer | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartLexer.cs` | A `ref struct` over `ReadOnlySpan<char>` that writes struct tokens into a `PooledList` |
| Parser | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartParser.cs` | Recursive descent over the tokens, with the actions of the upstream db file. Returns `null` with a diagnostic on bad input |
| Writer | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartWriter.cs` | The inverse of the parser. Writes one canonical form and quotes or escapes any model value so it survives a round trip |
| Builder | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartBuilder.cs` | A short fluent builder for the common case |
| Module | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartModule.cs` | Derives from `DiagramModule<TDocument, TLayout>` in `src/SplashTheMusical/Diagrams/DiagramModule.cs`: the detector, and calls to the parser, the writer, the layout step and the renderer |
| Layout result | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartLayout.cs` | Derives from `DiagramLayout`. Carries the canvas, the places of the parts, and the type's stylesheet rules, classes and element rules |
| Layout data | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartData.cs` | The port of the db's `getData`: the nodes and edges mermaid.js hands to its layout |
| Measuring | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartMeasure.cs`, `src/SplashTheMusical/Diagrams/Flowchart/FlowchartLabelText.cs` | Label sizes through `ITextMeasurer`, as mermaid.js measures HTML and SVG labels |
| Layout step | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartDagre.cs` | Mermaid's layout code around the engine: it builds the dagre input, calls `DagreLayout.Run` in `src/SplashTheMusical.Layout/Dagre/DagreLayout.cs`, and places clusters, edges and labels |
| Renderer | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartRenderer.cs` | Draws the layout through `SvgWriter`, with mermaid.js's element ids and class names |
| Styles | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartStyles.cs` | The type's `styles` function as typed `CssRule`s, and `classDef`, `style` and `linkStyle` as rules on `stm-style-N` classes |
| Labels | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartLabels.cs`, `src/SplashTheMusical/Diagrams/Flowchart/FlowchartText.cs` | Markdown strings, entity codes and line breaks in labels |
| Shapes | `src/SplashTheMusical/Diagrams/Flowchart/FlowchartShapes.cs` over `src/SplashTheMusical/Rendering/Shapes/NodeShapes.cs` | Which shape names the type accepts and which library shape each node draws |
| Registration | `src/SplashTheMusical/Mermaid.cs` | One line in `Mermaid.BuildCoreModules`, which adds the type's module to `Mermaid.CoreModules` |

Reuse what is shared rather than copy it:

- Lexing and parsing: `src/SplashTheMusical/Parsing/SourceCursor.cs`, `src/SplashTheMusical/Parsing/PooledList.cs`,
  `src/SplashTheMusical/Parsing/IdTable.cs`, `src/SplashTheMusical/Parsing/PooledStringTable.cs`,
  `src/SplashTheMusical/Parsing/EntityCodes.cs`, `src/SplashTheMusical/Parsing/AccessibilityReader.cs`,
  `src/SplashTheMusical/Parsing/ResourceGuard.cs` and `src/SplashTheMusical/Parsing/YamlReader.cs`. The caller has
  read the front matter and directives already, so a parser starts at `DiagramParseContext.BodyStart`.
- Annotations, the `%% @word value` comments of [enhanced-diagrams.md](enhanced-diagrams.md):
  `src/SplashTheMusical/Parsing/AnnotationReader.cs` gives a parser the annotations above each statement, and
  `src/SplashTheMusical/Parsing/AnnotationWords.cs` holds what a type takes. `GanttAnnotations.cs` and `GanttParser.cs`
  in `src/SplashTheMusical/Diagrams/Gantt` are the example, and `ErParser.cs` in `src/SplashTheMusical/Diagrams/Er` is one
  with blocks. The writer calls `src/SplashTheMusical/Writing/AnnotationWriter.cs` above each statement. For a type whose
  parser reads none, `src/SplashTheMusical/Parsing/SharedAnnotations.cs` reads the ones of the whole diagram. A new Mermaid type gets an
  entry in its `WordsOf`, and a type whose parser starts to read annotations loses its entry.
- Notes on a part of the picture: a type without an enhanced layout whose parser keeps the `@note` above a statement
  overrides `DiagramModuleBase.PartNotes`. It gives each note with the element its statement draws, by the id and the kind
  that the type's `AnimationScope` names it with, and the element's name. `src/SplashTheMusical/Rendering/PartMarks.cs` then
  draws the numbered marks and `FrameLayout` their texts. The mark stands at the corner of the box that `Place` gives. A
  module whose element does not fill its box, such as a slice, overrides `MarkPlace`, and `MarkPlace.Around`, `AroundArea`,
  `Beside` and `On` make the usual places. `MarkSurroundings` gives the texts and the shapes a mark keeps off.
  `ClassModule.cs` in `src/SplashTheMusical/Diagrams/Class` is the example. A type that is drawn from a `FlowchartDrawing`
  takes the places from `src/SplashTheMusical/Diagrams/Flowchart/FlowchartMarks.cs` and `FlowchartNotes.PlaceOf`, as
  `RequirementModule.cs` in `src/SplashTheMusical/Diagrams/Requirement` does.
- Writing: `src/SplashTheMusical/Writing/PreambleWriter.cs` writes the front matter, the directives and the annotations of
  the whole diagram. A module writes only the body.
- Rendering: `src/SplashTheMusical/Rendering/SvgWriter.cs`, `src/SplashTheMusical/Rendering/MermaidStylesheet.cs`,
  `src/SplashTheMusical/Rendering/CssDeclaration.cs` and the shape library in `src/SplashTheMusical/Rendering/Shapes`.
- Layout: the dagre port in `src/SplashTheMusical.Layout/Dagre`, the curves in
  `src/SplashTheMusical.Layout/Paths/CurveWriter.cs`, the markers in
  `src/SplashTheMusical.Layout/Markers/EdgeMarkers.cs`, d3-hierarchy's treemap in
  `src/SplashTheMusical.Layout/Treemaps`, cose-bilkent's spring embedder in `src/SplashTheMusical.Layout/Cose` and
  fcose's spectral layout, constraints and spring embedder in `src/SplashTheMusical.Layout/Fcose`. Types that compute positions in their renderer
  upstream, such
  as pie or gantt, port that arithmetic into their layout step and use no engine.

A type of STM's own that draws its document one level at a time, as `openapi`, `asyncapi`, `jsonschema`, `avro`, `graphql`, `protobuf`, `xsd`, `wsdl` and `data` do, derives its document from
`LevelDocument` and its module from `LevelModule<TDocument>`, both in `src/SplashTheMusical/Diagrams`. It writes a reader,
a writer and `Tree`, which maps the document onto a `LevelTree` of `src/SplashTheMusical/Levels`. The base gives it the
layout, the drawing, the focus, the pages, the config block its `DiagramType` names, `Mermaid.Level`, `stm render --focus`
and the `drill` steps of an animation. `LevelRenderer` draws one level in a frame of fixed size. A module whose
`HasOutline` is `true`, as only `data`'s is, is drawn as the outline that [data-documents.md](data-documents.md#the-outline)
describes. A file ending that `stm` reads as the type is a row of the table in
`src/SplashTheMusical.Commands/FileKeywords.cs`. A type known by a key of its document uses `DocumentKey`,
`SchemaSource` and `SchemaLevels` of `src/SplashTheMusical/Schemas`, as `openapi`, `asyncapi` and `jsonschema` do.

A type of STM's own whose document maps onto a Mermaid type draws with that type's module, as `sql` does with `ErModule`.
`SqlModule` is the example, and `ConfigMerge.DiagramConfigKey` gives it the other type's config block.

A type that few hosts draw stays out of `Mermaid.CoreModules`, so that a page without it does not load it. `avro`,
`graphql`, `protobuf`, `xsd`, `wsdl` and `sql` are the examples:

- `SchemaModules` has a property for its module, and `SchemaModules.All` holds it. The tests that walk
  `Mermaid.CoreModules` for a generator, a round trip and a cancellation walk `All` too.
- `AddedTypes` in `src/SplashTheMusical/Diagrams` knows its keyword and says which module is missing. It names no module or
  reader, because what `Mermaid` names is in every bundle.
- `tools/packages/ts/schema-modules.ts` exports it. `tools/packages/ts/check.mjs` fails when an export is missing.

## Both SVG outputs and every look

A host draws every type in either `SvgOutput`, the stylesheet output or the attribute output, and in any
`IDiagramLook` it names. [looks-and-svg-writers.md](looks-and-svg-writers.md) is the design. A type gets both outputs
and every look with no code of its own when its module keeps these rules:

- **Write only through `SvgWriter`.** In the attribute output the writer resolves the cascade into presentation
  attributes, draws each `marker` at the ends of the paths that name it and folds the baseline attributes into `y`.
  It does that only for what passes through it. An element or attribute the renderer needs goes in
  `SvgValues.Elements` and `SvgValues.Attributes`, and in `AttributeOutputElements` and `AttributeOutputAttributes`
  only when flutter_svg 2.3.0 draws it, which `mise run flutter-probe` shows.
- **Draw arrowheads and text as the writer reads them.** An arrowhead is a `marker` that a `path`, `line` or
  `polyline` names with `marker-start` or `marker-end`, never `marker-mid`, on path data of the commands M, L, H, V,
  C, Q, A and Z. Text is `text` and `tspan` with the baseline attributes mermaid.js writes. A `tspan` inside a `tspan`
  carries no style of its own.
- **Take colours from theme variables and rules.** A colour comes from `MermaidConfig.ThemeVariables` or from a
  `CssRule` of its module's `DiagramModuleBase.StyleRules`, never from a literal in the renderer, so a look's theme and rules reach
  it. A colour mermaid.js's styles write as a literal goes in a rule.
- **Read spacing and fonts from the config.** Spacing, padding, font sizes and the font family come from
  `MermaidConfig`, where a look's `ConfigDefaults` sit under the site config. A look that wants wider ranks sets the
  type's config key, and the module reads it as it reads a site config's.
- **Read options from `DiagramRenderContext.Look`, and never read a look's name.** Nothing in a module branches on
  `IDiagramLook.Name`, `MermaidOptions.Look` or `RenderOptions.Look`. What a look needs that no config key or rule can
  say becomes a property of `LookOptions`, off in `LookOptions.Default`, which the renderer or layout reads.
  `LookOptions.OpaqueEdgeLabels` and `SeparateEdgeLabels` are the examples: the graph types read them through
  `EdgeLabelBackground.InLook` and `FlowchartLabelSeparation.Apply`. An option is off in the mermaid.js look, so the
  corpus does not change. A type that draws square outlines rounds them by `LookOptions.CornerRadius`, as the graph
  types and sequence do, so STM's own looks round its boxes too. A type with an enhanced layout asks
  `context.Look.Enhances` for its own `DiagramType`, and its last step adds the type to `EnhancedDiagrams.Types` in
  `src/SplashTheMusical/Looks/StmDefaultLook.cs`, as
  [enhanced-diagrams.md](enhanced-diagrams.md#the-default-and-the-way-back) says.
- **Add the type's cases to the same-picture test.** `mise run same-picture`, which CI's `l4` job runs, draws both
  outputs of every accepted corpus case and fails under 0.99, so the type's corpus cases are in it once mermaid.js
  accepts them. A case that cannot reach 0.99 is a line of `tools/oracle/same-picture-exceptions.txt` with its cause
  and issue. Add a case of the type to `LookCases` by implementing the type's `Add<Type>` hook in
  `tests/SplashTheMusical.Tests/Looks/LookCases.<Type>.cs`, which `LookSvgsTests` draws in `TestLook` for
  `mise run same-picture-looks`. When mermaid's `base` theme gives the type fixed colours that no other theme variable
  changes, set them to the test look's colours in `TestLook.<Type>.cs` beside it, which implements the
  `Add<Type>ThemeVariables` hook. `LookOptionsTests` picks the cases of the types `FlowchartLabelSeparation.Apply`
  reaches by their diagram type, so a type that does not call it needs no change there. Write 20 accepted cases to
  `tools/flutter-svg-probe/cases/<type>.txt` with `tools/flutter-svg-probe/corpus.sh --write-list
  .artifacts/stm/attribute-svg corpus <type>`. `mise run same-picture-compact` holds the type's cases with
  `LookOptions.CompactOutput` on to the same picture, with no exceptions. A renderer that writes definitions from
  `MermaidStyles` with `SvgWriter.WriteFragment` writes them through the writer when `SvgWriter.WritesFragments` is
  false, as it does for the attribute output, so the compact output sees each definition.

## Following the grammar

Each parser source starts with one line per upstream grammar file it implements, with the path in mermaid-js/mermaid:

```csharp
// Upstream grammar: packages/mermaid/src/diagrams/flowchart/parser/flow.jison
```

`GrammarHeaderTests` fails when a `*Parser.cs` under `src/SplashTheMusical/Diagrams` has none, and the delta report of
`mise run upstream-bump` names the C# file of each grammar that changed. Put the same line on a lexer that implements
the grammar's lexer rules, as `FlowchartLexer.cs` does. The class comment quotes the grammar rules it implements.

A jison grammar (`packages/mermaid/src/diagrams/*/parser/*.jison`), as `FlowchartLexer.cs` and `FlowchartParser.cs`
follow `flow.jison`:

- jison tries the rules of the current start condition in the order the grammar lists them and takes the first that
  matches. Each start condition is a method of the lexer that checks its rules in that order, and `begin` and
  `popState` push and pop a state.
- jison adds `\b` after a rule that ends in a letter or digit, so a keyword does not match the start of a longer word.
- The grammar's actions call the db, such as `flowDb.ts`. The parser does what the db does, including its quirks,
  because the oracle facts come from the db.

A langium grammar (`packages/parser/src/language/*/*.langium`), as `InfoParser.cs` follows `info.langium`:

- Name the shared fragments too, such as `common/common.langium`, with one header line each.
- langium lexes the whole body first. A character no token matches is a lexer error that skips to the next place a
  token matches. Keywords match only where the type's `TokenBuilder` lets them.
- Errors read as `MermaidParseError` writes them.

The default is to accept and refuse exactly what mermaid.js does. L0 compares acceptance on every corpus case,
including the ones mermaid.js refuses.

## Parser rules

These come from section 6 of the plan. The flowchart parser is the reference.

- **No regex.** `AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions` fails on any `Regex` in the core.
- **Spans, one pass.** The lexer walks the source as a span and never splits it into lines or trims into new strings.
  It may lex the whole input before parsing starts, as `FlowchartLexer` does, because the tokens do not depend on the
  parser. A token is a kind, a start and a length.
- **No backtracking.** The parser is recursive descent and never re-lexes. It decides on the next token, and on the
  one after it only where the grammar needs two, as flowchart's `((` and `{{` do. It may move back over tokens it has
  only looked at, as flowchart's `&` chain does, but never after it has built model state. A compound token such as a
  flowchart edge gets a dedicated scanner instead of tried rules.
- **The model is the only allocation.** Scratch space is pooled, through `PooledList` and `ArrayPool`. A list of
  `char`, `int` or `byte` is a `PooledChars`, `PooledInts` or `PooledBytes`, not a `PooledList<T>`, because
  InauguralSwim writes the `T[]` of a generic type as a plain array and a `char[]`, `int[]` or `byte[]` as a typed
  array. Ids are interned through `IdTable`, so each distinct id allocates one string. A label becomes a string once,
  when it is stored.
  `FlowchartAllocationTests` proves it with `tests/SplashTheMusical.Tests/Allocations.cs`: parsing allocates exactly
  the bytes building the same model does.
- **No exceptions on the parse path.** Errors are diagnostics with a line and a column. `ResourceGuard` checks the
  limits per statement.
- **Static data.** Lookup tables are `static readonly` `FrozenSet` or `FrozenDictionary` values, looked up from a span
  with `GetAlternateLookup<ReadOnlySpan<char>>`. Keywords are a `switch` over the span.
- **AOT.** No reflection, no `dynamic`, no `Activator`. Parser classes are sealed or static and the lexer is a `ref
  struct`.

## Oracle facts

`tools/oracle/extract.mjs` already has an extractor for every type, and the corpus holds its facts, boxes and, for the
dagre types, dagre files. Most types need no oracle change. STM's side is a branch in
`tests/SplashTheMusical.Conformance/StmFactsProvider.cs` that writes the same fact lines from the document and the
same box kinds from the layout. Put the type's code in its own file, such as
`tests/SplashTheMusical.Conformance/<Type>Facts.cs`. A type with a hook in `StmFactsProvider` implements its
`Add<Type>Facts` partial method in `tests/SplashTheMusical.Conformance/StmFactsProvider.<Type>.cs`, which returns at once
for a document of another type, and does not change `StmFactsProvider.cs`. `StmFactsProvider.Flowchart` and
`StmFactsProvider.FlowchartBoxes` are the example of the facts and boxes.

When the extractor is wrong or a comparison needs a fact it does not write:

1. Change only the type's function in `tools/oracle/extract.mjs` and its rows in `tools/oracle/README.md`.
2. `mise run oracle` writes the facts of `tools/oracle/cases`, one case per type, to the build output for a quick
   look. `mise run oracle-test` runs the oracle's own tests.
3. `mise run corpus-oracle` rewrites the facts, boxes and dagre files of the whole corpus. Only the type's folder
   should change. A change elsewhere means a shared helper of the extractor changed, and belongs in its own pull
   request.

A new hand-written case goes in `corpus/<type>` as `corpus/README.md` describes, followed by `mise run corpus-oracle`.

`OverlapLint.Roles` in `tests/SplashTheMusical.Conformance/OverlapLint.cs` has a row for every type, which gives each
box kind a role for L3's overlap check. Correct the type's row if its box kinds differ.

## Ledger and tolerances

- `corpus/ledger/<type>.txt` lists the cases that fail L0 to L3. `corpus/ledger/README.md` has the format. A case that
  starts passing fails `LedgerTests` until its entry goes, so rewrite the ledger with
  `STM_WRITE_LEDGER='#N' dotnet run --project tests/SplashTheMusical.Conformance -- --filter "FullyQualifiedName~SplashTheMusical.Conformance.LedgerTests."`
  and review the diff. Every entry that stays is `by-design`, `out-of-scope`, or `bug` with an open issue. The
  type's count of `bug` entries in its parity row should only go down within a mermaid version.
- `corpus/tolerances/<type>.json` holds the L3 and L4 thresholds. `corpus/tolerances/README.md` has the format. Start
  from 0.05, 0.8 and 0.9 and tighten when the type allows it. Looser values need a `reason`.
- L4 outcomes are in `corpus/l4/<type>.txt`, which `mise run raster` rewrites with Node and Chromium. A full run takes
  about 25 minutes. CI's `l4` job fails only when a case is worse than its committed outcome, and main's `l4-records`
  pull request refreshes a stale file. `RasterOutcomesTests` still needs a line for every case, so a pull request that
  adds cases commits their lines. The ledger does not hold L4: a case that fails L4 stays `fail` in
  `corpus/l4/<type>.txt`, and the pull request names the open issue that covers it.

## Tests and benchmarks

- **Unit tests** in `tests/SplashTheMusical.Tests/Diagrams`: parser, writer, builder, layout and render tests, as the
  flowchart tests there, such as `tests/SplashTheMusical.Tests/Diagrams/FlowchartParserTests.cs`. A test that writes SVG goes through
  `tests/SplashTheMusical.Tests/Rendering/SvgDocuments.cs`.
- **Round trip.** `RoundTripTests` in `tests/SplashTheMusical.Conformance/RoundTripTests.cs` checks every module of
  `Mermaid.CoreModules` and `SchemaModules.All` with no code of the type's own: for every accepted case of the type it writes the parsed
  document, and the text must parse, write back to the same text, and give the same document preamble, the same
  `StmFactsProvider` facts and boxes and the same SVG. It fails when a module has no accepted case. A type may add a
  stricter test of its own model, as `tests/SplashTheMusical.Conformance/FlowchartRoundTripTests.cs` does.
- **Generator.** Add `tests/SplashTheMusical.Tests/Generation/<Type>Generator.cs`, a static class with a
  `Gen<<Type>Document> Document` that builds random documents the parser can give, and add it to
  `DocumentGenerators.All` by implementing the type's `Add<Type>` hook in
  `tests/SplashTheMusical.Tests/Generation/DocumentGenerators.<Type>.cs`. Then:
  - `RoundTripPropertyTests.RandomDocumentsRoundTrip` writes 10,000 of them in the default test run and parses each
    back. `DocumentDump` compares the documents by reflection, so the type needs no dump.
  - `RoundTripPropertyTests.EveryCoreModuleAndSchemaModuleHasAGenerator` fails until the type's documents come from a generator.
  - `OracleSampleTests` writes 100 of them for the oracle round trip below, and mermaid.js must accept each.

  `FlowchartGenerator.cs` and `InfoGenerator.cs` are the examples. Use `GenText` for labels and titles: it has quotes,
  brackets, entity codes, line breaks and non-ASCII text. Generate only what a parse gives, such as text the grammar's
  tokens can hold and ids the db generates, and leave out what mermaid.js refuses. A coverage test, as
  `FlowchartGeneratorTests.cs` is, shows the generator reaches every shape, edge type, statement and label type the
  type has. When the property fails, CsCheck prints the seed and the written text. Fix the writer or the parser,
  and add the shrunk text to `corpus/<type>` as a hand-written case, followed by `mise run corpus-oracle`. Set
  `CsCheck_Iter` to run more documents, such as 300000, and `CsCheck_Seed` to repeat a failure.
- **Oracle round trip.** `mise run oracle-roundtrip` writes STM's text of every accepted case of a supported type and
  the random samples to `.artifacts/roundtrip`, runs the oracle on them, and fails when mermaid.js's facts of a written
  case differ from the case's or it refuses a random document. CI's `oracle-roundtrip` job runs it on Linux, so it needs no
  step of the type's own. The committed facts come from macOS, and on Linux two flowchart cases with `htmlLabels: false` wrap
  their SVG text at other places. So when a written case's facts differ from the committed ones, the task copies the
  original case to `.artifacts/roundtrip/original`, runs the oracle on it on the same machine, and compares with those
  facts instead. It passes on Linux and macOS alike.
- **Detection.** `DiagramDetector` already returns every detector id mermaid.js registers. `DetectionTests` checks it
  against the oracle's `type` fact of every accepted case.
- **Public API.** `mise run api` rewrites `docs/api/SplashTheMusical.txt` after the type adds public types.
- **Benchmarks.** `corpus/benchmarks/cases.txt` already names a small, a medium and a large case of every type. Add
  the type's corpus folder to `StmBenchmarks.Measured` by implementing the type's `Add<Type>` hook in
  `tests/SplashTheMusical.Benchmarks/StmBenchmarks.<Type>.cs`. Do not
  commit `docs/benchmarks/stm.md` or `docs/benchmarks/mermaider-baseline.md` in the type's pull request. A step's branch
  has no CI run until it is published, so the rows are committed afterwards from the `benchmarks` artifact of a CI run
  that measures the type. A developer's machine runs other work while it measures, so `mise run bench` is only for a
  local look. `BudgetTests` and CI's `budget` job fail when a parse or render row is slower or allocates more than
  the type's row in `docs/benchmarks/mermaider-baseline.md`, unless the row is listed in
  `docs/benchmarks/over-budget.txt` with its issue, and when a `render-attributes` row is over
  `Budget.AttributeTimeFactor` of its `render` or allocates more. Mermaider has parse rows only for flowchart and state,
  so no other type has a parse budget, and a type Mermaider does not render is held only by `mise run bench-compare`.
  Layout and write are measured but not gated.
- **Size.** Code in the core grows `SplashTheMusical.dll`. CI writes its size and the AOT `stm`'s to the job summary
  of each build runner and checks neither, and `mise run size` prints them.
- **AOT.** `mise run conformance-aot` runs the conformance tests under JIT and native AOT and fails when the results
  differ.
- `mise run ci` before every commit: build, test and the formatting check.

## Order of work

A type is three steps, each its own pull request, as the state Task files them (#67, #68, #69):

1. **Model, parser and writer, to L0 and L1.** Document, lexer, parser, writer, builder, module registration with a
   layout and renderer that draw nothing yet, the generator and the allocation test. Done when L0 is 100%, every L1
   difference is in the ledger, and the round trip, the property tests and the oracle round trip pass.
2. **Layout and renderer, to L2.** Layout data, measuring, the layout step, the renderer and the styles, and the
   facts and boxes in `StmFactsProvider`. Done when every L2 difference is in the ledger.
3. **Parity closeout: L3 and L4.** Fix what the boxes and rasters show, set the tolerances, rewrite the ledger and
   `corpus/l4/<type>.txt`, add the type to the benchmarks and check native AOT. Done when the definition of done below holds.

Flowchart took six steps (#136 to #141), because it also built the shape library, the styling and the label measuring
every later type reuses. A type that needs a new shared part adds a step for it before step 2.

## Definition of done

Copy this into the type's issue. It is ipjohnson/SplashTheMusical#21's "Done when", with the type in place of
flowchart.

```markdown
## Done when

- L0: the parity report shows 100% acceptance parity for the <type> cases of the corpus.
- L1 and L2: every remaining <type> difference is in `corpus/ledger/<type>.txt` under `by-design` or `out-of-scope`, or under `bug` with an open issue.
- L3 and L4: the <type> cases meet the thresholds of `corpus/tolerances/<type>.json`, which are no looser than the starting values of the plan.
- For every accepted <type> case, parsing, writing and parsing again gives an equal model, and mermaid.js reads the written text as it reads the case.
- 10,000 random <type> documents round trip in the default test run, and mermaid.js accepts a sample of them.
- The shape library has one entry per shape the <type> diagram draws from the oracle's shape table, and a test fails when one is missing.
- The <type> cases pass on the native AOT conformance runner.
- The benchmark run measures a small, a medium and a large <type>, and where Mermaider has a <type> parse row, parse time and allocation are no worse than it.
- The <type> parser uses no `Regex` and allocates only the model, which an allocation test shows.
- The attribute output of every accepted <type> case, and of the <type> case of `LookCases` in the test look, draws the same picture as the stylesheet output.
```

How each line is checked, and how flowchart met it:

| Line | Check | Flowchart |
|---|---|---|
| L0 | The L0 column of `.artifacts/parity/<type>.md`, which `mise run parity` writes. The type's pull request gives its row in the body | 100.0%, 891 of 891 |
| L1 and L2 | `LedgerTests` | Four L1 entries, the KaTeX cases under `bug #63`. No L2 entries |
| L3 and L4 | `LedgerTests` for L3, `corpus/l4/<type>.txt` for L4, `ToleranceTests` for the thresholds. A case under the threshold is a `bug` entry at L3 or a `fail` in `corpus/l4/<type>.txt`, each covered by an open issue | The 649 cases that mermaid.js draws with ELK and that fail L3 are `bug #25`, and most of them fail L4. One label precision case is `bug #152`, and long labels that fail L4 are #157 |
| Round trip | `RoundTripTests`, and the oracle round trip of CI's `oracle-roundtrip` job | 874 cases, and `FlowchartRoundTripTests` compares the whole model |
| Random documents | `RoundTripPropertyTests`, and the oracle round trip's random sample | `FlowchartGenerator`, with every shape and edge type, which `FlowchartGeneratorTests` shows |
| Shape library | `ShapeTests` in `tests/SplashTheMusical.Conformance/ShapeTests.cs` | Every shape of `corpus/shapes.txt`. A type that draws no node shapes marks this line not applicable |
| Native AOT | CI's AOT runner and `mise run conformance-aot` | Same results under JIT and AOT |
| Benchmarks | `StmBenchmarks.Measured`, `docs/benchmarks/stm.md` after the merge, and `BudgetTests` | Small, medium and large parse and render rows under the Mermaider baseline, or listed in `docs/benchmarks/over-budget.txt` |
| No regex, model only | `AssemblyReferenceTests` and the type's allocation test | `FlowchartAllocationTests` |
| Both outputs, every look | `mise run same-picture` and `mise run same-picture-looks`, which CI's `l4` job runs | Every accepted case scores 0.99 or more, or is in `tools/oracle/same-picture-exceptions.txt`, and the test look's diagrams score 0.99 or more |

## Shared files

Parallel type issues touch these files. Keep each change to the lines of your type, and regenerate generated files
after rebasing instead of merging them by hand.

`StmFactsProvider.Facts`, `DocumentGenerators.All`, `StmBenchmarks.Measured`, `CancellationTests.Sources`,
`LookCases.All` and `TestLook`'s theme variables each declare a partial hook for every diagram type that has no entry
yet, such as `StmFactsProvider.AddJourneyFacts`, `DocumentGenerators.AddJourney`, `StmBenchmarks.AddJourney`,
`CancellationTests.AddJourney`, `LookCases.AddGit` and `TestLook.AddGitThemeVariables`. A type implements its hooks in
files of its own, named `<Class>.<Type>.cs` beside the class, and does not change those six files. A type of STM's
own, which mermaid.js does not have, gives its source and its module to `CancellationTests.OwnSources`
through its hook, as `CancellationTests.AddMockup` does, and its benchmark cases and the stages that draw them to
`StmBenchmarks.Own` through `StmBenchmarks.AddMockup`'s kind of hook. Its cases live in `corpus/benchmarks`, outside the
manifest, and `docs/benchmarks/own-budget.txt` holds their render as the stage `render-own`. The core has no
partial hook, because InauguralSwim lowers no partial method: a new type adds its module to
`Mermaid.BuildCoreModules` itself. A partial method with no body compiles to
nothing. A new type that has no hook, such as one a mermaid upgrade adds, adds its hooks to the six files in a pull
request of its own first. The conformance project compiles `LookCases.*.cs` and `TestLook.*.cs` by a wildcard, so its
project file needs no change. `LookOptionsTests.Cases` picks its cases by diagram type, and the flutter probe reads
every file of `tools/flutter-svg-probe/cases`, so neither needs a change. `CrashFuzzerTests` finds a new type's corpus
folder by itself and needs no change.

| File | Change | How to keep it small |
|---|---|---|
| `src/SplashTheMusical/Mermaid.cs` | One line | The type's module at the end of the list in `BuildCoreModules` |
| `tests/SplashTheMusical.Conformance/StmFactsProvider.cs` | None | `StmFactsProvider.<Type>.cs` implements `Add<Type>Facts`, and the fact and box code is in `<Type>Facts.cs` |
| `src/SplashTheMusical/Diagrams/DiagramDetector.cs` | Usually none. The `switch` detects every type already | Change it only to fix a detection `DetectionTests` shows wrong for your type |
| `tests/SplashTheMusical.Conformance/OverlapLint.cs` | The type's row of `Roles`, if wrong | Only your row |
| `tests/SplashTheMusical.Benchmarks/StmBenchmarks.cs` | None | `StmBenchmarks.<Type>.cs` implements `Add<Type>` with the type's folder |
| `tests/SplashTheMusical.Tests/Generation/DocumentGenerators.cs` | None | `DocumentGenerators.<Type>.cs` implements `Add<Type>` |
| `tests/SplashTheMusical.Tests/CancellationTests.cs` | None | `CancellationTests.<Type>.cs` implements `Add<Type>` with a small source of the type |
| `tests/SplashTheMusical.Tests/Looks/LookCases.cs` | None | `LookCases.<Type>.cs` implements `Add<Type>` with the type's look case |
| `tests/SplashTheMusical.Tests/Looks/TestLook.cs` | None | `TestLook.<Type>.cs` implements `Add<Type>ThemeVariables`, only when the type has fixed colours |
| `tests/SplashTheMusical.Tests/Looks/LookOptionsTests.cs` | None, unless the type's layout calls `FlowchartLabelSeparation.Apply` | Only its diagram type in `SeparatedTypes`, and its layout in `Root` |
| `tools/flutter-svg-probe/cases/<type>.txt` | One file per type | `corpus.sh --write-list <attribute-svg-folder> corpus <type>` writes only the type's file |
| `tools/oracle/extract.mjs`, `tools/oracle/README.md` | The type's extractor and rows, if wrong | Only your function and rows. A shared helper is its own pull request |
| `src/SplashTheMusical/Rendering/SvgValues.cs` | An element or attribute the renderer needs | Only what the renderer writes |
| `THIRD-PARTY-NOTICES.md` | A notice for ported code | One section, appended. `.gitattributes` merges it with `union` |
| `corpus/l4/<type>.txt` | Generated, one file per type and no totals | Commit only your type's file. `mise run raster` |
| `docs/api/SplashTheMusical.txt` | Generated | `mise run api` after rebasing |
| `docs/benchmarks/stm.md` | Generated, the whole file per run | The `benchmarks` artifact of CI's run after rebasing, with `mermaider-baseline.md` of the same run |
| `AGENTS.md` | Only a rule other work must follow | One paragraph |

Changing shared code, such as the shape library, the parsing helpers, `SvgWriter` or `SplashTheMusical.Layout`, is a
step of its own, merged before the type that needs it, so two types do not change it differently at once.

## What the flowchart work changed in the design

The plan now says each of these. They are listed here so a type issue does not follow the old text.

- **Layout engine.** Flowchart picks its engine from `layout` through `GraphLayoutChoice`: the layered engine for
  `elk`, the default, and the dagre port for `dagre`. The oracle renders the dagre types a second time with
  `layout: dagre` to record dagre's inputs and outputs.
- **Layout step.** A registered `ILayoutEngine` that answers to `layout` comes before the built-in engines, and
  `FlowchartElk.LayOutWith` lays out and draws with it for the five graph types.
- **Ids.** The parser interns ids, so each distinct id allocates one string, but the model stores ids as strings so
  user code can build documents. Layout data is built from the model.
- **Comments.** The model keeps no comment but an annotation, `%% @word value`. The writer's canonical form has no other.
- **Lookahead.** The lexer lexes the whole input first. The parser looks two tokens ahead in a few rules and moves
  back over tokens it has only looked at, never re-lexing and never undoing model state.
- **Static tables.** Tables are `FrozenSet` and `FrozenDictionary` values built once per process. Only the generated
  font tables are `ReadOnlySpan<byte>` data.
- **Stylesheets.** The part of the stylesheet that depends on the config alone is kept by `MermaidStyles` per
  `MermaidStyleKey`, and the diagram's classes and element rules are added per render. Source styles are rules on
  `stm-style-N` classes, because `SvgWriter` writes no `style` attribute.
- **L4.** The ledger holds L0 to L3. L4 outcomes are committed in `corpus/l4/<type>.txt`.
- **Budget.** `BudgetTests` and CI's `budget` job gate parse and render time and allocation against Mermaider, and the
  attribute output against the stylesheet output. Layout and write are measured only.
- **Generation tests.** One round trip test covers every module, comparing facts, boxes and SVG rather than a model
  dump of each type. The property tests need a generator per type, and the oracle round trip runs in the `oracle-roundtrip` job.
