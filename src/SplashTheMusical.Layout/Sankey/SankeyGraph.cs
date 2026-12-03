namespace SplashTheMusical.Layout.Sankey;

/// <summary>
/// The nodes and links d3-sankey's <c>sankey(graph)</c> takes and writes back to. The caller adds them in the order
/// mermaid's <c>getGraph</c> gives them, because the layout reads that order.
/// </summary>
internal sealed class SankeyGraph
{
	public List<SankeyNode> Nodes { get; } = [];

	public List<SankeyLink> Links { get; } = [];

	public SankeyNode AddNode()
	{
		var node = new SankeyNode(Nodes.Count);
		Nodes.Add(node);
		return node;
	}

	public SankeyLink AddLink(SankeyNode source, SankeyNode target, double value)
	{
		var link = new SankeyLink(Links.Count, source, target, value);
		Links.Add(link);
		return link;
	}
}

/// <summary>A node and what d3-sankey writes to it. A coordinate d3-sankey has not written yet is NaN, its <c>undefined</c>.</summary>
internal sealed class SankeyNode(int index)
{
	public int Index { get; internal set; } = index;

	/// <summary>The links that leave this node, in the order the layout last sorted them.</summary>
	public List<SankeyLink> SourceLinks { get; } = [];

	/// <summary>The links that enter this node, in the order the layout last sorted them.</summary>
	public List<SankeyLink> TargetLinks { get; } = [];

	public double Value { get; internal set; }

	public int Depth { get; internal set; }

	public int Height { get; internal set; }

	public int Layer { get; internal set; }

	public double X0 { get; internal set; } = double.NaN;

	public double X1 { get; internal set; } = double.NaN;

	public double Y0 { get; internal set; } = double.NaN;

	public double Y1 { get; internal set; } = double.NaN;
}

/// <summary>A link and what d3-sankey writes to it: its width and the centre of each end.</summary>
internal sealed class SankeyLink(int index, SankeyNode source, SankeyNode target, double value)
{
	public int Index { get; internal set; } = index;

	public SankeyNode Source { get; } = source;

	public SankeyNode Target { get; } = target;

	public double Value { get; } = value;

	public double Width { get; internal set; } = double.NaN;

	/// <summary>The centre of the link's end at its source.</summary>
	public double Y0 { get; internal set; } = double.NaN;

	/// <summary>The centre of the link's end at its target.</summary>
	public double Y1 { get; internal set; } = double.NaN;
}

/// <summary>d3-sankey's <c>sankeyJustify</c>, <c>sankeyLeft</c>, <c>sankeyRight</c> and <c>sankeyCenter</c>.</summary>
internal enum SankeyAlign
{
	Justify,
	Left,
	Right,
	Center,
}

/// <summary>
/// The settings of d3-sankey's generator, with its defaults. mermaid sets no <c>nodeSort</c> or <c>linkSort</c>, so the
/// port has only their default, which sorts by position.
/// </summary>
internal sealed record SankeyOptions
{
	public double X0 { get; init; }

	public double Y0 { get; init; }

	public double X1 { get; init; } = 1;

	public double Y1 { get; init; } = 1;

	public double NodeWidth { get; init; } = 24;

	public double NodePadding { get; init; } = 8;

	public SankeyAlign Align { get; init; } = SankeyAlign.Justify;

	public int Iterations { get; init; } = 6;
}

/// <summary>An error d3-sankey throws, with the message it gives in V8. It ends mermaid.js's render.</summary>
internal sealed class SankeyException(string message) : Exception(message)
{
	public const string CircularLink = "circular link";

	/// <summary>What V8 says when a graph has no nodes and d3-sankey makes an array of <c>NaN</c> columns.</summary>
	public const string InvalidArrayLength = "Invalid array length";

	/// <summary>What V8 says when a column holds no node and d3-sankey reads its length.</summary>
	public const string EmptyColumn = "Cannot read properties of undefined (reading 'length')";
}
