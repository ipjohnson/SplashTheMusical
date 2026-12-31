using InauguralSwim;
using SplashTheMusical.Layout.Cose;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Fcose;

/// <summary>The options of fcose's run that mermaid's architecture renderer sets from its config.</summary>
internal sealed class FcoseLayoutOptions
{
	/// <summary><c>randomize</c>: start from the spectral layout and turn it towards the constraints.</summary>
	public bool Randomize { get; init; }

	/// <summary><c>nodeSeparation</c>, which only the spectral layout reads.</summary>
	public double NodeSeparation { get; init; } = 75;

	/// <summary><c>numIter</c>, the iterations of the spring embedder before it stops.</summary>
	public double NumIter { get; init; } = 2500;
}

/// <summary>
/// A relative placement constraint: <see cref="First"/> left of <see cref="Second"/> by <see cref="Gap"/> between
/// their centres when <see cref="Horizontal"/>, else above it. A NaN gap is fcose's missing gap.
/// </summary>
internal readonly struct FcoseRelativeConstraint(bool horizontal, string first, string second, double gap)
{
	public bool Horizontal { get; } = horizontal;

	public string First { get; } = first;

	public string Second { get; } = second;

	public double Gap { get; init; } = gap;
}

/// <summary>The centre of a node after <see cref="FcoseLayout.Run"/>.</summary>
internal readonly struct FcoseCenter(double x, double y)
{
	public double X { get; } = x;

	public double Y { get; } = y;
}

/// <summary>
/// The constraints mermaid's renderer gives fcose: the node ids of each vertical and horizontal alignment, and the
/// relative placements. mermaid always gives the alignment object, so fcose always handles constraints, and gives no
/// fixed node constraint, which the port leaves out.
/// </summary>
internal sealed class FcoseConstraints
{
	public IReadOnlyList<IReadOnlyList<string>> Vertical { get; init; } = [];

	public IReadOnlyList<IReadOnlyList<string>> Horizontal { get; init; } = [];

	public IReadOnlyList<FcoseRelativeConstraint> Relative { get; init; } = [];
}

/// <summary>
/// One run of cytoscape-fcose 2.2.0's layout with cose-base 2.2.0's <c>CoSELayout</c> and <c>ConstraintHandler</c>
/// and layout-base 2.0.1's <c>FDLayout</c>, with the options mermaid's architecture renderer gives: quality
/// <c>proof</c>, no tiling or packing, and the alignment and relative placement constraints. It starts from the nodes'
/// positions, or from <see cref="FcoseSpectral"/> when <see cref="FcoseLayoutOptions.Randomize"/> is on, enforces the
/// constraints, runs the incremental spring embedder with the constraints held at each move, and moves the result so
/// that the box of its nodes is centred on the centre the caller gives, which fcose takes from cytoscape's bounding
/// box of the elements before the run. The arithmetic keeps the JavaScript's order.
/// </summary>
internal sealed partial class FcoseLayout
{
	private const int ConvergenceCheckPeriod = 100;
	private const int GridCalculationCheckPeriod = 10;
	private const double CoolingFactorIncremental = 0.3;
	private const double CoolingAdaptationFactor = 0.33;
	private const double AdaptationLowerNodeLimit = 1000;
	private const double AdaptationUpperNodeLimit = 5000;
	private const double MaxNodeDisplacementIncremental = 100.0;
	private const double FinalTemperature = 0.04;
	private const double SimpleNodeSize = 40;
	private const double NestingFactor = 0.1;
	private const double GravityConstant = 0.25;
	private const double CompoundGravityConstant = 1.0;
	private const double GravityRangeFactor = 3.8;
	private const double CompoundGravityRangeFactor = 1.5;
	private const double DefaultEdgeLengthWithoutEdges = 50;

	private readonly FcoseGraph _graph;
	private readonly FcoseLayoutOptions _options;
	private readonly Func<double> _random;
	private readonly LayoutCheck _check;
	private readonly CoseGraphManager _graphManager = new();
	private readonly CoseNode[] _nodes;
	private readonly double[] _clip = new double[4];

