# Site

The documentation site, built with VitePress and published to GitHub Pages by `.github/workflows/site.yml`.

```bash
mise run site-dev        # serve the site at http://localhost:5173/SplashTheMusical/
mise run site-build      # build it into site/.vitepress/dist
mise run site-playground # publish STM for the browser into site/public/playground
mise run site-viewer     # build splash-the-musical and splash-the-musical-viewer for the live diagrams
mise run site-snapshot   # add a snapshot of the local L4 rasters to site/public/data
```

`scripts/prepare.mjs` writes `parity.md` before each build. `tools/site/parity.mjs` builds it from the README and the
per-type reports `mise run parity` writes to `.artifacts/parity`, and adds their rows up in a totals row. No committed
file holds the reports. `mise run site-build` and `mise run site-dev` run `mise run parity` when the folder is missing,
so run it again after a change to see the current rates, and the site workflow runs it before each build. The compare section has one page per file of `corpus/l4`.

## Language tabs

An example that STM has in C#, TypeScript and Dart is a `::: code-group` with one block per language, titled `C#`,
`TypeScript` and `Dart` in that order, as `guide/getting-started.md` writes them:

````md
::: code-group

```csharp [C#]
string svg = Mermaid.Default.RenderSvg(source);
```

```ts [TypeScript]
import { renderSvg } from 'splash-the-musical';

const svg = renderSvg(source);
```

:::
````

A language without the feature has no block, and a section that is one language's only, such as dependency injection
in C#, says so in its text. `theme/code-groups.js` holds every group of the site on the language the reader picked
last. A click on a tab titled `C#`, `TypeScript` or `Dart` stores the title in localStorage under
`stm-code-language` and switches every group of the page. Each page applies the choice when its content mounts, on the
first load and after each client-side route change, and a group without that language stays on its first tab. A group
of other titles, such as package managers, behaves as VitePress's own. `theme/code-groups.css` frames a group's tabs
and block as one, and `tools/site/code-groups.test.mjs` tests the script against a stub of the markup.

## Samples

Every C#, TypeScript and Dart block of a Markdown file under `site/` is compiled, so CI fails on a sample that does not
compile. The failure names the page, the line and the compiler's message.

A word after the language in the fence, separated by a space, changes how a block is compiled. It works the same in
all three languages:

| Fence | The block |
|---|---|
| ` ```csharp continues ` | Joins the sample of the block of its language before it on the page, so it uses that block's imports, names and types. |
| ` ```csharp no-compile ` | Is not compiled. Keep it for a fragment that cannot be a program, and say on the page why. |

VitePress drops a word after a space, so the page shows the block as plain code. Write no word after a colon, such as
`csharp:no-compile`, which VitePress takes as the name of an unknown language. A title in brackets, such as `[C#]`,
and a highlight in braces are not words.

### C#

`SiteSampleTests` in `tests/SplashTheMusical.Tests/Site` compiles every `csharp` block against the built assemblies.

A block compiles as the top-level statements of a program, after its own `using` directives. It may use the namespaces
of a .NET 10 web app's implicit usings without a `using`, such as `System.Linq` and
`Microsoft.Extensions.DependencyInjection`, and the namespace `SplashTheMusical`. It may also use `source`, a Mermaid
source string, and `services`, the app's `IServiceCollection`. `SiteSamples.Prelude` declares them.

### TypeScript and Dart

`tools/site/samples.mjs` checks every `ts` block with `tsc` against the tarball of `splash-the-musical` in
`.artifacts/transpiled/npm`, and every `dart` block with `dart analyze` against the package in
`.artifacts/transpiled/pub`. `mise run site-samples` runs it, and runs `mise run transpiled` first when the packages are
missing. The site workflow runs it after `transpiled.sh`. It works in `.artifacts/site-samples`.

A `ts` block is an ES module of its own under `strict`, with the DOM's types and node's. It imports what it uses from
`splash-the-musical`, and may use `source`, a Mermaid source string, without declaring it. A `dart` block is a library
of its own, so it imports `package:splash_the_musical/splash_the_musical.dart` and puts its statements in a function,
such as `main`. It may use `source` too. A continued Dart block's leading imports join those of the blocks before it.
`dart analyze` fails a block on an error or a warning, not on an info.

The check is a node script rather than a test beside `SiteSampleTests`, because it needs node, `tsc`, Dart and the
packages of `transpiled.sh`, which the site workflow builds and the .NET test jobs do not.
`tools/site/samples.test.mjs` tests its reading of the fences and of the compilers' output, and checks one sample of
each language against the packages when `.artifacts/transpiled` holds them.

## Playground

`playground.md` compares Mermaid diagrams in STM and mermaid.js, and draws a source of a type of STM's own, such as a
mockup, an AsyncAPI document, a GraphQL schema, a `.proto` file, an XML Schema or a SQL file, in STM alone. `isStmSource` of
`theme/playground-source.js` knows those types by their keyword or first key. STM runs in the browser:
`wasm/SplashTheMusical.Playground.csproj` is a `browser-wasm` project that exports `Playground.Render` to JavaScript,
and `scripts/playground.mjs` publishes it and copies its `_framework` folder to `public/playground`, which git ignores.
`mise run site-build` and the site workflow run the script before each build, and `mise run site-dev` runs it when the
folder is missing. The project needs no workload.

