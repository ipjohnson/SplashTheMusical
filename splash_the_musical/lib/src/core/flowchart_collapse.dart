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
			List<FlowchartSubgraph> t9269_l = document.subgraphs;
			int t9270_n = t9269_l.length;
			for (int t9271_i = 0; t9271_i < t9270_n; t9271_i++) {
				FlowchartSubgraph subgraph = t9269_l[t9271_i];
				{
					ids.add(subgraph.id);
				}
			}
			List<String> t9272_l = host!;
			int t9273_n = t9272_l.length;
			for (int t9274_i = 0; t9274_i < t9273_n; t9274_i++) {
				String id = t9272_l[t9274_i];
				{
					if (ids.contains(id)) {
						closed.add(id);
					}
				}
			}
			return closed;
		}
		(Map<String, String>, Set<String>) t9275_t = FlowchartCollapse.parents(document);
		Map<String, String> parent_1 = t9275_t.$1;
		Set<String> parent_2 = t9275_t.$2;
		int nodes = 0;
		List<FlowchartNode> t9276_l = document.nodes;
		int t9277_n = t9276_l.length;
		for (int t9278_i = 0; t9278_i < t9277_n; t9278_i++) {
			FlowchartNode node = t9276_l[t9278_i];
			{
				nodes += parent_2.contains(node.id) ? 0 : 1;
			}
		}
		bool applies = (nodes.toDouble()) > (auto.over ?? 0.0);
		double from = math.max(auto.depth ?? 1.0, 1.0);
		List<FlowchartSubgraph> t9279_l = document.subgraphs;
		int t9280_n = t9279_l.length;
		for (int t9281_i = 0; t9281_i < t9280_n; t9281_i++) {
			FlowchartSubgraph subgraph = t9279_l[t9281_i];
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
		(Map<String, String>, Set<String>) t9282_t = FlowchartCollapse.parents(document);
		Map<String, String> parent_1 = t9282_t.$1;
		Set<String> parent_2 = t9282_t.$2;
		List<DiagramGroup> groups = <DiagramGroup>[];
		List<FlowchartSubgraph> t9283_l = document.subgraphs;
		int t9284_n = t9283_l.length;
		for (int t9285_i = 0; t9285_i < t9284_n; t9285_i++) {
			FlowchartSubgraph subgraph = t9283_l[t9285_i];
			{
				List<String?> holder = List<String?>.filled(1, null);
				groups.add(DiagramGroup(subgraph.id, CharIsWhiteSpace.isNullOrWhiteSpace(subgraph.title) ? subgraph.id : subgraph.title, (dictionaryTryGetValue<String, String>(parent_1, subgraph.id, holder, null)) ? holder[0]! : null, FlowchartCollapse.depth(parent_1, subgraph.id), FlowchartCollapse.leaves(document, parent_2, subgraph.id, 0), (closed != null) ? closed!.contains(subgraph.id) : FlowchartCollapse.collapsed(subgraph)));
			}
		}
		return groups;
	}

	static int leaves(FlowchartDocument document, Set<String> subgraphs, String id, int depth) {
		int count = 0;
		List<FlowchartSubgraph> t9286_l = document.subgraphs;
		int t9287_n = t9286_l.length;
		for (int t9288_i = 0; t9288_i < t9287_n; t9288_i++) {
			FlowchartSubgraph subgraph = t9286_l[t9288_i];
			{
				if (subgraph.id != id) {
					continue;
				}
				List<String> t9289_l = subgraph.nodes;
				int t9290_n = t9289_l.length;
				for (int t9291_i = 0; t9291_i < t9290_n; t9291_i++) {
					String child = t9289_l[t9291_i];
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
		List<FlowchartSubgraph> t9292_l = document.subgraphs;
		int t9293_n = t9292_l.length;
		for (int t9294_i = 0; t9294_i < t9293_n; t9294_i++) {
			FlowchartSubgraph subgraph = t9292_l[t9294_i];
			{
				subgraphs.add(subgraph.id);
			}
		}
		Map<String, String> of = <String, String>{};
		List<FlowchartSubgraph> t9295_l = document.subgraphs;
		int t9296_n = t9295_l.length;
		for (int t9297_i = 0; t9297_i < t9296_n; t9297_i++) {
			FlowchartSubgraph subgraph = t9295_l[t9297_i];
			{
				List<String> t9298_l = subgraph.nodes;
				int t9299_n = t9298_l.length;
				for (int t9300_i = 0; t9300_i < t9299_n; t9300_i++) {
					String child = t9298_l[t9300_i];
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
