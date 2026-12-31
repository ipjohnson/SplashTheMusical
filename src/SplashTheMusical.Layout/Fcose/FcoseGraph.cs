namespace SplashTheMusical.Layout.Fcose;

/// <summary>
/// A node of the cytoscape graph fcose lays out: its id, the id of its compound parent or <c>null</c>, and what
/// cytoscape's <c>outerWidth()</c> and <c>position()</c> give for it. <see cref="OuterHeight"/> is
/// <c>outerHeight()</c>, the width when <c>null</c>, and <see cref="Padding"/> is <c>parseInt(css('padding'))</c>,
/// which a compound node's children keep from its border.
/// </summary>
internal sealed class FcoseNode(string id, string? parent, double outerWidth, double x, double y, double? outerHeight = null, double padding = 0)
{
	public string Id { get; } = id;

	public string? Parent { get; } = parent;

	public double OuterWidth { get; } = outerWidth;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double? OuterHeight { get; } = outerHeight;

	public double Padding { get; } = padding;

	public double Height => OuterHeight ?? OuterWidth;
}

/// <summary>
/// An edge of the cytoscape graph by the ids of its source and target, with what the layout's <c>idealEdgeLength</c>
/// and <c>edgeElasticity</c> functions give for it. The defaults are fcose's.
/// </summary>
internal readonly struct FcoseEdge(string source, string target, double idealLength = 50, double elasticity = 0.45)
{
	public string Source { get; } = source;

	public string Target { get; } = target;

	public double IdealLength { get; } = idealLength;

	public double Elasticity { get; } = elasticity;
}

/// <summary>An error fcose throws, or a <c>TypeError</c> V8 throws in its code, on a graph it cannot lay out.</summary>
internal sealed class FcoseException(string message) : Exception(message);

/// <summary>
/// The parts of a cytoscape graph fcose reads, in cytoscape's orders: the nodes in the order they were added, each
/// node's children in the order they were added, and each node's edges in the order they were added, a self loop once.
/// A parent comes before its children, as cytoscape drops a parent that does not exist yet when its child is added.
/// </summary>
internal sealed class FcoseGraph
{
	private readonly int[][] _children;
	private readonly int[][] _edges;
	private readonly int[][] _neighbors;

	public FcoseGraph(IReadOnlyList<FcoseNode> nodes, IReadOnlyList<FcoseEdge> edges)
	{
		Nodes = nodes;
		Edges = edges;
		var byId = new Dictionary<string, int>(nodes.Count, StringComparer.Ordinal);
		for (var i = 0; i < nodes.Count; i++)
		{
			if (!byId.TryAdd(nodes[i].Id, i))
			{
				throw new ArgumentException($"Two nodes have the id {nodes[i].Id}.", nameof(nodes));
			}
		}

		Parents = new int[nodes.Count];
		var children = new List<int>[nodes.Count];
		var nodeEdges = new List<int>[nodes.Count];
		for (var i = 0; i < nodes.Count; i++)
		{
			children[i] = [];
			nodeEdges[i] = [];
			Parents[i] = -1;
			if (nodes[i].Parent is { } parent)
			{
				if (!byId.TryGetValue(parent, out var p) || p >= i)
				{
					throw new ArgumentException($"The parent {parent} of {nodes[i].Id} is not a node before it.", nameof(nodes));
				}

				Parents[i] = p;
				children[p].Add(i);
			}
		}

		Sources = new int[edges.Count];
		Targets = new int[edges.Count];
		for (var e = 0; e < edges.Count; e++)
		{
			if (!byId.TryGetValue(edges[e].Source, out var s) || !byId.TryGetValue(edges[e].Target, out var t))
			{
				throw new ArgumentException($"The edge {edges[e].Source} to {edges[e].Target} ends on no node.", nameof(edges));
			}

			Sources[e] = s;
			Targets[e] = t;
			nodeEdges[s].Add(e);
			if (t != s)
			{
				nodeEdges[t].Add(e);
			}
		}

		_children = new int[children.Length][];
		for (var i = 0; i < children.Length; i++)
		{
			_children[i] = children[i].ToArray();
		}

		_edges = new int[nodeEdges.Length][];
		for (var i = 0; i < nodeEdges.Length; i++)
		{
			_edges[i] = nodeEdges[i].ToArray();
		}

		_neighbors = new int[nodes.Count][];
		for (var i = 0; i < nodes.Count; i++)
		{
			var seen = new List<int>();
			foreach (var e in _edges[i])
			{
				var other = Sources[e] == i ? Targets[e] : Sources[e];
				if (!seen.Contains(other))
				{
					seen.Add(other);
				}
			}

			_neighbors[i] = [.. seen];
		}

		IndexOf = byId;
	}

	public IReadOnlyList<FcoseNode> Nodes { get; }

	public IReadOnlyList<FcoseEdge> Edges { get; }

	public int Count => Nodes.Count;

	/// <summary>Each node's parent by index, or -1.</summary>
	public int[] Parents { get; }

	public int[] Sources { get; }

	public int[] Targets { get; }

	public IReadOnlyDictionary<string, int> IndexOf { get; }

	public int[] Children(int node) => _children[node];

	public bool IsParent(int node) => _children[node].Length > 0;

	/// <summary>The length of <c>connectedEdges()</c>.</summary>
	public int Degree(int node) => _edges[node].Length;

	/// <summary>
	/// <c>neighborhood().nodes()</c>: the other end of each edge in the node's edge order, each once. A self loop
	/// makes the node its own neighbour.
	/// </summary>
	public int[] Neighbors(int node) => _neighbors[node];

	/// <summary><c>descendants()</c>: the children, each followed by its own descendants.</summary>
	public List<int> Descendants(int node)
	{
		var list = new List<int>();
		Add(node);
		return list;

		void Add(int parent)
		{
			foreach (var child in _children[parent])
			{
				list.Add(child);
				Add(child);
			}
		}
	}
}
