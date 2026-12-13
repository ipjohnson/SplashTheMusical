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
| Looks, colour schemes and the attribute output for flutter_svg | [docs/looks-and-svg-writers.md](docs/looks-and-svg-writers.md) |
| The `animation:` block, layers, manifest and stylesheet animation | [docs/animation.md](docs/animation.md) |
| Buffers, caches, allocations and the benchmark budgets | [docs/render-performance.md](docs/render-performance.md) |
| The design of the layered engine | [docs/layered-layout/design.md](docs/layered-layout/design.md) |
| The transpiled subset of C# and its lowerings to TypeScript, Dart and Java | [docs/transpile/subset.md](docs/transpile/subset.md) |
| Porting ELK, its licence and the provenance of the engine | [docs/layered-layout/elk-port.md](docs/layered-layout/elk-port.md) |
| The design of the port of ELK, what ELK runs and its rollout | [docs/layered-layout/elk-port-design.md](docs/layered-layout/elk-port-design.md) |
| Moving to another mermaid version | [docs/upstream-updates.md](docs/upstream-updates.md) |
| Where CI's time goes | [docs/ci-speed.md](docs/ci-speed.md) |
| The oracle's outputs and caches | [tools/oracle/README.md](tools/oracle/README.md) |
| The ledgers of known differences | [corpus/ledger/README.md](corpus/ledger/README.md) |
| The documentation site and playground | [site/README.md](site/README.md) |

## Layout

| Project | Purpose |
|---|---|
| `src/SplashTheMusical` | Core: model, parsers, writers, config, themes, renderers, and `Services`, which registers STM in DI. |
| `src/SplashTheMusical.Common` | Helpers written in the transpiled subset of C#, a package of its own. No reference to any project or package. |
| `src/SplashTheMusical.Layout` | Graph layout engines. No reference to the core and no knowledge of Mermaid. |
| `src/SplashTheMusical.ReindeerRenderingKernel` | The layered layout engine, namespace `SplashTheMusical.Layout.Layered`, a package of its own under ELK's licence `EPL-2.0 OR GPL-3.0-or-later`. References the layout project and `SplashTheMusical.Common`, and not the core. Its folder `Rrk` is the new engine, which the transpiler lowers in place as the unit `rrk`. The other packages are MIT. |
| `src/SplashTheMusical.Layout.Sugiyama` | The layout `sugiyama`: Mermaider's `Sugiyama` package as an `ILayoutEngine`, a package of its own that references the core. |
| `src/SplashTheMusical.Cli` | The `stm` command, published with native AOT. |
| `samples/SplashTheMusical.Sample` | A host that registers STM with `Services.AddSplashTheMusical` and the layout `sugiyama`. CI publishes it with native AOT and runs it. |
| `site/wasm` | STM for the browser, which the site's playground page runs in a worker. |
| `tests/SplashTheMusical.Tests` | Unit tests. |
| `tests/SplashTheMusical.Conformance` | The harness that compares STM with the mermaid.js oracle. |
| `tests/SplashTheMusical.Benchmarks` | BenchmarkDotNet. |
| `tools/SplashTheMusical.Upstream` | Generates code: the `MermaidConfig` classes from a mermaid checkout's `config.schema.yaml`, and the font width tables from font files. |
| `tools/SplashTheMusical.Transpile` | Writes TypeScript, Dart and Java from the C# of the transpiled subset. |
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
- STM ports ELK's layered algorithm, as the owner decided on 2026-12-10. The engine is a derived work of ELK under
  `EPL-2.0 OR GPL-3.0-or-later`, in the project and package `SplashTheMusical.ReindeerRenderingKernel`, which the core references by
  default. [docs/layered-layout/elk-port.md](docs/layered-layout/elk-port.md) holds the rules. A session may read
  ELK's Java source at the version the pinned elkjs is built from, keeps it outside the repository and commits none of
  it. Code written from it lives only in `SplashTheMusical.ReindeerRenderingKernel`, whose every source file carries the SPDX header
  `EPL-2.0 OR GPL-3.0-or-later`. ELK's tests are not ported. The port keeps ELK's order of operations, sorts, random
  numbers and floating point arithmetic. A pull request that changes the engine names the classes of ELK it follows
  and updates the provenance table. The recordings, `ElkLayoutComparer` and the `elk-*.txt` lists stay the measure.
- C# is the one source of the TypeScript, Dart and Java that `tools/SplashTheMusical.Transpile` writes, and it is not
  written slower for a target. [docs/transpile/subset.md](docs/transpile/subset.md) holds the rule: a construct is in
  the subset when that document gives its lowering to each target and the transpiler emits it. `Span` and `stackalloc`
  are in it. `src/SplashTheMusical.Common` is written in the subset, and `TranspileTests` fails on a construct the
  transpiler refuses. STM is three units in every language, `layout`, `rrk` and `stm`, each over the ones it uses, and
  a type's name is its own in all of them. A pull request that widens the subset adds the lowering to the document, the three emitters and
  a sample every target runs.
- Renderers write SVG only through `SvgWriter`, which throws on an element or attribute outside `SvgValues`. A renderer
  that needs a new one adds it to `SvgValues.Elements` or `SvgValues.Attributes`. A value of numbers is an interpolated
  string or an `ISvgValue`, not a string of `JsNumber.ToString`. A test that writes a document goes through
  `tests/SplashTheMusical.Tests/Rendering/SvgDocuments.cs`.
- Stylesheets are built only from the typed rules of `src/SplashTheMusical/Rendering`. `CssDeclaration` refuses a
  property outside its allowlist and a value outside its grammar.
- The core reads XML only with `SvgMarkup`, and uses neither `System.Xml` nor `Uri`. STM never fetches an image.
- A port of a JavaScript library keeps the JavaScript's order of operations, and reproduces its sorts, key order and
  `Math` with `JsSort`, `JsObject` and `JsMath`. A fixture its `mise` task writes from the pinned library holds it.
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
