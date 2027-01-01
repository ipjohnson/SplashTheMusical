# splash_the_musical

Mermaid diagrams in Dart and Flutter, drawn the way mermaid.js draws them, with no browser and no web view.

This package is [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical) (STM), the .NET library, transpiled
to Dart by [InauguralSwim](https://github.com/ipjohnson/InauguralSwim). It parses Mermaid text into a typed model,
writes the model back as Mermaid text, and renders it to SVG. Each release is held to the SVGs that the .NET package of
the same version draws. Its API can change before 1.0.

## Install

The package is not on pub.dev. Each release of SplashTheMusical adds a commit to its branch `dart` with the tag
`dart-v<version>`, and an app depends on the package by git:

```yaml
dependencies:
  splash_the_musical:
    git:
      url: https://github.com/ipjohnson/SplashTheMusical
      ref: dart-v<version>
      path: splash_the_musical
```

The package needs Dart 3.0 or later and has no dependency.

## Render

```dart
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final svg = renderSvg('''
flowchart TD
  A[Order placed] --> B{In stock?}
  B -->|yes| C[Ship]
  B -->|no| D[Back-order]
''');
  print(svg);
}
```

`renderSvg`, `render`, `parse`, `tryParse`, `write` and `expandAnimation` take a string and optional named `options`, and
use `Mermaid.default_` unless they are given another `mermaid`. `renderDocument` and `renderDocumentSvg` do the same for a
document that `tryParse` or `parse` gave, and `resolveStyles` and `resolveTypeStyles` for the styles of a document or of a
diagram type, which `RenderOptions.styles` takes. `createMermaid` makes a `Mermaid` of the parts it is given, such as an
`IIconProvider`, an `ITextMeasurer` or `Mockup.module`, and the default of each part left out. `mermaidValue` turns what
`jsonDecode` gives into the `MermaidValue` of a site config. A source that does not parse throws `MermaidParseException`.

`SchemaModules` has the modules of the diagram types that `Mermaid.default_` does not have, such as `SchemaModules.avro`,
`SchemaModules.graphQL`, `SchemaModules.protobuf`, `SchemaModules.sql`, `SchemaModules.xsd` and `SchemaModules.wsdl`, and `SchemaModules.all`.
`createMermaid(modules: [SchemaModules.avro])` makes a `Mermaid` that draws Avro schemas.

`lookPaint(fill, stroke)`, `textMetrics(width, ascent, descent)` and `mermaidIcon(body, width: 24, height: 24)` make the
values a look, an `ITextMeasurer` and an `IIconProvider` give. `timeSpanFromSeconds` makes the `TimeSpan` of
`ResourceLimits.renderDeadline`, and `animationFrameAt` and `animationStateAt` give an `AnimatedSvg` at a time in
seconds. The library also exports `CancellationToken`, which an `ILayoutEngine` takes, `TimeSpan`, and the public types of
the .NET API, such as `RenderOptions`, `MermaidDocument` and the documents of each diagram type.

The other members of those types are the transpiled .NET API. A method that .NET overloads is named by its parameter
types, as `renderSvgMermaidDocumentRenderOptionsCancellationToken`, a span of characters is a `Uint16List` with an
offset and a length, and `Default` is `default_`. The libraries `package:splash_the_musical/core.dart` and
`package:splash_the_musical/layout.dart` export every type of the core and of the layout project.

flutter_svg draws STM's attribute output, `SvgOutput.attributes` of `RenderOptions.output`, which writes its styles as
attributes in place of a stylesheet.

## Licence

MIT. `THIRD-PARTY-NOTICES.md` lists the code STM is derived from and the licence of each.
