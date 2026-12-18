namespace SplashTheMusical.Layout.Cose;

/// <summary>
/// layout-base's <c>LNode</c> with <c>FDLayoutNode</c>'s forces and cose-base's <c>CoSENode</c>: a box, its incident
/// edges, the graph that owns it and the graph it holds when it is a compound node.
/// </summary>
internal sealed class CoseNode
{
	/// <summary>The left of the node's box, <c>rect.x</c>.</summary>
	public double X;

	/// <summary>The top of the node's box, <c>rect.y</c>.</summary>
	public double Y;

	public double Width;

	public double Height;

	public double SpringForceX;
	public double SpringForceY;
	public double RepulsionForceX;
	public double RepulsionForceY;
	public double GravitationForceX;
	public double GravitationForceY;
	public double DisplacementX;
	public double DisplacementY;

	/// <summary>The first and last grid cells the node's box falls in, <c>startX</c> to <c>finishY</c>.</summary>
	public int StartX;
	public int FinishX;
	public int StartY;
	public int FinishY;

	/// <summary>The marks of the layout's surrounding updates that last saw the node.</summary>
	public int ProcessedMark;
	public int SurroundingMark;

	public CoseNode(int index, string? id = null)
	{
		Index = index;
		Id = id;
	}

	/// <summary>The node's place in the layout's input, or -1 for a node the layout made.</summary>
	public int Index { get; }

	/// <summary>The node's <c>id</c>: cytoscape's id, a dummy compound's, or <c>null</c> for the root's node.</summary>
	public string? Id { get; }

	/// <summary>The incident edges in the order they were added, <c>edges</c>.</summary>
	public List<CoseEdge> Edges { get; } = [];

	/// <summary>The graph whose node list holds the node, <c>owner</c>.</summary>
	public CoseGraph? Owner { get; set; }

	/// <summary>The graph of the node's children, <c>child</c>, when it is a compound node.</summary>
	public CoseGraph? Child { get; set; }

	/// <summary>
	/// <c>paddingLeft</c>, or <c>null</c> where layout-base leaves it undefined. A graph whose parent has one uses it as
	/// its margin.
	/// </summary>
	public double? PaddingLeft { get; set; }

	public double EstimatedSize { get; set; } = int.MinValue;

	public int InclusionTreeDepth { get; set; } = int.MaxValue;

	/// <summary><c>noOfChildren</c>, the weight of the node in the forces.</summary>
	public double NoOfChildren;

	/// <summary>layout-base 2.0.1's <c>nodeRepulsion</c>, which cytoscape-fcose's layout reads. cose-bilkent's does not.</summary>
	public double NodeRepulsion { get; set; } = 4500;

	/// <summary>The nodes whose repulsion the node computes, <c>surrounding</c>.</summary>
	public CoseNode[] Surrounding = [];

	/// <summary>The count of nodes at the start of <see cref="Surrounding"/> that are the node's surrounding.</summary>
	public int SurroundingCount;

	/// <summary>Adds a node after the others of <see cref="Surrounding"/>.</summary>
	public void AddSurrounding(CoseNode node)
	{
		if (SurroundingCount == Surrounding.Length)
		{
			Array.Resize(ref Surrounding, Math.Max(8, SurroundingCount * 2));
		}

		Surrounding[SurroundingCount++] = node;
	}

	public double CenterX => X + Width / 2;

	public double CenterY => Y + Height / 2;

	public double Right => X + Width;

	public double Bottom => Y + Height;

	/// <summary><c>getParent</c>: the compound node of the owner graph.</summary>
	public CoseNode? Parent => Owner?.Parent;

	public void SetCenter(double cx, double cy)
	{
		X = cx - Width / 2;
		Y = cy - Height / 2;
	}

	public void MoveBy(double dx, double dy)
	{
		X += dx;
		Y += dy;
	}

	public double Diagonal() => Math.Sqrt(Width * Width + Height * Height);

