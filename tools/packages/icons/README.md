# splash-the-musical-icons

Icons for [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical) in node and in a web page, so a diagram or
a mockup that names a common icon draws it. It holds the four Iconify icon packs of the .NET package
`SplashTheMusical.IconPacks`,
byte for byte, and looks a name up as its `BundledIcons` does, so a diagram gives the same SVG in node as in .NET. Its
API can change before 1.0.

| Prefixes | Set | Licence | What it holds |
|---|---|---|---|
| `material-symbols` | Material Symbols, Google | Apache-2.0 | The 600 icons Google Fonts ranks most popular, filled and outline, as `inbox` and `inbox-outline` |
| `logos` | SVG Logos, Gil Barbara | CC0-1.0 | The logos whose names start with `aws`, `azure`, `docker`, `google-cloud`, `kubernetes`, `microsoft-azure` or `terraform` |
| `fa`, `fas` | Font Awesome Free Solid, Fonticons | CC-BY-4.0 | The solid icons of 25 categories, such as Interfaces, Arrows and Status, and the ones mermaid's docs use |
| `fab` | Font Awesome Free Brands, Fonticons | CC-BY-4.0 | 34 common brands, such as `github` and `aws` |

`icons.txt` in the repository's `src/SplashTheMusical.IconPacks/Generated` lists every name. The packs are in `packs`,
and `packs/packs.json` names the file of each prefix.

## Use it

Give `BundledIcons.default_` to a `Mermaid` of the npm package `splash-the-musical`:

```js
import { createMermaid, renderSvg } from 'splash-the-musical';
import { BundledIcons } from 'splash-the-musical-icons';

const mermaid = createMermaid({ icons: BundledIcons.default_ });
const svg = renderSvg('architecture-beta\n  service fn(logos:aws-lambda)[Function]', undefined, mermaid);
```

A name is looked up in the wrapped provider first, `IconRegistry.default_` unless `new BundledIcons(provider)` gives
another, so mermaid's architecture icons and a host's own packs still resolve, and a host's pack of the same prefix
wins. A name is split as `prefix:name`, `@provider:prefix:name` or `prefix-name`. Each pack is read from its file on
the first lookup of one of its prefixes, once per process, so this entry needs node's `fs`.

## In a web page

The subpath `splash-the-musical-icons/browser` uses no node module. `bundledIcons` is a loader for `<stm-diagram>` of
the npm package `splash-the-musical-viewer`:

```js
import { stmIcons } from 'splash-the-musical-viewer';
import { bundledIcons } from 'splash-the-musical-icons/browser';

stmIcons.use(bundledIcons);
```

`bundledIcons(prefix)` answers the Iconify JSON of the prefix's pack, or null for a prefix outside the bundle. It
imports each pack with a dynamic `import()`, so a bundler such as Vite, webpack or esbuild with `--splitting` makes
each pack a file of its own, loaded on the first use of one of its prefixes. The packs are 433 KB, 325 KB, 177 KB and
27 KB of JSON. `bundledPrefixes` lists the prefixes.

The npm `stm` of `splash-the-musical-cli` draws these icons.

## The licences

STM's code in this package is MIT. The icons keep their licences: Material Symbols under the Apache License 2.0, SVG
Logos under CC0 1.0, and Font Awesome Free's icons under CC BY 4.0. Each set is cut down from the version
`THIRD-PARTY-NOTICES.md` gives, which also holds each copyright and licence. The licences grant no trademark rights:
the logos and brands are their owners' marks.
