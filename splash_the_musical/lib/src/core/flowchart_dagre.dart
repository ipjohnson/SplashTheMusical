// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartDagre {
	final Map<String, FlowchartDagreClusterInfo> _clusterDb = <String, FlowchartDagreClusterInfo>{};
	final Map<String, List<String>> _descendants = <String, List<String>>{};
	late final FlowchartMeasure _measure;
	late final LayoutCheck _check;
	bool _mergeSelfLoops = false;
	double _titleTopMargin = 0.0;
	double _titleTotalMargin = 0.0;
	final List<FlowchartDagreRecordedInput> _inputs = <FlowchartDagreRecordedInput>[];
	bool _recordInputs = false;
	DagreScratch? _scratch = null;
	StringBuffer? _path = null;
	static const String StateDiagramType = "stateDiagram";
	static const String ClassDiagramType = "classDiagram";
	static const String ErDiagramType = "er";
	static const double AxisTolerance = 0.5;

	FlowchartDagre(FlowchartMeasure measure, String diagramType, double titleTopMargin, double titleBottomMargin, DiagramRenderContext context) {
		this._measure = measure;
		this._check = context.layoutCheck();
		this._scratch = (context.scratch == null) ? null : context.scratch!.dagre;
		this._path = (context.scratch == null) ? null : context.scratch!.path;
		this._recordInputs = context.recordDagreInputs;
		this._mergeSelfLoops = (((diagramType == "flowchart-v2") || (diagramType == "stateDiagram")) || (diagramType == "classDiagram")) || (diagramType == "er");
		this._titleTopMargin = titleTopMargin;
		this._titleTotalMargin = titleTopMargin + titleBottomMargin;
	}

	List<DagreInput> get inputs {
		List<(int, int)> order = <(int, int)>[];
		for (int i = 0; i < this._inputs.length; i++) {
			order.add((this._inputs[i].height, i));
		}
		order.sort(((int, int) a, (int, int) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : a.$2.compareTo(b.$2));
		List<DagreInput?> inputs = List<DagreInput?>.filled(order.length, null);
		for (int i = 0; i < order.length; i++) {
			inputs[i] = this._inputs[order[i].$2].input;
		}
		return inputs.cast<DagreInput>();
	}

	FlowchartDrawing render(List<FlowNode> nodes, List<FlowEdge> edges, String direction, double nodeSpacing, double rankSpacing) {
		FlowGraph graph = this.prepare(nodes, edges, direction, nodeSpacing, rankSpacing);
		this.measure(graph, null);
		this.run(graph);
		return this.paintFlowGraphBool(graph, true).$1;
	}

	FlowGraph prepare(List<FlowNode> nodes, List<FlowEdge> edges, String direction, double nodeSpacing, double rankSpacing) {
		FlowGraph graph = FlowGraph();
		graph.rankDir = direction;
		graph.nodeSep = nodeSpacing;
		graph.rankSep = rankSpacing;
		Graph<FlowNode, FlowEdge> g = graph.g;
		g.check = this._check;
		List<FlowNode> t9437_l = nodes;
		int t9438_n = t9437_l.length;
		for (int t9439_i = 0; t9439_i < t9438_n; t9439_i++) {
			FlowNode node = t9437_l[t9439_i];
			{
				g.check.tick();
				int v = g.setNode(node.id, node.clone());
				if (!((node.parentId ?? "").isEmpty)) {
					g.setParent(v, g.ensureNode(node.parentId!));
				}
			}
		}
		List<FlowEdge> t9440_l = edges;
		int t9441_n = t9440_l.length;
		for (int t9442_i = 0; t9442_i < t9441_n; t9442_i++) {
			FlowEdge edge = t9440_l[t9442_i];
			{
				g.check.tick();
				if (edge.start == edge.end) {
					FlowchartDagre.addSelfLoop(g, edge);
				} else {
					g.setEdgeIntIntTEdgeString(g.ensureNode(edge.start), g.ensureNode(edge.end), edge.clone(), edge.id);
				}
			}
		}
		this.adjustClustersAndEdges(graph);
		return graph;
	}

	static void addSelfLoop(Graph<FlowNode, FlowEdge> g, FlowEdge edge) {
		String nodeId = edge.start;
		int v = g.ensureNode(nodeId);
		FlowNode? node = g.nodeOrDefault(v);
		String special1 = "${nodeId}---${nodeId}---1";
		String special2 = "${nodeId}---${nodeId}---2";
		List<String?> t9443_a = <String?>[special1, special2];
		int t9444_o = 0;
		int t9445_n = 2;
		for (int t9446_i = 0; t9446_i < t9445_n; t9446_i++) {
			String special = t9443_a[t9444_o + t9446_i]!;
			{
				FlowNode t9447_new = FlowNode();
				t9447_new.id = special;
				t9447_new.domId = special;
				t9447_new.parentId = (node == null) ? null : node!.parentId;
				t9447_new.shape = "labelRect";
				t9447_new.padding = 0.0;
				t9447_new.width = 10.0;
				t9447_new.height = 10.0;
				t9447_new.isDummy = true;
				int s = g.setNode(special, t9447_new);
				g.setParent(s, ((((node == null) ? null : node!.parentId) ?? "").isEmpty) ? (-1) : g.ensureNode(node!.parentId!));
			}
		}
		FlowEdge original = edge.clone();
		FlowEdge edge1 = edge.clone();
		FlowEdge mid = edge.clone();
		FlowEdge edge2 = edge.clone();
		edge1.originalEdge = original;
		edge1.selfLoopId = original.id;
		edge1.selfLoopOrder = 0;
		mid.originalEdge = original;
		mid.selfLoopId = original.id;
		mid.selfLoopOrder = 1;
		edge2.originalEdge = original;
		edge2.selfLoopId = original.id;
		edge2.selfLoopOrder = 2;
		edge1.label = "";
		edge1.arrowTypeEnd = "none";
		edge1.id = "${nodeId}-cyclic-special-1";
		mid.arrowTypeStart = "none";
		mid.arrowTypeEnd = "none";
		mid.id = "${nodeId}-cyclic-special-mid";
		edge2.label = "";
		edge2.arrowTypeStart = "none";
		if ((node != null) && node!.isGroup) {
			edge1.fromCluster = nodeId;
			edge2.toCluster = nodeId;
		}
		edge2.id = "${nodeId}-cyclic-special-2";
		int s1 = g.nodeHandle(special1);
		int s2 = g.nodeHandle(special2);
		g.setEdgeIntIntTEdgeString(v, s1, edge1, "${nodeId}-cyclic-special-0");
		g.setEdgeIntIntTEdgeString(s1, s2, mid, "${nodeId}-cyclic-special-1");
		g.setEdgeIntIntTEdgeString(s2, v, edge2, "${nodeId}-cyclic-special-2");
	}

	static List<String?> childNames(Graph<FlowNode, FlowEdge> g, String? id) {
		int v = (id == null) ? (-1) : g.nodeHandle(id!);
		if (v < 0) {
			return <String?>[];
		}
		Int32List children = g.children(v);
		List<String?> names = List<String?>.filled(children.length, null);
		for (int i = 0; i < children.length; i++) {
			names[i] = g.name(children[i]);
		}
		return names;
	}

	static bool hasChildren(Graph<FlowNode, FlowEdge> g, String? id) {
		int t9448_p = 0;
		return ((id != null) && ((t9448_p = g.nodeHandle(id!)) >= 0)) && g.hasChildren(t9448_p);
	}

	static String? parentName(Graph<FlowNode, FlowEdge> g, String? id) {
		int v = (id == null) ? (-1) : g.nodeHandle(id!);
		if (v < 0) {
			return null;
		}
		int parent = g.parent(v);
		return (parent == (-1)) ? null : g.name(parent);
	}

	bool isDescendant(String? id, String? ancestorId) {
		List<List<String>?> list = List<List<String>?>.filled(1, null);
		return (((id != null) && (ancestorId != null)) && (dictionaryTryGetValue<String, List<String>>(this._descendants, ancestorId!, list, null))) && list[0]!.contains(id!);
	}

	bool edgeInCluster(String v, String w, String clusterId) {
		if ((v == clusterId) || (w == clusterId)) {
			return false;
		}
		List<String>? descendants = this._descendants[clusterId];
		return (descendants != null) && (descendants!.contains(v) || descendants!.contains(w));
	}

	List<String> extractDescendants(String id, Graph<FlowNode, FlowEdge> g) {
		List<String?> children = FlowchartDagre.childNames(g, id);
		List<String> result = List.of(children.cast<String>());
		List<String?> t9449_a = children;
		int t9450_o = 0;
		int t9451_n = children.length;
		for (int t9452_i = 0; t9452_i < t9451_n; t9452_i++) {
			String child = t9449_a[t9450_o + t9452_i]!;
			{
				listAddRange(result, this.extractDescendants(child, g));
			}
		}
		return result;
	}

	static int commonEdgeCount(Graph<FlowNode, FlowEdge> g, String? id1, String? id2) {
		Int32List edges = g.edges();
		int count = 0;
		Int32List t9453_a = edges;
		int t9454_o = 0;
		int t9455_n = edges.length;
		for (int t9456_i = 0; t9456_i < t9455_n; t9456_i++) {
			int e = t9453_a[t9454_o + t9456_i];
			{
				g.check.tick();
				String v = g.name(g.edgeV(e));
				String w = g.name(g.edgeW(e));
				if ((v != id1) && (w != id1)) {
					continue;
				}
				String? pv = (v == id1!) ? id2 : v;
				String pw = w;
				Int32List t9457_a = edges;
				int t9458_o = 0;
				int t9459_n = edges.length;
				for (int t9460_i = 0; t9460_i < t9459_n; t9460_i++) {
					int f = t9457_a[t9458_o + t9460_i];
					{
						g.check.tick();
						String fv = g.name(g.edgeV(f));
						String fw = g.name(g.edgeW(f));
						if ((((fv == id2) || (fw == id2)) && (fv == pv)) && (fw == pw)) {
							count++;
							break;
						}
					}
				}
			}
		}
		return count;
	}

	static String? findNonClusterChild(String id, Graph<FlowNode, FlowEdge> g, String? clusterId) {
		List<String?> children = FlowchartDagre.childNames(g, id);
		if (children.length < 1) {
			return id;
		}
		String? reserve = null;
		List<String?> t9461_a = children;
		int t9462_o = 0;
		int t9463_n = children.length;
		for (int t9464_i = 0; t9464_i < t9463_n; t9464_i++) {
			String child = t9461_a[t9462_o + t9464_i]!;
			{
				String? found = FlowchartDagre.findNonClusterChild(child, g, clusterId);
				int common = FlowchartDagre.commonEdgeCount(g, clusterId, found);
				if (!((found ?? "").isEmpty)) {
					if (common > 0) {
						reserve = found!;
					} else {
						return found!;
					}
				}
			}
		}
		return reserve;
	}

	String getAnchorId(String id) {
		List<FlowchartDagreClusterInfo?> cluster = List<FlowchartDagreClusterInfo?>.filled(1, null);
		return (((dictionaryTryGetValue<String, FlowchartDagreClusterInfo>(this._clusterDb, id, cluster, null)) && cluster[0]!.externalConnections) && (!((cluster[0]!.id ?? "").isEmpty))) ? cluster[0]!.id! : id;
	}

	void adjustClustersAndEdges(FlowGraph graph) {
		Graph<FlowNode, FlowEdge> g = graph.g;
		Int32List t9465_a = g.nodes();
		int t9466_o = 0;
		int t9467_n = t9465_a.length;
		for (int t9468_i = 0; t9468_i < t9467_n; t9468_i++) {
			int v = t9465_a[t9466_o + t9468_i];
			{
				g.check.tick();
				if (g.hasChildren(v)) {
					String id = g.name(v);
					this._descendants[id] = this.extractDescendants(id, g);
					FlowchartDagreClusterInfo cluster = FlowchartDagreClusterInfo();
					cluster.id = FlowchartDagre.findNonClusterChild(id, g, id);
					cluster.clusterData = g.nodeOrDefault(v);
					this._clusterDb[id] = cluster;
				}
			}
		}
		Int32List t9469_a = g.nodes();
		int t9470_o = 0;
		int t9471_n = t9469_a.length;
		for (int t9472_i = 0; t9472_i < t9471_n; t9472_i++) {
			int v = t9469_a[t9470_o + t9472_i];
			{
				g.check.tick();
				if (!g.hasChildren(v)) {
					continue;
				}
				String id = g.name(v);
				Int32List t9473_a = g.edges();
				int t9474_o = 0;
				int t9475_n = t9473_a.length;
				for (int t9476_i = 0; t9476_i < t9475_n; t9476_i++) {
					int e = t9473_a[t9474_o + t9476_i];
					{
						g.check.tick();
						bool d1 = this.isDescendant(g.name(g.edgeV(e)), id);
						bool d2 = this.isDescendant(g.name(g.edgeW(e)), id);
						if (d1 ^ d2) {
							(dictionaryGet<String, FlowchartDagreClusterInfo>(this._clusterDb, id)).externalConnections = true;
						}
					}
				}
			}
		}
		List<String> t9477_l = List.of(<String>[...(this._clusterDb.keys)]);
		int t9478_n = t9477_l.length;
		for (int t9479_i = 0; t9479_i < t9478_n; t9479_i++) {
			String id = t9477_l[t9479_i];
			{
				FlowchartDagreClusterInfo cluster = dictionaryGet<String, FlowchartDagreClusterInfo>(this._clusterDb, id);
				String? nonClusterChild = cluster.id;
				String? parent = FlowchartDagre.parentName(g, nonClusterChild);
				List<FlowchartDagreClusterInfo?> parentCluster = List<FlowchartDagreClusterInfo?>.filled(1, null);
				if ((((parent != id) && (parent != null)) && (dictionaryTryGetValue<String, FlowchartDagreClusterInfo>(this._clusterDb, parent!, parentCluster, null))) && (!parentCluster[0]!.externalConnections)) {
					cluster.id = parent!;
				}
				bool hasDirectOutgoingEdge = false;
				Int32List t9480_a = g.edges();
				int t9481_o = 0;
				int t9482_n = t9480_a.length;
				for (int t9483_i = 0; t9483_i < t9482_n; t9483_i++) {
					int e = t9480_a[t9481_o + t9483_i];
					{
						g.check.tick();
						hasDirectOutgoingEdge |= g.name(g.edgeV(e)) == id;
					}
				}
				String? safeAnchor = null;
				if (((((!((nonClusterChild ?? "").isEmpty)) && cluster.externalConnections) && hasDirectOutgoingEdge) && this.isNodeInExtractableCluster(g, nonClusterChild!, id)) && ((safeAnchor = this.findSafeAnchorNode(g, id, FlowchartDagre.parentName(g, nonClusterChild!))) != null)) {
					cluster.id = safeAnchor!;
				}
			}
		}
		Int32List t9485_a = g.edges();
		int t9486_o = 0;
		int t9487_n = t9485_a.length;
		for (int t9488_i = 0; t9488_i < t9487_n; t9488_i++) {
			int e = t9485_a[t9486_o + t9488_i];
			{
				g.check.tick();
				FlowEdge edge = g.edge(e);
				String ev = g.name(g.edgeV(e));
				String ew = g.name(g.edgeW(e));
				if ((!this._clusterDb.containsKey(ev)) && (!this._clusterDb.containsKey(ew))) {
					continue;
				}
				String v = this.getAnchorId(ev);
				String w = this.getAnchorId(ew);
				String? name = g.edgeName(e);
				g.removeEdge(e);
				if (v != ev) {
					List<FlowchartDagreClusterInfo?> cluster = List<FlowchartDagreClusterInfo?>.filled(1, null);
					String? parent = null;
					if (((parent = FlowchartDagre.parentName(g, v)) != null) && (dictionaryTryGetValue<String, FlowchartDagreClusterInfo>(this._clusterDb, parent!, cluster, null))) {
						cluster[0]!.externalConnections = true;
					}
					edge.fromCluster = ev;
				}
				if (w != ew) {
					List<FlowchartDagreClusterInfo?> cluster = List<FlowchartDagreClusterInfo?>.filled(1, null);
					String? parent = null;
					if (((parent = FlowchartDagre.parentName(g, w)) != null) && (dictionaryTryGetValue<String, FlowchartDagreClusterInfo>(this._clusterDb, parent!, cluster, null))) {
						cluster[0]!.externalConnections = true;
					}
					edge.toCluster = ew;
				}
				g.setEdgeIntIntTEdgeString(g.ensureNode(v), g.ensureNode(w), edge, name);
			}
		}
		this.extractor(graph, 0);
	}

	void extractor(FlowGraph graph, int depth) {
		if (depth > 10) {
			return;
		}
		Graph<FlowNode, FlowEdge> g = graph.g;
		Int32List ids = g.nodes();
		List<String?> nodes = List<String?>.filled(ids.length, null);
		for (int i = 0; i < ids.length; i++) {
			nodes[i] = g.name(ids[i]);
		}
		bool hasChildren = false;
		List<String?> t9491_a = nodes;
		int t9492_o = 0;
		int t9493_n = nodes.length;
		for (int t9494_i = 0; t9494_i < t9493_n; t9494_i++) {
			String node = t9491_a[t9492_o + t9494_i]!;
			{
				g.check.tick();
				hasChildren |= FlowchartDagre.hasChildren(g, node);
			}
		}
		if (!hasChildren) {
			return;
		}
		List<String?> t9495_a = nodes;
		int t9496_o = 0;
		int t9497_n = nodes.length;
		for (int t9498_i = 0; t9498_i < t9497_n; t9498_i++) {
			String node = t9495_a[t9496_o + t9498_i]!;
			{
				g.check.tick();
				List<FlowchartDagreClusterInfo?> cluster = List<FlowchartDagreClusterInfo?>.filled(1, null);
				if (((!(dictionaryTryGetValue<String, FlowchartDagreClusterInfo>(this._clusterDb, node, cluster, null))) || cluster[0]!.externalConnections) || (!FlowchartDagre.hasChildren(g, node))) {
					continue;
				}
				String dir = (graph.rankDir == "TB") ? "LR" : "TB";
				if (!((((cluster[0]!.clusterData == null) ? null : cluster[0]!.clusterData!.dir) ?? "").isEmpty)) {
					dir = cluster[0]!.clusterData!.dir!;
				}
				FlowGraph clusterGraph = FlowGraph();
				clusterGraph.rankDir = dir;
				clusterGraph.nodeSep = 50.0;
				clusterGraph.rankSep = 50.0;
				clusterGraph.g.check = this._check;
				this.copy(node, graph, clusterGraph, node);
				FlowNode t9499_new = FlowNode();
				t9499_new.id = node;
				t9499_new.clusterNode = true;
				t9499_new.clusterData = cluster[0]!.clusterData;
				t9499_new.graph = clusterGraph;
				g.setNode(node, t9499_new);
			}
		}
		Int32List t9500_a = g.nodes();
		int t9501_o = 0;
		int t9502_n = t9500_a.length;
		for (int t9503_i = 0; t9503_i < t9502_n; t9503_i++) {
			int v = t9500_a[t9501_o + t9503_i];
			{
				g.check.tick();
				FlowNode? clusterNode = null;
				FlowGraph? inner = null;
				if ((((clusterNode = g.nodeOrDefault(v)) != null) && (clusterNode!.clusterNode == true)) && ((inner = clusterNode!.graph) != null)) {
					this.extractor(inner!, depth + 1);
				}
			}
		}
	}

	void copy(String clusterId, FlowGraph graph, FlowGraph newGraph, String rootId) {
		Graph<FlowNode, FlowEdge> g = graph.g;
		Graph<FlowNode, FlowEdge> n = newGraph.g;
		List<String> nodes = List.of(FlowchartDagre.childNames(g, clusterId).cast<String>());
		if (clusterId != rootId) {
			nodes.add(clusterId);
		}
		List<String> t9507_l = nodes;
		int t9508_n = t9507_l.length;
		for (int t9509_i = 0; t9509_i < t9508_n; t9509_i++) {
			String node = t9507_l[t9509_i];
			{
				g.check.tick();
				int v = g.nodeHandle(node);
				if (v < 0) {
					continue;
				}
				if (g.hasChildren(v)) {
					this.copy(node, graph, newGraph, rootId);
				} else {
					int nv = n.setNode(node, g.nodeOrDefault(v)!);
					String? parent = FlowchartDagre.parentName(g, node);
					if (rootId != parent) {
						n.setParent(nv, (parent == null) ? (-1) : n.ensureNode(parent!));
					}
					if ((clusterId != rootId) && (node != clusterId)) {
						n.setParent(nv, n.ensureNode(clusterId));
					}
					KeyOrderPairWalker t9510_e = g.nodeEdges(v).getEnumerator();
					while (t9510_e.moveNext()) {
						int e = t9510_e.current;
						{
							String ev = g.name(g.edgeV(e));
							String ew = g.name(g.edgeW(e));
							if (this.edgeInCluster(ev, ew, rootId)) {
								n.setEdgeIntIntTEdgeString(n.ensureNode(ev), n.ensureNode(ew), g.edge(e), g.edgeName(e));
							}
						}
					}
				}
				g.removeNode(g.nodeHandle(node));
			}
		}
	}

	bool isNodeInExtractableCluster(Graph<FlowNode, FlowEdge> g, String node, String rootId) {
		for (String? parent = FlowchartDagre.parentName(g, node); (parent != null) && (parent! != rootId); parent = FlowchartDagre.parentName(g, parent!)) {
			List<FlowchartDagreClusterInfo?> cluster = List<FlowchartDagreClusterInfo?>.filled(1, null);
			if ((dictionaryTryGetValue<String, FlowchartDagreClusterInfo>(this._clusterDb, parent!, cluster, null)) && (!cluster[0]!.externalConnections)) {
				return true;
			}
		}
		return false;
	}

	String? findSafeAnchorNode(Graph<FlowNode, FlowEdge> g, String clusterId, String? excludedCluster) {
		List<String?> t9511_a = FlowchartDagre.childNames(g, clusterId);
		int t9512_o = 0;
		int t9513_n = t9511_a.length;
		for (int t9514_i = 0; t9514_i < t9513_n; t9514_i++) {
			String child = t9511_a[t9512_o + t9514_i]!;
			{
				if ((child == excludedCluster) || this.isDescendant(child, excludedCluster)) {
					continue;
				}
				String? candidate = FlowchartDagre.findNonClusterChild(child, g, clusterId);
				if ((!((candidate ?? "").isEmpty)) && (!this.isNodeInExtractableCluster(g, candidate!, clusterId))) {
					return candidate!;
				}
			}
		}
		return null;
	}

	static List<int> sortNodesByHierarchy(Graph<FlowNode, FlowEdge> g) {
		List<int> sorter(Graph<FlowNode, FlowEdge> g, Int32List nodes) {
			List<int> result = List.of(nodes);
			Int32List t9515_a = nodes;
			int t9516_o = 0;
			int t9517_n = nodes.length;
			for (int t9518_i = 0; t9518_i < t9517_n; t9518_i++) {
				int v = t9515_a[t9516_o + t9518_i];
				{
					listAddRange(result, sorter(g, g.children(v)));
				}
			}
			return result;
		}
		return sorter(g, g.children(-1));
	}

	void measure(FlowGraph graph, FlowNode? parentCluster) {
		Graph<FlowNode, FlowEdge> g = graph.g;
		HandDrawn? hand = this._measure.handDrawn;
		if (hand != null) {
			hand!.beginQueue();
		}
		Int32List t9519_a = g.nodes();
		int t9520_o = 0;
		int t9521_n = t9519_a.length;
		for (int t9522_i = 0; t9522_i < t9521_n; t9522_i++) {
			int v = t9519_a[t9520_o + t9522_i];
			{
				g.check.tick();
				if (!g.hasNodeInt(v)) {
					continue;
				}
				FlowNode? node = g.nodeOrDefault(v);
				FlowNode? clusterData = null;
				if ((clusterData = (parentCluster == null) ? null : parentCluster!.clusterData) != null) {
					int cluster = g.setNode(parentCluster!.id, clusterData!.clone());
					if ((g.parent(v) == (-1)) && (v != cluster)) {
						g.setParent(v, cluster);
					}
				}
				if (node == null) {
					continue;
				}
				FlowGraph? inner = null;
				if (node!.clusterNode && ((inner = node!.graph) != null)) {
					inner!.rankSep = graph.rankSep + 25.0;
					inner!.nodeSep = graph.nodeSep;
					if (hand != null) {
						hand!.drawQueued();
					}
					(FlowchartDrawing, double) t9525_t = this.renderSubgraph(inner!, node!);
					FlowchartDrawing? drawing = t9525_t.$1;
					double diff = t9525_t.$2;
					if (hand != null) {
						hand!.beginQueue();
					}
					ShapeBounds bounds = drawing!.bounds();
					node!.width = bounds.isEmpty ? 0.0 : bounds.width;
					node!.height = bounds.isEmpty ? 0.0 : bounds.height;
					node!.diff = diff;
					node!.drawing = drawing!;
				} else if (g.hasChildren(v)) {
					FlowchartDagreClusterInfo cluster = FlowchartDagreClusterInfo();
					cluster.id = FlowchartDagre.findNonClusterChild(node!.id, g, null);
					cluster.node = node!;
					this._clusterDb[node!.id] = cluster;
				} else {
					g.check.now();
					this._measure.node(node!, graph.rankDir, null, null, null);
				}
			}
		}
		if (hand != null) {
			hand!.drawQueued();
		}
		Int32List t9526_a = g.edges();
		int t9527_o = 0;
		int t9528_n = t9526_a.length;
		for (int t9529_i = 0; t9529_i < t9528_n; t9529_i++) {
			int e = t9526_a[t9527_o + t9529_i];
			{
				g.check.tick();
				FlowEdge edge = g.edge(e);
				if ((this._mergeSelfLoops && (edge.selfLoopOrder >= 0)) && (edge.selfLoopOrder != 1)) {
					continue;
				}
				g.check.now();
				this._measure.edge(edge);
			}
		}
	}

	(FlowchartDrawing, double) renderSubgraph(FlowGraph graph, FlowNode parentCluster) {
		this.measure(graph, parentCluster);
		this.run(graph);
		return this.paintFlowGraphBool(graph, false);
	}

	void run(FlowGraph graph) {
		Graph<FlowNode, FlowEdge> g = graph.g;
		DagreOptions options = DagreOptions(graph.rankDir, graph.nodeSep, null, graph.rankSep, graph.marginX, graph.marginY, null, null, null);
		List<DagreNodeInput>? recordedNodes = this._recordInputs ? (<DagreNodeInput>[]) : null;
		List<DagreEdgeInput>? recordedEdges = this._recordInputs ? (<DagreEdgeInput>[]) : null;
		layout$.LayoutGraph laid = DagreLayout.startLayoutGraph(options, null, this._check, this._scratch = this._scratch ?? (DagreScratch.of()));
		Int32List handles = Int32List(g.nodeHandleCount);
		Int32List t9531_a = g.nodes();
		int t9532_o = 0;
		int t9533_n = t9531_a.length;
		for (int t9534_i = 0; t9534_i < t9533_n; t9534_i++) {
			int v = t9531_a[t9532_o + t9534_i];
			{
				g.check.tick();
				int parent = g.parent(v);
				FlowNode? node = g.nodeOrDefault(v);
				String id = g.name(v);
				String? parentId = (parent == (-1)) ? null : g.name(parent);
				double width = (node == null) ? 0.0 : node!.width;
				double height = (node == null) ? 0.0 : node!.height;
				if (recordedNodes != null) {
					recordedNodes!.add(DagreNodeInput(id, parentId, width, height));
				}
				handles[v] = DagreLayout.addNode(laid, id, parentId, width, height);
			}
		}
		Int32List t9535_a = g.edges();
		int t9536_o = 0;
		int t9537_n = t9535_a.length;
		for (int t9538_i = 0; t9538_i < t9537_n; t9538_i++) {
			int e = t9535_a[t9536_o + t9538_i];
			{
				g.check.tick();
				FlowEdge edge = g.edge(e);
				String? name = g.edgeName(e);
				if (recordedEdges != null) {
					recordedEdges!.add(DagreEdgeInput(g.name(g.edgeV(e)), g.name(g.edgeW(e)), name, edge.minLen, 1.0, edge.width, edge.height, 10.0, edge.labelPos));
				}
				DagreLayout.addEdge(laid, handles[g.edgeV(e)], handles[g.edgeW(e)], name, edge.minLen, 1.0, edge.width, edge.height, 10.0, edge.labelPos);
			}
		}
		if (this._recordInputs) {
			this._inputs.add(FlowchartDagreRecordedInput.ofIntDagreInput(FlowchartDagre.height(graph), DagreInput(options, recordedNodes!, recordedEdges!)));
		}
		DagreLayout.runLayoutGraph(laid);
		Int32List t9539_a = g.nodes();
		int t9540_o = 0;
		int t9541_n = t9539_a.length;
		for (int t9542_i = 0; t9542_i < t9541_n; t9542_i++) {
			int v = t9539_a[t9540_o + t9542_i];
			{
				g.check.tick();
				FlowNode? node = null;
				if ((node = g.nodeOrDefault(v)) == null) {
					continue;
				}
				layout$.LayoutNode placed = laid.node(handles[v]);
				node!.x = placed.x;
				node!.y = placed.y;
				if (g.hasChildren(v)) {
					node!.width = placed.width;
					node!.height = placed.height;
				}
			}
		}
		Int32List t9544_a = g.edges();
		int t9545_o = 0;
		int t9546_n = t9544_a.length;
		for (int t9547_i = 0; t9547_i < t9546_n; t9547_i++) {
			int e = t9544_a[t9545_o + t9547_i];
			{
				g.check.tick();
				FlowEdge edge = g.edge(e);
				int le = laid.findEdge(handles[g.edgeV(e)], handles[g.edgeW(e)], g.edgeName(e));
				if (le < 0) {
					continue;
				}
				layout$.LayoutEdge routed = laid.edge(le);
				List<PathPoint>? routedPoints = routed.points;
				int capacity = (routedPoints == null) ? 0 : routedPoints!.length;
				List<PathPoint> points = <PathPoint>[];
				if (routedPoints != null) {
					List<PathPoint> t9548_l = routedPoints!;
					int t9549_n = t9548_l.length;
					for (int t9550_i = 0; t9550_i < t9549_n; t9550_i++) {
						PathPoint point = t9548_l[t9550_i];
						{
							points.add(point);
						}
					}
				}
				edge.points = points;
				edge.hasPosition = routed.hasPosition;
				if (routed.hasPosition) {
					edge.x = routed.x;
					edge.y = routed.y;
				}
			}
		}
	}

	static int height(FlowGraph graph) {
		Graph<FlowNode, FlowEdge> g = graph.g;
		int height = 0;
		Int32List t9551_a = g.nodes();
		int t9552_o = 0;
		int t9553_n = t9551_a.length;
		for (int t9554_i = 0; t9554_i < t9553_n; t9554_i++) {
			int v = t9551_a[t9552_o + t9554_i];
			{
				g.check.tick();
				FlowNode? clusterNode = null;
				FlowGraph? inner = null;
				if ((((clusterNode = g.nodeOrDefault(v)) != null) && (clusterNode!.clusterNode == true)) && ((inner = clusterNode!.graph) != null)) {
					height = math.max(height, FlowchartDagre.height(inner!) + 1);
				}
			}
		}
		return height;
	}

	(FlowchartDrawing, double) paintFlowGraphBool(FlowGraph graph, bool top) {
		Graph<FlowNode, FlowEdge> g = graph.g;
		FlowchartDrawing drawing = FlowchartDrawing();
		List<int> t9558_l = FlowchartDagre.sortNodesByHierarchy(g);
		int t9559_n = t9558_l.length;
		for (int t9560_i = 0; t9560_i < t9559_n; t9560_i++) {
			int v = t9558_l[t9560_i];
			{
				g.check.tick();
				FlowNode? node = null;
				if ((node = g.nodeOrDefault(v)) == null) {
					continue;
				}
				if (node!.clusterNode) {
					node!.y += this._titleTotalMargin;
					List<FlowchartDagreClusterInfo?> info = List<FlowchartDagreClusterInfo?>.filled(1, null);
					if (dictionaryTryGetValue<String, FlowchartDagreClusterInfo>(this._clusterDb, node!.id, info, null)) {
						info[0]!.node = node!;
					}
					FlowchartNodeDrawing t9562_new = FlowchartNodeDrawing();
					t9562_new.id = node!.id;
					t9562_new.domId = node!.id;
					t9562_new.x = (node!.x + node!.diff) - (node!.width / 2.0);
					t9562_new.y = (node!.y - (node!.height / 2.0)) - 8.0;
					t9562_new.subgraph = node!.drawing;
					drawing.nodes.add(t9562_new);
				} else if (g.hasChildren(v)) {
					node!.height += this._titleTotalMargin;
					drawing.clusters.add(this.insertCluster(node!));
					List<FlowchartDagreClusterInfo?> info = List<FlowchartDagreClusterInfo?>.filled(1, null);
					if (dictionaryTryGetValue<String, FlowchartDagreClusterInfo>(this._clusterDb, node!.id, info, null)) {
						info[0]!.node = node!;
					} else {
						FlowchartDagreClusterInfo cluster = FlowchartDagreClusterInfo();
						cluster.node = node!;
						this._clusterDb[node!.id] = cluster;
					}
				} else {
					node!.y += this._titleTotalMargin / 2.0;
					this.addNode(drawing, node!);
				}
			}
		}
		double offset = this._titleTotalMargin / 2.0;
		List<(FlowEdge, String, String)> t9563_l = this.edgesToRender(graph, offset);
		int t9564_n = t9563_l.length;
		for (int t9565_i = 0; t9565_i < t9564_n; t9565_i++) {
			(FlowEdge, String, String) t9566_e = t9563_l[t9565_i];
			FlowEdge edge = t9566_e.$1;
			String start = t9566_e.$2;
			String end = t9566_e.$3;
			{
				g.check.now();
				List<PathPoint>? points = null;
				if ((points = edge!.points) != null) {
					for (int i = 0; i < points!.length; i++) {
						points![i] = PathPoint.ofDoubleDouble(points![i].x, points![i].y + offset);
					}
				}
				FlowNode? startNode = g.nodeOrDefault(g.nodeHandle(start!));
				FlowNode? endNode = g.nodeOrDefault(g.nodeHandle(end!));
				drawing.edges.add(this.insertEdge(edge!, startNode, endNode, false, null));
			}
		}
		double diff = 0.0;
		if (!top) {
			Int32List t9568_a = g.nodes();
			int t9569_o = 0;
			int t9570_n = t9568_a.length;
			for (int t9571_i = 0; t9571_i < t9570_n; t9571_i++) {
				int v = t9568_a[t9569_o + t9571_i];
				{
					g.check.tick();
					FlowNode? n = null;
					if (((n = g.nodeOrDefault(v)) != null) && (n!.isGroup == true)) {
						diff = n!.diff;
					}
				}
			}
		}
		return (drawing, diff);
	}

	void addNode(FlowchartDrawing drawing, FlowNode node) {
		FlowchartNodeDrawing nodeDrawing = this.nodeDrawing(node);
		drawing.nodes.add(nodeDrawing);
		ShapeGeometry? background = null;
		if ((background = node.background) != null) {
			FlowchartNodeDrawing t9575_new = FlowchartNodeDrawing();
			t9575_new.id = "${node.id}-background";
			t9575_new.domId = "${node.domId}-background";
			t9575_new.classes = StringTrim.trimEndString("node ${node.classes}");
			t9575_new.x = nodeDrawing.x;
			t9575_new.y = nodeDrawing.y;
			t9575_new.geometry = background!;
			t9575_new.labels = node.labels;
			t9575_new.labelGroups = node.labelGroups;
			t9575_new.nodeStyles = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.backgroundStyles).$1;
			t9575_new.colorId = nodeDrawing.colorId;
			t9575_new.isBackground = true;
			drawing.backgrounds.add(t9575_new);
		}
	}

	FlowchartNodeDrawing nodeDrawing(FlowNode node) {
		(String, String) t9576_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9576_t.$1;
		String? labelStyles = t9576_t.$2;
		FlowchartNodeDrawing t9577_new = FlowchartNodeDrawing();
		t9577_new.id = node.id;
		t9577_new.domId = node.domId;
		t9577_new.classes = node.isGroup ? "node cluster" : (FlowchartDagre.pictureClasses(node.shape) ?? StringTrim.trimEndString("${this.roughNodeClass(node) ? "rough-node " : "node "}${node.classes}"));
		t9577_new.x = node.x;
		t9577_new.y = node.y;
		t9577_new.geometry = node.geometry;
		t9577_new.label = node.labelBox;
		t9577_new.labels = node.labels;
		t9577_new.labelGroups = node.labelGroups;
		t9577_new.nodeStyles = nodeStyles!;
		t9577_new.labelStyles = labelStyles!;
		String t9578_p;
		t9577_new.colorId = ((((((t9578_p = node.shape) == "collapsedGroup") || (t9578_p == "classBox")) || (t9578_p == "erBox")) || (t9578_p == "requirementBox")) || (node.usecase != null)) ? this.colorId(node) : null;
		t9577_new.linked = node.link != null;
		t9577_new.icon = ((node.vertex == null) ? null : node.vertex!.icon) ?? ((node.usecase == null) ? null : node.usecase!.icon);
		t9577_new.iconColor = (((node.vertex == null) ? null : node.vertex!.icon) == null) ? null : FlowchartStyles.styleValue(node.cssCompiledStyles, node.cssStyles, "stroke");
		t9577_new.image = (node.vertex == null) ? null : node.vertex!.image;
		t9577_new.isGroup = node.isGroup;
		t9577_new.isDummy = node.isDummy;
		return t9577_new;
	}

	static String? pictureClasses(String shape) {
		return ((((shape == "icon") || (shape == "iconCircle")) || (shape == "iconRounded")) || (shape == "iconSquare")) ? "icon-shape default" : ((shape == "imageSquare") ? "image-shape default" : null);
	}

	bool roughNodeClass(FlowNode node) {
		String t9579_p;
		return (this._measure.handDrawn != null) && (!((((((((((t9579_p = node.shape) == "stateStart") || (t9579_p == "stateEnd")) || (t9579_p == "rectWithTitle")) || (t9579_p == "labelRect")) || (t9579_p == "icon")) || (t9579_p == "iconCircle")) || (t9579_p == "iconRounded")) || (t9579_p == "iconSquare")) || (t9579_p == "imageSquare")));
	}

	FlowchartEdgeDrawing skipIntersectEdge(FlowEdge edge) {
		return this.insertEdge(edge, null, null, false, null);
	}

	FlowchartEdgeDrawing swimlaneEdge(FlowEdge edge, FlowNode? tail, FlowNode? head, List<List<PathPoint>?> docked) {
		docked[0] = <PathPoint>[...(edge.points ?? (<PathPoint>[]))];
		if (((((tail != null) && (head != null)) && FlowchartDagre.hasIntersect(tail!)) && FlowchartDagre.hasIntersect(head!)) && (docked[0]!.length >= 2)) {
			docked[0] = FlowchartDagre.swimlaneDock(docked[0]!, tail!, head!, edge.arrowTypeEnd);
		}
		return this.insertEdge(edge, null, null, false, docked[0]!);
	}

	FlowchartClusterDrawing insertCluster(FlowNode node) {
		String t9580_s;
		return this.roughen(((t9580_s = node.shape) == "roundedWithTitle") ? this.roundedWithTitle(node) : ((t9580_s == "divider") ? this.untitledCluster(node, "divider") : ((t9580_s == "noteGroup") ? this.untitledCluster(node, "noteGroup") : ((t9580_s == "flowGroup") ? this.flowGroup(node) : ((t9580_s == "usecaseSystemBoundary") ? this.usecaseBoundary(node) : this.rectCluster(node))))), node);
	}

	FlowchartClusterDrawing roughen(FlowchartClusterDrawing cluster, FlowNode node) {
		ShapeElement frame(String? cls, RoughDrawable drawable) {
			ShapeElement t9581_new = ShapeElement();
			t9581_new.kind = 2;
			t9581_new.rough = true;
			t9581_new.class_ = cls;
			t9581_new.drawable = drawable;
			return t9581_new;
		}
		String fill(String? color) => color ?? "\u0000undefined";
		HandDrawn? hand = null;
		if ((hand = this._measure.handDrawn) == null) {
			return cluster;
		}
		RoughOptions over(ShapeRough rough) => hand!.options(rough, node.cssCompiledStyles, node.cssStyles);
		double x = cluster.x;
		double y = cluster.y;
		double width = cluster.width;
		double height = cluster.height;
		String t9583_s = cluster.shape;
		(double, double)? t9585_p;
		SwimlaneBand? t9587_p;
		SwimlaneBand? t9588_p;
		if (t9583_s == "rect") {
			ShapeRough t9584_new = ShapeRough();
			t9584_new.roughness = 0.7;
			t9584_new.fill = fill(hand!.theme("clusterBkg"));
			t9584_new.stroke = hand!.theme("clusterBorder");
			t9584_new.fillWeight = 3.0;
			RoughOptions rect = over(t9584_new);
			cluster.rough = <ShapeElement>[frame(null, RoughGenerator.path(ShapePaths.roundedRect(x, y, width, height, 0.0), rect))];
		} else if ((t9583_s == "roundedWithTitle") && ((t9585_p = cluster.inner) != null)) {
			String? nodeBorder = hand!.theme("nodeBorder");
			RoughOptions outer = hand!.defaults().copy();
			outer.roughness = 0.7;
			outer.fill = hand!.theme("compositeTitleBackground");
			outer.fillStyle = "solid";
			outer.stroke = nodeBorder ?? "#000";
			bool alt = node.classes.contains("statediagram-cluster-alt");
			RoughOptions body = hand!.defaults().copy();
			body.fill = hand!.theme(alt ? "altBackground" : "compositeBackground");
			body.fillStyle = alt ? "hachure" : "solid";
			body.stroke = nodeBorder ?? "#000";
			RoughDrawable outerDrawn = RoughGenerator.path(ShapePaths.roundedRect(x, y, width, height, 10.0), outer);
			cluster.rough = <ShapeElement>[frame("outer", outerDrawn), frame("inner", RoughGenerator.rectangle(x, t9585_p!.$1, width, t9585_p!.$2, body))];
		} else if (t9583_s == "divider") {
			RoughOptions divider = hand!.defaults().copy();
			divider.fill = hand!.theme("altBackground") ?? "#efefef";
			divider.fillStyle = "solid";
			divider.roughness = 0.5;
			divider.strokeLineDash = <double>[5.0];
			divider.stroke = hand!.theme("nodeBorder") ?? "#000";
			cluster.rough = <ShapeElement>[frame("divider", RoughGenerator.rectangle(x, y, width, height, divider))];
		} else if (t9583_s == "flowGroup") {
			ShapeRough t9586_new = ShapeRough();
			t9586_new.roughness = 0.7;
			t9586_new.fill = "none";
			t9586_new.stroke = hand!.theme("flowContainerStroke") ?? hand!.theme("secondaryBorderColor");
			t9586_new.strokeWidth = 0.75;
			t9586_new.fillWeight = 0.0;
			RoughOptions flow = over(t9586_new);
			cluster.rough = <ShapeElement>[frame(null, RoughGenerator.path(ShapePaths.roundedRect(x, y, width, height, 10.0), flow))];
		} else if ((t9583_s == "swimlane") && (((t9587_p = cluster.laneTitle) != null) && ((t9588_p = cluster.laneBody) != null))) {
			String? border = hand!.theme("clusterBorder");
			ShapeRough t9589_new = ShapeRough();
			t9589_new.roughness = 0.7;
			t9589_new.fill = fill(hand!.theme("clusterBkg"));
			t9589_new.stroke = border;
			t9589_new.fillWeight = cluster.labelTurned ? null : 3.0;
			RoughOptions titleOptions = over(t9589_new);
			RoughDrawable titleDrawn = RoughGenerator.rectangle(t9587_p!.x, t9587_p!.y, t9587_p!.width, t9587_p!.height, titleOptions);
			ShapeRough t9590_new = ShapeRough();
			t9590_new.roughness = 0.7;
			t9590_new.fill = "none";
			t9590_new.stroke = border;
			RoughDrawable bodyDrawn = RoughGenerator.rectangle(t9588_p!.x, t9588_p!.y, t9588_p!.width, t9588_p!.height, over(t9590_new));
			cluster.rough = <ShapeElement>[frame("swimlane-body", bodyDrawn), frame("swimlane-title", titleDrawn)];
		}
		return cluster;
	}

	FlowchartClusterDrawing flowGroup(FlowNode node) {
		FlowchartLabelBox label = CharIsWhiteSpace.isNullOrWhiteSpace(node.label) ? FlowchartLabelBox.empty(this._measure.nodeHtmlLabels) : this._measure.clusterLabel(node);
		bool narrow = node.width <= (label.width + node.padding);
		double width = narrow ? (label.width + node.padding) : node.width;
		node.diff = narrow ? (((width - node.width) / 2.0) - node.padding) : (-node.padding);
		double height = node.height;
		(String, String) t9591_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9591_t.$1;
		String? labelStyles = t9591_t.$2;
		FlowchartClusterDrawing cluster = FlowchartClusterDrawing();
		cluster.id = node.id;
		cluster.domId = node.id;
		cluster.shape = "flowGroup";
		cluster.classes = StringTrim.trimEndString("cluster flow-cluster ${node.classes}");
		cluster.x = node.x - (width / 2.0);
		cluster.y = node.y - (height / 2.0);
		cluster.width = width;
		cluster.height = height;
		cluster.label = label;
		cluster.nodeStyles = nodeStyles!;
		cluster.labelStyles = labelStyles!;
		cluster.colorId = this.colorId(node);
		cluster.labelX = node.x - (label.width / 2.0);
		cluster.labelY = (node.y - (node.height / 2.0)) + this._titleTopMargin;
		node.width = width;
		node.height = height;
		node.isFrame = true;
		return cluster;
	}

	FlowchartClusterDrawing usecaseBoundary(FlowNode node) {
		FlowchartLabelBox label = this._measure.text(node.label, node.labelType, 200.0, this._measure.nodeHtmlLabels, null);
		bool package_ = ((node.usecase == null) ? null : node.usecase!.boundaryType) == "package";
		double tabHeight = package_ ? (label.height + 10.0) : 0.0;
		double width = math.max(node.width, label.width + (package_ ? 20.0 : node.padding));
		double height = package_ ? math.max(node.height, tabHeight + (node.padding * 2.0)) : node.height;
		double x = node.x - (width / 2.0);
		double y = node.y - (height / 2.0);
		double tabWidth = package_ ? math.min(width, math.max(80.0, label.width + 20.0)) : 0.0;
		node.diff = (node.width <= (label.width + node.padding)) ? (((width - node.width) / 2.0) - node.padding) : (-node.padding);
		(String, String) t9592_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9592_t.$1;
		String? labelStyles = t9592_t.$2;
		FlowchartClusterDrawing cluster = FlowchartClusterDrawing();
		cluster.id = node.id;
		cluster.domId = node.domId;
		cluster.shape = node.shape;
		cluster.classes = StringTrim.trimEndString("cluster usecase-system-boundary usecase-system-boundary-${package_ ? "package" : "rect"} ${node.classes}");
		cluster.x = x;
		cluster.y = y;
		cluster.width = width;
		cluster.height = height;
		cluster.boundaryBody = SwimlaneBand.ofDoubleDoubleDoubleDouble(x, y + tabHeight, width, height - tabHeight);
		cluster.boundaryTab = package_ ? (SwimlaneBand.ofDoubleDoubleDoubleDouble(x, y, tabWidth, tabHeight)) : null;
		cluster.label = label;
		cluster.nodeStyles = nodeStyles!;
		cluster.labelStyles = labelStyles!;
		cluster.colorId = this.colorId(node);
		cluster.labelX = package_ ? (x + ((tabWidth - label.width) / 2.0)) : (node.x - (label.width / 2.0));
		cluster.labelY = package_ ? (y + ((tabHeight - label.height) / 2.0)) : (y + this._titleTopMargin);
		node.width = width;
		node.height = height;
		node.isFrame = true;
		return cluster;
	}

	FlowchartClusterDrawing roundedWithTitle(FlowNode node) {
		FlowchartLabelBox label = this._measure.stateClusterLabel(node);
		bool narrow = node.width <= (label.width + node.padding);
		double width = narrow ? (label.width + node.padding) : node.width;
		node.diff = narrow ? (((width - node.width) / 2.0) - node.padding) : (-node.padding);
		double height = node.height;
		double x = node.x - (width / 2.0);
		double y = node.y - (height / 2.0);
		double innerY = ((node.y - (node.height / 2.0)) + label.height) + 2.0;
		double innerHeight = (node.height - label.height) - 6.0;
		double labelX = node.x - (label.width / 2.0);
		double labelY = (y + 1.0) - ((label.html ? 0 : 3).toDouble());
		if (node.unplaced) {
			x = 0.0;
			y = 0.0;
			width = 0.0;
			height = 0.0;
			innerY = 0.0;
			innerHeight = 0.0;
			labelX = 0.0;
			labelY = 0.0;
		}
		(String, String) t9593_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9593_t.$1;
		String? labelStyles = t9593_t.$2;
		FlowchartClusterDrawing cluster = FlowchartClusterDrawing();
		cluster.id = node.id;
		cluster.domId = node.domId;
		cluster.shape = node.shape;
		cluster.classes = node.classes;
		cluster.x = x;
		cluster.y = y;
		cluster.width = width;
		cluster.height = height;
		cluster.inner = (innerY, innerHeight);
		cluster.label = label;
		cluster.nodeStyles = nodeStyles!;
		cluster.labelStyles = labelStyles!;
		cluster.colorId = this.colorId(node);
		cluster.labelX = labelX;
		cluster.labelY = labelY;
		node.width = width;
		node.height = height;
		node.isFrame = true;
		return cluster;
	}

	FlowchartClusterDrawing untitledCluster(FlowNode node, String shape) {
		if (shape == "divider") {
			node.diff = -node.padding;
		}
		(String, String) t9594_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9594_t.$1;
		String? labelStyles = t9594_t.$2;
		FlowchartClusterDrawing cluster = FlowchartClusterDrawing();
		cluster.id = node.id;
		cluster.domId = node.domId;
		cluster.shape = shape;
		cluster.classes = (shape == "noteGroup") ? "note-cluster" : node.classes;
		cluster.x = node.x - (node.width / 2.0);
		cluster.y = node.y - (node.height / 2.0);
		cluster.width = node.width;
		cluster.height = node.height;
		cluster.label = FlowchartLabelBox.empty(this._measure.edgeHtmlLabels);
		cluster.nodeStyles = nodeStyles!;
		cluster.labelStyles = labelStyles!;
		cluster.colorId = (shape == "divider") ? this.colorId(node) : null;
		node.isFrame = true;
		return cluster;
	}

	FlowchartClusterDrawing rectCluster(FlowNode node) {
		FlowchartLabelBox label = this._measure.clusterLabel(node);
		double width = (node.width <= (label.width + node.padding)) ? (label.width + node.padding) : node.width;
		node.diff = (node.width <= (label.width + node.padding)) ? (((width - node.width) / 2.0) - node.padding) : (-node.padding);
		double height = node.height;
		double x = node.x - (width / 2.0);
		double y = node.y - (height / 2.0);
		double labelX = node.x - (label.width / 2.0);
		double labelY = (node.y - (node.height / 2.0)) + this._titleTopMargin;
		if (node.unplaced) {
			x = 0.0;
			y = 0.0;
			width = 0.0;
			height = 0.0;
			labelX = 0.0;
			labelY = 0.0;
		}
		(String, String) t9595_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9595_t.$1;
		String? labelStyles = t9595_t.$2;
		FlowchartClusterDrawing cluster = FlowchartClusterDrawing();
		cluster.id = node.id;
		cluster.domId = node.id;
		cluster.classes = StringTrim.trimEndString("cluster ${node.classes}");
		cluster.x = x;
		cluster.y = y;
		cluster.width = width;
		cluster.height = height;
		cluster.label = label;
		cluster.nodeStyles = nodeStyles!;
		cluster.labelStyles = labelStyles!;
		cluster.colorId = this.colorId(node);
		cluster.labelX = labelX;
		cluster.labelY = labelY;
		node.width = width;
		node.height = height;
		node.isFrame = true;
		return cluster;
	}

	List<(FlowEdge, String, String)> edgesToRender(FlowGraph graph, double yOffset) {
		Graph<FlowNode, FlowEdge> g = graph.g;
		Map<String, List<(FlowEdge, String, String)>> groups = <String, List<(FlowEdge, String, String)>>{};
		List<(FlowEdge, String, String)> result = <(FlowEdge, String, String)>[];
		Int32List t9596_a = g.edges();
		int t9597_o = 0;
		int t9598_n = t9596_a.length;
		for (int t9599_i = 0; t9599_i < t9598_n; t9599_i++) {
			int e = t9596_a[t9597_o + t9599_i];
			{
				g.check.tick();
				FlowEdge edge = g.edge(e);
				String start = g.name(g.edgeV(e));
				String end = g.name(g.edgeW(e));
				String? key = null;
				if (this._mergeSelfLoops && ((key = edge.selfLoopId) != null)) {
					List<List<(FlowEdge, String, String)>?> list = List<List<(FlowEdge, String, String)>?>.filled(1, null);
					if (!(dictionaryTryGetValue<String, List<(FlowEdge, String, String)>>(groups, key!, list, null))) {
						groups[key!] = list[0] = <(FlowEdge, String, String)>[];
					}
					list[0]!.add((edge, start, end));
				} else {
					result.add((edge, start, end));
				}
			}
		}
		for (final List<(FlowEdge, String, String)> segments in groups.values) {
			{
				if (segments.length != 3) {
					listAddRange(result, segments);
					continue;
				}
				segments.sort(((FlowEdge, String, String) a, (FlowEdge, String, String) b) => a.$1.selfLoopOrder.compareTo(b.$1.selfLoopOrder));
				FlowEdge? first = segments[0].$1;
				FlowEdge? middle = segments[1].$1;
				FlowEdge? last = segments[2].$1;
				FlowEdge original = first!.originalEdge ?? (middle!.originalEdge ?? (last!.originalEdge ?? middle!));
				FlowNode? node = g.nodeOrDefault(g.nodeHandle(original.start));
				if (node == null) {
					listAddRange(result, segments);
					continue;
				}
				String side = FlowchartDagre.selfLoopSide(g, node!, segments, original.start, graph.rankDir);
				List<PathPoint> points = FlowchartDagre.selfLoopPoints(node!, side, yOffset, middle!.width);
				(double, double) t9601_t = FlowchartDagre.selfLoopLabelPosition(node!, points, side, yOffset, middle!.width, middle!.height);
				double lx = t9601_t.$1;
				double ly = t9601_t.$2;
				FlowEdge merged = original.clone();
				merged.points = points;
				merged.x = lx;
				merged.y = ly;
				merged.hasPosition = true;
				merged.width = middle!.width;
				merged.height = middle!.height;
				merged.labelBox = middle!.labelBox;
				merged.fromCluster = first!.fromCluster ?? (middle!.fromCluster ?? last!.fromCluster);
				merged.toCluster = first!.toCluster ?? (middle!.toCluster ?? last!.toCluster);
				merged.selfLoopId = null;
				merged.selfLoopOrder = -1;
				merged.originalEdge = null;
				result.add((merged, original.start, original.end));
			}
		}
		return result;
	}

	static String defaultSelfLoopSide(String rankDir) {
		return (rankDir == "BT") ? "bottom" : ((rankDir == "LR") ? "right" : ((rankDir == "RL") ? "left" : "top"));
	}

	static String selfLoopSide(Graph<FlowNode, FlowEdge> g, FlowNode node, List<(FlowEdge, String, String)> segments, String nodeId, String rankDir) {
		List<PathPoint> hints = <PathPoint>[];
		List<String> dummies = <String>[];
		List<(FlowEdge, String, String)> t9602_l = segments;
		int t9603_n = t9602_l.length;
		for (int t9604_i = 0; t9604_i < t9603_n; t9604_i++) {
			(FlowEdge, String, String) t9605_e = t9602_l[t9604_i];
			String start = t9605_e.$2;
			String end = t9605_e.$3;
			{
				if ((start! != nodeId) && (!dummies.contains(start!))) {
					dummies.add(start!);
				}
				if ((end! != nodeId) && (!dummies.contains(end!))) {
					dummies.add(end!);
				}
			}
		}
		List<String> t9606_l = dummies;
		int t9607_n = t9606_l.length;
		for (int t9608_i = 0; t9608_i < t9607_n; t9608_i++) {
			String id = t9606_l[t9608_i];
			{
				FlowNode? dummy = null;
				if ((((dummy = g.nodeOrDefault(g.nodeHandle(id))) != null) && (!dummy!.x.isNaN)) && (!dummy!.y.isNaN)) {
					hints.add(PathPoint.ofDoubleDouble(dummy!.x, dummy!.y));
				}
			}
		}
		if (hints.length == 0) {
			List<(FlowEdge, String, String)> t9610_l = segments;
			int t9611_n = t9610_l.length;
			for (int t9612_i = 0; t9612_i < t9611_n; t9612_i++) {
				(FlowEdge, String, String) t9613_e = t9610_l[t9612_i];
				FlowEdge edge = t9613_e.$1;
				{
					listAddRange(hints, edge!.points ?? (<PathPoint>[]));
				}
			}
		}
		if (hints.length == 0) {
			return FlowchartDagre.defaultSelfLoopSide(rankDir);
		}
		double cx = 0.0;
		double cy = 0.0;
		List<PathPoint> t9614_l = hints;
		int t9615_n = t9614_l.length;
		for (int t9616_i = 0; t9616_i < t9615_n; t9616_i++) {
			PathPoint point = t9614_l[t9616_i];
			{
				cx += point.x / (hints.length.toDouble());
				cy += point.y / (hints.length.toDouble());
			}
		}
		double dx = cx - node.x;
		double dy = cy - node.y;
		if (dx.abs() > dy.abs()) {
			return (dx > 0.0) ? "right" : "left";
		}
		if (dy.abs() > 0.0) {
			return (dy > 0.0) ? "bottom" : "top";
		}
		return FlowchartDagre.defaultSelfLoopSide(rankDir);
	}

	static List<PathPoint> selfLoopPoints(FlowNode node, String side, double yOffset, double labelWidth) {
		double x = node.x;
		double y = node.y - yOffset;
		double halfWidth = node.width / 2.0;
		double halfHeight = node.height / 2.0;
		double maxSpan = math.max(36.0, math.min(100.0, node.width * 0.8));
		double span = MathClamp.clampDoubleDoubleDouble(math.max(labelWidth, node.width * 0.35), 36.0, math.max(36.0, maxSpan));
		double depth = MathClamp.clampDoubleDoubleDouble(math.min(node.width, node.height) * 0.45, 24.0, 48.0);
		if (side == "bottom") {
			double bottom = y + halfHeight;
			return <PathPoint>[PathPoint.ofDoubleDouble(x - (span / 2.0), bottom), PathPoint.ofDoubleDouble(x - (span / 2.0), bottom + depth), PathPoint.ofDoubleDouble(x + (span / 2.0), bottom + depth), PathPoint.ofDoubleDouble(x + (span / 2.0), bottom)];
		} else if (side == "right") {
			double right = x + halfWidth;
			return <PathPoint>[PathPoint.ofDoubleDouble(right, y - (span / 2.0)), PathPoint.ofDoubleDouble(right + depth, y - (span / 2.0)), PathPoint.ofDoubleDouble(right + depth, y + (span / 2.0)), PathPoint.ofDoubleDouble(right, y + (span / 2.0))];
		} else if (side == "left") {
			double left = x - halfWidth;
			return <PathPoint>[PathPoint.ofDoubleDouble(left, y - (span / 2.0)), PathPoint.ofDoubleDouble(left - depth, y - (span / 2.0)), PathPoint.ofDoubleDouble(left - depth, y + (span / 2.0)), PathPoint.ofDoubleDouble(left, y + (span / 2.0))];
		} else {
			double topY = y - halfHeight;
			return <PathPoint>[PathPoint.ofDoubleDouble(x - (span / 2.0), topY), PathPoint.ofDoubleDouble(x - (span / 2.0), topY - depth), PathPoint.ofDoubleDouble(x + (span / 2.0), topY - depth), PathPoint.ofDoubleDouble(x + (span / 2.0), topY)];
		}
	}

	static (double, double) selfLoopLabelPosition(FlowNode node, List<PathPoint> points, String side, double yOffset, double labelWidth, double labelHeight) {
		double Gap = 4.0;
		double x = node.x;
		double y = node.y - yOffset;
		return (side == "bottom") ? (x, (FlowchartDagre.max(points, (PathPoint p) => p.y) + (labelHeight / 2.0)) + 4.0) : ((side == "right") ? ((FlowchartDagre.max(points, (PathPoint p) => p.x) + (labelWidth / 2.0)) + 4.0, y) : ((side == "left") ? ((FlowchartDagre.min(points, (PathPoint p) => p.x) - (labelWidth / 2.0)) - 4.0, y) : (x, (FlowchartDagre.min(points, (PathPoint p) => p.y) - (labelHeight / 2.0)) - 4.0)));
	}

	static double max(List<PathPoint> points, double Function(PathPoint) value) {
		if (points.length == 0) {
			throw StateError("Sequence contains no elements");
		}
		double max = value(points[0]);
		for (int i = 1; i < points.length; i++) {
			double next = value(points[i]);
			if ((next > max) || max.isNaN) {
				max = next;
			}
		}
		return max;
	}

	static double min(List<PathPoint> points, double Function(PathPoint) value) {
		if (points.length == 0) {
			throw StateError("Sequence contains no elements");
		}
		double min = value(points[0]);
		for (int i = 1; i < points.length; i++) {
			double next = value(points[i]);
			if ((next < min) || next.isNaN) {
				min = next;
			}
		}
		return min;
	}

	static String? firstStroke(List<String> styles) {
		List<String> t9618_l = styles;
		int t9619_n = t9618_l.length;
		for (int t9620_i = 0; t9620_i < t9619_n; t9620_i++) {
			String style = t9618_l[t9620_i];
			{
				if (style.startsWith("stroke:")) {
					return style;
				}
			}
		}
		return null;
	}

	FlowchartEdgeDrawing placedEdge(FlowEdge edge, FlowNode? tail, FlowNode? head) {
		return this.insertEdge(edge, tail, head, true, null);
	}

	FlowchartEdgeDrawing insertEdge(FlowEdge edge, FlowNode? tail, FlowNode? head, bool placed, List<PathPoint>? docked) {
		String look = placed ? "" : this._measure.look;
		List<PathPoint> original = edge.points ?? (<PathPoint>[]);
		List<PathPoint> points = (docked == null) ? (<PathPoint>[...original]) : (<PathPoint>[...docked!]);
		bool changed = false;
		if (((((tail != null) && (head != null)) && FlowchartDagre.hasIntersect(tail!)) && FlowchartDagre.hasIntersect(head!)) && (points.length >= 3)) {
			List<PathPoint> inner = ListMembers.getRange<PathPoint>(points, 1, points.length - 2);
			points = <PathPoint>[FlowchartDagre.intersect(tail!, inner[0]), ...inner, FlowchartDagre.intersect(head!, inner[inner.length - 1])];
		}
		List<PathPoint?> dataPoints = edge.keepsPoints ? (List<PathPoint?>.of(points, growable: false)) : (<PathPoint?>[]);
		List<FlowchartDagreClusterInfo?> to = List<FlowchartDagreClusterInfo?>.filled(1, null);
		String? toCluster = null;
		FlowNode? toNode = null;
		if ((((toCluster = edge.toCluster) != null) && (dictionaryTryGetValue<String, FlowchartDagreClusterInfo>(this._clusterDb, toCluster!, to, null))) && ((toNode = to[0]!.node) != null)) {
			points = FlowchartDagre.cutPathAtIntersect(original, toNode!);
			changed = true;
		}
		List<FlowchartDagreClusterInfo?> from = List<FlowchartDagreClusterInfo?>.filled(1, null);
		String? fromCluster = null;
		FlowNode? fromNode = null;
		if ((((fromCluster = edge.fromCluster) != null) && (dictionaryTryGetValue<String, FlowchartDagreClusterInfo>(this._clusterDb, fromCluster!, from, null))) && ((fromNode = from[0]!.node) != null)) {
			listReverse(points);
			points = FlowchartDagre.cutPathAtIntersect(points, fromNode!);
			listReverse(points);
			changed = true;
		}
		int curve = CurveNames.parse(edge.curve);
		String data = "";
		if (points.length > 0) {
			this._path = this._path ?? StringBuffer();
			EdgePath.write(List<PathPoint?>.of(points, growable: false), 0, points.length, curve, edge.arrowTypeStart, edge.arrowTypeEnd, this._path!);
			data = this._path!.toString();
			(this._path!..clear());
		}
		HandDrawn? hand = (look == "handDrawn") ? this._measure.handDrawn : null;
		RoughDrawable? drawable = null;
		if ((hand != null) && (data.length > 0)) {
			RoughOptions options = hand!.defaults().copy();
			options.roughness = 0.3;
			drawable = RoughGenerator.path(data, options);
		}
		String drawn = (drawable != null) ? RoughSvg.drawnPath(drawable!, drawable!.sets[0]) : data;
		String? animation = null;
		String classes = " ${FlowchartDagre.strokeClasses(edge)}${(hand != null) ? " transition" : ""}${(edge.classes.length > 0) ? " ${edge.classes}" : ""}${((animation = edge.animationClass) != null) ? " ${animation!}" : ""}";
		bool useMargin = (!edge.animated) && (look == "neo");
		String? markerStart = EdgeMarkers.markerId(this._measure.svgId, this._measure.diagramType, edge.arrowTypeStart, 0, useMargin);
		String? markerEnd = EdgeMarkers.markerId(this._measure.svgId, this._measure.diagramType, edge.arrowTypeEnd, 1, useMargin);
		String pathStyle = (hand != null) ? FlowchartStyles.concatEach(edge.styles, ";", "") : FlowchartStyles.edgeStyle(edge.cssCompiledStyles, edge.styles);
		String? strokeColor = (look == "handDrawn") ? FlowchartDagre.firstStroke(edge.styles) : FlowchartStyles.strokeColor(pathStyle);
		List<ColoredMarker> colored = <ColoredMarker>[];
		if (!CharIsWhiteSpace.isNullOrWhiteSpace(strokeColor)) {
			markerStart = FlowchartDagre.colored(markerStart, edge.arrowTypeStart, strokeColor!, colored);
			markerEnd = FlowchartDagre.colored(markerEnd, edge.arrowTypeEnd, strokeColor!, colored);
		}
		if ((points.length > 0) && (!FlowchartDagre.isLabelCoordinateInPath(points[points.length ~/ 2], data))) {
			changed = true;
		}
		double labelX = edge.x;
		double labelY = edge.y;
		if (((changed && (!placed)) && (points.length > 0)) && (original.length > 0)) {
			PathPoint updatedMid = FlowchartDagre.calcLabelPosition(points);
			PathPoint originalMid = FlowchartDagre.calcLabelPosition(original);
			labelX = edge.x + (updatedMid.x - originalMid.x);
			labelY = edge.y + (updatedMid.y - originalMid.y);
		}
		FlowEdgeStep? step = null;
		FlowchartEdgeDrawing t9626_new = FlowchartEdgeDrawing();
		t9626_new.id = edge.id;
		t9626_new.index = edge.index;
		t9626_new.start = edge.start;
		t9626_new.end = edge.end;
		t9626_new.pathData = drawn;
		t9626_new.pathBounds = (drawn.length > 0) ? PathBounds.measureString(drawn) : ShapeBounds.none;
		t9626_new.classes = classes;
		t9626_new.markerStart = markerStart;
		t9626_new.markerEnd = markerEnd;
		t9626_new.coloredMarkers = colored;
		t9626_new.pathStyle = pathStyle;
		t9626_new.labelStyles = FlowchartStyles.concatEach(edge.styles, ";", "");
		t9626_new.invisible = edge.stroke == 3;
		t9626_new.thick = edge.stroke == 1;
		t9626_new.label = edge.labelBox;
		t9626_new.labelX = labelX;
		t9626_new.labelY = labelY + (this._titleTotalMargin / 2.0);
		t9626_new.terminals = this.terminalLabels(edge, changed ? points : original);
		t9626_new.dataPoints = dataPoints.cast<PathPoint>();
		FlowEdgeStep? t9627_p;
		t9626_new.linePoints = (((t9627_p = edge.step) != null) && (t9627_p!.showNumber == true)) ? EdgePath.lineData(List<PathPoint?>.of(points, growable: false), 0, points.length, curve) : (<PathPoint>[]);
		t9626_new.step = ((step = edge.step) != null) ? this.stepMarks(step!, data, strokeColor ?? this._measure.lineColor) : null;
		t9626_new.strokePaint = FlowchartDagre.paintString(strokeColor ?? this._measure.lineColor);
		return t9626_new;
	}

	FlowchartEdgeStep stepMarks(FlowEdgeStep step, String pathData, String? color) {
		String? paint = FlowchartDagre.paintString(color);
		String badgeFill = paint ?? "#333333";
		FlowchartEdgeStep t9630_new = FlowchartEdgeStep(step.step, ((step.step - 1).toDouble()) * step.duration, step.duration, ((math.max(step.count, step.step) - 1).toDouble()) * step.duration, pathData, paint, step.showNumber);
		t9630_new.badgeFill = badgeFill;
		t9630_new.badgeText = FlowchartStepBadges.textColor(badgeFill, this._measure.badgeTextColors);
		t9630_new.count = math.max(step.count, step.step);
		return t9630_new;
	}

	static String? paintString(String? color) {
		String? stroke = ((color != null) && color!.startsWith("stroke:")) ? color!.substring("stroke:".length, color!.length) : color;
		String? bare = (stroke == null) ? null : StringTrim.trimString(stroke!);
		return ((bare != null) && SvgValues.isAllowedPaint(chars(bare!), 0, bare!.length)) ? bare! : null;
	}

	List<FlowchartTerminalLabel> terminalLabels(FlowEdge edge, List<PathPoint> path) {
		List<FlowchartTerminalLabel> labels = <FlowchartTerminalLabel>[];
		void add(String? text, String key, String position, String? arrowType) {
			if ((text ?? "").isEmpty) {
				return;
			}
			FlowchartFont font = FlowchartFont(this._measure.font.measurer, this._measure.font.family, 11.0);
			font.checkpoint = this._measure.font.checkpoint;
			FlowchartLabelBox box = this._measure.text(text!, 1, double.infinity, this._measure.edgeHtmlLabels, font);
			double x = edge.x;
			double y = edge.y;
			Map<String, PathPoint>? centers = edge.terminalLabelCenters;
			List<PathPoint?> center = List<PathPoint?>.filled(1, null);
			if ((centers != null) && (dictionaryTryGetValue<String, PathPoint>(centers!, key, center, PathPoint()))) {
				double t9631_d = center[0]!.x;
				double t9632_d = center[0]!.y;
				x = t9631_d;
				y = t9632_d;
			} else if (path.length > 0) {
				PathPoint at = FlowchartDagre.terminalLabelPosition((((arrowType ?? "").isEmpty) ? 0 : 10).toDouble(), position, path);
				double t9633_d = at.x;
				double t9634_d = at.y;
				x = t9633_d;
				y = t9634_d;
			}
			labels.add(FlowchartTerminalLabel(box, x, y));
		}
		add(edge.startLabelLeft, "startLeft", "start_left", edge.arrowTypeStart);
		add(edge.startLabelRight, "startRight", "start_right", edge.arrowTypeStart);
		add(edge.endLabelLeft, "endLeft", "end_left", edge.arrowTypeEnd);
		add(edge.endLabelRight, "endRight", "end_right", edge.arrowTypeEnd);
		return labels;
	}

	static PathPoint terminalLabelPosition(double markerSize, String position, List<PathPoint> path) {
		List<PathPoint> points = List.of(path);
		if ((!(position == "start_left")) && (!(position == "start_right"))) {
			listReverse(points);
		}
		PathPoint center = FlowchartDagre.pointAlong(points, 25.0 + markerSize);
		double d = 10.0 + (markerSize * 0.5);
		double angle = JsMath.atan2(points[0].y - center.y, points[0].x - center.x);
		double turn = (position == "start_left") ? (angle + 3.141592653589793) : ((position == "end_right") ? (angle - 3.141592653589793) : angle);
		return PathPoint.ofDoubleDouble((JsMath.sin(turn) * d) + ((points[0].x + center.x) / 2.0), ((-JsMath.cos(turn)) * d) + ((points[0].y + center.y) / 2.0));
	}

	static String? colored(String? markerId, String arrowType, String color, List<ColoredMarker> colored) {
		String paint = StringTrim.trimString(color);
		if ((markerId == null) || (!SvgValues.isAllowedPaint(chars(paint), 0, paint.length))) {
			return markerId;
		}
		Uint16List chars_ = Uint16List(color.length);
		for (int i = 0; i < color.length; i++) {
			chars_[i] = CharIsAscii.isAsciiLetterOrDigit(color.codeUnitAt(i)) ? color.codeUnitAt(i) : 95;
		}
		ArrowMarker? t9635_p;
		ColoredMarker marker = ColoredMarker(markerId!, "${markerId!}_${String.fromCharCodes(chars_, 0, chars_.length)}", paint, ((t9635_p = EdgeMarkers.findArrowType(arrowType)) != null) && (t9635_p!.fill == true));
		colored.add(marker);
		return marker.id;
	}

	String? colorId(FlowNode node) {
		int? t9637_p = null;
		return ((this._measure.colorSlots > 0) && ((t9637_p = node.colorIndex) != null)) ? "color-${(t9637_p!.remainder(this._measure.colorSlots)).toString()}" : null;
	}

	static String strokeClasses(FlowEdge edge) {
		int t9638_s;
		return "${((t9638_s = edge.stroke) == 1) ? "edge-thickness-thick" : ((t9638_s == 3) ? "edge-thickness-invisible" : "edge-thickness-normal")}${(edge.pattern == "dashed") ? " edge-pattern-dashed" : (((edge.pattern == "dotted") || (edge.stroke == 2)) ? " edge-pattern-dotted" : " edge-pattern-solid")}";
	}

	static bool hasIntersect(FlowNode node) {
		return node.isFrame || (node.geometry != null);
	}

	static PathPoint intersect(FlowNode node, PathPoint point) {
		ShapePoint center = ShapePoint.ofDoubleDouble(node.x, node.y);
		ShapePoint target = ShapePoint.ofDoubleDouble(point.x, point.y);
		ShapeGeometry? geometry = null;
		ShapePoint found = (((geometry = node.geometry) != null) && (!node.isFrame)) ? geometry!.intersectFrom(center, target) : ShapeIntersect.rectPoint(center, node.width, node.height, target);
		return PathPoint.ofDoubleDouble(found.x, found.y);
	}

	static bool sharesColumn(PathPoint a, PathPoint b) {
		return (a.x - b.x).abs() < 0.5;
	}

	static bool sharesRow(PathPoint a, PathPoint b) {
		return (a.y - b.y).abs() < 0.5;
	}

	static bool coincides(PathPoint a, PathPoint b) {
		return FlowchartDagre.sharesColumn(a, b) && FlowchartDagre.sharesRow(a, b);
	}

	static List<PathPoint> swimlaneDock(List<PathPoint> points, FlowNode tail, FlowNode head, String? arrowTypeEnd) {
		if (points.length == 2) {
			PathPoint first = points[0];
			PathPoint last = points[1];
			return (FlowchartDagre.sharesColumn(first, last) || FlowchartDagre.sharesRow(first, last)) ? (<PathPoint>[FlowchartDagre.intersect(tail, first), FlowchartDagre.intersect(head, last)]) : (<PathPoint>[FlowchartDagre.intersect(tail, last), FlowchartDagre.intersect(head, first)]);
		}
		List<PathPoint> inner = ListMembers.getRange<PathPoint>(points, 1, points.length - 2);
		PathPoint firstInner = inner[0];
		PathPoint lastInner = inner[inner.length - 1];
		PathPoint newFirst = FlowchartDagre.intersect(tail, firstInner);
		PathPoint originalLast = points[points.length - 1];
		PathPoint candidateLast = FlowchartDagre.intersect(head, lastInner);
		PathPoint before = (inner.length >= 2) ? inner[inner.length - 2] : points[0];
		PathPoint newLast = FlowchartDagre.dockFinalPoint(originalLast, lastInner, before, candidateLast);
		double? t9640_p;
		double pullBack = (((t9640_p = MarkerOffsets.lineOffset(arrowTypeEnd)) != null) && t9640_p!.isFinite) ? t9640_p! : 0.0;
		PathPoint? finalPoint = FlowchartDagre.finalDockPoint(originalLast, lastInner, newLast, pullBack);
		bool firstIsDuplicate = ((newFirst.x - firstInner.x).abs() < 0.5) && ((newFirst.y - firstInner.y).abs() < 0.5);
		List<PathPoint> result = <PathPoint>[];
		if (!firstIsDuplicate) {
			result.add(newFirst);
		}
		listAddRange(result, inner);
		if (finalPoint != null) {
			result.add(finalPoint!);
		}
		return result;
	}

	static PathPoint dockFinalPoint(PathPoint originalLast, PathPoint lastInner, PathPoint before, PathPoint candidate) {
		bool wasOrthogonal = FlowchartDagre.sharesColumn(originalLast, lastInner) || FlowchartDagre.sharesRow(originalLast, lastInner);
		bool keepsArrivalAxis = (FlowchartDagre.sharesColumn(originalLast, lastInner) && (!FlowchartDagre.sharesRow(originalLast, lastInner))) ? FlowchartDagre.sharesColumn(candidate, lastInner) : ((FlowchartDagre.sharesRow(originalLast, lastInner) && (!FlowchartDagre.sharesColumn(originalLast, lastInner))) ? FlowchartDagre.sharesRow(candidate, lastInner) : (FlowchartDagre.sharesColumn(candidate, lastInner) || FlowchartDagre.sharesRow(candidate, lastInner)));
		if (wasOrthogonal && (!keepsArrivalAxis)) {
			return originalLast;
		}
		(PathPoint, PathPoint) t9641_t = FlowchartDagre.coincides(originalLast, lastInner) ? (lastInner, before) : (originalLast, lastInner);
		PathPoint heading = t9641_t.$1;
		PathPoint from = t9641_t.$2;
		if ((((heading.x - from.x) * (candidate.x - lastInner.x)) + ((heading.y - from.y) * (candidate.y - lastInner.y))) < 0.0) {
			return lastInner;
		}
		if (FlowchartDagre.sharesRow(heading, from) && (!FlowchartDagre.sharesColumn(heading, from))) {
			return PathPoint.ofDoubleDouble(candidate.x, lastInner.y);
		}
		return (FlowchartDagre.sharesColumn(heading, from) && (!FlowchartDagre.sharesRow(heading, from))) ? (PathPoint.ofDoubleDouble(lastInner.x, candidate.y)) : candidate;
	}

	static PathPoint? finalDockPoint(PathPoint originalLast, PathPoint lastInner, PathPoint newLast, double minLength) {
		bool turned = !FlowchartDagre.coincides(originalLast, lastInner);
		double length = JsMath.hypot(newLast.x - lastInner.x, newLast.y - lastInner.y);
		if (length >= math.max(0.5, minLength)) {
			return newLast;
		}
		return (turned && (length >= 0.5)) ? originalLast : null;
	}

	static bool outsideNode(FlowNode node, PathPoint point) {
		return ((point.x - node.x).abs() >= (node.width / 2.0)) || ((point.y - node.y).abs() >= (node.height / 2.0));
	}

	static PathPoint intersection(FlowNode node, PathPoint outside, PathPoint inside) {
		double x = node.x;
		double y = node.y;
		double w = node.width / 2.0;
		double h = node.height / 2.0;
		double q = (outside.y - inside.y).abs();
		double r = (outside.x - inside.x).abs();
		if (((y - outside.y).abs() * w) > ((x - outside.x).abs() * h)) {
			double qq = (inside.y < outside.y) ? ((outside.y - h) - y) : ((y - h) - outside.y);
			double rr = (r * qq) / q;
			double resX = (inside.x < outside.x) ? (inside.x + rr) : ((inside.x - r) + rr);
			double resY = (inside.y < outside.y) ? ((inside.y + q) - qq) : ((inside.y - q) + qq);
			if (rr == 0.0) {
				resX = outside.x;
				resY = outside.y;
			}
			if (r == 0.0) {
				resX = outside.x;
			}
			if (q == 0.0) {
				resY = outside.y;
			}
			return PathPoint.ofDoubleDouble(resX, resY);
		}
		double side = (inside.x < outside.x) ? ((outside.x - w) - x) : ((x - w) - outside.x);
		double dq = (q * side) / r;
		double sx = (inside.x < outside.x) ? ((inside.x + r) - side) : ((inside.x - r) + side);
		double sy = (inside.y < outside.y) ? (inside.y + dq) : (inside.y - dq);
		if (side == 0.0) {
			sx = outside.x;
			sy = outside.y;
		}
		if (r == 0.0) {
			sx = outside.x;
		}
		if (q == 0.0) {
			sy = outside.y;
		}
		return PathPoint.ofDoubleDouble(sx, sy);
	}

	static List<PathPoint> cutPathAtIntersect(List<PathPoint> input, FlowNode boundary) {
		List<PathPoint> points = <PathPoint>[];
		if (input.length == 0) {
			return points;
		}
		PathPoint lastOutside = input[0];
		bool isInside = false;
		List<PathPoint> t9642_l = input;
		int t9643_n = t9642_l.length;
		for (int t9644_i = 0; t9644_i < t9643_n; t9644_i++) {
			PathPoint point = t9642_l[t9644_i];
			{
				if ((!FlowchartDagre.outsideNode(boundary, point)) && (!isInside)) {
					PathPoint inter = FlowchartDagre.intersection(boundary, lastOutside, point);
					if (!points.any((PathPoint p) => (p.x == inter.x) && (p.y == inter.y))) {
						points.add(inter);
					}
					isInside = true;
				} else {
					lastOutside = point;
					if (!isInside) {
						points.add(point);
					}
				}
			}
		}
		return points;
	}

	static PathPoint calcLabelPosition(List<PathPoint> points) {
		if (points.length == 1) {
			return points[0];
		}
		double total = 0.0;
		for (int i = 1; i < points.length; i++) {
			total += FlowchartDagre.distance(points[i], points[i - 1]);
		}
		return FlowchartDagre.pointAlong(points, total / 2.0);
	}

	static PathPoint pointAlong(List<PathPoint> points, double distance) {
		double remaining = distance;
		for (int i = 1; i < points.length; i++) {
			PathPoint previous = points[i - 1];
			PathPoint point = points[i];
			double vector = FlowchartDagre.distance(point, previous);
			if (vector == 0.0) {
				return previous;
			}
			if (vector < remaining) {
				remaining -= vector;
				continue;
			}
			double ratio = remaining / vector;
			if (ratio <= 0.0) {
				return previous;
			}
			if (ratio >= 1.0) {
				return point;
			}
			return PathPoint.ofDoubleDouble(FlowchartDagre.round5(((1.0 - ratio) * previous.x) + (ratio * point.x)), FlowchartDagre.round5(((1.0 - ratio) * previous.y) + (ratio * point.y)));
		}
		return (points.length > 0) ? points[points.length - 1] : (PathPoint());
	}

	static double distance(PathPoint a, PathPoint b) {
		return math.sqrt(JsMath.pow(b.x - a.x, 2.0) + JsMath.pow(b.y - a.y, 2.0));
	}

	static double round5(double value) {
		return FlowchartDagre.jsRound(value * 100000.0) / 100000.0;
	}

	static double jsRound(double value) {
		return (value + 0.5).floorToDouble();
	}

	static bool isLabelCoordinateInPath(PathPoint point, String data) {
		int t9645_b = data.length;
		StringBuffer rounded = StringBuffer();
		int i = 0;
		while (i < data.length) {
			if (!CharIsAscii.isAsciiDigit(data.codeUnitAt(i))) {
				(rounded..writeCharCode(data.codeUnitAt(i)));
				i++;
				continue;
			}
			int start = i;
			while ((i < data.length) && CharIsAscii.isAsciiDigit(data.codeUnitAt(i))) {
				i++;
			}
			if ((((i + 1) < data.length) && (data.codeUnitAt(i) == 46)) && CharIsAscii.isAsciiDigit(data.codeUnitAt(i + 1))) {
				i++;
				while ((i < data.length) && CharIsAscii.isAsciiDigit(data.codeUnitAt(i))) {
					i++;
				}
				Uint16List number_a = chars(data);
				int number_o = start;
				int number_n = i - start;
				Float64List exact = Float64List(1);
				double value = JsNumberParse.tryExact(number_a, number_o, number_n, exact) ? exact[0] : (doubleParseSpan(number_a, number_o, number_n, 231));
				(rounded..write(JsNumber.toString_(FlowchartDagre.jsRound(value)) ?? ""));
			} else {
				StringBuilderMembers.append(rounded, data, start, i - start);
			}
		}
		String text = rounded.toString();
		return text.contains(JsNumber.toString_(FlowchartDagre.jsRound(point.x))) || text.contains(JsNumber.toString_(FlowchartDagre.jsRound(point.y)));
	}
}