	/// <summary><c>getEdgesBetween</c>: the incident edges whose other end is <paramref name="other"/>.</summary>
	public List<CoseEdge> EdgesBetween(CoseNode? other)
	{
		var list = new List<CoseEdge>();
		foreach (var edge in Edges)
		{
			if (edge.Target == other || edge.Source == other)
			{
				list.Add(edge);
			}
		}

		return list;
	}

	/// <summary><c>withChildren</c>: the node and every node below it, in the order of a depth-first walk.</summary>
	public void AddWithChildren(List<CoseNode> into, HashSet<CoseNode> seen)
	{
		if (seen.Add(this))
		{
			into.Add(this);
		}

		if (Child is { } child)
		{
			foreach (var node in child.Nodes)
			{
				node.AddWithChildren(into, seen);
			}
		}
	}

	/// <summary><c>getNoOfChildren</c>: 1 for a node without children, else the count of the leaves below it.</summary>
	public double CountChildren()
	{
		double count = 0;
		if (Child is null)
		{
			count = 1;
		}
		else
		{
			foreach (var node in Child.Nodes)
			{
				count += node.CountChildren();
			}
		}

		return count == 0 ? 1 : count;
	}

	public double CalcEstimatedSize()
	{
		if (Child is null)
		{
			return EstimatedSize = (Width + Height) / 2;
		}

		EstimatedSize = Child.CalcEstimatedSize();
		Width = EstimatedSize;
		Height = EstimatedSize;
		return EstimatedSize;
	}

	/// <summary><c>updateBounds</c> of a compound node: the box of its child graph with that graph's margin.</summary>
	public void UpdateBounds()
	{
		if (Child is not { } child || child.Nodes.Count <= 0)
		{
			return;
		}

		child.UpdateBounds(true);
		X = child.Left;
		Y = child.Top;
		Width = child.Right - child.Left;
		Height = child.Bottom - child.Top;
	}

	/// <summary>
	/// <c>transform</c>: moves the node's top left corner, held to the world boundary, by the inverse of a transform
	/// whose extents are 1.
	/// </summary>
	public void Transform(double worldOrgX, double worldOrgY, double deviceOrgX, double deviceOrgY)
	{
		var left = Math.Clamp(X, -CoseLayout.WorldBoundary, CoseLayout.WorldBoundary);
		var top = Math.Clamp(Y, -CoseLayout.WorldBoundary, CoseLayout.WorldBoundary);
		X = CoseLayout.InverseTransform(left, worldOrgX, deviceOrgX);
		Y = CoseLayout.InverseTransform(top, worldOrgY, deviceOrgY);
	}

	/// <summary>cose-base's <c>propogateDisplacementToChildren</c>.</summary>
	public void PropagateDisplacementToChildren(double dx, double dy)
	{
		foreach (var node in Child!.Nodes)
		{
			if (node.Child is null)
			{
				node.MoveBy(dx, dy);
				node.DisplacementX += dx;
				node.DisplacementY += dy;
			}
			else
			{
				node.PropagateDisplacementToChildren(dx, dy);
			}
		}
	}
}

/// <summary>layout-base's <c>LEdge</c> with <c>FDLayoutEdge</c>'s ideal length.</summary>
internal sealed class CoseEdge(CoseNode source, CoseNode target)
{
	public CoseNode Source { get; set; } = source;

	public CoseNode Target { get; set; } = target;

	public bool IsInterGraph { get; set; }

	public double IdealLength { get; set; }

	/// <summary>layout-base 2.0.1's <c>edgeElasticity</c>, which cytoscape-fcose's layout reads. cose-bilkent's does not.</summary>
	public double EdgeElasticity { get; set; } = 0.45;

	public double Length { get; private set; }

	public double LengthX { get; private set; }

	public double LengthY { get; private set; }

	public bool IsOverlappingSourceAndTarget { get; private set; }

	/// <summary>The lowest graph that holds both ends, <c>lca</c>.</summary>
	public CoseGraph? Lca { get; set; }

