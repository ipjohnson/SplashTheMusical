# Hosting in Dart and Flutter

This page is Dart only. It covers how an app depends on the pub packages, which are not on pub.dev, the package
`splash_the_musical` in an isolate, and the Flutter widget `StmDiagram` of `splash_the_musical_viewer`.

## Depending on the packages by git

Each release of STM adds a commit to the branch `dart` of the repository with the tag `dart-v<version>`. The branch
holds three packages at its root, and an app depends on each by git at that tag, with the package's folder as its
`path`:

| Package | What it holds |
|---|---|
| `splash_the_musical` | STM transpiled from C# to Dart by InauguralSwim: the parsers, the writers and the renderers |
| `splash_the_musical_viewer` | The Flutter widget `StmDiagram`, its controller and the source editor `StmSourceEditor` |
| `splash_the_musical_icons` | The packs of .NET's `SplashTheMusical.IconPacks`: Material Symbols, SVG Logos and Font Awesome |

```yaml
dependencies:
  splash_the_musical_viewer:
    git:
      url: https://github.com/ipjohnson/SplashTheMusical
      ref: dart-v<version>
      path: splash_the_musical_viewer
```

The viewer and the icons depend on `splash_the_musical` by git at the same tag, so pub resolves all three from it, and
an app that names the viewer needs no line for `splash_the_musical`. An app without Flutter names
`splash_the_musical` alone, as [Getting started](/guide/getting-started#install) shows. Each release's packages are
held to the SVGs that the .NET package of the same version draws.

## The package splash_the_musical

`renderSvg`, `render`, `renderDocument`, `renderDocumentSvg`, `parse`, `tryParse`, `write` and `expandAnimation` take a
string, or a parsed document, and the named arguments `options` and `mermaid`. They use `Mermaid.default_` when they are
given no `Mermaid`. `createMermaid` builds one of the parts it is given, as
[Extending STM](/guide/extending/#registering-an-extension) shows, and `mermaidValue` turns what `jsonDecode` gives into
the `MermaidValue` of a site config. `resolveStyles`, `resolveTypeStyles`, `lookPaint`, `textMetrics`, `mermaidIcon`,
`timeSpanFromSeconds`, `animationFrameAt` and `animationStateAt` stand in for the C# members that .NET overloads or that
take a default, and the library exports the `CancellationToken` and `TimeSpan` they and `ILayoutEngine` take. The
package README lists them.

The library also exports the public types of the .NET API, with the members C# gives them. Another method that .NET
overloads is named by its parameter types, as `renderSvgMermaidDocumentRenderOptionsCancellationToken`, a span of
characters is a `Uint16List` with an offset and a length, and a member named by a keyword takes a trailing underscore,
as `Mermaid.default_`.

A layout can take longer than a frame, so an app renders off its UI isolate. A `Mermaid` holds what it resolved, so an
isolate that renders many diagrams keeps one, and `Isolate.run` serves a single render:

```dart
import 'dart:isolate';

import 'package:splash_the_musical/splash_the_musical.dart';

Future<void> main() async {
  final svg = await Isolate.run(() => renderSvg(source));
  print(svg);
}
```

## The widget StmDiagram

`StmDiagram` draws a Mermaid or mockup source in a Flutter app. The reader pans, zooms and fits it, and it plays an
`animation:` block. It renders in an isolate with `splash_the_musical`, and draws the
[attribute output](/guide/attribute-output) with `flutter_svg`, so it needs no browser, no web view and no server. It
is an alpha.

The sample check analyzes a block against `splash_the_musical` without Flutter, so the blocks of the widget below are
not compiled:

```dart no-compile
import 'package:flutter/widgets.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

Widget diagram(StmDiagramController controller) => StmDiagram(
  source: 'flowchart LR\n  A[Start] --> B[Done]',
  controller: controller,
  look: 'calm',
  onTap: (id) => debugPrint('tapped $id'),
);
```

A host that passes no `StmDiagramController` reads the widget's own from `StmDiagramState.controller`. The controller
fits, zooms and pans with `fit()`, `actualSize()`, `zoomTo(id)`, `zoomBy` and `panBy`, and plays an animation with
`play()`, `pause()`, `seek(seconds)`, `nextStep()` and `previousStep()`. `status` gives the render's state and its
diagnostics. The widget draws the diagram and nothing else, so the buttons and captions are the app's.

### Fonts

STM sizes the labels with the widths of Liberation Sans, and the drawing names that family. The package bundles no
font, so an app registers Liberation Sans itself, or gives the widget its own `ITextMeasurer`:

```yaml
flutter:
  fonts:
    - family: Liberation Sans
      fonts:
        - asset: fonts/LiberationSans-Regular.ttf
        - asset: fonts/LiberationSans-Bold.ttf
          weight: 700
```

### Icons

`StmAssetIcons.load` reads Iconify JSON sets from the app's assets into an `IconRegistry` before any render, so the
render isolate reads no asset. A host gives it, or an `IIconProvider` of its own, to a `StmRenderer`, which several
widgets may share:

```dart no-compile
Future<void> main() async {
  final icons = await StmAssetIcons.load(['assets/icons/brand.json']);
  final renderer = StmRenderer(icons: icons);
  runApp(App(renderer: renderer));
}
```

`StmRenderer` also takes the `textMeasurer`, `options`, `looks`, `layoutEngines` and `modules` that `createMermaid`
takes, and builds its `Mermaid` of them once in its isolate.

### Schema types that a host adds

`Mermaid.default_` and a `StmDiagram` with no `renderer` do not draw [Avro](/guide/schema-documents#avro),
[GraphQL](/guide/schema-documents#graphql), [Protobuf](/guide/schema-documents#protobuf) and
[XML](/guide/schema-documents#xml-schema) schemas and
[SQL](/guide/schema-documents#sql) files, so that an app without one does not carry the code. An app that has
one adds the module of the type, or `SchemaModules.all`:

```dart no-compile
final renderer = StmRenderer(modules: [SchemaModules.avro, SchemaModules.graphQL, SchemaModules.protobuf, SchemaModules.sql, SchemaModules.xsd, SchemaModules.wsdl]);
```

A tap on a row of a schema then opens its level, as in an OpenAPI spec. Without the module, the diagram's error names the module to
add.

### Editing a source

`StmSourceEditor` puts the source editor `StmSourceField` beside a `StmDiagram` of its text. The field colours the
source, underlines each problem the render reports, numbers its lines, undoes and redoes, and indents with Tab:

```dart no-compile
Widget editor() => const StmSourceEditor(initialSource: 'flowchart LR\n  A[Start] --> B[Done]');
```

[The viewers' design](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/viewers.md#the-flutter-viewer) is
the reference for the widget, its controller, the input, the icons and the animation player, and
[`viewers/flutter`](https://github.com/ipjohnson/SplashTheMusical/tree/main/viewers/flutter) holds the package and an
example app.
