using InauguralSwim;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Cose;

/// <summary>
/// A node of a cose-bilkent layout's input: its size and the centre it starts at, as cytoscape's <c>position</c> and
/// <c>layoutDimensions</c> give them.
/// </summary>
internal readonly struct CoseInputNode(double width, double height, double x = 0, double y = 0)
{
	public double Width { get; } = width;

	public double Height { get; } = height;

	public double X { get; } = x;

	public double Y { get; } = y;

	/// <summary>The index of the compound node that holds the node, cytoscape's <c>parent</c>, or -1 for none.</summary>
	public int Parent { get; init; } = -1;

	/// <summary>
	/// <c>parseInt</c> of the node's <c>padding</c> style, which a compound node's children keep from its border and
	/// which tiling adds around its members. cytoscape's default style gives a compound node 10 and any other node 0.
	/// </summary>
	public double Padding { get; init; }

	/// <summary>
	/// The node's cytoscape id, or <c>null</c> for its index as text. Tiling keys its groups by the ids of their
	/// compound nodes, so the ids decide the order of the groups as JavaScript's key order does.
	/// </summary>
	public string? Id { get; init; }
}

/// <summary>
/// cytoscape-cose-bilkent 4.1.0's <c>run</c> with cose-base 1.0.3's <c>CoSELayout</c> and layout-base 1.0.2's
/// <c>Layout</c> and <c>FDLayout</c>: the nesting of compound nodes, the tiling of nodes without edges and of compound
/// nodes whose members have none, the radial start of a forest, the random start and tree reduction of any other graph,
/// and the spring embedder, with the cooling and the grid of the FR variant. It gives the centre of each node where
/// cytoscape puts it once the layout ends. The arithmetic follows the JavaScript's order, and <c>Math.sin</c>,
/// <c>Math.cos</c>, <c>Math.log</c> and <c>Math.pow</c> go through <see cref="JsMath"/>.
/// </summary>
internal sealed class CoseLayout
{
	/// <summary><c>LayoutConstants.WORLD_BOUNDARY</c>.</summary>
	public const double WorldBoundary = 1000000;

	/// <summary><c>LayoutConstants.EMPTY_COMPOUND_NODE_SIZE</c>.</summary>
	public const double EmptyCompoundNodeSize = 40;

	private const double InitialWorldBoundary = WorldBoundary / 1000;
	private const double WorldCenterX = 1200;
	private const double WorldCenterY = 900;
	private const double SimpleNodeSize = 40;
	private const int ConvergenceCheckPeriod = 100;
	private const int GridCalculationCheckPeriod = 10;
	private const double CoolingAdaptationFactor = 0.33;
	private const double AdaptationLowerNodeLimit = 1000;
	private const double AdaptationUpperNodeLimit = 5000;
	private const double MaxNodeDisplacementIncremental = 100.0;
	private const double MaxNodeDisplacement = MaxNodeDisplacementIncremental * 3;

	// layout-base computes these from DEFAULT_EDGE_LENGTH when it loads, before an option can change it.
	private const double MinRepulsionDist = 50 / 10.0;
	private const double DefaultRadialSeparation = 50;
	private const double DefaultComponentSeparation = 60;

	private readonly CoseOptions _options;
	private readonly CoseRandom _random;
	private readonly LayoutCheck _check;
	private readonly CoseGraphManager _graphManager = new();
	private readonly double[] _clip = new double[4];
	private CoseTiling? _tiling;
	// Marks of the nodes a surrounding update has processed, and of those in the current node's surrounding, in place
	// of calculateRepulsionForceOfANode's sets.
	private int _processedMark;
	private int _surroundingMark;

	// AllNodes as an array, which the force loops index without a call in a build the JIT does not optimize.
	private CoseNode[] _nodeArray = [];
	private List<CoseNode>? _nodeArraySource;

	// The constants getUserOptions sets from the options.
	private readonly double _defaultEdgeLength;
	private readonly int _layoutQuality;
	private readonly bool _incremental;

	// FDLayout's fields.
	private readonly double _idealEdgeLength;
	private readonly double _springConstant;
	private readonly double _repulsionConstant;
	private readonly double _gravityConstant;
	private readonly double _compoundGravityConstant;
	private readonly double _gravityRangeFactor;
	private readonly double _compoundGravityRangeFactor;
	private readonly double _displacementThresholdPerNode;
	private double _coolingFactor;
	private double _initialCoolingFactor;
	private double _totalDisplacement;
	private double _oldTotalDisplacement;
	private double _maxIterations;
	private int _totalIterations;
	private double _maxNodeDisplacement;
	private double _totalDisplacementThreshold;
	private double _repulsionRange;

	// The FR grid: cells of nodes, column by column, made on first use. Only the cells in _usedCells hold nodes, so a
	// grid update clears those and not every cell of a wide layout.
	private readonly List<CoseNode> _emptyCell = [];
	private List<CoseNode>?[] _cells = [];
	private readonly List<int> _usedCells = [];
	private int _gridColumns;
	private int _gridRows;

	// CoSELayout's fields.
	private List<CoseNode> _nodesWithGravity = [];
	private List<List<PrunedNode>> _prunedNodesAll = [];
	private int _growTreeIterations;
	private int _afterGrowthIterations;
	private bool _isTreeGrowing;
	private bool _isGrowthFinished;
	private int _coolingCycle;
	private double _maxCoolingCycle;
	private double _finalTemperature;
	private double _coolingAdjuster;