	/// <summary>The source or its ancestor that is a node of <see cref="Lca"/>.</summary>
	public CoseNode? SourceInLca { get; set; }

	public CoseNode? TargetInLca { get; set; }

	public CoseNode OtherEnd(CoseNode node) =>
		Source == node ? Target : Target == node ? Source : throw new InvalidOperationException("The node is not an end of the edge.");

	/// <summary><c>getOtherEndInGraph</c>: the other end or its ancestor that is a node of <paramref name="graph"/>.</summary>
	public CoseNode? OtherEndInGraph(CoseNode node, CoseGraph graph)
	{
		var otherEnd = OtherEnd(node);
		var root = graph.Manager.Root;
		while (true)
		{
			if (otherEnd.Owner == graph)
			{
				return otherEnd;
			}

			if (otherEnd.Owner == root)
			{
				return null;
			}

			otherEnd = otherEnd.Owner!.Parent!;
		}
	}

	/// <summary><c>updateLength</c>: the vector between the points where the line of the centres leaves each box.</summary>
	public void UpdateLength(Span<double> clip)
	{
		IsOverlappingSourceAndTarget = CoseGeometry.Intersection(Target, Source, clip);
		if (IsOverlappingSourceAndTarget)
		{
			return;
		}

		LengthX = clip[0] - clip[2];
		LengthY = clip[1] - clip[3];
		if (Math.Abs(LengthX) < 1.0)
		{
			LengthX = CoseGeometry.Sign(LengthX);
		}

		if (Math.Abs(LengthY) < 1.0)
		{
			LengthY = CoseGeometry.Sign(LengthY);
		}

		Length = Math.Sqrt(LengthX * LengthX + LengthY * LengthY);
	}
}

/// <summary>layout-base's <c>LGraph</c>: the nodes and edges of the root or of one compound node.</summary>
internal sealed class CoseGraph(CoseGraphManager manager, CoseNode? parent)
{
	/// <summary><c>DEFAULT_GRAPH_MARGIN</c>.</summary>
	public const double DefaultMargin = 15;

	public CoseGraphManager Manager { get; } = manager;

	/// <summary>The compound node that holds the graph. layout-base gives the root a node of its own.</summary>
	public CoseNode? Parent { get; set; } = parent;

	public List<CoseNode> Nodes { get; } = [];

	public List<CoseEdge> Edges { get; } = [];

	public double Left { get; private set; }

	public double Right { get; private set; }

	public double Top { get; private set; }

	public double Bottom { get; private set; }

	public double EstimatedSize { get; private set; } = int.MinValue;

	public bool IsConnected { get; private set; }

	/// <summary>Adds a node after the others and makes the graph its owner.</summary>
	public CoseNode Add(CoseNode node)
	{
		if (Nodes.Contains(node))
		{
			throw new InvalidOperationException("The node is already in the graph.");
		}

		node.Owner = this;
		Nodes.Add(node);
		return node;
	}

	/// <summary>Adds an edge between two nodes of the graph, after the others in each list that holds it.</summary>
	public CoseEdge Add(CoseEdge edge, CoseNode source, CoseNode target)
	{
		if (source.Owner != this || target.Owner != this)
		{
			throw new InvalidOperationException("Both ends must be nodes of the graph.");
		}

		edge.Source = source;
		edge.Target = target;
		edge.IsInterGraph = false;
		Edges.Add(edge);
		source.Edges.Add(edge);
		if (target != source)
		{
			target.Edges.Add(edge);
		}

		return edge;
	}

	/// <summary>Removes a node with its incident edges.</summary>
	public void Remove(CoseNode node)
	{
		if (node.Owner != this)
		{
			throw new InvalidOperationException("The graph does not own the node.");
		}

		foreach (var edge in node.Edges.ToArray())
		{
			if (edge.IsInterGraph)
			{
				Manager.Remove(edge);
			}
			else
			{
				edge.Source.Owner!.Remove(edge);
			}
		}

		if (!Nodes.Remove(node))
		{
			throw new InvalidOperationException("The node is not in its owner's list.");
		}
	}

