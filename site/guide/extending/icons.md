# Icons

A diagram names an icon by a pack's prefix and the icon's name, such as `logos:aws`. A flowchart node takes one with
`@{ icon: "logos:aws" }`, an architecture service or group with `service api(logos:aws)[API]`, and a tree view item
with `icon(logos:react)`. An `IIconProvider` finds the icon for the name, as mermaid.js's `registerIconPacks` does in a
browser.

The default, `IconRegistry.Default`, holds mermaid.js's architecture icons under the prefix `mermaid-architecture`:
`cloud`, `database`, `disk`, `internet`, `server`, `blank` and `unknown`. A host that wants more registers its own
packs.

## Registering icon packs

`IconPack.FromIconifyJson` reads an [Iconify](https://iconify.design/) JSON icon set, such as the `icons.json` of the
npm package `@iconify-json/logos`. `new IconPack` makes a pack from icons the host writes itself. `With` gives a
registry of `IconRegistry.Default`'s packs and the new ones. TypeScript and Dart name `FromIconifyJson`,
`MermaidIcon`'s constructor and `With` by their parameters, and take every argument C# gives a default:

::: code-group

```csharp [C#]
using SplashTheMusical;
using SplashTheMusical.Icons;

var logos = IconPack.FromIconifyJson(File.ReadAllText("logos.json"));
var brand = new IconPack("brand",
[
	new("rocket", new MermaidIcon("""<path fill="currentColor" d="M12 2c3 2 5 6 5 10l-5 5-5-5c0-4 2-8 5-10z"/>""", width: 24, height: 24)),
]);
var icons = IconRegistry.Default.With(logos, brand);

var mermaid = new Mermaid(icons: icons);
string svg = mermaid.RenderSvg("""
	flowchart LR
	  a@{ icon: "brand:rocket", form: "square", label: "Launch" } --> b@{ icon: "logos:aws", label: "AWS" }
	""");
```

```ts [TypeScript]
import { readFileSync } from 'node:fs';
import { IconPack, IconRegistry, MermaidIcon, createMermaid, renderSvg } from 'splash-the-musical';

const logos = IconPack.fromIconifyJsonStringString(readFileSync('logos.json', 'utf8'), null);
const rocket = new MermaidIcon().ofStringDoubleDoubleDoubleDoubleIntBoolBool(
  '<path fill="currentColor" d="M12 2c3 2 5 6 5 10l-5 5-5-5c0-4 2-8 5-10z"/>', 24, 24, 0, 0, 0, false, false);
const brand = new IconPack('brand', [['rocket', rocket]]);
const icons = IconRegistry.default_.with_([logos, brand]);

const mermaid = createMermaid({ icons });
const svg = renderSvg(`
flowchart LR
  a@{ icon: "brand:rocket", form: "square", label: "Launch" } --> b@{ icon: "logos:aws", label: "AWS" }
`, undefined, mermaid);
```

```dart [Dart]
import 'dart:io';

import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final logos = IconPack.fromIconifyJsonStringString(File('logos.json').readAsStringSync(), null);
  final rocket = MermaidIcon.ofStringDoubleDoubleDoubleDoubleIntBoolBool(
      '<path fill="currentColor" d="M12 2c3 2 5 6 5 10l-5 5-5-5c0-4 2-8 5-10z"/>', 24, 24, 0, 0, 0, false, false);
  final brand = IconPack('brand', [('rocket', rocket)]);
  final icons = IconRegistry.default_.with_([logos, brand]);

  final mermaid = createMermaid(icons: icons);
  print(renderSvg('''
flowchart LR
  a@{ icon: "brand:rocket", form: "square", label: "Launch" } --> b@{ icon: "logos:aws", label: "AWS" }
''', mermaid: mermaid));
}
```

:::

`FromIconifyJson` registers the pack under the set's own `prefix` unless the second argument names another. A later
pack with the same prefix replaces an earlier one. In .NET, a host with dependency injection registers the registry as
the `IIconProvider`, as [Hosting in .NET](/guide/hosting/dotnet#extensions) shows. The viewers take icons their own
way: [`<stm-diagram>`](/guide/hosting/typescript#icons) as Iconify JSON sets and loaders, and
[`StmDiagram`](/guide/hosting/dart#icons) as an `IIconProvider` from the app's assets.

## A provider of your own

A host implements `IIconProvider` when its icons live elsewhere, such as in a database it loads at startup. `GetIcon`
gets the name as the diagram writes it, with its prefix, and returns `null` for a name it does not know:

::: code-group

```csharp [C#]
using SplashTheMusical;
using SplashTheMusical.Icons;

var mermaid = new Mermaid(icons: new StatusIcons());
string svg = mermaid.RenderSvg("flowchart LR\n  a@{ icon: \"status:ok\", label: \"Build\" }");

sealed class StatusIcons : IIconProvider
{
	private readonly Dictionary<string, MermaidIcon> _icons = new(StringComparer.Ordinal)
	{
		["status:ok"] = new("""<circle cx="8" cy="8" r="7" fill="#16a34a"/>"""),
		["status:failed"] = new("""<circle cx="8" cy="8" r="7" fill="#dc2626"/>"""),
	};

	public MermaidIcon? GetIcon(string name) => _icons.GetValueOrDefault(name);
}
```

```ts [TypeScript]
import { MermaidIcon, createMermaid, renderSvg, type IIconProvider } from 'splash-the-musical';

function circle(fill: string): MermaidIcon {
  return new MermaidIcon().ofStringDoubleDoubleDoubleDoubleIntBoolBool(
    `<circle cx="8" cy="8" r="7" fill="${fill}"/>`, 16, 16, 0, 0, 0, false, false);
}

class StatusIcons implements IIconProvider {
  private readonly icons = new Map<string, MermaidIcon>([
    ['status:ok', circle('#16a34a')],
    ['status:failed', circle('#dc2626')],
  ]);

  getIcon(name: string): MermaidIcon | null {
    return this.icons.get(name) ?? null;
  }
}

const mermaid = createMermaid({ icons: new StatusIcons() });
const svg = renderSvg('flowchart LR\n  a@{ icon: "status:ok", label: "Build" }', undefined, mermaid);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final mermaid = createMermaid(icons: StatusIcons());
  print(renderSvg('flowchart LR\n  a@{ icon: "status:ok", label: "Build" }', mermaid: mermaid));
}

MermaidIcon circle(String fill) => MermaidIcon.ofStringDoubleDoubleDoubleDoubleIntBoolBool(
    '<circle cx="8" cy="8" r="7" fill="$fill"/>', 16, 16, 0, 0, 0, false, false);

class StatusIcons implements IIconProvider {
  final Map<String, MermaidIcon> _icons = {
    'status:ok': circle('#16a34a'),
    'status:failed': circle('#dc2626'),
  };

  @override
  MermaidIcon? getIcon(String name) => _icons[name];
}
```

:::

A provider of your own replaces `IconRegistry.Default`. An architecture diagram still finds its built-in icons, which
mermaid.js registers whatever the host does, and a tree view still finds its `folder` and `file`.

## What STM guarantees

- Each icon's SVG is sanitized once, when the `MermaidIcon` is made. Sanitizing turns each `style` declaration of a
  presentation attribute into that attribute and removes every element and attribute outside STM's allowlists, such
  as `script`, `foreignObject`, event handlers, links and images. `MermaidIcon.Removed` lists what it removed.
- `IconRegistry` and `IconPack` are immutable, so they are thread safe in .NET. `With` returns a new registry.
- `FromIconifyJson` resolves each alias to its parent's body with the alias's size, rotation and flips, as Iconify does,
  and reads the JSON with no reflection.
- An icon no provider has is drawn as mermaid.js's unknown icon, and the render adds a warning to
  `RenderOptions.Diagnostics`.

## What it does not do

- STM downloads no icon pack. The host reads the JSON.
- An icon set's fields other than `prefix`, `icons`, `aliases` and the default `width`, `height`, `left` and `top` are
  skipped, such as its `info` and `categories`.
- `GetIcon` of `IconRegistry` reads a name as `prefix:name`, `@provider:prefix:name` or `prefix-name`. A name without a
  prefix finds nothing.
- Malformed JSON, or a set with no prefix when none is given, throws `FormatException`.
