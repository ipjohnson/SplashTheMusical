# Oracle

The oracle runs the mermaid.js that `package-lock.json` pins in headless Chromium and writes what STM is compared
against. Section 7 of [the parity plan](../../docs/mermaid-parity-plan.md) describes its place in the harness.

## Running it

```bash
mise run oracle                              # cases in tools/oracle/cases, output in .artifacts/oracle
mise run oracle <cases> <facts-dir> <svg-dir>
mise run oracle-test                         # node --test on the oracle's test files
mise run elk-probe <graph file>              # ELK's layout of a graph, as the ELK probe section describes
mise run elk-logs [types]                    # ELK's progress log on every recorded call, as the ELK logs section describes
mise run raster                              # L4: corpus/l4/<type>.txt and .artifacts/raster
mise run screenshots <cases>                 # the named cases side by side in .artifacts/screenshots
```

Both tasks run `npm ci` in `tools/oracle` when `node_modules` is missing. Without mise, run
`node tools/oracle/facts.mjs <cases> <facts-dir> [svg-dir]` after `npm ci`.

The run fails in these cases:

- `node_modules` holds a version of a package in `package.json` other than the one `package-lock.json` pins. Run
  `npm ci` in `tools/oracle`.
- A package in `package.json` asks for a newer Node in its `engines` field. puppeteer 25.17.0 asks for 22.12.0. Under
  Node 22.7.0 a run over `corpus/` stops answering after a few hundred cases, so mise.toml pins Node 22.23.
- A case has a diagram type that `extract.mjs` has no extractor for. Add one.
- mermaid.js takes longer than `ORACLE_CASE_TIMEOUT` milliseconds, a minute when it is not set, on a case. mermaid.js
  loops forever on some sources, such as some state diagrams with a transition from a child state to its composite
  state. The run closes the page, finishes the cases the other pages have started and names the case. Take it out of
  the folder. A facts file records what mermaid.js answers, and a case that never finishes has no answer to record.
- A page fails while it runs a case. The message names the case.

- `mermaid.min.js` does not hold dagre's `layout` function exactly once. The [dagre dumps](#dagre-files) section says
  why the runner looks for it.
- `mermaid.min.js` does not hold mermaid's `elk.layout` call exactly once. The [ELK files](#elk-files) section says why
  the runner looks for it.

The runner reads the cases of the folder and its subfolders. A case in a subfolder, such as `pie/docs-pie-001.mmd`,
gets its facts, boxes, dagre, ELK and SVG files in the same subfolder of the output folders. A case's seed and SVG id come
from its file name alone. `mise run corpus-oracle` runs it on `corpus/` with the facts folder set to `corpus/`, so each
case's files sit beside it.

Facts, boxes, dagre and ELK files whose case is no longer in the cases folder are deleted, as is the dagre or ELK file
of a case that no longer has one. A case that mermaid.js refuses has no boxes file, no dagre file and no ELK file.

Each run writes these files to the facts folder:

