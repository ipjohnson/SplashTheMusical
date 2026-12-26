// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartData {

	static (List<FlowNode>, List<FlowEdge>) get(FlowchartDocument document, double padding, String? defaultCurve, double? stepDuration, bool stepNumbers, Set<String>? closed) {
		List<FlowchartSubgraph> subgraphs = document.subgraphs;
		Map<String, FlowchartSubgraph> lookup = <String, FlowchartSubgraph>{};
		bool isCollapsed(String id) {
			List<FlowchartSubgraph?> s = List<FlowchartSubgraph?>.filled(1, null);
			List<MermaidValue?> view = List<MermaidValue?>.filled(1, null);
			MermaidValue? metadata = null;
			MermaidValue t9514_p;
			return (closed != null) ? closed!.contains(id) : ((((dictionaryTryGetValue<String, FlowchartSubgraph>(lookup, id, s, null)) && (((metadata = s[0]!.metadata) != null) && (metadata!.kind == 5))) && (dictionaryTryGetValue<String, MermaidValue>(metadata!.entries, "view", view, null))) && ((((t9514_p = view[0]!) != null) && (t9514_p.kind == 3)) && (t9514_p.string == "collapsed")));
		}
		List<FlowchartSubgraph> t9517_l = subgraphs;
		int t9518_n = t9517_l.length;
		for (int t9519_i = 0; t9519_i < t9518_n; t9519_i++) {
			FlowchartSubgraph subgraph = t9517_l[t9519_i];
			{
				lookup[subgraph.id] = subgraph;
			}
		}
		Map<String, String> subgraphParent = <String, String>{};
		String? outermostCollapsed(String id) {
			String? result = null;
			Set<String> seen = <String>{};
			for (String? current = id; (current != null) && seen.add(current!); current = subgraphParent[current!]) {
				if (isCollapsed(current!)) {
					result = current!;
				}
			}
			return result;
		}
		List<FlowchartSubgraph> t9520_l = subgraphs;
		int t9521_n = t9520_l.length;
		for (int t9522_i = 0; t9522_i < t9521_n; t9522_i++) {
			FlowchartSubgraph subgraph = t9520_l[t9522_i];
			{
				List<String> t9523_l = subgraph.nodes;
				int t9524_n = t9523_l.length;
				for (int t9525_i = 0; t9525_i < t9524_n; t9525_i++) {
					String child = t9523_l[t9525_i];
					{
						if (lookup.containsKey(child)) {
							subgraphParent[child] = subgraph.id;
						}
					}
				}
			}
		}
		Set<String> hidden = <String>{};
		Map<String, String> collapsedAncestor = <String, String>{};
		List<FlowchartSubgraph> t9526_l = subgraphs;
		int t9527_n = t9526_l.length;
		for (int t9528_i = 0; t9528_i < t9527_n; t9528_i++) {
			FlowchartSubgraph subgraph = t9526_l[t9528_i];
			{
				String? ancestor = null;
				if ((ancestor = outermostCollapsed(subgraph.id)) == null) {
					continue;
				}
				if (subgraph.id != ancestor!) {
					hidden.add(subgraph.id);
					collapsedAncestor[subgraph.id] = ancestor!;
				}
				List<String> t9530_l = subgraph.nodes;
				int t9531_n = t9530_l.length;
				for (int t9532_i = 0; t9532_i < t9531_n; t9532_i++) {
					String child = t9530_l[t9532_i];
					{
						if (child != ancestor!) {
							hidden.add(child);
							collapsedAncestor[child] = ancestor!;
						}
					}
				}
			}
		}
		Map<String, List<String>> childrenOf = <String, List<String>>{};
		List<FlowchartSubgraph> t9533_l = subgraphs;
		int t9534_n = t9533_l.length;
		for (int t9535_i = 0; t9535_i < t9534_n; t9535_i++) {
			FlowchartSubgraph subgraph = t9533_l[t9535_i];
			{
				List<String?> parent = List<String?>.filled(1, null);
				if (dictionaryTryGetValue<String, String>(subgraphParent, subgraph.id, parent, null)) {
					List<List<String>?> children = List<List<String>?>.filled(1, null);
					if (!(dictionaryTryGetValue<String, List<String>>(childrenOf, parent[0]!, children, null))) {
						childrenOf[parent[0]!] = children[0] = <String>[];
					}
					children[0]!.add(subgraph.id);
				}
			}
		}
		Map<String, int> declarationIndex = <String, int>{};
		void walk(String id) {
			if (!dictionaryTryAdd(declarationIndex, id, declarationIndex.length)) {
				return;
			}
			List<String> t9536_l = (childrenOf[id]) ?? (<String>[]);
			int t9537_n = t9536_l.length;
			for (int t9538_i = 0; t9538_i < t9537_n; t9538_i++) {
				String child = t9536_l[t9538_i];
				{
					walk(child);
				}
			}
		}
		List<FlowchartSubgraph> t9539_l = subgraphs;
		int t9540_n = t9539_l.length;
		for (int t9541_i = 0; t9541_i < t9540_n; t9541_i++) {
			FlowchartSubgraph subgraph = t9539_l[t9541_i];
			{
				if (!subgraphParent.containsKey(subgraph.id)) {
					walk(subgraph.id);
				}
			}
		}
		Map<String, FlowchartClass> classes = <String, FlowchartClass>{};
		List<FlowchartClass> t9542_l = document.classes;
		int t9543_n = t9542_l.length;
		for (int t9544_i = 0; t9544_i < t9543_n; t9544_i++) {
			FlowchartClass cls = t9542_l[t9544_i];
			{
				classes[cls.id] = cls;
			}
		}
		Map<String, String> parents = <String, String>{};
		Set<String> groups = <String>{};
		for (int i = subgraphs.length - 1; i >= 0; i--) {
			FlowchartSubgraph subgraph = subgraphs[i];
			if (hidden.contains(subgraph.id)) {
				continue;
			}
			if (subgraph.nodes.length > 0) {
				groups.add(subgraph.id);
			}
			List<String> t9545_l = subgraph.nodes;
			int t9546_n = t9545_l.length;
			for (int t9547_i = 0; t9547_i < t9546_n; t9547_i++) {
				String id = t9545_l[t9547_i];
				{
					parents[id] = subgraph.id;
				}
			}
		}
		Map<String, int>? firstHidden = null;
		for (int i = 0; (i < document.nodes.length) && (collapsedAncestor.length > 0); i++) {
			List<String?> ancestor = List<String?>.filled(1, null);
			if (dictionaryTryGetValue<String, String>(collapsedAncestor, document.nodes[i].id, ancestor, null)) {
				firstHidden = firstHidden ?? (<String, int>{});
				dictionaryTryAdd(firstHidden!, ancestor[0]!, i);
			}
		}
		List<FlowNode> nodes = <FlowNode>[];
		Set<String> ids = <String>{};
		for (int i = subgraphs.length - 1; i >= 0; i--) {
			FlowchartSubgraph subgraph = subgraphs[i];
			if (hidden.contains(subgraph.id)) {
				continue;
			}
			bool collapsed = isCollapsed(subgraph.id);
			ids.add(subgraph.id);
			Int32List colorIndex = Int32List(1);
			Int32List first = Int32List(1);
			FlowNode t9548_new = FlowNode();
			t9548_new.id = subgraph.id;
			t9548_new.label = FlowchartLabels.subgraphTitle(subgraph.title);
			t9548_new.labelType = subgraph.labelType;
			t9548_new.parentId = parents[subgraph.id];
			t9548_new.padding = 8.0;
			t9548_new.classes = StringJoin.joinCharIEnumerable(32, subgraph.classes);
			t9548_new.cssCompiledStyles = FlowchartData.compiledStyles(classes, subgraph.classes);
			t9548_new.colorIndex = (dictionaryTryGetValue<String, int>(declarationIndex, subgraph.id, colorIndex, 0)) ? colorIndex[0] : null;
			t9548_new.shape = collapsed ? "collapsedGroup" : "rect";
			t9548_new.dir = subgraph.direction;
			t9548_new.isGroup = !collapsed;
			t9548_new.isSubgraph = true;
			t9548_new.domId = subgraph.id;
			t9548_new.containerAlgorithm = collapsed ? 0 : FlowchartElk.containerAlgorithmOf(FlowchartData.metadataString(subgraph.metadata, "algorithm"));
			t9548_new.declared = ((collapsed && (firstHidden != null)) && (dictionaryTryGetValue<String, int>(firstHidden!, subgraph.id, first, 0))) ? FlowNode.declaredAt(first[0]) : (-1);
			nodes.add(t9548_new);
		}
		for (int i = 0; i < document.nodes.length; i++) {
			FlowchartNode vertex = document.nodes[i];
			if (hidden.contains(vertex.id)) {
				continue;
			}
			if (!ids.add(vertex.id)) {
				FlowNode existing = ListMembers.find<FlowNode>(nodes, (FlowNode n) => n.id == vertex.id)!;
				existing.cssStyles = vertex.styles;
				existing.cssCompiledStyles = FlowchartData.compiledStyles(classes, vertex.classes);
				existing.classes = StringJoin.joinCharIEnumerable(32, vertex.classes);
				continue;
			}
			FlowNode t9549_new = FlowNode();
			t9549_new.id = vertex.id;
			t9549_new.label = FlowchartLabels.sanitizedString(vertex.label);
			t9549_new.labelType = vertex.labelType;
			t9549_new.parentId = parents[vertex.id];
			t9549_new.padding = padding;
			t9549_new.classes = "default ${StringJoin.joinCharIEnumerable(32, vertex.classes)}";
			t9549_new.cssStyles = vertex.styles;
			t9549_new.cssCompiledStyles = FlowchartData.compiledStyles(classes, <String>["default", "node", ...vertex.classes]);
			t9549_new.declared = FlowNode.declaredAt(i);
			t9549_new.shape = FlowchartShapes.drawn(vertex);
			t9549_new.vertex = vertex;
			t9549_new.isGroup = groups.contains(vertex.id);
			t9549_new.domId = "flowchart-${vertex.id}-${i.toString()}";
			nodes.add(t9549_new);
		}
		List<FlowEdge> edges = <FlowEdge>[];
		int stepCount = 0;
		List<FlowchartEdge> t9550_l = document.edges;
		int t9551_n = t9550_l.length;
		for (int t9552_i = 0; t9552_i < t9551_n; t9552_i++) {
			FlowchartEdge raw = t9550_l[t9552_i];
			{
				stepCount = math.max(stepCount, raw.step ?? 0);
			}
		}
		double duration = (((stepDuration != null) && stepDuration!.isFinite) && (stepDuration! > 0.0)) ? stepDuration! : 1.0;
		for (int index = 0; index < document.edges.length; index++) {
			FlowchartEdge raw = document.edges[index];
			String start = (collapsedAncestor[raw.start]) ?? raw.start;
			String end = (collapsedAncestor[raw.end]) ?? raw.end;
			if ((start == end) && (collapsedAncestor.containsKey(raw.start) || collapsedAncestor.containsKey(raw.end))) {
				continue;
			}
			int t9553_s;
			(String, String) t9554_t = ((t9553_s = raw.type) == 2) ? ("none", "arrow_circle") : ((t9553_s == 3) ? ("none", "arrow_cross") : ((t9553_s == 4) ? ("arrow_point", "arrow_point") : ((t9553_s == 5) ? ("arrow_circle", "arrow_circle") : ((t9553_s == 6) ? ("arrow_cross", "arrow_cross") : ("none", "arrow_point")))));
			String? arrowStart = t9554_t.$1;
			String? arrowEnd = t9554_t.$2;
			if ((raw.stroke == 3) || (raw.type == 0)) {
				arrowStart = "none";
				arrowEnd = "none";
			}
			List<String> compiled = FlowchartData.compiledStyles(classes, raw.classes);
			String? animation = null;
			FlowEdge t9555_new = FlowEdge();
			t9555_new.id = raw.id;
			t9555_new.index = index;
			t9555_new.start = start;
			t9555_new.end = end;
			t9555_new.label = FlowchartLabels.sanitizedString(raw.label);
			t9555_new.labelType = raw.labelType;
			t9555_new.minLen = (raw.length ?? 1).toDouble();
			t9555_new.arrowTypeStart = arrowStart!;
			t9555_new.arrowTypeEnd = arrowEnd!;
			t9555_new.stroke = raw.stroke;
			t9555_new.curve = raw.interpolate ?? (document.defaultInterpolate ?? defaultCurve);
			t9555_new.classes = (raw.stroke == 3) ? "" : "edge-thickness-normal edge-pattern-solid flowchart-link";
			t9555_new.styles = <String>[...(document.defaultEdgeStyles ?? (<String>[])), ...(raw.styles ?? (<String>[]))];
			t9555_new.cssCompiledStyles = compiled;
			t9555_new.animated = ((raw.animate ?? false) || (raw.animation != null)) || compiled.any((String s) => s.contains("animation"));
			t9555_new.animationClass = ((animation = raw.animation) != null) ? "edge-animation-${animation!}" : ((raw.animate ?? false) ? "edge-animation-fast" : null);
			int? t9557_p;
			t9555_new.step = ((t9557_p = raw.step) != null) ? (FlowEdgeStep(t9557_p!, stepCount, duration, stepNumbers)) : null;
			t9555_new.keepsPoints = stepNumbers && (stepCount > 0);
			edges.add(t9555_new);
		}
		return (nodes, edges);
	}

	static String? metadataString(MermaidValue? metadata, String key) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? mapping = null;
		MermaidValue t9559_p;
		return (((((mapping = metadata) != null) && (mapping!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(mapping!.entries, key, value, null))) && (((t9559_p = value[0]!) != null) && (t9559_p.kind == 3))) ? value[0]!.string : null;
	}

	static List<String> compiledStyles(Map<String, FlowchartClass> classes, List<String> names) {
		List<String> compiled = <String>[];
		List<String> t9561_l = names;
		int t9562_n = t9561_l.length;
		for (int t9563_i = 0; t9563_i < t9562_n; t9563_i++) {
			String name = t9561_l[t9563_i];
			{
				List<FlowchartClass?> cls = List<FlowchartClass?>.filled(1, null);
				if (dictionaryTryGetValue<String, FlowchartClass>(classes, name, cls, null)) {
					List<String> t9564_l = cls[0]!.styles;
					int t9565_n = t9564_l.length;
					for (int t9566_i = 0; t9566_i < t9565_n; t9566_i++) {
						String style = t9564_l[t9566_i];
						{
							compiled.add(StringTrim.trimString(style));
						}
					}
					List<String> t9567_l = cls[0]!.textStyles;
					int t9568_n = t9567_l.length;
					for (int t9569_i = 0; t9569_i < t9568_n; t9569_i++) {
						String style = t9567_l[t9569_i];
						{
							compiled.add(StringTrim.trimString(style));
						}
					}
				}
			}
		}
		return compiled;
	}
}
