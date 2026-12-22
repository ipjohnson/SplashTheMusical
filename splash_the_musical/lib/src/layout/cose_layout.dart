// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseLayout {
	static const double WorldBoundary = 1000000.0;
	static const double EmptyCompoundNodeSize = 40.0;
	static const double InitialWorldBoundary = 1000.0;
	static const double WorldCenterX = 1200.0;
	static const double WorldCenterY = 900.0;
	static const double SimpleNodeSize = 40.0;
	static const int ConvergenceCheckPeriod = 100;
	static const int GridCalculationCheckPeriod = 10;
	static const double CoolingAdaptationFactor = 0.33;
	static const double AdaptationLowerNodeLimit = 1000.0;
	static const double AdaptationUpperNodeLimit = 5000.0;
	static const double MaxNodeDisplacementIncremental = 100.0;
	static const double MaxNodeDisplacement = 300.0;
	static const double MinRepulsionDist = 5.0;
	static const double DefaultRadialSeparation = 50.0;
	static const double DefaultComponentSeparation = 60.0;
	late final CoseOptions _options;
	late final CoseRandom _random;
	late final LayoutCheck _check;
	final CoseGraphManager _graphManager = CoseGraphManager();
	final Float64List _clip = Float64List(4);
	CoseTiling? _tiling = null;
	int _processedMark = 0;
	int _surroundingMark = 0;
	List<CoseNode?> _nodeArray = <CoseNode?>[];
	List<CoseNode>? _nodeArraySource = null;
	double _defaultEdgeLength = 0.0;
	int _layoutQuality = 0;
	bool _incremental = false;
	double _idealEdgeLength = 0.0;
	double _springConstant = 0.0;
	double _repulsionConstant = 0.0;
	double _gravityConstant = 0.0;
	double _compoundGravityConstant = 0.0;
	double _gravityRangeFactor = 0.0;
	double _compoundGravityRangeFactor = 0.0;
	double _displacementThresholdPerNode = 0.0;
	double _coolingFactor = 0.0;
	double _initialCoolingFactor = 0.0;
	double _totalDisplacement = 0.0;
	double _oldTotalDisplacement = 0.0;
	double _maxIterations = 0.0;
	int _totalIterations = 0;
	double _maxNodeDisplacement = 0.0;
	double _totalDisplacementThreshold = 0.0;
	double _repulsionRange = 0.0;
	final List<CoseNode> _emptyCell = <CoseNode>[];
	List<List<CoseNode>?> _cells = <List<CoseNode>?>[];
	final List<int> _usedCells = <int>[];
	int _gridColumns = 0;
	int _gridRows = 0;
	List<CoseNode> _nodesWithGravity = <CoseNode>[];
	List<List<CoseLayoutPrunedNode>> _prunedNodesAll = <List<CoseLayoutPrunedNode>>[];
	int _growTreeIterations = 0;
	int _afterGrowthIterations = 0;
	bool _isTreeGrowing = false;
	bool _isGrowthFinished = false;
	int _coolingCycle = 0;
	double _maxCoolingCycle = 0.0;
	double _finalTemperature = 0.0;
	double _coolingAdjuster = 0.0;

	CoseLayout(CoseOptions options, CoseRandom random, LayoutCheck check) {
		this._options = options;
		this._random = random;
		this._check = check;
		this._defaultEdgeLength = options.idealEdgeLength;
		this._layoutQuality = options.quality;
		this._incremental = !options.randomize;
		this._idealEdgeLength = (this._defaultEdgeLength < 10.0) ? 10.0 : this._defaultEdgeLength;
		this._springConstant = options.edgeElasticity;
		this._repulsionConstant = options.nodeRepulsion;
		this._gravityConstant = options.gravity;
		this._compoundGravityConstant = options.gravityCompound;
		this._gravityRangeFactor = options.gravityRange;
		this._compoundGravityRangeFactor = options.gravityRangeCompound;
		this._displacementThresholdPerNode = (3.0 * this._defaultEdgeLength) / 100.0;
		this._coolingFactor = options.initialEnergyOnIncremental;
		this._initialCoolingFactor = options.initialEnergyOnIncremental;
		this._maxIterations = options.numIter;
	}

	static List<(double, double)?> run(List<CoseInputNode> nodes, List<(int, int)> edges, CoseOptions options, CoseRandom random, LayoutCheck? check) {
		if (nodes == null) {
			throw ArgumentError("ArgumentNullException: nodes");
		}
		if (edges == null) {
			throw ArgumentError("ArgumentNullException: edges");
		}
		if (options == null) {
			throw ArgumentError("ArgumentNullException: options");
		}
		if (random == null) {
			throw ArgumentError("ArgumentNullException: random");
		}
		CoseLayout layout = CoseLayout(options, random, check ?? LayoutCheck.none);
		List<CoseNode?> lNodes = layout.addNodes(nodes);
		layout.addEdges(lNodes, edges);
		layout.runLayout();
		List<(double, double)?> centers = List<(double, double)?>.filled(lNodes.length, null);
		for (int i = 0; i < lNodes.length; i++) {
			centers[i] = (lNodes[i]!.centerX, lNodes[i]!.centerY);
		}
		return centers;
	}

	static double inverseTransform(double value, double worldOrg, double deviceOrg) {
		return worldOrg + (((value - deviceOrg) * 1.0) / 1.0);
	}

	List<CoseNode?> addNodes(List<CoseInputNode> nodes) {
		List<List<int>?> children = List<List<int>?>.filled(nodes.length, null);
		List<int> topMost = <int>[];
		for (int i = 0; i < nodes.length; i++) {
			int parent = nodes[i].parent;
			if (parent == (-1)) {
				topMost.add(i);
				continue;
			}
			if ((parent < 0) || (parent >= nodes.length)) {
				throw ArgumentError("ArgumentException");
			}
			(children[parent] = children[parent] ?? (<int>[])).add(i);
		}
		List<CoseNode?> lNodes = List<CoseNode?>.filled(nodes.length, null);
		this.addChildren(this._graphManager.root, topMost, nodes, children, lNodes);
		int missing = ArrayIndexOf.findIndexTArrayPredicate<CoseNode>(lNodes, (CoseNode? t66_e) => identical(t66_e, null));
		if (missing >= 0) {
			throw ArgumentError("ArgumentException");
		}
		return lNodes;
	}

	void addChildren(CoseGraph graph, List<int> members, List<CoseInputNode> nodes, List<List<int>?> children, List<CoseNode?> lNodes) {
		List<int> t67_l = members;
		int t68_n = t67_l.length;
		for (int t69_i = 0; t69_i < t68_n; t69_i++) {
			int i = t67_l[t69_i];
			{
				CoseInputNode input = nodes[i];
				CoseNode node = CoseNode(i, input.id ?? JsNumber.toString_(i.toDouble()));
				node.X = input.x - (input.width / 2.0);
				node.Y = input.y - (input.height / 2.0);
				node.Width = input.width;
				node.Height = input.height;
				node.paddingLeft = input.padding;
				if (node.X.isNaN) {
					node.X = 0.0;
				}
				if (node.Y.isNaN) {
					node.Y = 0.0;
				}
				lNodes[i] = graph.addCoseNode(node);
				List<int>? own = null;
				if ((own = children[i]) != null) {
					this.addChildren(this._graphManager.addGraph(node), own!, nodes, children, lNodes);
				}
			}
		}
	}

	void addEdges(List<CoseNode?> lNodes, List<(int, int)> edges) {
		List<(int, int)> t71_l = edges;
		int t72_n = t71_l.length;
		for (int t73_i = 0; t73_i < t72_n; t73_i++) {
			(int, int) t74_e = t71_l[t73_i];
			int s = t74_e.$1;
			int t = t74_e.$2;
			{
				CoseNode? source = lNodes[s];
				CoseNode? target = lNodes[t];
				if ((source! != target!) && (source!.edgesBetween(target!).length == 0)) {
					this._graphManager.add(CoseEdge(source!, target!), source!, target!);
				}
			}
		}
	}

	void runLayout() {
		if (this._options.tile) {
			this._tiling = CoseTiling(this._graphManager, this._options);
			this._tiling!.preLayout();
		}
		this.initParameters();
		if ((this._graphManager.root.nodes.length > 0) && (!this._graphManager.includesInvalidEdge())) {
			this.classicLayout();
			if (!this._incremental) {
				this.transform(0.0, 0.0);
			}
		}
		if (this._tiling != null) {
			this._tiling!.postLayout();
		}
	}

	void initParameters() {
		this._totalIterations = 0;
		this._prunedNodesAll = <List<CoseLayoutPrunedNode>>[];
		this._growTreeIterations = 0;
		this._afterGrowthIterations = 0;
		this._isTreeGrowing = false;
		this._isGrowthFinished = false;
		this._coolingCycle = 0;
		this._maxCoolingCycle = this._maxIterations / 100.0;
		this._finalTemperature = 100.0 / this._maxIterations;
		this._coolingAdjuster = 1.0;
	}

	void classicLayout() {
		this._nodesWithGravity = this.calculateNodesToApplyGravitationTo();
		this._graphManager.setAllNodesToApplyGravitation(this._nodesWithGravity);
		List<CoseNode> t75_l = this._graphManager.allNodes();
		int t76_n = t75_l.length;
		for (int t77_i = 0; t77_i < t76_n; t77_i++) {
			CoseNode node = t75_l[t77_i];
			{
				node.NoOfChildren = node.countChildren();
			}
		}
		this._graphManager.calcLowestCommonAncestors();
		this._graphManager.calcInclusionTreeDepths(this._graphManager.root, 1);
		this._graphManager.root.calcEstimatedSize();
		this.calcIdealEdgeLengths();
		if (!this._incremental) {
			List<List<CoseNode>> forest = this.flatForest();
			if (forest.length > 0) {
				this.positionNodesRadially(forest);
			} else {
				this.reduceTrees();
				this.applyGravitationToRemainingNodes();
				this.positionNodesRandomly(this._graphManager.root);
				this._graphManager.root.updateBounds(true);
			}
		}
		this.initSpringEmbedder();
		while (!this.tick()) {
		}
		this._graphManager.updateBounds();
	}

	List<CoseNode> calculateNodesToApplyGravitationTo() {
		List<CoseNode> list = <CoseNode>[];
		List<CoseGraph> t78_l = this._graphManager.graphs;
		int t79_n = t78_l.length;
		for (int t80_i = 0; t80_i < t79_n; t80_i++) {
			CoseGraph graph = t78_l[t80_i];
			{
				graph.updateConnected();
				if (!graph.isConnected) {
					listAddRange(list, graph.nodes);
				}
			}
		}
		return list;
	}

	void applyGravitationToRemainingNodes() {
		this._graphManager.resetAllNodesToApplyGravitation();
		Set<CoseNode> allNodes = Set.of(this._graphManager.allNodes());
		this._graphManager.setAllNodesToApplyGravitation(this._nodesWithGravity.where((CoseNode t81_v) => allNodes.contains(t81_v)).toList());
	}

	void calcIdealEdgeLengths() {
		List<CoseEdge> t82_l = this._graphManager.allEdges();
		int t83_n = t82_l.length;
		for (int t84_i = 0; t84_i < t83_n; t84_i++) {
			CoseEdge edge = t82_l[t84_i];
			{
				edge.idealLength = this._idealEdgeLength;
				if (!edge.isInterGraph) {
					continue;
				}
				double sizeOfSourceInLca = edge.sourceInLca!.estimatedSize;
				double sizeOfTargetInLca = edge.targetInLca!.estimatedSize;
				edge.idealLength += (sizeOfSourceInLca + sizeOfTargetInLca) - 80.0;
				int lcaDepth = edge.lca!.inclusionTreeDepth();
				edge.idealLength += (this._defaultEdgeLength * this._options.nestingFactor) * (((edge.source.inclusionTreeDepth + edge.target.inclusionTreeDepth) - (2 * lcaDepth)).toDouble());
			}
		}
	}

	void transform(double newLeft, double newTop) {
		Float64List left = Float64List(1);
		Float64List top = Float64List(1);
		if (!this._graphManager.root.updateLeftTop(left, top)) {
			return;
		}
		List<CoseNode> t85_l = this._graphManager.allNodes();
		int t86_n = t85_l.length;
		for (int t87_i = 0; t87_i < t86_n; t87_i++) {
			CoseNode node = t85_l[t87_i];
			{
				node.transform(newLeft, newTop, left[0], top[0]);
			}
		}
	}

	void positionNodesRandomly(CoseGraph graph) {
		List<CoseNode> t88_l = graph.nodes;
		int t89_n = t88_l.length;
		for (int t90_i = 0; t90_i < t89_n; t90_i++) {
			CoseNode node = t88_l[t90_i];
			{
				if ((node.child == null) || (node.child!.nodes.length == 0)) {
					this.scatter(node);
				} else {
					this.positionNodesRandomly(node.child!);
					node.updateBounds();
				}
			}
		}
	}

	void scatter(CoseNode node) {
		double min = -1000.0;
		double max = 1000.0;
		node.X = (1200.0 + (this._random.nextDouble(this._options.nodeMath) * 2000.0)) + (-1000.0);
		node.Y = (900.0 + (this._random.nextDouble(this._options.nodeMath) * 2000.0)) + (-1000.0);
	}

	List<List<CoseNode>> flatForest() {
		List<List<CoseNode>> flatForest = <List<CoseNode>>[];
		List<CoseNode> allNodes = this._graphManager.root.nodes;
		List<CoseNode> t91_l = allNodes;
		int t92_n = t91_l.length;
		for (int t93_i = 0; t93_i < t92_n; t93_i++) {
			CoseNode node = t91_l[t93_i];
			{
				if (node.child != null) {
					return flatForest;
				}
			}
		}
		bool isForest = true;
		List<CoseNode> visited = <CoseNode>[];
		Set<CoseNode> visitedSet = <CoseNode>{};
		Map<CoseNode, CoseNode> parents = <CoseNode, CoseNode>{};
		Queue<CoseNode> toBeVisited = Queue<CoseNode>();
		List<CoseNode> unProcessedNodes = List.of(allNodes);
		while ((unProcessedNodes.length > 0) && isForest) {
			toBeVisited.enqueue(unProcessedNodes[0]);
			while ((toBeVisited.count > 0) && isForest) {
				CoseNode currentNode = toBeVisited.dequeue();
				if (visitedSet.add(currentNode)) {
					visited.add(currentNode);
				}
				List<CoseEdge> t94_l = currentNode.edges;
				int t95_n = t94_l.length;
				for (int t96_i = 0; t96_i < t95_n; t96_i++) {
					CoseEdge edge = t94_l[t96_i];
					{
						CoseNode neighbor = edge.otherEnd(currentNode);
						if ((parents[currentNode]) == neighbor) {
							continue;
						}
						if (!visitedSet.contains(neighbor)) {
							toBeVisited.enqueue(neighbor);
							parents[neighbor] = currentNode;
						} else {
							isForest = false;
							break;
						}
					}
				}
			}
			if (!isForest) {
				flatForest.clear();
			} else {
				flatForest.add(<CoseNode>[...visited]);
				List<CoseNode> t97_l = visited;
				int t98_n = t97_l.length;
				for (int t99_i = 0; t99_i < t98_n; t99_i++) {
					CoseNode node = t97_l[t99_i];
					{
						unProcessedNodes.remove(node);
					}
				}
				visited.clear();
				visitedSet.clear();
				parents.clear();
			}
		}
		return flatForest;
	}

	void positionNodesRadially(List<List<CoseNode>> forest) {
		double startX;
		double startY;
		double numberOfColumns = math.sqrt(forest.length.toDouble()).ceilToDouble();
		double height = 0.0;
		double currentY = 0.0;
		double currentX = 0.0;
		double point_1 = 0.0;
		double point_2 = 0.0;
		for (int i = 0; i < forest.length; i++) {
			if (((i.toDouble()).remainder(numberOfColumns)) == 0.0) {
				currentX = 0.0;
				currentY = height;
				if (i != 0) {
					currentY += 60.0;
				}
				height = 0.0;
			}
			List<CoseNode> tree = forest[i];
			CoseNode centerNode = CoseLayout.findCenterOfTree(tree);
			startX = currentX;
			startY = currentY;
			(double, double) t100_t = CoseLayout.radialLayout(tree, centerNode, startX, startY, this._options.nodeMath);
			point_1 = t100_t.$1;
			point_2 = t100_t.$2;
			if (point_2 > height) {
				height = point_2.floorToDouble();
			}
			currentX = (point_1 + 60.0).floorToDouble();
		}
		this.transform(1200.0 - (point_1 / 2.0), 900.0 - (point_2 / 2.0));
	}

	static CoseNode findCenterOfTree(List<CoseNode> tree) {
		List<CoseNode> list = List.of(tree);
		int t101_p;
		while (!(((t101_p = list.length) == 1) || (t101_p == 2))) {
			for (int i = 0; i < list.length; i++) {
				list.removeAt(i);
			}
		}
		return list[0];
	}

	static (double, double) radialLayout(List<CoseNode> tree, CoseNode centerNode, double startX, double startY, bool nodeMath) {
		double radialSeparation = math.max(CoseLayout.maxDiagonalInTree(tree), 50.0);
		CoseLayout.branchRadialLayout(centerNode, null, 0.0, 359.0, 0.0, radialSeparation, nodeMath);
		double left = 2147483647.0;
		double right = -2147483647.0;
		double top = 2147483647.0;
		double bottom = -2147483647.0;
		List<CoseNode> t102_l = tree;
		int t103_n = t102_l.length;
		for (int t104_i = 0; t104_i < t103_n; t104_i++) {
			CoseNode node = t102_l[t104_i];
			{
				if (left > node.X) {
					left = node.X;
				}
				if (right < node.right) {
					right = node.right;
				}
				if (top > node.Y) {
					top = node.Y;
				}
				if (bottom < node.bottom) {
					bottom = node.bottom;
				}
			}
		}
		double width = right - left;
		double height = bottom - top;
		List<CoseNode> t105_l = tree;
		int t106_n = t105_l.length;
		for (int t107_i = 0; t107_i < t106_n; t107_i++) {
			CoseNode node = t105_l[t107_i];
			{
				node.transform(startX, startY, left, top);
			}
		}
		return (CoseLayout.inverseTransform(left + width, startX, left), CoseLayout.inverseTransform(top + height, startY, top));
	}

	static double maxDiagonalInTree(List<CoseNode> tree) {
		double maxDiagonal = -2147483648.0;
		List<CoseNode> t108_l = tree;
		int t109_n = t108_l.length;
		for (int t110_i = 0; t110_i < t109_n; t110_i++) {
			CoseNode node = t108_l[t110_i];
			{
				double diagonal = node.diagonal();
				if (diagonal > maxDiagonal) {
					maxDiagonal = diagonal;
				}
			}
		}
		return maxDiagonal;
	}

	static void branchRadialLayout(CoseNode node, CoseNode? parentOfNode, double startAngle, double endAngle, double distance, double radialSeparation, bool nodeMath) {
		double halfInterval = ((endAngle - startAngle) + 1.0) / 2.0;
		if (halfInterval < 0.0) {
			halfInterval += 180.0;
		}
		double nodeAngle = (halfInterval + startAngle).remainder(360.0);
		double teta = (nodeAngle * 6.283185307179586) / 360.0;
		node.setCenter(distance * (nodeMath ? JsMath.cos(teta) : JsMath.chromiumCos(teta)), distance * (nodeMath ? JsMath.sin(teta) : JsMath.chromiumSin(teta)));
		List<CoseEdge> neighborEdges = List.of(node.edges);
		int childCount = neighborEdges.length;
		if (parentOfNode != null) {
			childCount--;
		}
		int branchCount = 0;
		int incEdgesCount = neighborEdges.length;
		List<CoseEdge> edges = node.edgesBetween(parentOfNode);
		while (edges.length > 1) {
			CoseEdge temp = edges[0];
			edges.removeAt(0);
			neighborEdges.remove(temp);
			incEdgesCount--;
			childCount--;
		}
		int startIndex = (parentOfNode != null) ? ((neighborEdges.indexOf(edges[0]) + 1).remainder(incEdgesCount)) : 0;
		double stepAngle = (endAngle - startAngle).abs() / (childCount.toDouble());
		for (int i = startIndex; branchCount != childCount; i = (i + 1).remainder(incEdgesCount)) {
			CoseNode currentNeighbor = neighborEdges[i].otherEnd(node);
			if (currentNeighbor == parentOfNode) {
				continue;
			}
			double childStartAngle = (startAngle + ((branchCount.toDouble()) * stepAngle)).remainder(360.0);
			double childEndAngle = (childStartAngle + stepAngle).remainder(360.0);
			CoseLayout.branchRadialLayout(currentNeighbor, node, childStartAngle, childEndAngle, distance + radialSeparation, radialSeparation, nodeMath);
			branchCount++;
		}
	}

	void reduceTrees() {
		List<List<CoseLayoutPrunedNode>> prunedNodesAll = <List<CoseLayoutPrunedNode>>[];
		bool containsLeaf = true;
		while (containsLeaf) {
			List<CoseNode> allNodes = this._graphManager.allNodes();
			List<CoseLayoutPrunedNode> prunedNodesInStepTemp = <CoseLayoutPrunedNode>[];
			containsLeaf = false;
			List<CoseNode> t111_l = allNodes;
			int t112_n = t111_l.length;
			for (int t113_i = 0; t113_i < t112_n; t113_i++) {
				CoseNode node = t111_l[t113_i];
				{
					if (((node.edges.length == 1) && (!node.edges[0].isInterGraph)) && (node.child == null)) {
						prunedNodesInStepTemp.add(CoseLayoutPrunedNode.ofCoseNodeCoseEdgeCoseGraph(node, node.edges[0], node.owner!));
						containsLeaf = true;
					}
				}
			}
			if (containsLeaf) {
				List<CoseLayoutPrunedNode> prunedNodesInStep = <CoseLayoutPrunedNode>[];
				List<CoseLayoutPrunedNode> t114_l = prunedNodesInStepTemp;
				int t115_n = t114_l.length;
				for (int t116_i = 0; t116_i < t115_n; t116_i++) {
					CoseLayoutPrunedNode pruned = t114_l[t116_i];
					{
						if (pruned.node.edges.length == 1) {
							prunedNodesInStep.add(pruned);
							pruned.node.owner!.removeCoseNode(pruned.node);
						}
					}
				}
				prunedNodesAll.add(prunedNodesInStep);
				this._graphManager.resetAllNodes();
				this._graphManager.resetAllEdges();
			}
		}
		this._prunedNodesAll = prunedNodesAll;
	}

	void growTree() {
		List<CoseLayoutPrunedNode> prunedNodesInStep = this._prunedNodesAll[this._prunedNodesAll.length - 1];
		List<CoseLayoutPrunedNode> t117_l = prunedNodesInStep;
		int t118_n = t117_l.length;
		for (int t119_i = 0; t119_i < t118_n; t119_i++) {
			CoseLayoutPrunedNode pruned = t117_l[t119_i];
			{
				this.findPlaceForPrunedNode(pruned);
				pruned.owner.addCoseNode(pruned.node);
				pruned.owner.addCoseEdgeCoseNodeCoseNode(pruned.edge, pruned.edge.source, pruned.edge.target);
			}
		}
		this._prunedNodesAll.removeAt(this._prunedNodesAll.length - 1);
		this._graphManager.resetAllNodes();
		this._graphManager.resetAllEdges();
	}

	void findPlaceForPrunedNode(CoseLayoutPrunedNode pruned) {
		CoseNode prunedNode = pruned.node;
		CoseNode nodeToConnect = (prunedNode == pruned.edge.source) ? pruned.edge.target : pruned.edge.source;
		int startGridX = nodeToConnect.StartX;
		int finishGridX = nodeToConnect.FinishX;
		int startGridY = nodeToConnect.StartY;
		int finishGridY = nodeToConnect.FinishY;
		int controlRegions_n = 4;
		int controlRegions_o = stack.allocI32(controlRegions_n);
		Int32List controlRegions_a = stack.i32;
		final controlRegions_ma = controlRegions_a;
		final controlRegions_mo = controlRegions_o;
		try {
			if (startGridY > 0) {
				for (int i = startGridX; i <= finishGridX; i++) {
					controlRegions_a[controlRegions_o] += (this.cell(i, startGridY - 1).length + this.cell(i, startGridY).length) - 1;
				}
			}
			if (finishGridX < (this._gridColumns - 1)) {
				for (int i = startGridY; i <= finishGridY; i++) {
					controlRegions_a[controlRegions_o + 1] += (this.cell(finishGridX + 1, i).length + this.cell(finishGridX, i).length) - 1;
				}
			}
			if (finishGridY < (this._gridRows - 1)) {
				for (int i = startGridX; i <= finishGridX; i++) {
					controlRegions_a[controlRegions_o + 2] += (this.cell(i, finishGridY + 1).length + this.cell(i, finishGridY).length) - 1;
				}
			}
			if (startGridX > 0) {
				for (int i = startGridY; i <= finishGridY; i++) {
					controlRegions_a[controlRegions_o + 3] += (this.cell(startGridX - 1, i).length + this.cell(startGridX, i).length) - 1;
				}
			}
			int min = 2147483647;
			int minCount = 0;
			int minIndex = 0;
			for (int j = 0; j < controlRegions_n; j++) {
				if (controlRegions_a[controlRegions_o + j] < min) {
					min = controlRegions_a[controlRegions_o + j];
					minCount = 1;
					minIndex = j;
				} else if (controlRegions_a[controlRegions_o + j] == min) {
					minCount++;
				}
			}
			int side;
			if ((minCount == 3) && (min == 0)) {
				side = (((controlRegions_a[controlRegions_o] == 0) && (controlRegions_a[controlRegions_o + 1] == 0)) && (controlRegions_a[controlRegions_o + 2] == 0)) ? 1 : ((((controlRegions_a[controlRegions_o] == 0) && (controlRegions_a[controlRegions_o + 1] == 0)) && (controlRegions_a[controlRegions_o + 3] == 0)) ? 0 : ((((controlRegions_a[controlRegions_o] == 0) && (controlRegions_a[controlRegions_o + 2] == 0)) && (controlRegions_a[controlRegions_o + 3] == 0)) ? 3 : 2));
			} else if ((minCount == 2) && (min == 0)) {
				double random = (this._random.mathRandom() * 2.0).floorToDouble();
				(int, int) t120_t = ((controlRegions_a[controlRegions_o] == 0) && (controlRegions_a[controlRegions_o + 1] == 0)) ? (0, 1) : (((controlRegions_a[controlRegions_o] == 0) && (controlRegions_a[controlRegions_o + 2] == 0)) ? (0, 2) : (((controlRegions_a[controlRegions_o] == 0) && (controlRegions_a[controlRegions_o + 3] == 0)) ? (0, 3) : (((controlRegions_a[controlRegions_o + 1] == 0) && (controlRegions_a[controlRegions_o + 2] == 0)) ? (1, 2) : (((controlRegions_a[controlRegions_o + 1] == 0) && (controlRegions_a[controlRegions_o + 3] == 0)) ? (1, 3) : (2, 3)))));
				int first = t120_t.$1;
				int second = t120_t.$2;
				side = (random == 0.0) ? first : second;
			} else if ((minCount == 4) && (min == 0)) {
				side = (this._random.mathRandom() * 4.0).floorToDouble().toInt();
			} else {
				side = minIndex;
			}
			if (side == 0) {
				prunedNode.setCenter(nodeToConnect.centerX, ((nodeToConnect.centerY - (nodeToConnect.Height / 2.0)) - this._defaultEdgeLength) - (prunedNode.Height / 2.0));
			} else if (side == 1) {
				prunedNode.setCenter(((nodeToConnect.centerX + (nodeToConnect.Width / 2.0)) + this._defaultEdgeLength) + (prunedNode.Width / 2.0), nodeToConnect.centerY);
			} else if (side == 2) {
				prunedNode.setCenter(nodeToConnect.centerX, ((nodeToConnect.centerY + (nodeToConnect.Height / 2.0)) + this._defaultEdgeLength) + (prunedNode.Height / 2.0));
			} else {
				prunedNode.setCenter(((nodeToConnect.centerX - (nodeToConnect.Width / 2.0)) - this._defaultEdgeLength) - (prunedNode.Width / 2.0), nodeToConnect.centerY);
			}
		} finally {
			stack.freeI32(controlRegions_ma, controlRegions_mo);
		}
	}

	void initSpringEmbedder() {
		double s = this._graphManager.allNodes().length.toDouble();
		if (this._incremental) {
			if (s > 1000.0) {
				this._coolingFactor = math.max(this._coolingFactor * 0.33, this._coolingFactor - ((((s - 1000.0) / 4000.0) * this._coolingFactor) * 0.6699999999999999));
			}
			this._maxNodeDisplacement = 100.0;
		} else {
			this._coolingFactor = (s > 1000.0) ? math.max(0.33, 1.0 - (((s - 1000.0) / 4000.0) * 0.6699999999999999)) : 1.0;
			this._initialCoolingFactor = this._coolingFactor;
			this._maxNodeDisplacement = 300.0;
		}
		this._maxIterations = math.max(s * 5.0, this._maxIterations);
		this._totalDisplacementThreshold = this._displacementThresholdPerNode * s;
		this._repulsionRange = 2.0 * this._idealEdgeLength;
	}

	bool tick() {
		this._check.tick();
		this._totalIterations++;
		if ((((this._totalIterations.toDouble()) == this._maxIterations) && (!this._isTreeGrowing)) && (!this._isGrowthFinished)) {
			if (this._prunedNodesAll.length > 0) {
				this._isTreeGrowing = true;
			} else {
				return true;
			}
		}
		if ((((this._totalIterations.remainder(100)) == 0) && (!this._isTreeGrowing)) && (!this._isGrowthFinished)) {
			if (this.isConverged()) {
				if (this._prunedNodesAll.length > 0) {
					this._isTreeGrowing = true;
				} else {
					return true;
				}
			}
			this._coolingCycle++;
			if (this._layoutQuality == 0) {
				this._coolingAdjuster = this._coolingCycle.toDouble();
			} else if (this._layoutQuality == 1) {
				this._coolingAdjuster = (this._coolingCycle.toDouble()) / 3.0;
			}
			double exponent = JsMath.log(100.0 * (this._initialCoolingFactor - this._finalTemperature)) / JsMath.log(this._maxCoolingCycle);
			double power = this._options.nodeMath ? JsMath.pow(this._coolingCycle.toDouble(), exponent) : JsMath.chromiumPow(this._coolingCycle.toDouble(), exponent);
			this._coolingFactor = math.max(this._initialCoolingFactor - ((power / 100.0) * this._coolingAdjuster), this._finalTemperature);
		}
		if (this._isTreeGrowing) {
			if ((this._growTreeIterations.remainder(10)) == 0) {
				if (this._prunedNodesAll.length > 0) {
					this._graphManager.updateBounds();
					this.updateGrid();
					this.growTree();
					this.applyGravitationToRemainingNodes();
					this._graphManager.updateBounds();
					this.updateGrid();
					this._coolingFactor = this._options.initialEnergyOnIncremental;
				} else {
					this._isTreeGrowing = false;
					this._isGrowthFinished = true;
				}
			}
			this._growTreeIterations++;
		}
		if (this._isGrowthFinished) {
			if (this.isConverged()) {
				return true;
			}
			if ((this._afterGrowthIterations.remainder(10)) == 0) {
				this._graphManager.updateBounds();
				this.updateGrid();
			}
			this._coolingFactor = this._options.initialEnergyOnIncremental * (((100 - this._afterGrowthIterations).toDouble()) / 100.0);
			this._afterGrowthIterations++;
		}
		bool gridUpdateAllowed = (!this._isTreeGrowing) && (!this._isGrowthFinished);
		bool forceToNodeSurroundingUpdate = (((this._growTreeIterations.remainder(10)) == 1) && this._isTreeGrowing) || (((this._afterGrowthIterations.remainder(10)) == 1) && this._isGrowthFinished);
		this._totalDisplacement = 0.0;
		this._graphManager.updateBounds();
		this.calcSpringForces();
		this.calcRepulsionForces(gridUpdateAllowed, forceToNodeSurroundingUpdate);
		this.calcGravitationalForces();
		this.moveNodes();
		return false;
	}

	bool isConverged() {
		bool oscillating = false;
		if ((this._totalIterations.toDouble()) > (this._maxIterations / 3.0)) {
			oscillating = (this._totalDisplacement - this._oldTotalDisplacement).abs() < 2.0;
		}
		bool converged = this._totalDisplacement < this._totalDisplacementThreshold;
		this._oldTotalDisplacement = this._totalDisplacement;
		return converged || oscillating;
	}

	void calcSpringForces() {
		Float64List clip_a = this._clip;
		int clip_o = 0;
		int clip_n = this._clip.length;
		List<CoseEdge> t121_l = this._graphManager.allEdges();
		int t122_n = t121_l.length;
		for (int t123_i = 0; t123_i < t122_n; t123_i++) {
			CoseEdge edge = t121_l[t123_i];
			{
				CoseNode source = edge.source;
				CoseNode target = edge.target;
				edge.updateLength(clip_a, clip_o, clip_n);
				if (edge.isOverlappingSourceAndTarget) {
					continue;
				}
				double length = edge.length;
				if (length == 0.0) {
					continue;
				}
				double springForce = this._springConstant * (length - edge.idealLength);
				double springForceX = springForce * (edge.lengthX / length);
				double springForceY = springForce * (edge.lengthY / length);
				source.SpringForceX += springForceX;
				source.SpringForceY += springForceY;
				target.SpringForceX -= springForceX;
				target.SpringForceY -= springForceY;
			}
		}
	}

	void calcRepulsionForces(bool gridUpdateAllowed, bool forceToNodeSurroundingUpdate) {
		List<CoseNode> nodes = this._graphManager.allNodes();
		bool update = (((this._totalIterations.remainder(10)) == 1) && gridUpdateAllowed) || forceToNodeSurroundingUpdate;
		if (((this._totalIterations.remainder(10)) == 1) && gridUpdateAllowed) {
			this.updateGrid();
		}
		if (!(identical(nodes, this._nodeArraySource))) {
			this._nodeArray = List<CoseNode?>.of(<CoseNode?>[...nodes], growable: false);
			this._nodeArraySource = nodes;
		}
		List<CoseNode?> all = this._nodeArray;
		if (update) {
			int processedMark = ++this._processedMark;
			for (int i = 0; i < all.length; i++) {
				this._check.tick();
				this.updateSurrounding(all[i]!, processedMark);
				all[i]!.ProcessedMark = processedMark;
			}
		}
		double separationBuffer = this._defaultEdgeLength / 2.0;
		double repulsionConstant = this._repulsionConstant;
		for (int i = 0; i < all.length; i++) {
			this._check.tick();
			CoseNode? nodeA = all[i];
			List<CoseNode?> surrounding = nodeA!.Surrounding;
			int count = nodeA!.SurroundingCount;
			double aX = nodeA!.X;
			double aY = nodeA!.Y;
			double aWidth = nodeA!.Width;
			double aHeight = nodeA!.Height;
			double aChildren = nodeA!.NoOfChildren;
			double forceAX = nodeA!.RepulsionForceX;
			double forceAY = nodeA!.RepulsionForceY;
			for (int k = 0; k < count; k++) {
				CoseNode? nodeB = surrounding[k];
				double bX = nodeB!.X;
				double bY = nodeB!.Y;
				double bWidth = nodeB!.Width;
				double bHeight = nodeB!.Height;
				double bChildren = nodeB!.NoOfChildren;
				double repulsionForceX;
				double repulsionForceY;
				Float64List clipAX = Float64List(1);
				Float64List clipAY = Float64List(1);
				Float64List clipBX = Float64List(1);
				Float64List clipBY = Float64List(1);
				if (CoseGeometry.intersectionDoubleDoubleDoubleDoubleDoubleDoubleDoubleDoubleOutDoubleOutDoubleOutDoubleOutDouble(aX, aY, aWidth, aHeight, bX, bY, bWidth, bHeight, clipAX, clipAY, clipBX, clipBY)) {
					Float64List overlapX = Float64List(1);
					Float64List overlapY = Float64List(1);
					CoseGeometry.separationAmountDoubleDoubleDoubleDoubleDoubleDoubleDoubleDoubleDoubleOutDoubleOutDouble(aX, aY, aWidth, aHeight, bX, bY, bWidth, bHeight, separationBuffer, overlapX, overlapY);
					repulsionForceX = 2.0 * overlapX[0];
					repulsionForceY = 2.0 * overlapY[0];
					double childrenConstant = (aChildren * bChildren) / (aChildren + bChildren);
					forceAX -= childrenConstant * repulsionForceX;
					forceAY -= childrenConstant * repulsionForceY;
					nodeB!.RepulsionForceX += childrenConstant * repulsionForceX;
					nodeB!.RepulsionForceY += childrenConstant * repulsionForceY;
					continue;
				}
				double distanceX = clipBX[0] - clipAX[0];
				double distanceY = clipBY[0] - clipAY[0];
				if (distanceX.abs() < 5.0) {
					distanceX = (((distanceX > 0.0) ? 1 : ((distanceX < 0.0) ? (-1) : 0)).toDouble()) * 5.0;
				}
				if (distanceY.abs() < 5.0) {
					distanceY = (((distanceY > 0.0) ? 1 : ((distanceY < 0.0) ? (-1) : 0)).toDouble()) * 5.0;
				}
				double distanceSquared = (distanceX * distanceX) + (distanceY * distanceY);
				double distance = math.sqrt(distanceSquared);
				double repulsionForce = ((repulsionConstant * aChildren) * bChildren) / distanceSquared;
				repulsionForceX = (repulsionForce * distanceX) / distance;
				repulsionForceY = (repulsionForce * distanceY) / distance;
				forceAX -= repulsionForceX;
				forceAY -= repulsionForceY;
				nodeB!.RepulsionForceX += repulsionForceX;
				nodeB!.RepulsionForceY += repulsionForceY;
			}
			nodeA!.RepulsionForceX = forceAX;
			nodeA!.RepulsionForceY = forceAY;
		}
	}

	void updateSurrounding(CoseNode nodeA, int processedMark) {
		int surroundingMark = ++this._surroundingMark;
		CoseGraph? owner = nodeA.owner;
		double centerX = nodeA.X + (nodeA.Width / 2.0);
		double centerY = nodeA.Y + (nodeA.Height / 2.0);
		double halfWidth = nodeA.Width / 2.0;
		double halfHeight = nodeA.Height / 2.0;
		double range = this._repulsionRange;
		List<CoseNode?> surrounding = nodeA.Surrounding;
		int count = 0;
		for (int i = nodeA.StartX - 1; i < (nodeA.FinishX + 2); i++) {
			for (int j = nodeA.StartY - 1; j < (nodeA.FinishY + 2); j++) {
				List<CoseNode>? cell = null;
				if (((((i < 0) || (j < 0)) || (i >= this._gridColumns)) || (j >= this._gridRows)) || ((cell = this._cells[(i * this._gridRows) + j]) == null)) {
					continue;
				}
				List<CoseNode> t125_l = cell!;
				int t126_n = t125_l.length;
				for (int t127_i = 0; t127_i < t126_n; t127_i++) {
					CoseNode nodeB = t125_l[t127_i];
					{
						if ((((owner != nodeB.owner) || (nodeA == nodeB)) || (nodeB.ProcessedMark == processedMark)) || (nodeB.SurroundingMark == surroundingMark)) {
							continue;
						}
						double distanceX = (centerX - (nodeB.X + (nodeB.Width / 2.0))).abs() - (halfWidth + (nodeB.Width / 2.0));
						double distanceY = (centerY - (nodeB.Y + (nodeB.Height / 2.0))).abs() - (halfHeight + (nodeB.Height / 2.0));
						if ((distanceX <= range) && (distanceY <= range)) {
							nodeB.SurroundingMark = surroundingMark;
							if (count == surrounding.length) {
								int t128_b = math.max(8, count * 2);
								if (t128_b < 0) {
									throw ArgumentError("ArgumentOutOfRangeException: newSize");
								}
								if (surrounding.length != t128_b) {
									List<CoseNode?> t129_resized = List<CoseNode?>.filled(t128_b, null);
									t129_resized.setRange(0, (t128_b < surrounding.length) ? t128_b : surrounding.length, surrounding, 0);
									surrounding = t129_resized;
								}
							}
							surrounding[count++] = nodeB;
						}
					}
				}
			}
		}
		nodeA.Surrounding = surrounding;
		nodeA.SurroundingCount = count;
	}

	void calcGravitationalForces() {
		List<CoseNode> t130_l = this._graphManager.allNodesToApplyGravitation!;
		int t131_n = t130_l.length;
		for (int t132_i = 0; t132_i < t131_n; t132_i++) {
			CoseNode node = t130_l[t132_i];
			{
				CoseGraph ownerGraph = node.owner!;
				double ownerCenterX = (ownerGraph.right + ownerGraph.left) / 2.0;
				double ownerCenterY = (ownerGraph.top + ownerGraph.bottom) / 2.0;
				double distanceX = node.centerX - ownerCenterX;
				double distanceY = node.centerY - ownerCenterY;
				double absDistanceX = distanceX.abs() + (node.Width / 2.0);
				double absDistanceY = distanceY.abs() + (node.Height / 2.0);
				if (ownerGraph == this._graphManager.root) {
					double estimatedSize = ownerGraph.estimatedSize * this._gravityRangeFactor;
					if ((absDistanceX > estimatedSize) || (absDistanceY > estimatedSize)) {
						node.GravitationForceX = (-this._gravityConstant) * distanceX;
						node.GravitationForceY = (-this._gravityConstant) * distanceY;
					}
				} else {
					double estimatedSize = ownerGraph.estimatedSize * this._compoundGravityRangeFactor;
					if ((absDistanceX > estimatedSize) || (absDistanceY > estimatedSize)) {
						node.GravitationForceX = ((-this._gravityConstant) * distanceX) * this._compoundGravityConstant;
						node.GravitationForceY = ((-this._gravityConstant) * distanceY) * this._compoundGravityConstant;
					}
				}
			}
		}
	}

	void moveNodes() {
		double limit = this._coolingFactor * this._maxNodeDisplacement;
		List<CoseNode> t133_l = this._graphManager.allNodes();
		int t134_n = t133_l.length;
		for (int t135_i = 0; t135_i < t134_n; t135_i++) {
			CoseNode node = t133_l[t135_i];
			{
				node.DisplacementX = (this._coolingFactor * ((node.SpringForceX + node.RepulsionForceX) + node.GravitationForceX)) / node.NoOfChildren;
				node.DisplacementY = (this._coolingFactor * ((node.SpringForceY + node.RepulsionForceY) + node.GravitationForceY)) / node.NoOfChildren;
				if (node.DisplacementX.abs() > limit) {
					node.DisplacementX = limit * CoseGeometry.sign(node.DisplacementX);
				}
				if (node.DisplacementY.abs() > limit) {
					node.DisplacementY = limit * CoseGeometry.sign(node.DisplacementY);
				}
				if ((node.child == null) || (node.child!.nodes.length == 0)) {
					node.moveBy(node.DisplacementX, node.DisplacementY);
				} else {
					node.propagateDisplacementToChildren(node.DisplacementX, node.DisplacementY);
				}
				this._totalDisplacement += node.DisplacementX.abs() + node.DisplacementY.abs();
				node.SpringForceX = 0.0;
				node.SpringForceY = 0.0;
				node.RepulsionForceX = 0.0;
				node.RepulsionForceY = 0.0;
				node.GravitationForceX = 0.0;
				node.GravitationForceY = 0.0;
				node.DisplacementX = 0.0;
				node.DisplacementY = 0.0;
			}
		}
	}

	void updateGrid() {
		CoseGraph root = this._graphManager.root;
		List<int> t136_l = this._usedCells;
		int t137_n = t136_l.length;
		for (int t138_i = 0; t138_i < t137_n; t138_i++) {
			int used = t136_l[t138_i];
			{
				this._cells[used]!.clear();
			}
		}
		this._usedCells.clear();
		this._gridColumns = ((root.right - root.left) / this._repulsionRange).ceilToDouble().toInt();
		this._gridRows = ((root.bottom - root.top) / this._repulsionRange).ceilToDouble().toInt();
		int cells = this._gridColumns * this._gridRows;
		if (this._cells.length < cells) {
			if (cells < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._cells.length != cells) {
				List<List<CoseNode>?> t139_resized = List<List<CoseNode>?>.filled(cells, null);
				t139_resized.setRange(0, (cells < this._cells.length) ? cells : this._cells.length, this._cells, 0);
				this._cells = t139_resized;
			}
		}
		List<CoseNode> t140_l = this._graphManager.allNodes();
		int t141_n = t140_l.length;
		for (int t142_i = 0; t142_i < t141_n; t142_i++) {
			CoseNode node = t140_l[t142_i];
			{
				this._check.tick();
				int startX = ((node.X - root.left) / this._repulsionRange).floorToDouble().toInt();
				int finishX = (((node.Width + node.X) - root.left) / this._repulsionRange).floorToDouble().toInt();
				int startY = ((node.Y - root.top) / this._repulsionRange).floorToDouble().toInt();
				int finishY = (((node.Height + node.Y) - root.top) / this._repulsionRange).floorToDouble().toInt();
				for (int i = startX; i <= finishX; i++) {
					for (int j = startY; j <= finishY; j++) {
						int index = (i * this._gridRows) + j;
						List<CoseNode> cell = this._cells[index] = this._cells[index] ?? (<CoseNode>[]);
						if (cell.length == 0) {
							this._usedCells.add(index);
						}
						cell.add(node);
					}
				}
				node.StartX = startX;
				node.FinishX = finishX;
				node.StartY = startY;
				node.FinishY = finishY;
			}
		}
	}

	List<CoseNode> cell(int column, int row) {
		return this._cells[(column * this._gridRows) + row] ?? this._emptyCell;
	}
}