	/// <summary>Removes an edge between two nodes of the graph.</summary>
	public void Remove(CoseEdge edge)
	{
		if (edge.Source.Owner != this || edge.Target.Owner != this)
		{
			throw new InvalidOperationException("The graph does not own both ends of the edge.");
		}

		var sourceIndex = edge.Source.Edges.IndexOf(edge);
		var targetIndex = edge.Target.Edges.IndexOf(edge);
		if (sourceIndex < 0 || targetIndex < 0)
		{
			throw new InvalidOperationException("An end of the edge does not hold it.");
		}

		edge.Source.Edges.RemoveAt(sourceIndex);
		if (edge.Target != edge.Source)
		{
			edge.Target.Edges.RemoveAt(targetIndex);
		}

		if (!edge.Source.Owner.Edges.Remove(edge))
		{
			throw new InvalidOperationException("The edge is not in its owner's list.");
		}
	}

	/// <summary>The margin layout-base puts around the nodes: the parent's left padding, or the default.</summary>
	private double Margin() => Nodes[0].Parent?.PaddingLeft ?? DefaultMargin;

	/// <summary><c>updateLeftTop</c>: sets <see cref="Left"/> and <see cref="Top"/>, or returns false for an empty graph.</summary>
	public bool UpdateLeftTop(out double left, out double top)
	{
		top = int.MaxValue;
		left = int.MaxValue;
		foreach (var node in Nodes)
		{
			if (top > node.Y)
			{
				top = node.Y;
			}

			if (left > node.X)
			{
				left = node.X;
			}
		}

		if (top == int.MaxValue)
		{
			return false;
		}

		var margin = Margin();
		Left = left - margin;
		Top = top - margin;
		left = Left;
		top = Top;
		return true;
	}

	/// <summary><c>updateBounds</c>: the box of the nodes, compound nodes first updated when asked, with the margin.</summary>
	public void UpdateBounds(bool recursive)
	{
		double left = int.MaxValue;
		double right = -int.MaxValue;
		double top = int.MaxValue;
		double bottom = -int.MaxValue;
		foreach (var node in Nodes)
		{
			if (recursive && node.Child is not null)
			{
				node.UpdateBounds();
			}

			if (left > node.X)
			{
				left = node.X;
			}

			if (right < node.Right)
			{
				right = node.Right;
			}

			if (top > node.Y)
			{
				top = node.Y;
			}

			if (bottom < node.Bottom)
			{
				bottom = node.Bottom;
			}
		}

		var width = right - left;
		var height = bottom - top;
		var margin = Margin();
		Left = left - margin;
		Right = left + width + margin;
		Top = top - margin;
		Bottom = top + height + margin;
	}

	/// <summary><c>getInclusionTreeDepth</c>: 1 for the root, else the depth of the parent node.</summary>
	public int InclusionTreeDepth() => this == Manager.Root ? 1 : Parent!.InclusionTreeDepth;

	public double CalcEstimatedSize()
	{
		double size = 0;
		foreach (var node in Nodes)
		{
			size += node.CalcEstimatedSize();
		}

		EstimatedSize = size == 0 ? CoseLayout.EmptyCompoundNodeSize : size / Math.Sqrt(Nodes.Count);
		return EstimatedSize;
	}

	/// <summary><c>updateConnected</c>: whether a walk from the first node, through children and edges, reaches every node.</summary>
	public void UpdateConnected()
	{
		if (Nodes.Count == 0)
		{
			IsConnected = true;
			return;
		}

		var queue = new List<CoseNode>();
		var visited = new HashSet<CoseNode>();
		Nodes[0].AddWithChildren(queue, visited);
		for (var head = 0; head < queue.Count; head++)
		{
			foreach (var edge in queue[head].Edges)
			{
				var neighbor = edge.OtherEndInGraph(queue[head], this);
				if (neighbor is not null && !visited.Contains(neighbor))
				{
					neighbor.AddWithChildren(queue, visited);
				}
			}
		}

		IsConnected = false;
		if (visited.Count >= Nodes.Count)
		{
			var inThisGraph = 0;
			foreach (var node in visited)
			{
				if (node.Owner == this)
				{
					inThisGraph++;
				}
			}

			IsConnected = inThisGraph == Nodes.Count;
		}
	}
}

