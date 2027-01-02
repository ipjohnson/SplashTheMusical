# Figure corpus

The cases of STM's own diagram type `figure`, which [docs/figure.md](../../docs/figure.md) designs. mermaid.js has no such
type, so a case has no oracle files, and the conformance harness, which reads `.mmd` cases, does not read these. Each
case is a `.figure` file, and its subject is made up.

| Case | What it holds |
|---|---|
| `pull-request` | A small life cycle, the example of docs/figure.md: a path with a point and its other answer, a joined line with a text for each source, and an edge from `any` |
| `online-order` | A large life cycle with a row above the path, a block with two names, a block with rows and a note, edges that split, and an edge that leaves a joined line |
| `library-loan` | The edges that need a way of their own: from a block of the row, from one side to the other, from a block to itself, between neighbours of a side and back, and from `any` into the path |
| `repair-desk` | A path to the right, with long texts on its hops and its edges |
| `book-donation` | Questions over outcomes: 20 answers of 5 questions in groups, which lead to 7 outcomes with rows of two headings, a role and a mark, an answer in double quotes, and a `trace` |
| `flat-dough` | The smallest use of questions: 5 answers of 2 questions, 3 outcomes, no role and no `trace` |
| `garden-plot` | A path with a table under it: three columns, a first row that names them, a cell of two lines and notes under the table |
| `letter-round` | Code and bold words in each kind of text: the subtitle, the legend, sentences, notes, hops, edges, the source and what is left out |
| `parcel-ways` | The track example of docs/figure.md: 3 tracks with groups of stages, a track that passes three stages, a line back and a table |
| `release-ways` | 3 ways to release a program: what waits and what ends beside a stage, 2 lines back in one track, and a stage with rows |
| `two-reviews` | 2 tracks, one of which passes two stages, with a wait beside a stage and 2 lines back |
| `six-breads` | 6 tracks, where the blocks are narrow, and one track goes on past the last stage it has |
| `late-ferry` | Lanes on one clock with everything that STM draws of them today: spans that start one another across 3 lanes, a wait in the tone of its role, a span that runs on, a moment alone and one that fails, and a note beside a lane |
| `night-outage` | Lanes on one clock with dates: a day of an incident with a quiet part of 8 hours, a strip of the whole day, 2 panels with a break, moments that lead to other lanes, one of them of the source's own kind, and callouts at a time and at a span |
| `poster-printers` | Lanes on one clock of minutes: 3 printers as the rows of one lane, orders that overlap in a lane with no rows, a count with a limit, a span that runs on, and a mark |
| `office-lift` | Lanes on one clock with a strip and panels: a day to scale with two busy minutes that are as thin as a line on it, a panel with ticks of 20 seconds for each, and a break of 8 and a half hours between them |
| `web-shop` | The map example of docs/figure.md: 4 groups, two of them in a group, a store and 2 routes |
| `concert-ticket` | A map of 5 groups with a `below` and 3 routes, where two groups use a third |
| `weather-warning` | A large map: 4 groups and 15 parts with sentences of up to 4 lines, a heading, a role, a mark, a store, two folders and a note of a part |
| `bike-repair` | A map with a step that two routes share, rows of a group and of a store, and a route whose name is one long word |
| `tenant-project` | The nesting of docs/figure.md: two chains of two holders, a card in each, and one block in both with rows |
| `street-market` | Two chains with 3 blocks in both, which sit in different holders. One of them holds 2 others. A holder that only one chain has, a mark, and a note |
| `photo-sorter` | What a program may reach: frames that it may read and frames that it may change, each with exceptions of a role of their own, and a block in one chain and one in both that outlive their holder |

`FigureCorpusTests` in `tests/SplashTheMusical.Tests/Figure` reads every `.figure` file here. Each one parses without
an error or a warning, and is written back as the same figure by the writer and by `stm format`, which prints its own
text again the second time. A new file needs no change to a test. `FigureReaderTests` there holds the text of
`pull-request`, of `parcel-ways`, of `web-shop` and of `tenant-project` to the examples in docs/figure.md.
`FigureRoutesTests` and `FigureRenderTests` lay each path out down and to the right, without the frame and with it.
`FigureTracksTests` lays out the cases with tracks, `FigureQuestionsTests` the cases with questions, `FigureMapTests`
the cases with a map and `FigureNestTests` those with blocks inside blocks. All hold the layout to
`FigureLayoutCheck`. `FigureTableTests` holds the table of `garden-plot` to its columns.
`FigureRenderTests` and `FigureQuestionsTests` draw each case in every look and both SVG outputs, and `FigureSvgs`
writes the attribute output that the flutter probe draws. `FigureLanesTests` holds what the reader keeps of lanes. STM
does not draw a count or a callout yet, so `night-outage` and `poster-printers` are not drawn as they are.
`FigureLanePlacesTests` lays them out without those parts.
