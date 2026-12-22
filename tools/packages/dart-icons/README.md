# splash_the_musical_icons

Icons for [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical) in Dart and Flutter, so a diagram or a
mockup that names a common icon draws it. It holds the four Iconify icon packs of the .NET package
`SplashTheMusical.IconPacks`, byte for byte, as Dart strings, and looks a name up as its `BundledIcons` does. An app
that does not import it pays nothing for the icons. Its API can change before 1.0.

| Prefixes | Set | Licence | What it holds |
|---|---|---|---|
| `material-symbols` | Material Symbols, Google | Apache-2.0 | The 600 icons Google Fonts ranks most popular, filled and outline, as `inbox` and `inbox-outline` |
| `logos` | SVG Logos, Gil Barbara | CC0-1.0 | The logos whose names start with `aws`, `azure`, `docker`, `google-cloud`, `kubernetes`, `microsoft-azure` or `terraform` |
| `fa`, `fas` | Font Awesome Free Solid, Fonticons | CC-BY-4.0 | The solid icons of 25 categories, such as Interfaces, Arrows and Status, and the ones mermaid's docs use |
| `fab` | Font Awesome Free Brands, Fonticons | CC-BY-4.0 | 34 common brands, such as `github` and `aws` |

`icons.txt` in the repository's `src/SplashTheMusical.IconPacks/Generated` lists every name.

## Use it

Give `BundledIcons.default_` to a `Mermaid` of the pub package `splash_the_musical`, or to the Flutter viewer's
`StmRenderer`:

```dart
import 'package:splash_the_musical/splash_the_musical.dart';
import 'package:splash_the_musical_icons/splash_the_musical_icons.dart';

final mermaid = createMermaid(icons: BundledIcons.default_);
final svg = renderSvg('architecture-beta\n  service fn(logos:aws-lambda)[Function]', mermaid: mermaid);
```

A name is looked up in the wrapped provider first, `IconRegistry.default_` unless `BundledIcons(provider)` gives
another, so mermaid's architecture icons and a host's own packs still resolve, and a host's pack of the same prefix
wins. A name is split as `prefix:name`, `@provider:prefix:name` or `prefix-name`. Each pack is parsed on the first
lookup of one of its prefixes, once per isolate.

## The licences

STM's code in this package is MIT. The icons keep their licences: Material Symbols under the Apache License 2.0, SVG
Logos under CC0 1.0, and Font Awesome Free's icons under CC BY 4.0. Each set is cut down from the version
`THIRD-PARTY-NOTICES.md` gives, which also holds each copyright and licence. The licences grant no trademark rights:
the logos and brands are their owners' marks.
