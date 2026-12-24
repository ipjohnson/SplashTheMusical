# Limits for untrusted input

STM is built to render diagrams that someone else wrote. Every call has a deadline and size limits by default, a
`CancellationToken` stops it, and the SVG is written through an allowlist, so a source cannot put script or a remote
resource into it. STM never fetches an image or a font.

## Limits and cancellation

::: code-group

```csharp [C#]
using SplashTheMusical;

// The default limits: a 5 second RenderDeadline, 5,000 elements, 20,000 nodes after layout and the others below.
string svg = Mermaid.Default.RenderSvg(source);

// A token stops the call while it parses, lays out or draws, with OperationCanceledException.
using var request = new CancellationTokenSource(TimeSpan.FromSeconds(30));
svg = Mermaid.Default.RenderSvg(source, cancellationToken: request.Token);

// A host's own limits for every call of one instance, here none at all for trusted input.
var trusted = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited });

// Or for one call: a longer deadline and the default limits otherwise.
svg = Mermaid.Default.RenderSvg(source, new RenderOptions
{
	Limits = ResourceLimits.Default with { RenderDeadline = TimeSpan.FromSeconds(20) },
});
```

```ts [TypeScript]
import { MermaidOptions, RenderOptions, ResourceLimits, createMermaid, renderSvg, timeSpanFromSeconds } from 'splash-the-musical';

// The default limits: a 5 second RenderDeadline, 5,000 elements, 20,000 nodes after layout and the others below.
let svg = renderSvg(source);

// A host's own limits for every call of one instance, here none at all for trusted input.
const trustedOptions = new MermaidOptions();
trustedOptions.limits = ResourceLimits.unlimited;
const trusted = createMermaid({ options: trustedOptions });

// Or for one call: a longer deadline and the default limits otherwise.
const limits = ResourceLimits.default_.copy();
limits.renderDeadline = timeSpanFromSeconds(20);
const options = new RenderOptions();
options.limits = limits;
svg = renderSvg(source, options);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  // The default limits: a 5 second RenderDeadline, 5,000 elements, 20,000 nodes after layout and the others below.
  var svg = renderSvg(source);

  // A host's own limits for every call of one instance, here none at all for trusted input.
  final trusted = createMermaid(options: MermaidOptions()..limits = ResourceLimits.unlimited);

  // Or for one call: a longer deadline and the default limits otherwise.
  final limits = ResourceLimits.default_.copy()..renderDeadline = timeSpanFromSeconds(20);
  svg = renderSvg(source, options: RenderOptions()..limits = limits);
  print('$svg $trusted');
}
```

:::

The functions of the TypeScript and Dart packages take no token, because a render there runs to its end before it
returns. A host there bounds a call with `renderDeadline`, the `TimeSpan` that `timeSpanFromSeconds` makes, or turns
it off with `null`, as `ResourceLimits.unlimited` does.

A call that exceeds a limit throws `MermaidResourceLimitException`. Its `LimitName` names the limit, and its
`ObservedValue` and `LimitValue` give the two numbers. It is a `MermaidParseException`, so a host that catches that
catches both. `TryParse` reports a limit as an error instead of throwing, as
[Parsing and diagnostics](/guide/parsing) shows.

`MermaidOptions.Limits` sets the limits of an instance. `RenderOptions.Limits` and `ParseOptions.Limits` replace them
for one call. TypeScript and Dart have no `with`, so they change a `copy()` of `ResourceLimits.default_`.

## The limits

These are the properties of `ResourceLimits` and their values in `ResourceLimits.Default`.
`ResourceLimits.Unlimited` lifts all of them. Use it only for input you trust.

| Limit | Default | What it bounds |
|---|---:|---|
| `MaxInputLength` | 524,288 | Characters of source |
| `MaxLines` | 10,000 | Statements of a diagram, which is the non-blank, non-comment lines when each holds one |
| `MaxLineLength` | 8,000 | Characters on one line |
| `MaxElements` | 5,000 | Parsed elements, such as nodes and edges |
| `MaxNodesAfterLayout` | 20,000 | Nodes of the dagre layouts of one render, with the dummy nodes of long edges and the border nodes of clusters, checked before the ordering phase. For a host's layout engine, the nodes and groups of its graph, checked before the call |
| `MaxRecursionDepth` | 64 | The deepest nesting a parser or a tree renderer follows |
| `MaxOutputLength` | 8,388,608 | Characters of SVG |
| `MaxAnimationTracks` | 1,000 | Tracks of an animation block |
| `MaxAnimationKeyframes` | 10,000 | Keyframes and marks of an animation block, counted together |
| `MaxAnimationDuration` | 1 hour | The cycle of an animation |
| `RenderDeadline` | 5 seconds | The time for the parse, the layout and the render. `null` turns it off |

An animation block over one of its three limits does not throw. The diagram is drawn still, and the problem is
reported as the block's other problems are.

## The deadline

`RenderDeadline` is cooperative, in .NET and in the TypeScript and Dart packages alike. It is checked wherever the
call's token is: once per parsed statement, front matter
entry and directive, before each node and edge a layout measures, every 1,024 iterations of the dagre port's loops over
the graph, before each word a label wraps at, and before each element a renderer draws. `RenderSvg` of a source gives
the parse and the render one deadline. `ResourceLimits.TimeProvider` is the clock it is measured with, which a test
can replace.

A host's layout engine gets a token that is cancelled with the render's and at the deadline, as
[Layout engines](/guide/layout-engines) says.

## What the SVG can hold

Renderers write SVG only through an allowlist of elements, attributes and CSS values, and escape every text and
attribute value. The allowlist has no `script` element, no event attribute such as `onclick` and no link, and the CSS
grammar has no `url(` to a resource outside the SVG, so no source can add them.

An image node's `http` or `https` URL is left out by default, with a warning, and only a `data:` PNG or SVG image is
drawn. `AllowRemoteImages` on `MermaidOptions` or `RenderOptions` draws a remote URL as an `image` the viewer loads.
STM itself never fetches it.

`SvgSanitizer.Sanitize` checks SVG from elsewhere against the same allowlists, and removes or, with
`SanitizeMode.Block`, refuses what is outside them.

## Styling written by others

Limits keep a render small and short. They do not stop an author's `classDef`, `style` or theme from changing how the
diagram looks. [Strict styling](/guide/strict-styling) drops that styling, and `MermaidOptions.LockedKeys` stops a
diagram setting config keys such as `securityLevel` or `maxTextSize`.

## How it is tested

A crash fuzzer runs 8 million mutated sources per diagram type each night, and lists each distinct crash in one issue.