	// FDLayoutConstants.DEFAULT_EDGE_LENGTH and what fcose computes from it.
	private double _defaultEdgeLength;
	private double _minRepulsionDist;

	private double _idealEdgeLength;
	private double _coolingFactor = CoolingFactorIncremental;
	private double _initialCoolingFactor = CoolingFactorIncremental;
	private double _totalDisplacement;
	private double _oldTotalDisplacement;
	private double _maxIterations;
	private int _totalIterations;
	private double _maxNodeDisplacement;
	private double _totalDisplacementThreshold;
	private double _repulsionRange;
	private int _coolingCycle;
	private double _maxCoolingCycle;

	// The FR grid, by column and row, and each node's first and last cells, NaN until a cell holds it. A node that
	// covers more than WideNodeCells cells is kept in _wideNodes instead of in its cells, because a layout that drifts
	// apart grows its groups to millions of cells.
	private const double WideNodeCells = 64;
	private readonly Dictionary<(double, double), List<CoseNode>> _cells = [];
	private readonly Stack<List<CoseNode>> _spareCells = new();
	private readonly List<CoseNode> _wideNodes = [];
	private double _gridColumns;
	private double _gridRows;
	private readonly double[] _startX;
	private readonly double[] _finishX;
	private readonly double[] _startY;
	private readonly double[] _finishY;

	// Whether the last grid update put the node in a cell, its index in getAllNodes, and the index of the last node of
	// its graph there.
	private readonly bool[] _inGrid;
	private readonly int[] _order;
	private readonly int[] _lastSibling;
	private readonly HashSet<CoseNode> _seen = [];
	private Candidate[] _candidates = new Candidate[16];

	private FcoseLayout(FcoseGraph graph, FcoseLayoutOptions options, Func<double> random, LayoutCheck check)
	{
		_graph = graph;
		_options = options;
		_random = random;
		_check = check;
		_maxIterations = options.NumIter;
		_nodes = new CoseNode[graph.Count];
		_startX = new double[graph.Count];
		_finishX = new double[graph.Count];
		_startY = new double[graph.Count];
		_finishY = new double[graph.Count];
		_inGrid = new bool[graph.Count];
		_order = new int[graph.Count];
		_lastSibling = new int[graph.Count];
		Array.Fill(_startX, double.NaN);
		Array.Fill(_finishX, double.NaN);
		Array.Fill(_startY, double.NaN);
		Array.Fill(_finishY, double.NaN);
	}

	/// <summary>
	/// mermaid's <c>idealEdgeLength</c> and <c>edgeElasticity</c> of an edge whose ends have the given parents: the
	/// config's within a group, and half an icon with almost no pull across a group's border.
	/// </summary>
	public static (double IdealLength, double Elasticity) MermaidEdge(string? sourceParent, string? targetParent, double iconSize, double idealEdgeLengthMultiplier, double edgeElasticity) =>
		string.Equals(sourceParent, targetParent, StringComparison.Ordinal)
			? (idealEdgeLengthMultiplier * iconSize, edgeElasticity)
			: (0.5 * iconSize, 1e-3);

	/// <summary>
	/// Lays out <paramref name="graph"/> and returns the centre of each node's box, by the graph's node order. A
	/// compound node's entry is the box cose gives it, which cytoscape replaces with the box of its children.
	/// </summary>
	/// <param name="random"><c>Math.random</c>, which the relative placements shuffle with and the spectral layout samples with.</param>
	/// <param name="centerX">The x of the centre of cytoscape's bounding box of the elements before the run.</param>
	/// <param name="centerY">The y of that centre.</param>
	/// <param name="check">Stops the layout part way, or <c>null</c> for no check.</param>
	/// <exception cref="ArgumentException">A constraint names an id that is not a node without children.</exception>
	/// <exception cref="FcoseException">fcose's JavaScript throws, such as V8's <c>Invalid array length</c> when contradicting relative placements leave a position infinite.</exception>
	public static FcoseCenter[] Run(
		FcoseGraph graph,
		FcoseConstraints constraints,
		FcoseLayoutOptions options,
		Func<double> random,
		double centerX,
		double centerY,
		LayoutCheck? check = null)
	{
		ArgumentNullException.ThrowIfNull(graph);
		ArgumentNullException.ThrowIfNull(constraints);
		ArgumentNullException.ThrowIfNull(options);
		ArgumentNullException.ThrowIfNull(random);
		CheckIds(graph, constraints);
		if (graph.Count == 0)
		{
			return [];
		}

		check ??= LayoutCheck.None;
		var spectral = options.Randomize ? FcoseSpectral.Run(graph, FcoseSpectralOptions.Mermaid(options.NodeSeparation), random, check) : null;
		var layout = new FcoseLayout(graph, options, random, check);
		layout.AddNodes(spectral);
		layout.AddEdges();
		layout.RunLayout(constraints);
		layout.Relocate(centerX, centerY);
		var centers = new FcoseCenter[graph.Count];
		for (var i = 0; i < graph.Count; i++)
		{
			centers[i] = new FcoseCenter(layout._nodes[i].CenterX, layout._nodes[i].CenterY);
		}

		return centers;
	}

