// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartCollapse {

	static Set<String>? closed(FlowchartDocument document, DreadCollapseConfig auto, List<String>? host) {
		if ((host == null) && (!auto.set)) {
			return null;
		}
		Set<String> closed = <String>{};
		if (host != null) {
			Set<String> ids = <String>{};
			List<FlowchartSubgraph> t9403_l = document.subgraphs;
			int t9404_n = t9403_l.length;
			for (int t9405_i = 0; t9405_i < t9404_n; t9405_i++) {
				FlowchartSubgraph subgraph = t9403_l[t9405_i];
				{
					ids.add(subgraph.id);
				}
			}
			List<String> t9406_l = host!;
			int t9407_n = t9406_l.length;
			for (int t9408_i = 0; t9408_i < t9407_n; t9408_i++) {
				String id = t9406_l[t9408_i];
				{
					if (ids.contains(id)) {
						closed.add(id);
					}
				}
			}
			return closed;
		}
		(Map<String, String>, Set<String>) t9409_t = FlowchartCollapse.parents(document);
		Map<String, String> parent_1 = t9409_t.$1;
		Set<String> parent_2 = t9409_t.$2;
		int nodes = 0;
		List<FlowchartNode> t9410_l = document.nodes;
		int t9411_n = t9410_l.length;
		for (int t9412_i = 0; t9412_i < t9411_n; t9412_i++) {
			FlowchartNode node = t9410_l[t9412_i];
			{
				nodes += parent_2.contains(node.id) ? 0 : 1;
			}
		}
		bool applies = (nodes.toDouble()) > (auto.over ?? 0.0);
		double from = math.max(auto.depth ?? 1.0, 1.0);
		List<FlowchartSubgraph> t9413_l = document.subgraphs;
		int t9414_n = t9413_l.length;
		for (int t9415_i = 0; t9415_i < t9414_n; t9415_i++) {
			FlowchartSubgraph subgraph = t9413_l[t9415_i];
			{
				String? view = FlowchartCollapse.view(subgraph);
				if ((view == "collapsed") || ((applies && (view != "expanded")) && ((FlowchartCollapse.depth(parent_1, subgraph.id).toDouble()) >= from))) {
					closed.add(subgraph.id);
				}
			}
		}
		return closed;
	}

	static List<DiagramGroup> groups(FlowchartDocument document, DreadCollapseConfig auto, List<String>? host) {
		Set<String>? closed = FlowchartCollapse.closed(document, auto, host);
		(Map<String, String>, Set<String>) t9416_t = FlowchartCollapse.parents(document);
		Map<String, String> parent_1 = t9416_t.$1;
		Set<String> parent_2 = t9416_t.$2;
		List<DiagramGroup> groups = <DiagramGroup>[];
		List<FlowchartSubgraph> t9417_l = document.subgraphs;
		int t9418_n = t9417_l.length;
		for (int t9419_i = 0; t9419_i < t9418_n; t9419_i++) {
			FlowchartSubgraph subgraph = t9417_l[t9419_i];
			{
				List<String?> holder = List<String?>.filled(1, null);
				groups.add(DiagramGroup(subgraph.id, CharIsWhiteSpace.isNullOrWhiteSpace(subgraph.title) ? subgraph.id : subgraph.title, (dictionaryTryGetValue<String, String>(parent_1, subgraph.id, holder, null)) ? holder[0]! : null, FlowchartCollapse.depth(parent_1, subgraph.id), FlowchartCollapse.leaves(document, parent_2, subgraph.id, 0), (closed != null) ? closed!.contains(subgraph.id) : FlowchartCollapse.collapsed(subgraph)));
			}
		}
		return groups;
	}

	static int leaves(FlowchartDocument document, Set<String> subgraphs, String id, int depth) {
		int count = 0;
		List<FlowchartSubgraph> t9420_l = document.subgraphs;
		int t9421_n = t9420_l.length;
		for (int t9422_i = 0; t9422_i < t9421_n; t9422_i++) {
			FlowchartSubgraph subgraph = t9420_l[t9422_i];
			{
				if (subgraph.id != id) {
					continue;
				}
				List<String> t9423_l = subgraph.nodes;
				int t9424_n = t9423_l.length;
				for (int t9425_i = 0; t9425_i < t9424_n; t9425_i++) {
					String child = t9423_l[t9425_i];
					{
						count += (subgraphs.contains(child) && (depth < 64)) ? FlowchartCollapse.leaves(document, subgraphs, child, depth + 1) : (subgraphs.contains(child) ? 0 : 1);
					}
				}
			}
		}
		return count;
	}

	static bool collapsed(FlowchartSubgraph subgraph) {
		return FlowchartCollapse.view(subgraph) == "collapsed";
	}

	static (Map<String, String>, Set<String>) parents(FlowchartDocument document) {
		Set<String> subgraphs = <String>{};
		List<FlowchartSubgraph> t9426_l = document.subgraphs;
		int t9427_n = t9426_l.length;
		for (int t9428_i = 0; t9428_i < t9427_n; t9428_i++) {
			FlowchartSubgraph subgraph = t9426_l[t9428_i];
			{
				subgraphs.add(subgraph.id);
			}
		}
		Map<String, String> of = <String, String>{};
		List<FlowchartSubgraph> t9429_l = document.subgraphs;
		int t9430_n = t9429_l.length;
		for (int t9431_i = 0; t9431_i < t9430_n; t9431_i++) {
			FlowchartSubgraph subgraph = t9429_l[t9431_i];
			{
				List<String> t9432_l = subgraph.nodes;
				int t9433_n = t9432_l.length;
				for (int t9434_i = 0; t9434_i < t9433_n; t9434_i++) {
					String child = t9432_l[t9434_i];
					{
						if (subgraphs.contains(child)) {
							of[child] = subgraph.id;
						}
					}
				}
			}
		}
		return (of, subgraphs);
	}

	static int depth(Map<String, String> parent, String id) {
		int depth = 1;
		Set<String> seen = <String>{id};
		String current = id;
		List<String?> next = List<String?>.filled(1, null);
		while ((dictionaryTryGetValue<String, String>(parent, current, next, null)) && seen.add(next[0]!)) {
			current = next[0]!;
			depth++;
		}
		return depth;
	}

	static String? view(FlowchartSubgraph subgraph) {
		List<MermaidValue?> view = List<MermaidValue?>.filled(1, null);
		MermaidValue? metadata = null;
		return (((((metadata = subgraph.metadata) != null) && (metadata!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(metadata!.entries, "view", view, null))) && (view[0]!.kind == 3)) ? view[0]!.string : null;
	}
}