	private CoseLayout(CoseOptions options, CoseRandom random, LayoutCheck check)
	{
		_options = options;
		_random = random;
		_check = check;
		_defaultEdgeLength = options.IdealEdgeLength;
		_layoutQuality = (int)options.Quality;
		_incremental = !options.Randomize;

		_idealEdgeLength = _defaultEdgeLength < 10 ? 10 : _defaultEdgeLength;
		_springConstant = options.EdgeElasticity;
		_repulsionConstant = options.NodeRepulsion;
		_gravityConstant = options.Gravity;
		_compoundGravityConstant = options.GravityCompound;
		_gravityRangeFactor = options.GravityRange;
		_compoundGravityRangeFactor = options.GravityRangeCompound;
		_displacementThresholdPerNode = (3.0 * _defaultEdgeLength) / 100;
		_coolingFactor = options.InitialEnergyOnIncremental;
		_initialCoolingFactor = options.InitialEnergyOnIncremental;
		_maxIterations = options.NumIter;
	}

	/// <summary>
	/// Lays out <paramref name="nodes"/> joined by <paramref name="edges"/>, index pairs into the nodes, and returns
	/// each node's centre. An edge from a node to itself, or between two nodes an earlier edge already joins in either
	/// direction, is left out, as cytoscape-cose-bilkent leaves it out. The centre of a compound node is that of the box
	/// the layout gives it. cytoscape gives a compound node no position of its own, and draws it around its children.
	/// </summary>
	/// <param name="random">The random sources, which the layout moves on.</param>
	/// <param name="check">Stops the layout part way, or <c>null</c> for no check.</param>
	/// <exception cref="ArgumentException">A node's <see cref="CoseInputNode.Parent"/> is not a node, or is the node or one of its children.</exception>
	/// <exception cref="InvalidOperationException">
	/// cose-base's tiling fails, as it does when every row of a group it tiles has no width.
	/// </exception>
	public static (double X, double Y)[] Run(
		IReadOnlyList<CoseInputNode> nodes,
		IReadOnlyList<(int Source, int Target)> edges,
		CoseOptions options,
		CoseRandom random,
		LayoutCheck? check = null)
	{
		ArgumentNullException.ThrowIfNull(nodes);
		ArgumentNullException.ThrowIfNull(edges);
		ArgumentNullException.ThrowIfNull(options);
		ArgumentNullException.ThrowIfNull(random);
		var layout = new CoseLayout(options, random, check ?? LayoutCheck.None);
		var lNodes = layout.AddNodes(nodes);
		layout.AddEdges(lNodes, edges);
		layout.RunLayout();
		var centers = new (double X, double Y)[lNodes.Length];
		for (var i = 0; i < lNodes.Length; i++)
		{
			centers[i] = (lNodes[i].CenterX, lNodes[i].CenterY);
		}

		return centers;
	}

	/// <summary><c>Transform.inverseTransformX</c> with extents of 1.</summary>
	public static double InverseTransform(double value, double worldOrg, double deviceOrg) => worldOrg + ((value - deviceOrg) * 1.0 / 1.0);

	// cytoscape-cose-bilkent's getTopMostNodes and processChildrenList: the nodes without a parent in the root graph,
	// and the children of each compound node in a graph of their own, added depth first, each in input order.
	private CoseNode[] AddNodes(IReadOnlyList<CoseInputNode> nodes)
	{
		var children = new List<int>?[nodes.Count];
		var topMost = new List<int>();
		for (var i = 0; i < nodes.Count; i++)
		{
			var parent = nodes[i].Parent;
			if (parent == -1)
			{
				topMost.Add(i);
				continue;
			}

			if (parent < 0 || parent >= nodes.Count)
			{
				throw new ArgumentException($"Node {i} has parent {parent}, which is not a node.", nameof(nodes));
			}

			(children[parent] ??= []).Add(i);
		}

		var lNodes = new CoseNode[nodes.Count];
		AddChildren(_graphManager.Root, topMost, nodes, children, lNodes);
		var missing = Array.IndexOf(lNodes, null);
		if (missing >= 0)
		{
			throw new ArgumentException($"Node {missing} is its own ancestor.", nameof(nodes));
		}

		return lNodes;
	}

	private void AddChildren(CoseGraph graph, List<int> members, IReadOnlyList<CoseInputNode> nodes, List<int>?[] children, CoseNode[] lNodes)
	{
		foreach (var i in members)
		{
			var input = nodes[i];
			var node = new CoseNode(i, input.Id ?? JsNumber.ToString(i))
			{
				X = input.X - input.Width / 2,
				Y = input.Y - input.Height / 2,
				Width = input.Width,
				Height = input.Height,
				PaddingLeft = input.Padding,
			};
			if (double.IsNaN(node.X))
			{
				node.X = 0;
			}

			if (double.IsNaN(node.Y))
			{
				node.Y = 0;
			}

			lNodes[i] = graph.Add(node);
			if (children[i] is { } own)
			{
				AddChildren(_graphManager.AddGraph(node), own, nodes, children, lNodes);
			}
		}
	}

	private void AddEdges(CoseNode[] lNodes, IReadOnlyList<(int Source, int Target)> edges)
	{
		foreach (var (s, t) in edges)
		{
			var source = lNodes[s];
			var target = lNodes[t];
			if (source != target && source.EdgesBetween(target).Count == 0)
			{
				_graphManager.Add(new CoseEdge(source, target), source, target);
			}
		}
	}

	// Layout.runLayout with CoSELayout's tilingPreLayout and tilingPostLayout. A graph whose root is empty, or with an
	// edge between a compound node and a node inside it, is not laid out, but its tiled groups are still put back.
	private void RunLayout()
	{
		if (_options.Tile)
		{
			_tiling = new CoseTiling(_graphManager, _options);
			_tiling.PreLayout();
		}

		InitParameters();
		if (_graphManager.Root.Nodes.Count > 0 && !_graphManager.IncludesInvalidEdge())
		{
			ClassicLayout();
			if (!_incremental)
			{
				Transform(0, 0);
			}
		}

		_tiling?.PostLayout();
	}

