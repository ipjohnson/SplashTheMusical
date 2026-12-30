# Research: what makes one drawing better than another

This folder finds and tests metrics for the quality of a diagram's drawing. It holds its own corpus, and nothing in
`src/`, `site/`, `corpus/` or CI depends on it.

## The idea

- **No engine is the target.** mermaid 12, mermaid 13, STM's port of dagre and STM's default layout are all
  entrants. The best drawing of a case, whoever drew it, is the bar for that case.
- **Faults are pass or fail, with a target of zero**: a text covered, clipped or off the canvas, a line through a
  node, an overlap.
- **Metrics explain why one drawing is better.** They are reported apart and never added up into one number.
- **A person's blind picks decide what better means.** A metric is kept when it predicts them.

A metric starts as a question a reader asks of a drawing:

| Reader's question | Metrics |
|---|---|
| Which line goes where? | `crossings`, `closeParallel`, `closeParallelShared` |
| Which line is this label on? | `labelOffMiddle`, `labelOffLine`, `labelNearOther` |
| Can my eye follow the line? | `jogs`, `turning` |
| Is it compact? | `edgeLength` |
| Is it balanced? | `offCentre`, `chainOff`, `mirrorOff` |
| Is it in the order I wrote it? | `siblingOrder`, `backwardEdges` |

A metric earns its place when it passes four tests, which `analyse.mjs` states for each metric:

1. It predicts picks on cases it was not built from, the held-out part of the corpus.
2. It can mark its spot on the drawing. Every metric returns the elements it blames, and the report draws them.
3. It still holds when both sides of a pair have one style.
4. Improving it gives drawings the person prefers: the controlled pairs of its own perturbation.

## Commands

Each is a `mise` task, and a Node script without mise. Everything a run writes goes to `.artifacts/research`, and
none of it is committed.

```bash
mise run research-draw       # draw every case with every entrant, and read each drawing's facts
mise run research-measure    # the report: faults and metrics per case and entrant, marked on the drawings
mise run research-picks      # the pick page: one HTML file of blind pairs, which needs no server
mise run research-sheet      # a round's controlled pairs as pictures, unflawed beside flawed, to look at
mise run research-analyse    # what picks files say about each metric
mise run research-test       # the tests: hand-made drawings, and the pairs of a round where the corpus is drawn
mise run research-corpus     # rewrite research/corpus from corpus/
```

`research-draw` runs `research-setup` first, which installs the oracle's Node packages, mermaid 13 for this folder
and a release build of `stm`. Options go after `--`:

| Command | Options | Output under `.artifacts/research` |
|---|---|---|
| `node research/cli/draw.mjs` | `--cases words` limits the run to cases whose id holds a word, `--entrants names`, `--jobs n` pages in parallel (the cores less one, at most 8), `--fresh` draws again instead of reading the SVG it has | `svg/<entrant>/<case>.svg`, `facts/<entrant>/<case>.json`, `draw.tsv`, `extract-check.md` |
| `node research/cli/measure.mjs` | `--cases`, `--entrants`, `--held-out` to include the held-out part | `report/index.html`, `report/cases/<case>.html`, `report/report.md`, `values.tsv`, `faults.tsv` |
| `node research/cli/pick-page.mjs` | `--round name`, `--seed text`, `--per-cell n` pairs per flaw and size (8), `--naturals n` (12), `--trades n` (0), `--window 1440x900`, `--out file`, `--held-out` | `pick-page/<round>.html`, `rounds/<round>.json` |
| `node research/cli/contact-sheet.mjs` | `--round name`, `--kind controlled`, `--only p001,p002`, `--tall px` per sheet, `--no-ring` | `pick-page/contact-<round>.html`, `pick-page/contact-<round>/sheet-NN.png` and `sheets.txt` |
| `node research/cli/analyse.mjs [picks.json...]` | `--out file`. With no file it reads `research/picks` | `analysis/analysis.md` |
| `node research/cli/simulate.mjs <round.json>` | `--judge jogs=4,offCentre=1`, `--noise n`, `--seed text` | `simulated/SIMULATED-picks-<round>.json` |
| `node research/cli/check-page.mjs <page.html>` | `--shots n` screenshots of the first pairs. It fails when a drawing does not fit its frame, a pick records a scale under its kind's least, the zoom does not move both sides alike or record itself, or loading picks does not continue the round | `simulated/SCRIPTED-picks-*.json`, `pick-page/shots` |

### A pick round