/// <summary>layout-base's <c>LGraphManager</c>: the graphs of a layout, its inter-graph edges and the lists it caches.</summary>
internal sealed class CoseGraphManager
{
	private List<CoseNode>? _allNodes;
	private List<CoseEdge>? _allEdges;

	public CoseGraphManager()
	{
		var rootNode = new CoseNode(-1);
		Root = new CoseGraph(this, rootNode);
		rootNode.Child = Root;
		Graphs.Add(Root);
	}

	public CoseGraph Root { get; }

	/// <summary>The graphs in the order they were added, the root first.</summary>
	public List<CoseGraph> Graphs { get; } = [];

	/// <summary>The edges whose ends are in different graphs.</summary>
	public List<CoseEdge> InterGraphEdges { get; } = [];

	public List<CoseNode>? AllNodesToApplyGravitation { get; private set; }

	/// <summary><c>getAllNodes</c>: each graph's nodes in graph order, cached until <see cref="ResetAllNodes"/>.</summary>
	public List<CoseNode> AllNodes()
	{
		if (_allNodes is null)
		{
			_allNodes = [];
			foreach (var graph in Graphs)
			{
				_allNodes.AddRange(graph.Nodes);
			}
		}

		return _allNodes;
	}

	/// <summary><c>getAllEdges</c>: each graph's edges, then the inter-graph edges, cached until <see cref="ResetAllEdges"/>.</summary>
	public List<CoseEdge> AllEdges()
	{
		if (_allEdges is null)
		{
			_allEdges = [];
			foreach (var graph in Graphs)
			{
				_allEdges.AddRange(graph.Edges);
			}

			_allEdges.AddRange(InterGraphEdges);
		}

		return _allEdges;
	}

	public void ResetAllNodes() => _allNodes = null;

	public void ResetAllEdges() => _allEdges = null;

	public void ResetAllNodesToApplyGravitation() => AllNodesToApplyGravitation = null;

	public void SetAllNodesToApplyGravitation(List<CoseNode> nodes)
	{
		if (AllNodesToApplyGravitation is not null)
		{
			throw new InvalidOperationException("The nodes to apply gravitation to are already set.");
		}

		AllNodesToApplyGravitation = nodes;
	}

	/// <summary>Adds an empty graph after the others as the child graph of <paramref name="parent"/>.</summary>
	public CoseGraph AddGraph(CoseNode parent)
	{
		if (parent.Child is not null)
		{
			throw new InvalidOperationException("The node already has a child graph.");
		}

		var graph = new CoseGraph(this, parent);
		Graphs.Add(graph);
		parent.Child = graph;
		return graph;
	}

	/// <summary>
	/// <c>remove</c> of a graph: removes its edges, then its nodes with their inter-graph edges, then the graph. The
	/// parent node keeps the graph as its child.
	/// </summary>
	public void RemoveGraph(CoseGraph graph)
	{
		foreach (var edge in graph.Edges.ToArray())
		{
			graph.Remove(edge);
		}

		foreach (var node in graph.Nodes.ToArray())
		{
			graph.Remove(node);
		}

		Graphs.Remove(graph);
		graph.Parent = null;
	}

	/// <summary>Adds an edge: to the graph that owns both ends, or as an inter-graph edge.</summary>
	public CoseEdge Add(CoseEdge edge, CoseNode source, CoseNode target)
	{
		var sourceGraph = source.Owner ?? throw new InvalidOperationException("The source is in no graph.");
		var targetGraph = target.Owner ?? throw new InvalidOperationException("The target is in no graph.");
		if (sourceGraph == targetGraph)
		{
			edge.IsInterGraph = false;
			return sourceGraph.Add(edge, source, target);
		}

		edge.IsInterGraph = true;
		edge.Source = source;
		edge.Target = target;
		InterGraphEdges.Add(edge);
		source.Edges.Add(edge);
		target.Edges.Add(edge);
		return edge;
	}

