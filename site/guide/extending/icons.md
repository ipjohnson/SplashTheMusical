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
registry of `IconRegistry.Default`'s packs and the new ones:

```csharp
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

`FromIconifyJson` registers the pack under the set's own `prefix` unless the second argument names another. A later
pack with the same prefix replaces an earlier one. With dependency injection, register the registry as the
`IIconProvider`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;
using SplashTheMusical.Icons;

var services = new ServiceCollection();
services.AddSingleton<IIconProvider>(IconRegistry.Default.With(IconPack.FromIconifyJson(File.ReadAllText("logos.json"))));
services.AddSplashTheMusical();

using var provider = services.BuildServiceProvider();
string svg = provider.GetRequiredService<IMermaid>().RenderSvg("architecture-beta\n  service api(logos:aws)[API]");
```

## A provider of your own

A host implements `IIconProvider` when its icons live elsewhere, such as in a database it loads at startup. `GetIcon`
gets the name as the diagram writes it, with its prefix, and returns `null` for a name it does not know:

```csharp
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

A provider of your own replaces `IconRegistry.Default`. An architecture diagram still finds its built-in icons, which
mermaid.js registers whatever the host does, and a tree view still finds its `folder` and `file`.

## What STM guarantees

- Each icon's SVG is sanitized once, when the `MermaidIcon` is made. Sanitizing turns each `style` declaration of a
  presentation attribute into that attribute and removes every element and attribute outside STM's allowlists, such
  as `script`, `foreignObject`, event handlers, links and images. `MermaidIcon.Removed` lists what it removed.
- `IconRegistry` and `IconPack` are immutable and thread safe. `With` returns a new registry.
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
