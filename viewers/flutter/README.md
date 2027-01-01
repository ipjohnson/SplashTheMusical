# splash_the_musical_viewer

The Flutter viewer of [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical). `StmDiagram` draws a Mermaid
or mockup source with pan, zoom and fit, and renders it in an isolate with the Dart package `splash_the_musical`. It
needs no browser, no web view and no server. It is an alpha.

## Install

The packages are not on pub.dev. Each release of SplashTheMusical adds a commit to its branch `dart` with the tag
`dart-v<version>`, and an app depends on the viewer by git:

```yaml
dependencies:
  splash_the_musical_viewer:
    git:
      url: https://github.com/ipjohnson/SplashTheMusical
      ref: dart-v<version>
      path: splash_the_musical_viewer
```

pub resolves `splash_the_musical` from the same tag.

## Draw

```dart
import 'package:flutter/widgets.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

Widget diagram() => const StmDiagram(source: 'flowchart LR\n  A[Start] --> B[Done]');
```

The labels are sized with the widths of Liberation Sans, and the drawing names that family. The package bundles no
font, so an app that wants the text to fit registers Liberation Sans itself. The repository's `docs/viewers.md`
describes the controller, the input, the icons and the animation player.

An OpenAPI spec is drawn one level at a time. A tap on a row drills into its level, and a tap on a crumb, Escape or
Back goes up. `StmDiagramController.trail` gives the trail of the level drawn, and `setTrail` moves to another.

A JSON, YAML or TOML document is drawn as an outline. A tap on a row with `+` or `–` opens or closes it in place, and a
tap on a row with `›` makes it the top. `StmDiagramController.openInPlace` and `closeInPlace` do so by the row's trail,
and `openRows` lists the rows open. Tab goes through the rows of both, and Enter does what a tap does.

## Avro schemas

An Avro schema is drawn one level at a time too. A `StmDiagram` with no `renderer` does not draw one, so that an app
without Avro schemas does not carry the code. An app that has them adds the type's module to a `StmRenderer`, which
several widgets may share:

```dart
import 'package:flutter/widgets.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

final renderer = StmRenderer(modules: [SchemaModules.avro]);

Widget schema(String avsc) => StmDiagram(source: 'avro\n$avsc', renderer: renderer);
```

`SchemaModules.graphQL` draws a GraphQL schema, `SchemaModules.protobuf` a `.proto` file, `SchemaModules.xsd` an XML Schema, `SchemaModules.wsdl` a WSDL, `SchemaModules.sql` the tables of a
SQL file, and `SchemaModules.all` holds every module that an app adds this way. Without the module, the widget reports an error that
names the module to add.

## Edit

```dart
Widget editor() => const StmSourceEditor(initialSource: 'flowchart LR\n  A[Start] --> B[Done]');
```

`StmSourceEditor` puts the source editor `StmSourceField` beside a `StmDiagram` of its text. The field colours the
source, underlines each problem the render reports with a wavy line, numbers its lines, undoes and redoes, and indents
with Tab. Its theme `StmSourceTheme` names the font family Liberation Mono, which the app registers as it does
Liberation Sans, or replaces.

## Licence

MIT. `THIRD-PARTY-NOTICES.md` lists the code SplashTheMusical is derived from and the licence of each.
