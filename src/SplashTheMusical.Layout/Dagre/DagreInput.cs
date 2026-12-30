namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// What dagre's <c>buildLayoutGraph</c> reads from the graph it is given: the graph's options and its nodes and edges
/// in the graph's order. A null option takes dagre's default.
/// </summary>
internal sealed class DagreInput(DagreOptions options, IReadOnlyList<DagreNodeInput> nodes, IReadOnlyList<DagreEdgeInput> edges)
{
	public DagreOptions Options { get; } = options;

	public IReadOnlyList<DagreNodeInput> Nodes { get; } = nodes;

	public IReadOnlyList<DagreEdgeInput> Edges { get; } = edges;
}

internal sealed class DagreOptions(string? rankDir = null, double? nodeSep = null, double? edgeSep = null, double? rankSep = null,
	double? marginX = null, double? marginY = null, string? align = null, string? acyclicer = null, string? ranker = null)
{
	public string? RankDir { get; } = rankDir;

	public double? NodeSep { get; } = nodeSep;

	public double? EdgeSep { get; } = edgeSep;

	public double? RankSep { get; } = rankSep;

	public double? MarginX { get; } = marginX;

	public double? MarginY { get; } = marginY;

	public string? Align { get; } = align;

	public string? Acyclicer { get; } = acyclicer;

	public string? Ranker { get; } = ranker;
}

internal sealed class DagreNodeInput(string id, string? parent, double width, double height)
{
	public string Id { get; } = id;

	/// <summary>The id of the cluster that holds the node, or null at the top.</summary>
	public string? Parent { get; } = parent;

	public double Width { get; } = width;

	public double Height { get; } = height;
}

internal sealed class DagreEdgeInput(string v, string w, string? name, double minLen = 1, double weight = 1, double width = 0,
	double height = 0, double labelOffset = 10, string labelPos = "r")
{
	public string V { get; } = v;

	public string W { get; } = w;

	/// <summary>The edge's name in the multigraph, or null for the unnamed edge.</summary>
	public string? Name { get; } = name;

	public double MinLen { get; } = minLen;

	public double Weight { get; } = weight;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public double LabelOffset { get; } = labelOffset;

	public string LabelPos { get; } = labelPos;
}
