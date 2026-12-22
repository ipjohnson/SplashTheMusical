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
		List<AgentflowFlow> t6049_l = flows;
		int t6050_n = t6049_l.length;
		for (int t6051_i = 0; t6051_i < t6050_n; t6051_i++) {
			AgentflowFlow flow = t6049_l[t6051_i];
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
			List<String> t6052_l = flow[0]!.nodes;
			int t6053_n = t6052_l.length;
			for (int t6054_i = 0; t6054_i < t6053_n; t6054_i++) {
				String child = t6052_l[t6054_i];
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
		List<AgentflowFlow> t6055_l = flows;
		int t6056_n = t6055_l.length;
		for (int t6057_i = 0; t6057_i < t6056_n; t6057_i++) {
			AgentflowFlow flow = t6055_l[t6057_i];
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
			List<String> t6058_l = flow.nodes;
			int t6059_n = t6058_l.length;
			for (int t6060_i = 0; t6060_i < t6059_n; t6060_i++) {
				String id = t6058_l[t6060_i];
				{
					if (!closesCycle(id, flow.id)) {
						parents[id] = flow.id;
					}
				}
			}
		}
		Map<String, AgentflowClass> classes = <String, AgentflowClass>{};
		List<AgentflowClass> t6061_l = document.classes;
		int t6062_n = t6061_l.length;
		for (int t6063_i = 0; t6063_i < t6062_n; t6063_i++) {
			AgentflowClass cls = t6061_l[t6063_i];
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
			FlowNode t6064_new = FlowNode();
			t6064_new.id = flow.id;
			t6064_new.label = flow.title;
			t6064_new.labelType = AgentflowData.labelType(flow.labelType);
			t6064_new.parentId = parents[flow.id];
			t6064_new.padding = 8.0;
			t6064_new.classes = StringJoin.joinCharIEnumerable(32, flow.classes);
			t6064_new.cssCompiledStyles = AgentflowData.compiledStyles(classes, flow.classes);
			t6064_new.shape = collapsed ? "collapsedGroup" : "flowGroup";
			t6064_new.dir = flow.direction;
			t6064_new.isGroup = !collapsed;
			t6064_new.isSubgraph = true;
			t6064_new.domId = flow.id;
			t6064_new.containerType = collapsed ? "flow" : null;
			t6064_new.colorIndex = AgentflowData.containerSlot(place, paletteLength);
			nodes.add(t6064_new);
		}
		double? t6065_p;
		double padding = ((((t6065_p = config.flowchart.padding) != null) && (t6065_p! != 0.0)) && (!t6065_p!.isNaN)) ? t6065_p! : 8.0;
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
			FlowNode t6066_new = FlowNode();
			t6066_new.id = vertex.id;
			t6066_new.label = vertex.label;
			t6066_new.labelType = AgentflowData.labelType(vertex.labelType);
			t6066_new.parentId = parents[vertex.id];
			t6066_new.padding = padding;
			t6066_new.classes = "default ${StringJoin.joinCharIEnumerable(32, vertex.classes)}";
			t6066_new.cssStyles = vertex.styles;
			t6066_new.cssCompiledStyles = AgentflowData.compiledStyles(classes, <String>["default", "node", ...vertex.classes]);
			t6066_new.shape = AgentflowData.drawnShape(vertex.shape);
			t6066_new.link = vertex.link;
			t6066_new.domId = "agentflow-${vertex.id}-${i.toString()}";
			nodes.add(t6066_new);
		}
		List<FlowEdge> edges = <FlowEdge>[];
		for (int index = 0; index < document.edges.length; index++) {
			AgentflowEdge raw = document.edges[index];
			String start = (collapsedAncestor[raw.start]) ?? raw.start;
			String end = (collapsedAncestor[raw.end]) ?? raw.end;
			if ((start == end) && (raw.start != raw.end)) {
				continue;
			}
			int t6067_s;
			(String, int) t6068_t = ((t6067_s = raw.kind) == 1) ? ("arrow_cross", 0) : ((t6067_s == 2) ? ("none", 2) : ("arrow_point", 0));
			String? arrowEnd = t6068_t.$1;
			int stroke = t6068_t.$2;
			List<String> compiled = AgentflowData.compiledStyles(classes, raw.classes);
			List<MermaidValue?> a = List<MermaidValue?>.filled(1, null);
			MermaidValue? metadata = null;
			MermaidValue? animate = ((((metadata = raw.metadata) != null) && (metadata!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(metadata!.entries, "animate", a, null))) ? a[0]! : null;
			List<MermaidValue?> n = List<MermaidValue?>.filled(1, null);
			MermaidValue? data = null;
			MermaidValue? animation = ((((data = raw.metadata) != null) && (data!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(data!.entries, "animation", n, null))) ? n[0]! : null;
			bool animated = ((animate != null) && (animate!.kind == 1)) && (animate!.boolean_ == true);
			String? animationName = ((animation != null) && (!(animation!.kind == 0))) ? PreambleParser.toJsString(animation!) : null;
			FlowEdge t6076_new = FlowEdge();
			t6076_new.id = raw.id;
			t6076_new.index = index;
			t6076_new.start = start;
			t6076_new.end = end;
			t6076_new.label = raw.label;
			t6076_new.labelType = AgentflowData.labelType(raw.labelType);
			t6076_new.minLen = raw.length.toDouble();
			t6076_new.arrowTypeStart = "none";
			t6076_new.arrowTypeEnd = arrowEnd!;
			t6076_new.stroke = stroke;
			t6076_new.curve = raw.interpolate ?? (document.defaultInterpolate ?? config.flowchart.curve);
			t6076_new.classes = "edge-thickness-normal edge-pattern-solid flowchart-link";
			t6076_new.styles = <String>[...(document.defaultEdgeStyles ?? (<String>[])), ...(raw.styles ?? (<String>[]))];
			t6076_new.cssCompiledStyles = compiled;
			t6076_new.animated = (animated || (animationName != null)) || compiled.any((String s) => s.contains("animation"));
			t6076_new.animationClass = (animationName != null) ? "edge-animation-${animationName!}" : (animated ? "edge-animation-fast" : null);
			edges.add(t6076_new);
		}
		AgentflowData.assignKindClasses(nodes, connectors, kinds);
		return (nodes, edges);
	}

	static bool isCollapsed(AgentflowFlow flow) {
		List<MermaidValue?> view = List<MermaidValue?>.filled(1, null);
		MermaidValue? metadata = null;
		MermaidValue t6079_p;
		return ((((metadata = flow.metadata) != null) && (metadata!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(metadata!.entries, "view", view, null))) && ((((t6079_p = view[0]!) != null) && (t6079_p.kind == 3)) && (t6079_p.string == "collapsed"));
	}

	static String drawnShape(String? type) {
		String? resolved = (type == null) ? null : AgentflowShapes.resolve(type!);
		String shape = ((((resolved == null) || (resolved == "square")) || (resolved == "squareRect")) || (resolved == "rect")) ? "roundedRect" : resolved!;
		return (AgentflowData.isRemovedShape(shape) || (!AgentflowData.isAllowedShape(shape))) ? "roundedRect" : shape;
	}

	static Map<String, int> containerOrder(List<AgentflowFlow> flows, Map<String, String> parents) {
		Map<String, List<String>> children = <String, List<String>>{};
		List<AgentflowFlow> t6082_l = flows;
		int t6083_n = t6082_l.length;
		for (int t6084_i = 0; t6084_i < t6083_n; t6084_i++) {
			AgentflowFlow flow = t6082_l[t6084_i];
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
			List<String> t6085_l = (children[id]) ?? (<String>[]);
			int t6086_n = t6085_l.length;
			for (int t6087_i = 0; t6087_i < t6086_n; t6087_i++) {
				String child = t6085_l[t6087_i];
				{
					walk(child);
				}
			}
		}
		List<AgentflowFlow> t6088_l = flows;
		int t6089_n = t6088_l.length;
		for (int t6090_i = 0; t6090_i < t6089_n; t6090_i++) {
			AgentflowFlow flow = t6088_l[t6090_i];
			{
				if (!parents.containsKey(flow.id)) {
					walk(flow.id);
				}
			}
		}
		return order;
	}

	static void assignKindClasses(List<FlowNode> nodes, Set<String> connectors, Map<String, String> kinds) {
		List<FlowNode> t6091_l = nodes;
		int t6092_n = t6091_l.length;
		for (int t6093_i = 0; t6093_i < t6092_n; t6093_i++) {
			FlowNode node = t6091_l[t6093_i];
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
		List<String> t6094_l = names;
		int t6095_n = t6094_l.length;
		for (int t6096_i = 0; t6096_i < t6095_n; t6096_i++) {
			String name = t6094_l[t6096_i];
			{
				List<AgentflowClass?> cls = List<AgentflowClass?>.filled(1, null);
				if (dictionaryTryGetValue<String, AgentflowClass>(classes, name, cls, null)) {
					List<String> t6097_l = cls[0]!.styles;
					int t6098_n = t6097_l.length;
					for (int t6099_i = 0; t6099_i < t6098_n; t6099_i++) {
						String style = t6097_l[t6099_i];
						{
							compiled.add(StringTrim.trimString(style));
						}
					}
					List<String> t6100_l = AgentflowData.textStyles(cls[0]!);
					int t6101_n = t6100_l.length;
					for (int t6102_i = 0; t6102_i < t6101_n; t6102_i++) {
						String style = t6100_l[t6102_i];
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
		List<String> t6103_l = cls.styles;
		int t6104_n = t6103_l.length;
		for (int t6105_i = 0; t6105_i < t6104_n; t6105_i++) {
			String style = t6103_l[t6105_i];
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