	private static void CheckIds(FcoseGraph graph, FcoseConstraints constraints)
	{
		void Leaf(string id)
		{
			if (!graph.IndexOf.TryGetValue(id, out var index) || graph.IsParent(index))
			{
				throw new ArgumentException($"The constraint names {id}, which is not a node without children.", nameof(constraints));
			}
		}

		foreach (var ids in constraints.Vertical)
		{
			foreach (var id in ids)
			{
				Leaf(id);
			}
		}

		foreach (var ids in constraints.Horizontal)
		{
			foreach (var id in ids)
			{
				Leaf(id);
			}
		}

		foreach (var relative in constraints.Relative)
		{
			Leaf(relative.First);
			Leaf(relative.Second);
		}
	}

	// cose.js's processChildrenList: each top-most node, then each compound node's children in a graph of their own.
	private void AddNodes(FcoseSpectralResult? spectral)
	{
		Dictionary<string, int>? spectralIndex = null;
		if (spectral is not null)
		{
			spectralIndex = new Dictionary<string, int>(StringComparer.Ordinal);
			for (var i = 0; i < spectral.Ids.Count; i++)
			{
				spectralIndex[spectral.Ids[i]] = i;
			}
		}

		var roots = new List<int>();
		for (var i = 0; i < _graph.Count; i++)
		{
			if (_graph.Parents[i] < 0)
			{
				roots.Add(i);
			}
		}

		AddChildren(_graphManager.Root, roots, spectral, spectralIndex);
	}

	private void AddChildren(CoseGraph parent, IEnumerable<int> children, FcoseSpectralResult? spectral, Dictionary<string, int>? spectralIndex)
	{
		foreach (var index in children)
		{
			var input = _graph.Nodes[index];
			var width = input.OuterWidth;
			var height = input.Height;
			double x;
			double y;
			if (spectral is not null && !_graph.IsParent(index))
			{
				var at = spectralIndex![input.Id];
				x = spectral.X[at] - width / 2;
				y = spectral.Y[at] - height / 2;
			}
			else
			{
				// A compound node's box is replaced by its estimated size and then by its children's box before cose
				// reads it, so its start does not matter.
				x = input.X - width / 2;
				y = input.Y - height / 2;
			}

			var node = new CoseNode(index)
			{
				X = double.IsNaN(x) ? 0 : x,
				Y = double.IsNaN(y) ? 0 : y,
				Width = width,
				Height = height,
				PaddingLeft = input.Padding,
			};
			_nodes[index] = parent.Add(node);
			if (_graph.IsParent(index))
			{
				var child = new CoseGraph(_graphManager, node);
				_graphManager.Graphs.Add(child);
				node.Child = child;
				AddChildren(child, _graph.Children(index), spectral, spectralIndex);
			}
		}
	}

