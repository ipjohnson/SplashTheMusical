# Agent configuration

## Project

SplashTheMusical (STM) parses, generates and renders Mermaid diagrams in .NET. The design is
[docs/mermaid-parity-plan.md](docs/mermaid-parity-plan.md). Work on a diagram type follows
[docs/adding-a-diagram-type.md](docs/adding-a-diagram-type.md), its checklist, shared files and definition of done.

## Build and test

`global.json` pins the .NET 10 SDK and selects Microsoft.Testing.Platform for `dotnet test`. `mise install` provides
the SDK and Node 22 for the oracle. The everyday tasks are:

```bash
mise run build    # dotnet build SplashTheMusical.slnx
mise run test     # dotnet test --solution SplashTheMusical.slnx
mise run format   # dotnet format SplashTheMusical.slnx
mise run check    # fail on formatting drift
mise run ci       # what CI runs: build, test and the formatting check
mise run api      # rewrite docs/api/SplashTheMusical.txt after a change to the public API
mise run screenshots <cases>  # mermaid.js and STM side by side as PNGs in .artifacts/screenshots
```

`mise tasks` lists the others with what each does: the oracle, the fixtures of the ported libraries, the raster and
same-picture checks, fuzzing, benchmarks and budgets, the site, and the upstream generators.

Without mise:

```bash
dotnet build SplashTheMusical.slnx
dotnet test
dotnet run --project tests/SplashTheMusical.Tests   # one test project
dotnet publish src/SplashTheMusical.Cli             # native AOT build of the stm command
```

Build output goes to `.artifacts/`.

## Where things are described