	private void InitParameters()
	{
		_totalIterations = 0;
		_prunedNodesAll = [];
		_growTreeIterations = 0;
		_afterGrowthIterations = 0;
		_isTreeGrowing = false;
		_isGrowthFinished = false;
		_coolingCycle = 0;
		_maxCoolingCycle = _maxIterations / ConvergenceCheckPeriod;
		_finalTemperature = ConvergenceCheckPeriod / _maxIterations;
		_coolingAdjuster = 1;
	}

	private void ClassicLayout()
	{
		_nodesWithGravity = CalculateNodesToApplyGravitationTo();
		_graphManager.SetAllNodesToApplyGravitation(_nodesWithGravity);
		foreach (var node in _graphManager.AllNodes())
		{
			node.NoOfChildren = node.CountChildren();
		}

		_graphManager.CalcLowestCommonAncestors();
		_graphManager.CalcInclusionTreeDepths(_graphManager.Root, 1);
		_graphManager.Root.CalcEstimatedSize();
		CalcIdealEdgeLengths();

		if (!_incremental)
		{
			var forest = FlatForest();
			if (forest.Count > 0)
			{
				PositionNodesRadially(forest);
			}
			else
			{
				ReduceTrees();
				ApplyGravitationToRemainingNodes();
				PositionNodesRandomly(_graphManager.Root);
				_graphManager.Root.UpdateBounds(true);
			}
		}

		InitSpringEmbedder();
		while (!Tick())
		{
		}

		_graphManager.UpdateBounds();
	}

	private List<CoseNode> CalculateNodesToApplyGravitationTo()
	{
		var list = new List<CoseNode>();
		foreach (var graph in _graphManager.Graphs)
		{
			graph.UpdateConnected();
			if (!graph.IsConnected)
			{
				list.AddRange(graph.Nodes);
			}
		}

		return list;
	}

	// The nodes with gravity that are still in the graph, in their first order.
	private void ApplyGravitationToRemainingNodes()
	{
		_graphManager.ResetAllNodesToApplyGravitation();
		var allNodes = new HashSet<CoseNode>(_graphManager.AllNodes());
		_graphManager.SetAllNodesToApplyGravitation(_nodesWithGravity.FindAll(allNodes.Contains));
	}

	private void CalcIdealEdgeLengths()
	{
		foreach (var edge in _graphManager.AllEdges())
		{
			edge.IdealLength = _idealEdgeLength;
			if (!edge.IsInterGraph)
			{
				continue;
			}

			var sizeOfSourceInLca = edge.SourceInLca!.EstimatedSize;
			var sizeOfTargetInLca = edge.TargetInLca!.EstimatedSize;
			edge.IdealLength += sizeOfSourceInLca + sizeOfTargetInLca - 2 * SimpleNodeSize;
			var lcaDepth = edge.Lca!.InclusionTreeDepth();
			edge.IdealLength += _defaultEdgeLength * _options.NestingFactor
				* (edge.Source.InclusionTreeDepth + edge.Target.InclusionTreeDepth - 2 * lcaDepth);
		}
	}

	// Layout.transform: moves every node so that the root's top left, with its margin, lands on the given point.
	private void Transform(double newLeft, double newTop)
	{
		if (!_graphManager.Root.UpdateLeftTop(out var left, out var top))
		{
			return;
		}

		foreach (var node in _graphManager.AllNodes())
		{
			node.Transform(newLeft, newTop, left, top);
		}
	}

	// Layout.positionNodesRandomly.
	private void PositionNodesRandomly(CoseGraph graph)
	{
		foreach (var node in graph.Nodes)
		{
			if (node.Child is null || node.Child.Nodes.Count == 0)
			{
				Scatter(node);
			}
			else
			{
				PositionNodesRandomly(node.Child);
				node.UpdateBounds();
			}
		}
	}

	// LNode.scatter: the top left at a random point within the initial world boundary of the world centre.
	private void Scatter(CoseNode node)
	{
		const double min = -InitialWorldBoundary;
		const double max = InitialWorldBoundary;
		node.X = WorldCenterX + (_random.NextDouble(_options.NodeMath) * (max - min)) + min;
		node.Y = WorldCenterY + (_random.NextDouble(_options.NodeMath) * (max - min)) + min;
	}

	// Layout.getFlatForest: the trees of the graph in breadth-first order, or none when a component has a cycle.
	private List<List<CoseNode>> FlatForest()
	{
		var flatForest = new List<List<CoseNode>>();
		var allNodes = _graphManager.Root.Nodes;
		foreach (var node in allNodes)
		{
			if (node.Child is not null)
			{
				return flatForest;
			}
		}

		var isForest = true;
		var visited = new List<CoseNode>();
		var visitedSet = new HashSet<CoseNode>();
		var parents = new Dictionary<CoseNode, CoseNode>();
		var toBeVisited = new Queue<CoseNode>();
		var unProcessedNodes = new List<CoseNode>(allNodes);
		while (unProcessedNodes.Count > 0 && isForest)
		{
			toBeVisited.Enqueue(unProcessedNodes[0]);
			while (toBeVisited.Count > 0 && isForest)
			{
				var currentNode = toBeVisited.Dequeue();
				if (visitedSet.Add(currentNode))
				{
					visited.Add(currentNode);
				}

				foreach (var edge in currentNode.Edges)
				{
					var neighbor = edge.OtherEnd(currentNode);
					if (parents.GetValueOrDefault(currentNode) == neighbor)
					{
						continue;
					}

					if (!visitedSet.Contains(neighbor))
					{
						toBeVisited.Enqueue(neighbor);
						parents[neighbor] = currentNode;
					}
					else
					{
						isForest = false;
						break;
					}
				}
			}

			if (!isForest)
			{
				flatForest.Clear();
			}
			else
			{
				flatForest.Add([.. visited]);
				foreach (var node in visited)
				{
					unProcessedNodes.Remove(node);
				}

				visited.Clear();
				visitedSet.Clear();
				parents.Clear();
			}
		}

		return flatForest;
	}