	// cose.js's processEdges: one edge per pair of distinct nodes, and DEFAULT_EDGE_LENGTH the mean of their ideal lengths.
	private void AddEdges()
	{
		double idealLengthTotal = 0;
		var edgeCount = 0;
		for (var e = 0; e < _graph.Edges.Count; e++)
		{
			var source = _nodes[_graph.Sources[e]];
			var target = _nodes[_graph.Targets[e]];
			if (source == target || source.EdgesBetween(target).Count != 0)
			{
				continue;
			}

			var input = _graph.Edges[e];
			var edge = _graphManager.Add(new CoseEdge(source, target), source, target);
			edge.IdealLength = input.IdealLength;
			edge.EdgeElasticity = input.Elasticity;
			idealLengthTotal += edge.IdealLength;
			edgeCount++;
		}

		_defaultEdgeLength = edgeCount > 0 ? idealLengthTotal / edgeCount : DefaultEdgeLengthWithoutEdges;
		_minRepulsionDist = _defaultEdgeLength / 10.0;
	}

	// Layout.runLayout and CoSELayout.classicLayout in incremental mode without tree reduction.
	private void RunLayout(FcoseConstraints constraints)
	{
		_idealEdgeLength = _defaultEdgeLength < 10 ? 10 : _defaultEdgeLength;
		_totalIterations = 0;
		_graphManager.RemoveInvalidEdges();

		var nodesWithGravity = new List<CoseNode>();
		foreach (var graph in _graphManager.Graphs)
		{
			graph.UpdateConnected();
			if (!graph.IsConnected)
			{
				nodesWithGravity.AddRange(graph.Nodes);
			}
		}

		_graphManager.SetAllNodesToApplyGravitation(nodesWithGravity);
		foreach (var node in _graphManager.AllNodes())
		{
			node.NoOfChildren = node.CountChildren();
		}

		_graphManager.CalcLowestCommonAncestors();
		_graphManager.CalcInclusionTreeDepths(_graphManager.Root, 1);
		_graphManager.Root.CalcEstimatedSize();
		CalcIdealEdgeLengths();

		var handled = new HandledConstraints(constraints, this);
		HandleConstraints(handled);
		InitConstraintVariables(handled);

		InitSpringEmbedder();
		while (!Tick(handled))
		{
		}

		_graphManager.UpdateBounds();
	}

	// FDLayout.calcIdealEdgeLengths of layout-base 2.0.1.
	private void CalcIdealEdgeLengths()
	{
		foreach (var edge in _graphManager.AllEdges())
		{
			var originalIdealLength = edge.IdealLength;
			if (!edge.IsInterGraph)
			{
				continue;
			}

			var sizeOfSourceInLca = edge.SourceInLca!.EstimatedSize;
			var sizeOfTargetInLca = edge.TargetInLca!.EstimatedSize;
			edge.IdealLength += sizeOfSourceInLca + sizeOfTargetInLca - 2 * SimpleNodeSize;
			var lcaDepth = edge.Lca!.InclusionTreeDepth();
			edge.IdealLength += originalIdealLength * NestingFactor
				* (edge.Source.InclusionTreeDepth + edge.Target.InclusionTreeDepth - 2 * lcaDepth);
		}
	}

	// FDLayout.initSpringEmbedder in incremental mode, with CoSELayout's cooling.
	private void InitSpringEmbedder()
	{
		double s = _graphManager.AllNodes().Count;
		if (s > AdaptationLowerNodeLimit)
		{
			_coolingFactor = Math.Max(
				_coolingFactor * CoolingAdaptationFactor,
				_coolingFactor - (s - AdaptationLowerNodeLimit) / (AdaptationUpperNodeLimit - AdaptationLowerNodeLimit) * _coolingFactor * (1 - CoolingAdaptationFactor));
		}

		_maxNodeDisplacement = MaxNodeDisplacementIncremental;
		_maxIterations = Math.Max(s * 5, _maxIterations);
		var displacementThresholdPerNode = (3.0 * _defaultEdgeLength) / 100;
		_totalDisplacementThreshold = displacementThresholdPerNode * s;
		_repulsionRange = 2 * (0 + 1) * _idealEdgeLength;
		_coolingCycle = 0;
		_maxCoolingCycle = _maxIterations / ConvergenceCheckPeriod;
	}

