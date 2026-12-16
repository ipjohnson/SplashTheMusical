# Layout research

Experiments toward a layout engine for small, text-authored diagrams. This is research code that shows what works. It
is not the engine. ipjohnson/SplashTheMusical#824 holds everything it found, with the numbers and the reasons.
[BRIEF.md](BRIEF.md) is the brief the work started from, and [AGENTS.md](AGENTS.md) holds its rules.

The project is not part of `SplashTheMusical.slnx`, so the build and CI of the repository do not see it.

## What is here

| Path | What it is |
|---|---|
| `src/LayoutResearch/TreeLayout.cs` | The tree path: a tidy-tree placement with orthogonal traces, each rule a switch. |
| `src/LayoutResearch/Forest.cs` | The test that sends a diagram to the tree path. |
| `src/LayoutResearch/LayeredLayout.cs` | The general path: ranks, an order found by search, ports, tracks, compaction. |
| `src/LayoutResearch/Cleanup.cs` | The slide rules, applied to finished traces. |
| `src/LayoutResearch/Scorer.cs` | The gate and the scores. It reads geometry only, so it scores any layout. |
| `src/LayoutResearch/Sheet.cs` | SVG output, and the page a person judges drawings on. |
| `src/LayoutResearch/Model.cs` | The diagram model and the reader of the data set. |
| `src/LayoutResearch/Program.cs` | The experiments, one command each. Its first comment lists them. |
| `tools/harvest.py` | Finds public flowcharts with GitHub code search and fetches them. |
| `tools/pack.py` | Packs parsed flowcharts into the data set. |
| `tools/survey.py` | The survey of the data set. `shape.py` and `signals.py` are its two earlier forms. |
| `docs/survey.txt` | The survey's output on 21,806 flowcharts. |
| `docs/azure-compaction.png` | The corpus case `flowchart/ms-azure-samples-chat-with-your-data-solution-accelerator-3` at compaction 0, 0.5 and 1. |
| `data/index.tsv` | Where each flowchart of the data set lives: repository, path, commit and fence. |
| `data/licenses.tsv` | The licence GitHub reports for the first 3,500 repositories. |
| `data/picks.json` | The owner's picks between drawings, by diagram id. |
| `tests/SplashTheMusical.Conformance/LayoutResearchTools.cs` | The two tools that touch STM: one writes graphs with measured sizes, one times layouts. |

Each source file starts with what it does, why, and which paper each part comes from or that it is our own. No paper
was open while the code was written. A citation names where an idea is published, from memory or from a search summary,
and should be checked before it is relied on.

## The data set is not in git

`data/flowcharts-NNN.jsonl.gz` holds 31,202 flowcharts from 15,611 public repositories. Most of those repositories
declare no licence, so the sources are not committed and `.gitignore` keeps them out. `data/index.tsv` says where each
one lives.

On the machine the research ran on, the data set is in `~/layout-research-seed/data`. Copy the `flowcharts-*.jsonl.gz`
files into `data/` here. To build it again from nothing:

```bash
python3 -I tools/harvest.py /tmp/harvest                    # about 80 minutes, mostly GitHub's search limit. Needs gh.
STM_HARVEST_DIR=/tmp/harvest/flowchart dotnet run -c Release --project tests/SplashTheMusical.Conformance -- \
  --filter "FullyQualifiedName=SplashTheMusical.Conformance.LayoutResearchTools.WritesFactsWhenAsked"
python3 -I tools/pack.py /tmp/harvest research/layout       # writes data/flowcharts-NNN.jsonl.gz
```

A new harvest finds other files than the one of 2026-12-15, so its numbers will differ a little.

## Run it

```bash
cd research/layout
dotnet run -c Release --project src/LayoutResearch -- data score                 # the tree path, every variant
dotnet run -c Release --project src/LayoutResearch -- data sheet out.html spine  # a page of drawings to judge
dotnet run -c Release --project src/LayoutResearch -- data layered 0 100         # the layered path, up to 100 nodes
dotnet run -c Release --project src/LayoutResearch -- data layered 0 5000 101    # the layered path, over 100 nodes
```

`layered` prints a hash of every coordinate it drew. A change that should not move any drawing must leave it as it is.
On the data set of 2026-12-15, `layered 0 100` gives `d42393801bc0eb11`.

## The format of the data set

Each line of a `flowcharts-NNN.jsonl.gz` file is one flowchart as JSON:

| Field | Meaning |
|---|---|
| `id` | The first 20 hex digits of the SHA-256 of the source text. |
| `repo` | The repository the source comes from, as `owner/name`. |
| `direction` | `TB`, `LR`, `BT` or `RL` from the header, or empty when the header gives none. `TD` is written as `TB`. |
| `source` | The flowchart's source text. |
| `nodes` | Each node's `id`, `label`, `shape`, and its measured `width` and `height` in pixels when known. `declared` is the offset in `source` where the id first stands as a whole token, or -1. |
| `edges` | Each edge's `from` and `to` ids, the marker at each end in `fromEnd` and `toEnd` (`none`, `arrow`, `circle` or `cross`), its `line` (`solid`, `dotted`, `thick` or `invisible`), its `label`, and the label's measured `labelWidth` and `labelHeight` when known. An end may be a group's id. |
| `groups` | Each subgraph's `id`, `label` and `members`, the ids of the nodes and groups it holds directly. |

The lines carry no position. Sizes were measured from the label text and the shape by STM, and the position each box had
in STM's own layout was left out.

`declared` is an approximation: it is found by searching the source for the id, so an id that also appears inside an
earlier label is placed too early. The order of `edges` in a line is not the order of the source. A label's line breaks
are flattened to spaces.

A repository can contribute many flowcharts. Wherever a share is computed, at most three of one repository are used, so
one project does not dominate.

## What this is not

It is research code. It allocates freely, keeps counters in static fields, and is not thread safe. It is not written in
the subset the layout project is held to. `BRIEF.md` and `docs/survey.txt` restate numbers of the data set, which the
repository's rules keep out of committed files, so they are records of this branch and not files for main.
