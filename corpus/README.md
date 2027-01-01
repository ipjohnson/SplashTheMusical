# Corpus

The `.mmd` cases STM is tested on, with the mermaid.js oracle's output for each. Section 7 of
[the parity plan](../docs/mermaid-parity-plan.md) describes the corpus and the harness that reads it.

The folder `mockup` is apart from this: it holds the cases of STM's own diagram type, with Chromium as their oracle,
and [mockup/README.md](mockup/README.md) describes it.

The folder `data` is apart too: it holds the cases of STM's own type `data`, which have no oracle, and
[data/README.md](data/README.md) describes it.

The folder `figure` is apart too: it holds the figures of STM's own type `figure`, which have no oracle, and
[figure/README.md](figure/README.md) describes it.

## Layout

A case is `<type>/<source>-<name>.mmd`. `<type>` is the folder of the diagram type under `packages/mermaid/src/diagrams`
in mermaid, such as `flowchart`, `state` or `user-journey`. ZenUML, which mermaid keeps outside that folder, is
`zenuml`.

| Source | What it is | Written by |
|---|---|---|
| `docs` | The examples of mermaid's syntax docs | `mise run corpus` |
| `e2e` | The fixtures of mermaid's rendering tests | `mise run corpus` |
| `parser` | The diagram sources of mermaid's parser tests, including sources mermaid.js refuses | `mise run corpus` |
| `mermaider` | The hand-written cases, repros, gallery examples and spec test sources of ipjohnson/mermaider | Copied once |
| `stm` | Grammar edges the upstream cases leave out, each accepted or refused as the oracle says | By hand |
| `gh`, `ms` | Diagrams from public GitHub repositories under a permissive licence, `ms` from the microsoft, Azure, Azure-Samples, dotnet and MicrosoftDocs organizations | `mise run corpus-third-party` |

The `mermaider` cases are the sources of mermaider's `MjsCorpus` at commit `1d04c901808aa369c3ddfc0a057e8a0b30d6619c`,
written out by its `Export_corpus` test and copied with `node tools/corpus/corpus.mjs --add <folder> mermaider`. Of
its 4,365 sources, 3,945 are upstream cases that `mise run corpus` writes too, and 16 of the 420 others are the same
text as an upstream case. Both kinds were left out, so the corpus holds every source of mermaider once.

`SOURCE.txt` names the mermaid tag and commit the upstream cases come from, and holds mermaid's MIT license, which the
`docs`, `e2e` and `parser` cases are under.

The `gh` and `ms` cases are `<type>/<source>-<owner>-<repo>-<n>.mmd`. Each row of `third-party.tsv` pins one: its
repository, commit, path, the index from 0 of its ```` ```mermaid ````, `~~~mermaid` or `:::mermaid` fence when the file is
Markdown, the SHA-256 of its dedented text, its repository's SPDX licence, the path of that licence file and its URL.
`mise run corpus-third-party` fetches each file from raw.githubusercontent.com at its commit, and fails with the case
named when a file is gone or its text has another hash. It deletes every `gh` and `ms` case, writes the cases whose
text is not already in the corpus and starts with a diagram header, and rewrites `third-party/<owner>/<repo>` with the
licence file of each repository a case comes from, and its `NOTICE` file when the licence is Apache-2.0. A repository is
listed only when its licence is MIT, Apache-2.0, BSD-2-Clause, BSD-3-Clause, ISC, Zlib, Unlicense, CC0-1.0, CC-BY-4.0
or a public domain dedication, and its licence text covers the file the case comes from. `third-party.test.mjs` in
`tools/corpus` fails when a `gh` or `ms` case is not a row, has other text than the row's hash, or has no licence file.

Beside each case are the files the oracle in `tools/oracle` writes for it. Its README describes their formats.

| File | Per |
|---|---|
| `<name>.facts.txt` | case |
| `<name>.boxes.txt` | case mermaid.js accepts |
| `<name>.dagre.txt` | accepted flowchart, state, class and ER case |

`themes.txt`, `config.txt`, `shapes.txt` and `styles.txt` in this folder are the oracle's theme variables, default
config, shape table and stylesheets. `colors.txt` holds the results of the colour functions mermaid's themes call, which `mise run colors` writes. `curves.txt` and `markers.txt` hold d3-shape's curves, mermaid's edge paths and its edge markers, which `mise run curves` writes. `venn-layouts.txt` holds @upsetjs/venn.js's circles and text centres on the venn cases, which `mise run venn` writes. `ledger` holds the parity ledgers, which [its README](ledger/README.md) describes. `tolerances` holds the L3
and L4 tolerances of each type, which [its README](tolerances/README.md) describes. `l4/<type>.txt` holds the L4 outcome
of each case of a type, which `mise run raster` writes and [the oracle README](../tools/oracle/README.md#l4-rasters) describes.

## Refreshing

```bash
mise run corpus <mermaid checkout>   # rewrite the docs, e2e and parser cases and SOURCE.txt
mise run corpus-third-party          # rewrite the gh and ms cases and third-party/ from third-party.tsv
mise run corpus-oracle               # rewrite every facts, boxes and dagre file with the pinned mermaid.js
```

`mise run upstream-bump <version>` runs both after it moves the oracle to another mermaid. The checkout must be at the
tag of the mermaid that `tools/oracle/package.json` pins. `mise run corpus` deletes every
`docs-*`, `e2e-*` and `parser-*` case before it writes them, and leaves the other cases alone. An e2e or parser source
that is already in the corpus is left out, and so is a source whose first line is not a diagram header.

A new hand-written case goes in its type's folder with a source prefix other than `docs`, `e2e` and `parser`. Run
`mise run corpus-oracle` to write its facts.

Each facts, boxes and dagre file holds a hash of its case's text. `CorpusTests` in `tests/SplashTheMusical.Conformance`
fails when a case has no facts file, a file has no case, a boxes file is missing or left over, a hash does not match, or
a file names another mermaid than `tools/oracle/package.json` pins. It needs no Node.
