<img src="artwork/01-poster-classic.png" alt="Splash The Musical: a mermaid holding C# above the New York skyline. An AgentDriver original." width="480" />

Parse, generate and render Mermaid diagrams in C#.

See [the artwork collection](artwork/README.md) for all six logo concepts and the selected NuGet icon.

## Rendering

```csharp
using SplashTheMusical;

// The default limits: a 5 second RenderDeadline, 5,000 elements, 20,000 nodes after layout and the others of ResourceLimits.Default.
string svg = Mermaid.Default.RenderSvg("flowchart TD\n  A --> B\n");

// A token stops the call while it parses, lays out or draws, with OperationCanceledException.
using var request = new CancellationTokenSource(TimeSpan.FromSeconds(30));
svg = Mermaid.Default.RenderSvg(source, cancellationToken: request.Token);

// A host's own limits for every call of one instance, here none at all for trusted input.
var trusted = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited });
svg = trusted.RenderSvg(source, cancellationToken: request.Token);

// Or for one call: a longer deadline and the default limits otherwise.
svg = Mermaid.Default.RenderSvg(source, new RenderOptions { Limits = ResourceLimits.Default with { RenderDeadline = TimeSpan.FromSeconds(20) } });
```

A call that exceeds a limit throws `MermaidResourceLimitException`, which names the limit. `RenderDeadline` is checked
wherever the token is: once per parsed statement, front matter entry and directive, before each node and edge a layout
measures, every 1,024 iterations of the dagre port's loops over the graph, before each word a label wraps at, and before
each element a renderer draws. `RenderSvg` of a source gives the parse and the render one deadline.
`MaxNodesAfterLayout` counts the nodes of the dagre layouts with the dummy nodes of long edges, and is checked before
the ordering phase.
