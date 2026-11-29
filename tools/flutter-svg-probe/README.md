# flutter_svg probe

Draws STM's SVG through Flutter's `flutter_svg`, to see what a viewer without CSS draws of it.
[docs/looks-and-svg-writers.md](../../docs/looks-and-svg-writers.md) rests on it. It needs the Flutter SDK, which
`mise.toml` does not provide, and `npm ci` in `tools/oracle` for Chromium.

```bash
dotnet run --project src/SplashTheMusical.Cli -- render tools/flutter-svg-probe/classes.mmd -o /tmp/classes.svg
node tools/flutter-svg-probe/flatten.mjs "$PWD/tools/oracle" tools/flutter-svg-probe classes=/tmp/classes.svg
cp tools/flutter-svg-probe/text.svg tools/flutter-svg-probe/svg/
cd tools/flutter-svg-probe && flutter pub get && flutter test
```

`flatten.mjs` writes each SVG twice to `svg/`: as STM wrote it, and flattened, with every computed style as a
presentation attribute, each marker as a `g` of its shapes at the path's end, and no `style`, `filter` or `marker`.
It also writes Chromium's raster of the SVG to `png/`. `test/probe_test.dart` draws every file of `svg/` with
`vg.loadPicture` and writes it to `png/`. `flutter_svg` prints `unhandled element <name/>` for each element it
discards.

`text.svg` holds one line of text per attribute beside a rule at its `y`: `dy` in `em` and as a number, and three
`dominant-baseline` values.

`pubspec.yaml` pins `flutter_svg` 2.3.0, the version the findings of the design are for. `svg/`, `png/` and
`pubspec.lock` are not committed.
