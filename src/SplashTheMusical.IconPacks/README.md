# SplashTheMusical.IconPacks

Icons for [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical), so a diagram or a mockup that names a
common icon draws it. The package holds four Iconify icon packs, cut down from their sets:

| Prefixes | Set | Licence | What it holds |
|---|---|---|---|
| `material-symbols` | Material Symbols, Google | Apache-2.0 | The 600 icons Google Fonts ranks most popular, filled and outline, as `inbox` and `inbox-outline` |
| `logos` | SVG Logos, Gil Barbara | CC0-1.0 | The logos whose names start with `aws`, `azure`, `docker`, `google-cloud`, `kubernetes`, `microsoft-azure` or `terraform` |
| `fa`, `fas` | Font Awesome Free Solid, Fonticons | CC-BY-4.0 | The solid icons of 25 categories, such as Interfaces, Arrows and Status, and the ones mermaid's docs use |
| `fab` | Font Awesome Free Brands, Fonticons | CC-BY-4.0 | 34 common brands, such as `github` and `aws` |

`icons.txt` in the repository's `src/SplashTheMusical.IconPacks/Generated` lists every name. The package is AOT
compatible, depends on `SplashTheMusical` alone, and works in the browser. The npm package `splash-the-musical-icons`
holds the same packs for node.

## Use it

Give `BundledIcons.Default` to a `Mermaid`:

```csharp
using SplashTheMusical;
using SplashTheMusical.IconPacks;

var mermaid = new Mermaid(icons: BundledIcons.Default);
var svg = mermaid.RenderSvg("architecture-beta\n  service fn(logos:aws-lambda)[Function]");
```

Or register it in a container after `AddSplashTheMusical`:

```csharp
services.AddSplashTheMusical();
services.AddBundledIcons();
```

A name is looked up in the wrapped provider first, `IconRegistry.Default` unless another is given, so mermaid's
architecture icons and a host's own packs still resolve, and a host's pack of the same prefix wins. Each pack is
decoded on the first lookup of one of its prefixes.

## The licences

STM's code in this package is MIT. The icons keep their licences: Material Symbols under the Apache License 2.0, SVG
Logos under CC0 1.0, and Font Awesome Free's icons under CC BY 4.0. Each set is cut down from the version
`THIRD-PARTY-NOTICES.md` gives, which also holds each copyright and licence. The licences grant no trademark rights:
the logos and brands are their owners' marks.
