# Compact output

`LookOptions.CompactOutput` writes a smaller SVG that draws the same picture, in the
[stylesheet output](./stylesheet-output) and the [attribute output](./attribute-output) alike. It is an option of a
look. Each of [STM's own looks](./looks) turns it on, and `MermaidJsLook`, the look with none named, leaves it off and
writes what mermaid.js writes.

A look that turns it on and changes nothing else draws mermaid.js's diagrams smaller:

::: code-group

```csharp [C#]
using SplashTheMusical;
using SplashTheMusical.Looks;

var mermaid = new Mermaid(new MermaidOptions { Look = "compact" }, looks: [new CompactLook()]);
string small = mermaid.RenderSvg("flowchart LR\n  a[Order] --> b[Ship]");
string full = Mermaid.Default.RenderSvg("flowchart LR\n  a[Order] --> b[Ship]");
Console.WriteLine($"{small.Length} characters, against {full.Length}");

sealed class CompactLook : IDiagramLook
{
	public string Name => "compact";

	public MermaidValue? ConfigDefaults => null;

	public LookOptions Options { get; } = new() { CompactOutput = true };
}
```

```ts [TypeScript]
import { LookOptions, MermaidOptions, createMermaid, renderSvg, type IDiagramLook } from 'splash-the-musical';

class CompactLook implements IDiagramLook {
	readonly name = 'compact';
	readonly configDefaults = null;
	readonly themes = null;
	readonly classes = [];
	readonly options = new LookOptions();

	constructor() {
		this.options.compactOutput = true;
	}
}

const options = new MermaidOptions();
options.look = 'compact';
const mermaid = createMermaid({ options, looks: [new CompactLook()] });
const small = renderSvg('flowchart LR\n  a[Order] --> b[Ship]', undefined, mermaid);
const full = renderSvg('flowchart LR\n  a[Order] --> b[Ship]');
console.log(`${small.length} characters, against ${full.length}`);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

final class CompactLook implements IDiagramLook {
  @override
  String get name => 'compact';

  @override
  MermaidValue? get configDefaults => null;

  @override
  IThemeProvider? get themes => null;

  @override
  List<LookClass> get classes => const [];

  @override
  final LookOptions options = LookOptions()..compactOutput = true;
}

void main() {
  final mermaid = createMermaid(options: MermaidOptions()..look = 'compact', looks: [CompactLook()]);
  final small = renderSvg('flowchart LR\n  a[Order] --> b[Ship]', mermaid: mermaid);
  final full = renderSvg('flowchart LR\n  a[Order] --> b[Ship]');
  print('${small.length} characters, against ${full.length}');
}
```

:::

A look of your own turns it on beside its other options, as [Looks and colour schemes](./extending/looks) shows.

## What it leaves out

| Part | The compact output | Why the picture is the same |
|---|---|---|
| Definitions | A `marker`, `filter`, gradient, `clipPath` or `mask` only where an attribute or a rule names its id | A definition draws only where it is named |
| Numbers | Coordinates and lengths to 2 decimals, and the factors of `scale()`, `matrix()`, `skewX()` and `skewY()` to 6 | A coordinate moves by at most 0.005 units |
| Class names | Each class name of an element once | A class is a set of names, so each selector matches the same elements |
| Empty groups | No `g` or `defs` without anything drawn inside and whose id nothing names | An element with nothing inside draws nothing |
| Arrowhead clips | In the attribute output, one `clipPath` per arrowhead shape rather than one per arrowhead | Each arrowhead draws the shape in its own transform |

The large benchmark flowchart is 21% smaller in the stylesheet output and 30% smaller in the attribute output. Gantt,
pie, quadrant, info and ZenUML diagrams save under 5%, because they have neither markers nor long numbers.

## What STM guarantees

- CI draws both outputs of every corpus case without and with the option, in Chromium, and fails when a compact SVG
  scores under 0.99 against the full one. It has no exceptions.
- The stylesheet is the same as without the option.
- A render with the option and one without share the [style cache](./extending/style-cache) safely: neither gets the
  other's bytes.

## What it does not do

- It does not shorten the stylesheet. A look that wants a short stylesheet supplies short rules.
- It does not drop the `class` attributes of the attribute output, whose styles are already resolved, or write
  `SvgOutput.FontFamily` once on the root rather than on each `text`.
- A definition or an empty group whose id nothing in the SVG names is left out, so a host script that looks one up by
  its id finds nothing.