`public/playground/worker.js` loads STM in a worker, so a long render does not block the page, and the page stops a
render that takes over 10 seconds and starts the worker again. The publish script versions the worker and its .NET
loader together, and VitePress embeds that worker's URL in `Playground.vue`.

The page's `Mermaid`, `Playground.Stm` of `wasm/Program.cs`, has every module of `SchemaModules.All`, so a type added
there draws in the playground with no more code than its keyword in `isStmSource`. No other page loads that assembly.

A click or Enter on a row, a crumb, a filter or an arrow of a diagram drawn one level at a time opens that level. In the
outline of a data document a row with the mark `+` opens in place and one with `–` closes, without a motion.
`Playground.Render` takes the id of the part, and `wasm/PlaygroundLevel.cs` gives the move with `DrillState` of
`src/SplashTheMusical.Viewer`, as the viewers do. The result's `parts` are the ids that a click moves by, which
`PlaygroundSvg.vue` makes buttons. An animation has none, because its steps move through the levels.
`PlaygroundLevelTests` in `tests/SplashTheMusical.Tests/Site` tests the moves.

The examples are the files of `theme/examples`, which `theme/playground-examples.js` imports as raw text and names in
order. Its `examples` are the row of buttons above the editor, and its `presets` are the rows under it that
`PlaygroundPresets.vue` draws: per preset its name, the viewer's question and an example per diagram type. A preset
example's front matter starts with a comment that says in one line what the preset plays on that type.
`PlaygroundExampleTests` in `tests/SplashTheMusical.Tests/Site` fails when STM gives an example a diagnostic or an
animation problem, when an animation block draws nothing, when a preset example has no comment, and when the list and
the folder name different files.
`PlaygroundSvg.vue` shows each drawing in a shadow root and sizes it from its `viewBox`, so the two renderers' ids and
stylesheets stay apart and drawings of one `viewBox` cover each other in the overlay.

mermaid.js is the `mermaid` package of `package.json`, pinned to the oracle's version. `tools/site/playground.test.mjs`
fails when the two differ, and `tools/upstream/bump.sh` moves both. The script also copies the oracle's Liberation Sans
to `public/playground/fonts`. The page loads it and draws both renderers' text in it, as the oracle's page does,
because STM's width tables are that font's.

The page's address holds the source: `#z=` is the source deflated and base64url encoded, `#s=` is it without
compression, and `#case=<hash>` reads a source of the comparison data, which a comparison case's "Open in the
playground" button links to. "Report a difference" opens the comparison issue form with the case `playground`, which
`tools/site/label-issue.mjs` gives no type label because it names no corpus case.

"Download animated PNG" shows for an animated source and writes the animation as an APNG that loops. The worker's
`Playground.Frames` gives `FrameAt` 20 times a second and at the end of the cycle. `theme/animation/animated-png.js`
draws each still on a canvas, with the fonts inlined because an SVG drawn as an image cannot use the page's, and
`theme/animation/apng.js` writes the PNG with no dependency. The final state is the default image outside the
animation, so a viewer that does not play APNG shows the whole diagram. Each frame is cut to where it differs from the
one before, and the final state shows for `hold` before the next loop. An APNG loops from its first frame, so the intro plays
again each time. `tools/site/apng.test.mjs` reads the writer's chunks back.

## Live diagrams

The home page, the looks guide and the animation guide draw each diagram live with `<stm-diagram>`, the custom element
of the npm package `splash-the-musical-viewer` in `viewers/web`, which draws a source in a Worker with the npm package
`splash-the-musical`. `mise run site-viewer` builds both: `mise run transpiled` writes `splash-the-musical`, and
`viewers/web/build.sh` builds the viewer over it into `.artifacts/viewer-web/package`, with `splash-the-musical`
installed in its `node_modules`. The Vite config of `.vitepress/config.mjs` resolves `splash-the-musical-viewer` to
that build, so `package.json` and its lock name neither package. `mise run site-build` and the site workflow build them
before each build, and `mise run site-dev` builds them when the folder is missing, so run `mise run site-viewer` again
after a change to STM or the viewer. The site workflow needs Dart for it, because `transpiled.sh` checks the pub
packages too.

`theme/StmDiagram.vue` is the element in a page. VitePress renders pages on the server, so it imports the package when
it mounts in the browser. Every element draws with one `StmRenderer` of the site's worker, `theme/stm-worker.js`,
which serves the core's diagram types, the mockup type, StmLook's ten looks and the site's two of
`theme/site-looks.json`: `splash`, the home page's colours on StmLook.Neon's design, and `splash-light`, VitePress's
light colours and brand indigo on StmLook.Calm's. An element without a `look` draws in `splash` on a dark page and in
`splash-light` on a light one, and follows the `dark` class VitePress toggles on `<html>`. The look
`mermaid` draws mermaid.js's own. The wrapper paints the look's background behind the drawing, from `site-looks.json` or
`theme/looks.js`, and gives the element's shadow root the playground's Liberation Sans. Without a `height`, the frame
takes the drawing's aspect between a least and a greatest height. The reader pans, zooms and fits each drawing, as
`viewers/web/README.md` says.

