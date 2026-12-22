# splash_the_musical_viewer example

Draws the first corpus case of every diagram type STM draws, a diagram with icons from the asset set
`assets/icons/demo.json` and the still of an animated flowchart, each with `StmDiagram`. The edit button of the app bar
opens the drawn source in `StmSourceEditor`, where the diagram draws again as the source is typed. It runs on every
platform Flutter targets.

The corpus cases, the animated flowchart, Liberation Sans and Liberation Mono are copied into the app and not committed,
so prepare it first from the repository's root:

```bash
mise run transpiled                         # writes the pub package splash_the_musical
viewers/flutter/tool/prepare-example.sh     # copies the cases and the fonts
cd viewers/flutter/example && flutter run
```