	// CoSELayout.positionNodesRadially: each tree laid out radially from its centre, the trees in rows.
	private void PositionNodesRadially(List<List<CoseNode>> forest)
	{
		double startX;
		double startY;
		var numberOfColumns = Math.Ceiling(Math.Sqrt(forest.Count));
		double height = 0;
		double currentY = 0;
		double currentX = 0;
		(double X, double Y) point = (0, 0);

		for (var i = 0; i < forest.Count; i++)
		{
			if (i % numberOfColumns == 0)
			{
				currentX = 0;
				currentY = height;
				if (i != 0)
				{
					currentY += DefaultComponentSeparation;
				}

				height = 0;
			}

			var tree = forest[i];
			var centerNode = FindCenterOfTree(tree);
			startX = currentX;
			startY = currentY;
			point = RadialLayout(tree, centerNode, startX, startY, _options.NodeMath);
			if (point.Y > height)
			{
				height = Math.Floor(point.Y);
			}

			currentX = Math.Floor(point.X + DefaultComponentSeparation);
		}

		Transform(WorldCenterX - point.X / 2, WorldCenterY - point.Y / 2);
	}

	// Layout.findCenterOfTree. Its loop removes the node at each index of the list as it walks it, so each pass keeps
	// the nodes at odd places. It also counts down the degrees of the neighbours, which decides nothing, so that part is
	// left out.
	private static CoseNode FindCenterOfTree(List<CoseNode> tree)
	{
		var list = new List<CoseNode>(tree);
		while (list.Count is not (1 or 2))
		{
			for (var i = 0; i < list.Count; i++)
			{
				list.RemoveAt(i);
			}
		}

		return list[0];
	}

