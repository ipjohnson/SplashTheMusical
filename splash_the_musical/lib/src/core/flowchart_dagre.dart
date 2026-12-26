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
		List<FlowNode> t9303_l = nodes;
		int t9304_n = t9303_l.length;
		for (int t9305_i = 0; t9305_i < t9304_n; t9305_i++) {
			FlowNode node = t9303_l[t9305_i];
			{
				g.check.tick();
				int v = g.setNode(node.id, node.clone());
				if (!((node.parentId ?? "").isEmpty)) {
					g.setParent(v, g.ensureNode(node.parentId!));
				}
			}
		}
		List<FlowEdge> t9306_l = edges;
		int t9307_n = t9306_l.length;
		for (int t9308_i = 0; t9308_i < t9307_n; t9308_i++) {
			FlowEdge edge = t9306_l[t9308_i];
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
		List<String?> t9309_a = <String?>[special1, special2];
		int t9310_o = 0;
		int t9311_n = 2;
		for (int t9312_i = 0; t9312_i < t9311_n; t9312_i++) {
			String special = t9309_a[t9310_o + t9312_i]!;
			{
				FlowNode t9313_new = FlowNode();
				t9313_new.id = special;
				t9313_new.domId = special;
				t9313_new.parentId = (node == null) ? null : node!.parentId;
				t9313_new.shape = "labelRect";
				t9313_new.padding = 0.0;
				t9313_new.width = 10.0;
				t9313_new.height = 10.0;
				t9313_new.isDummy = true;
				int s = g.setNode(special, t9313_new);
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
		int t9314_p = 0;
		return ((id != null) && ((t9314_p = g.nodeHandle(id!)) >= 0)) && g.hasChildren(t9314_p);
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
		List<String?> t9315_a = children;
		int t9316_o = 0;
		int t9317_n = children.length;
		for (int t9318_i = 0; t9318_i < t9317_n; t9318_i++) {
			String child = t9315_a[t9316_o + t9318_i]!;
			{
				listAddRange(result, this.extractDescendants(child, g));
			}
		}
		return result;
	}

	static int commonEdgeCount(Graph<FlowNode, FlowEdge> g, String? id1, String? id2) {
		Int32List edges = g.edges();
		int count = 0;
		Int32List t9319_a = edges;
		int t9320_o = 0;
		int t9321_n = edges.length;
		for (int t9322_i = 0; t9322_i < t9321_n; t9322_i++) {
			int e = t9319_a[t9320_o + t9322_i];
			{
				g.check.tick();
				String v = g.name(g.edgeV(e));
				String w = g.name(g.edgeW(e));
				if ((v != id1) && (w != id1)) {
					continue;
				}
				String? pv = (v == id1!) ? id2 : v;
				String pw = w;
				Int32List t9323_a = edges;
				int t9324_o = 0;
				int t9325_n = edges.length;
				for (int t9326_i = 0; t9326_i < t9325_n; t9326_i++) {
					int f = t9323_a[t9324_o + t9326_i];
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
		List<String?> t9327_a = children;
		int t9328_o = 0;
		int t9329_n = children.length;
		for (int t9330_i = 0; t9330_i < t9329_n; t9330_i++) {
			String child = t9327_a[t9328_o + t9330_i]!;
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
		Int32List t9331_a = g.nodes();
		int t9332_o = 0;
		int t9333_n = t9331_a.length;
		for (int t9334_i = 0; t9334_i < t9333_n; t9334_i++) {
			int v = t9331_a[t9332_o + t9334_i];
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
		Int32List t9335_a = g.nodes();
		int t9336_o = 0;
		int t9337_n = t9335_a.length;
		for (int t9338_i = 0; t9338_i < t9337_n; t9338_i++) {
			int v = t9335_a[t9336_o + t9338_i];
			{
				g.check.tick();
				if (!g.hasChildren(v)) {
					continue;
				}
				String id = g.name(v);
				Int32List t9339_a = g.edges();
				int t9340_o = 0;
				int t9341_n = t9339_a.length;
				for (int t9342_i = 0; t9342_i < t9341_n; t9342_i++) {
					int e = t9339_a[t9340_o + t9342_i];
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
		List<String> t9343_l = List.of(<String>[...(this._clusterDb.keys)]);
		int t9344_n = t9343_l.length;
		for (int t9345_i = 0; t9345_i < t9344_n; t9345_i++) {
			String id = t9343_l[t9345_i];
			{
				FlowchartDagreClusterInfo cluster = dictionaryGet<String, FlowchartDagreClusterInfo>(this._clusterDb, id);
				String? nonClusterChild = cluster.id;
				String? parent = FlowchartDagre.parentName(g, nonClusterChild);
				List<FlowchartDagreClusterInfo?> parentCluster = List<FlowchartDagreClusterInfo?>.filled(1, null);
				if ((((parent != id) && (parent != null)) && (dictionaryTryGetValue<String, FlowchartDagreClusterInfo>(this._clusterDb, parent!, parentCluster, null))) && (!parentCluster[0]!.externalConnections)) {
					cluster.id = parent!;
				}
				bool hasDirectOutgoingEdge = false;
				Int32List t9346_a = g.edges();
				int t9347_o = 0;
				int t9348_n = t9346_a.length;
				for (int t9349_i = 0; t9349_i < t9348_n; t9349_i++) {
					int e = t9346_a[t9347_o + t9349_i];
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
		Int32List t9351_a = g.edges();
		int t9352_o = 0;
		int t9353_n = t9351_a.length;
		for (int t9354_i = 0; t9354_i < t9353_n; t9354_i++) {
			int e = t9351_a[t9352_o + t9354_i];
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
		List<String?> t9357_a = nodes;
		int t9358_o = 0;
		int t9359_n = nodes.length;
		for (int t9360_i = 0; t9360_i < t9359_n; t9360_i++) {
			String node = t9357_a[t9358_o + t9360_i]!;
			{
				g.check.tick();
				hasChildren |= FlowchartDagre.hasChildren(g, node);
			}
		}
		if (!hasChildren) {
			return;
		}
		List<String?> t9361_a = nodes;
		int t9362_o = 0;
		int t9363_n = nodes.length;
		for (int t9364_i = 0; t9364_i < t9363_n; t9364_i++) {
			String node = t9361_a[t9362_o + t9364_i]!;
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
				FlowNode t9365_new = FlowNode();
				t9365_new.id = node;
				t9365_new.clusterNode = true;
				t9365_new.clusterData = cluster[0]!.clusterData;
				t9365_new.graph = clusterGraph;
				g.setNode(node, t9365_new);
			}
		}
		Int32List t9366_a = g.nodes();
		int t9367_o = 0;
		int t9368_n = t9366_a.length;
		for (int t9369_i = 0; t9369_i < t9368_n; t9369_i++) {
			int v = t9366_a[t9367_o + t9369_i];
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
		List<String> t9373_l = nodes;
		int t9374_n = t9373_l.length;
		for (int t9375_i = 0; t9375_i < t9374_n; t9375_i++) {
			String node = t9373_l[t9375_i];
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
					KeyOrderPairWalker t9376_e = g.nodeEdges(v).getEnumerator();
					while (t9376_e.moveNext()) {
						int e = t9376_e.current;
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
		List<String?> t9377_a = FlowchartDagre.childNames(g, clusterId);
		int t9378_o = 0;
		int t9379_n = t9377_a.length;
		for (int t9380_i = 0; t9380_i < t9379_n; t9380_i++) {
			String child = t9377_a[t9378_o + t9380_i]!;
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
			Int32List t9381_a = nodes;
			int t9382_o = 0;
			int t9383_n = nodes.length;
			for (int t9384_i = 0; t9384_i < t9383_n; t9384_i++) {
				int v = t9381_a[t9382_o + t9384_i];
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
		Int32List t9385_a = g.nodes();
		int t9386_o = 0;
		int t9387_n = t9385_a.length;
		for (int t9388_i = 0; t9388_i < t9387_n; t9388_i++) {
			int v = t9385_a[t9386_o + t9388_i];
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
					(FlowchartDrawing, double) t9391_t = this.renderSubgraph(inner!, node!);
					FlowchartDrawing? drawing = t9391_t.$1;
					double diff = t9391_t.$2;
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
		Int32List t9392_a = g.edges();
		int t9393_o = 0;
		int t9394_n = t9392_a.length;
		for (int t9395_i = 0; t9395_i < t9394_n; t9395_i++) {
			int e = t9392_a[t9393_o + t9395_i];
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
		Int32List t9397_a = g.nodes();
		int t9398_o = 0;
		int t9399_n = t9397_a.length;
		for (int t9400_i = 0; t9400_i < t9399_n; t9400_i++) {
			int v = t9397_a[t9398_o + t9400_i];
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
		Int32List t9401_a = g.edges();
		int t9402_o = 0;
		int t9403_n = t9401_a.length;
		for (int t9404_i = 0; t9404_i < t9403_n; t9404_i++) {
			int e = t9401_a[t9402_o + t9404_i];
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
		Int32List t9405_a = g.nodes();
		int t9406_o = 0;
		int t9407_n = t9405_a.length;
		for (int t9408_i = 0; t9408_i < t9407_n; t9408_i++) {
			int v = t9405_a[t9406_o + t9408_i];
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
		Int32List t9410_a = g.edges();
		int t9411_o = 0;
		int t9412_n = t9410_a.length;
		for (int t9413_i = 0; t9413_i < t9412_n; t9413_i++) {
			int e = t9410_a[t9411_o + t9413_i];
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
					List<PathPoint> t9414_l = routedPoints!;
					int t9415_n = t9414_l.length;
					for (int t9416_i = 0; t9416_i < t9415_n; t9416_i++) {
						PathPoint point = t9414_l[t9416_i];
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
		Int32List t9417_a = g.nodes();
		int t9418_o = 0;
		int t9419_n = t9417_a.length;
		for (int t9420_i = 0; t9420_i < t9419_n; t9420_i++) {
			int v = t9417_a[t9418_o + t9420_i];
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
		List<int> t9424_l = FlowchartDagre.sortNodesByHierarchy(g);
		int t9425_n = t9424_l.length;
		for (int t9426_i = 0; t9426_i < t9425_n; t9426_i++) {
			int v = t9424_l[t9426_i];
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
					FlowchartNodeDrawing t9428_new = FlowchartNodeDrawing();
					t9428_new.id = node!.id;
					t9428_new.domId = node!.id;
					t9428_new.x = (node!.x + node!.diff) - (node!.width / 2.0);
					t9428_new.y = (node!.y - (node!.height / 2.0)) - 8.0;
					t9428_new.subgraph = node!.drawing;
					drawing.nodes.add(t9428_new);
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
		List<(FlowEdge, String, String)> t9429_l = this.edgesToRender(graph, offset);
		int t9430_n = t9429_l.length;
		for (int t9431_i = 0; t9431_i < t9430_n; t9431_i++) {
			(FlowEdge, String, String) t9432_e = t9429_l[t9431_i];
			FlowEdge edge = t9432_e.$1;
			String start = t9432_e.$2;
			String end = t9432_e.$3;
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
			Int32List t9434_a = g.nodes();
			int t9435_o = 0;
			int t9436_n = t9434_a.length;
			for (int t9437_i = 0; t9437_i < t9436_n; t9437_i++) {
				int v = t9434_a[t9435_o + t9437_i];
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
			FlowchartNodeDrawing t9441_new = FlowchartNodeDrawing();
			t9441_new.id = "${node.id}-background";
			t9441_new.domId = "${node.domId}-background";
			t9441_new.classes = StringTrim.trimEndString("node ${node.classes}");
			t9441_new.x = nodeDrawing.x;
			t9441_new.y = nodeDrawing.y;
			t9441_new.geometry = background!;
			t9441_new.labels = node.labels;
			t9441_new.labelGroups = node.labelGroups;
			t9441_new.nodeStyles = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.backgroundStyles).$1;
			t9441_new.colorId = nodeDrawing.colorId;
			t9441_new.isBackground = true;
			drawing.backgrounds.add(t9441_new);
		}
	}

	FlowchartNodeDrawing nodeDrawing(FlowNode node) {
		(String, String) t9442_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9442_t.$1;
		String? labelStyles = t9442_t.$2;
		FlowchartNodeDrawing t9443_new = FlowchartNodeDrawing();
		t9443_new.id = node.id;
		t9443_new.domId = node.domId;
		t9443_new.classes = node.isGroup ? "node cluster" : (FlowchartDagre.pictureClasses(node.shape) ?? StringTrim.trimEndString("${this.roughNodeClass(node) ? "rough-node " : "node "}${node.classes}"));
		t9443_new.x = node.x;
		t9443_new.y = node.y;
		t9443_new.geometry = node.geometry;
		t9443_new.label = node.labelBox;
		t9443_new.labels = node.labels;
		t9443_new.labelGroups = node.labelGroups;
		t9443_new.nodeStyles = nodeStyles!;
		t9443_new.labelStyles = labelStyles!;
		String t9444_p;
		t9443_new.colorId = ((((((t9444_p = node.shape) == "collapsedGroup") || (t9444_p == "classBox")) || (t9444_p == "erBox")) || (t9444_p == "requirementBox")) || (node.usecase != null)) ? this.colorId(node) : null;
		t9443_new.linked = node.link != null;
		t9443_new.icon = ((node.vertex == null) ? null : node.vertex!.icon) ?? ((node.usecase == null) ? null : node.usecase!.icon);
		t9443_new.iconColor = (((node.vertex == null) ? null : node.vertex!.icon) == null) ? null : FlowchartStyles.styleValue(node.cssCompiledStyles, node.cssStyles, "stroke");
		t9443_new.image = (node.vertex == null) ? null : node.vertex!.image;
		t9443_new.isGroup = node.isGroup;
		t9443_new.isDummy = node.isDummy;
		return t9443_new;
	}

	static String? pictureClasses(String shape) {
		return ((((shape == "icon") || (shape == "iconCircle")) || (shape == "iconRounded")) || (shape == "iconSquare")) ? "icon-shape default" : ((shape == "imageSquare") ? "image-shape default" : null);
	}

	bool roughNodeClass(FlowNode node) {
		String t9445_p;
		return (this._measure.handDrawn != null) && (!((((((((((t9445_p = node.shape) == "stateStart") || (t9445_p == "stateEnd")) || (t9445_p == "rectWithTitle")) || (t9445_p == "labelRect")) || (t9445_p == "icon")) || (t9445_p == "iconCircle")) || (t9445_p == "iconRounded")) || (t9445_p == "iconSquare")) || (t9445_p == "imageSquare")));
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
		String t9446_s;
		return this.roughen(((t9446_s = node.shape) == "roundedWithTitle") ? this.roundedWithTitle(node) : ((t9446_s == "divider") ? this.untitledCluster(node, "divider") : ((t9446_s == "noteGroup") ? this.untitledCluster(node, "noteGroup") : ((t9446_s == "flowGroup") ? this.flowGroup(node) : ((t9446_s == "usecaseSystemBoundary") ? this.usecaseBoundary(node) : this.rectCluster(node))))), node);
	}

	FlowchartClusterDrawing roughen(FlowchartClusterDrawing cluster, FlowNode node) {
		ShapeElement frame(String? cls, RoughDrawable drawable) {
			ShapeElement t9447_new = ShapeElement();
			t9447_new.kind = 2;
			t9447_new.rough = true;
			t9447_new.class_ = cls;
			t9447_new.drawable = drawable;
			return t9447_new;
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
		String t9449_s = cluster.shape;
		(double, double)? t9451_p;
		SwimlaneBand? t9453_p;
		SwimlaneBand? t9454_p;
		if (t9449_s == "rect") {
			ShapeRough t9450_new = ShapeRough();
			t9450_new.roughness = 0.7;
			t9450_new.fill = fill(hand!.theme("clusterBkg"));
			t9450_new.stroke = hand!.theme("clusterBorder");
			t9450_new.fillWeight = 3.0;
			RoughOptions rect = over(t9450_new);
			cluster.rough = <ShapeElement>[frame(null, RoughGenerator.path(ShapePaths.roundedRect(x, y, width, height, 0.0), rect))];
		} else if ((t9449_s == "roundedWithTitle") && ((t9451_p = cluster.inner) != null)) {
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
			cluster.rough = <ShapeElement>[frame("outer", outerDrawn), frame("inner", RoughGenerator.rectangle(x, t9451_p!.$1, width, t9451_p!.$2, body))];
		} else if (t9449_s == "divider") {
			RoughOptions divider = hand!.defaults().copy();
			divider.fill = hand!.theme("altBackground") ?? "#efefef";
			divider.fillStyle = "solid";
			divider.roughness = 0.5;
			divider.strokeLineDash = <double>[5.0];
			divider.stroke = hand!.theme("nodeBorder") ?? "#000";
			cluster.rough = <ShapeElement>[frame("divider", RoughGenerator.rectangle(x, y, width, height, divider))];
		} else if (t9449_s == "flowGroup") {
			ShapeRough t9452_new = ShapeRough();
			t9452_new.roughness = 0.7;
			t9452_new.fill = "none";
			t9452_new.stroke = hand!.theme("flowContainerStroke") ?? hand!.theme("secondaryBorderColor");
			t9452_new.strokeWidth = 0.75;
			t9452_new.fillWeight = 0.0;
			RoughOptions flow = over(t9452_new);
			cluster.rough = <ShapeElement>[frame(null, RoughGenerator.path(ShapePaths.roundedRect(x, y, width, height, 10.0), flow))];
		} else if ((t9449_s == "swimlane") && (((t9453_p = cluster.laneTitle) != null) && ((t9454_p = cluster.laneBody) != null))) {
			String? border = hand!.theme("clusterBorder");
			ShapeRough t9455_new = ShapeRough();
			t9455_new.roughness = 0.7;
			t9455_new.fill = fill(hand!.theme("clusterBkg"));
			t9455_new.stroke = border;
			t9455_new.fillWeight = cluster.labelTurned ? null : 3.0;
			RoughOptions titleOptions = over(t9455_new);
			RoughDrawable titleDrawn = RoughGenerator.rectangle(t9453_p!.x, t9453_p!.y, t9453_p!.width, t9453_p!.height, titleOptions);
			ShapeRough t9456_new = ShapeRough();
			t9456_new.roughness = 0.7;
			t9456_new.fill = "none";
			t9456_new.stroke = border;
			RoughDrawable bodyDrawn = RoughGenerator.rectangle(t9454_p!.x, t9454_p!.y, t9454_p!.width, t9454_p!.height, over(t9456_new));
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
		(String, String) t9457_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9457_t.$1;
		String? labelStyles = t9457_t.$2;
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
		(String, String) t9458_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9458_t.$1;
		String? labelStyles = t9458_t.$2;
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
		(String, String) t9459_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9459_t.$1;
		String? labelStyles = t9459_t.$2;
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
		(String, String) t9460_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9460_t.$1;
		String? labelStyles = t9460_t.$2;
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
		(String, String) t9461_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t9461_t.$1;
		String? labelStyles = t9461_t.$2;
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
		Int32List t9462_a = g.edges();
		int t9463_o = 0;
		int t9464_n = t9462_a.length;
		for (int t9465_i = 0; t9465_i < t9464_n; t9465_i++) {
			int e = t9462_a[t9463_o + t9465_i];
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
				(double, double) t9467_t = FlowchartDagre.selfLoopLabelPosition(node!, points, side, yOffset, middle!.width, middle!.height);
				double lx = t9467_t.$1;
				double ly = t9467_t.$2;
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
		List<(FlowEdge, String, String)> t9468_l = segments;
		int t9469_n = t9468_l.length;
		for (int t9470_i = 0; t9470_i < t9469_n; t9470_i++) {
			(FlowEdge, String, String) t9471_e = t9468_l[t9470_i];
			String start = t9471_e.$2;
			String end = t9471_e.$3;
			{
				if ((start! != nodeId) && (!dummies.contains(start!))) {
					dummies.add(start!);
				}
				if ((end! != nodeId) && (!dummies.contains(end!))) {
					dummies.add(end!);
				}
			}
		}
		List<String> t9472_l = dummies;
		int t9473_n = t9472_l.length;
		for (int t9474_i = 0; t9474_i < t9473_n; t9474_i++) {
			String id = t9472_l[t9474_i];
			{
				FlowNode? dummy = null;
				if ((((dummy = g.nodeOrDefault(g.nodeHandle(id))) != null) && (!dummy!.x.isNaN)) && (!dummy!.y.isNaN)) {
					hints.add(PathPoint.ofDoubleDouble(dummy!.x, dummy!.y));
				}
			}
		}
		if (hints.length == 0) {
			List<(FlowEdge, String, String)> t9476_l = segments;
			int t9477_n = t9476_l.length;
			for (int t9478_i = 0; t9478_i < t9477_n; t9478_i++) {
				(FlowEdge, String, String) t9479_e = t9476_l[t9478_i];
				FlowEdge edge = t9479_e.$1;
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
		List<PathPoint> t9480_l = hints;
		int t9481_n = t9480_l.length;
		for (int t9482_i = 0; t9482_i < t9481_n; t9482_i++) {
			PathPoint point = t9480_l[t9482_i];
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
		List<String> t9484_l = styles;
		int t9485_n = t9484_l.length;
		for (int t9486_i = 0; t9486_i < t9485_n; t9486_i++) {
			String style = t9484_l[t9486_i];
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
		FlowchartEdgeDrawing t9492_new = FlowchartEdgeDrawing();
		t9492_new.id = edge.id;
		t9492_new.index = edge.index;
		t9492_new.start = edge.start;
		t9492_new.end = edge.end;
		t9492_new.pathData = drawn;
		t9492_new.pathBounds = (drawn.length > 0) ? PathBounds.measureString(drawn) : ShapeBounds.none;
		t9492_new.classes = classes;
		t9492_new.markerStart = markerStart;
		t9492_new.markerEnd = markerEnd;
		t9492_new.coloredMarkers = colored;
		t9492_new.pathStyle = pathStyle;
		t9492_new.labelStyles = FlowchartStyles.concatEach(edge.styles, ";", "");
		t9492_new.invisible = edge.stroke == 3;
		t9492_new.thick = edge.stroke == 1;
		t9492_new.label = edge.labelBox;
		t9492_new.labelX = labelX;
		t9492_new.labelY = labelY + (this._titleTotalMargin / 2.0);
		t9492_new.terminals = this.terminalLabels(edge, changed ? points : original);
		t9492_new.dataPoints = dataPoints.cast<PathPoint>();
		FlowEdgeStep? t9493_p;
		t9492_new.linePoints = (((t9493_p = edge.step) != null) && (t9493_p!.showNumber == true)) ? EdgePath.lineData(List<PathPoint?>.of(points, growable: false), 0, points.length, curve) : (<PathPoint>[]);
		t9492_new.step = ((step = edge.step) != null) ? this.stepMarks(step!, data, strokeColor ?? this._measure.lineColor) : null;
		t9492_new.strokePaint = FlowchartDagre.paintString(strokeColor ?? this._measure.lineColor);
		return t9492_new;
	}

	FlowchartEdgeStep stepMarks(FlowEdgeStep step, String pathData, String? color) {
		String? paint = FlowchartDagre.paintString(color);
		String badgeFill = paint ?? "#333333";
		FlowchartEdgeStep t9496_new = FlowchartEdgeStep(step.step, ((step.step - 1).toDouble()) * step.duration, step.duration, ((math.max(step.count, step.step) - 1).toDouble()) * step.duration, pathData, paint, step.showNumber);
		t9496_new.badgeFill = badgeFill;
		t9496_new.badgeText = FlowchartStepBadges.textColor(badgeFill, this._measure.badgeTextColors);
		t9496_new.count = math.max(step.count, step.step);
		return t9496_new;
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
				double t9497_d = center[0]!.x;
				double t9498_d = center[0]!.y;
				x = t9497_d;
				y = t9498_d;
			} else if (path.length > 0) {
				PathPoint at = FlowchartDagre.terminalLabelPosition((((arrowType ?? "").isEmpty) ? 0 : 10).toDouble(), position, path);
				double t9499_d = at.x;
				double t9500_d = at.y;
				x = t9499_d;
				y = t9500_d;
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
		ArrowMarker? t9501_p;
		ColoredMarker marker = ColoredMarker(markerId!, "${markerId!}_${String.fromCharCodes(chars_, 0, chars_.length)}", paint, ((t9501_p = EdgeMarkers.findArrowType(arrowType)) != null) && (t9501_p!.fill == true));
		colored.add(marker);
		return marker.id;
	}

	String? colorId(FlowNode node) {
		int? t9503_p = null;
		return ((this._measure.colorSlots > 0) && ((t9503_p = node.colorIndex) != null)) ? "color-${(t9503_p!.remainder(this._measure.colorSlots)).toString()}" : null;
	}

	static String strokeClasses(FlowEdge edge) {
		int t9504_s;
		return "${((t9504_s = edge.stroke) == 1) ? "edge-thickness-thick" : ((t9504_s == 3) ? "edge-thickness-invisible" : "edge-thickness-normal")}${(edge.pattern == "dashed") ? " edge-pattern-dashed" : (((edge.pattern == "dotted") || (edge.stroke == 2)) ? " edge-pattern-dotted" : " edge-pattern-solid")}";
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
		double? t9506_p;
		double pullBack = (((t9506_p = MarkerOffsets.lineOffset(arrowTypeEnd)) != null) && t9506_p!.isFinite) ? t9506_p! : 0.0;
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
		(PathPoint, PathPoint) t9507_t = FlowchartDagre.coincides(originalLast, lastInner) ? (lastInner, before) : (originalLast, lastInner);
		PathPoint heading = t9507_t.$1;
		PathPoint from = t9507_t.$2;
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
		List<PathPoint> t9508_l = input;
		int t9509_n = t9508_l.length;
		for (int t9510_i = 0; t9510_i < t9509_n; t9510_i++) {
			PathPoint point = t9508_l[t9510_i];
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
		int t9511_b = data.length;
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
