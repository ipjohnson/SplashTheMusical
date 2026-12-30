using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// A node of mermaid's swimlane <c>LayoutData</c> as <c>runSwimlaneLayoutCore</c> reads it: a node, a lane or group, or
/// an edge label node. The layout writes <see cref="X"/>, <see cref="Y"/>, <see cref="Width"/> and <see cref="Height"/>,
/// each of which stays null where mermaid leaves the field undefined.
/// </summary>
internal sealed class SwimlaneNode
{
	public required string Id { get; init; }

	/// <summary>The node's group, which label anchoring changes for an edge label it moves into another lane.</summary>
	public string? ParentId { get; set; }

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

/// <summary>
/// A point of a route, mutable and shared by reference as mermaid's <c>{ x, y }</c> objects are: the router and the
/// cleanup passes put one object in a route more than once and move it in place, so a move reaches every place that
/// holds it.
/// </summary>
internal sealed class SwimlanePoint(double x, double y) : IEquatable<SwimlanePoint>
{
	public double X { get; set; } = x;

	public double Y { get; set; } = y;

	/// <summary>A new object at the same place, as <c>{ x: p.x, y: p.y }</c> or <c>{ ...p }</c> makes.</summary>
	public SwimlanePoint Copy() => new(X, Y);

	public bool Equals(SwimlanePoint? other) => other is not null && X.Equals(other.X) && Y.Equals(other.Y);

	public override bool Equals(object? obj) => Equals(obj as SwimlanePoint);

	public override int GetHashCode() => HashCode.Combine(X, Y);

	public override string ToString()
	{
		Span<char> text = stackalloc char[(2 * JsNumber.MaxLength) + 1];
		var length = JsNumber.Format(X, text);
		text[length++] = ',';
		length += JsNumber.Format(Y, text[length..]);
		return new string(text[..length]);
	}
}

internal readonly struct SwimlaneRect(double left, double right, double top, double bottom)
{
	public double Left { get; init; } = left;

	public double Right { get; init; } = right;

	public double Top { get; init; } = top;

	public double Bottom { get; init; } = bottom;
}

/// <summary>
/// The options <c>runSwimlaneLayoutCore</c> reads from the config: <c>flowchart.nodeSpacing</c> and
/// <c>flowchart.rankSpacing</c>, the three <c>swimlane</c> options, and the layout's direction.
/// </summary>
internal sealed class SwimlaneOptions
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
