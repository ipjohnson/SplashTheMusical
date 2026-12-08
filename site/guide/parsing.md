# Parsing and diagnostics

`Parse` and `TryParse` read a Mermaid source into the typed document of its diagram type. STM follows mermaid.js in
what it accepts and refuses, and its messages are mermaid.js's. The L0 column of the [parity report](/parity) gives how
often each type accepts and refuses the same sources.

## Report errors without exceptions

`TryParse` does not throw on any source. It returns `false` with at least one error when the source is not a diagram,
when it names a type STM does not draw, and when it exceeds a [limit](/guide/untrusted-input):

```csharp
using SplashTheMusical;

if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
{
	foreach (var diagnostic in diagnostics)
	{
		// Such as "4:1: error: Parse error on line 4: ... Expecting an id, got 'EOF'".
		Console.WriteLine(diagnostic);
	}

	return;
}

Console.WriteLine(document!.DiagramType); // flowchart-v2
```

A `MermaidDiagnostic` has a `Severity`, a `Message`, a `Line` and a `Column`, both counted from 1, and a `Code` for the
problems that have one, such as those of an animation block. `ToString` writes `line:column: severity: message`, and
leaves out the place when `Line` is 0. A parse error's message is mermaid.js's, so it can run over several lines.

A cancelled token is not a diagnostic. `TryParse` throws `OperationCanceledException` then.

## Parse and catch

`Parse` returns the document or throws. A source that does not parse throws `MermaidParseException`, whose
`Diagnostics` holds the errors. A source over a limit throws `MermaidResourceLimitException`, a
`MermaidParseException` that also gives the `LimitName`, the `ObservedValue` and the `LimitValue`:

```csharp
try
{
	MermaidDocument document = Mermaid.Default.Parse(source);
}
catch (MermaidResourceLimitException tooLarge)
{
	Console.WriteLine($"{tooLarge.LimitName}: {tooLarge.ObservedValue} > {tooLarge.LimitValue}");
}
catch (MermaidParseException refused)
{
	Console.WriteLine(string.Join('\n', refused.Diagnostics));
}
```

`RenderSvg` and `Render` of a source parse it first, so they throw the same exceptions.

## The document

Each diagram type has a document class in its own namespace, such as `FlowchartDocument` in
`SplashTheMusical.Diagrams.Flowchart` and `SequenceDocument` in `SplashTheMusical.Diagrams.Sequence`. Every document is a
`MermaidDocument`, which holds what all types share: the `DiagramType` mermaid.js detected, the `Title`, the
`AccessibilityTitle` and `AccessibilityDescription`, the front matter's config in `FrontMatterConfig`, and the
`Directives`. Match on the class to read the rest:

```csharp
using SplashTheMusical.Diagrams.Flowchart;

if (Mermaid.Default.Parse(source) is FlowchartDocument chart)
{
	foreach (var node in chart.Nodes)
	{
		Console.WriteLine($"{node.Id}: {node.Label} ({node.Shape})");
	}
}
```

`Mermaid.CoreModules` lists the modules of the types STM parses, each with its `DiagramType`. Some types have more than
one, as mermaid.js has: a flowchart is `flowchart-v2`, or `flowchart-elk` when its keyword is `flowchart-elk`.

## Limits on a parse

`ParseOptions.Limits` replaces the instance's limits for one parse:

```csharp
var options = new ParseOptions { Limits = ResourceLimits.Default with { MaxElements = 500 } };
bool parsed = Mermaid.Default.TryParse(source, out var document, out var diagnostics, options);
```

[Limits for untrusted input](/guide/untrusted-input) lists every limit and its default.

## Dependency injection

`services.AddSplashTheMusical()` registers `IMermaid` and the narrower `IMermaidParser`, `IMermaidRenderer` and
`IMermaidWriter`, all the same instance. A class that only parses takes `IMermaidParser`.
