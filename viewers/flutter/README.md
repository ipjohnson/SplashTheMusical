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

## Licence

MIT. `THIRD-PARTY-NOTICES.md` lists the code SplashTheMusical is derived from and the licence of each.
