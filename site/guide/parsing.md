# Parsing and diagnostics

`Parse` and `TryParse` read a Mermaid source into the typed document of its diagram type. In TypeScript and Dart the
package's functions `parse` and `tryParse` do the same. STM follows mermaid.js in what it accepts and refuses, and its
messages are mermaid.js's. The L0 column of the [parity report](/parity) gives how often each type accepts and refuses
the same sources.

## Report errors without exceptions

`TryParse` does not throw on any source. It returns `false` with at least one error when the source is not a diagram,
when it names a type STM does not draw, and when it exceeds a [limit](/guide/untrusted-input). In TypeScript and Dart,
`tryParse` returns the document, `null` then, with the diagnostics:

::: code-group

```csharp [C#]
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

```ts [TypeScript]
import { tryParse } from 'splash-the-musical';

const { document, diagnostics } = tryParse(source);
if (document === null) {
	for (const diagnostic of diagnostics) {
		// Such as "4:1: error: Parse error on line 4: ... Expecting an id, got 'EOF'".
		console.log(diagnostic.toString());
	}
} else {
	console.log(document.diagramType); // flowchart-v2
}
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final (:document, :diagnostics) = tryParse(source);
  if (document == null) {
    for (final diagnostic in diagnostics) {
      // Such as "4:1: error: Parse error on line 4: ... Expecting an id, got 'EOF'".
      print(diagnostic);
    }

    return;
  }

  print(document.diagramType); // flowchart-v2
}
```

:::

A `MermaidDiagnostic` has a `Severity`, a `Message`, a `Line` and a `Column`, both counted from 1, and a `Code` for the
problems that have one, such as those of an animation block. `ToString` writes `line:column: severity: message`, and
leaves out the place when `Line` is 0. A parse error's message is mermaid.js's, so it can run over several lines. In
TypeScript and Dart the severity is a number, the value of a `DiagnosticSeverity` constant such as
`DiagnosticSeverity.Error`.

In C#, a cancelled token is not a diagnostic. `TryParse` throws `OperationCanceledException` then. The functions of
the TypeScript and Dart packages take no token.

## Parse and catch

`Parse` returns the document or throws. A source that does not parse throws `MermaidParseException`, whose
`Diagnostics` holds the errors. A source over a limit throws `MermaidResourceLimitException`, a
`MermaidParseException` that also gives the `LimitName`, the `ObservedValue` and the `LimitValue`:

::: code-group

```csharp [C#]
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

```ts [TypeScript]
import { MermaidParseException, MermaidResourceLimitException, parse } from 'splash-the-musical';

try {
	const document = parse(source);
} catch (error) {
	if (error instanceof MermaidResourceLimitException) {
		console.log(`${error.limitName}: ${error.observedValue} > ${error.limitValue}`);
	} else if (error instanceof MermaidParseException) {
		console.log(error.diagnostics.join('\n'));
	} else {
		throw error;
	}
}
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  try {
    final document = parse(source);
    print(document.diagramType);
  } on MermaidResourceLimitException catch (tooLarge) {
    print('${tooLarge.limitName}: ${tooLarge.observedValue} > ${tooLarge.limitValue}');
  } on MermaidParseException catch (refused) {
    print(refused.diagnostics.join('\n'));
  }
}
```

:::

`RenderSvg` and `Render` of a source parse it first, so they throw the same exceptions.

## The document

Each diagram type has a document class, such as `FlowchartDocument` and `SequenceDocument`. In C# each is in the
namespace of its type, such as `SplashTheMusical.Diagrams.Flowchart`, and the TypeScript and Dart packages export them
all from their root. Every document is a `MermaidDocument`, which holds what all types share: the `DiagramType`
mermaid.js detected, the `Title`, the `AccessibilityTitle` and `AccessibilityDescription`, the front matter's config in
`FrontMatterConfig`, and the `Directives`. Match on the class to read the rest:

::: code-group

```csharp [C#]
using SplashTheMusical.Diagrams.Flowchart;

if (Mermaid.Default.Parse(source) is FlowchartDocument chart)
{
	foreach (var node in chart.Nodes)
	{
		Console.WriteLine($"{node.Id}: {node.Label} ({node.Shape})");
	}
}
```

```ts [TypeScript]
import { FlowchartDocument, parse } from 'splash-the-musical';

const chart = parse(source);
if (chart instanceof FlowchartDocument) {
	for (const node of chart.nodes) {
		console.log(`${node.id}: ${node.label} (${node.shape})`);
	}
}
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final chart = parse(source);
  if (chart is FlowchartDocument) {
    for (final node in chart.nodes) {
      print('${node.id}: ${node.label} (${node.shape})');
    }
  }
}
```

:::

`Mermaid.CoreModules` lists the modules of the types STM parses, each with its `DiagramType`. Some types have more than
one, as mermaid.js has: a flowchart is `flowchart-v2`, or `flowchart-elk` when its keyword is `flowchart-elk`.
`SchemaModules.All` lists those of the types that a host [adds itself](/guide/schema-documents#add-the-module-to-your-app).

## Limits on a parse

`ParseOptions.Limits` replaces the instance's limits for one parse. TypeScript and Dart have no `with`, so they change
a `copy()` of `ResourceLimits.default_`:

::: code-group

```csharp [C#]
var options = new ParseOptions { Limits = ResourceLimits.Default with { MaxElements = 500 } };
bool parsed = Mermaid.Default.TryParse(source, out var document, out var diagnostics, options);
```

```ts [TypeScript]
import { ParseOptions, ResourceLimits, tryParse } from 'splash-the-musical';

const limits = ResourceLimits.default_.copy();
limits.maxElements = 500;
const options = new ParseOptions();
options.limits = limits;
const { document, diagnostics } = tryParse(source, options);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final options = ParseOptions()..limits = (ResourceLimits.default_.copy()..maxElements = 500);
  final (:document, :diagnostics) = tryParse(source, options: options);
  print(document != null);
}
```

:::

[Limits for untrusted input](/guide/untrusted-input) lists every limit and its default.

## Dependency injection

This section is C# only. TypeScript and Dart have no service collection.

`services.AddSplashTheMusical()` registers `IMermaid` and the narrower `IMermaidParser`, `IMermaidRenderer` and
`IMermaidWriter`, all the same instance. A class that only parses takes `IMermaidParser`.