	// CoSELayout.tick without the tree growth, which needs tree reduction.
	private bool Tick(HandledConstraints constraints)
	{
		_check.Tick();
		_totalIterations++;
		if (_totalIterations == _maxIterations)
		{
			return true;
		}

		if (_totalIterations % ConvergenceCheckPeriod == 0)
		{
			if (IsConverged())
			{
				return true;
			}

			_coolingCycle++;
			_coolingFactor = Math.Max(
				_initialCoolingFactor - JsMath.Pow(_coolingCycle, JsMath.Log(100 * (_initialCoolingFactor - FinalTemperature)) / JsMath.Log(_maxCoolingCycle)) / 100 * 1,
				FinalTemperature);
		}

		_totalDisplacement = 0;
		_graphManager.UpdateBounds();
		CalcSpringForces();
		CalcRepulsionForces();
		CalcGravitationalForces();
		MoveNodes(constraints);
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

			var springForce = edge.EdgeElasticity * (length - edge.IdealLength);
			var springForceX = springForce * (edge.LengthX / length);
			var springForceY = springForce * (edge.LengthY / length);
			source.SpringForceX += springForceX;
			source.SpringForceY += springForceY;
			target.SpringForceX -= springForceX;
			target.SpringForceY -= springForceY;
		}
	}

	// FDLayout.calcRepulsionForces with the FR grid.
	private void CalcRepulsionForces()
	{
		var update = _totalIterations % GridCalculationCheckPeriod == 1;
		if (update)
		{
			UpdateGrid();
		}

		var nodes = _graphManager.AllNodes();
		foreach (var nodeA in nodes)
		{
			_check.Tick();
			if (update)
			{
				UpdateSurrounding(nodeA, nodes);
			}

			for (var k = 0; k < nodeA.SurroundingCount; k++)
			{
				CalcRepulsionForce(nodeA, nodeA.Surrounding[k]);
			}
		}
	}

	// The part of FDLayout.calculateRepulsionForceOfANode that finds the nodes of the same graph in the cells around
	// the node's whose boxes come within the repulsion range and that come after it in getAllNodes. layout-base walks
	// the cells by column, then row, and each cell's nodes in getAllNodes order, so the surrounding is in the order of
	// the first cell of the walk that holds each node, then of getAllNodes. Where the node's cells outnumber its later
	// siblings, the port reads that order from the siblings' cells instead of walking the grid.
	private void UpdateSurrounding(CoseNode nodeA, List<CoseNode> nodes)
	{
		nodeA.SurroundingCount = 0;
		var a = nodeA.Index;
		var left = _startX[a] - 1;
		var right = _finishX[a] + 1;
		var top = _startY[a] - 1;
		var bottom = _finishY[a] + 1;
		if (!(left <= right && top <= bottom))
		{
			return;
		}

		var count = 0;
		var sorted = true;
		var order = _order[a];
		var lastSibling = _lastSibling[a];
		if ((right - left + 1) * (bottom - top + 1) > lastSibling - order)
		{
			for (var k = order + 1; k <= lastSibling; k++)
			{
				var nodeB = nodes[k];
				if (_inGrid[nodeB.Index] && FirstCell(nodeB, left, right, top, bottom) is var (column, row) && WithinRange(nodeA, nodeB))
				{
					count = Add(count, new Candidate(column, row, k, nodeB));
				}
			}

			sorted = false;
		}
		else
		{
			_seen.Clear();
			for (var i = left; i <= right; i++)
			{
				for (var j = top; j <= bottom; j++)
				{
					if (i < 0 || j < 0 || i >= _gridColumns || j >= _gridRows || !_cells.TryGetValue((i, j), out var cell))
					{
						continue;
					}

					foreach (var nodeB in cell)
					{
						if (nodeA.Owner == nodeB.Owner && _order[nodeB.Index] > order && !_seen.Contains(nodeB) && WithinRange(nodeA, nodeB))
						{
							_seen.Add(nodeB);
							count = Add(count, new Candidate(i, j, _order[nodeB.Index], nodeB));
						}
					}
				}
			}

			foreach (var nodeB in _wideNodes)
			{
				if (nodeA.Owner == nodeB.Owner && _order[nodeB.Index] > order && FirstCell(nodeB, left, right, top, bottom) is var (column, row) && WithinRange(nodeA, nodeB))
				{
					count = Add(count, new Candidate(column, row, _order[nodeB.Index], nodeB));
					sorted = false;
				}
			}
		}

		if (!sorted)
		{
			Array.Sort(_candidates, 0, count, CandidateOrder.Instance);
		}

		for (var k = 0; k < count; k++)
		{
			nodeA.AddSurrounding(_candidates[k].Node);
		}
	}

	// Adds the candidate after the first count, and gives the new count.
	private int Add(int count, Candidate candidate)
	{
		if (count == _candidates.Length)
		{
			Array.Resize(ref _candidates, count * 2);
		}

		_candidates[count] = candidate;
		return count + 1;
	}

	// The first cell of the window from left to right and top to bottom, by column, then row, that holds the node, or
	// null when none does.
	private (double Column, double Row)? FirstCell(CoseNode node, double left, double right, double top, double bottom)
	{
		var b = node.Index;
		var column = Math.Max(left, _startX[b]);
		var row = Math.Max(top, _startY[b]);
		return column <= Math.Min(right, _finishX[b]) && row <= Math.Min(bottom, _finishY[b]) ? (column, row) : null;
	}

	private bool WithinRange(CoseNode nodeA, CoseNode nodeB)
	{
		var distanceX = Math.Abs(nodeA.CenterX - nodeB.CenterX) - ((nodeA.Width / 2) + (nodeB.Width / 2));
		var distanceY = Math.Abs(nodeA.CenterY - nodeB.CenterY) - ((nodeA.Height / 2) + (nodeB.Height / 2));
		return distanceX <= _repulsionRange && distanceY <= _repulsionRange;
	}

	private readonly struct Candidate(double column, double row, int order, CoseNode node)
	{
		public double Column { get; } = column;

		public double Row { get; } = row;

		public int Order { get; } = order;

		public CoseNode Node { get; } = node;
	}

	private sealed class CandidateOrder : IComparer<Candidate>
	{
		public static readonly CandidateOrder Instance = new();

		public int Compare(Candidate x, Candidate y)
		{
			var byColumn = x.Column.CompareTo(y.Column);
			if (byColumn != 0)
			{
				return byColumn;
			}

			var byRow = x.Row.CompareTo(y.Row);
			return byRow != 0 ? byRow : x.Order.CompareTo(y.Order);
		}
	}

	private void CalcRepulsionForce(CoseNode nodeA, CoseNode nodeB)
	{
		double repulsionForceX;
		double repulsionForceY;
		if (CoseGeometry.Intersects(nodeA, nodeB))
		{
			var (overlapX, overlapY) = CoseGeometry.SeparationAmount(nodeA, nodeB, _defaultEdgeLength / 2.0);
			repulsionForceX = 2 * overlapX;
			repulsionForceY = 2 * overlapY;
			var childrenConstant = nodeA.NoOfChildren * nodeB.NoOfChildren / (nodeA.NoOfChildren + nodeB.NoOfChildren);
			nodeA.RepulsionForceX -= childrenConstant * repulsionForceX;
			nodeA.RepulsionForceY -= childrenConstant * repulsionForceY;
			nodeB.RepulsionForceX += childrenConstant * repulsionForceX;
			nodeB.RepulsionForceY += childrenConstant * repulsionForceY;
			return;
		}

		var clip = _clip.AsSpan();
		CoseGeometry.Intersection(nodeA, nodeB, clip);
		var distanceX = clip[2] - clip[0];
		var distanceY = clip[3] - clip[1];
		if (Math.Abs(distanceX) < _minRepulsionDist)
		{
			distanceX = CoseGeometry.Sign(distanceX) * _minRepulsionDist;
		}

		if (Math.Abs(distanceY) < _minRepulsionDist)
		{
			distanceY = CoseGeometry.Sign(distanceY) * _minRepulsionDist;
		}

		var distanceSquared = distanceX * distanceX + distanceY * distanceY;
		var distance = Math.Sqrt(distanceSquared);
		var repulsionForce = (nodeA.NodeRepulsion / 2 + nodeB.NodeRepulsion / 2) * nodeA.NoOfChildren * nodeB.NoOfChildren / distanceSquared;
		repulsionForceX = repulsionForce * distanceX / distance;
		repulsionForceY = repulsionForce * distanceY / distance;
		nodeA.RepulsionForceX -= repulsionForceX;
		nodeA.RepulsionForceY -= repulsionForceY;
		nodeB.RepulsionForceX += repulsionForceX;
		nodeB.RepulsionForceY += repulsionForceY;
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
				var estimatedSize = ownerGraph.EstimatedSize * GravityRangeFactor;
				if (absDistanceX > estimatedSize || absDistanceY > estimatedSize)
				{
					node.GravitationForceX = -GravityConstant * distanceX;
					node.GravitationForceY = -GravityConstant * distanceY;
				}
			}
			else
			{
				var estimatedSize = ownerGraph.EstimatedSize * CompoundGravityRangeFactor;
				if (absDistanceX > estimatedSize || absDistanceY > estimatedSize)
				{
					node.GravitationForceX = -GravityConstant * distanceX * CompoundGravityConstant;
					node.GravitationForceY = -GravityConstant * distanceY * CompoundGravityConstant;
				}
			}
		}
	}

	// CoSELayout.moveNodes: CoSENode.calculateDisplacement of each node, the constraints' changes, then CoSENode.move.
	private void MoveNodes(HandledConstraints constraints)
	{
		var nodes = _graphManager.AllNodes();
		var limit = _coolingFactor * _maxNodeDisplacement;
		foreach (var node in nodes)
		{
			node.DisplacementX += _coolingFactor * (node.SpringForceX + node.RepulsionForceX + node.GravitationForceX) / node.NoOfChildren;
			node.DisplacementY += _coolingFactor * (node.SpringForceY + node.RepulsionForceY + node.GravitationForceY) / node.NoOfChildren;
			if (Math.Abs(node.DisplacementX) > limit)
			{
				node.DisplacementX = limit * CoseGeometry.Sign(node.DisplacementX);
			}

			if (Math.Abs(node.DisplacementY) > limit)
			{
				node.DisplacementY = limit * CoseGeometry.Sign(node.DisplacementY);
			}

			if (node.Child is { } child && child.Nodes.Count > 0)
			{
				PropagateDisplacementToChildren(node, node.DisplacementX, node.DisplacementY);
			}
		}

		UpdateDisplacements(constraints);

		foreach (var node in nodes)
		{
			if (node.Child is null || node.Child.Nodes.Count == 0)
			{
				node.MoveBy(node.DisplacementX, node.DisplacementY);
				_totalDisplacement += Math.Abs(node.DisplacementX) + Math.Abs(node.DisplacementY);
			}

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

	// cose-base 2.2.0's propogateDisplacementToChildren: adds the move to the leaves below the node.
	private static void PropagateDisplacementToChildren(CoseNode node, double dx, double dy)
	{
		foreach (var child in node.Child!.Nodes)
		{
			if (child.Child is null)
			{
				child.DisplacementX += dx;
				child.DisplacementY += dy;
			}
			else
			{
				PropagateDisplacementToChildren(child, dx, dy);
			}
		}
	}

	// FDLayout.calcGrid and addNodeToGrid: cells of the repulsion range over the root's bounds, each node in every
	// cell its box meets, with V8's errors where an extent is not a valid array length or a cell is out of the grid.
	private void UpdateGrid()
	{
		var root = _graphManager.Root;
		var columns = ParseInt(Math.Ceiling((root.Right - root.Left) / _repulsionRange));
		var rows = ParseInt(Math.Ceiling((root.Bottom - root.Top) / _repulsionRange));
		ArrayLength(columns);
		if (columns > 0)
		{
			ArrayLength(rows);
		}

		_gridColumns = columns;
		_gridRows = rows;
		foreach (var cell in _cells.Values)
		{
			cell.Clear();
			_spareCells.Push(cell);
		}

		_cells.Clear();
		_wideNodes.Clear();
		var nodes = _graphManager.AllNodes();
		for (var k = 0; k < nodes.Count; k++)
		{
			_check.Tick();
			var node = nodes[k];
			_order[node.Index] = k;
			_inGrid[node.Index] = false;
			var startX = ParseInt(Math.Floor((node.X - root.Left) / _repulsionRange));
			var finishX = ParseInt(Math.Floor((node.Width + node.X - root.Left) / _repulsionRange));
			var startY = ParseInt(Math.Floor((node.Y - root.Top) / _repulsionRange));
			var finishY = ParseInt(Math.Floor((node.Height + node.Y - root.Top) / _repulsionRange));
			if (!(startX <= finishX && startY <= finishY))
			{
				continue;
			}

			// The walk by column, then row, meets a bad first column, then a bad row of the first column, then a bad
			// later column.
			if (startX < 0 || startX >= columns || startX != Math.Floor(startX))
			{
				throw new FcoseException($"Cannot read properties of undefined (reading '{JsString(startY)}')");
			}

			if (startY < 0 || startY >= rows || startY != Math.Floor(startY) || finishY >= rows)
			{
				throw new FcoseException("Cannot read properties of undefined (reading 'push')");
			}

			if (finishX >= columns)
			{
				throw new FcoseException($"Cannot read properties of undefined (reading '{JsString(startY)}')");
			}

			_inGrid[node.Index] = true;
			_startX[node.Index] = startX;
			_finishX[node.Index] = finishX;
			_startY[node.Index] = startY;
			_finishY[node.Index] = finishY;
			if ((finishX - startX + 1) * (finishY - startY + 1) > WideNodeCells)
			{
				_wideNodes.Add(node);
				continue;
			}

			for (var i = startX; i <= finishX; i++)
			{
				for (var j = startY; j <= finishY; j++)
				{
					if (!_cells.TryGetValue((i, j), out var cell))
					{
						cell = _spareCells.Count > 0 ? _spareCells.Pop() : [];
						_cells[(i, j)] = cell;
					}

					cell.Add(node);
				}
			}
		}

		for (var k = nodes.Count - 1; k >= 0; k--)
		{
			_lastSibling[nodes[k].Index] = k + 1 < nodes.Count && nodes[k + 1].Owner == nodes[k].Owner ? _lastSibling[nodes[k + 1].Index] : k;
		}
	}

	// parseInt of an integral number: NaN for NaN and the infinities, the leading digit of a number JavaScript prints
	// in exponent form, and the number itself otherwise.
	private static double ParseInt(double value)
	{
		if (!double.IsFinite(value))
		{
			return double.NaN;
		}

		if (Math.Abs(value) >= 1e21)
		{
			Span<char> digits = stackalloc char[JsNumber.MaxLength];
			JsNumber.Format(Math.Abs(value), digits);
			return Math.Sign(value) * (digits[0] - '0');
		}

		return value == 0 ? 0 : value;
	}

	private static void ArrayLength(double length)
	{
		if (!(length >= 0 && length <= uint.MaxValue))
		{
			throw new FcoseException("Invalid array length");
		}
	}

	private static string JsString(double value) => JsNumber.ToString(value);

	// aux.relocateComponent: moves every node so that the box of their boxes is centred on the given centre. It walks
	// the keys of cose.js's idToLNode, a plain object, where the id __proto__ sets the prototype and is no key.
	private void Relocate(double centerX, double centerY)
	{
		var minX = double.PositiveInfinity;
		var maxX = double.NegativeInfinity;
		var minY = double.PositiveInfinity;
		var maxY = double.NegativeInfinity;
		foreach (var node in _nodes)
		{
			if (_graph.Nodes[node.Index].Id == "__proto__")
			{
				continue;
			}

			var leftX = node.X;
			var rightX = node.X + node.Width;
			var topY = node.Y;
			var bottomY = node.Y + node.Height;
			if (leftX < minX)
			{
				minX = leftX;
			}

			if (rightX > maxX)
			{
				maxX = rightX;
			}

			if (topY < minY)
			{
				minY = topY;
			}

			if (bottomY > maxY)
			{
				maxY = bottomY;
			}
		}

		var diffX = centerX - (maxX + minX) / 2;
		var diffY = centerY - (maxY + minY) / 2;
		foreach (var node in _nodes)
		{
			if (_graph.Nodes[node.Index].Id == "__proto__")
			{
				continue;
			}

			node.SetCenter(node.CenterX + diffX, node.CenterY + diffY);
		}
	}
}
