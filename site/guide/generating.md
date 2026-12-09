# Generating and writing documents

`Write` turns a document back into Mermaid text that mermaid.js reads as the same diagram. A host can parse a diagram,
change its document in C#, and write it or render it. It can also build a document from nothing.

## Change a parsed diagram

```csharp
using SplashTheMusical;
using SplashTheMusical.Diagrams.Flowchart;

var chart = (FlowchartDocument)Mermaid.Default.Parse("flowchart LR\n  A[Order placed] --> B{In stock?}\n");
chart.Nodes.Add(new FlowchartNode("C") { Label = "Ship", Shape = "square" });
chart.Edges.Add(new FlowchartEdge("B", "C", "B-C") { Label = "yes" });

string text = Mermaid.Default.Write(chart);
string svg = Mermaid.Default.RenderSvg(chart);
```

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

A document made with `new` starts empty. Its properties have the names of mermaid.js's own model, so a node's `Shape`
is one of the shapes mermaid.js's parser gives, such as `square` for `A[...]` and `diamond` for `A{...}`:

```csharp continues
var order = new FlowchartDocument { Direction = "TD" };
order.Nodes.Add(new FlowchartNode("A") { Label = "Order placed", Shape = "square" });
order.Nodes.Add(new FlowchartNode("B") { Label = "In stock?", Shape = "diamond" });
order.Edges.Add(new FlowchartEdge("A", "B", "A-B"));

string written = Mermaid.Default.Write(order);
```

To learn the values a property takes, parse a source that has them and read its document.

Every diagram type has a document class in `SplashTheMusical.Diagrams.<Type>`, and `Write` writes each of them. The
title, the accessibility title and description, the front matter's config and the directives are on `MermaidDocument`,
so they work the same way in every type:

```csharp continues
order.Title = "Orders";
order.AccessibilityDescription = "How an order is shipped or back-ordered.";
order.FrontMatterConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
{
	["theme"] = MermaidValue.FromString("forest"),
});
```

## Line breaks

`WriteOptions.NewLine` sets the line break between statements, LF by default:

```csharp continues
string crlf = Mermaid.Default.Write(order, new WriteOptions { NewLine = "\r\n" });
```

## Round trips

For every diagram type, property tests write 10,000 random documents and parse each back to an equal document.
`stm format` does the same on the command line: it parses a diagram and writes it back, as
[the `stm` command](/guide/cli) shows.
