# Theme providers

A diagram's `theme` config names a theme, such as `dark` or `forest`, and the theme computes every colour variable
from the `themeVariables` the config gives, as mermaid.js's `getThemeVariables` does. An `IThemeProvider` holds the
themes a `Mermaid` knows. The default, `MermaidThemes.Default`, holds mermaid.js's 11: `base`, `dark`, `default`,
`forest`, `neo`, `neo-dark`, `neutral`, `redux`, `redux-color`, `redux-dark` and `redux-dark-color`.

A host adds a theme of its own, or replaces one, with a provider of its own. A diagram then names it in its front
matter, or the host names it in the site config for every diagram.

## A provider of your own

A provider gives `MermaidThemes.Default` its own themes' names and passes every other name on to it. Here the theme
`acme` is mermaid.js's `base` theme with three variables set. `base` derives the rest from them, and a variable of the
diagram's own `themeVariables` wins:

::: code-group

```csharp [C#]
using SplashTheMusical;
using SplashTheMusical.Themes;

var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
{
	["theme"] = MermaidValue.FromString("acme"),
});
var mermaid = new Mermaid(new MermaidOptions { SiteConfig = site }, themes: new AcmeThemes());
string svg = mermaid.RenderSvg("flowchart LR\n  a[Order] --> b[Ship]");

// A diagram can still name another theme.
string dark = mermaid.RenderSvg("---\nconfig:\n  theme: dark\n---\nflowchart LR\n  a --> b");

sealed class AcmeThemes : IThemeProvider
{
	private static readonly OrderedDictionary<string, MermaidValue> Acme = new()
	{
		["primaryColor"] = MermaidValue.FromString("#fff7ed"),
		["primaryBorderColor"] = MermaidValue.FromString("#c2410c"),
		["lineColor"] = MermaidValue.FromString("#9a3412"),
	};

	public bool HasTheme(string name) => name == "acme" || MermaidThemes.Default.HasTheme(name);

	public MermaidValue GetThemeVariables(string name, MermaidValue? overrides)
	{
		if (name != "acme")
		{
			return MermaidThemes.Default.GetThemeVariables(name, overrides);
		}

		var variables = new OrderedDictionary<string, MermaidValue>(Acme);
		if (overrides is { Kind: MermaidValueKind.Mapping })
		{
			foreach (var (key, value) in overrides.Entries)
			{
				variables[key] = value;
			}
		}

		return MermaidThemes.Default.GetThemeVariables("base", MermaidValue.FromEntries(variables));
	}
}
```

```ts [TypeScript]
import {
  MermaidOptions,
  MermaidThemes,
  MermaidValue,
  MermaidValueKind,
  createMermaid,
  mermaidValue,
  renderSvg,
  type IThemeProvider,
} from 'splash-the-musical';

class AcmeThemes implements IThemeProvider {
  private static readonly acme = new Map<string, MermaidValue>([
    ['primaryColor', MermaidValue.fromString('#fff7ed')],
    ['primaryBorderColor', MermaidValue.fromString('#c2410c')],
    ['lineColor', MermaidValue.fromString('#9a3412')],
  ]);

  hasTheme(name: string): boolean {
    return name === 'acme' || MermaidThemes.default_.hasTheme(name);
  }

  getThemeVariables(name: string, overrides: MermaidValue | null): MermaidValue {
    if (name !== 'acme') {
      return MermaidThemes.default_.getThemeVariables(name, overrides);
    }

    const variables = new Map(AcmeThemes.acme);
    if (overrides?.kind === MermaidValueKind.Mapping) {
      for (const [key, value] of overrides.entries) {
        variables.set(key, value);
      }
    }

    return MermaidThemes.default_.getThemeVariables('base', MermaidValue.fromEntries(variables));
  }
}

const options = new MermaidOptions();
options.siteConfig = mermaidValue({ theme: 'acme' });
const mermaid = createMermaid({ options, themes: new AcmeThemes() });
const svg = renderSvg('flowchart LR\n  a[Order] --> b[Ship]', undefined, mermaid);

// A diagram can still name another theme.
const dark = renderSvg('---\nconfig:\n  theme: dark\n---\nflowchart LR\n  a --> b', undefined, mermaid);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final mermaid = createMermaid(
    options: MermaidOptions()..siteConfig = MermaidValue.fromEntries({'theme': MermaidValue.fromString('acme')}),
    themes: AcmeThemes(),
  );
  print(renderSvg('flowchart LR\n  a[Order] --> b[Ship]', mermaid: mermaid));

  // A diagram can still name another theme.
  print(renderSvg('---\nconfig:\n  theme: dark\n---\nflowchart LR\n  a --> b', mermaid: mermaid));
}

class AcmeThemes implements IThemeProvider {
  static final Map<String, MermaidValue> _acme = {
    'primaryColor': MermaidValue.fromString('#fff7ed'),
    'primaryBorderColor': MermaidValue.fromString('#c2410c'),
    'lineColor': MermaidValue.fromString('#9a3412'),
  };

  @override
  bool hasTheme(String name) => name == 'acme' || MermaidThemes.default_.hasTheme(name);

  @override
  MermaidValue getThemeVariables(String name, MermaidValue? overrides) {
    if (name != 'acme') {
      return MermaidThemes.default_.getThemeVariables(name, overrides);
    }

    final variables = {..._acme};
    if (overrides != null && overrides.kind == MermaidValueKind.Mapping) {
      variables.addAll(overrides.entries);
    }

    return MermaidThemes.default_.getThemeVariables('base', MermaidValue.fromEntries(variables));
  }
}
```

:::

In .NET, a host with dependency injection registers the provider as the `IThemeProvider`, as
[Hosting in .NET](/guide/hosting/dotnet#extensions) shows.

## A theme in a look

A look can carry its themes in `IDiagramLook.Themes` and name one in its `ConfigDefaults`, so a host that names the look
gets the theme without a provider of its own. A theme of the look's provider wins over the `Mermaid`'s of the same
name. `ColorSchemeLook`, which [Looks and colour schemes](./looks) describes, is a look that does this.

## What STM guarantees

- A provider given to `Mermaid` replaces `MermaidThemes.Default`, so a diagram can name only the themes it answers to.
- A `theme` no theme answers to draws in `default`, as mermaid.js does, so a provider answers to `default`.
- STM keeps the variables a provider returns in the [style cache](./style-cache), by diagram type, config and provider,
  so `GetThemeVariables` is called when a diagram type and config first render, not on every render. The cache
  compares the provider by reference.
- `MermaidThemes.Default` computes each theme as mermaid.js 12.3.0 does, through STM's port of khroma, so a theme of
  your own over `base` derives its colours as mermaid.js would.

## What it does not do

- A provider is a pure function of its arguments. STM may keep what it returned for as long as the `Mermaid` lives, so
  a host whose themes change gives a new provider to a new `Mermaid`, or clears its `MermaidStyleCache`.
- A colour variable STM cannot read throws `MermaidParseException` when the render resolves the theme.
- A theme changes colours and the variables mermaid.js's themes hold, such as `fontFamily` and `radius`. It does not
  change shapes, spacing or options, which a [look](./looks) changes.