| Topic | Document |
|---|---|
| The design, the conformance levels L0 to L4 and the corpus | [docs/mermaid-parity-plan.md](docs/mermaid-parity-plan.md) |
| A new diagram type, its shared files and partial hooks | [docs/adding-a-diagram-type.md](docs/adding-a-diagram-type.md) |
| The mockup diagram type, STM's own, in `src/SplashTheMusical/Mockups` | [docs/mockup.md](docs/mockup.md) |
| The mockup's built-in components, with Material Design 3's names: their props, slots, classes and variants | [docs/mockup-components.md](docs/mockup-components.md) |
| STM's own drawing of Mermaid's types: when to write a Mermaid type and when a figure, the `%% @word` comments, each type's words, the frame and tones shared with `figure`, and the way back to mermaid.js's drawing. The tones, the frame, the reading of the comments, the default look `stm` with `%% @look`, and the layouts of the gantt chart, the sequence diagram, the ER diagram, the XY chart, the user journey and the git graph with their comments and their animations, which every look but `mermaid` draws, and the bars of a treemap with `%% @view bars`, are built | [docs/enhanced-diagrams.md](docs/enhanced-diagrams.md) |
| The diagram type `figure`, STM's own, which explains how something works: its line syntax, its arrangements, its rules, its problems and what is not known yet. A main path, questions over outcomes, tracks on shared stages, lanes on one clock, a map's groups and parts with the steps of its routes, and blocks inside blocks are parsed and drawn. The strip, the panels, the counts and the callouts of lanes are parsed and not drawn yet, and neither are the lines of a map's routes | [docs/figure.md](docs/figure.md) |
| The diagram type `openapi`, STM's own: an OpenAPI spec drawn one level at a time, its levels, its focus and its `openapi` config block | [docs/openapi.md](docs/openapi.md) |
| The diagram type `asyncapi`, STM's own: an AsyncAPI 2.x or 3.x document drawn one level at a time, its levels, its traits and schema formats, and its `asyncapi` config block | [docs/asyncapi.md](docs/asyncapi.md) |
| The diagram type `jsonschema`, STM's own: a JSON Schema drawn one level at a time, how one is known, its rows, its drafts and its references | [docs/json-schema.md](docs/json-schema.md) |
| The diagram type `avro`, STM's own, which a host adds from `SchemaModules`: an Avro schema drawn one level at a time, its names, its defaults and its rows | [docs/avro.md](docs/avro.md) |
| The diagram type `graphql`, STM's own, which a host adds from `SchemaModules`: a GraphQL schema drawn one level at a time, its operations, its extensions, its rows and the names it does not define | [docs/graphql.md](docs/graphql.md) |
| The diagram type `protobuf`, STM's own, which a host adds from `SchemaModules`: a `.proto` file drawn one level at a time, its RPCs, its fields and numbers, its `oneof`s and how a type's name is looked up | [docs/protobuf.md](docs/protobuf.md) |
| The diagram types `xsd` and `wsdl`, STM's own, which a host adds from `SchemaModules`: an XML Schema drawn one level at a time, how often an element occurs, its groups, its extensions and restrictions, and the names of other files. A WSDL 1.1 document, its services, ports, operations and messages, and the schemas they open | [docs/xsd.md](docs/xsd.md) |
| The diagram type `sql`, STM's own, which a host adds from `SchemaModules`: the `CREATE TABLE` statements of a SQL file drawn as an ER diagram, the ends of its lines, and how it reads what four dialects write in different ways | [docs/sql.md](docs/sql.md) |
| Data documents, STM's own type that draws a JSON, YAML or TOML document as an outline whose rows open in place, in `src/SplashTheMusical/Diagrams/Data` | [docs/data-documents.md](docs/data-documents.md) |
| Looks, colour schemes and the attribute output for flutter_svg | [docs/looks-and-svg-writers.md](docs/looks-and-svg-writers.md) |
| The `animation:` block, layers, manifest and stylesheet animation | [docs/animation.md](docs/animation.md) |
| The web viewer `<stm-diagram>`, the Flutter viewer `StmDiagram` and their shared kernel `src/SplashTheMusical.Viewer` | [docs/viewers.md](docs/viewers.md) |
| Buffers, caches, allocations and the benchmark budgets | [docs/render-performance.md](docs/render-performance.md) |
| The ELK seam `IElkLayoutEngine` and mermaid's ELK glue | [docs/elk-layout.md](docs/elk-layout.md) |
| STM's own layout engine, `layout: dread`, and its levels layout `dread.levels`: what it draws, how to pick it, its settings and what it does not do | [docs/death-rattle-dazzle-layout.md](docs/death-rattle-dazzle-layout.md) |
| The engine `layout: dread` picks, on mermaid 13's `layered`: its stages, its rules and their switches, what was measured and what the owner decided | [docs/decisions/dread-on-pele.md](docs/decisions/dread-on-pele.md) |
| The native library with its C interface, and the Python package over it: the options, the errors, the platforms and the wheels | [docs/native-library.md](docs/native-library.md) |
| The PNG package `SplashTheMusical.Raster`: what it draws, its fonts and what it does not draw | [docs/raster.md](docs/raster.md) |
| Moving to another mermaid version | [docs/upstream-updates.md](docs/upstream-updates.md) |
| Where CI's time goes | [docs/ci-speed.md](docs/ci-speed.md) |
| The oracle's outputs and caches | [tools/oracle/README.md](tools/oracle/README.md) |
| The ledgers of known differences | [corpus/ledger/README.md](corpus/ledger/README.md) |
| The documentation site and playground | [site/README.md](site/README.md) |
| The research into what makes one drawing better than another: its corpus, entrants, metrics, faults, pick page and analysis | [research/README.md](research/README.md) |

## Layout

