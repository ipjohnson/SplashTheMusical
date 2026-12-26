// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AgentflowData {
	static final List<String?> Kinds = AgentflowData.buildKinds();

	static List<String?> buildKinds() {
		return <String?>["tool", "task", "decision", "input", "refdoc", "connector", "action"];
	}

	static bool isRemovedShape(String shape) {
		return ((((((((((((((((((((((((((shape == "doc") || (shape == "stadium")) || (shape == "terminal")) || (shape == "circle")) || (shape == "trapezoid")) || (shape == "inv_trapezoid")) || (shape == "inv-trapezoid")) || (shape == "doublecircle")) || (shape == "double-circle")) || (shape == "typeDeclaration")) || (shape == "procs")) || (shape == "lean_left")) || (shape == "lean-left")) || (shape == "in-out")) || (shape == "cylinder")) || (shape == "ellipse")) || (shape == "odd")) || (shape == "tag-rect")) || (shape == "tagged-rectangle")) || (shape == "delay")) || (shape == "half-rounded-rectangle")) || (shape == "lin-rect")) || (shape == "lined-rectangle")) || (shape == "win-pane")) || (shape == "window-pane")) || (shape == "curv-trap")) || (shape == "curved-trapezoid");
	}

	static bool isAllowedShape(String shape) {
		return ((((((((((((shape == "roundedRect") || (shape == "subroutine")) || (shape == "subprocess")) || (shape == "subproc")) || (shape == "framed-rectangle")) || (shape == "lean-right")) || (shape == "diamond")) || (shape == "lin-doc")) || (shape == "lined-document")) || (shape == "hexagon")) || (shape == "hex")) || (shape == "connector")) || (shape == "collapsedGroup");
	}

	static (List<FlowNode>, List<FlowEdge>) get(AgentflowDocument document, MermaidConfig config) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		List<AgentflowFlow> flows = document.flows;
		Map<String, AgentflowFlow> lookup = <String, AgentflowFlow>{};
		List<AgentflowFlow> t6101_l = flows;
		int t6102_n = t6101_l.length;
		for (int t6103_i = 0; t6103_i < t6102_n; t6103_i++) {
			AgentflowFlow flow = t6101_l[t6103_i];
			{
				lookup[flow.id] = flow;
			}
		}
		Set<String> hidden = <String>{};
		Map<String, String> collapsedAncestor = <String, String>{};
		void collect(String id, String ancestor, Set<String> seen) {
			List<AgentflowFlow?> flow = List<AgentflowFlow?>.filled(1, null);
			if ((!seen.add(id)) || (!(dictionaryTryGetValue<String, AgentflowFlow>(lookup, id, flow, null)))) {
				return;
			}
			List<String> t6104_l = flow[0]!.nodes;
			int t6105_n = t6104_l.length;
			for (int t6106_i = 0; t6106_i < t6105_n; t6106_i++) {
				String child = t6104_l[t6106_i];
				{
					if ((child == ancestor) || seen.contains(child)) {
						continue;
					}
					hidden.add(child);
					collapsedAncestor[child] = ancestor;
					collect(child, ancestor, seen);
				}
			}
		}
		List<AgentflowFlow> t6107_l = flows;
		int t6108_n = t6107_l.length;
		for (int t6109_i = 0; t6109_i < t6108_n; t6109_i++) {
			AgentflowFlow flow = t6107_l[t6109_i];
			{
				if (AgentflowData.isCollapsed(flow) && (!hidden.contains(flow.id))) {
					collect(flow.id, flow.id, <String>{});
				}
			}
		}
		Map<String, String> parents = <String, String>{};
		bool closesCycle(String child, String parent) {
			Set<String> seen = <String>{};
			for (String? current = parent; (current != null) && seen.add(current!); current = parents[current!]) {
				if (current! == child) {
					return true;
				}
			}
			return false;
		}
		for (int i = flows.length - 1; i >= 0; i--) {
			AgentflowFlow flow = flows[i];
			if (hidden.contains(flow.id)) {
				continue;
			}
			List<String> t6110_l = flow.nodes;
			int t6111_n = t6110_l.length;
			for (int t6112_i = 0; t6112_i < t6111_n; t6112_i++) {
				String id = t6110_l[t6112_i];
				{
					if (!closesCycle(id, flow.id)) {
						parents[id] = flow.id;
					}
				}
			}
		}
		Map<String, AgentflowClass> classes = <String, AgentflowClass>{};
		List<AgentflowClass> t6113_l = document.classes;
		int t6114_n = t6113_l.length;
		for (int t6115_i = 0; t6115_i < t6114_n; t6115_i++) {
			AgentflowClass cls = t6113_l[t6115_i];
			{
				classes[cls.id] = cls;
			}
		}
		Map<String, int> order = AgentflowData.containerOrder(flows, parents);
		int fallback = order.length;
		int paletteLength = FlowchartStyles.paletteLength(config);
		List<FlowNode> nodes = <FlowNode>[];
		Set<String> ids = <String>{};
		for (int i = flows.length - 1; i >= 0; i--) {
			AgentflowFlow flow = flows[i];
			if (hidden.contains(flow.id)) {
				continue;
			}
			bool collapsed = AgentflowData.isCollapsed(flow);
			Int32List walked = Int32List(1);
			int place = (dictionaryTryGetValue<String, int>(order, flow.id, walked, 0)) ? walked[0] : (fallback++);
			ids.add(flow.id);
			FlowNode t6116_new = FlowNode();
			t6116_new.id = flow.id;
			t6116_new.label = flow.title;
			t6116_new.labelType = AgentflowData.labelType(flow.labelType);
			t6116_new.parentId = parents[flow.id];
			t6116_new.padding = 8.0;
			t6116_new.classes = StringJoin.joinCharIEnumerable(32, flow.classes);
			t6116_new.cssCompiledStyles = AgentflowData.compiledStyles(classes, flow.classes);
			t6116_new.shape = collapsed ? "collapsedGroup" : "flowGroup";
			t6116_new.dir = flow.direction;
			t6116_new.isGroup = !collapsed;
			t6116_new.isSubgraph = true;
			t6116_new.domId = flow.id;
			t6116_new.containerType = collapsed ? "flow" : null;
			t6116_new.colorIndex = AgentflowData.containerSlot(place, paletteLength);
			nodes.add(t6116_new);
		}
		double? t6117_p;
		double padding = ((((t6117_p = config.flowchart.padding) != null) && (t6117_p! != 0.0)) && (!t6117_p!.isNaN)) ? t6117_p! : 8.0;
		Set<String> connectors = <String>{};
		Map<String, String> kinds = <String, String>{};
		for (int i = 0; i < document.nodes.length; i++) {
			AgentflowNode vertex = document.nodes[i];
			if (vertex.isConnector) {
				connectors.add(vertex.id);
			}
			dictionaryTryAdd(kinds, vertex.id, AgentflowShapes.vertexKind(vertex.shape));
			if (hidden.contains(vertex.id)) {
				continue;
			}
			if (!ids.add(vertex.id)) {
				FlowNode existing = ListMembers.find<FlowNode>(nodes, (FlowNode n) => n.id == vertex.id)!;
				existing.cssStyles = vertex.styles;
				existing.cssCompiledStyles = AgentflowData.compiledStyles(classes, vertex.classes);
				existing.classes = StringJoin.joinCharIEnumerable(32, vertex.classes);
				continue;
			}
			FlowNode t6118_new = FlowNode();
			t6118_new.id = vertex.id;
			t6118_new.label = vertex.label;
			t6118_new.labelType = AgentflowData.labelType(vertex.labelType);
			t6118_new.parentId = parents[vertex.id];
			t6118_new.padding = padding;
			t6118_new.classes = "default ${StringJoin.joinCharIEnumerable(32, vertex.classes)}";
			t6118_new.cssStyles = vertex.styles;
			t6118_new.cssCompiledStyles = AgentflowData.compiledStyles(classes, <String>["default", "node", ...vertex.classes]);
			t6118_new.shape = AgentflowData.drawnShape(vertex.shape);
			t6118_new.link = vertex.link;
			t6118_new.domId = "agentflow-${vertex.id}-${i.toString()}";
			nodes.add(t6118_new);
		}
		List<FlowEdge> edges = <FlowEdge>[];
		for (int index = 0; index < document.edges.length; index++) {
			AgentflowEdge raw = document.edges[index];
			String start = (collapsedAncestor[raw.start]) ?? raw.start;
			String end = (collapsedAncestor[raw.end]) ?? raw.end;
			if ((start == end) && (raw.start != raw.end)) {
				continue;
			}
			int t6119_s;
			(String, int) t6120_t = ((t6119_s = raw.kind) == 1) ? ("arrow_cross", 0) : ((t6119_s == 2) ? ("none", 2) : ("arrow_point", 0));
			String? arrowEnd = t6120_t.$1;
			int stroke = t6120_t.$2;
			List<String> compiled = AgentflowData.compiledStyles(classes, raw.classes);
			List<MermaidValue?> a = List<MermaidValue?>.filled(1, null);
			MermaidValue? metadata = null;
			MermaidValue? animate = ((((metadata = raw.metadata) != null) && (metadata!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(metadata!.entries, "animate", a, null))) ? a[0]! : null;
			List<MermaidValue?> n = List<MermaidValue?>.filled(1, null);
			MermaidValue? data = null;
			MermaidValue? animation = ((((data = raw.metadata) != null) && (data!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(data!.entries, "animation", n, null))) ? n[0]! : null;
			bool animated = ((animate != null) && (animate!.kind == 1)) && (animate!.boolean_ == true);
			String? animationName = ((animation != null) && (!(animation!.kind == 0))) ? PreambleParser.toJsString(animation!) : null;
			FlowEdge t6128_new = FlowEdge();
			t6128_new.id = raw.id;
			t6128_new.index = index;
			t6128_new.start = start;
			t6128_new.end = end;
			t6128_new.label = raw.label;
			t6128_new.labelType = AgentflowData.labelType(raw.labelType);
			t6128_new.minLen = raw.length.toDouble();
			t6128_new.arrowTypeStart = "none";
			t6128_new.arrowTypeEnd = arrowEnd!;
			t6128_new.stroke = stroke;
			t6128_new.curve = raw.interpolate ?? (document.defaultInterpolate ?? config.flowchart.curve);
			t6128_new.classes = "edge-thickness-normal edge-pattern-solid flowchart-link";
			t6128_new.styles = <String>[...(document.defaultEdgeStyles ?? (<String>[])), ...(raw.styles ?? (<String>[]))];
			t6128_new.cssCompiledStyles = compiled;
			t6128_new.animated = (animated || (animationName != null)) || compiled.any((String s) => s.contains("animation"));
			t6128_new.animationClass = (animationName != null) ? "edge-animation-${animationName!}" : (animated ? "edge-animation-fast" : null);
			edges.add(t6128_new);
		}
		AgentflowData.assignKindClasses(nodes, connectors, kinds);
		return (nodes, edges);
	}

	static bool isCollapsed(AgentflowFlow flow) {
		List<MermaidValue?> view = List<MermaidValue?>.filled(1, null);
		MermaidValue? metadata = null;
		MermaidValue t6131_p;
		return ((((metadata = flow.metadata) != null) && (metadata!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(metadata!.entries, "view", view, null))) && ((((t6131_p = view[0]!) != null) && (t6131_p.kind == 3)) && (t6131_p.string == "collapsed"));
	}

	static String drawnShape(String? type) {
		String? resolved = (type == null) ? null : AgentflowShapes.resolve(type!);
		String shape = ((((resolved == null) || (resolved == "square")) || (resolved == "squareRect")) || (resolved == "rect")) ? "roundedRect" : resolved!;
		return (AgentflowData.isRemovedShape(shape) || (!AgentflowData.isAllowedShape(shape))) ? "roundedRect" : shape;
	}

	static Map<String, int> containerOrder(List<AgentflowFlow> flows, Map<String, String> parents) {
		Map<String, List<String>> children = <String, List<String>>{};
		List<AgentflowFlow> t6134_l = flows;
		int t6135_n = t6134_l.length;
		for (int t6136_i = 0; t6136_i < t6135_n; t6136_i++) {
			AgentflowFlow flow = t6134_l[t6136_i];
			{
				List<String?> parent = List<String?>.filled(1, null);
				if (dictionaryTryGetValue<String, String>(parents, flow.id, parent, null)) {
					List<List<String>?> list = List<List<String>?>.filled(1, null);
					if (!(dictionaryTryGetValue<String, List<String>>(children, parent[0]!, list, null))) {
						children[parent[0]!] = list[0] = <String>[];
					}
					list[0]!.add(flow.id);
				}
			}
		}
		Map<String, int> order = <String, int>{};
		void walk(String id) {
			if (!dictionaryTryAdd(order, id, order.length)) {
				return;
			}
			List<String> t6137_l = (children[id]) ?? (<String>[]);
			int t6138_n = t6137_l.length;
			for (int t6139_i = 0; t6139_i < t6138_n; t6139_i++) {
				String child = t6137_l[t6139_i];
				{
					walk(child);
				}
			}
		}
		List<AgentflowFlow> t6140_l = flows;
		int t6141_n = t6140_l.length;
		for (int t6142_i = 0; t6142_i < t6141_n; t6142_i++) {
			AgentflowFlow flow = t6140_l[t6142_i];
			{
				if (!parents.containsKey(flow.id)) {
					walk(flow.id);
				}
			}
		}
		return order;
	}

	static void assignKindClasses(List<FlowNode> nodes, Set<String> connectors, Map<String, String> kinds) {
		List<FlowNode> t6143_l = nodes;
		int t6144_n = t6143_l.length;
		for (int t6145_i = 0; t6145_i < t6144_n; t6145_i++) {
			FlowNode node = t6143_l[t6145_i];
			{
				if (node.isGroup || (node.shape == "collapsedGroup")) {
					continue;
				}
				String? kind = connectors.contains(node.id) ? "connector" : (kinds[node.id]);
				if ((kind != null) && (ArrayIndexOf.indexOfStringArrayString(AgentflowData.Kinds, kind!) >= 0)) {
					node.classes = StringJoin.joinCharStringArray(32, StringSplit.splitStringCharBoolBool("${node.classes} af-kind-${kind!}", 32, true, false));
				}
			}
		}
	}

	static int containerSlot(int n, int paletteLength) {
		int slot = AgentflowData.Kinds.length + (n.remainder(math.max(1, paletteLength - AgentflowData.Kinds.length)));
		return (paletteLength > 0) ? (slot.remainder(paletteLength)) : slot;
	}

	static int labelType(int type) {
		return (type == 1) ? 1 : ((type == 2) ? 2 : 0);
	}

	static List<String> compiledStyles(Map<String, AgentflowClass> classes, List<String> names) {
		List<String> compiled = <String>[];
		List<String> t6146_l = names;
		int t6147_n = t6146_l.length;
		for (int t6148_i = 0; t6148_i < t6147_n; t6148_i++) {
			String name = t6146_l[t6148_i];
			{
				List<AgentflowClass?> cls = List<AgentflowClass?>.filled(1, null);
				if (dictionaryTryGetValue<String, AgentflowClass>(classes, name, cls, null)) {
					List<String> t6149_l = cls[0]!.styles;
					int t6150_n = t6149_l.length;
					for (int t6151_i = 0; t6151_i < t6150_n; t6151_i++) {
						String style = t6149_l[t6151_i];
						{
							compiled.add(StringTrim.trimString(style));
						}
					}
					List<String> t6152_l = AgentflowData.textStyles(cls[0]!);
					int t6153_n = t6152_l.length;
					for (int t6154_i = 0; t6154_i < t6153_n; t6154_i++) {
						String style = t6152_l[t6154_i];
						{
							compiled.add(StringTrim.trimString(style));
						}
					}
				}
			}
		}
		return compiled;
	}

	static List<String> textStyles(AgentflowClass cls) {
		if (cls == null) {
			throw ArgumentError("ArgumentNullException: cls");
		}
		List<String> styles = <String>[];
		List<String> t6155_l = cls.styles;
		int t6156_n = t6155_l.length;
		for (int t6157_i = 0; t6157_i < t6156_n; t6157_i++) {
			String style = t6155_l[t6157_i];
			{
				if (style.contains("color")) {
					int at = style.indexOf("fill");
					styles.add((at < 0) ? style : "${style.substring(0, 0 + at)}bgFill${style.substring(at + 4)}");
				}
			}
		}
		return styles;
	}
}
