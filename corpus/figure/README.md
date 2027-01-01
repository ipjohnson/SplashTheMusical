# Figure corpus

The cases of STM's own diagram type `figure`, which [docs/figure.md](../../docs/figure.md) designs. mermaid.js has no such
type, so a case has no oracle files, and the conformance harness, which reads `.mmd` cases, does not read these. Each
case is a `.figure` file, and its subject is made up.

| Case | What it holds |
|---|---|
| `pull-request` | A small life cycle, the example of docs/figure.md: a path with a point and its other answer, a joined line with a text for each source, and an edge from `any` |
| `online-order` | A large life cycle with a row above the path, a block with two names, a block with rows and a note, edges that split, and an edge that leaves a joined line |

`FigureCorpusTests` in `tests/SplashTheMusical.Tests/Figure` reads every `.figure` file here. Each one parses without an
error or a warning, and is written back as the same figure by the writer and by `stm format`, which prints its own text
again the second time. A new file needs no change to a test. `FigureReaderTests` there holds the text of `pull-request`
to the example in docs/figure.md.