| Project | Purpose |
|---|---|
| `src/SplashTheMusical` | Core: model, parsers, writers, config, themes, renderers, and `Services`, which registers STM in DI. |
| `src/SplashTheMusical.Layout` | Graph layout engines, `IElkLayoutEngine` with its ELK graph in `Elk`, and the box layout `PickwickTriplets`. No reference to the core and no knowledge of Mermaid. |
| `src/SplashTheMusical.Layout.Sugiyama` | The layout `sugiyama`: Mermaider's `Sugiyama` package as an `ILayoutEngine`, a package of its own that references the core. |
| `src/SplashTheMusical.IconPacks` | Icons cut from Material Symbols, SVG Logos and Font Awesome by `mise run icons`, as `BundledIcons`. A package of its own that references the core, and the `stm` command includes it. `tools/packages/transpiled.sh` writes its packs into the npm package `splash-the-musical-icons`, which the npm `stm` draws them from, and into the pub package `splash_the_musical_icons`. |
| `src/SplashTheMusical.Raster` | Draws an SVG of the attribute output as a PNG with SkiaSharp, a package of its own that references the core. |
| `src/SplashTheMusical.Viewer` | The viewer kernel: the camera, the hit index, the animation player's timing, the collapse state and the plan of a collapse's motion that `<stm-diagram>` and `StmDiagram` share, transpiled into the npm and pub packages as the unit `viewer`. It references the core and is not a NuGet package. |
| `src/SplashTheMusical.Commands` | The `stm` command: its usage, options, messages and exit codes over `IStmHost`. InauguralSwim transpiles it, and the npm package `splash-the-musical-cli` runs it over a node host. Not packed to NuGet. |
| `src/SplashTheMusical.Cli` | .NET's host of the `stm` command, with animate and mockup, published with native AOT. |
| `src/SplashTheMusical.Native` | STM as a shared library with the C interface of `bindings/c/stm.h`, published with native AOT. It references the core and is not a NuGet package. |
| `samples/SplashTheMusical.Sample` | A host that registers STM with `Services.AddSplashTheMusical` and the layout `sugiyama`. CI publishes it with native AOT and runs it. |
| `site/wasm` | STM for the browser, which the site's playground page runs in a worker. |
| `bindings/python` | The Python package `splash-the-musical`, whose wheels hold the native library. `mise run python` builds the wheel for this machine and tests it. |
| `viewers/editor-web` | The npm package `splash-the-musical-editor`, a CodeMirror 6 editor of STM source coloured by the viewer kernel's `SourceClassifier`, with lint marks of the diagnostics and a pairing with `<stm-diagram>`. It depends on the npm package of `mise run transpiled`, and `mise run editor-web` builds, measures and tests it. |
| `viewers/flutter` | The pub package `splash_the_musical_viewer`, the Flutter viewer `StmDiagram`, with its example app. It depends on the pub package of `mise run transpiled` by path, and `mise run flutter-viewer` checks it. |
| `tests/SplashTheMusical.Tests` | Unit tests. |
| `tests/SplashTheMusical.Conformance` | The harness that compares STM with the mermaid.js oracle. |
| `tests/SplashTheMusical.Benchmarks` | BenchmarkDotNet. |
| `tools/SplashTheMusical.Upstream` | Generates code: the `MermaidConfig` classes from a mermaid checkout's `config.schema.yaml`, and the font width tables from font files. |
| `tools/oracle` | Node: runs the pinned mermaid.js in headless Chromium and writes the facts STM is compared against. |
| `tools/mermaid-mockup` | The npm package `splash-the-musical-mermaid`, the mockup type for mermaid.js's `registerExternalDiagrams`, over the npm package of `mise run transpiled`. `mise run mermaid-mockup` builds it and holds what the oracle's mermaid.js draws with it to .NET's SVGs. |

## Rules

These come from sections 3 and 6 of the plan. The build and the tests enforce what they can.

- The core's only package dependency is `Microsoft.Extensions.DependencyInjection.Abstractions`, at the lowest
  version that serves `net10.0`. Its one other `PackageReference` is the source-only `InauguralSwim.Annotations` with
  `PrivateAssets="all"`, whose `[DotNetOnly]` keeps .NET-only overloads out of InauguralSwim's targets and which the
  package does not depend on. `ServicesTests` fails on any other `PackageReference` in
  `src/SplashTheMusical/SplashTheMusical.csproj`.
- The layout project does not reference the core. Its `PackageReference`s are the source-only
  `InauguralSwim.Annotations` and `InauguralSwim.Portable`, each with `PrivateAssets="all"`, which its package does not
  depend on. Portable's `JsMath` gives V8's `Math` results. The core, the tests and the benchmarks reach `JsMath`
  through `InternalsVisibleTo`, so no other project references Portable.
- Every project under `src` sets `IsAotCompatible` to `true` through `Directory.Build.props`. Trim, AOT and
  single-file warnings are errors.
- No regex. Parsers lex spans in one pass and do not split the source into line strings.
- No reflection, no `dynamic`, no `Activator` and no runtime code generation.
- No LINQ in the core, the layout project, Sugiyama, `SplashTheMusical.Commands` or the viewer kernel, because
  InauguralSwim transpiles them and refuses it. Each removes the implicit `System.Linq` using, and no source of theirs
  names `System.Linq`. `LinqSubsetTests` fails on one that does.
