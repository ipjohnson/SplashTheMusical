# Agent configuration

## Project

Research into a layout engine for small, text-authored diagrams. [README.md](README.md) says what is here and how to
run it. [BRIEF.md](BRIEF.md) holds the goal, the scoring models, what the survey found and the experiments.

## Rules

- This work is independent. Every algorithm in it is written here from a published paper or from first principles. No
  session reads or ports the source of any existing layout engine, of any project and under any licence, and none
  looks at what such an engine drew.
- The owner allowed one comparison: the time of the dagre port and of the `sugiyama` package of this repository, and
  only their time. `tests/SplashTheMusical.Conformance/LayoutResearchTools.cs` measures it.
- Each source file that implements a published algorithm names the paper in its first comment: authors, title and year.
  A file with an idea of our own says so.
- The data in `data/` is input only. It holds graphs and measured sizes, and no coordinate of any layout.
- The data set stays out of git. Most of the diagram sources come from repositories that declare no licence, so
  `data/flowcharts-*.jsonl.gz` is ignored and only the list of where each source lives is committed.
- A claim about quality is a number from the scorer or a picture the owner judged. Nothing else counts as a result.
- Reports and pictures go to `.artifacts/`, which git ignores. No committed file restates what the data and code show.
- Research code may be slow and may allocate. It must be deterministic: the same input gives the same output on every
  run, with no clock, no unseeded random number and no dependence on hash order.

## Conventions

- .NET 10, C# latest, nullable enabled, warnings as errors. Tabs, Allman braces, file-scoped namespaces and `var`.
- One console project for the experiments and one test project. No package beyond the test framework.
- A picture is an SVG the code writes itself: a box with its label for a node, a polyline for an edge.