The sources are `public/animation/<name>.mmd`, the animation guide's examples, and the files of `theme/diagrams`, the
home page's and the looks guide's. `SiteDiagramTests` in `tests/SplashTheMusical.Tests/Site` fails when STM gives one a
diagnostic or an animation problem, when a page's `<AnimatedDiagram name>` names no file and when a file is on no page,
and when `theme/looks.js` and `StmLook.All` differ. It also makes each look of `site-looks.json` with `ToLook`, as the
worker does, draws the release pipeline in it, and fails on a text colour under a contrast of 4.5 to 1 with its fill.

## Animated diagrams

`guide/animation.md` shows animated diagrams with a control bar. `AnimatedDiagram.vue` draws one example live, and
`AnimationBar.vue` is the bar, which the playground also puts under STM's drawing of an animated source. Each example
plays when it comes into view.

Under a `<stm-diagram>`, the bar drives the element's `controller` and follows its `stm-animationchange` event through
`theme/animation/element.js`. Under the playground's SVG, it drives the SVG through `theme/animation/controller.js`, a
module without Vue or any other dependency, so a viewer in another framework can copy it. It reads the `metadata`
element of STM's stylesheet output and plays, pauses, seeks and steps the SVG's animations through the Web Animations
API, as `docs/animation.md` sets out. The bar shows "Step n of m" and the step's caption, and for an animation of one
step, such as a `point` or a `flow`, the caption alone without Previous and Next.
`tools/site/animation.test.mjs` tests the controller against a stub of that API over
`tools/site/fixtures/flowchart-steps.svg`, which `mise run site-animation` writes from the guide's `flowchart-steps`
example with `stm render`, and `mise run site-test` runs it.

## Comparison data

The comparison section reads the data `tools/site/snapshot.mjs` writes. The site workflow keeps it in the ref
`refs/site-data`, which is not a branch, so a clone of the repository does not fetch it. On each push to main, CI's
`gate` job writes the label report, `stm/labels.json`, with STM's SVGs, and its `l4` job uploads the rasters, scores
and label report as the `comparison` artifact. When the `l4` job ends, CI's `site` job starts the site workflow, which
does not wait for CI's other macOS jobs. The site workflow adds the artifact to the data as a snapshot, pushes the ref,
copies the data to `public/data` and deploys the site. CI runs on main can end out of order, so the workflow builds the
site from main's latest commit and leaves out a snapshot of a commit older than the newest one. Locally,
`mise run label-report` writes the label report that `mise run site-snapshot` reads.

| File | Holds |
|---|---|
| `snapshots.json` | One entry per snapshot: its id, commit, date, mermaid.js version and per type the outcome counts and mean score |
| `history/<type>.json` | The threshold and report-only flag of the type, and per case its entries. A case gets an entry when its images, source, score, worst region, label differences or outcome change |
| `images/<hh>/<sha256>.png` | Each raster once, by the SHA-256 of its bytes |
| `sources/<hh>/<sha256>.txt` | Each case source once, by the SHA-256 of its bytes |
| `issues.json` | The open comparison issues per case, each with its number and its title, written at deploy time |

An entry holds `snapshot`, `outcome`, `score`, `worst`, `region`, `oracle`, `stm` and `source`, the last three as
hashes. `score` is the similarity, which decides the outcome. `worst` is the similarity of the least similar 32 by 32
pixel block and `region` that block's `x`, `y` and `side` in raster pixels, which the case page marks on both images when `worst` is under 1.
All three are null when a side drew nothing. An entry of a snapshot taken before the worst region has no `worst` and no
`region`, and the pages then show the similarity alone. A case that leaves the corpus gets one entry with `removed`.

`labels` lists the labels that read differently in STM's facts and mermaid.js's, and is empty when every label matches.
`LabelReport` in `tests/SplashTheMusical.Conformance` takes them from the L1 and L2 differences of the case: its `label`
facts, and for flowchart, state, swimlanes, class and sequence, which have none, the text field of the facts that hold
drawn text, such as a class's `attribute`. Each item has `level`, `fact`, the fact's kind and the fields that name what
the text belongs to, `oracle` and `stm`, each side's text or null when that side has no text to pair with the other's,
and `ledger`, the `category`, `issue` and `comment` of the ledger entry of the case and level, or null. gitGraph's
generated commit ids are left out, because mermaid.js draws random digits there. The case page lists the differences,
and the type page marks the cases that have any and filters for them, whatever their outcome. An entry of a snapshot
taken before the label report has no `labels`, and the pages then say the labels were not compared.

A comparison issue is an open issue with the label `comparison` whose title starts with its case in brackets, such as
`[pie/basic] labels overlap`. "Report a difference" files one, and `.github/workflows/comparison-issue.yml` labels it.
The case page shows each one below its buttons with its number and title, and the type page shows its number on the
case's card. `issues.json` holds open issues only, so an issue leaves the pages with the first deploy after it closes.