- No global mutable state. Lookup tables are static read-only data, and diagram modules are listed explicitly.
  A cache object that holds only results of pure functions of immutable inputs, and publishes each entry atomically,
  is one of the two allowed forms of shared mutable state, as `MermaidStyleCache` and `ConfigSite` are. The other is a
  `MermaidBufferPool`, where the buffers that calls reuse live: an explicit object a `Mermaid` is given or makes, and
  `Mermaid.Default` owns a default one. Nothing else in STM keeps buffers between calls. A parser may rent an array
  from `ArrayPool<T>.Shared` for the span of one method, as `PooledList` does, and give it back before it returns.
- Package versions live only in `Directory.Packages.props`. A `PackageReference` never carries a `Version`.
- STM has no ELK engine of its own. The layered engine, ReindeerRenderingKernel (RRK), lives in
  ipjohnson/ReindeerRenderingKernal under ELK's licence, as the owner decided on 2026-12-14. STM reaches ELK only through
  `IElkLayoutEngine` in `src/SplashTheMusical.Layout/Elk`, which a host gives a `Mermaid` or registers in its container.
  Without one, the layouts `elk` and `elk.box` are laid out with STM's own engine of `layout: dread`. A session in this repository
  does not read RRK's source or ELK's source, and no file in it is under ELK's licence. Every package STM publishes is MIT,
  apart from the icons that `SplashTheMusical.IconPacks`, the npm package `splash-the-musical-icons` and the pub package
  `splash_the_musical_icons` hold, which keep their licences, as ipjohnson/SplashTheMusical#873 records.
  `tools/packages/transpiled.sh` has .NET write the packs of both packages from `IconBundle.g.cs` at build time, so the
  icons are committed once.
- Renderers write SVG only through `SvgWriter`, which throws on an element or attribute outside `SvgValues`. A renderer
  that needs a new one adds it to `SvgValues.Elements` or `SvgValues.Attributes`. A value of numbers is an interpolated
  string or an `ISvgValue`, not a string of `JsNumber.ToString`. A test that writes a document goes through
  `tests/SplashTheMusical.Tests/Rendering/SvgDocuments.cs`.
- Stylesheets are built only from the typed rules of `src/SplashTheMusical/Rendering`. `CssDeclaration` refuses a
  property outside its allowlist and a value outside its grammar.
- The core reads XML only with `SvgMarkup`, and uses neither `System.Xml` nor `Uri`. STM never fetches an image.
- A port of a JavaScript library keeps the JavaScript's order of operations, and reproduces its sorts, key order and
  `Math` with `JsSort`, `JsObject` and InauguralSwim.Portable's `JsMath`. A fixture its `mise` task writes from the
  pinned library holds it.
- A file a `mise` task writes, such as `src/SplashTheMusical/Config/Generated`, `docs/api/SplashTheMusical.txt`,
  `corpus/l4` and the test fixtures, changes only by running that task.
- main owns `corpus/l4`. CI's `l4` job fails a pull request only when an L4 case is worse than its committed outcome,
  and a run on main that finds `corpus/l4` stale commits the rewritten files to main itself. A pull request
  may still commit `corpus/l4` from `mise run raster`, and must when it adds cases or accepts a worse outcome.
- Each parser source starts with one `// Upstream grammar: <path in mermaid-js/mermaid>` line per grammar file it
  implements. `GrammarHeaderTests` fails without one.
- A list of known failures, such as `tools/oracle/same-picture-exceptions.txt`, `docs/benchmarks/over-budget.txt` and
  the conformance project's `Fixtures/elk-*.txt`, gives each entry its cause and issue. Its test fails once an entry
  passes, so a fix removes the entry. The `budget` job is the exception: it fails a pull request only on a row over its
  line, and prints the line to set for a row under it.
- A test that holds a layout or render to `ResourceLimits.Default.RenderDeadline` has `[Trait("Category", "Deadline")]`,
  which only Linux CI runs. A test that checks text lifts the deadline.
- The committed benchmark files come from CI, not from a local run: `docs/benchmarks/stm.md` and
  `docs/benchmarks/mermaider-baseline.md` from the `benchmarks` artifact, and the bytes lines of
  `docs/benchmarks/own-budget.txt` from the commit that CI makes on main after a push to main.
  A pull request fails only over its line, so it does not lower a line itself.
- No committed file restates what the corpus and the code show. Reports go to `.artifacts`, and no test holds a count
  of corpus cases.