1. `mise run research-draw`, then `mise run research-picks -- --round round-1`.
2. Open `.artifacts/research/pick-page/round-1.html` in a browser window of 1440 by 900 px or more. <kbd>A</kbd>
   picks the drawing marked A and <kbd>B</kbd> the one marked B, <kbd>←</kbd> or <kbd>↑</kbd> picks A and
   <kbd>→</kbd> or <kbd>↓</kbd> picks B, <kbd>S</kbd> or space says no difference, <kbd>U</kbd> goes back one, and
   <kbd>D</kbd> downloads the picks as JSON. <kbd>+</kbd> and <kbd>-</kbd> zoom both sides, from the fitted size to
   6 times it, and <kbd>0</kbd> fits the pair again. The zoom is kept from pair to pair, and the two sides scroll
   together. The page keeps its place in the browser's local storage, and "Load picks" continues from a downloaded
   file of the same build of the round.
3. `mise run research-analyse -- picks-round-1-*.json`. Commit a picks file under `research/picks` to keep it as
   evidence.

A round of the default size holds about 140 pairs:

- **Controlled pairs**: one drawing against a copy with one flaw added at a small, medium or large size, 8 pairs of
  each flaw at each size. They show whether a flaw matters and from what size. A flaw at a size that the bases
  cannot fill with 8 pairs is left out of the round, and `pick-page.mjs` names it. Jogs and the two label flaws are
  filled first.
- **Natural pairs**: 12 pairs of two entrants' drawings of one case, first those on which the first-round metrics
  disagree. Drawings with the same hash are never paired.
- **Repeats**: one pair in ten again, with the sides swapped, in the last third. They measure how often the
  person agrees with themselves, which is the most any metric can agree with them.
- **Trade pairs**, one drawing with a different medium flaw on each side, only with `--trades n`. A round that is
  to settle sizes has none.

Both sides of every pair are drawn from facts by `lib/plain.mjs` in one neutral style, so no pair shows whose
drawing it is by its colours, fonts or arrowheads. Curved against right-angled lines still show, because routing is
part of the layout.

**The size on the screen.** A flaw of 3 px says nothing when the page shows it at 2 px. `lib/shown.mjs` holds the
page's layout: it puts the two sides beside each other or one above the other, whichever shows the pair larger,
and never larger than full size. A round is built for a window of 1440 by 900 px. A controlled or trade pair is
used only when that window shows it at 0.9 of full size or more, and a natural pair at 0.7 or more. Bases are
drawings with no fault and at most 25 edges that pass that rule. The page fits each pair to its own window and
says so in its header when the window shows a pair smaller than the round planned. A person can zoom past the
fitted size, so a pick records the largest scale its pair was seen at, with the zoom at the pick, the layout and
the window. `analyse.mjs` gives each flaw's size in px as shown, from that scale.

**The flawed side.** A flaw changes facts, and the changed drawing must be one an engine could have drawn, or the
pick is about a broken line and not about the flaw. `lib/route.mjs` reads a right-angled line as a skeleton of runs
and rounded corners. A moved line end keeps the line right-angled: the run before it grows, shrinks or turns
round, a straight line gets a step level with its neighbours' steps, and a new corner is a quarter circle of the
drawing's own middle radius, made smaller where a run is too short for it. A narrow step is then about as long as
it is wide, as the narrow steps of mermaid 12 and 13 are. A drawing with no right-angled corner has no place for
such a move. A line that was already curved or slanted leans, by at most a quarter of its length, and a line
between the two, such as a straight run that ends in a curve or a hop, is not moved at all. `swapSiblings` exchanges two nodes of one size and their two
lines whole.

A flawed copy is also refused when it adds a fault, a crossing, a jog that is not its own flaw, a line close
beside another or on top of one, a line under a label's white box, or a changed line within 12 px of a node that
is not its end, so that a pair shows one flaw. A jog keeps 14 px from every other line and keeps its line's end on
the node's outline, and a slid label keeps to one straight piece of its own line, clear of arrowheads and other
lines. `test/round.test.mjs` holds every controlled pair of the built round to the rules on lines, and
`mise run research-sheet` draws the pairs to look at.

**A label's gap.** The page's font is narrower than most engines' fonts, so the glyphs it draws are narrower than a
text's box in the facts: by about 6 px on the middle label of round 1, and by up to 35 px. `glyphs` in `lib/plain.mjs` gives the box of the
glyphs of a text of one line, from the font's widths. The white box behind a label is drawn over it, and `labelOff`
measures its 5, 10 or 18 px from it, so that is the gap a person sees. `labelOff` moves only a label whose glyphs
are known, and keeps every other line twice as far from the text as its own line and 10 px farther. `labelOffLine`
measures from the text's box in the facts, so it reads a moved label's gap smaller than the page shows it.

