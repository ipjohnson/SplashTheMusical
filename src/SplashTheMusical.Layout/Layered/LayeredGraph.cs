namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// The engine's working graph. Every stage reads and writes it. Nodes are numbered in the input's pre-order, which is
/// their model order, so the root is node 0 and a node's index breaks ties between it and the nodes after it.
/// </summary>
internal sealed class LayeredGraph
{
	private readonly Dictionary<string, int> _index;

	private LayeredGraph(List<LayeredGraphNode> nodes, List<LayeredGraphEdge> edges, Dictionary<string, int> index)
	{
		Nodes = nodes;
		Edges = edges;
		_index = index;
	}

	public const int Root = 0;

	/// <summary>Every node in model order, the root first.</summary>
	public IReadOnlyList<LayeredGraphNode> Nodes { get; }

	/// <summary>Every edge in model order.</summary>
	public IReadOnlyList<LayeredGraphEdge> Edges { get; }

	public int IndexOf(string id) => _index[id];

	/// <summary>
	/// Builds the graph of <paramref name="input"/>, or throws <see cref="LayeredException"/> when a node id repeats, a
	/// node appears twice in the tree, which a cycle of containment also does, a node with children has no graph
	/// options, a size is negative or not finite, or an edge ends on a node the graph lacks.
	/// </summary>
	public static LayeredGraph Build(LayeredInput input)
	{
		var nodes = new List<LayeredGraphNode>();
		var index = new Dictionary<string, int>(StringComparer.Ordinal);
		var seen = new HashSet<LayeredNode>(ReferenceEqualityComparer.Instance);
		var stack = new Stack<(LayeredNode Node, int Parent)>();
		stack.Push((input.Root, -1));
		while (stack.Count > 0)
		{
			var (node, parent) = stack.Pop();
			if (!seen.Add(node))
			{
				throw new LayeredException($"The node '{node.Id}' appears twice in the tree.");
			}

			if (!index.TryAdd(node.Id, nodes.Count))
			{
				throw new LayeredException($"Two nodes have the id '{node.Id}'.");
			}

			if (!double.IsFinite(node.Width) || !double.IsFinite(node.Height) || node.Width < 0 || node.Height < 0)
			{
				throw new LayeredException($"The node '{node.Id}' has the size {node.Width} x {node.Height}.");
			}

			if ((parent < 0 || node.Children.Count > 0) && node.Graph is null)
			{
				throw new LayeredException($"The node '{node.Id}' is the root or has children, and has no graph options.");
			}

			var number = nodes.Count;
			nodes.Add(new LayeredGraphNode(node.Id, parent, node.Width, node.Height, node.Graph, node.FirstLayer));
			if (parent >= 0)
			{
				nodes[parent].Children.Add(number);
			}

			for (var i = node.Children.Count - 1; i >= 0; i--)
			{
				stack.Push((node.Children[i], number));
			}
		}

		var edges = new List<LayeredGraphEdge>(input.Edges.Count);
		var edgeIds = new HashSet<string>(StringComparer.Ordinal);
		foreach (var edge in input.Edges)
		{
			if (!edgeIds.Add(edge.Id))
			{
				throw new LayeredException($"Two edges have the id '{edge.Id}'.");
			}

			if (!index.TryGetValue(edge.Source, out var source) || !index.TryGetValue(edge.Target, out var target))
			{
				throw new LayeredException($"The edge '{edge.Id}' ends on a node the graph lacks.");
			}

			edges.Add(new LayeredGraphEdge(edge.Id, source, target, edge.Labels));
		}

		return new LayeredGraph(nodes, edges, index);
	}

	/// <summary>
	/// Whether the node's children are laid out on their own: the root, and a node whose children are
	/// <see cref="LayeredHierarchy.SeparateChildren"/>.
	/// </summary>
	public bool IsSeparate(int node) => node == Root || Nodes[node].Options?.Hierarchy == LayeredHierarchy.SeparateChildren;

	/// <summary>The direction of the run the node's children are laid out in: its own when it is separate, else its parent's run's.</summary>
	public LayeredDirection DirectionOf(int node)
	{
		while (!IsSeparate(node))
		{
			node = Nodes[node].Parent;
		}

		return Nodes[node].Options!.Direction;
	}

	/// <summary>The child of <paramref name="container"/> that holds <paramref name="node"/>, or -1 when it is not inside it.</summary>
	public int ChildOf(int container, int node)
	{
		while (node >= 0 && Nodes[node].Parent != container)
		{
			node = Nodes[node].Parent;
		}

		return node;
	}

	/// <summary>The layout of the nodes' boxes and the edges' routes as the stages left them.</summary>
	public LayeredLayout ToLayout()
	{
		var boxes = new Dictionary<string, LayeredBox>(Nodes.Count, StringComparer.Ordinal);
		foreach (var node in Nodes)
		{
			boxes[node.Id] = new LayeredBox(node.X, node.Y, node.Width, node.Height);
		}

		var routes = new Dictionary<string, LayeredRoute>(Edges.Count, StringComparer.Ordinal);
		foreach (var edge in Edges)
		{
			if (edge.Route is { } route)
			{
				routes[edge.Id] = route;
			}
		}

		return new LayeredLayout(boxes, routes);
	}
}

/// <summary>A node of <see cref="LayeredGraph"/>.</summary>
/// <param name="parent">The index of the node's parent, or -1 for the root.</param>
internal sealed class LayeredGraphNode(string id, int parent, double width, double height, LayeredGraphOptions? options, bool firstLayer)
{
	public string Id { get; } = id;

	public int Parent { get; } = parent;

	/// <summary>The indexes of the node's children in model order.</summary>
	public List<int> Children { get; } = [];

	/// <summary>The node's width: given for a leaf, and set by placement for a node with children.</summary>
	public double Width { get; set; } = width;

	public double Height { get; set; } = height;

	public LayeredGraphOptions? Options { get; } = options;

	public bool FirstLayer { get; } = firstLayer;

	/// <summary>The node's left edge, relative to its parent.</summary>
	public double X { get; set; }

	/// <summary>The node's top edge, relative to its parent.</summary>
	public double Y { get; set; }

	/// <summary>The node's layer in its parent's run.</summary>
	public int Layer { get; set; }

	/// <summary>The node's place in its layer, across the layout direction.</summary>
	public int Order { get; set; }
}

/// <summary>An edge of <see cref="LayeredGraph"/>, between the indexes of two nodes.</summary>
internal sealed class LayeredGraphEdge(string id, int source, int target, IReadOnlyList<LayeredLabel> labels)
{
	public string Id { get; } = id;

	public int Source { get; } = source;

	public int Target { get; } = target;

	public IReadOnlyList<LayeredLabel> Labels { get; } = labels;

	/// <summary>The edge's route once a stage has routed it.</summary>
	public LayeredRoute? Route { get; set; }
}
