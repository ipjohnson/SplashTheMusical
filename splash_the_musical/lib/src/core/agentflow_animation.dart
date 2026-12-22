// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AgentflowAnimation {

	static AnimationScope scope(AgentflowDocument document) {
		(List<FlowNode>, List<FlowEdge>) t6020_t = AgentflowData.get(document, MermaidConfig());
		List<FlowNode>? nodes = t6020_t.$1;
		List<FlowEdge>? edges = t6020_t.$2;
		Map<String, FlowNode> drawn = <String, FlowNode>{};
		List<FlowNode> t6021_l = nodes!;
		int t6022_n = t6021_l.length;
		for (int t6023_i = 0; t6023_i < t6022_n; t6023_i++) {
			FlowNode node = t6021_l[t6023_i];
			{
				dictionaryTryAdd(drawn, node.id, node);
			}
		}
		Map<String, List<String>> classes = <String, List<String>>{};
		List<AgentflowFlow> t6024_l = document.flows;
		int t6025_n = t6024_l.length;
		for (int t6026_i = 0; t6026_i < t6025_n; t6026_i++) {
			AgentflowFlow flow = t6024_l[t6026_i];
			{
				classes[flow.id] = flow.classes;
			}
		}
		List<AgentflowNode> t6027_l = document.nodes;
		int t6028_n = t6027_l.length;
		for (int t6029_i = 0; t6029_i < t6028_n; t6029_i++) {
			AgentflowNode vertex = t6027_l[t6029_i];
			{
				classes[vertex.id] = vertex.classes;
			}
		}
		List<ScopeElement> elements = <ScopeElement>[];
		Map<String, List<String>> children = <String, List<String>>{};
		Set<String> added = <String>{};
		List<String> ids = <String>[];
		List<AgentflowNode> t6030_l = document.nodes;
		int t6031_n = t6030_l.length;
		for (int t6032_i = 0; t6032_i < t6031_n; t6032_i++) {
			AgentflowNode node = t6030_l[t6032_i];
			{
				ids.add(node.id);
			}
		}
		List<AgentflowFlow> t6033_l = document.flows;
		int t6034_n = t6033_l.length;
		for (int t6035_i = 0; t6035_i < t6034_n; t6035_i++) {
			AgentflowFlow flow = t6033_l[t6035_i];
			{
				ids.add(flow.id);
			}
		}
		List<String> t6036_l = ids;
		int t6037_n = t6036_l.length;
		for (int t6038_i = 0; t6038_i < t6037_n; t6038_i++) {
			String id = t6036_l[t6038_i];
			{
				List<FlowNode?> node = List<FlowNode?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, FlowNode>(drawn, id, node, null))) || (!added.add(id))) {
					continue;
				}
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, node[0]!.isGroup ? 1 : 0), id, node[0]!.label, null, null, (classes[id]) ?? (<String>[])));
				String? parent = null;
				if ((parent = node[0]!.parentId) != null) {
					List<List<String>?> members = List<List<String>?>.filled(1, null);
					if (!(dictionaryTryGetValue<String, List<String>>(children, parent!, members, null))) {
						children[parent!] = members[0] = <String>[];
					}
					members[0]!.add(id);
				}
			}
		}
		Map<String, AgentflowEdge> raw = <String, AgentflowEdge>{};
		List<AgentflowEdge> t6040_l = document.edges;
		int t6041_n = t6040_l.length;
		for (int t6042_i = 0; t6042_i < t6041_n; t6042_i++) {
			AgentflowEdge edge = t6040_l[t6042_i];
			{
				dictionaryTryAdd(raw, edge.id, edge);
			}
		}
		List<FlowEdge> t6043_l = edges!;
		int t6044_n = t6043_l.length;
		for (int t6045_i = 0; t6045_i < t6044_n; t6045_i++) {
			FlowEdge edge = t6043_l[t6045_i];
			{
				AgentflowEdge? source = raw[edge.id];
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(edge.id, 2), ((source != null) && (source!.isUserDefinedId == true)) ? edge.id : null, edge.label, edge.start, edge.end, (source == null) ? (<String>[]) : source!.classes));
			}
		}
		return AnimationScope.graph("agentflow diagram", elements, children, null, false, null, null, null, null);
	}
}