	// CoSELayout.radialLayout: returns the bottom right corner of the tree once its top left is at the starting point.
	private static (double X, double Y) RadialLayout(List<CoseNode> tree, CoseNode centerNode, double startX, double startY, bool nodeMath)
	{
		var radialSeparation = Math.Max(MaxDiagonalInTree(tree), DefaultRadialSeparation);
		BranchRadialLayout(centerNode, null, 0, 359, 0, radialSeparation, nodeMath);

		double left = int.MaxValue;
		double right = -int.MaxValue;
		double top = int.MaxValue;
		double bottom = -int.MaxValue;
		foreach (var node in tree)
		{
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
		foreach (var node in tree)
		{
			node.Transform(startX, startY, left, top);
		}

		return (InverseTransform(left + width, startX, left), InverseTransform(top + height, startY, top));
	}

	private static double MaxDiagonalInTree(List<CoseNode> tree)
	{
		double maxDiagonal = int.MinValue;
		foreach (var node in tree)
		{
			var diagonal = node.Diagonal();
			if (diagonal > maxDiagonal)
			{
				maxDiagonal = diagonal;
			}
		}

		return maxDiagonal;
	}

	// CoSELayout.branchRadialLayout: the node at the middle of its angle range, its children sharing the range a ring
	// further out, starting after the edge to the parent.
	private static void BranchRadialLayout(CoseNode node, CoseNode? parentOfNode, double startAngle, double endAngle, double distance, double radialSeparation, bool nodeMath)
	{
		var halfInterval = ((endAngle - startAngle) + 1) / 2;
		if (halfInterval < 0)
		{
			halfInterval += 180;
		}

		var nodeAngle = (halfInterval + startAngle) % 360;
		var teta = (nodeAngle * CoseGeometry.TwoPi) / 360;
		node.SetCenter(distance * (nodeMath ? JsMath.Cos(teta) : JsMath.ChromiumCos(teta)), distance * (nodeMath ? JsMath.Sin(teta) : JsMath.ChromiumSin(teta)));

		var neighborEdges = new List<CoseEdge>(node.Edges);
		var childCount = neighborEdges.Count;
		if (parentOfNode is not null)
		{
			childCount--;
		}

		var branchCount = 0;
		var incEdgesCount = neighborEdges.Count;
		var edges = node.EdgesBetween(parentOfNode);
		while (edges.Count > 1)
		{
			var temp = edges[0];
			edges.RemoveAt(0);
			neighborEdges.Remove(temp);
			incEdgesCount--;
			childCount--;
		}

		var startIndex = parentOfNode is not null ? (neighborEdges.IndexOf(edges[0]) + 1) % incEdgesCount : 0;
		var stepAngle = Math.Abs(endAngle - startAngle) / childCount;
		for (var i = startIndex; branchCount != childCount; i = (i + 1) % incEdgesCount)
		{
			var currentNeighbor = neighborEdges[i].OtherEnd(node);
			if (currentNeighbor == parentOfNode)
			{
				continue;
			}

			var childStartAngle = (startAngle + branchCount * stepAngle) % 360;
			var childEndAngle = (childStartAngle + stepAngle) % 360;
			BranchRadialLayout(currentNeighbor, node, childStartAngle, childEndAngle, distance + radialSeparation, radialSeparation, nodeMath);
			branchCount++;
		}
	}

	// CoSELayout.reduceTrees: removes leaves step by step until none is left, and keeps each step's nodes with their
	// edges and graphs for growTree.
	private void ReduceTrees()
	{
		var prunedNodesAll = new List<List<PrunedNode>>();
		var containsLeaf = true;
		while (containsLeaf)
		{
			var allNodes = _graphManager.AllNodes();
			var prunedNodesInStepTemp = new List<PrunedNode>();
			containsLeaf = false;
			foreach (var node in allNodes)
			{
				if (node.Edges.Count == 1 && !node.Edges[0].IsInterGraph && node.Child is null)
				{
					prunedNodesInStepTemp.Add(new PrunedNode(node, node.Edges[0], node.Owner!));
					containsLeaf = true;
				}
			}

			if (containsLeaf)
			{
				var prunedNodesInStep = new List<PrunedNode>();
				foreach (var pruned in prunedNodesInStepTemp)
				{
					if (pruned.Node.Edges.Count == 1)
					{
						prunedNodesInStep.Add(pruned);
						pruned.Node.Owner!.Remove(pruned.Node);
					}
				}

				prunedNodesAll.Add(prunedNodesInStep);
				_graphManager.ResetAllNodes();
				_graphManager.ResetAllEdges();
			}
		}

		_prunedNodesAll = prunedNodesAll;
	}

	// CoSELayout.growTree: puts back the nodes of the last pruning step.
	private void GrowTree()
	{
		var prunedNodesInStep = _prunedNodesAll[^1];
		foreach (var pruned in prunedNodesInStep)
		{
			FindPlaceForPrunedNode(pruned);
			pruned.Owner.Add(pruned.Node);
			pruned.Owner.Add(pruned.Edge, pruned.Edge.Source, pruned.Edge.Target);
		}

		_prunedNodesAll.RemoveAt(_prunedNodesAll.Count - 1);
		_graphManager.ResetAllNodes();
		_graphManager.ResetAllEdges();
	}

	// CoSELayout.findPlaceforPrunedNode: the side of the node it connects to whose grid cells hold the fewest nodes,
	// and a random one of the free sides when two or four are free.
	private void FindPlaceForPrunedNode(PrunedNode pruned)
	{
		var prunedNode = pruned.Node;
		var nodeToConnect = prunedNode == pruned.Edge.Source ? pruned.Edge.Target : pruned.Edge.Source;
		var startGridX = nodeToConnect.StartX;
		var finishGridX = nodeToConnect.FinishX;
		var startGridY = nodeToConnect.StartY;
		var finishGridY = nodeToConnect.FinishY;

		Span<int> controlRegions = stackalloc int[4];
		if (startGridY > 0)
		{
			for (var i = startGridX; i <= finishGridX; i++)
			{
				controlRegions[0] += Cell(i, startGridY - 1).Count + Cell(i, startGridY).Count - 1;
			}
		}

		if (finishGridX < _gridColumns - 1)
		{
			for (var i = startGridY; i <= finishGridY; i++)
			{
				controlRegions[1] += Cell(finishGridX + 1, i).Count + Cell(finishGridX, i).Count - 1;
			}
		}

		if (finishGridY < _gridRows - 1)
		{
			for (var i = startGridX; i <= finishGridX; i++)
			{
				controlRegions[2] += Cell(i, finishGridY + 1).Count + Cell(i, finishGridY).Count - 1;
			}
		}

		if (startGridX > 0)
		{
			for (var i = startGridY; i <= finishGridY; i++)
			{
				controlRegions[3] += Cell(startGridX - 1, i).Count + Cell(startGridX, i).Count - 1;
			}
		}

		var min = int.MaxValue;
		var minCount = 0;
		var minIndex = 0;
		for (var j = 0; j < controlRegions.Length; j++)
		{
			if (controlRegions[j] < min)
			{
				min = controlRegions[j];
				minCount = 1;
				minIndex = j;
			}
			else if (controlRegions[j] == min)
			{
				minCount++;
			}
		}

		int side;
		if (minCount == 3 && min == 0)
		{
			side = controlRegions[0] == 0 && controlRegions[1] == 0 && controlRegions[2] == 0 ? 1
				: controlRegions[0] == 0 && controlRegions[1] == 0 && controlRegions[3] == 0 ? 0
				: controlRegions[0] == 0 && controlRegions[2] == 0 && controlRegions[3] == 0 ? 3
				: 2;
		}
		else if (minCount == 2 && min == 0)
		{
			var random = Math.Floor(_random.MathRandom() * 2);
			var (first, second) = controlRegions[0] == 0 && controlRegions[1] == 0 ? (0, 1)
				: controlRegions[0] == 0 && controlRegions[2] == 0 ? (0, 2)
				: controlRegions[0] == 0 && controlRegions[3] == 0 ? (0, 3)
				: controlRegions[1] == 0 && controlRegions[2] == 0 ? (1, 2)
				: controlRegions[1] == 0 && controlRegions[3] == 0 ? (1, 3)
				: (2, 3);
			side = random == 0 ? first : second;
		}
		else if (minCount == 4 && min == 0)
		{
			side = (int)Math.Floor(_random.MathRandom() * 4);
		}
		else
		{
			side = minIndex;
		}

		switch (side)
		{
			case 0:
				prunedNode.SetCenter(nodeToConnect.CenterX, nodeToConnect.CenterY - nodeToConnect.Height / 2 - _defaultEdgeLength - prunedNode.Height / 2);
				break;
			case 1:
				prunedNode.SetCenter(nodeToConnect.CenterX + nodeToConnect.Width / 2 + _defaultEdgeLength + prunedNode.Width / 2, nodeToConnect.CenterY);
				break;
			case 2:
				prunedNode.SetCenter(nodeToConnect.CenterX, nodeToConnect.CenterY + nodeToConnect.Height / 2 + _defaultEdgeLength + prunedNode.Height / 2);
				break;
			default:
				prunedNode.SetCenter(nodeToConnect.CenterX - nodeToConnect.Width / 2 - _defaultEdgeLength - prunedNode.Width / 2, nodeToConnect.CenterY);
				break;
		}
	}

	// FDLayout.initSpringEmbedder.
	private void InitSpringEmbedder()
	{
		double s = _graphManager.AllNodes().Count;
		if (_incremental)
		{
			if (s > AdaptationLowerNodeLimit)
			{
				_coolingFactor = Math.Max(
					_coolingFactor * CoolingAdaptationFactor,
					_coolingFactor - (s - AdaptationLowerNodeLimit) / (AdaptationUpperNodeLimit - AdaptationLowerNodeLimit) * _coolingFactor * (1 - CoolingAdaptationFactor));
			}

			_maxNodeDisplacement = MaxNodeDisplacementIncremental;
		}
		else
		{
			_coolingFactor = s > AdaptationLowerNodeLimit
				? Math.Max(CoolingAdaptationFactor, 1.0 - (s - AdaptationLowerNodeLimit) / (AdaptationUpperNodeLimit - AdaptationLowerNodeLimit) * (1 - CoolingAdaptationFactor))
				: 1.0;
			_initialCoolingFactor = _coolingFactor;
			_maxNodeDisplacement = MaxNodeDisplacement;
		}

		_maxIterations = Math.Max(s * 5, _maxIterations);
		_totalDisplacementThreshold = _displacementThresholdPerNode * s;
		_repulsionRange = 2 * (0 + 1) * _idealEdgeLength;
	}

	// CoSELayout.tick: one iteration of the spring embedder, true once the layout has ended.
	private bool Tick()
	{
		_check.Tick();
		_totalIterations++;

		if (_totalIterations == _maxIterations && !_isTreeGrowing && !_isGrowthFinished)
		{
			if (_prunedNodesAll.Count > 0)
			{
				_isTreeGrowing = true;
			}
			else
			{
				return true;
			}
		}

		if (_totalIterations % ConvergenceCheckPeriod == 0 && !_isTreeGrowing && !_isGrowthFinished)
		{
			if (IsConverged())
			{
				if (_prunedNodesAll.Count > 0)
				{
					_isTreeGrowing = true;
				}
				else
				{
					return true;
				}
			}

			_coolingCycle++;
			if (_layoutQuality == 0)
			{
				_coolingAdjuster = _coolingCycle;
			}
			else if (_layoutQuality == 1)
			{
				_coolingAdjuster = _coolingCycle / 3.0;
			}

			var exponent = JsMath.Log(100 * (_initialCoolingFactor - _finalTemperature)) / JsMath.Log(_maxCoolingCycle);
			var power = _options.NodeMath ? JsMath.Pow(_coolingCycle, exponent) : JsMath.ChromiumPow(_coolingCycle, exponent);
			_coolingFactor = Math.Max(_initialCoolingFactor - power / 100 * _coolingAdjuster, _finalTemperature);
		}

		if (_isTreeGrowing)
		{
			if (_growTreeIterations % 10 == 0)
			{
				if (_prunedNodesAll.Count > 0)
				{
					_graphManager.UpdateBounds();
					UpdateGrid();
					GrowTree();
					ApplyGravitationToRemainingNodes();
					_graphManager.UpdateBounds();
					UpdateGrid();
					_coolingFactor = _options.InitialEnergyOnIncremental;
				}
				else
				{
					_isTreeGrowing = false;
					_isGrowthFinished = true;
				}
			}

			_growTreeIterations++;
		}

		if (_isGrowthFinished)
		{
			if (IsConverged())
			{
				return true;
			}

			if (_afterGrowthIterations % 10 == 0)
			{
				_graphManager.UpdateBounds();
				UpdateGrid();
			}

			_coolingFactor = _options.InitialEnergyOnIncremental * ((100 - _afterGrowthIterations) / 100.0);
			_afterGrowthIterations++;
		}

		var gridUpdateAllowed = !_isTreeGrowing && !_isGrowthFinished;
		var forceToNodeSurroundingUpdate = (_growTreeIterations % 10 == 1 && _isTreeGrowing) || (_afterGrowthIterations % 10 == 1 && _isGrowthFinished);

		_totalDisplacement = 0;
		_graphManager.UpdateBounds();
		CalcSpringForces();
		CalcRepulsionForces(gridUpdateAllowed, forceToNodeSurroundingUpdate);
		CalcGravitationalForces();
		MoveNodes();
		return false;
	}

	private bool IsConverged()
	{
		var oscillating = false;
		if (_totalIterations > _maxIterations / 3)
		{
			oscillating = Math.Abs(_totalDisplacement - _oldTotalDisplacement) < 2;
		}

		var converged = _totalDisplacement < _totalDisplacementThreshold;
		_oldTotalDisplacement = _totalDisplacement;
		return converged || oscillating;
	}

	private void CalcSpringForces()
	{
		var clip = _clip.AsSpan();
		foreach (var edge in _graphManager.AllEdges())
		{
			var source = edge.Source;
			var target = edge.Target;
			edge.UpdateLength(clip);
			if (edge.IsOverlappingSourceAndTarget)
			{
				continue;
			}

			var length = edge.Length;
			if (length == 0)
			{
				continue;
			}

			var springForce = _springConstant * (length - edge.IdealLength);
			var springForceX = springForce * (edge.LengthX / length);
			var springForceY = springForce * (edge.LengthY / length);
			source.SpringForceX += springForceX;
			source.SpringForceY += springForceY;
			target.SpringForceX -= springForceX;
			target.SpringForceY -= springForceY;
		}
	}

	private void CalcRepulsionForces(bool gridUpdateAllowed, bool forceToNodeSurroundingUpdate)
	{
		var nodes = _graphManager.AllNodes();
		var update = (_totalIterations % GridCalculationCheckPeriod == 1 && gridUpdateAllowed) || forceToNodeSurroundingUpdate;
		if (_totalIterations % GridCalculationCheckPeriod == 1 && gridUpdateAllowed)
		{
			UpdateGrid();
		}

		if (!ReferenceEquals(nodes, _nodeArraySource))
		{
			_nodeArray = [.. nodes];
			_nodeArraySource = nodes;
		}

		var all = _nodeArray;
		if (update)
		{
			var processedMark = ++_processedMark;
			for (var i = 0; i < all.Length; i++)
			{
				_check.Tick();
				UpdateSurrounding(all[i], processedMark);
				all[i].ProcessedMark = processedMark;
			}
		}

		// The surroundings read positions and the forces move none, so computing them all first keeps every value. The
		// loop is calcRepulsionForce for each pair. Only the pairs of nodeA's own loop change its force, so the force is
		// summed in locals in the same order and written back after the loop.
		var separationBuffer = _defaultEdgeLength / 2.0;
		var repulsionConstant = _repulsionConstant;
		for (var i = 0; i < all.Length; i++)
		{
			_check.Tick();
			var nodeA = all[i];
			var surrounding = nodeA.Surrounding;
			var count = nodeA.SurroundingCount;
			var aX = nodeA.X;
			var aY = nodeA.Y;
			var aWidth = nodeA.Width;
			var aHeight = nodeA.Height;
			var aChildren = nodeA.NoOfChildren;
			var forceAX = nodeA.RepulsionForceX;
			var forceAY = nodeA.RepulsionForceY;
			for (var k = 0; k < count; k++)
			{
				var nodeB = surrounding[k];
				var bX = nodeB.X;
				var bY = nodeB.Y;
				var bWidth = nodeB.Width;
				var bHeight = nodeB.Height;
				var bChildren = nodeB.NoOfChildren;
				double repulsionForceX;
				double repulsionForceY;

				// Intersection tests the overlap as rectA.intersects does, and gives the clip points when there is none.
				if (CoseGeometry.Intersection(aX, aY, aWidth, aHeight, bX, bY, bWidth, bHeight, out var clipAX, out var clipAY, out var clipBX, out var clipBY))
				{
					CoseGeometry.SeparationAmount(aX, aY, aWidth, aHeight, bX, bY, bWidth, bHeight, separationBuffer, out var overlapX, out var overlapY);
					repulsionForceX = 2 * overlapX;
					repulsionForceY = 2 * overlapY;
					var childrenConstant = aChildren * bChildren / (aChildren + bChildren);
					forceAX -= childrenConstant * repulsionForceX;
					forceAY -= childrenConstant * repulsionForceY;
					nodeB.RepulsionForceX += childrenConstant * repulsionForceX;
					nodeB.RepulsionForceY += childrenConstant * repulsionForceY;
					continue;
				}

				var distanceX = clipBX - clipAX;
				var distanceY = clipBY - clipAY;
				if (Math.Abs(distanceX) < MinRepulsionDist)
				{
					distanceX = (distanceX > 0 ? 1 : distanceX < 0 ? -1 : 0) * MinRepulsionDist;
				}

				if (Math.Abs(distanceY) < MinRepulsionDist)
				{
					distanceY = (distanceY > 0 ? 1 : distanceY < 0 ? -1 : 0) * MinRepulsionDist;
				}

				var distanceSquared = distanceX * distanceX + distanceY * distanceY;
				var distance = Math.Sqrt(distanceSquared);
				var repulsionForce = repulsionConstant * aChildren * bChildren / distanceSquared;
				repulsionForceX = repulsionForce * distanceX / distance;
				repulsionForceY = repulsionForce * distanceY / distance;
				forceAX -= repulsionForceX;
				forceAY -= repulsionForceY;
				nodeB.RepulsionForceX += repulsionForceX;
				nodeB.RepulsionForceY += repulsionForceY;
			}

			nodeA.RepulsionForceX = forceAX;
			nodeA.RepulsionForceY = forceAY;
		}
	}

	// The part of FDLayout.calculateRepulsionForceOfANode that finds the nodes of the same graph whose boxes come within
	// the repulsion range, in the cells around the node's, that have not found the node themselves.
	private void UpdateSurrounding(CoseNode nodeA, int processedMark)
	{
		var surroundingMark = ++_surroundingMark;
		var owner = nodeA.Owner;
		var centerX = nodeA.X + nodeA.Width / 2;
		var centerY = nodeA.Y + nodeA.Height / 2;
		var halfWidth = nodeA.Width / 2;
		var halfHeight = nodeA.Height / 2;
		var range = _repulsionRange;
		var surrounding = nodeA.Surrounding;
		var count = 0;
		for (var i = nodeA.StartX - 1; i < nodeA.FinishX + 2; i++)
		{
			for (var j = nodeA.StartY - 1; j < nodeA.FinishY + 2; j++)
			{
				if (i < 0 || j < 0 || i >= _gridColumns || j >= _gridRows || _cells[i * _gridRows + j] is not { } cell)
				{
					continue;
				}

				foreach (var nodeB in cell)
				{
					if (owner != nodeB.Owner || nodeA == nodeB || nodeB.ProcessedMark == processedMark || nodeB.SurroundingMark == surroundingMark)
					{
						continue;
					}

					var distanceX = Math.Abs(centerX - (nodeB.X + nodeB.Width / 2)) - (halfWidth + (nodeB.Width / 2));
					var distanceY = Math.Abs(centerY - (nodeB.Y + nodeB.Height / 2)) - (halfHeight + (nodeB.Height / 2));
					if (distanceX <= range && distanceY <= range)
					{
						nodeB.SurroundingMark = surroundingMark;
						if (count == surrounding.Length)
						{
							Array.Resize(ref surrounding, Math.Max(8, count * 2));
						}

						surrounding[count++] = nodeB;
					}
				}
			}
		}

		nodeA.Surrounding = surrounding;
		nodeA.SurroundingCount = count;
	}

	private void CalcGravitationalForces()
	{
		foreach (var node in _graphManager.AllNodesToApplyGravitation!)
		{
			var ownerGraph = node.Owner!;
			var ownerCenterX = (ownerGraph.Right + ownerGraph.Left) / 2;
			var ownerCenterY = (ownerGraph.Top + ownerGraph.Bottom) / 2;
			var distanceX = node.CenterX - ownerCenterX;
			var distanceY = node.CenterY - ownerCenterY;
			var absDistanceX = Math.Abs(distanceX) + node.Width / 2;
			var absDistanceY = Math.Abs(distanceY) + node.Height / 2;
			if (ownerGraph == _graphManager.Root)
			{
				var estimatedSize = ownerGraph.EstimatedSize * _gravityRangeFactor;
				if (absDistanceX > estimatedSize || absDistanceY > estimatedSize)
				{
					node.GravitationForceX = -_gravityConstant * distanceX;
					node.GravitationForceY = -_gravityConstant * distanceY;
				}
			}
			else
			{
				var estimatedSize = ownerGraph.EstimatedSize * _compoundGravityRangeFactor;
				if (absDistanceX > estimatedSize || absDistanceY > estimatedSize)
				{
					node.GravitationForceX = -_gravityConstant * distanceX * _compoundGravityConstant;
					node.GravitationForceY = -_gravityConstant * distanceY * _compoundGravityConstant;
				}
			}
		}
	}

	// CoSENode.move for each node.
	private void MoveNodes()
	{
		var limit = _coolingFactor * _maxNodeDisplacement;
		foreach (var node in _graphManager.AllNodes())
		{
			node.DisplacementX = _coolingFactor * (node.SpringForceX + node.RepulsionForceX + node.GravitationForceX) / node.NoOfChildren;
			node.DisplacementY = _coolingFactor * (node.SpringForceY + node.RepulsionForceY + node.GravitationForceY) / node.NoOfChildren;
			if (Math.Abs(node.DisplacementX) > limit)
			{
				node.DisplacementX = limit * CoseGeometry.Sign(node.DisplacementX);
			}

			if (Math.Abs(node.DisplacementY) > limit)
			{
				node.DisplacementY = limit * CoseGeometry.Sign(node.DisplacementY);
			}

			if (node.Child is null || node.Child.Nodes.Count == 0)
			{
				node.MoveBy(node.DisplacementX, node.DisplacementY);
			}
			else
			{
				node.PropagateDisplacementToChildren(node.DisplacementX, node.DisplacementY);
			}

			_totalDisplacement += Math.Abs(node.DisplacementX) + Math.Abs(node.DisplacementY);
			node.SpringForceX = 0;
			node.SpringForceY = 0;
			node.RepulsionForceX = 0;
			node.RepulsionForceY = 0;
			node.GravitationForceX = 0;
			node.GravitationForceY = 0;
			node.DisplacementX = 0;
			node.DisplacementY = 0;
		}
	}

	// FDLayout.updateGrid: cells of the repulsion range over the root's bounds, each node in every cell its box meets.
	private void UpdateGrid()
	{
		var root = _graphManager.Root;
		foreach (var used in _usedCells)
		{
			_cells[used]!.Clear();
		}

		_usedCells.Clear();
		_gridColumns = (int)Math.Ceiling((root.Right - root.Left) / _repulsionRange);
		_gridRows = (int)Math.Ceiling((root.Bottom - root.Top) / _repulsionRange);
		var cells = _gridColumns * _gridRows;
		if (_cells.Length < cells)
		{
			Array.Resize(ref _cells, cells);
		}

		foreach (var node in _graphManager.AllNodes())
		{
			_check.Tick();
			var startX = (int)Math.Floor((node.X - root.Left) / _repulsionRange);
			var finishX = (int)Math.Floor((node.Width + node.X - root.Left) / _repulsionRange);
			var startY = (int)Math.Floor((node.Y - root.Top) / _repulsionRange);
			var finishY = (int)Math.Floor((node.Height + node.Y - root.Top) / _repulsionRange);
			for (var i = startX; i <= finishX; i++)
			{
				for (var j = startY; j <= finishY; j++)
				{
					var index = i * _gridRows + j;
					var cell = _cells[index] ??= [];
					if (cell.Count == 0)
					{
						_usedCells.Add(index);
					}

					cell.Add(node);
				}
			}

			node.StartX = startX;
			node.FinishX = finishX;
			node.StartY = startY;
			node.FinishY = finishY;
		}
	}

	private List<CoseNode> Cell(int column, int row) => _cells[column * _gridRows + row] ?? _emptyCell;

	private readonly struct PrunedNode(CoseNode node, CoseEdge edge, CoseGraph owner)
	{
		public CoseNode Node { get; } = node;

		public CoseEdge Edge { get; } = edge;

		public CoseGraph Owner { get; } = owner;
	}
}
