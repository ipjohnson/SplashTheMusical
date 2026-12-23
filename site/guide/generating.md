# Generating and writing documents

`Write` turns a document back into Mermaid text that mermaid.js reads as the same diagram. A host can parse a diagram,
change its document, and write it or render it. It can also build a document from nothing. In TypeScript and Dart the
package's `write` writes a document, and `renderDocument` renders one.

## Change a parsed diagram

::: code-group

```csharp [C#]
using SplashTheMusical;
using SplashTheMusical.Diagrams.Flowchart;

var chart = (FlowchartDocument)Mermaid.Default.Parse("flowchart LR\n  A[Order placed] --> B{In stock?}\n");
chart.Nodes.Add(new FlowchartNode("C") { Label = "Ship", Shape = "square" });
chart.Edges.Add(new FlowchartEdge("B", "C", "B-C") { Label = "yes" });

string text = Mermaid.Default.Write(chart);
string svg = Mermaid.Default.RenderSvg(chart);
```

```ts [TypeScript]
import { FlowchartDocument, FlowchartEdge, FlowchartNode, parse, renderDocument, write } from 'splash-the-musical';

const chart = parse('flowchart LR\n  A[Order placed] --> B{In stock?}\n') as FlowchartDocument;
const ship = new FlowchartNode('C');
ship.label = 'Ship';
ship.shape = 'square';
chart.nodes.push(ship);
const yes = new FlowchartEdge('B', 'C', 'B-C');
yes.label = 'yes';
chart.edges.push(yes);

const text = write(chart);
const svg = renderDocument(chart).svg;
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final chart = parse('flowchart LR\n  A[Order placed] --> B{In stock?}\n') as FlowchartDocument;
  chart.nodes.add(FlowchartNode('C')
    ..label = 'Ship'
    ..shape = 'square');
  chart.edges.add(FlowchartEdge('B', 'C', 'B-C')..label = 'yes');

  final text = write(chart);
  final svg = renderDocument(chart).svg;
  print('$text$svg');
}
```

:::

`text` is:

```text
flowchart LR
    A[Order placed]
    B{In stock?}
    C[Ship]
    A --> B
    B -->|yes| C
```

## Build a document

A document made with `new` starts empty. In TypeScript a document is made with `new FlowchartDocument().of()`, and in
Dart with `FlowchartDocument.of()`, which give it the diagram type a C# `new` gives. Its properties have the names of
mermaid.js's own model, so a node's `Shape` is one of the shapes mermaid.js's parser gives, such as `square` for
`A[...]` and `diamond` for `A{...}`:

::: code-group

```csharp [C#] continues
var order = new FlowchartDocument { Direction = "TD" };
order.Nodes.Add(new FlowchartNode("A") { Label = "Order placed", Shape = "square" });
order.Nodes.Add(new FlowchartNode("B") { Label = "In stock?", Shape = "diamond" });
order.Edges.Add(new FlowchartEdge("A", "B", "A-B"));

string written = Mermaid.Default.Write(order);
```

```ts [TypeScript] continues
const order = new FlowchartDocument().of();
order.direction = 'TD';
const placed = new FlowchartNode('A');
placed.label = 'Order placed';
placed.shape = 'square';
const inStock = new FlowchartNode('B');
inStock.label = 'In stock?';
inStock.shape = 'diamond';
order.nodes.push(placed, inStock);
order.edges.push(new FlowchartEdge('A', 'B', 'A-B'));

const written = write(order);
```

```dart [Dart] continues
FlowchartDocument buildOrder() {
  final order = FlowchartDocument.of()..direction = 'TD';
  order.nodes.add(FlowchartNode('A')
    ..label = 'Order placed'
    ..shape = 'square');
  order.nodes.add(FlowchartNode('B')
    ..label = 'In stock?'
    ..shape = 'diamond');
  order.edges.add(FlowchartEdge('A', 'B', 'A-B'));
  return order;
}

final written = write(buildOrder());
```

:::

To learn the values a property takes, parse a source that has them and read its document.

Every diagram type has a document class, and `Write` writes each of them. The title, the accessibility title and
description, the front matter's config and the directives are on `MermaidDocument`, so they work the same way in every
type. In TypeScript, `mermaidValue` turns what `JSON.parse` gives into a `MermaidValue`:

::: code-group

```csharp [C#] continues
order.Title = "Orders";
order.AccessibilityDescription = "How an order is shipped or back-ordered.";
order.FrontMatterConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
{
	["theme"] = MermaidValue.FromString("forest"),
});
```

```ts [TypeScript] continues
import { mermaidValue } from 'splash-the-musical';

order.title = 'Orders';
order.accessibilityDescription = 'How an order is shipped or back-ordered.';
order.frontMatterConfig = mermaidValue({ theme: 'forest' });
```

```dart [Dart] continues
void describe(FlowchartDocument order) {
  order.title = 'Orders';
  order.accessibilityDescription = 'How an order is shipped or back-ordered.';
  order.frontMatterConfig = MermaidValue.fromEntries({
    'theme': MermaidValue.fromString('forest'),
  });
}
```

:::

## Line breaks

`WriteOptions.NewLine` sets the line break between statements, LF by default:

::: code-group

```csharp [C#] continues
string crlf = Mermaid.Default.Write(order, new WriteOptions { NewLine = "\r\n" });
```

```ts [TypeScript] continues
import { WriteOptions } from 'splash-the-musical';

const crlfOptions = new WriteOptions();
crlfOptions.newLine = '\r\n';
const crlf = write(order, crlfOptions);
```

```dart [Dart] continues
final crlf = write(buildOrder(), options: WriteOptions()..newLine = '\r\n');
```

:::

## Round trips

For every diagram type, property tests write 10,000 random documents and parse each back to an equal document.
`stm format` does the same on the command line: it parses a diagram and writes it back, as
[the `stm` command](/guide/cli) shows.