| File | Per | Section |
|---|---|---|
| `<name>.facts.txt` | case | [Facts files](#facts-files) |
| `<name>.boxes.txt` | accepted case | [Boxes files](#boxes-files) |
| `<name>.dagre.txt` | accepted flowchart, state, class and ER case | [Dagre files](#dagre-files) |
| `<name>.elk.txt` | accepted case that mermaid.js lays out with ELK | [ELK files](#elk-files) |
| `<name>.swimlane.txt` | accepted case that mermaid.js lays out with the swimlane layout | [Swimlane files](#swimlane-files) |
| `<name>.cose.txt` | accepted case that mermaid.js lays out with cose-bilkent | [cose-bilkent files](#cose-bilkent-files) |
| `themes.txt` | run | [Theme variables](#theme-variables) |
| `config.txt` | run | [Default config](#default-config) |
| `shapes.txt` | run | [Shape table](#shape-table) |
| `styles.txt` | run | [Stylesheets](#stylesheets) |

## Fuzzing

```bash
mise run fuzz-crash [sources] [seed]  # STM alone, output in .artifacts/fuzz/crash
mise run fuzz-diff [seconds] [seed]   # tools/fuzz/differential.sh, output in .artifacts/fuzz/differential
mise run fuzz-add [finds]             # node tools/oracle/add.mjs <find.mmd or folder>
```

The crash fuzzer needs no oracle. It feeds sources mutated from the corpus to STM's parser and renderer under
`ResourceLimits.Default`, and keeps one find per signature: the exception type and the method of the first stack frame
in STM's code, or `deadline` for a source that misses the render deadline on two renders. A find keeps the shortest
source with its signature and the number of sources that hit it, and a type stops at 50 signatures.
`STM_FUZZ_TYPES=usecase mise run fuzz-crash 4568 123` runs one type up to source 4567 of seed 123.
`.github/workflows/fuzz-crash.yml` runs it each night in 8 Linux shards of 1,000,000 sources per type, each with a
seed of its own. No pull request or push runs it. Its last job lists each signature that the open issue
`Crash fuzz finds` does not list yet in a comment there, with the seed, index and source that reproduce it, and fails
the run when it posts one. The workflow's header comment describes its jobs.

The differential fuzzer in `tests/SplashTheMusical.Conformance/Fuzzing` asks `serve.mjs` for the facts of each source
it makes. `serve.mjs` loads mermaid.js once, as `facts.mjs` does, and answers one source per line on stdin with the
lines of its facts file. It records no dagre layout. `differential.sh` clones mermaid at the pinned tag into
`.artifacts/fuzz/mermaid@<version>` for the grammars, unless `STM_FUZZ_MERMAID` names a checkout.

A run writes `report.md`, each minimized find as `finds/<type>/<name>.mmd` and the source it came from as
`original/<type>/<name>.mmd`. `add.mjs` writes a find as `corpus/<type>/fuzz-<name>.mmd` with its facts, boxes and
dagre and ELK files, and skips one whose text is already a case of its type. Fix the difference or
list it in the type's ledger, then run `mise run raster`.

A type keeps at most `STM_FUZZ_MAX_FINDS` finds, 5 when it is not set, and one per `Disagreement.Signature`: the level,
the first kind of fact and, for a fact difference, the first differing field or key, such as `L1 edge field 6`.

`.github/workflows/fuzz-differential.yml` runs the fuzzer nightly on macOS in 5 parallel shards of the types, which
`tools/fuzz/shards.sh` splits from the corpus folders. Each shard runs 1500 seconds per type with a seed of its own and
keeps 25 finds per type. The corpus job merges the shards' finds and reports with `tools/fuzz/merge.sh`. A run with
finds adds them with `tools/fuzz/add-finds.sh`, which also lists each new difference in its ledger under `bug #286` and
rewrites `corpus/l4`, and opens one pull request with them through `tools/fuzz/pull-request.sh`, or adds them to the
open one. A run without finds says so in its summary. The workflow's header comment describes its
jobs and the token it needs, and [corpus/ledger/README.md](../../corpus/ledger/README.md#differential-fuzz-finds) the
triage of the entries.

## What it pins

| Package | Version | Why |
|---|---|---|
| `mermaid` | 12.3.0 | The version STM targets. Its build includes the ELK layouts |
| `@mermaid-js/mermaid-zenuml` | 1.0.1 | ZenUML is an external diagram, registered with `registerExternalDiagrams` |
| `@mermaid-js/layout-tidy-tree` | 1.0.1 | The `tidy-tree` layout, registered with `registerLayoutLoaders` |
| `puppeteer` | 25.17.0 | Headless Chromium |

khroma, the colour library of mermaid's themes, is not named in `package.json`. `colors.mjs` uses the version
`package-lock.json` resolves for mermaid, 2.1.0 at 12.3.0.

To move to another mermaid version, run `mise run upstream-bump <version>`. It installs the version, rewrites every
file that depends on it, and writes the delta report to `.artifacts/upstream/after/upstream-delta.md`.

## Reproducibility

Two runs on the same machine write byte-identical files. `mise run oracle-test` checks this. The page is set up so:

- The time zone is UTC, and `Date` with no arguments and `Date.now()` return 2000-01-01T00:00:00Z.
- `Math.random` is a seeded generator. It is seeded with 0 before mermaid loads and with a hash of the case's name
  before each case, so a case's output does not depend on the cases before it.
- The counters of mermaid's `generateId`, which numbers ids such as a state diagram's last concurrent region, restart
  with each seed. `hookGenerateId` in `dumps.mjs` exposes them.
- mermaid's config goes back to the site config before each case. `render` leaves the front matter and directives of
  the case it drew in the config, and `extractFacts` parses each case once with `getDiagramFromText` before it renders
  it, which reads the config as it finds it. Without the reset a gitGraph case after one that sets `mainBranchName`
  starts with that branch instead of `main`. That first parse is under the site config for every case, so a gitGraph
  case that sets `mainBranchName` and checks it out is refused, which `GitDb` in STM reproduces.
- The facts files are the same on one page as on many. Running the corpus with `ORACLE_PAGES=1` and without it checks
  this.
- The page loads from a made-up origin, `http://oracle.invalid`, which serves only `tools/oracle/node_modules` and
  `tools/oracle/fonts`. Every other request is refused, so a run never reaches the network.
- Every text is drawn and measured in the bundled font. The font section below says how.
- Cases run on one page per core, each on the next free page.

## The font

`fonts/` holds Liberation Sans 2.1.5 in its four faces: regular, bold, italic and bold italic. It is under the SIL Open
Font License 1.1, in `fonts/LICENSE`. Its widths match Arial's, and Arial is in mermaid's default font list. STM's width
table for the harness is generated from the same files, so text width is not a source of difference in box comparisons.

`fonts/` also holds Liberation Mono 2.1.5 in the same four faces, under the same license. STM measures `monospace` with
it. Only the mockup oracle, `mockup.mjs`, loads it, for a mockup's `--mono`. The pages of mermaid's diagrams and of L4
do not, and draw every element in Liberation Sans as below.

The page loads the four faces before mermaid loads, so the first case is measured in them too. A page style sets
`font-family: "Liberation Sans" !important` on every element. That covers mermaid's per-diagram font settings and
generic families such as `sans-serif`. A canvas ignores CSS, so the faces are also registered as `Helvetica` and
`Verdana`, the families ZenUML's canvas measurement asks for. Chromium never synthesizes bold or italic, because every
face is bundled.

A glyph the font lacks, such as a CJK letter or an emoji, is drawn in a system font. The `font` lines of the boxes
file show when that happens.

## The cases

`cases/` holds one case per diagram id of mermaid 12.3.0 and ZenUML, named after the id. It also holds
`mindmap-tidy-tree.mmd`, which uses the `tidy-tree` layout, and `refused.mmd`, which mermaid.js refuses. These cases
test the runner. The corpus STM is measured on is a separate folder, [`corpus/`](../../corpus/README.md).

## Facts files

The runner writes `<name>.facts.txt` per case. A facts file is UTF-8 with LF line endings. It starts with three
comment lines:

```
# mermaid.js facts. Refresh with: mise run oracle
# mermaid 12.3.0
# source 0f3a9c1d2b4e5f60
```

`source` is the first 16 hex digits of the SHA-256 of the case's text with CRLF folded to LF. A consumer compares it
with its own hash to spot a facts file that is older than its case.

The next line is `accept\tyes` or `accept\tno`.

When mermaid.js refuses the source, one more line follows: `# error ` and the first line of the error message.

When it accepts the source, every following line is a fact. A fact is a kind and its fields, separated by tabs.
Trailing empty fields are dropped. Whitespace inside a field is folded to one space. Numbers are rounded to 3 decimals
and written in their shortest form. The lines are sorted by UTF-16 code unit, so a fact's position carries no meaning.
Where order matters, the fact holds an index.

Every accepted case has these facts:

| Fact | Fields | Source |
|---|---|---|
| `type` | the diagram id mermaid's detector chose | Model |
| `drawn` | `yes` when the SVG shows a shape or a non-empty text with a size, outside `defs` and markers, else `no` | DOM |

A case with front matter or directives also has these facts:

| Fact | Fields | Source |
|---|---|---|
| `preamble-title` | the front matter title | `preprocessDiagram` |
| `preamble-config` | path, value | `preprocessDiagram` |

`preamble-config` holds the config of the front matter and the `init` and `wrap` directives, merged as mermaid.js merges
them before it applies the config. Its paths and values are written as in [`config.txt`](#theme-variables). The runner
reads both from mermaid's `preprocessDiagram`, which no public function returns. `hookPreprocess` in `dumps.mjs` sets it
on `globalThis` when it loads `mermaid.min.js`, and fails when it does not find the function exactly once.

Every accepted case also has `config` facts, with fields path and value, for the config mermaid.js drew it with. That is
the default config, then the runner's `initialize` options, then the front matter and directives, with mermaid's
sanitizing, locked keys and per-diagram `theme`, `look` and `layout`. A fact is written for each path whose value
differs from `getSiteConfig()`, and with the value `missing` for a site config path the drawn config lacks.
`themeVariables` are left out, because the theme computes them. render() clears the diagram's config scope before it
returns, so the runner reads `getConfig()` inside it: `hookAddDirective` in `dumps.mjs` adds a call to the page at the
end of mermaid's `addDirective`, and fails when it does not find the function exactly once.

A case whose `preamble-config` sets `themeVariables` also has `theme-variable` facts, with fields path and value, for
every path of the drawn config's `themeVariables`. Its paths and values are written as in
[`themes.txt`](#theme-variables). They are the theme's computed variables when the case sets or resolves a theme other
than the site config's, and otherwise the site config's variables with the case's merged over them.

Most types also have `label` facts. A `label` fact names a label from the model that the DOM shows. A label counts as
shown when its letters and digits, case-folded, occur in the drawn text joined the same way. Longer labels are matched
first, and each match is used once, so two equal labels need two drawn copies.

Node shapes are written in mermaid's short shape names, such as `rect`, `rounded`, `diam`, `cyl` and `fr-rect`. The
runner reads the table from `shapesDefs` in mermaid's dist and maps each alias and internal name to its short name.

Arrow ends are written as `none`, `arrow`, `circle`, `cross`, `triangle`, `diamond`, `diamond-filled` or `lollipop`.

The facts of each type follow. "Model" means the field comes from the diagram's db. "DOM" means it comes from the
rendered SVG. The comment above each extractor in `extract.mjs` says the same.

| Type | Facts | Source |
|---|---|---|
| `flowchart-v2`, `flowchart-elk`, `swimlane` | `node` id, label, shape. `group` id, label, member ids. `edge` start, end, start end, end end, line (`solid`, `dotted`, `thick`, `invisible`), label. `icon` id, name. `image` id, url. The [edge animations](#edge-animation-facts) | Model for ids, shapes, members, ends and lines. DOM for labels, the icons a label draws and the animations |
| `stateDiagram` | `node` id, label, shape. `group` id, label, members. `note` state, text. `edge` start, end, start end, end end, `solid`, label. Start and end states are `[*]start@<parent>` and `[*]end@<parent>` | Model for structure. DOM for labels |
| `classDiagram` | `class` id, label. `annotation`, `attribute`, `method` class, text. `namespace` id, members. `note` class, text. `relation` start, end, start end, end end, line, label, start cardinality, end cardinality | Model for structure, notes and cardinalities. DOM for class texts and relation labels |
| `sequence` | `actor` id, label, type. `box` name, members. `message` from, to, line, head, text. `note` placement, actors, text. `block` kind, text. `divider` text. `actor-rect` name, position (`actor-top`, `actor-bottom`, or `stacked` for a collections' second rect), for each `rect` with a `name` | Model. DOM for `actor-rect` |
| `er` | `entity` id, display name. `attribute` entity, type, name, keys, comment. `relation` a, b, cardinality at a, cardinality at b, `identifying` or `non-identifying`, label | Model |
| `pie` | `title`. `showdata` `yes`. `slice` label, value | Model |
| `quadrantChart` | `title`. `quadrant` number, text. `axis` side, text. `point` label, x, y, as fractions of the chart | Model |
| `timeline` | `title`. `section` name. `period` section, text. `event` period, text | Model |
| `gitGraph` | `branch` name. `commit` index, branch, kind, tags, merged branch, given id | Model |
| `radar` | `title`. `axis` label. `curve` label, values | Model |
| `railroad`, `railroadEbnf`, `railroadAbnf`, `railroadPeg` | `title`. `rule` name, expression: `"t"`, `<n>`, `?s?`, `(a b)`, `(a \| b)`, `[a]`, `{a}min..max` | Model |
| `wardley` | `title`, `size`, `stage`, `boundaries`, `node`, `link`, `trend`, `pipeline`, `note`, `annotation`, `annotations`, `accelerator`, `deaccelerator` | Model |
| `zenuml` | `title`. `participant` index, id, label. `icon` id. `group` name, members. `message` kind, from, to, text. `fragment` kind, condition. `section` kind, label. `comment`, `divider` text | DOM. The plugin's db is empty |
| `treemap` | `node` path, leaf value | Model |
| `venn` | `set` and `union` sets, label, size | Model |
| `mindmap` | `node` path, shape. `icon` path, name | Model |
| `gantt` | `title`. `section` name. `task` section, name, given id, start, end, tags. Times are UTC wall-clock times | Model |
| `journey` | `title`. `section` name. `task` section, name, score, people | Model |
| `c4` | `title`. `element` alias, type, `external` or `internal`, label, technology, description, boundary. `boundary` alias, type, label, parent. `rel` from, to, `one` or `both`, label, technology | Model |
| `sankey` | `flow` source, target, value | Model |
| `xychart` | `title`. `orientation` `horizontal`. `x-axis` title, categories. `y-axis` title. `series` kind, values | Model |
| `requirement` | `requirement` name, kind, id, text, risk, verification. `element` name, type, document. `relation` source, target, type | Model |
| `packet` | `title`. `field` first bit, last bit, label | Model |
| `kanban` | `column` id, label. `card` column, id, label, assignee, ticket, priority | Model |
| `architecture` | `group` id, title, parent. `service` id, title, parent. `junction` id, parent. `icon` id, name. `icon-text` id, text. `edge` a, a side, b, b side, a end, b end, `group`, title | Model |
| `block` | `block` id, label, shape, columns, parent. `space` parent, columns. `edge` start, end, start end, end end, label. A block without an id is named `anonymous-<n>` | Model |
| `usecase` | `direction`, `actor`, `icon`, `usecase`, `boundary`, `relation`, `note`, `json`, `row` | Model |
| `treeView` | `node` path, `dir` or `file`, description. `icon` path, name | Model |
| `agentflow` | `title`. `direction`. `node` id, label, shape, kind. `flow` id, title, members. `connector` id, title. `edge` start, end, meaning (`sequence`, `reference`, `failure`), label | Model, from the db's semantic model |
| `cynefin` | `title`. `item` domain, index, label. `transition` from, to, label | Model |
| `eventmodeling` | `title`. `lane` index, label, namespace. `frame` index, name, entity type, entity name, lane index, inline data. `relation` source frame, target frame | Model, from the db's state |
| `info` | Only `label`, for the version | Model |
| `ishikawa` | `head` text. `cause` path below the head | Model |

A path joins the names from the root with ` / `.

### Edge animation facts

`edgeAnimations` in `extract.mjs` records mermaid.js's three edge animations from the DOM, for a flowchart, so a
drawing that plays otherwise fails L1. An animation counts only when its name is a `@keyframes` rule of the SVG,
because no other plays.

| Fact | Fields |
|---|---|
| `edge-animation` | edge id, the path's `edge-animation-*` classes |
| `edge-plays` | edge id, and the animation Chromium computes for the path: name, duration, timing function, delay, iteration count, direction |
| `class-plays` | `classDef` name, and the same fields for the first rule that selects `.<name>` and holds an animation |
| `edge-step-dot` | edge id, step, `r`, `fill`, `stroke`, `parked` when its transform is `translate` to the path's start and `scale(0)`, its `animateMotion`'s `begin`, `dur` and `fill`, `on-edge` when the motion path is the edge's `d`, and its `animateTransform`s |
| `edge-step-highlight` | edge id, step, `stroke`, `stroke-width`, `stroke-opacity`, `stroke-linecap`, `fill`, `parked`, `on-edge` when its `d` is the edge's, and its `animateTransform`s |
| `media-rule` | the condition, the selectors without the SVG's id, and the declarations of an `@media` rule that selects a step mark |
| `edge-step-badge` | edge id, step, the circle's `r` and `fill`, the number, the text's `fill`, `font-size`, `text-anchor` and `dominant-baseline`, and `pointer-events` |

A mark follows its edge's path among the path's siblings. The id of a dot's `animateMotion`, which holds the SVG's id,
is written `self` in its own and its highlight's timing. A badge carries only its step, so it is the badge of the edge
of that step whose path passes nearest it. Each badge's circle is a `step-badge` box, so L3 holds its place.

## Boxes files

The runner writes `<name>.boxes.txt` for each accepted case. It has the same header, encoding, field and sorting rules
as a facts file, without the `accept` line:

```
# mermaid.js boxes. Refresh with: mise run oracle
# mermaid 12.3.0
# source 0f3a9c1d2b4e5f60
```

The lines that follow are:

| Line | Fields |
|---|---|
| `canvas` | x, y, width, height of the SVG's viewBox. An SVG without a viewBox, such as `info`'s, gets 0, 0 and its drawn size |
| `font` | a font family Chromium drew the case's text in, and its glyph count, from the DevTools protocol's platform fonts |
| `box` | kind, name, x, y, width, height |

Boxes are in the SVG's user units, the space of the viewBox. A box is the union of the client rects of the elements
that draw it, mapped back through the SVG's screen transform. Transforms count and strokes do not. A straight edge has
a width or a height of 0. An element with no size, such as an empty edge label, has no box.

A box's name is the identifier the facts use for the element: a node id, a path, or a label. Edges and other links
are named `<start> --> <end>`. When a kind uses a name twice, the second box gets ` #2`, the third ` #3`, in the
order the extractor meets them.

| Type | Box kinds and names |
|---|---|
| `flowchart-v2`, `flowchart-elk`, `swimlane` | `node` and `group` by id. `edge`, `edge-label` and `step-badge` by ends |
| `stateDiagram` | `node` and `group` by the names of the facts. `note` by its state. `edge` and `edge-label` by ends |
| `classDiagram` | `class` and `namespace` by id. `note` by its text. `relation` and `relation-label` by ends |
| `sequence` | `actor` and `actor-bottom` by id. `box` by name. `message` and `message-text` by ends. `note` by text. `block` by kind and text |
| `er` | `entity` by key. `relation` and `relation-label` by ends |
| `pie` | `title`. `slice` and `legend` by label |
| `quadrantChart` | `title`. `quadrant` by number. `axis` by side. `point` by label |
| `timeline` | `title`. `section` and `period` by text. `event` by period and text |
| `gitGraph` | `branch` and `branch-label` by name. `commit` and `commit-label` by index. `tag` by commit index and tag |
| `radar` | `title`. `axis` by label. `curve` and `legend` by label |
| `railroad`, `railroadEbnf`, `railroadAbnf`, `railroadPeg` | `title`. `rule` by name. `terminal`, `nonterminal` and `special` by rule and text |
| `wardley` | `title`. `stage` by index. `node` by id. `link` by ends |
| `zenuml` | `title`. `participant` by id. `group` by name. `message` by ends. `fragment` by kind and condition |
| `treemap` | `node` by path |
| `venn` | `set` and `union` by sets |
| `mindmap` | `node` by path. `edge` by the child's path |
| `gantt` | `title`. `section` by name. `task` and `task-text` by section and task |
| `journey` | `title`. `section` by name. `task` and `face` by section and task. `person` by name |
| `c4` | `title`. `element` and `boundary` by alias. `rel-label` by ends |
| `sankey` | `node` by name. `flow` by ends |
| `xychart` | `title`. `plot`. `series` by index. `axis` and `axis-title` by `x` or `y`. `category` by text |
| `requirement` | `requirement` and `element` by name. `relation` and `relation-label` by ends |
| `packet` | `title`. `field` by the first and last bit of each piece on a row |
| `kanban` | `column` and `card` by id |
| `architecture` | `group`, `service` and `junction` by id. `edge` by ends |
| `block` | `block` by the id of the facts, and a block whose id the db generated by its place among the drawn blocks with one, because `render` parses the source into a db with other generated ids. `edge` and `edge-label` by ends |
| `usecase` | `actor`, `usecase`, `boundary` and `json` by id. `note` by target. `relation` and `relation-label` by ends |
| `treeView` | `node` by path |
| `agentflow` | `title`. `node` and `flow` by id. `edge` and `edge-label` by ends |
| `cynefin` | `title`. `domain-label` by domain. `item` by domain and index. `transition` and `transition-label` by ends |
| `eventmodeling` | `title`. `lane` and `frame` by index. `relation` by frame names |
| `info` | `version` |
| `ishikawa` | `head` by text. `cause` by path |

## Dagre files

The runner writes `<name>.dagre.txt` for each accepted case of type `flowchart-v2`, `stateDiagram`, `classDiagram` or
`er`. At 12.3.0 these types default to the ELK layout, so the runner renders each such case a second time with
`layout: dagre` set through `mermaid.initialize`, then initializes mermaid back. Every dagre layout of that render is
recorded, in call order. mermaid's dagre renderer lays out a cluster that it extracts from the graph on its own, before
the graph that holds it, so a case can have several layouts. When the second render throws, as it does for a flowchart
with an `INVALID` edge, the case has no dagre file and the runner prints a `dagre-err` line.

The runner records them through a hook. It finds dagre's `layout(g, opts)` in `mermaid.min.js` by its timing labels,
which minification keeps, and wraps it before the page loads the bundle. The hook reads the graph before and after the
call. The run fails when the function is not found exactly once.

The file has the same header as a facts file, with `# mermaid.js dagre layouts. Refresh with: mise run oracle` as its
first line. Unlike the other files, its lines are not sorted. dagre iterates nodes and edges in the graph's order, and
that order changes its results, so the file keeps it. Fields are separated by tabs and trailing empty fields are
dropped. In ids and names, a backslash, tab, newline and carriage return are written `\\`, `\t`, `\n` and `\r`. Numbers
are written in full, as JavaScript's `String` writes them, so a replay starts from dagre's exact input.

Each layout is a `layout` line followed by its input lines and then its output lines:

| Line | Fields |
|---|---|
| `layout` | the layout's number, from 1 |
| `graph` | rankdir, nodesep, edgesep, ranksep, marginx, marginy, align, acyclicer, ranker |
| `node` | id, parent id or empty for the root, width, height. One per node in the graph's order |
| `edge` | start, end, name, minlen, weight, width, height, labeloffset, labelpos. One per edge in the graph's order |
| `size` | width and height of the laid-out graph |
| `place` | id, x, y, width, height. One per node, in the same order as `node` |
| `route` | start, end, name, label x, label y, points as `x,y` pairs separated by spaces. One per edge, in the same order as `edge` |

The input is what dagre's `buildLayoutGraph` reads from the graph. Keys are lower-cased, a present numeric attribute
goes through `Number`, and a missing one takes dagre's default: nodesep 50, edgesep 20, ranksep 50, rankdir `tb`, node
width and height 0, edge minlen 1, weight 1, width and height 0, labeloffset 10 and labelpos `r`. marginx, marginy,
align, acyclicer and ranker have no default and are empty when missing. A cluster's input width and height are 0,
because dagre sizes it.

The output is what dagre writes back to the graph. Label x and y are empty for an edge dagre gives no label position.

## ELK files

The runner writes `<name>.elk.txt` for each accepted case whose own render calls ELK, which at 12.3.0 is every case of
a type mermaid lays out with its default `elk` layout, such as flowchart, state, class and ER, and any case whose
config asks for an `elk` or `elk.*` layout. A case drawn with `layout: dagre` makes no ELK call and gets no file. The
file records every ELK call of the case's render, in call order. The second render with `layout: dagre` that writes the
dagre file is not recorded.

mermaid's code calls ELK in one place, `graph = await elk.layout(elkGraph)` in `runElkLayout` of
`src/rendering-util/layout-algorithms/elk/render.ts`. The runner finds that call in `mermaid.min.js` by the
`layoutCore` profiler label around it, which minification keeps, and wraps it before the page loads the bundle: the
hook hands the graph to the recorder before the call and the graph ELK returns after it. elkjs itself is run as it is;
no file under `node_modules/elkjs` is read or changed. The run fails when the call is not found exactly once.

The file has the same header as a facts file, with `# mermaid.js ELK layouts. Refresh with: mise run oracle` as its
first line. Its lines are not sorted, and its escapes and numbers are written as in a [dagre file](#dagre-files). A
field that lists ids separates them with spaces and writes a space in an id as `\s`. Points are `x,y` pairs separated
by spaces.

Each call is a `layout` line, the lines of the graph mermaid gives ELK, a `result` line and the lines of the graph ELK
returns. Both graphs are walked in the same order: a node, its options, labels and ports, its children, then the edges
it holds. Only the fields of ELK's JSON graph format are written; the fields mermaid adds to its nodes and edges that
ELK does not read are left out.

| Line | Fields |
|---|---|
| `layout` | the call's number, from 1 |
| `node` | id, parent id or empty for the root, width, height, x, y. A field mermaid does not set is empty |
| `port` | id, node id, width, height, x, y |
| `edge` | id, id of the node whose `edges` holds it, source ids, target ids |
| `label` | owner kind (`node`, `port` or `edge`), owner id, index, text, width, height, x, y |
| `option` | owner kind (`node`, `port`, `edge`, `node-label`, `port-label` or `edge-label`), owner id, label index or empty, key, value. One per key of the owner's `layoutOptions`, in key order. A key whose value is `undefined` is left out, as ELK never sees it |
| `property` | the same fields, for a key of the owner's `properties` |
| `result` | none. The lines after it, up to the next `layout`, are ELK's output |
| `place` | id, parent id or empty for the root, x, y, width, height. x and y are relative to the parent, as ELK gives them |
| `place-port` | id, node id, x, y, width, height |
| `place-label` | owner kind, owner id, index, x, y, width, height |
| `route` | edge id, id of the node whose `edges` holds it, the edge's `container`, junction points |
| `section` | edge id, section id, start point, end point, bend points, incoming shape, outgoing shape, incoming section ids, outgoing section ids. One per section of the `route` before it |

`ElkRecords` in `tests/SplashTheMusical.Conformance` reads the files, and `ElkRecordsTests` reads every committed one.

Like the boxes and dagre files, the committed ELK files come from macOS, because label sizes depend on the fonts
Chromium falls back to. CI's `l4` job fails when a committed file differs from what it writes, and then uploads the
corpus files it rewrote as its `oracle-corpus` artifact, whose files can be committed as they are.

## Swimlane files

The runner writes `<name>.swimlane.txt` for each accepted case whose own render runs mermaid's swimlane layout, which at
12.3.0 is every accepted case of `corpus/swimlanes`. The file records every call of `runSwimlaneLayoutCore` in `src/rendering-util/layout-algorithms/swimlanes/layoutCore.ts`, in call order.

`hookSwimlane` in `dumps.mjs` finds `runSwimlaneLayoutCore` and `postProcessSwimlaneLayout` in `mermaid.min.js` by the
name labels minification keeps, and adds four calls of the recorder: when the core starts, after the LR, RL or BT
transform at the start of post-processing, before the two passes at its end that move the lane title bands off the
routed edges, and when post-processing ends. The run fails when one of them is not found exactly once.

The file has the same header as a facts file, with `# mermaid.js swimlane layouts. Refresh with: mise run oracle` as
its first line. Its lines are not sorted, and its escapes and numbers are written as in a [dagre file](#dagre-files). A
field mermaid leaves undefined is empty. Points are `x,y` pairs separated by spaces.

| Line | Fields |
|---|---|
| `layout` | the call's number, from 1 |
| `option` | name, value. `direction`, `nodeSpacing` and `rankSpacing` of `flowchart`, and `ignoreCrossLaneEdges`, `optimizeRanksByCrossings` and `automaticLaneOrdering` of `swimlane`, as the core reads them |
| `node` | id, parent id, flags (`group`, `edge-label` and `dummy`, separated by commas), width, height, padding, x, y, and the `laneRole`, `laneIndex` and `anchorTo` of its metadata, the last as JSON. One per node of the layout data in its order, after mermaid has added the default lane and the edge label nodes and measured every node |
| `edge` | id, start, end, flags (`layout-only`), the id of its label node |
| `placed` | id, x, y, width, height. One per node after the direction transform |
| `route` | edge id, points. One per edge that is not layout-only, before the title band passes |
| `result` | none. The lines after it, up to the next `layout`, are the output |
| `place` | id, x, y, width, height. One per node when post-processing ends |

`SwimlaneReplayTests` in `tests/SplashTheMusical.Conformance` reads the files, and refuses a node with a lane role or
an anchor, which no mermaid 12.3.0 diagram sets.

## cose-bilkent files

The runner writes `<name>.cose.txt` for each accepted case whose own render runs mermaid's cose-bilkent layout, which
at 12.3.0 is a mindmap without a `layout` of its own. The file records every layout of
`src/rendering-util/layout-algorithms/cose-bilkent`, in call order.

`hookCose` in `dumps.mjs` finds `createCytoscapeInstance`'s `cy.layout(layoutConfig).run()` and
`executeCoseBilkentLayout`'s `Layout completed` message in `mermaid.min.js`, and calls the recorder before and after
the run and with the positioned nodes and edges the layout returns. The run fails when one of them is not found exactly
once. It also adds each copy of layout-base's `RandomSeed` in the bundle to `globalThis.__oracleRandomSeeds`, and the
run fails when it finds none. While the layout runs, the recorder wraps the page's `Math.random` and keeps what it
returns.

The file has the same header as a facts file, with `# mermaid.js cose-bilkent layouts. Refresh with: mise run oracle`
as its first line. Its lines are not sorted, and its escapes and numbers are written as in a
[dagre file](#dagre-files). A field mermaid leaves undefined is empty.

| Line | Fields |
|---|---|
| `layout` | the call's number, from 1 |
| `seed` | `RandomSeed.seed` of each copy of layout-base the page has loaded, separated by spaces |
| `node` | id, the width and height of `layoutDimensions`, the x and y of the node's position, and `parent` for a compound node. One per node in cytoscape's order |
| `edge` | id, source id, target id. One per edge in cytoscape's order |
| `result` | `RandomSeed.seed` of each copy once the layout ends |
| `random` | the numbers `Math.random` returned during the layout, separated by spaces |
| `place` | id, x, y. One per node, as `extractPositionedNodes` gives them |
| `route` | edge id, then the `startX`, `startY`, `midX`, `midY`, `endX` and `endY` of cytoscape's `rscratch`, as `extractPositionedEdges` gives them |

`CoseReplayTests` in `tests/SplashTheMusical.Conformance` lays out each recording with `CoseBilkentLayout` from the
copy of the seed that moved, or the first, and the recorded `Math.random` numbers, and holds every place and route to
it within 0.01. Chromium's `Math.pow` is the platform's `pow`, not Node's fdlibm, so the port's cooling takes
`JsMath.ChromiumPow` there, the correctly rounded power. Apple's `pow`, which the oracle's Chromium calls on macOS, gives
it except on arguments whose power lies very near the middle of two doubles.

## ELK probe

```bash
mise run elk-probe [options] <graph file>   # node tools/oracle/elk-probe.mjs [options] <graph file>
mise run elk-diff [graphs] [seed] [--engine <target>] [--nested <share>]  # the differential run, output in .artifacts/elk-diff
node tools/oracle/elk-probe.mjs --help
```

`elk-probe.mjs` runs the pinned elkjs on any graph and prints its layout, so a session can learn how ELK behaves on a
graph the corpus lacks without reading ELK's source. It imports `elkjs/lib/elk.bundled.js`, the entry mermaid's
`render.ts` imports, calls `layout` once per layout and reads the graph it returns, as the [ELK files](#elk-files)
recorder does in the page. It opens no file under `node_modules/elkjs`. Node prints the line of code that throws an
uncaught exception, so the probe catches every exception of elkjs and prints only the first line of its message.

A graph file holds the input lines of an ELK file: `node`, `port`, `edge`, `label`, `option` and `property`. A
recorded `.elk.txt` file is a graph file as it is. A file without a `layout` line is one layout, and a file without a
root node gets the node `root`. A root that sets no `elk.algorithm` gets the root options mermaid.js gives a flowchart
at default config, which every flowchart recording has, and a root option the file sets replaces mermaid's. Each edge of
such a graph gets the empty label mermaid gives an edge without text, and each edge label gets mermaid's two label
options. Every recording sets `elk.algorithm`, so a recorded graph runs with the options mermaid gave it.

The output is an ELK file with `# ELK probe layouts` as its first line, the elkjs version `package-lock.json` pins, the
graph file and the overrides. For each layout it prints the graph ELK was given and the graph ELK returned, then one
`# layer` line per leaf node with its id, its layer and its position in the layer, read from ELK's coordinates as
`ElkLayoutComparer` reads them. The layer lines are comments, so `ElkRecords` reads the output as it reads a recording.

| Option | What it does |
|---|---|
| `--keep-layers` | Sets `elk.layered.layering.strategy` to `INTERACTIVE`: ELK keeps the layers the input's node coordinates give |
| `--keep-order` | Sets `elk.layered.crossingMinimization.strategy` to `INTERACTIVE`: ELK keeps the order within each layer the coordinates give |
| `--keep-cycles` | Sets `elk.layered.cycleBreaking.strategy` to `INTERACTIVE`: ELK reverses the edges that point against the coordinates |
| `--place-from-result` | Gives each node of a recorded layout the `x` and `y` of its recorded `place` line, so the pins keep ELK's own layers and order |
| `--option <key>=<value>` | Sets a root layout option, after the file's and the pins' |
| `--layout <n>` | Runs only layout `n` of the file |
| `--check` | Prints `# check` after each layout and exits with 1 unless the result lines equal the file's. With no override it compares the input lines too |
| `--log` | Also prints ELK's progress log on each layout as `# ` lines, in the format of the [ELK logs](#elk-logs) section |
| `--serve` | Reads one graph file per line on stdin as base64 of its UTF-8 and answers each with the output lines and a line holding a period, or `# error <message>` and the period. It prints `ready` first |

The pins are set on the root and on every node with children, because ELK refuses a child graph whose stage differs
from the root's. They hold the stages before the one a session probes still: `--keep-layers --keep-order` with
`--place-from-result` on a recording leaves node placement and edge routing to vary with `--option`.

Run with `--check` on each of the 2,304 committed recordings of mermaid 12.3.0, the probe's input and result lines
equal the recorded ones, so elkjs under Node lays out a graph as it does in the page. `elk-probe.test.mjs` checks three
recordings, the pins, the defaults, the help, the errors and the serve mode.

### ELK logs

```bash
mise run elk-logs                 # every type
mise run elk-logs flowchart state # only these types
```

`elk-logs.mjs` lays out every recorded ELK call of the corpus again with elkjs's `{ logging: true }`, and writes ELK's
progress log to `tests/SplashTheMusical.Conformance/Fixtures/elk-logs/<type>.txt`. The run with the log must give the
recorded result, and a call whose log it cannot read fails the task with the case and the reason. `ElkLogs` in
`tests/SplashTheMusical.Conformance` reads the files, and `ElkLogsTests` holds them to the recordings.

ELK's log names a node by the text of its first label, or else by its id after its parents' ids joined with dots, and a
dummy by its type and its index in its layer. So the run gives elkjs a copy of the graph in which each node and port has
a token of its own as its id and as the text of its first label, and the lines name each node by its id again. A node
that mermaid.js gives twice under one id (#347) is two nodes of the copy.

ELK logs three things for mermaid's options. `SortByInputModelProcessor` logs each layer and each node's port list after
it sorts them. It runs on a graph that sets `considerModelOrder.strategy`, which mermaid sets on the root alone.
`BKNodePlacer` logs the size of each of its four layouts, the layouts whose order it checked, the one it chose and the
nodes of its blocks. A separate run logs the classes of its processors. `LayerSweepCrossingMinimizer` logs nothing, so
the order P3 leaves is read from `BKNodePlacer`'s blocks. For the balanced layout they are one list of every node in
layer order, which is P3's order after `InLayerConstraintProcessor`, `LabelDummySwitcher`, `HyperedgeDummyMerger` and a
separate run's greedy switch. A graph that `SortByInputModelProcessor` sorted is split into its layers: a node keeps its
layer after P2, and a dummy's index starts a layer at 0. elkjs fails on a nested graph that sets
`considerModelOrder.strategy`, so a nested graph's order stays one list. The four layouts are then each laid out alone
with `elk.layered.nodePlacement.bk.fixedAlignment` on the root, and their sizes recorded.

The file starts with two comment lines, the command and the elkjs version. Each recorded call is a `case` line when its
case starts, a `layout` line and its log:

| Line | Fields |
|---|---|
| `case` | the case, such as `flowchart/docs-flowchart-007` |
| `layout` | the call's number in the case's `.elk.txt` file |
| `task` | its depth, 0 for `Recursive Graph Layout`, and its name as ELK gives it. Every task of the log, depth first. The lines below belong to the task before them |
| `module` | the slot and the class of a processor, as a separate run logs them |
| `sorted-ports` | the graph, the node, and one field per port: its index, then `>>` or `<<`, the index of the port at the other end and its node when the port has one edge |
| `sorted` | the graph, the layer, and its nodes after `SortByInputModelProcessor` |
| `bk-size` | the graph, a layout (`RIGHTDOWN`, `RIGHTUP`, `LEFTDOWN` or `LEFTUP`) and its size |
| `bk-feasible` | the graph, a layout whose order `BKNodePlacer` checked, and `true` or `false` |
| `bk-chosen` | the graph and the layout `BKNodePlacer` chose |
| `bk-order` | the graph, the layer, and its nodes as `BKNodePlacer` reads them. The layer is empty for a graph without `sorted` lines, whose one line holds every node in layer order |
| `bk-block` | the graph, the block's root and its nodes, for a chosen layout other than `BALANCED` |
| `bk-fixed` | the root graph, a layout and its size when it is computed alone |

A graph is named by the id of the node whose children it holds. A node in a list is its id, escaped as in an ELK file
with `\s` for a space and `\(` for a leading parenthesis, or a dummy written `(<type>)<index>`, such as
`(long_edge)0`, with its index in its layer when ELK logged it. `sorted-ports` lines are logged as each layer is sorted,
so a dummy of a later layer has its index before its layer's sort. Sizes are written as elkjs writes them.

### The differential run

```bash
mise run elk-diff 200 1                          # the dagre port, half the graphs nested
mise run elk-diff 200 1 --engine layered --nested 1   # every stage of the layered engine, every graph nested
mise run elk-diff 200 1 --engine S5 --nested 0   # the engine's S5 on the flat graphs alone
```

`ElkDifferentialTests.RunsWhenAsked` in `tests/SplashTheMusical.Conformance`, which `mise run elk-diff` runs, feeds
seeded random graphs to the probe and to an `ElkDiffTarget`. `ElkDifferential.Generate` makes graph `i` of seed `s` from
`FuzzRandom.For(s, i)`: 2 to 8 nodes of flowchart sizes, up to two more edges than nodes with an occasional self loop
or label, laid out down or right. The probe gives each mermaid's flowchart options.

A share of the graphs, `--nested`, then gets 1 to 3 containers, each in the root or an earlier container, most often the one before it, so up to
three deep. Each container holds a leaf of its own and gets the options mermaid's `buildSubgraphLayoutOptions` gives a
flowchart subgraph: `elk.padding` of 24, `nodeSize.minimum` of its title width and 8 for the seven in eight that paint a
title, and for one in two `elk.direction` and `SEPARATE_CHILDREN`. One end in five of an edge moves to a container
that does not hold the other end, and an edge between leaves of different parents crosses a border. As mermaid's
`configureCrossHierarchyEdges` does, each end of an edge between different parents, and its containers up to the
common one, get `elk.hierarchyHandling` `INCLUDE_CHILDREN`. The nested part is drawn after the flat graph, so a graph
that stays flat is the one the seed gave before nested graphs were added, at every share.

`--engine` names the target. `dagre`, the default, is `DagreOnElkInput`, which lays out the graph ELK was given with
mermaid's dagre options for a flowchart, as `mise run baseline` does, scored with `ElkLayoutComparer`
against ELK's result. Its finds are named by the first measure the port fails: `layers`, `order`, `boxes` or `bends`, or
`error` when the port throws. `layered` is `LayeredEngine.Run`, the port of ELK, scored with
`ElkLayoutComparer.ScoreExact`: its layers and order as the port's are read, and its boxes and bends as "Same numbers",
every box and route point equal to ELK's. Its finds are named by the same four measures and `error`.

The run shrinks a find with `Minimizer.DeltaDebug`: edges, then containers, whose children move to their parent and
whose edges go, then nodes with their edges and the containers they leave empty, then labels, then container
directions, then a right layout to down, while the same measure still fails. A container stays only when the
difference needs it. These variables set the run:

| Variable | Default | What it sets |
|---|---|---|
| `STM_ELK_DIFF_GRAPHS` | none, the test does nothing | Random graphs |
| `STM_ELK_DIFF_SEED` | 1 | The seed |
| `STM_ELK_DIFF_NESTED` | 0.5 | The share of graphs that get containers, `--nested` |
| `STM_ELK_DIFF_ENGINE` | `dagre` | The target, `--engine`: `dagre`, `layered` or a stage |
| `STM_ELK_DIFF_MEASURES` | all of the target's | A comma-separated list of the measures a find may fail |
| `STM_ELK_DIFF_TESTS` | 400 | The most graphs the shrinking of one find lays out |
| `STM_ELK_DIFF_DIR` | `.artifacts/elk-diff` | The folder of the report and the finds |

The run prints each distinct smallest graph and writes `report.md` with the counts of nested graphs, of the finds on
them and of those that shrink to a graph with a container, then the graphs by measure, nested and smallest first, and
each find's smallest graph as `finds/<measure>/<index>.txt`, a graph file of the probe.

## Mockup pages

`mockup.mjs` is the oracle of the diagram type `mockup`, which mermaid.js does not have. It lays out the HTML page STM
writes of each case of `corpus/mockup` in Chromium, in the bundled font, and writes the boxes of the page's elements
and text lines, and Chromium's picture of the page, which `MockupPictureTests` scores STM's raster against.
[corpus/mockup/README.md](../../corpus/mockup/README.md) gives the formats and the tasks that run it.

## Theme variables

`themes.txt` holds the computed variables of each theme in mermaid's themes table: `default`, `base`, `dark`,
`forest`, `neutral`, `neo`, `neo-dark`, `redux`, `redux-dark`, `redux-color` and `redux-dark-color` at 12.3.0. The
runner reads the theme names from `themes_default` in mermaid's dist, or in mermaid 13 from `THEME_NAMES` in
`@mermaid-js/core/dist/theme/registry.js`, initializes mermaid with each theme and reads
`themeVariables` from its site config. That is the theme's `getThemeVariables()` with no overrides.

`themes.txt`, `config.txt`, `shapes.txt` and `styles.txt` each start with two comment lines, such as:

```
# mermaid.js theme variables. Refresh with: mise run oracle
# mermaid 12.3.0
```

The lines that follow are sorted by UTF-16 code unit and their fields are separated by tabs. In `themes.txt` and
`config.txt` a value is JSON, so `"#ECECFF"` is a string and `16` is a number. A key that is present with no value
is written `undefined`, and a number that JSON cannot hold is written `NaN` or `Infinity`. Nested objects and arrays
are flattened into dotted paths, such as `xyChart.plotColorPalette`. An empty one is written `{}` or `[]`. Functions are
left out.

| Line | Fields |
|---|---|
| `theme` | theme, variable path, value |

## Default config

`config.txt` holds `mermaidAPI.defaultConfig`, the config before any `initialize`, directive or front matter. It
includes `themeVariables`, which are the `default` theme's.

| Line | Fields |
|---|---|
| `key` | path, value |
| `name` | a key name of `configKeys` in mermaid's `defaultConfig.ts` |

`configKeys` holds every key name at any depth of the default config, apart from keys whose value is an array. It
includes the theme variables and the function defaults, which `key` lines leave out. `sanitizeDirective` drops a
directive key whose name it does not hold.

## Shape table

`shapes.txt` holds mermaid's table of node shapes. The runner reads it from `shapesDefs` and `undocumentedShapes` in
the unminified ESM build in mermaid's dist. A handler is the name of the shape's drawing function there. mermaid 13 has
no such build. For it, `readShapes` reads `SHAPE_GROUPS` and `UNDOCUMENTED` from
`@mermaid-js/diagram-flowchart/dist/parser/shapes.js`, where each shape's handler is its short name and the name,
semantic name, description and internal aliases are empty.

| Line | Fields |
|---|---|
| `shape` | short name, name, semantic name, description, handler. One per documented shape |
| `alias` | alias, short name |
| `internal-alias` | internal alias, short name |
| `undocumented` | name, handler. The shapes mermaid's diagrams use internally, such as `state`, `classBox` and `erBox` |
| `key` | name, handler. Every name mermaid's shape lookup accepts, built as `generateShapeMap` builds it |

## Stylesheets

`styles.txt` holds the text of the `style` element mermaid writes for a few fixed sources, which `styleCases` in
`dumps.mjs` lists. Each is rendered with the SVG id `styles`. The `theme-<name>` cases are a quadrant chart in each
theme. A quadrant chart has no styles of its own, so its stylesheet is only the rules every diagram shares. The
`classdef-html` and `classdef-svg` cases are a flowchart with `classDef` statements, with HTML labels on and off. Their
values show how Chromium serializes a declaration before stylis compiles it, such as `#f9f` as `rgb(255, 153, 255)`.
The `flowchart-theme-<name>` cases are a flowchart with a subgraph in each theme. The `flowchart-styled` cases set
`style`, `classDef`, `class` and `linkStyle` on nodes, subgraphs and edges, once in the default theme and classic look
and once in the flowchart's own default, the `redux-color` theme and the `neo` look.

| Line | Fields |
|---|---|
| `source` | case, source as a JSON string |
| `class` | case, index, id, styles as JSON, text styles as JSON. One per class the diagram's `getClasses` returns |
| `style` | case, the text of the `style` element |
| `element` | flowchart case, `node`, DOM id without the SVG id, the `style` of its `.label-container`, the `style` of its label group |
| `element` | flowchart case, `cluster`, DOM id without the SVG id, the `style` of its rect, its `data-color-id` |
| `element` | flowchart case, `edge`, id, the `style` of its path, its `marker-start`, its `marker-end` |

## Curves and markers

`corpus/curves.txt` and `corpus/markers.txt` hold the edge paths and edge markers STM's ports in
`src/SplashTheMusical.Layout` must reproduce. `mise run curves` writes both with `curves.mjs`, which runs in Node. It
imports the d3-shape that `package-lock.json` resolves, and the chunk of mermaid's `mermaid.core` dist that defines
`insertEdge` and `insertMarkers`. It calls those two with a selection that records the elements, attributes and styles
they write, so the rounded curve, the marker offsets, the marker ids and the marker definitions come from mermaid's own
code. `CurveTests` and `EdgeMarkerTests` in `tests/SplashTheMusical.Conformance` check every line.

From mermaid 12.4.1 `GridLayoutConfig` declares a `curve` too. `curve-names.mjs` fails unless `FlowchartDiagramConfig`
has exactly one `curve`, every `curve?:` is a union of names, and every other `curve` lists the same names in the same
order. `node tools/oracle/curve-names.mjs <config.type.d.ts>` prints each declaration and the names, and
`curve-names.test.mjs` holds the rules.

`curves.txt` starts with four comment lines, naming mermaid, d3-shape and d3-path. Each line that follows has
tab-separated fields. Points are written as `x,y x,y`, with each number as JavaScript's `String()` writes it.

| Line | Fields |
|---|---|
| `curve-name` | a `curve` value of the config schema, read by `curve-names.mjs` from the `curve?:` type of `FlowchartDiagramConfig` in mermaid's `config.type.d.ts`, in its order |
| `curve` | curve, points, the path. d3-shape's `line()` with that curve, or `insertEdge` with no markers for `rounded`. Empty for no path |
| `edge` | curve, start arrow type, end arrow type, points, the path `insertEdge` draws through the points with no node or cluster to cut them |
| `math` | function, arguments, result. V8's `Math` on seeded inputs, with `-0` for negative zero |
| `marker-offset` | arrow type, `markerOffsets` value |
| `dash-offset` | arrow type, `markerOffsets2` value |

The `math` lines cover the functions the rounded curve and the marker offsets print in full: `acos`, `atan`, `atan2`,
`sin`, `cos` and `hypot`. V8 computes the trigonometric ones with fdlibm, which clang compiles with fused multiply-adds
on arm64, so these lines are those of macOS arm64, where the oracle runs.

`markers.txt` starts with two comment lines. The markers are drawn for the diagram id `ID` and the diagram type `TYPE`,
with the theme variables the neo markers read set to their names in braces, such as `{strokeWidth}`.

| Line | Fields |
|---|---|
| `element` | marker set, depth, tag, then one `name=value` field per attribute and one `style:name=value` field per style, attributes first. Each set's elements are written in the order `insertMarkers` appends them. Tabs, newlines and backslashes in a value are escaped as `\t`, `\n` and `\\` |
| `arrow` | arrow type, look (`classic` or `neo`), the `marker-start` and the `marker-end` `insertEdge` sets for that type at both ends, empty when it sets none |

## Venn layouts

`corpus/venn-layouts.txt` holds the circles and text centres @upsetjs/venn.js gives mermaid's venn renderer, which the
port in `src/SplashTheMusical.Layout/Venn` must reproduce. `mise run venn` writes it with `venn.mjs`, which runs in
Node. It parses each accepted case of `corpus/venn` with mermaid's own parser, in Node with `dompurify` replaced by a
module that returns its input, because DOMPurify needs a DOM and only sanitizes the title. It gives the subsets to
`ensurePairwiseSubsets`, which it reads from the venn chunk of mermaid's `mermaid.core` dist, and computes the width,
height and padding as `vennRenderer.ts` does. The run fails when the chunk no longer holds the renderer lines it
reproduces. It then runs the venn.js that `package-lock.json` resolves twice, as the renderer does: its `VennDiagram`
chart, called with a selection that ignores what it writes, and its `layout()`. The file also holds documents the
corpus lacks, named `extra-`, with four to six sets, sets apart, subsets, a set of size 0 and set names that are array
indexes. venn.js calls `Math.random` to start its constrained MDS layout of four sets or more, so the run replaces it
with mulberry32 from seed 1 for each call of venn.js. mermaid.js leaves it unseeded.

The file starts with four comment lines, naming mermaid, venn.js and the seed. Each line that follows has
tab-separated fields. Numbers are written as JavaScript's `String()` writes them.

| Line | Fields |
|---|---|
| `case` | the case's name |
| `area` | the sets of one entry of the renderer's `renderSets`, as a JSON array, and its size. In the order venn.js is given them |
| `chart` | width, height and padding of the `VennDiagram` call. The circles and texts up to the next `layout` line are its |
| `layout` | width, height and padding of the `layout()` call. The circles and texts up to the next `case` line are its |
| `circle` | the set as a JSON array, x, y and radius. The chart's in the order of the circles object's keys, the layout's in the order its areas first name them |
| `text` | the area's key, its sets joined by commas, as a JSON string, then x, y and `disjoint` when venn.js marks the centre disjoint. The chart's in the order of the text centres object's keys, the layout's in the order of its areas |

## Colour functions

`corpus/colors.txt` holds calls of the khroma functions mermaid's themes call, `adjust`, `darken`, `lighten`, `invert`,
`isDark` and `rgba`, and of mermaid's `mkBorder`, with their results. `mise run colors` writes it with
`colors.mjs`, which runs in Node and imports the khroma that `package-lock.json` resolves for mermaid. `mkBorder` is
copied from mermaid's `src/themes/theme-helpers.js`, because mermaid does not export it. `KhromaTests` in
`tests/SplashTheMusical.Conformance` checks every line against `Khroma` in the core.

The colours are the string literals of mermaid's theme code that khroma parses, edge cases of each format, and seeded
random hex, `rgba()` and `hsl()` colours. The `adjust` channels and the `darken` and `lighten` amounts are the
literal ones of the theme code, read from the unminified ESM build in mermaid's dist, with edge cases. Channels the
theme code computes are left out. The edge colours get every channel and amount, and the other colours a seeded few. A
sample of the `hsl()` and `rgb()` results is fed back in, because the themes pass one call's result to the next.

The file starts with three comment lines, the third naming the khroma version:

```
# khroma colour functions on mermaid's theme colours. Refresh with: mise run colors
# mermaid 12.3.0
# khroma 2.1.0
```

Each line that follows is one call, with tab-separated fields: function, colour, arguments, result. The result is the
string khroma returns, `true` or `false` for `isDark`, or `error: ` and the message of the error khroma throws.

| Function | Arguments |
|---|---|
| `adjust` | The channels, such as `h=-10,l=5`. Empty for `{}` |
| `darken`, `lighten` | The amount, or `undefined` when the call passes none |
| `invert`, `isDark` | Empty |
| `mkBorder` | `true` or `false`, the `darkMode` argument |
| `rgba` | The alpha of `rgba(color, alpha)`. With an empty colour, the numbers of `rgba(r, g, b, a)`, such as `1,2,3` |

## Treemaps

`corpus/treemaps.txt` holds the rectangles d3-hierarchy's `treemap` gives each node of a treemap when it is configured
as mermaid's treemap renderer configures it: the default `treemapSquarify` tiling, a section padding of 35 at the top
and 10 on the other sides, the `treemap.padding` config between siblings, a size of 10 times `nodeWidth` and
`nodeHeight` or 960 by 500, and `round(true)`. `mise run treemaps` writes it with `treemaps.mjs`, which runs in Node. It
reads each source's hierarchy and config from mermaid's own parser and db, through `mermaidAPI.getDiagramFromText`, so
frontmatter and directives apply. It fails when the renderer chunk in mermaid's dist no longer holds the constants and
the `treemap()` call it reproduces. The sources are the accepted cases of `corpus/treemap` and 100 generated ones:
edge cases such as empty sections, zero values, ties, deep nesting and padding wider than a node, and 80 seeded random
trees with random config. `TreemapTests` in `tests/SplashTheMusical.Conformance` holds the port in
`src/SplashTheMusical.Layout/Treemaps` to every rectangle within 0.01.

The file starts with three comment lines, naming mermaid and d3-hierarchy. Each line that follows has tab-separated
fields. Numbers are written as JavaScript's `String()` writes them, and a box as `x0,y0,x1,y1`.

| Line | Fields |
|---|---|
| `treemap` | source name, width, height, the padding between siblings |
| `node` | depth, the value the db gives the node or empty, its index in `descendants()`, its index in `leaves()` or empty, its box with `round(false)`, its box with `round(true)`, its name as a JSON string |

The `node` lines of a treemap follow its `treemap` line in the db's order, depth first, before d3 sorts the children
by value. The first is the root, which mermaid names `""`.

## fcose spectral layouts

`tests/SplashTheMusical.Tests/Fixtures/Fcose/spectral.txt` holds the positions cytoscape-fcose's spectral layout gives
the cytoscape graph mermaid's architecture renderer builds. `mise run fcose-fixture` writes it with
`fcose-fixture.mjs`, which runs in Node. It reads each source's services, junctions, groups, edges and config from
mermaid's own parser and db, so frontmatter and directives apply, and adds them to a headless cytoscape with the style
and the calls of `layoutArchitecture`, which it fails on when mermaid's dist no longer holds them. It takes
`spectralLayout` out of the cytoscape-fcose bundle mermaid imports, and runs it on the options fcose's `Layout` makes
from mermaid's, with `Math.random` set by mermaid's `withSeededRandom` from the case's `seed`. fcose runs the spectral
layout only when `randomize` is true, which mermaid's config leaves false, so the script runs it on every case. The
alignment and relative placement constraints are left out, because the spectral layout does not read them. Node has
no DOM for DOMPurify, so the script lets the titles mermaid sanitizes through unchanged. None of them reaches the graph.

The sources are the accepted cases of `corpus/architecture` and generated ones: self loops, parallel edges, one and
two nodes, empty and nested groups, groups whose ids are keys of `Object.prototype`, a service named `dummy1`, and
seeded random diagrams of up to 100 services and junctions, with random seeds and `nodeSeparation`. A source without nodes, or with a
seed of 0, which leaves `Math.random` unseeded, is left out.

The file starts with three comment lines, naming mermaid, cytoscape, cytoscape-fcose and the cose-base and
layout-base it uses. Each line that follows has tab-separated fields, with numbers as JavaScript's `String()` writes
them. A coordinate that is not a number, such as the second node's x of a graph of two nodes, where fcose adds the
`idealEdgeLength` function to a number, is written `NaN`.

| Line | Fields |
|---|---|
| `graph` | source name, `seed`, `nodeSeparation` |
| `node` | id, the parent's id or empty, `outerWidth()`, the x and y of `position()`, one line per node in cytoscape's order |
| `edge` | the ids of the source and the target, one line per edge in cytoscape's order |
| `result` | the number of `Math.random` calls |
| `at` | id, x and y, one line per key of fcose's `nodeIndexes` in its order |
| `error` | the message of the `TypeError` fcose throws, in place of `result` and `at` |

## fcose layouts

`tests/SplashTheMusical.Tests/Fixtures/Fcose/layouts.txt` holds cytoscape-fcose's whole layout of the same graphs, as
mermaid's architecture renderer runs it, and `mise run fcose-fixture` writes it with the spectral file. The script
registers the bundle's fcose with cytoscape and calls `cy.layout` with `layoutArchitecture`'s options: the
`idealEdgeLength` and `edgeElasticity` functions, and the alignment and relative placement constraints of mermaid's
`getAlignments` and `getRelativeConstraints`, which it takes out of the renderer chunk with `withSeededRandom` and
`getSegmentWeights`. It runs the layout in `withSeededRandom` and runs it again on the first `layoutstop`, after the
renderer's segment weights, as mermaid does, so the second run starts from the first one's positions with
`Math.random` seeded again. Each run writes the centre of `cy.$().boundingBox()` before it, which fcose moves its
result back to. Headless cytoscape leaves labels out of that box, where the browser measures them, so the centres and
positions differ from the browser's by a translation. That translation changes the second run's rounding, and a few
complex cases end tens of pixels apart from the browser's boxes. Besides the spectral file's sources, the layouts have
sources with `align` directives, contradicting ones that make fcose throw V8's `Invalid array length`, services named
`dummy0` and `dummy1`, which fcose's constraint maps share with its alignment dummies, `randomize: true`, a small
`numIter`, and other `idealEdgeLengthMultiplier`, `edgeElasticity` and `padding` values. `FcoseLayoutTests` holds the
port in `src/SplashTheMusical.Layout/Fcose` to every run within 0.01, with its `Math.random` calls, and to both runs
chained.

| Line | Fields |
|---|---|
| `graph` | source name, `seed`, `randomize`, `nodeSeparation`, `numIter`, `iconSize`, `idealEdgeLengthMultiplier`, `edgeElasticity` |
| `node` | id, the parent's id or empty, the width and height of `layoutDimensions()`, `parseInt(css('padding'))`, one line per node in cytoscape's order |
| `edge` | the ids of the source and the target, what the `idealEdgeLength` and `edgeElasticity` functions give, `NaN` for a self loop, one line per edge in cytoscape's order |
| `vertical`, `horizontal` | the ids of one alignment, in the constraint's order |
| `relative` | `left` for a left and right placement or `top` for a top and bottom one, the two ids, the gap |
| `run` | the x and y of the centre of cytoscape's bounding box before the run, one line per run |
| `start` | id, x and y of `position()` before the run, one line per node |
| `result` | the number of `Math.random` calls of the run |
| `at` | id, x and y once the run ends, one line per node without children |
| `error` | the message of the `RangeError` or `TypeError` fcose throws, in place of `result` and `at`, which ends the graph |

## cose-bilkent layouts

`tests/SplashTheMusical.Tests/Fixtures/Cose/layouts.txt` holds cytoscape-cose-bilkent's layouts of generated graphs,
`math.txt` holds V8's `Math.log` and `Math.pow` of the arguments cose-base's cooling gives
them and of a seeded sample, and `chromium-trig.txt` holds the `Math.sin` and `Math.cos` of the Chromium puppeteer
pins. `mise run cose-fixture` writes the three with `cose-fixture.mjs`, which runs in Node and opens that Chromium for
the third. It builds
a headless cytoscape with the style, the node sizes and the `layoutConfig` of mermaid's `createCytoscapeInstance`, and
fails when the cose-bilkent chunk in mermaid's dist no longer holds them. The graphs are trees, forests, graphs with
cycles and hanging trees, several components, dense graphs, self loops and repeated edges, stars of leaves of
different sizes, and graphs of up to 1,100 nodes, with mindmap-like, uniform, small and wide node sizes. Other graphs nest nodes in compound nodes through
cytoscape's `parent`, with ids that are array indexes in a shuffled order, edges to compound nodes, and compound nodes
whose members have no edges, and others have several nodes without edges, so cose-base's tiling runs. One case of
nodes without width makes cose-base throw. Most cases use mermaid's options; a few set `quality` to `default` or
`draft`, or `randomize` to false with random start positions. Before each layout the script sets layout-base's
`RandomSeed.seed`, which mermaid leaves to grow over a page, and puts mulberry32 of the case's random seed in the place
of `Math.random`, which cose-base calls when it places a pruned tree node. `CoseLayoutTests` holds the port in
`src/SplashTheMusical.Layout/Cose` to every position within 0.01, to the seed the layout ends with and to the number of
`Math.random` calls, and `JsMathLogPowTests` holds `JsMath.Log` and `JsMath.Pow` to every result's bits. Node's V8
computes `Math.pow`, `Math.sin` and `Math.cos` otherwise than Chromium's in the last bit on some arguments, so the
tests set `CoseOptions.NodeMath`, which takes `JsMath.Pow`, `JsMath.Sin` and `JsMath.Cos`. `JsMathChromiumTrigTests`
holds `JsMath.ChromiumSin` and `JsMath.ChromiumCos`, which the port takes without it, to every result's bits of
`chromium-trig.txt`. Its arguments are the angles cose-base's radial layout gives children, the `RandomSeed.seed`
values from 1 to 1,000 and a seeded sample. `JsMathChromiumPowTests` holds `JsMath.ChromiumPow`, which the cooling
takes without it, to the correctly rounded power of `math.txt`'s arguments and of a seeded sample, which a fixed-point
reference in the test computes.

Each line of `layouts.txt` after the three comment lines has tab-separated fields, with numbers as JavaScript's
`String()` writes them.

| Line | Fields |
|---|---|
| `graph` | name, `RandomSeed.seed` at the start, the mulberry32 seed of `Math.random`, `quality`, `randomize` |
| `node` | width, height, the x and y of the centre cytoscape starts the node at, which for a compound node is the centre of its children, the index of its parent or -1, `parseInt` of its `padding` style, and its id. One line per node in order |
| `edge` | the indexes of the source and the target, one line per edge in order |
| `result` | `RandomSeed.seed` at the end, the number of `Math.random` calls |
| `error` | the message cose-bilkent throws, in place of the `result` and `at` lines |
| `at` | the x and y of the node's position once the layout ends, and `parent` for a compound node, whose position cytoscape takes from its children. One line per node in order |

Each line of `math.txt` is `log`, the argument and the result, or `pow`, the base, the exponent and the result, with the
result written as the 16 hexadecimal digits of its bits. Each line of `chromium-trig.txt` after its two comment lines,
the second of which names the browser, is `sin` or `cos`, the argument and the result's bits.

## asin, tan and log2

`tests/SplashTheMusical.Tests/Fixtures/Math/asin-tan-log2.txt` holds V8's `Math.asin`, `Math.tan` and `Math.log2`.
`mise run math-fixture` writes it with `math-fixture.mjs`, which runs in Node. Chromium's V8 computes these three with
fdlibm too, as Node's does, so the file holds both. The arguments reach each branch of fdlibm's code: tiny arguments,
the bounds of each range a function treats apart, the edges of the domain, NaN and the infinities, every integer to
2,048 and powers of two for `log2`, and a seeded sample that includes the arc angles roughjs's `arcToCubicCurves` gives
`asin` and `tan`. `JsMathAsinTanLog2Tests` holds `JsMath.Asin`, `JsMath.Tan` and `JsMath.Log2` to every result's bits.
Each line after the two comment lines, the second of which names Node and V8, is the function, the argument as
JavaScript's `String()` writes it and the result as the 16 hexadecimal digits of its bits.

## SVGs

With an SVG folder, the runner writes `<name>.svg` for each accepted case. The SVGs are build artifacts and are not
committed.

## L4 rasters

`raster.mjs` is L4 of [the parity plan](../../docs/mermaid-parity-plan.md). It draws mermaid.js's SVG and STM's SVG of
each corpus case in one headless Chromium page, so a difference comes from the SVGs and not from the rasterizer.

```bash
mise run raster   # runs stm-svg and corpus-oracle first
node tools/oracle/raster.mjs <corpus> <oracle-svg-dir> <stm-svg-dir> <outcomes-file> <images-dir> [oracle-raster-dir]
```

`mise run stm-svg` writes STM's SVGs to `.artifacts/stm/svg`. `mise run corpus-oracle` writes mermaid.js's to
`.artifacts/corpus/svg`. A case's acceptance by mermaid.js comes from its facts file, and STM's from whether STM wrote
an SVG for it. The run fails when mermaid.js accepts a case and the oracle SVG folder has no SVG for it.

The page serves only the bundled font and draws every text in it, as the oracle's page does. Each SVG is put inline on
a white stage of the size of mermaid.js's SVG, scaled down so its longer side is at most 800 pixels, and fills the
stage with its aspect ratio kept. When mermaid.js refuses a case, STM's SVG sets the size. The stage is screenshotted
at a device scale of 1.

A case has two scores, both from the structural similarity (SSIM) of the two screenshots' luma, over 8 by 8 windows 4
pixels apart, with the constants of Wang et al. 2004. Identical rasters score 1 on both.

- The similarity is the mean over every window. The threshold of a type is `raster` in its
  [tolerance file](../../corpus/tolerances/README.md), 0.9 by default.
- The worst region is the least mean over the windows of one 32 by 32 pixel block. The raster is tiled into blocks from
  its top left corner, and a window belongs to the block its top left corner is in, so a block at the right or bottom
  edge has the windows that start in it.

The outcome follows the similarity alone. The worst region is reported, in `scores.txt`, in the caption and as a red
square on the side-by-side image and on the site's case page, and it is not judged. It shows where a difference in one
place is, which barely moves the mean: a gitGraph commit label with another text passed by the mean alone. A floor on it
was measured by planting a one-word change in one label of STM's SVG of passing cases of every judged type. At 0.6 it
failed only 53 of the 133 planted changes and failed 192 cases that pass today, many of them for text or an arrow 1 to 3
pixels off, so no floor is set. `raster.test.mjs` holds that a one-word change in a flowchart label scores well under 1
in its block while the outcome follows the mean.

| Outcome | When |
|---|---|
| `n/a` | Neither side has an SVG |
| `report` | The type's tolerance file sets `rasterReportOnly` |
| `pass` | Both sides have an SVG and the similarity is at least the threshold |
| `fail` | Otherwise, including when only one side has an SVG |

### Generated commit ids

mermaid.js draws the id of a gitGraph commit without `id:` as its sequence number and seven random hexadecimal digits,
which the oracle seeds per case, and STM draws seven digits that depend only on the sequence number
(`GitData.GeneratedId`). Before a gitGraph case is drawn, `generated-ids.mjs` sets those seven digits to `0000000` in both
SVGs, so both draw the same label text over their own label background, and the label is still compared. It takes the
commits from the source: each `commit`, `merge` and `cherry-pick` takes the next sequence number, and only a `commit`
without a non-empty `id:` draws a generated id. A label is rewritten only when its sequence number is such a commit's
and the source gives no commit its text, so an id a user writes, such as `1-abcdef0`, is compared as it is. No other
type draws random text: mermaid.js's other random ids name elements and are not drawn.

mermaid.js places a rotated commit label from the width of its random text, so such a label can still sit a pixel or
two from STM's, and its worst region can be low.

The run writes these files:

| File | Lines |
|---|---|
| `<outcomes-dir>/<type>.txt`, in `corpus/l4` for `mise run raster` | A comment line, then case and outcome per case of the type, sorted by UTF-16 code unit. A run of every case deletes the file of a type without cases |
| `<images-dir>/scores.txt` | A comment line, then per case the case, outcome, similarity and worst region to 4 decimals, and the worst region's left, top and side in raster pixels. The scores and the region are left out when one side has no SVG |
| `<images-dir>/<name>.png` | mermaid.js's raster on the left and STM's on the right, for the first 10 failing or report-only cases under the threshold of each type, under a caption with the similarity, the threshold and the worst region. A red square marks the worst region on both sides when it scores under 1. A side without an SVG is grey |
| `$STM_RASTER_DIR/<name>.png` | With `STM_RASTER_DIR` set, STM's raster of every case STM draws, at the size of mermaid.js's raster. The site's comparison section takes them, with mermaid.js's rasters from oracle-raster-dir |

`corpus/l4` is committed, one file per type, so branches that change different types change different files.
`mise run parity` takes each type's L4 column from it, and `RasterOutcomesTests` in `tests/SplashTheMusical.Conformance`
fails when a corpus case has no line or a file lists a case of another type. The scores and images are build
artifacts. Scores are not committed, because small differences between machines would change them.

### The committed outcomes and main's records commit

main owns `corpus/l4`. A pull request need not commit the outcomes its change gives, and CI's `l4` job fails only when
a case is worse than its committed outcome. `l4-compare.mjs` makes that comparison:

```bash
node tools/oracle/l4-compare.mjs <committed-dir> <written-dir>
```

Both folders hold `<type>.txt` files. It prints one line per case whose outcome differs: the kind of change, a tab, the
case, a tab and both outcomes, committed first, such as `pass -> fail`. A case with a line in one folder only is `new` or `removed`. A last line counts each kind. The run fails when a case is `worse`, or when a line is not a
case, a tab and an outcome. `fail` is worse than `report`, which is worse than `pass` and `n/a`. `pass` and `n/a` rank
alike, because both agree with mermaid.js, so a change between them is `changed`. A `better`, `changed`, `new` or
`removed` case does not fail the run.

The `l4` job reads the committed files from the commit with `git archive`, because `raster.mjs` has rewritten
`corpus/l4` by then. A pull request that makes a case worse on purpose commits the new outcome from `mise run raster`
or from the job's `oracle-corpus` artifact, so the review shows the change. A pull request may also commit `corpus/l4`
when no case is worse.

On main, the job fails on no outcome. When `corpus/l4` differs from what the run wrote, it uploads the rewritten files
and the comparison as the `l4-records` artifact. The `l4-records` job then commits them to main with `GITHUB_TOKEN`, in a
commit titled `Refresh corpus/l4 from main at <commit>`. Its message is the comparison, so a `worse` line there names a
case that a merge to main made worse. main's ruleset requires no pull request, and a push of `GITHUB_TOKEN` starts no
workflow, so the commit needs no token or setting of its own and runs no CI. When `corpus/l4` on main changed after the
run's commit, the run of that change records it, and the job writes nothing.

A pull request whose `l4` job names a case that main made worse merges main once the records commit is there.

### Named cases

With `STM_RASTER_CASES` set to a comma-separated list of case names, such as `flowchart/basic,state/notes`, the run
takes only those cases and writes the side-by-side image of each, whatever its outcome and however many its type has.
It fails when a name is not a corpus case, and it deletes nothing from the oracle raster folder. `mise run screenshots`
runs it this way and writes the outcomes and images to `.artifacts/screenshots`, so `corpus/l4` is unchanged.

### The oracle raster folder

With an oracle raster folder, the run keeps mermaid.js's raster of every case that mermaid.js accepts there, so a later
run draws only STM's side. A cached raster is read back byte for byte, so the scores equal those of a run without the
folder. The folder holds two files per case, in the case's subfolder:

| File | Contents |
|---|---|
| `<name>.png` | mermaid.js's raster of the case |
| `<name>.key` | One line: the raster key, the SHA-256 of the case's oracle SVG, and the raster's width and height, separated by tabs |

The raster key is the SHA-256 of the Chromium version, `raster.mjs`, `generated-ids.mjs`, `l4-page.mjs`, which holds
the page, the raster and both scores, and the bundled fonts. A run reuses a raster only
when both hashes in its key file match. Otherwise it draws the raster again and overwrites the files. After the run it
deletes the files of every case that is no longer in the corpus or that mermaid.js now refuses. The run still fails
when mermaid.js accepts a case and the oracle SVG folder has no SVG for it, whatever the raster folder holds. The last
line of the output counts the rasters read, the rasters drawn and the files deleted.

The fonts Chromium falls back to for glyphs the bundled font lacks are not in the key.

### The per-case caches

`case-cache.mjs` holds the caches `facts.mjs`, `raster.mjs` and `same-picture.mjs` share. Each keeps one JSON entry per
case in a folder, under the hash of every input the entry was made from, and reuses it only while that hash is
unchanged. An entry of a case a full run did not touch is deleted.

| Variable | Script | Entry | Key |
|---|---|---|---|
| `ORACLE_CASE_CACHE` | `facts.mjs` | the case's facts, boxes, dagre, ELK and SVG text | `package-lock.json`, the oracle's scripts, `fonts/`, the source and the file name |
| `STM_RASTER_CACHE` | `raster.mjs` | STM's raster and its two scores | the raster key, both SVGs and the stage |
| `SAME_PICTURE_CACHE` | `same-picture.mjs` | the score | Chromium's version, `same-picture.mjs`, `l4-page.mjs`, `fonts/` and both SVGs |

The file name is in the oracle's key because it seeds the page's `Math.random`. The fonts Chromium falls back to are in
no key, so a cache must not move between runner images. The mise tasks keep the caches in `.artifacts/cache`.

The three scripts draw on one page per core, or on `ORACLE_PAGES` pages. A case's facts, boxes, dagre and ELK files are
the same whichever page draws it and whatever it drew before, because the page resets `generateId`'s counters with the
seed. mermaid.js's SVG is not: mermaid numbers the ids of class nodes with another counter that runs on across the cases
of a page. The ids do not change the picture.

### The CI jobs

The `gate` job of `.github/workflows/ci.yml` builds and tests on Linux. Then it writes STM's SVGs of every case in both
outputs, with the diagrams of `LookSvgsTests` and `AnimationSvgsTests`, and uploads them as the `stm-svg` artifact.

The `l4` job runs on macOS, because the committed boxes files name the macOS fonts Chromium falls back to for emoji
and CJK text. It downloads the `stm-svg` artifact, runs `facts.mjs` on the corpus with `ORACLE_CASE_CACHE`,
`raster.mjs` with the oracle raster folder and `STM_RASTER_CACHE`, `same-picture.mjs` with `SAME_PICTURE_CACHE`, and
`same-picture-animation.mjs`, and uploads the scores and images as the `l4-raster` artifact. The same-picture test runs on macOS because the fallback fonts
of emoji and CJK text change some of its scores, and `same-picture-exceptions.txt` holds the macOS ones. It fails when a
file under `corpus/` outside `corpus/l4` then differs from the commit, which catches oracle output that the pinned
mermaid.js no longer writes. Off main, it also fails when `l4-compare.mjs` finds a case worse than its committed
outcome. The `l4-records` job keeps `corpus/l4` on main current, as
[the committed outcomes and main's records commit](#the-committed-outcomes-and-mains-records-commit) describes.

The `oracle-roundtrip` job runs the oracle round trip on Linux with
`ORACLE_CASE_CACHE`, because a case whose facts differ from the committed ones is compared with the oracle's facts of
its original on the same runner.

Each job restores the newest cache of its runner's OS, architecture and image OS, such as `macos15`, and a push to main
saves a new one. A weekly scheduled run of the workflow skips the caches, so a runner image update that changes the
fallback fonts shows up within a week. It runs `raster.mjs` without the oracle raster folder.

Filling the oracle raster folder draws mermaid.js's raster of every accepted case, including the cases STM does not
draw yet. That makes a run that redraws every raster slower than a run without the folder. It is the one-time cost of a
new oracle version.

## The same picture

`same-picture.mjs` is the same-picture test of [the SVG writers' design](../../docs/looks-and-svg-writers.md). It draws
STM's stylesheet output and its attribute output, `SvgOutput.Attributes`, of each accepted corpus case on the page of
`raster.mjs`, and scores them with the same SSIM. A case fails under 0.99. Unlike `raster.mjs`, it draws each case at
its own size rather than scaled to 800 pixels, because Chromium rounds a font's ascent and descent in device pixels,
and the attribute output places text as Chromium does at a scale of 1.

```bash
mise run same-picture [cases]   # writes both outputs of every case first
node tools/oracle/same-picture.mjs <corpus> <stylesheet-svg-dir> <attribute-svg-dir> <out-dir>
```

The attribute output draws no shadow and no animation, so every element of the stylesheet output gets `filter: none`
and `animation: none` as inline `!important` styles before it is drawn. `same-picture-exceptions.txt` lists each case
that scores under 0.99 with its cause and its issue, and such a case is reported as `listed`. The run fails on a line
without a cause or an issue, on a case under 0.99 the list does not name, and on a listed case that scores 0.99 or
more, which is reported as `stale`. CI's `l4` job runs it on every accepted case. With `STM_RASTER_CASES` only the
named cases are scored, and each is drawn side by side.

`<out-dir>/scores.txt` holds a comment line, then the case, its outcome, its score and the listed cause, or `not
drawn`. The two rasters of each case under 0.99 are drawn side by side in `<out-dir>/<name>.png`, the stylesheet
output on the left.

## The animation check

`same-picture-animation.mjs` is the browser check of [the animation design](../../docs/animation.md#testing). It reads
the folder `AnimationSvgsTests` writes when `STM_ANIMATION_SVG_DIR` is set: a folder per case with STM's stylesheet
output, `stylesheet.svg`, `FrameAt` at each sampled time as `time-<ms>.svg`, and `FrameAtStep(n)` as `step-<n>.svg`.

```bash
mise run same-picture-animation [cases]   # writes the folder first
node tools/oracle/same-picture-animation.mjs <animation-svg-dir> <out-dir>
```

It draws each case on the page of `raster.mjs` at its own size, pauses every animation of `svg.getAnimations({ subtree:
true })`, and sets the `currentTime` of each one whose `animationName` starts with the SVG's id and `-stm-anim-` to the
time plus its delay, as a host does. Then each animation writes its values to inline style with `commitStyles()` and is
cancelled, because Chromium draws a group with a paused animation of opacity on a layer of its own at whole pixels. On a
stage that puts the drawing a fraction of a pixel off, as a viewBox of a fractional side does, the paused drawing would
differ from the still by that fraction. Each `time-<ms>.svg` is drawn at its time. Each step is drawn at the `end` the
`metadata` element gives it, once without and once with `prefers-reduced-motion: reduce`. Every element gets `filter:
none`. A frame fails when:

- the two rasters score under 0.99, as `same-picture.mjs` scores them;
- the windows where either raster differs from its own frame at the cycle's end score under 0.96 on average, because a
  difference in one edge's highlight changes the whole raster's score too little. Antialiasing of a thin line costs
  these windows up to about 0.03;
- the travel dots Chromium shows, `.stm-anim-dot`, and the dots of the still, its `circle` elements without a class,
  differ in number, or one is more than a pixel from the other's, because a dot of radius 4 changes too few windows.

The run also fails on a case whose `metadata` element has another number of steps than the case has step files, on a
case without `time-<ms>.svg` at the cycle's end, and on a case none of whose animations is STM's. There is no
exceptions file and no cache. `<out-dir>/scores.txt` holds each frame's outcome and scores, and
`<out-dir>/<case>/<frame>.png` the two rasters of each failing frame side by side, Chromium's on the left. With
`STM_RASTER_CASES` only the named cases are drawn, and each of their frames side by side.

## The cascade fixture

`cascade-fixture.mjs` writes Chromium's computed styles of the cases in
`tests/SplashTheMusical.Tests/Fixtures/Cascade/cases.txt` to `computed.txt` beside it, which `AttributeOutputTests`
compares the attribute output's cascade with. `mise run cascade-fixture` runs it. Each case is drawn as the stylesheet
output draws it, with its rules scoped under the SVG's id. A value is written in the attribute output's terms: a
colour as `#rrggbb` with its alpha times the opacity property, a length as a number of pixels, and the dash array with
its offset after a `|`.

## The marker fixture

`marker-fixture.mjs` writes Chromium's ends of the elements in `tests/SplashTheMusical.Tests/Fixtures/Markers/cases.txt`
to `ends.txt` beside it, which `MarkerTests` compares `MarkerEnds` with. `mise run marker-fixture` runs it. A line holds
the case, `start` or `end`, the point `getPointAtLength` gives at that end, and the direction in degrees of the chord of
length 0.05 into that end. `getPointAtLength` works in single precision, so a shorter chord gives a noisier angle.

## The text fixture

`text-fixture.mjs` writes Chromium's baselines of the text and tspan elements with an id in
`tests/SplashTheMusical.Tests/Fixtures/Text/cases.txt` to `baselines.txt` beside it, which `TextBaselineTests` compares
the attribute output's `y` with. `mise run text-fixture` runs it. Each case is drawn in the bundled Liberation Sans at
a scale of 1, because Chromium rounds a font's ascent and descent in device pixels. A line holds the case, the id and
the `y` of the alphabetic baseline of the element's first character, after `dy`, `dominant-baseline` and
`alignment-baseline` have moved it. `getStartPositionOfChar` leaves the baseline shift out, so the script reads the top
of the character's cell from `getExtentOfChar` and subtracts that of the same font drawn on the baseline 0.

## The stable sort fixture

`stable-sort-fixture.mjs` writes `tests/SplashTheMusical.Tests/Fixtures/StableSort/comparisons.txt`, which
`StableSortTests` holds `StableSort` to. `mise run stable-sort-fixture` runs it. It runs GWT's compiled merge sort, the
functions `insertionSort`, `merge_1` and `mergeSort_0` of the pinned elkjs's `lib/elk-worker.js`, on lists of ids with
a key each. A line holds the comparer, the keys, each comparison asked as `left,right` in order, and the sorted ids. The
comparer `keys` subtracts the keys, and `cycle` orders them modulo 3 as a cycle, which is not a total order.

## The large trigonometric fixture

`trig-fixture.mjs` writes `tests/SplashTheMusical.Tests/Fixtures/Trig/large.txt`, Node's `Math.sin` and `Math.cos` of
arguments from 2^19 to the largest double, where V8's fdlibm reduces the argument with `__kernel_rem_pio2`.
`mise run trig-fixture` runs it in Node alone. The arguments are each power of two from 2^19 to 2^1023 and the
neighbours of every eighth one, the largest double, a few round numbers, the neighbours of 2^19 and 2^30 times pi/2,
products of integers and `Math.PI / 2` and their neighbours, 6381956970095103 times 2^797, which is the double nearest
to a multiple of pi/2, and a seeded sample of every exponent, each also negated. Each line after the two comment lines,
the second of which names Node and V8, is `sin` or `cos`, the argument as `String()` writes it and the result's bits.
`JsMathLargeTrigTests` holds `JsMath.Sin` and `JsMath.Cos` to every result's bits, and holds `JsMath.ChromiumSin` and
`JsMath.ChromiumCos` on the same arguments to the correctly rounded results, which the test computes with integers.