The first round's metrics are `jogs`, `labelOffMiddle`, `labelOffLine`, `offCentre` and `siblingOrder`: the ones
whose file sets `firstRound`.

### Simulated picks

`simulate.mjs` answers a round with a judge whose preferences are known, to test that `analyse.mjs` finds them.
`check-page.mjs` answers a page by keyboard in headless Chromium. Both write under `.artifacts/research/simulated`
with `simulated: true` in the file, and `analyse.mjs` heads their analysis "SIMULATED" and refuses to mix them with
a person's picks. No simulated pick is ever committed to `research/picks`.

## The corpus

`research/corpus` is a copy, so this folder stands alone, and `corpus/` is not changed by anything here.

- `cases/<type>/<name>.mmd` is the source, and `<name>.declared.json` beside a graph case is its declared graph:
  the direction, the nodes in the order of the source, the groups and the edges, as mermaid 12 parsed them before
  any layout.
- `manifest.tsv` gives each case its origin, split, size, features, the reason it was chosen, its licence, its
  licence file and the SHA-256 of its text.
- `judged.txt` lists the 50 cases of the owner's picks of 2026-12-23. The 45 that pass the rules below are in the
  corpus, in the working part.

`cli/select-corpus.mjs` writes all of it from `corpus/` with a fixed seed, so a run on the same `corpus/` writes the
same set. Its rules:

- A case must be accepted and drawn by mermaid.js, and must not ask for the hand-drawn look or a layout of its own.
- Graph types are flowchart, state, class and er. Each has a wanted count, and each count is spread over sizes by
  drawn edges: 6% with 2 to 4, 26% with 5 to 9, 38% with 10 to 19, 24% with 20 to 40 and 6% with 41 to 90. Nearly
  half of the graph cases of `corpus/` have one edge or none, and they are left out.
- Within a size, the next case is the first in seeded order that has the feature its type has least of so far:
  groups, labels, a cycle, a fan of four or more, or a tree. At most one case comes from a `gh` or `ms` repository.
- Every other type gets two cases of middle size, of different origins where it has them. Layout metrics do not
  apply to them, and they are there for the fault rules.
- The held-out part is 30% of each type by seeded order, and never a case the owner has judged.

### Licences

The repository is public, so each case carries its licence, as [corpus/README.md](../corpus/README.md) describes:

- `docs`, `e2e` and `parser` cases are mermaid's, under the MIT licence in `corpus/SOURCE.txt`, a copy of the one in
  `corpus/`.
- `gh` and `ms` cases come from public GitHub repositories. `corpus/third-party/<owner>/<repo>` holds each
  repository's licence file, and its `NOTICE` when the licence is Apache-2.0, copied from `corpus/third-party`.
- `mermaider` cases are nullean/mermaider's, as [THIRD-PARTY-NOTICES.md](../THIRD-PARTY-NOTICES.md) records.
- `stm` and `fuzz` cases are this repository's, under its [LICENSE](../LICENSE).

`test/framework.test.mjs` fails when a case of the manifest has no source or no licence file.

### The held-out part

The working part is for building metrics and choosing thresholds. The held-out part tests what was settled.
`measure.mjs` and `pick-page.mjs` read the working part unless `--held-out` is given, `analyse.mjs` reports
held-out cases in a column of their own, and code that chooses a metric, a threshold or a weight calls
`refuseHeldOut` in `lib/store.mjs`, which throws on a held-out case.

## Formats

### Facts

One JSON per drawing, in the SVG's own units. `lib/extract.mjs` reads any entrant's finished SVG in headless
Chromium, and `lib/facts.mjs` finishes it.

| Field | Holds |
|---|---|
| `case`, `type`, `entrant`, `entrantVersion` | Which drawing this is |
| `graph` | Whether the layout metrics apply: a flowchart, state, class, er or requirement drawing with nodes |
| `unit` | 50, mermaid's default spacing of nodes and ranks. Metrics give lengths in units |
| `direction` | `TB`, `BT`, `LR` or `RL`: the source's, or the side most edges point to |
| `canvas` | The viewBox as `{ x, y, w, h }` |
| `nodes` | `id`, `box`, `outline` as a closed polygon, and `texts` |
| `groups` | `id`, `box` and `title` |
| `edges` | `id`, `from` and `to` as node indexes or null, `pts` as a flattened line, `arrowStart`, `arrowEnd`, `invisible` and `label` |
| `labels` | `edge`, `box` and `texts` |
| `texts` | Every text of the drawing with its box and its owner: a node, a group, a label or `other` |
| `declared` | The case's declared graph, or null |
| `hash` | SHA-256 of the geometry and texts to a tenth of a px, relative to the canvas. It names nothing of who drew it, so two entrants' identical drawings have one hash |