	/// <summary>Removes an inter-graph edge.</summary>
	public void Remove(CoseEdge edge)
	{
		if (!edge.IsInterGraph)
		{
			throw new InvalidOperationException("The edge is not an inter-graph edge.");
		}

		edge.Source.Edges.Remove(edge);
		edge.Target.Edges.Remove(edge);
		InterGraphEdges.Remove(edge);
	}

	public void UpdateBounds() => Root.UpdateBounds(true);

	/// <summary><c>calcLowestCommonAncestors</c>: the lowest graph that holds both ends of each edge.</summary>
	public void CalcLowestCommonAncestors()
	{
		foreach (var edge in AllEdges())
		{
			var sourceNode = edge.Source;
			var targetNode = edge.Target;
			edge.Lca = null;
			edge.SourceInLca = sourceNode;
			edge.TargetInLca = targetNode;
			if (sourceNode == targetNode)
			{
				edge.Lca = sourceNode.Owner;
				continue;
			}

			var sourceAncestorGraph = sourceNode.Owner!;
			while (edge.Lca is null)
			{
				edge.TargetInLca = targetNode;
				var targetAncestorGraph = targetNode.Owner!;
				while (edge.Lca is null)
				{
					if (targetAncestorGraph == sourceAncestorGraph)
					{
						edge.Lca = targetAncestorGraph;
						break;
					}

					if (targetAncestorGraph == Root)
					{
						break;
					}

					edge.TargetInLca = targetAncestorGraph.Parent!;
					targetAncestorGraph = edge.TargetInLca.Owner!;
				}

				if (sourceAncestorGraph == Root)
				{
					break;
				}

				if (edge.Lca is null)
				{
					edge.SourceInLca = sourceAncestorGraph.Parent!;
					sourceAncestorGraph = edge.SourceInLca.Owner!;
				}
			}

			if (edge.Lca is null)
			{
				throw new InvalidOperationException("An edge has no common ancestor graph.");
			}
		}
	}

	/// <summary><c>calcInclusionTreeDepths</c>: 1 for the nodes of the root, one more for each compound level.</summary>
	public void CalcInclusionTreeDepths(CoseGraph graph, int depth)
	{
		foreach (var node in graph.Nodes)
		{
			node.InclusionTreeDepth = depth;
			if (node.Child is not null)
			{
				CalcInclusionTreeDepths(node.Child, depth + 1);
			}
		}
	}

	/// <summary><c>includesInvalidEdge</c>: whether an inter-graph edge joins a node to its ancestor.</summary>
	public bool IncludesInvalidEdge()
	{
		foreach (var edge in InterGraphEdges)
		{
			if (IsOneAncestorOfOther(edge.Source, edge.Target))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>layout-base 2.0.1's <c>includesInvalidEdge</c>: removes each inter-graph edge that joins a node to its ancestor.</summary>
	public void RemoveInvalidEdges()
	{
		foreach (var edge in InterGraphEdges.ToArray())
		{
			if (IsOneAncestorOfOther(edge.Source, edge.Target))
			{
				Remove(edge);
			}
		}

		ResetAllEdges();
	}

	private static bool IsOneAncestorOfOther(CoseNode first, CoseNode second)
	{
		if (first == second)
		{
			return true;
		}

		return IsAncestor(second, first) || IsAncestor(first, second);
	}

	private static bool IsAncestor(CoseNode ancestor, CoseNode node)
	{
		for (var graph = node.Owner; graph?.Parent is { } parent; graph = parent.Owner)
		{
			if (parent == ancestor)
			{
				return true;
			}
		}

		return false;
	}
}
