// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ElkResult {
	late Map<String, ElkResultBox> nodes;
	late Map<String, ElkResultRoute> edges;
	bool onEngineNodes = false;

	ElkResult(Map<String, ElkResultBox> Nodes, Map<String, ElkResultRoute> Edges) {
		this.nodes = Nodes;
		this.edges = Edges;
	}

	ElkResult._copy(ElkResult other) {
		this.nodes = other.nodes;
		this.edges = other.edges;
		this.onEngineNodes = other.onEngineNodes;
	}

	ElkResult copy() {
		return ElkResult._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ElkResult && this.nodes == other.nodes && this.edges == other.edges && this.onEngineNodes == other.onEngineNodes;
	}

	@override
	int get hashCode => Object.hash(this.nodes, this.edges, this.onEngineNodes);

	static Map<String, ElkResultBox> get noNodes {
		return <String, ElkResultBox>{};
	}

	static ElkResult from(ElkNode graph) {
		if (graph == null) {
			throw ArgumentError("ArgumentNullException: graph");
		}
		int t9376_c = ElkResult.countEdges(graph);
		Map<String, ElkResultRoute> edges = <String, ElkResultRoute>{};
		ElkResult.readEdges(graph, edges);
		ElkResult t9377_new = ElkResult(ElkResult.noNodes, edges);
		t9377_new.onEngineNodes = true;
		return t9377_new;
	}

	bool tryGetBox(ElkGraph graph, ElkGraphNode node, List<ElkResultBox?> box) {
		if (!this.onEngineNodes) {
			return dictionaryTryGetValue<String, ElkResultBox>(this.nodes, graph.engineId(node), box, ElkResultBox());
		}
		ElkNode? engine = null;
		if ((engine = node.engine) != null) {
			box[0] = ElkResult.box(engine!.x, engine!.y, engine!.width, engine!.height);
			return true;
		}
		box[0] = ElkResultBox();
		return false;
	}

	static int countEdges(ElkNode node) {
		int edges = (node.edges == null) ? 0 : node.edges!.length;
		List<ElkNode>? children = null;
		if ((children = node.children) != null) {
			for (int i = 0; i < children!.length; i++) {
				edges += ElkResult.countEdges(children![i]);
			}
		}
		return edges;
	}

	static void readEdges(ElkNode node, Map<String, ElkResultRoute> edges) {
		List<ElkEdge>? held = null;
		if ((held = node.edges) != null) {
			for (int i = 0; i < held!.length; i++) {
				ElkEdge edge = held![i];
				dictionaryTryAdd(edges, edge.id, ElkResult.route(edge));
			}
		}
		List<ElkNode>? children = null;
		if ((children = node.children) != null) {
			for (int i = 0; i < children!.length; i++) {
				ElkResult.readEdges(children![i], edges);
			}
		}
	}

	static ElkResultRoute route(ElkEdge edge) {
		List<ElkPoint?> points = <ElkPoint?>[];
		List<ElkEdgeSection>? sections = null;
		if (((sections = edge.sections) != null) && (sections!.length > 0)) {
			ElkEdgeSection section = sections![0];
			List<ElkPoint>? bends = section.bendPoints;
			int count = (bends == null) ? 0 : bends!.length;
			points = List<ElkPoint?>.filled(count + 2, null);
			points[0] = section.startPoint;
			for (int i = 0; i < count; i++) {
				points[i + 1] = bends![i];
			}
			points[points.length - 1] = section.endPoint;
		}
		List<ElkLabel>? given = null;
		List<ElkResultBox?> labels = ((given = edge.labels) != null) ? (List<ElkResultBox?>.filled(given!.length, null)) : (<ElkResultBox?>[]);
		for (int i = 0; i < labels.length; i++) {
			ElkLabel label = edge.labels![i];
			labels[i] = ElkResult.box(label.x, label.y, label.width, label.height);
		}
		return ElkResultRoute(edge.container ?? "", points.cast<ElkPoint>(), labels.cast<ElkResultBox>());
	}

	static ElkResultBox box(double? x, double? y, double? width, double? height) {
		return ElkResultBox.ofDoubleDoubleDoubleDouble(x ?? double.nan, y ?? double.nan, width ?? double.nan, height ?? double.nan);
	}
}