A line that stops within 16 px of a node, an arrowhead's length, ends at that node and is carried on to its
outline. An end that carries a marker may stop 24 px short: a class diagram's line stops 16 to 20 px from the class
and its marker fills the gap. A text's box is the box of its content in the engine's own font, and for some
labels it is padded. A drawing that is not a graph has `texts` and `canvas`, and the fault rules for texts apply to
it.

### Picks

```json
{ "page": "stm-research-picks", "version": 2, "round": "round-1", "judge": "person",
  "picks": [{ "pair": "p007", "kind": "controlled", "case": "flowchart/...", "perturbation": "jog", "size": "medium",
    "repeatOf": null, "pick": "a", "ms": 4210,
    "shown": { "scale": 1.175, "zoom": 1.25, "layout": "side", "window": [1440, 900] },
    "a": { "hash": "...", "origin": "base:stm", "flaws": [], "faults": 0, "values": { "jogs": 0 } },
    "b": { "hash": "...", "origin": "flawed:stm", "flaws": [{ "perturbation": "jog", "size": "medium", "amount": 7, "px": 7 }], "values": { "jogs": 0.2 } } }] }
```

A pick names both drawings by hash, so it stays valid when an engine changes. Each side also records its metric
values at the time. `analyse.mjs` measures a side again when `.artifacts/research/drawings/<hash>.json` holds its
facts, which `pick-page.mjs` writes, and otherwise reads the recorded values. `shown.scale` is the largest
scale the pair was seen at before the pick, 1 being full size, and `shown.zoom` is how many times the fitted size
the page showed at the pick. A pick made before the page could zoom has no `zoom`, and its scale is the fitted one.
`layout` is `side` or `stack`, and `window` is the window's size. A flaw's `amount` is in its own unit and its `px`
is its size in the drawing, so `px` times `shown.scale` is its size on the screen. `blindOnStyle: false` marks a
pick whose sides were not drawn in one style.

### The owner's earlier picks

`research/picks/seed-*.json` are the owner's picks of 2026-12-23 to 2026-12-26, imported by `cli/import-seed.mjs`.

- `seed-2026-12-23-taste.json`: 141 picks between drawings of two settings of an STM engine that has since been
  removed and mermaid 13's own rendering. The 97 with mermaid 13 on a side are `blindOnStyle: false`. Each side's
  values are this framework's metrics over the facts the measures spike kept, which have no outlines and no texts.
- `seed-2026-12-26-rule-*.json`: 67 picks between one STM drawing with a layout rule on and one with it off.
  [docs/decisions/dread-on-pele.md](../docs/decisions/dread-on-pele.md) records what they decided. No facts of
  these drawings were kept, so no metric can be read against them.

Free-text notes, marks and file paths were left out of the import.

## Faults

`faults/` holds one rule per file. The thresholds marked C# are those of the fault check on branch
`chat/d78086ef04add6c4`, `tests/SplashTheMusical.Conformance/DrawingFaults/DrawingCheck.cs`, ported here because that
check reads STM's SVG only and these rules read any entrant's facts.

