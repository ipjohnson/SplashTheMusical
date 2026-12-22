// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseLayout {
	static const int ConvergenceCheckPeriod = 100;
	static const int GridCalculationCheckPeriod = 10;
	static const double CoolingFactorIncremental = 0.3;
	static const double CoolingAdaptationFactor = 0.33;
	static const double AdaptationLowerNodeLimit = 1000.0;
	static const double AdaptationUpperNodeLimit = 5000.0;
	static const double MaxNodeDisplacementIncremental = 100.0;
	static const double FinalTemperature = 0.04;
	static const double SimpleNodeSize = 40.0;
	static const double NestingFactor = 0.1;
	static const double GravityConstant = 0.25;
	static const double CompoundGravityConstant = 1.0;
	static const double GravityRangeFactor = 3.8;
	static const double CompoundGravityRangeFactor = 1.5;
	static const double DefaultEdgeLengthWithoutEdges = 50.0;
	late final FcoseGraph _graph;
	late final FcoseLayoutOptions _options;
	late final double Function() _random;
	late final LayoutCheck _check;
	final CoseGraphManager _graphManager = CoseGraphManager();
	late final List<CoseNode?> _nodes;
	final Float64List _clip = Float64List(4);
	double _defaultEdgeLength = 0.0;
	double _minRepulsionDist = 0.0;
	double _idealEdgeLength = 0.0;
	double _coolingFactor = 0.3;
	double _initialCoolingFactor = 0.3;
	double _totalDisplacement = 0.0;
	double _oldTotalDisplacement = 0.0;
	double _maxIterations = 0.0;
	int _totalIterations = 0;
	double _maxNodeDisplacement = 0.0;
	double _totalDisplacementThreshold = 0.0;
	double _repulsionRange = 0.0;
	int _coolingCycle = 0;
	double _maxCoolingCycle = 0.0;
	static const double WideNodeCells = 64.0;
	final Map<(double, double), List<CoseNode>> _cells = <(double, double), List<CoseNode>>{};
	final Stack<List<CoseNode>> _spareCells = Stack<List<CoseNode>>();
	final List<CoseNode> _wideNodes = <CoseNode>[];
	double _gridColumns = 0.0;
	double _gridRows = 0.0;
	late final Float64List _startX;
	late final Float64List _finishX;
	late final Float64List _startY;
	late final Float64List _finishY;
	late final List<bool> _inGrid;
	late final Int32List _order;
	late final Int32List _lastSibling;
	final Set<CoseNode> _seen = <CoseNode>{};
	List<FcoseLayoutCandidate?> _candidates = List<FcoseLayoutCandidate?>.filled(16, null);

	FcoseLayout(FcoseGraph graph, FcoseLayoutOptions options, double Function() random, LayoutCheck check) {
		this._graph = graph;
		this._options = options;
		this._random = random;
		this._check = check;
		this._maxIterations = options.numIter;
		this._nodes = List<CoseNode?>.filled(graph.count, null);
		this._startX = Float64List(graph.count);
		this._finishX = Float64List(graph.count);
		this._startY = Float64List(graph.count);
		this._finishY = Float64List(graph.count);
		this._inGrid = List<bool>.filled(graph.count, false);
		this._order = Int32List(graph.count);
		this._lastSibling = Int32List(graph.count);
		this._startX.fillRange(0, this._startX.length, double.nan);
		this._finishX.fillRange(0, this._finishX.length, double.nan);
		this._startY.fillRange(0, this._startY.length, double.nan);
		this._finishY.fillRange(0, this._finishY.length, double.nan);
	}

	void handleConstraints(FcoseLayoutHandledConstraints constraints) {
		Map<String, int> nodeIndexes = <String, int>{};
		double coordinate(List<double> coords, String id) {
			Int32List index = Int32List(1);
			return (dictionaryTryGetValue<String, int>(nodeIndexes, id, index, 0)) ? coords[index[0]] : double.nan;
		}
		List<double> xCoords = <double>[];
		List<double> yCoords = <double>[];
		List<CoseNode> leaves = <CoseNode>[];
		List<CoseNode> t880_l = this._graphManager.allNodes();
		int t881_n = t880_l.length;
		for (int t882_i = 0; t882_i < t881_n; t882_i++) {
			CoseNode node = t880_l[t882_i];
			{
				if (node.child == null) {
					nodeIndexes[this.id(node)] = xCoords.length;
					xCoords.add(node.centerX);
					yCoords.add(node.centerY);
					leaves.add(node);
				}
			}
		}
		List<FcoseRelativeConstraint?>? relative = null;
		if ((relative = constraints.relative) != null) {
			for (int i = 0; i < relative!.length; i++) {
				FcoseRelativeConstraint c = relative![i]!;
				if (c.gap.isNaN) {
					CoseNode first = dictionaryGet<String, CoseNode>(constraints.idToNode, c.first);
					CoseNode second = dictionaryGet<String, CoseNode>(constraints.idToNode, c.second);
					FcoseRelativeConstraint gapped = c.copy();
					gapped.gap = c.horizontal ? ((this._defaultEdgeLength + (first.Width / 2.0)) + (second.Width / 2.0)) : ((this._defaultEdgeLength + (first.Height / 2.0)) + (second.Height / 2.0));
					relative![i] = gapped;
				}
			}
		}
		Map<String, List<FcoseLayoutAdjacent>> dag = <String, List<FcoseLayoutAdjacent>>{};
		if (constraints.relative != null) {
			List<FcoseRelativeConstraint?> t884_a = constraints.relative!;
			int t885_o = 0;
			int t886_n = constraints.relative!.length;
			for (int t887_i = 0; t887_i < t886_n; t887_i++) {
				FcoseRelativeConstraint c = t884_a[t885_o + t887_i]!;
				{
					List<List<FcoseLayoutAdjacent>?> list = List<List<FcoseLayoutAdjacent>?>.filled(1, null);
					if (!(dictionaryTryGetValue<String, List<FcoseLayoutAdjacent>>(dag, c.first, list, null))) {
						dag[c.first] = list[0] = <FcoseLayoutAdjacent>[];
					}
					list[0]!.add(FcoseLayoutAdjacent.ofStringDoubleBool(c.second, c.gap, c.horizontal));
					if (!dag.containsKey(c.second)) {
						dag[c.second] = <FcoseLayoutAdjacent>[];
					}
				}
			}
		}
		if (this._options.randomize) {
			this.transform(constraints, xCoords, yCoords, nodeIndexes);
		}
		List<List<String>>? vertical = null;
		if ((vertical = constraints.vertical) != null) {
			List<List<String>> t889_l = vertical!;
			int t890_n = t889_l.length;
			for (int t891_i = 0; t891_i < t890_n; t891_i++) {
				List<String> ids = t889_l[t891_i];
				{
					FcoseLayoutOrderedSet set = FcoseLayout.distinct(ids);
					double position = FcoseLayout.average(set.items, xCoords, nodeIndexes);
					List<String> t892_l = set.items;
					int t893_n = t892_l.length;
					for (int t894_i = 0; t894_i < t893_n; t894_i++) {
						String id = t892_l[t894_i];
						{
							xCoords[dictionaryGet<String, int>(nodeIndexes, id)] = position;
						}
					}
				}
			}
		}
		List<List<String>>? horizontal = null;
		if ((horizontal = constraints.horizontal) != null) {
			List<List<String>> t896_l = horizontal!;
			int t897_n = t896_l.length;
			for (int t898_i = 0; t898_i < t897_n; t898_i++) {
				List<String> ids = t896_l[t898_i];
				{
					FcoseLayoutOrderedSet set = FcoseLayout.distinct(ids);
					double position = FcoseLayout.average(set.items, yCoords, nodeIndexes);
					List<String> t899_l = set.items;
					int t900_n = t899_l.length;
					for (int t901_i = 0; t901_i < t900_n; t901_i++) {
						String id = t899_l[t901_i];
						{
							yCoords[dictionaryGet<String, int>(nodeIndexes, id)] = position;
						}
					}
				}
			}
		}
		if (constraints.relative != null) {
			Map<String, String> nodeToDummyVertical = <String, String>{};
			Map<String, String> nodeToDummyHorizontal = <String, String>{};
			Map<String, List<String>> dummyToNodeVertical = <String, List<String>>{};
			Map<String, List<String>> dummyToNodeHorizontal = <String, List<String>>{};
			Map<String, double> dummyPositionsVertical = <String, double>{};
			Map<String, double> dummyPositionsHorizontal = <String, double>{};
			FcoseLayout.fillDummies(constraints.vertical, nodeToDummyVertical, dummyToNodeVertical, dummyPositionsVertical, xCoords, nodeIndexes);
			FcoseLayout.fillDummies(constraints.horizontal, nodeToDummyHorizontal, dummyToNodeHorizontal, dummyPositionsHorizontal, yCoords, nodeIndexes);
			Map<String, List<FcoseLayoutAdjacent>> dagOnHorizontal = <String, List<FcoseLayoutAdjacent>>{};
			Map<String, List<FcoseLayoutAdjacent>> dagOnVertical = <String, List<FcoseLayoutAdjacent>>{};
			for (final MapEntry(key: nodeId, value: adjacents) in dag.entries) {
				{
					List<FcoseLayoutAdjacent> t902_l = adjacents;
					int t903_n = t902_l.length;
					for (int t904_i = 0; t904_i < t903_n; t904_i++) {
						FcoseLayoutAdjacent adjacent = t902_l[t904_i];
						{
							(Map<String, String>, Map<String, List<FcoseLayoutAdjacent>>) t905_t = adjacent.horizontal ? (nodeToDummyVertical, dagOnHorizontal) : (nodeToDummyHorizontal, dagOnVertical);
							Map<String, String>? toDummy = t905_t.$1;
							Map<String, List<FcoseLayoutAdjacent>>? target = t905_t.$2;
							String sourceId = (toDummy![nodeId]) ?? nodeId;
							FcoseLayoutAdjacent targetNode = adjacent;
							List<String?> dummy = List<String?>.filled(1, null);
							if (dictionaryTryGetValue<String, String>(toDummy!, adjacent.id, dummy, null)) {
								FcoseLayoutAdjacent t906_new = adjacent.copy();
								t906_new.id = dummy[0]!;
								targetNode = t906_new;
							}
							List<List<FcoseLayoutAdjacent>?> list = List<List<FcoseLayoutAdjacent>?>.filled(1, null);
							if (!(dictionaryTryGetValue<String, List<FcoseLayoutAdjacent>>(target!, sourceId, list, null))) {
								target![sourceId] = list[0] = <FcoseLayoutAdjacent>[];
							}
							list[0]!.add(targetNode);
							if (!target!.containsKey(targetNode.id)) {
								target![targetNode.id] = <FcoseLayoutAdjacent>[];
							}
						}
					}
				}
			}
			Map<String, double> positionsHorizontal = this.findPositions(dagOnHorizontal, FcoseLayout.sources(dagOnHorizontal), (String id) => coordinate(xCoords, id), dummyPositionsVertical, nodeIndexes);
			Map<String, double> positionsVertical = this.findPositions(dagOnVertical, FcoseLayout.sources(dagOnVertical), (String id) => coordinate(yCoords, id), dummyPositionsHorizontal, nodeIndexes);
			FcoseLayout.apply(positionsHorizontal, dummyToNodeVertical, xCoords, nodeIndexes);
			FcoseLayout.apply(positionsVertical, dummyToNodeHorizontal, yCoords, nodeIndexes);
		}
		List<CoseNode> t908_l = leaves;
		int t909_n = t908_l.length;
		for (int t910_i = 0; t910_i < t909_n; t910_i++) {
			CoseNode node = t908_l[t910_i];
			{
				int index = dictionaryGet<String, int>(nodeIndexes, this.id(node));
				node.setCenter(xCoords[index], yCoords[index]);
			}
		}
	}

	String id(CoseNode node) {
		return this._graph.nodes[node.index].id;
	}

	static FcoseLayoutOrderedSet distinct(List<String> ids) {
		FcoseLayoutOrderedSet set = FcoseLayoutOrderedSet();
		List<String> t911_l = ids;
		int t912_n = t911_l.length;
		for (int t913_i = 0; t913_i < t912_n; t913_i++) {
			String id = t911_l[t913_i];
			{
				set.add(id);
			}
		}
		return set;
	}

	static double average(List<String> ids, List<double> coords, Map<String, int> nodeIndexes) {
		double sum = 0.0;
		List<String> t914_l = ids;
		int t915_n = t914_l.length;
		for (int t916_i = 0; t916_i < t915_n; t916_i++) {
			String id = t914_l[t916_i];
			{
				sum += coords[dictionaryGet<String, int>(nodeIndexes, id)];
			}
		}
		return sum / (ids.length.toDouble());
	}

	static void fillDummies(List<List<String>>? alignments, Map<String, String> nodeToDummy, Map<String, List<String>> dummyToNode, Map<String, double> dummyPositions, List<double> coords, Map<String, int> nodeIndexes) {
		if (alignments == null) {
			return;
		}
		for (int i = 0; i < alignments!.length; i++) {
			String dummy = "dummy${i}";
			List<String> nodes = <String>[];
			dummyToNode[dummy] = nodes;
			List<String> t917_l = alignments![i];
			int t918_n = t917_l.length;
			for (int t919_i = 0; t919_i < t918_n; t919_i++) {
				String id = t917_l[t919_i];
				{
					nodeToDummy[id] = dummy;
					nodes.add(id);
				}
			}
			dummyPositions[dummy] = coords[dictionaryGet<String, int>(nodeIndexes, alignments![i][0])];
		}
	}

	static void apply(Map<String, double> positions, Map<String, List<String>> dummyToNode, List<double> coords, Map<String, int> nodeIndexes) {
		for (final MapEntry(key: key, value: position) in positions.entries) {
			{
				List<List<String>?> nodes = List<List<String>?>.filled(1, null);
				if (dictionaryTryGetValue<String, List<String>>(dummyToNode, key, nodes, null)) {
					List<String> t920_l = nodes[0]!;
					int t921_n = t920_l.length;
					for (int t922_i = 0; t922_i < t921_n; t922_i++) {
						String id = t920_l[t922_i];
						{
							coords[dictionaryGet<String, int>(nodeIndexes, id)] = position;
						}
					}
				} else {
					Int32List index = Int32List(1);
					if (dictionaryTryGetValue<String, int>(nodeIndexes, key, index, 0)) {
						coords[index[0]] = position;
					}
				}
			}
		}
	}

	static List<List<String>> sources(Map<String, List<FcoseLayoutAdjacent>> dag) {
		Map<String, List<String>> undirected = <String, List<String>>{};
		Set<String> hasIncoming = <String>{};
		for (final String key in dag.keys) {
			{
				undirected[key] = <String>[];
			}
		}
		for (final MapEntry(key: key, value: adjacents) in dag.entries) {
			{
				List<FcoseLayoutAdjacent> t924_l = adjacents;
				int t925_n = t924_l.length;
				for (int t926_i = 0; t926_i < t925_n; t926_i++) {
					FcoseLayoutAdjacent adjacent = t924_l[t926_i];
					{
						(dictionaryGet<String, List<String>>(undirected, key)).add(adjacent.id);
						(dictionaryGet<String, List<String>>(undirected, adjacent.id)).add(key);
						hasIncoming.add(adjacent.id);
					}
				}
			}
		}
		List<List<String>> sources = <List<String>>[];
		Set<String> visited = <String>{};
		Queue<String> queue = Queue<String>();
		for (final String key in undirected.keys) {
			{
				if (!visited.add(key)) {
					continue;
				}
				List<String> component = <String>[key];
				queue.enqueue(key);
				while (queue.count > 0) {
					List<String> t928_l = dictionaryGet<String, List<String>>(undirected, queue.dequeue());
					int t929_n = t928_l.length;
					for (int t930_i = 0; t930_i < t929_n; t930_i++) {
						String neighbor = t928_l[t930_i];
						{
							if (visited.add(neighbor)) {
								queue.enqueue(neighbor);
								component.add(neighbor);
							}
						}
					}
				}
				sources.add(component.where((String id) => !hasIncoming.contains(id)).toList());
			}
		}
		return sources;
	}

	Map<String, double> findPositions(Map<String, List<FcoseLayoutAdjacent>> graph, List<List<String>> componentSources, double Function(String) coordinate, Map<String, double> dummyPositionsHorizontalOrVertical, Map<String, int> nodeIndexes) {
		double before(String id) {
			Float64List p = Float64List(1);
			return nodeIndexes.containsKey(id) ? coordinate(id) : ((dictionaryTryGetValue<String, double>(dummyPositionsHorizontalOrVertical, id, p, 0.0)) ? p[0] : double.nan);
		}
		Map<String, int> inDegrees = <String, int>{};
		for (final String key in graph.keys) {
			{
				inDegrees[key] = 0;
			}
		}
		for (final List<FcoseLayoutAdjacent> adjacents in graph.values) {
			{
				List<FcoseLayoutAdjacent> t931_l = adjacents;
				int t932_n = t931_l.length;
				for (int t933_i = 0; t933_i < t932_n; t933_i++) {
					FcoseLayoutAdjacent adjacent = t931_l[t933_i];
					{
						inDegrees[adjacent.id] = (dictionaryGet<String, int>(inDegrees, adjacent.id)) + 1;
					}
				}
			}
		}
		Map<String, double> positionMap = <String, double>{};
		double positionFn(String id) {
			Float64List p = Float64List(1);
			return (dictionaryTryGetValue<String, double>(positionMap, id, p, 0.0)) ? p[0] : double.nan;
		}
		Map<String, FcoseLayoutOrderedSet> pastMap = <String, FcoseLayoutOrderedSet>{};
		Queue<String> queue = Queue<String>();
		for (final MapEntry(key: key, value: degree) in inDegrees.entries) {
			{
				if (degree == 0) {
					queue.enqueue(key);
				} else {
					positionMap[key] = double.negativeInfinity;
				}
				FcoseLayoutOrderedSet past = FcoseLayoutOrderedSet();
				past.add(key);
				pastMap[key] = past;
			}
		}
		List<List<String>> t935_l = componentSources;
		int t936_n = t935_l.length;
		for (int t937_i = 0; t937_i < t936_n; t937_i++) {
			List<String> component = t935_l[t937_i];
			{
				double position = 0.0;
				List<String> t938_l = component;
				int t939_n = t938_l.length;
				for (int t940_i = 0; t940_i < t939_n; t940_i++) {
					String id = t938_l[t940_i];
					{
						position += before(id);
					}
				}
				position /= component.length.toDouble();
				List<String> t941_l = component;
				int t942_n = t941_l.length;
				for (int t943_i = 0; t943_i < t942_n; t943_i++) {
					String id = t941_l[t943_i];
					{
						positionMap[id] = position;
					}
				}
			}
		}
		while (queue.count > 0) {
			this._check.tick();
			String current = queue.dequeue();
			List<FcoseLayoutAdjacent> t944_l = dictionaryGet<String, List<FcoseLayoutAdjacent>>(graph, current);
			int t945_n = t944_l.length;
			for (int t946_i = 0; t946_i < t945_n; t946_i++) {
				FcoseLayoutAdjacent neighbor = t944_l[t946_i];
				{
					if (positionFn(neighbor.id) < (positionFn(current) + neighbor.gap)) {
						positionMap[neighbor.id] = positionFn(current) + neighbor.gap;
					}
					inDegrees[neighbor.id] = (dictionaryGet<String, int>(inDegrees, neighbor.id)) - 1;
					if ((dictionaryGet<String, int>(inDegrees, neighbor.id)) == 0) {
						queue.enqueue(neighbor.id);
					}
					FcoseLayoutOrderedSet union = FcoseLayoutOrderedSet();
					List<String> t947_l = (dictionaryGet<String, FcoseLayoutOrderedSet>(pastMap, current)).items;
					int t948_n = t947_l.length;
					for (int t949_i = 0; t949_i < t948_n; t949_i++) {
						String id = t947_l[t949_i];
						{
							union.add(id);
						}
					}
					List<String> t950_l = (dictionaryGet<String, FcoseLayoutOrderedSet>(pastMap, neighbor.id)).items;
					int t951_n = t950_l.length;
					for (int t952_i = 0; t952_i < t951_n; t952_i++) {
						String id = t950_l[t952_i];
						{
							union.add(id);
						}
					}
					pastMap[neighbor.id] = union;
				}
			}
		}
		List<FcoseLayoutOrderedSet> components = <FcoseLayoutOrderedSet>[];
		for (final MapEntry(key: key, value: past) in pastMap.entries) {
			{
				if ((dictionaryGet<String, List<FcoseLayoutAdjacent>>(graph, key)).length != 0) {
					continue;
				}
				int existAt = -1;
				for (int i = 0; i < components.length; i++) {
					if (components[i].contains(past.items[0])) {
						existAt = i;
					}
				}
				if (existAt < 0) {
					FcoseLayoutOrderedSet component = FcoseLayoutOrderedSet();
					List<String> t953_l = past.items;
					int t954_n = t953_l.length;
					for (int t955_i = 0; t955_i < t954_n; t955_i++) {
						String id = t953_l[t955_i];
						{
							component.add(id);
						}
					}
					components.add(component);
				} else {
					List<String> t956_l = past.items;
					int t957_n = t956_l.length;
					for (int t958_i = 0; t958_i < t957_n; t958_i++) {
						String id = t956_l[t958_i];
						{
							components[existAt].add(id);
						}
					}
				}
			}
		}
		List<FcoseLayoutOrderedSet> t960_l = components;
		int t961_n = t960_l.length;
		for (int t962_i = 0; t962_i < t961_n; t962_i++) {
			FcoseLayoutOrderedSet component = t960_l[t962_i];
			{
				double minBefore = double.infinity;
				double minAfter = double.infinity;
				double maxBefore = double.negativeInfinity;
				double maxAfter = double.negativeInfinity;
				List<String> t963_l = component.items;
				int t964_n = t963_l.length;
				for (int t965_i = 0; t965_i < t964_n; t965_i++) {
					String id = t963_l[t965_i];
					{
						double posBefore = before(id);
						double posAfter = positionFn(id);
						if (posBefore < minBefore) {
							minBefore = posBefore;
						}
						if (posBefore > maxBefore) {
							maxBefore = posBefore;
						}
						if (posAfter < minAfter) {
							minAfter = posAfter;
						}
						if (posAfter > maxAfter) {
							maxAfter = posAfter;
						}
					}
				}
				double diff = ((minBefore + maxBefore) / 2.0) - ((minAfter + maxAfter) / 2.0);
				List<String> t966_l = component.items;
				int t967_n = t966_l.length;
				for (int t968_i = 0; t968_i < t967_n; t968_i++) {
					String id = t966_l[t968_i];
					{
						positionMap[id] = positionFn(id) + diff;
					}
				}
			}
		}
		return positionMap;
	}

	void transform(FcoseLayoutHandledConstraints constraints, List<double> xCoords, List<double> yCoords, Map<String, int> nodeIndexes) {
		List<Float64List> target = <Float64List>[];
		List<Float64List> source = <Float64List>[];
		bool standardTransformation = false;
		List<List<String>>? vertical = null;
		if ((vertical = constraints.vertical) != null) {
			List<List<String>> t970_l = vertical!;
			int t971_n = t970_l.length;
			for (int t972_i = 0; t972_i < t971_n; t972_i++) {
				List<String> ids = t970_l[t972_i];
				{
					double xPos = FcoseLayout.average(FcoseLayout.distinct(ids).items, xCoords, nodeIndexes);
					List<String> t973_l = ids;
					int t974_n = t973_l.length;
					for (int t975_i = 0; t975_i < t974_n; t975_i++) {
						String id = t973_l[t975_i];
						{
							int index = dictionaryGet<String, int>(nodeIndexes, id);
							target.add(Float64List.fromList([xPos, yCoords[index]]));
							source.add(Float64List.fromList([xCoords[index], yCoords[index]]));
						}
					}
				}
			}
			standardTransformation = true;
		}
		List<List<String>>? horizontal = null;
		if ((horizontal = constraints.horizontal) != null) {
			List<List<String>> t977_l = horizontal!;
			int t978_n = t977_l.length;
			for (int t979_i = 0; t979_i < t978_n; t979_i++) {
				List<String> ids = t977_l[t979_i];
				{
					double yPos = FcoseLayout.average(FcoseLayout.distinct(ids).items, yCoords, nodeIndexes);
					List<String> t980_l = ids;
					int t981_n = t980_l.length;
					for (int t982_i = 0; t982_i < t981_n; t982_i++) {
						String id = t980_l[t982_i];
						{
							int index = dictionaryGet<String, int>(nodeIndexes, id);
							target.add(Float64List.fromList([xCoords[index], yPos]));
							source.add(Float64List.fromList([xCoords[index], yCoords[index]]));
						}
					}
				}
			}
			standardTransformation = true;
		}
		if (!standardTransformation) {
			return;
		}
		List<Float64List?> targetTranspose = FcoseMatrix.transpose(List<Float64List?>.of(<Float64List?>[...target], growable: false));
		List<Float64List?> sourceTranspose = FcoseMatrix.transpose(List<Float64List?>.of(<Float64List?>[...source], growable: false));
		for (int i = 0; i < targetTranspose.length; i++) {
			targetTranspose[i] = FcoseMatrix.multGamma(targetTranspose[i]!);
			sourceTranspose[i] = FcoseMatrix.multGamma(sourceTranspose[i]!);
		}
		List<Float64List?> temp = FcoseMatrix.multMat(targetTranspose, FcoseMatrix.transpose(sourceTranspose));
		FcoseSvdResult svd = FcoseSvd.decompose(temp, this._check);
		List<Float64List?> transformation = FcoseMatrix.multMat(svd.v, FcoseMatrix.transpose(svd.u));
		Float64List column0 = Float64List.fromList([transformation[0]![0], transformation[1]![0]]);
		Float64List column1 = Float64List.fromList([transformation[0]![1], transformation[1]![1]]);
		for (int i = 0; i < nodeIndexes.length; i++) {
			Float64List point = Float64List.fromList([xCoords[i], yCoords[i]]);
			xCoords[i] = FcoseMatrix.dotProduct(point, column0);
			yCoords[i] = FcoseMatrix.dotProduct(point, column1);
		}
		List<FcoseRelativeConstraint?>? relative = null;
		if ((relative = constraints.relative) != null) {
			FcoseLayout.reflect(relative!, xCoords, yCoords, nodeIndexes);
		}
	}

	static void reflect(List<FcoseRelativeConstraint?> relative, List<double> xCoords, List<double> yCoords, Map<String, int> nodeIndexes) {
		int reflectOnY = 0;
		int notReflectOnY = 0;
		int reflectOnX = 0;
		int notReflectOnX = 0;
		List<FcoseRelativeConstraint?> t984_a = relative;
		int t985_o = 0;
		int t986_n = relative.length;
		for (int t987_i = 0; t987_i < t986_n; t987_i++) {
			FcoseRelativeConstraint c = t984_a[t985_o + t987_i]!;
			{
				List<double> coords = c.horizontal ? xCoords : yCoords;
				bool wrongWay = (coords[dictionaryGet<String, int>(nodeIndexes, c.first)] - coords[dictionaryGet<String, int>(nodeIndexes, c.second)]) >= 0.0;
				if (c.horizontal) {
					if (wrongWay) {
						reflectOnY++;
					} else {
						notReflectOnY++;
					}
				} else {
					if (wrongWay) {
						reflectOnX++;
					} else {
						notReflectOnX++;
					}
				}
			}
		}
		bool flipX = reflectOnY > notReflectOnY;
		bool flipY = reflectOnX > notReflectOnX;
		for (int i = 0; i < nodeIndexes.length; i++) {
			if (flipX) {
				xCoords[i] = (-1.0) * xCoords[i];
			}
			if (flipY) {
				yCoords[i] = (-1.0) * yCoords[i];
			}
		}
	}

	void initConstraintVariables(FcoseLayoutHandledConstraints constraints) {
		List<FcoseRelativeConstraint?>? relative = null;
		if ((relative = constraints.relative) == null) {
			return;
		}
		Map<String, String> nodeToDummyVertical = <String, String>{};
		Map<String, String> nodeToDummyHorizontal = <String, String>{};
		FcoseLayout.dummies(constraints.vertical, nodeToDummyVertical, constraints.dummyToNodeVertical);
		FcoseLayout.dummies(constraints.horizontal, nodeToDummyHorizontal, constraints.dummyToNodeHorizontal);
		List<FcoseRelativeConstraint?> t989_a = relative!;
		int t990_o = 0;
		int t991_n = relative!.length;
		for (int t992_i = 0; t992_i < t991_n; t992_i++) {
			FcoseRelativeConstraint c = t989_a[t990_o + t992_i]!;
			{
				(Map<String, String>, Map<String, List<String>>, List<String>, Map<String, List<(bool, String, double)>>, Map<String, double>, bool) t993_t = c.horizontal ? (nodeToDummyVertical, constraints.dummyToNodeVertical, constraints.nodesInRelativeHorizontal, constraints.relativeHorizontal, constraints.tempPositionHorizontal, true) : (nodeToDummyHorizontal, constraints.dummyToNodeHorizontal, constraints.nodesInRelativeVertical, constraints.relativeVertical, constraints.tempPositionVertical, false);
				Map<String, String>? toDummy = t993_t.$1;
				Map<String, List<String>>? dummyToNode = t993_t.$2;
				List<String>? nodes = t993_t.$3;
				Map<String, List<(bool, String, double)>>? map = t993_t.$4;
				Map<String, double>? temp = t993_t.$5;
				bool horizontal = t993_t.$6;
				List<String?> firstDummy = List<String?>.filled(1, null);
				String first = (dictionaryTryGetValue<String, String>(toDummy!, c.first, firstDummy, null)) ? firstDummy[0]! : c.first;
				List<String?> secondDummy = List<String?>.filled(1, null);
				String second = (dictionaryTryGetValue<String, String>(toDummy!, c.second, secondDummy, null)) ? secondDummy[0]! : c.second;
				List<String?> t994_a = <String?>[first, second];
				int t995_o = 0;
				int t996_n = 2;
				for (int t997_i = 0; t997_i < t996_n; t997_i++) {
					String id = t994_a[t995_o + t997_i]!;
					{
						if (map!.containsKey(id)) {
							continue;
						}
						nodes!.add(id);
						map![id] = <(bool, String, double)>[];
						List<List<String>?> members = List<List<String>?>.filled(1, null);
						CoseNode node = dictionaryGet<String, CoseNode>(constraints.idToNode, (dictionaryTryGetValue<String, List<String>>(dummyToNode!, id, members, null)) ? members[0]![0] : id);
						temp![id] = horizontal ? node.centerX : node.centerY;
					}
				}
				(dictionaryGet<String, List<(bool, String, double)>>(map!, first)).add((true, second, c.gap));
				(dictionaryGet<String, List<(bool, String, double)>>(map!, second)).add((false, first, c.gap));
			}
		}
	}

	static void dummies(List<List<String>>? alignments, Map<String, String> nodeToDummy, Map<String, List<String>> dummyToNode) {
		if (alignments == null) {
			return;
		}
		for (int i = 0; i < alignments!.length; i++) {
			String dummy = "dummy${i}";
			List<String> nodes = <String>[];
			dummyToNode[dummy] = nodes;
			List<String> t998_l = alignments![i];
			int t999_n = t998_l.length;
			for (int t1000_i = 0; t1000_i < t999_n; t1000_i++) {
				String id = t998_l[t1000_i];
				{
					nodeToDummy[id] = dummy;
					nodes.add(id);
				}
			}
		}
	}

	void updateDisplacements(FcoseLayoutHandledConstraints constraints) {
		List<List<String>>? vertical = null;
		if ((vertical = constraints.vertical) != null) {
			List<List<String>> t1002_l = vertical!;
			int t1003_n = t1002_l.length;
			for (int t1004_i = 0; t1004_i < t1003_n; t1004_i++) {
				List<String> ids = t1002_l[t1004_i];
				{
					double total = 0.0;
					List<String> t1005_l = ids;
					int t1006_n = t1005_l.length;
					for (int t1007_i = 0; t1007_i < t1006_n; t1007_i++) {
						String id = t1005_l[t1007_i];
						{
							total += (dictionaryGet<String, CoseNode>(constraints.idToNode, id)).DisplacementX;
						}
					}
					double average = total / (ids.length.toDouble());
					List<String> t1008_l = ids;
					int t1009_n = t1008_l.length;
					for (int t1010_i = 0; t1010_i < t1009_n; t1010_i++) {
						String id = t1008_l[t1010_i];
						{
							(dictionaryGet<String, CoseNode>(constraints.idToNode, id)).DisplacementX = average;
						}
					}
				}
			}
		}
		List<List<String>>? horizontal = null;
		if ((horizontal = constraints.horizontal) != null) {
			List<List<String>> t1012_l = horizontal!;
			int t1013_n = t1012_l.length;
			for (int t1014_i = 0; t1014_i < t1013_n; t1014_i++) {
				List<String> ids = t1012_l[t1014_i];
				{
					double total = 0.0;
					List<String> t1015_l = ids;
					int t1016_n = t1015_l.length;
					for (int t1017_i = 0; t1017_i < t1016_n; t1017_i++) {
						String id = t1015_l[t1017_i];
						{
							total += (dictionaryGet<String, CoseNode>(constraints.idToNode, id)).DisplacementY;
						}
					}
					double average = total / (ids.length.toDouble());
					List<String> t1018_l = ids;
					int t1019_n = t1018_l.length;
					for (int t1020_i = 0; t1020_i < t1019_n; t1020_i++) {
						String id = t1018_l[t1020_i];
						{
							(dictionaryGet<String, CoseNode>(constraints.idToNode, id)).DisplacementY = average;
						}
					}
				}
			}
		}
		if (constraints.relative == null) {
			return;
		}
		if ((this._totalIterations.remainder(10)) == 0) {
			this.shuffle(constraints.nodesInRelativeHorizontal);
			this.shuffle(constraints.nodesInRelativeVertical);
		}
		FcoseLayout.relax(constraints, constraints.nodesInRelativeHorizontal, constraints.dummyToNodeVertical, constraints.relativeHorizontal, constraints.tempPositionHorizontal, true);
		FcoseLayout.relax(constraints, constraints.nodesInRelativeVertical, constraints.dummyToNodeHorizontal, constraints.relativeVertical, constraints.tempPositionVertical, false);
	}

	static void relax(FcoseLayoutHandledConstraints constraints, List<String> nodes, Map<String, List<String>> dummyToNode, Map<String, List<(bool, String, double)>> map, Map<String, double> temp, bool horizontal) {
		List<String> t1021_l = nodes;
		int t1022_n = t1021_l.length;
		for (int t1023_i = 0; t1023_i < t1022_n; t1023_i++) {
			String nodeId = t1021_l[t1023_i];
			{
				List<String>? members = dummyToNode[nodeId];
				CoseNode first = dictionaryGet<String, CoseNode>(constraints.idToNode, (members != null) ? members![0] : nodeId);
				double displacement = horizontal ? first.DisplacementX : first.DisplacementY;
				void set(CoseNode node) {
					if (horizontal) {
						node.DisplacementX = displacement;
					} else {
						node.DisplacementY = displacement;
					}
				}
				List<(bool, String, double)> t1024_l = dictionaryGet<String, List<(bool, String, double)>>(map, nodeId);
				int t1025_n = t1024_l.length;
				for (int t1026_i = 0; t1026_i < t1025_n; t1026_i++) {
					(bool, String, double) t1027_e = t1024_l[t1026_i];
					bool after = t1027_e.$1;
					String other = t1027_e.$2;
					double gap = t1027_e.$3;
					{
						if (after) {
							double diff = ((dictionaryGet<String, double>(temp, other!)) - (dictionaryGet<String, double>(temp, nodeId))) - displacement;
							if (diff < gap) {
								displacement -= gap - diff;
							}
						} else {
							double diff = ((dictionaryGet<String, double>(temp, nodeId)) - (dictionaryGet<String, double>(temp, other!))) + displacement;
							if (diff < gap) {
								displacement += gap - diff;
							}
						}
					}
				}
				temp[nodeId] = (dictionaryGet<String, double>(temp, nodeId)) + displacement;
				if (members != null) {
					List<String> t1028_l = members!;
					int t1029_n = t1028_l.length;
					for (int t1030_i = 0; t1030_i < t1029_n; t1030_i++) {
						String id = t1028_l[t1030_i];
						{
							set(dictionaryGet<String, CoseNode>(constraints.idToNode, id));
						}
					}
				} else {
					set(dictionaryGet<String, CoseNode>(constraints.idToNode, nodeId));
				}
			}
		}
	}

	void shuffle(List<String> list) {
		for (int i = list.length - 1; (i.toDouble()) >= ((2.0 * (list.length.toDouble())) / 3.0); i--) {
			int j = (this._random() * ((i + 1).toDouble())).floorToDouble().toInt();
			String t1031_d = list[j];
			String t1032_d = list[i];
			list[i] = t1031_d;
			list[j] = t1032_d;
		}
	}

	static (double, double) mermaidEdge(String? sourceParent, String? targetParent, double iconSize, double idealEdgeLengthMultiplier, double edgeElasticity) {
		return (sourceParent == targetParent) ? (idealEdgeLengthMultiplier * iconSize, edgeElasticity) : (0.5 * iconSize, 0.001);
	}

	static List<FcoseCenter?> run(FcoseGraph graph, FcoseConstraints constraints, FcoseLayoutOptions options, double Function() random, double centerX, double centerY, LayoutCheck? check) {
		if (graph == null) {
			throw ArgumentError("ArgumentNullException: graph");
		}
		if (constraints == null) {
			throw ArgumentError("ArgumentNullException: constraints");
		}
		if (options == null) {
			throw ArgumentError("ArgumentNullException: options");
		}
		if (random == null) {
			throw ArgumentError("ArgumentNullException: random");
		}
		FcoseLayout.checkIds(graph, constraints);
		if (graph.count == 0) {
			return <FcoseCenter?>[];
		}
		check = check ?? LayoutCheck.none;
		FcoseSpectralResult? spectral = options.randomize ? FcoseSpectral.run(graph, FcoseSpectralOptions.mermaid(options.nodeSeparation), random, check!) : null;
		FcoseLayout layout = FcoseLayout(graph, options, random, check!);
		layout.addNodes(spectral);
		layout.addEdges();
		layout.runLayout(constraints);
		layout.relocate(centerX, centerY);
		List<FcoseCenter?> centers = List<FcoseCenter?>.filled(graph.count, null);
		for (int i = 0; i < graph.count; i++) {
			centers[i] = FcoseCenter.ofDoubleDouble(layout._nodes[i]!.centerX, layout._nodes[i]!.centerY);
		}
		return centers;
	}

	static void checkIds(FcoseGraph graph, FcoseConstraints constraints) {
		void leaf(String id) {
			Int32List index = Int32List(1);
			if ((!(dictionaryTryGetValue<String, int>(graph.indexOf, id, index, 0))) || graph.isParent(index[0])) {
				throw ArgumentError("ArgumentException");
			}
		}
		List<List<String>> t1034_l = constraints.vertical;
		int t1035_n = t1034_l.length;
		for (int t1036_i = 0; t1036_i < t1035_n; t1036_i++) {
			List<String> ids = t1034_l[t1036_i];
			{
				List<String> t1037_l = ids;
				int t1038_n = t1037_l.length;
				for (int t1039_i = 0; t1039_i < t1038_n; t1039_i++) {
					String id = t1037_l[t1039_i];
					{
						leaf(id);
					}
				}
			}
		}
		List<List<String>> t1040_l = constraints.horizontal;
		int t1041_n = t1040_l.length;
		for (int t1042_i = 0; t1042_i < t1041_n; t1042_i++) {
			List<String> ids = t1040_l[t1042_i];
			{
				List<String> t1043_l = ids;
				int t1044_n = t1043_l.length;
				for (int t1045_i = 0; t1045_i < t1044_n; t1045_i++) {
					String id = t1043_l[t1045_i];
					{
						leaf(id);
					}
				}
			}
		}
		List<FcoseRelativeConstraint> t1046_l = constraints.relative;
		int t1047_n = t1046_l.length;
		for (int t1048_i = 0; t1048_i < t1047_n; t1048_i++) {
			FcoseRelativeConstraint relative = t1046_l[t1048_i];
			{
				leaf(relative.first);
				leaf(relative.second);
			}
		}
	}

	void addNodes(FcoseSpectralResult? spectral) {
		Map<String, int>? spectralIndex = null;
		if (spectral != null) {
			spectralIndex = <String, int>{};
			for (int i = 0; i < spectral!.ids.length; i++) {
				spectralIndex![spectral!.ids[i]] = i;
			}
		}
		List<int> roots = <int>[];
		for (int i = 0; i < this._graph.count; i++) {
			if (this._graph.parents[i] < 0) {
				roots.add(i);
			}
		}
		this.addChildren(this._graphManager.root, roots, spectral, spectralIndex);
	}

	void addChildren(CoseGraph parent, List<int> children, FcoseSpectralResult? spectral, Map<String, int>? spectralIndex) {
		List<int> t1049_l = children;
		int t1050_n = t1049_l.length;
		for (int t1051_i = 0; t1051_i < t1050_n; t1051_i++) {
			int index = t1049_l[t1051_i];
			{
				FcoseNode input = this._graph.nodes[index];
				double width = input.outerWidth;
				double height = input.height;
				double x;
				double y;
				if ((spectral != null) && (!this._graph.isParent(index))) {
					int at = dictionaryGet<String, int>(spectralIndex!, input.id);
					x = spectral!.x[at] - (width / 2.0);
					y = spectral!.y[at] - (height / 2.0);
				} else {
					x = input.x - (width / 2.0);
					y = input.y - (height / 2.0);
				}
				CoseNode node = CoseNode(index, null);
				node.X = x.isNaN ? 0.0 : x;
				node.Y = y.isNaN ? 0.0 : y;
				node.Width = width;
				node.Height = height;
				node.paddingLeft = input.padding;
				this._nodes[index] = parent.addCoseNode(node);
				if (this._graph.isParent(index)) {
					CoseGraph child = CoseGraph(this._graphManager, node);
					this._graphManager.graphs.add(child);
					node.child = child;
					this.addChildren(child, this._graph.children(index), spectral, spectralIndex);
				}
			}
		}
	}

	void addEdges() {
		double idealLengthTotal = 0.0;
		int edgeCount = 0;
		for (int e = 0; e < this._graph.edges.length; e++) {
			CoseNode? source = this._nodes[this._graph.sources[e]];
			CoseNode? target = this._nodes[this._graph.targets[e]];
			if ((source! == target!) || (source!.edgesBetween(target!).length != 0)) {
				continue;
			}
			FcoseEdge input = this._graph.edges[e];
			CoseEdge edge = this._graphManager.add(CoseEdge(source!, target!), source!, target!);
			edge.idealLength = input.idealLength;
			edge.edgeElasticity = input.elasticity;
			idealLengthTotal += edge.idealLength;
			edgeCount++;
		}
		this._defaultEdgeLength = (edgeCount > 0) ? (idealLengthTotal / (edgeCount.toDouble())) : 50.0;
		this._minRepulsionDist = this._defaultEdgeLength / 10.0;
	}

	void runLayout(FcoseConstraints constraints) {
		this._idealEdgeLength = (this._defaultEdgeLength < 10.0) ? 10.0 : this._defaultEdgeLength;
		this._totalIterations = 0;
		this._graphManager.removeInvalidEdges();
		List<CoseNode> nodesWithGravity = <CoseNode>[];
		List<CoseGraph> t1052_l = this._graphManager.graphs;
		int t1053_n = t1052_l.length;
		for (int t1054_i = 0; t1054_i < t1053_n; t1054_i++) {
			CoseGraph graph = t1052_l[t1054_i];
			{
				graph.updateConnected();
				if (!graph.isConnected) {
					listAddRange(nodesWithGravity, graph.nodes);
				}
			}
		}
		this._graphManager.setAllNodesToApplyGravitation(nodesWithGravity);
		List<CoseNode> t1055_l = this._graphManager.allNodes();
		int t1056_n = t1055_l.length;
		for (int t1057_i = 0; t1057_i < t1056_n; t1057_i++) {
			CoseNode node = t1055_l[t1057_i];
			{
				node.NoOfChildren = node.countChildren();
			}
		}
		this._graphManager.calcLowestCommonAncestors();
		this._graphManager.calcInclusionTreeDepths(this._graphManager.root, 1);
		this._graphManager.root.calcEstimatedSize();
		this.calcIdealEdgeLengths();
		FcoseLayoutHandledConstraints handled = FcoseLayoutHandledConstraints(constraints, this);
		this.handleConstraints(handled);
		this.initConstraintVariables(handled);
		this.initSpringEmbedder();
		while (!this.tick(handled)) {
		}
		this._graphManager.updateBounds();
	}

	void calcIdealEdgeLengths() {
		List<CoseEdge> t1058_l = this._graphManager.allEdges();
		int t1059_n = t1058_l.length;
		for (int t1060_i = 0; t1060_i < t1059_n; t1060_i++) {
			CoseEdge edge = t1058_l[t1060_i];
			{
				double originalIdealLength = edge.idealLength;
				if (!edge.isInterGraph) {
					continue;
				}
				double sizeOfSourceInLca = edge.sourceInLca!.estimatedSize;
				double sizeOfTargetInLca = edge.targetInLca!.estimatedSize;
				edge.idealLength += (sizeOfSourceInLca + sizeOfTargetInLca) - 80.0;
				int lcaDepth = edge.lca!.inclusionTreeDepth();
				edge.idealLength += (originalIdealLength * 0.1) * (((edge.source.inclusionTreeDepth + edge.target.inclusionTreeDepth) - (2 * lcaDepth)).toDouble());
			}
		}
	}

	void initSpringEmbedder() {
		double s = this._graphManager.allNodes().length.toDouble();
		if (s > 1000.0) {
			this._coolingFactor = math.max(this._coolingFactor * 0.33, this._coolingFactor - ((((s - 1000.0) / 4000.0) * this._coolingFactor) * 0.6699999999999999));
		}
		this._maxNodeDisplacement = 100.0;
		this._maxIterations = math.max(s * 5.0, this._maxIterations);
		double displacementThresholdPerNode = (3.0 * this._defaultEdgeLength) / 100.0;
		this._totalDisplacementThreshold = displacementThresholdPerNode * s;
		this._repulsionRange = 2.0 * this._idealEdgeLength;
		this._coolingCycle = 0;
		this._maxCoolingCycle = this._maxIterations / 100.0;
	}

	bool tick(FcoseLayoutHandledConstraints constraints) {
		this._check.tick();
		this._totalIterations++;
		if ((this._totalIterations.toDouble()) == this._maxIterations) {
			return true;
		}
		if ((this._totalIterations.remainder(100)) == 0) {
			if (this.isConverged()) {
				return true;
			}
			this._coolingCycle++;
			this._coolingFactor = math.max(this._initialCoolingFactor - ((JsMath.pow(this._coolingCycle.toDouble(), JsMath.log(100.0 * (this._initialCoolingFactor - 0.04)) / JsMath.log(this._maxCoolingCycle)) / 100.0) * 1.0), 0.04);
		}
		this._totalDisplacement = 0.0;
		this._graphManager.updateBounds();
		this.calcSpringForces();
		this.calcRepulsionForces();
		this.calcGravitationalForces();
		this.moveNodes(constraints);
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
		List<CoseEdge> t1061_l = this._graphManager.allEdges();
		int t1062_n = t1061_l.length;
		for (int t1063_i = 0; t1063_i < t1062_n; t1063_i++) {
			CoseEdge edge = t1061_l[t1063_i];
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
				double springForce = edge.edgeElasticity * (length - edge.idealLength);
				double springForceX = springForce * (edge.lengthX / length);
				double springForceY = springForce * (edge.lengthY / length);
				source.SpringForceX += springForceX;
				source.SpringForceY += springForceY;
				target.SpringForceX -= springForceX;
				target.SpringForceY -= springForceY;
			}
		}
	}

	void calcRepulsionForces() {
		bool update = (this._totalIterations.remainder(10)) == 1;
		if (update) {
			this.updateGrid();
		}
		List<CoseNode> nodes = this._graphManager.allNodes();
		List<CoseNode> t1064_l = nodes;
		int t1065_n = t1064_l.length;
		for (int t1066_i = 0; t1066_i < t1065_n; t1066_i++) {
			CoseNode nodeA = t1064_l[t1066_i];
			{
				this._check.tick();
				if (update) {
					this.updateSurrounding(nodeA, nodes);
				}
				for (int k = 0; k < nodeA.SurroundingCount; k++) {
					this.calcRepulsionForce(nodeA, nodeA.Surrounding[k]!);
				}
			}
		}
	}

	void updateSurrounding(CoseNode nodeA, List<CoseNode> nodes) {
		nodeA.SurroundingCount = 0;
		int a = nodeA.index;
		double left = this._startX[a] - 1.0;
		double right = this._finishX[a] + 1.0;
		double top = this._startY[a] - 1.0;
		double bottom = this._finishY[a] + 1.0;
		if (!((left <= right) && (top <= bottom))) {
			return;
		}
		int count = 0;
		bool sorted = true;
		int order = this._order[a];
		int lastSibling = this._lastSibling[a];
		if ((((right - left) + 1.0) * ((bottom - top) + 1.0)) > ((lastSibling - order).toDouble())) {
			for (int k = order + 1; k <= lastSibling; k++) {
				CoseNode nodeB = nodes[k];
				(double, double)? t1067_p = null;
				if ((this._inGrid[nodeB.index] && ((t1067_p = this.firstCell(nodeB, left, right, top, bottom)) != null)) && this.withinRange(nodeA, nodeB)) {
					count = this.add(count, FcoseLayoutCandidate.ofDoubleDoubleIntCoseNode(t1067_p!.$1, t1067_p!.$2, k, nodeB));
				}
			}
			sorted = false;
		} else {
			this._seen.clear();
			for (double i = left; i <= right; i++) {
				for (double j = top; j <= bottom; j++) {
					List<List<CoseNode>?> cell = List<List<CoseNode>?>.filled(1, null);
					if (((((i < 0.0) || (j < 0.0)) || (i >= this._gridColumns)) || (j >= this._gridRows)) || (!(dictionaryTryGetValue<(double, double), List<CoseNode>>(this._cells, (i, j), cell, null)))) {
						continue;
					}
					List<CoseNode> t1068_l = cell[0]!;
					int t1069_n = t1068_l.length;
					for (int t1070_i = 0; t1070_i < t1069_n; t1070_i++) {
						CoseNode nodeB = t1068_l[t1070_i];
						{
							if ((((nodeA.owner == nodeB.owner) && (this._order[nodeB.index] > order)) && (!this._seen.contains(nodeB))) && this.withinRange(nodeA, nodeB)) {
								this._seen.add(nodeB);
								count = this.add(count, FcoseLayoutCandidate.ofDoubleDoubleIntCoseNode(i, j, this._order[nodeB.index], nodeB));
							}
						}
					}
				}
			}
			List<CoseNode> t1071_l = this._wideNodes;
			int t1072_n = t1071_l.length;
			for (int t1073_i = 0; t1073_i < t1072_n; t1073_i++) {
				CoseNode nodeB = t1071_l[t1073_i];
				{
					(double, double)? t1074_p = null;
					if ((((nodeA.owner == nodeB.owner) && (this._order[nodeB.index] > order)) && ((t1074_p = this.firstCell(nodeB, left, right, top, bottom)) != null)) && this.withinRange(nodeA, nodeB)) {
						count = this.add(count, FcoseLayoutCandidate.ofDoubleDoubleIntCoseNode(t1074_p!.$1, t1074_p!.$2, this._order[nodeB.index], nodeB));
						sorted = false;
					}
				}
			}
		}
		if (!sorted) {
			ArraySort.sortTSpanComparison<FcoseLayoutCandidate>(this._candidates, 0, count, (FcoseLayoutCandidate t1075_a, FcoseLayoutCandidate t1076_b) => FcoseLayoutCandidateOrder.Instance.compare(t1075_a, t1076_b));
		}
		for (int k = 0; k < count; k++) {
			nodeA.addSurrounding(this._candidates[k]!.node);
		}
	}

	int add(int count, FcoseLayoutCandidate candidate) {
		if (count == this._candidates.length) {
			int t1077_b = count * 2;
			if (t1077_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._candidates.length != t1077_b) {
				List<FcoseLayoutCandidate?> t1078_resized = List<FcoseLayoutCandidate?>.filled(t1077_b, null);
				t1078_resized.setRange(0, (t1077_b < this._candidates.length) ? t1077_b : this._candidates.length, this._candidates, 0);
				this._candidates = t1078_resized;
			}
		}
		this._candidates[count] = candidate;
		return count + 1;
	}

	(double, double)? firstCell(CoseNode node, double left, double right, double top, double bottom) {
		int b = node.index;
		double column = math.max(left, this._startX[b]);
		double row = math.max(top, this._startY[b]);
		return ((column <= math.min(right, this._finishX[b])) && (row <= math.min(bottom, this._finishY[b]))) ? (column, row) : null;
	}

	bool withinRange(CoseNode nodeA, CoseNode nodeB) {
		double distanceX = (nodeA.centerX - nodeB.centerX).abs() - ((nodeA.Width / 2.0) + (nodeB.Width / 2.0));
		double distanceY = (nodeA.centerY - nodeB.centerY).abs() - ((nodeA.Height / 2.0) + (nodeB.Height / 2.0));
		return (distanceX <= this._repulsionRange) && (distanceY <= this._repulsionRange);
	}

	void calcRepulsionForce(CoseNode nodeA, CoseNode nodeB) {
		double repulsionForceX;
		double repulsionForceY;
		if (CoseGeometry.intersects(nodeA, nodeB)) {
			(double, double) t1079_t = CoseGeometry.separationAmountCoseNodeCoseNodeDouble(nodeA, nodeB, this._defaultEdgeLength / 2.0);
			double overlapX = t1079_t.$1;
			double overlapY = t1079_t.$2;
			repulsionForceX = 2.0 * overlapX;
			repulsionForceY = 2.0 * overlapY;
			double childrenConstant = (nodeA.NoOfChildren * nodeB.NoOfChildren) / (nodeA.NoOfChildren + nodeB.NoOfChildren);
			nodeA.RepulsionForceX -= childrenConstant * repulsionForceX;
			nodeA.RepulsionForceY -= childrenConstant * repulsionForceY;
			nodeB.RepulsionForceX += childrenConstant * repulsionForceX;
			nodeB.RepulsionForceY += childrenConstant * repulsionForceY;
			return;
		}
		Float64List clip_a = this._clip;
		int clip_o = 0;
		int clip_n = this._clip.length;
		CoseGeometry.intersectionCoseNodeCoseNodeDoubleSpan(nodeA, nodeB, clip_a, clip_o, clip_n);
		double distanceX = clip_a[clip_o + 2] - clip_a[clip_o];
		double distanceY = clip_a[clip_o + 3] - clip_a[clip_o + 1];
		if (distanceX.abs() < this._minRepulsionDist) {
			distanceX = CoseGeometry.sign(distanceX) * this._minRepulsionDist;
		}
		if (distanceY.abs() < this._minRepulsionDist) {
			distanceY = CoseGeometry.sign(distanceY) * this._minRepulsionDist;
		}
		double distanceSquared = (distanceX * distanceX) + (distanceY * distanceY);
		double distance = math.sqrt(distanceSquared);
		double repulsionForce = ((((nodeA.nodeRepulsion / 2.0) + (nodeB.nodeRepulsion / 2.0)) * nodeA.NoOfChildren) * nodeB.NoOfChildren) / distanceSquared;
		repulsionForceX = (repulsionForce * distanceX) / distance;
		repulsionForceY = (repulsionForce * distanceY) / distance;
		nodeA.RepulsionForceX -= repulsionForceX;
		nodeA.RepulsionForceY -= repulsionForceY;
		nodeB.RepulsionForceX += repulsionForceX;
		nodeB.RepulsionForceY += repulsionForceY;
	}

	void calcGravitationalForces() {
		List<CoseNode> t1080_l = this._graphManager.allNodesToApplyGravitation!;
		int t1081_n = t1080_l.length;
		for (int t1082_i = 0; t1082_i < t1081_n; t1082_i++) {
			CoseNode node = t1080_l[t1082_i];
			{
				CoseGraph ownerGraph = node.owner!;
				double ownerCenterX = (ownerGraph.right + ownerGraph.left) / 2.0;
				double ownerCenterY = (ownerGraph.top + ownerGraph.bottom) / 2.0;
				double distanceX = node.centerX - ownerCenterX;
				double distanceY = node.centerY - ownerCenterY;
				double absDistanceX = distanceX.abs() + (node.Width / 2.0);
				double absDistanceY = distanceY.abs() + (node.Height / 2.0);
				if (ownerGraph == this._graphManager.root) {
					double estimatedSize = ownerGraph.estimatedSize * 3.8;
					if ((absDistanceX > estimatedSize) || (absDistanceY > estimatedSize)) {
						node.GravitationForceX = (-0.25) * distanceX;
						node.GravitationForceY = (-0.25) * distanceY;
					}
				} else {
					double estimatedSize = ownerGraph.estimatedSize * 1.5;
					if ((absDistanceX > estimatedSize) || (absDistanceY > estimatedSize)) {
						node.GravitationForceX = ((-0.25) * distanceX) * 1.0;
						node.GravitationForceY = ((-0.25) * distanceY) * 1.0;
					}
				}
			}
		}
	}

	void moveNodes(FcoseLayoutHandledConstraints constraints) {
		List<CoseNode> nodes = this._graphManager.allNodes();
		double limit = this._coolingFactor * this._maxNodeDisplacement;
		List<CoseNode> t1083_l = nodes;
		int t1084_n = t1083_l.length;
		for (int t1085_i = 0; t1085_i < t1084_n; t1085_i++) {
			CoseNode node = t1083_l[t1085_i];
			{
				node.DisplacementX += (this._coolingFactor * ((node.SpringForceX + node.RepulsionForceX) + node.GravitationForceX)) / node.NoOfChildren;
				node.DisplacementY += (this._coolingFactor * ((node.SpringForceY + node.RepulsionForceY) + node.GravitationForceY)) / node.NoOfChildren;
				if (node.DisplacementX.abs() > limit) {
					node.DisplacementX = limit * CoseGeometry.sign(node.DisplacementX);
				}
				if (node.DisplacementY.abs() > limit) {
					node.DisplacementY = limit * CoseGeometry.sign(node.DisplacementY);
				}
				CoseGraph? child = null;
				if (((child = node.child) != null) && (child!.nodes.length > 0)) {
					FcoseLayout.propagateDisplacementToChildren(node, node.DisplacementX, node.DisplacementY);
				}
			}
		}
		this.updateDisplacements(constraints);
		List<CoseNode> t1087_l = nodes;
		int t1088_n = t1087_l.length;
		for (int t1089_i = 0; t1089_i < t1088_n; t1089_i++) {
			CoseNode node = t1087_l[t1089_i];
			{
				if ((node.child == null) || (node.child!.nodes.length == 0)) {
					node.moveBy(node.DisplacementX, node.DisplacementY);
					this._totalDisplacement += node.DisplacementX.abs() + node.DisplacementY.abs();
				}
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

	static void propagateDisplacementToChildren(CoseNode node, double dx, double dy) {
		List<CoseNode> t1090_l = node.child!.nodes;
		int t1091_n = t1090_l.length;
		for (int t1092_i = 0; t1092_i < t1091_n; t1092_i++) {
			CoseNode child = t1090_l[t1092_i];
			{
				if (child.child == null) {
					child.DisplacementX += dx;
					child.DisplacementY += dy;
				} else {
					FcoseLayout.propagateDisplacementToChildren(child, dx, dy);
				}
			}
		}
	}

	void updateGrid() {
		CoseGraph root = this._graphManager.root;
		double columns = FcoseLayout.parseInt(((root.right - root.left) / this._repulsionRange).ceilToDouble());
		double rows = FcoseLayout.parseInt(((root.bottom - root.top) / this._repulsionRange).ceilToDouble());
		FcoseLayout.arrayLength(columns);
		if (columns > 0.0) {
			FcoseLayout.arrayLength(rows);
		}
		this._gridColumns = columns;
		this._gridRows = rows;
		for (final List<CoseNode> cell in this._cells.values) {
			{
				cell.clear();
				this._spareCells.push(cell);
			}
		}
		this._cells.clear();
		this._wideNodes.clear();
		List<CoseNode> nodes = this._graphManager.allNodes();
		for (int k = 0; k < nodes.length; k++) {
			this._check.tick();
			CoseNode node = nodes[k];
			this._order[node.index] = k;
			this._inGrid[node.index] = false;
			double startX = FcoseLayout.parseInt(((node.X - root.left) / this._repulsionRange).floorToDouble());
			double finishX = FcoseLayout.parseInt((((node.Width + node.X) - root.left) / this._repulsionRange).floorToDouble());
			double startY = FcoseLayout.parseInt(((node.Y - root.top) / this._repulsionRange).floorToDouble());
			double finishY = FcoseLayout.parseInt((((node.Height + node.Y) - root.top) / this._repulsionRange).floorToDouble());
			if (!((startX <= finishX) && (startY <= finishY))) {
				continue;
			}
			if (((startX < 0.0) || (startX >= columns)) || (startX != startX.floorToDouble())) {
				throw FcoseException("Cannot read properties of undefined (reading '${FcoseLayout.jsString(startY)}')");
			}
			if ((((startY < 0.0) || (startY >= rows)) || (startY != startY.floorToDouble())) || (finishY >= rows)) {
				throw FcoseException("Cannot read properties of undefined (reading 'push')");
			}
			if (finishX >= columns) {
				throw FcoseException("Cannot read properties of undefined (reading '${FcoseLayout.jsString(startY)}')");
			}
			this._inGrid[node.index] = true;
			this._startX[node.index] = startX;
			this._finishX[node.index] = finishX;
			this._startY[node.index] = startY;
			this._finishY[node.index] = finishY;
			if ((((finishX - startX) + 1.0) * ((finishY - startY) + 1.0)) > 64.0) {
				this._wideNodes.add(node);
				continue;
			}
			for (double i = startX; i <= finishX; i++) {
				for (double j = startY; j <= finishY; j++) {
					List<List<CoseNode>?> cell = List<List<CoseNode>?>.filled(1, null);
					if (!(dictionaryTryGetValue<(double, double), List<CoseNode>>(this._cells, (i, j), cell, null))) {
						cell[0] = (this._spareCells.count > 0) ? this._spareCells.pop() : (<CoseNode>[]);
						this._cells[(i, j)] = cell[0]!;
					}
					cell[0]!.add(node);
				}
			}
		}
		for (int k = nodes.length - 1; k >= 0; k--) {
			this._lastSibling[nodes[k].index] = (((k + 1) < nodes.length) && (nodes[k + 1].owner == nodes[k].owner)) ? this._lastSibling[nodes[k + 1].index] : k;
		}
	}

	static double parseInt(double value) {
		if (!value.isFinite) {
			return double.nan;
		}
		if (value.abs() >= 1E+21) {
			int digits_n = 32;
			int digits_o = stack.allocU16(digits_n);
			Uint16List digits_a = stack.u16;
			final digits_ma = digits_a;
			final digits_mo = digits_o;
			try {
				JsNumber.format(value.abs(), digits_a, digits_o, digits_n);
				return (value.sign.toInt() * (digits_a[digits_o] - 48)).toDouble();
			} finally {
				stack.freeU16(digits_ma, digits_mo);
			}
		}
		return (value == 0.0) ? 0.0 : value;
	}

	static void arrayLength(double length) {
		if (!((length >= 0.0) && (length <= 4294967295.0))) {
			throw FcoseException("Invalid array length");
		}
	}

	static String jsString(double value) {
		return JsNumber.toString_(value);
	}

	void relocate(double centerX, double centerY) {
		double minX = double.infinity;
		double maxX = double.negativeInfinity;
		double minY = double.infinity;
		double maxY = double.negativeInfinity;
		List<CoseNode?> t1093_a = this._nodes;
		int t1094_o = 0;
		int t1095_n = this._nodes.length;
		for (int t1096_i = 0; t1096_i < t1095_n; t1096_i++) {
			CoseNode node = t1093_a[t1094_o + t1096_i]!;
			{
				if (this._graph.nodes[node.index].id == "__proto__") {
					continue;
				}
				double leftX = node.X;
				double rightX = node.X + node.Width;
				double topY = node.Y;
				double bottomY = node.Y + node.Height;
				if (leftX < minX) {
					minX = leftX;
				}
				if (rightX > maxX) {
					maxX = rightX;
				}
				if (topY < minY) {
					minY = topY;
				}
				if (bottomY > maxY) {
					maxY = bottomY;
				}
			}
		}
		double diffX = centerX - ((maxX + minX) / 2.0);
		double diffY = centerY - ((maxY + minY) / 2.0);
		List<CoseNode?> t1097_a = this._nodes;
		int t1098_o = 0;
		int t1099_n = this._nodes.length;
		for (int t1100_i = 0; t1100_i < t1099_n; t1100_i++) {
			CoseNode node = t1097_a[t1098_o + t1100_i]!;
			{
				if (this._graph.nodes[node.index].id == "__proto__") {
					continue;
				}
				node.setCenter(node.centerX + diffX, node.centerY + diffY);
			}
		}
	}
}
