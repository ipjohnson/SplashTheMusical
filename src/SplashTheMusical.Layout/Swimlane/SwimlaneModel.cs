namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// A node of mermaid's swimlane <c>LayoutData</c> as <c>runSwimlaneLayoutCore</c> reads it: a node, a lane or group, or
/// an edge label node. The layout writes <see cref="X"/>, <see cref="Y"/>, <see cref="Width"/> and <see cref="Height"/>,
/// each of which stays null where mermaid leaves the field undefined.
/// </summary>
internal sealed class SwimlaneNode
{
	public required string Id { get; init; }

	public string? ParentId { get; init; }

	public bool IsGroup { get; init; }

	public bool IsEdgeLabel { get; init; }

	/// <summary>The node's shape, which the router reads to narrow a diamond's ports.</summary>
	public string? Shape { get; init; }

	public double? Width { get; set; }

	public double? Height { get; set; }

	public double? Padding { get; init; }

	public double? X { get; set; }

	public double? Y { get; set; }

	public int? Layer { get; set; }

	public int? Order { get; set; }

	/// <summary>The top of the lanes' contents, which mermaid keeps as <c>swimlaneContentTop</c>.</summary>
	public double? ContentTop { get; set; }

	/// <summary>The band that holds a lane's title, which mermaid keeps as <c>groupTitleRect</c>.</summary>
	public SwimlaneRect? TitleRect { get; set; }
}

/// <summary>An edge of the layout data. <see cref="IsLayoutOnly"/> marks the edges to and from an edge label node.</summary>
internal sealed class SwimlaneEdge
{
	public required string Id { get; init; }

	public string? Start { get; init; }

	public string? End { get; init; }

	public bool IsLayoutOnly { get; init; }

	public string? LabelNodeId { get; init; }

	/// <summary>The routed points, which the title band passes read.</summary>
	public List<SwimlanePoint>? Points { get; set; }
}

internal readonly record struct SwimlanePoint(double X, double Y);

internal readonly record struct SwimlaneRect(double Left, double Right, double Top, double Bottom);

/// <summary>
/// The options <c>runSwimlaneLayoutCore</c> reads from the config: <c>flowchart.nodeSpacing</c> and
/// <c>flowchart.rankSpacing</c>, the three <c>swimlane</c> options, and the layout's direction.
/// </summary>
internal sealed record SwimlaneOptions
{
	public double NodeGap { get; init; } = 40;

	public double LayerGap { get; init; } = 100;

	public bool IgnoreCrossLaneEdges { get; init; } = true;

	public bool OptimizeRanksByCrossings { get; init; } = true;

	public bool AutomaticLaneOrdering { get; init; }

	/// <summary><c>TB</c>, <c>BT</c>, <c>LR</c> or <c>RL</c>.</summary>
	public string Direction { get; init; } = "TB";
}

/// <summary>The nodes and edges of the layout data, in its order.</summary>
internal sealed class SwimlaneGraph
{
	public List<SwimlaneNode> Nodes { get; } = [];

	public List<SwimlaneEdge> Edges { get; } = [];
}