- A change to `tests/SplashTheMusical.Tests/Fixtures/Animation` or `docs/animation/manifest.schema.json` changes the
  contract AgentDriver builds against, and its pull request says why.
- Raise `VersionPrefix` in `Directory.Build.props` before a release tag, because nuget.org refuses a version it has.

Tests may use reflection to check these rules.

## Conventions

- .NET 10 (`net10.0`), C# latest, nullable enabled, implicit usings, warnings as errors.
- Tabs, Allman braces, file-scoped namespaces and `var`. `.editorconfig` holds the full rules, and `mise run check`
  enforces them.
- `_camelCase` private instance fields, PascalCase static and constant fields.
- In `src/SplashTheMusical` and `src/SplashTheMusical.Layout`, a type that is not public API is a record only when the
  code uses its value equality, its hash, its `ToString`, its `Deconstruct`, or `with` on a class. `with` on a struct
  needs no record, and a test's use alone does not count. Any other type is a plain `class` or `struct`, because the
  members the compiler writes for a record make the assembly larger (#1116). `NonPublicRecordsTests` fails on a
  non-public record that `tests/SplashTheMusical.Tests/Fixtures/non-public-records.txt` does not name with its reason,
  and on an entry whose record is gone. A `record struct` becomes a `struct` and never a `class`. It becomes a
  `readonly struct` where `with` copies it, because InauguralSwim refuses `with` on a mutable struct. A property has
  `init` only where a `with` or an object initializer sets it. The positional record
  `internal sealed record Edge(string Id, int Rank);` becomes:

  ```csharp
  internal sealed class Edge(string id, int rank)
  {
      public string Id { get; } = id;

      public int Rank { get; } = rank;
  }
  ```
- VerificationGlue.Tests for tests, VerificationGlue for assertions and CsCheck for property tests. Both test projects
  reference VerificationGlue.Tests, VerificationGlue and VerificationGlue.Mocks, pinned in `Directory.Packages.props`,
  and their `GlobalUsings.cs` imports `VerificationGlue.Tests`, the fluent checks from `VerificationGlue.Fluent` and
  `Throws`, `ThrowsAsync`, `Single`, `NotNull`, `Fail` and `VerifyEquivalent` from `VerificationGlue.VerifySyntax`. The
  checks take their text, file and line from the compiler, so their messages are the same under JIT and under the
  native AOT that `tests/SplashTheMusical.Conformance` publishes with.
- A test is a `[VerifyTest]` method, and its rows are `[Row]` or `[RowSource]`. A test that must run with no other
  test beside it, such as one that counts allocated bytes, has `[ScheduleGroup("Alone", Exclusive = true,
  MaxParallel = 1)]`. A test that checks only that the code does not throw has `[AllowNoChecks]`. `--filter` selects
  tests with the VSTest syntax, such as `--filter "FullyQualifiedName~SplashTheMusical.Conformance.StmSvgsTests."`.
- Write a check with the call that names the relation, such as `cases.Should().HaveCount(9)`, `width.Should().Be(80)`
  or `svg.Should().Contain(text)`, so the failure shows both values. Use
  `condition.Should().BeTrue()` only where no fluent call fits. A check does not tell the compiler that a value is not
  null, so write `NotNull(value)` where the next lines rely on it. `VerifyEquivalent` compares lists in order and
  refuses a lazy sequence, so compare two collections without order as sets: `VerifyEquivalent(seen.ToHashSet(),
  expected.ToHashSet())`. A check on a list of problems joins them in its reason:
  `problems.Should().BeEmpty($"{string.Join('\n', problems)}")`. Compare lines with `LineAssert.Equal`, whose failure
  names the first differing line with both values. A test with no `await` is a `void` method.
- Code derived from another project is listed in `THIRD-PARTY-NOTICES.md` with its license.
- A pull request that changes what STM draws shows it. `mise run screenshots <cases>` writes mermaid.js's raster and
  STM's side by side to `.artifacts/screenshots/<case>.png` for each named corpus case, passing or not. Add each PNG
  with the driver's `add_figure` tool and paste its `figure:v1` link under the template's Screenshots heading. Pick the
  cases the change affects, and for a change to existing output also run the task on the base branch for a before
  image. A pull request that draws nothing differently says so there.
