// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GraphDrawing {

	static FlowchartDrawing draw(FlowchartMeasure measure, FlowchartDagre painter, List<FlowNode> nodes, List<FlowEdge> edges, String direction, double nodeSpacing, double rankSpacing, DiagramRenderContext context, ElkResult Function(ElkGraph)? elk) {
		FlowchartDrawing root = GraphDrawing.lay(measure, painter, nodes, edges, direction, nodeSpacing, rankSpacing, context, elk);
		if (context.look.separateEdgeLabels) {
			FlowchartLabelSeparation.apply(root, context.checkpoint);
		}
		return root;
	}

	static FlowchartDrawing lay(FlowchartMeasure measure, FlowchartDagre painter, List<FlowNode> nodes, List<FlowEdge> edges, String direction, double nodeSpacing, double rankSpacing, DiagramRenderContext context, ElkResult Function(ElkGraph)? elk) {
		MermaidConfig config = context.config;
		ILayoutEngine? host = null;
		if (((elk == null) && ((host = GraphLayoutChoice.hostEngine(config.layout, context)) != null)) && (!(GraphLayoutChoice.isElkFallback(config.layout, host!) && GraphDrawing.edgeClimbsParentCycle(nodes, edges)))) {
			try {
				return (FlowchartElk(measure)).layOutWith(host!, nodes, edges, direction, nodeSpacing, rankSpacing, painter, context);
			} catch (t12450_e) {
				if (t12450_e is DreadTooLargeException) {
					DreadTooLargeException e = t12450_e;
					context.report(DreadLayoutEngine.tooLarge(e));
				} else {
					rethrow;
				}
			}
		} else {
			elk = elk ?? GraphDrawing.choose(config.layout, context);
		}
		if ((elk != null) && (!GraphDrawing.edgeClimbsParentCycle(nodes, edges))) {
			ElkGraph graph = (FlowchartElk(measure)).input(nodes, edges, direction, config, null);
			return FlowchartElk.draw(graph, elk!(graph), painter, config);
		}
		try {
			return painter.render(nodes, edges, direction, nodeSpacing, rankSpacing);
		} catch (t12451_e) {
			if (t12451_e is DagreException) {
				DagreException e = t12451_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else {
				rethrow;
			}
		}
	}

	static ElkResult Function(ElkGraph)? choose(String? layout, DiagramRenderContext context) {
		GraphLayoutChoice choice = GraphLayoutChoice.forStringElkConfig(layout, context.config.elk);
		String? warning = null;
		if ((warning = choice.warning) != null) {
			context.report(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, warning!, 0, 0));
		}
		return ((choice.engine == 1) && (context.elkEngine != null)) ? GraphDrawing.engine(context) : null;
	}

	static ElkResult Function(ElkGraph) engine(DiagramRenderContext context) {
		IElkLayoutEngine engine = context.elkEngine ?? (throw StateError("The render has no IElkLayoutEngine."));
		DagreScratch? scratch = (context.scratch == null) ? null : context.scratch!.dagre;
		return (ElkGraph graph) {
			ResourceGuard.nodesAfterLayout(graph.nodes.length + 1, context.limits);
			context.checkpoint.check(0, 0);
			ElkResult laid = FlowchartElk.layOut(engine, graph, scratch, context.layoutCheck(), context.checkpoint, context.look.layeredSpacing);
			context.checkpoint.check(0, 0);
			return laid;
		};
	}

	static bool hasParentCycle(List<FlowNode> nodes) {
		Map<String, String> parents = <String, String>{};
		List<FlowNode> t12453_l = nodes;
		int t12454_n = t12453_l.length;
		for (int t12455_i = 0; t12455_i < t12454_n; t12455_i++) {
			FlowNode node = t12453_l[t12455_i];
			{
				if (!((node.parentId ?? "").isEmpty)) {
					dictionaryTryAdd(parents, node.id, node.parentId!);
				}
			}
		}
		List<FlowNode> t12456_l = nodes;
		int t12457_n = t12456_l.length;
		for (int t12458_i = 0; t12458_i < t12457_n; t12458_i++) {
			FlowNode node = t12456_l[t12458_i];
			{
				int steps = 0;
				for (String? id = node.parentId; !((id ?? "").isEmpty); id = parents[id!]) {
					if ((++steps) > parents.length) {
						return true;
					}
				}
			}
		}
		return false;
	}

	static bool edgeClimbsParentCycle(List<FlowNode> nodes, List<FlowEdge> edges) {
		if (edges.length == 0) {
			return false;
		}
		Map<String, String> parents = <String, String>{};
		List<FlowNode> t12459_l = nodes;
		int t12460_n = t12459_l.length;
		for (int t12461_i = 0; t12461_i < t12460_n; t12461_i++) {
			FlowNode node = t12459_l[t12461_i];
			{
				if (((!((node.parentId ?? "").isEmpty)) && (!dictionaryTryAdd(parents, node.id, node.parentId!))) && ((dictionaryGet<String, String>(parents, node.id)) != node.parentId!)) {
					return GraphDrawing.edgeClimbsParentCycleOfMany(nodes, edges);
				}
			}
		}
		if (parents.length == 0) {
			return false;
		}
		List<FlowEdge> t12462_l = edges;
		int t12463_n = t12462_l.length;
		for (int t12464_i = 0; t12464_i < t12463_n; t12464_i++) {
			FlowEdge edge = t12462_l[t12464_i];
			{
				if (GraphDrawing.chainClimbsCycle(edge.start, parents) || GraphDrawing.chainClimbsCycle(edge.end, parents)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool chainClimbsCycle(String start, Map<String, String> parents) {
		int steps = 0;
		List<String?> parent = List<String?>.filled(1, null);
		for (String id = start; dictionaryTryGetValue<String, String>(parents, id, parent, null); id = parent[0]!) {
			if ((++steps) > parents.length) {
				return true;
			}
		}
		return false;
	}

	static bool edgeClimbsParentCycleOfMany(List<FlowNode> nodes, List<FlowEdge> edges) {
		Map<String, List<String>> parents = <String, List<String>>{};
		List<FlowNode> t12465_l = nodes;
		int t12466_n = t12465_l.length;
		for (int t12467_i = 0; t12467_i < t12466_n; t12467_i++) {
			FlowNode node = t12465_l[t12467_i];
			{
				if ((node.parentId ?? "").isEmpty) {
					continue;
				}
				List<List<String>?> ids = List<List<String>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<String>>(parents, node.id, ids, null))) {
					ids[0] = <String>[];
					dictionaryAdd(parents, node.id, ids[0]!);
				}
				if (!ids[0]!.contains(node.parentId!)) {
					ids[0]!.add(node.parentId!);
				}
			}
		}
		if (parents.length == 0) {
			return false;
		}
		Map<String, bool> done = <String, bool>{};
		Stack<(String, int)> stack_ = Stack<(String, int)>();
		List<FlowEdge> t12468_l = edges;
		int t12469_n = t12468_l.length;
		for (int t12470_i = 0; t12470_i < t12469_n; t12470_i++) {
			FlowEdge edge = t12468_l[t12470_i];
			{
				if (GraphDrawing.climbsCycle(edge.start, parents, done, stack_) || GraphDrawing.climbsCycle(edge.end, parents, done, stack_)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool climbsCycle(String start, Map<String, List<String>> parents, Map<String, bool> done, Stack<(String, int)> stack_) {
		if (!dictionaryTryAdd(done, start, false)) {
			return false;
		}
		stack_.clear();
		stack_.push((start, 0));
		while (stack_.count > 0) {
			(String, int) t12471_t = stack_.pop();
			String? id = t12471_t.$1;
			int next = t12471_t.$2;
			List<List<String>?> ids = List<List<String>?>.filled(1, null);
			if ((!(dictionaryTryGetValue<String, List<String>>(parents, id!, ids, null))) || (next == ids[0]!.length)) {
				done[id!] = true;
				continue;
			}
			stack_.push((id!, next + 1));
			String parent = ids[0]![next];
			List<bool> finished = List<bool>.filled(1, false);
			if (!(dictionaryTryGetValue<String, bool>(done, parent, finished, false))) {
				dictionaryAdd(done, parent, false);
				stack_.push((parent, 0));
			} else if (!finished[0]) {
				return true;
			}
		}
		return false;
	}
}