| Fault | Rule |
|---|---|
| `textOffCanvas` | A text reaches outside the canvas by more than 0.5 px |
| `textOverlap` | Two texts cross by more than 1 px, each box drawn in by a fifth first (C# rule 2) |
| `textClipped` | A node's text reaches outside its box by more than 2 px, or a group's title outside the group |
| `lineThroughNode` | A line passes more than 1.5 px inside a node that is not its end, for 3 px or more (C# `Depth`, `ThroughLength`) |
| `lineThroughText` | A line passes through another edge's label or a group's title |
| `overlap` | Two nodes, two labels, or a label and a node cross by more than 1 px |
| `endOffBorder` | A line's end is on no node and near no group's border (C# `EndTolerance`, 5 px, past the 16 px an arrowhead takes) |
| `labelDetached` | A label is more than 20 px from its own line (C# `Detached`) |
| `offCanvas` | A node, a label or a line reaches outside the canvas by more than 1 px |

Not ported: the C# check's clearance of 10 px between parts, its frame padding and its lines that run along a
border or another line. The first two are spacing, which is a metric's question here, and the third is
`closeParallel`.

## Adding things

### A metric

Add `metrics/<name>.mjs`. It is found by its file, and nothing else lists it.

```js
export default {
	name: 'edgeLength',
	question: 'Is it compact?',
	unit: 'units per edge',
	// firstRound: true puts it among the metrics the pick page chooses natural pairs by.
	measure(f, d) {
		// f is the facts and d is derive(f) of lib/facts.mjs: the flow axis, the edges with their lengths, and
		// each node's children and parents. Lower is better. null means the metric does not apply.
		return { value, blame: [{ kind: 'edge', index, at: [x, y], amount }] }
	},
}
```

Then add a test in `test/metrics.test.mjs` on a hand-made drawing of `test/hand.mjs`, and its name to the list in
the first test there, which fails when a metric has no test.

### A fault

Add `faults/<name>.mjs` with `name`, `check(f, d)` that returns `{ kind, index, at, detail }` for each fault found,
and `graphOnly: true` when it needs nodes and edges. Add a test in `test/faults.test.mjs`.

### An entrant

Add `entrants/<name>.mjs`. An engine that draws in the browser gives the path of a bundle that defines
`window.mermaid`. Any other gives `svg(sourceFile)`, which returns the SVG text. An STM release is three lines over
`lib/stm-command.mjs`, with the path of that release's `stm`:

```js
import { stmCommand } from '../lib/stm-command.mjs'

export default stmCommand({ name: 'stm-0.9', describe: 'STM 0.9.0', command: '/path/to/stm-0.9.0/stm' })
```

When the engine names its parts with other classes than `g.node`, `g.cluster`, `g.edgeLabel` and
`path[data-edge]` or `g.edge > path`, add them to `readDrawing` in `lib/extract.mjs`. `extract-check.md` then lists
the cases where the new entrant's element counts differ from the others'.

### A case

Add the case to `corpus/` by that folder's rules, then `mise run research-corpus`. To force a case into the set,
add its id to `research/corpus/judged.txt` only if the owner has judged it. Otherwise change the rules or the
counts at the top of `cli/select-corpus.mjs`.

### A perturbation

Add `perturbations/<name>.mjs` with `name`, `metric` (the metric it is meant to move), `amount(size)` and
`apply(f, size, rng)`, which returns changed facts or null when the drawing has no place for it. Use `clone`,
`moveNode`, `moveEnd`, `moveLabel` and `seal` of `lib/perturb.mjs`. `moveNode` and `moveEnd` keep a right-angled
line right-angled and answer false when they cannot, and the perturbation then tries another place. Give the flaw
its size in the drawing's px as `px` in what it passes to `seal`. Keep the sizes near what engines produce, and
under any fault's threshold.

Add its allowed side effects to `test/perturbations.test.mjs`, which checks on a hand-made drawing that each size
moves its own metric, adds no fault, moves no metric outside that list, and leaves no slanted line and no square
corner. `test/round.test.mjs` checks the same of every controlled pair of the built round, and that every pair
meets its least scale. `pick-page.mjs` prints what each flaw moved on the round's real drawings.

## What is not here yet

- Layout metrics for types that are not graphs: pie, radar, git, gantt, sequence and the rest have fault rules for
  texts only. `graph: false` facts keep `texts` and `canvas`, and a metric for label-to-mark distance would read
  `texts` and need the marks added to `readDrawing`.
- `swapSiblings` at its medium and large sizes. The working part gives 4 and 0 pairs of same-sized siblings that
  show at 0.9, so round 1 has its small size only. A swap also shows only in the names, and the page does not show
  the source, so a person cannot tell which order was written. The next round shows the source order beside such a
  pair or leaves the flaw out.
- Natural pairs chosen by entrant. Round 1's 12 natural pairs are the first the seed gives, and none sets `stm`
  against `mermaid13`. The next round asks for pairs of named entrants.
- A soft corner as STM draws it. A new corner on an STM drawing is a quarter circle of the radius of STM's corners,
  and STM's own narrow steps are longer than they are wide.
- A text's ink in the facts. `textOf` in `lib/extract.mjs` boxes a text's content, which for some labels is a padded
  element, and the page draws every text in its own narrower font. A pick page therefore shows a label's gap to a
  line or a node up to some px larger than the metrics measure it. `labelOff` allows for it and the natural pairs
  do not. The fix is to box the glyphs in the extractor and to draw each text as wide as its box.
- An entrant for a past STM release. `lib/stm-command.mjs` takes the path of any `stm`, and no release was run.
- A fit of weights. The analysis counts and gives intervals, and fits nothing, on purpose: the published work warns
  to fit few weights and to retest with new picks after each change.
- Text faults depend on the fonts Chromium has. STM measures text with its own tables for a font this machine may
  not have, so `textClipped` and `textOffCanvas` on STM's drawings can be Chromium's fallback font and not STM's.
