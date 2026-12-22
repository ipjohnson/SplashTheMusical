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
			MermaidValue t9648_p;
			return (closed != null) ? closed!.contains(id) : ((((dictionaryTryGetValue<String, FlowchartSubgraph>(lookup, id, s, null)) && (((metadata = s[0]!.metadata) != null) && (metadata!.kind == 5))) && (dictionaryTryGetValue<String, MermaidValue>(metadata!.entries, "view", view, null))) && ((((t9648_p = view[0]!) != null) && (t9648_p.kind == 3)) && (t9648_p.string == "collapsed")));
		}
		List<FlowchartSubgraph> t9651_l = subgraphs;
		int t9652_n = t9651_l.length;
		for (int t9653_i = 0; t9653_i < t9652_n; t9653_i++) {
			FlowchartSubgraph subgraph = t9651_l[t9653_i];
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
		List<FlowchartSubgraph> t9654_l = subgraphs;
		int t9655_n = t9654_l.length;
		for (int t9656_i = 0; t9656_i < t9655_n; t9656_i++) {
			FlowchartSubgraph subgraph = t9654_l[t9656_i];
			{
				List<String> t9657_l = subgraph.nodes;
				int t9658_n = t9657_l.length;
				for (int t9659_i = 0; t9659_i < t9658_n; t9659_i++) {
					String child = t9657_l[t9659_i];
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
		List<FlowchartSubgraph> t9660_l = subgraphs;
		int t9661_n = t9660_l.length;
		for (int t9662_i = 0; t9662_i < t9661_n; t9662_i++) {
			FlowchartSubgraph subgraph = t9660_l[t9662_i];
			{
				String? ancestor = null;
				if ((ancestor = outermostCollapsed(subgraph.id)) == null) {
					continue;
				}
				if (subgraph.id != ancestor!) {
					hidden.add(subgraph.id);
					collapsedAncestor[subgraph.id] = ancestor!;
				}
				List<String> t9664_l = subgraph.nodes;
				int t9665_n = t9664_l.length;
				for (int t9666_i = 0; t9666_i < t9665_n; t9666_i++) {
					String child = t9664_l[t9666_i];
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
		List<FlowchartSubgraph> t9667_l = subgraphs;
		int t9668_n = t9667_l.length;
		for (int t9669_i = 0; t9669_i < t9668_n; t9669_i++) {
			FlowchartSubgraph subgraph = t9667_l[t9669_i];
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
			List<String> t9670_l = (childrenOf[id]) ?? (<String>[]);
			int t9671_n = t9670_l.length;
			for (int t9672_i = 0; t9672_i < t9671_n; t9672_i++) {
				String child = t9670_l[t9672_i];
				{
					walk(child);
				}
			}
		}
		List<FlowchartSubgraph> t9673_l = subgraphs;
		int t9674_n = t9673_l.length;
		for (int t9675_i = 0; t9675_i < t9674_n; t9675_i++) {
			FlowchartSubgraph subgraph = t9673_l[t9675_i];
			{
				if (!subgraphParent.containsKey(subgraph.id)) {
					walk(subgraph.id);
				}
			}
		}
		Map<String, FlowchartClass> classes = <String, FlowchartClass>{};
		List<FlowchartClass> t9676_l = document.classes;
		int t9677_n = t9676_l.length;
		for (int t9678_i = 0; t9678_i < t9677_n; t9678_i++) {
			FlowchartClass cls = t9676_l[t9678_i];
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
			List<String> t9679_l = subgraph.nodes;
			int t9680_n = t9679_l.length;
			for (int t9681_i = 0; t9681_i < t9680_n; t9681_i++) {
				String id = t9679_l[t9681_i];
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
			FlowNode t9682_new = FlowNode();
			t9682_new.id = subgraph.id;
			t9682_new.label = FlowchartLabels.subgraphTitle(subgraph.title);
			t9682_new.labelType = subgraph.labelType;
			t9682_new.parentId = parents[subgraph.id];
			t9682_new.padding = 8.0;
			t9682_new.classes = StringJoin.joinCharIEnumerable(32, subgraph.classes);
			t9682_new.cssCompiledStyles = FlowchartData.compiledStyles(classes, subgraph.classes);
			t9682_new.colorIndex = (dictionaryTryGetValue<String, int>(declarationIndex, subgraph.id, colorIndex, 0)) ? colorIndex[0] : null;
			t9682_new.shape = collapsed ? "collapsedGroup" : "rect";
			t9682_new.dir = subgraph.direction;
			t9682_new.isGroup = !collapsed;
			t9682_new.isSubgraph = true;
			t9682_new.domId = subgraph.id;
			t9682_new.containerAlgorithm = collapsed ? 0 : FlowchartElk.containerAlgorithmOf(FlowchartData.metadataString(subgraph.metadata, "algorithm"));
			t9682_new.declared = ((collapsed && (firstHidden != null)) && (dictionaryTryGetValue<String, int>(firstHidden!, subgraph.id, first, 0))) ? FlowNode.declaredAt(first[0]) : (-1);
			nodes.add(t9682_new);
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
			FlowNode t9683_new = FlowNode();
			t9683_new.id = vertex.id;
			t9683_new.label = FlowchartLabels.sanitizedString(vertex.label);
			t9683_new.labelType = vertex.labelType;
			t9683_new.parentId = parents[vertex.id];
			t9683_new.padding = padding;
			t9683_new.classes = "default ${StringJoin.joinCharIEnumerable(32, vertex.classes)}";
			t9683_new.cssStyles = vertex.styles;
			t9683_new.cssCompiledStyles = FlowchartData.compiledStyles(classes, <String>["default", "node", ...vertex.classes]);
			t9683_new.declared = FlowNode.declaredAt(i);
			t9683_new.shape = FlowchartShapes.drawn(vertex);
			t9683_new.vertex = vertex;
			t9683_new.isGroup = groups.contains(vertex.id);
			t9683_new.domId = "flowchart-${vertex.id}-${i.toString()}";
			nodes.add(t9683_new);
		}
		List<FlowEdge> edges = <FlowEdge>[];
		int stepCount = 0;
		List<FlowchartEdge> t9684_l = document.edges;
		int t9685_n = t9684_l.length;
		for (int t9686_i = 0; t9686_i < t9685_n; t9686_i++) {
			FlowchartEdge raw = t9684_l[t9686_i];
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
			int t9687_s;
			(String, String) t9688_t = ((t9687_s = raw.type) == 2) ? ("none", "arrow_circle") : ((t9687_s == 3) ? ("none", "arrow_cross") : ((t9687_s == 4) ? ("arrow_point", "arrow_point") : ((t9687_s == 5) ? ("arrow_circle", "arrow_circle") : ((t9687_s == 6) ? ("arrow_cross", "arrow_cross") : ("none", "arrow_point")))));
			String? arrowStart = t9688_t.$1;
			String? arrowEnd = t9688_t.$2;
			if ((raw.stroke == 3) || (raw.type == 0)) {
				arrowStart = "none";
				arrowEnd = "none";
			}
			List<String> compiled = FlowchartData.compiledStyles(classes, raw.classes);
			String? animation = null;
			FlowEdge t9689_new = FlowEdge();
			t9689_new.id = raw.id;
			t9689_new.index = index;
			t9689_new.start = start;
			t9689_new.end = end;
			t9689_new.label = FlowchartLabels.sanitizedString(raw.label);
			t9689_new.labelType = raw.labelType;
			t9689_new.minLen = (raw.length ?? 1).toDouble();
			t9689_new.arrowTypeStart = arrowStart!;
			t9689_new.arrowTypeEnd = arrowEnd!;
			t9689_new.stroke = raw.stroke;
			t9689_new.curve = raw.interpolate ?? (document.defaultInterpolate ?? defaultCurve);
			t9689_new.classes = (raw.stroke == 3) ? "" : "edge-thickness-normal edge-pattern-solid flowchart-link";
			t9689_new.styles = <String>[...(document.defaultEdgeStyles ?? (<String>[])), ...(raw.styles ?? (<String>[]))];
			t9689_new.cssCompiledStyles = compiled;
			t9689_new.animated = ((raw.animate ?? false) || (raw.animation != null)) || compiled.any((String s) => s.contains("animation"));
			t9689_new.animationClass = ((animation = raw.animation) != null) ? "edge-animation-${animation!}" : ((raw.animate ?? false) ? "edge-animation-fast" : null);
			int? t9691_p;
			t9689_new.step = ((t9691_p = raw.step) != null) ? (FlowEdgeStep(t9691_p!, stepCount, duration, stepNumbers)) : null;
			t9689_new.keepsPoints = stepNumbers && (stepCount > 0);
			edges.add(t9689_new);
		}
		return (nodes, edges);
	}

	static String? metadataString(MermaidValue? metadata, String key) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? mapping = null;
		MermaidValue t9693_p;
		return (((((mapping = metadata) != null) && (mapping!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(mapping!.entries, key, value, null))) && (((t9693_p = value[0]!) != null) && (t9693_p.kind == 3))) ? value[0]!.string : null;
	}

	static List<String> compiledStyles(Map<String, FlowchartClass> classes, List<String> names) {
		List<String> compiled = <String>[];
		List<String> t9695_l = names;
		int t9696_n = t9695_l.length;
		for (int t9697_i = 0; t9697_i < t9696_n; t9697_i++) {
			String name = t9695_l[t9697_i];
			{
				List<FlowchartClass?> cls = List<FlowchartClass?>.filled(1, null);
				if (dictionaryTryGetValue<String, FlowchartClass>(classes, name, cls, null)) {
					List<String> t9698_l = cls[0]!.styles;
					int t9699_n = t9698_l.length;
					for (int t9700_i = 0; t9700_i < t9699_n; t9700_i++) {
						String style = t9698_l[t9700_i];
						{
							compiled.add(StringTrim.trimString(style));
						}
					}
					List<String> t9701_l = cls[0]!.textStyles;
					int t9702_n = t9701_l.length;
					for (int t9703_i = 0; t9703_i < t9702_n; t9703_i++) {
						String style = t9701_l[t9703_i];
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
