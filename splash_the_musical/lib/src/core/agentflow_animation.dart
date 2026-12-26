// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AgentflowAnimation {

	static AnimationScope scope(AgentflowDocument document) {
		(List<FlowNode>, List<FlowEdge>) t6072_t = AgentflowData.get(document, MermaidConfig());
		List<FlowNode>? nodes = t6072_t.$1;
		List<FlowEdge>? edges = t6072_t.$2;
		Map<String, FlowNode> drawn = <String, FlowNode>{};
		List<FlowNode> t6073_l = nodes!;
		int t6074_n = t6073_l.length;
		for (int t6075_i = 0; t6075_i < t6074_n; t6075_i++) {
			FlowNode node = t6073_l[t6075_i];
			{
				dictionaryTryAdd(drawn, node.id, node);
			}
		}
		Map<String, List<String>> classes = <String, List<String>>{};
		List<AgentflowFlow> t6076_l = document.flows;
		int t6077_n = t6076_l.length;
		for (int t6078_i = 0; t6078_i < t6077_n; t6078_i++) {
			AgentflowFlow flow = t6076_l[t6078_i];
			{
				classes[flow.id] = flow.classes;
			}
		}
		List<AgentflowNode> t6079_l = document.nodes;
		int t6080_n = t6079_l.length;
		for (int t6081_i = 0; t6081_i < t6080_n; t6081_i++) {
			AgentflowNode vertex = t6079_l[t6081_i];
			{
				classes[vertex.id] = vertex.classes;
			}
		}
		List<ScopeElement> elements = <ScopeElement>[];
		Map<String, List<String>> children = <String, List<String>>{};
		Set<String> added = <String>{};
		List<String> ids = <String>[];
		List<AgentflowNode> t6082_l = document.nodes;
		int t6083_n = t6082_l.length;
		for (int t6084_i = 0; t6084_i < t6083_n; t6084_i++) {
			AgentflowNode node = t6082_l[t6084_i];
			{
				ids.add(node.id);
			}
		}
		List<AgentflowFlow> t6085_l = document.flows;
		int t6086_n = t6085_l.length;
		for (int t6087_i = 0; t6087_i < t6086_n; t6087_i++) {
			AgentflowFlow flow = t6085_l[t6087_i];
			{
				ids.add(flow.id);
			}
		}
		List<String> t6088_l = ids;
		int t6089_n = t6088_l.length;
		for (int t6090_i = 0; t6090_i < t6089_n; t6090_i++) {
			String id = t6088_l[t6090_i];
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
		List<AgentflowEdge> t6092_l = document.edges;
		int t6093_n = t6092_l.length;
		for (int t6094_i = 0; t6094_i < t6093_n; t6094_i++) {
			AgentflowEdge edge = t6092_l[t6094_i];
			{
				dictionaryTryAdd(raw, edge.id, edge);
			}
		}
		List<FlowEdge> t6095_l = edges!;
		int t6096_n = t6095_l.length;
		for (int t6097_i = 0; t6097_i < t6096_n; t6097_i++) {
			FlowEdge edge = t6095_l[t6097_i];
			{
				AgentflowEdge? source = raw[edge.id];
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(edge.id, 2), ((source != null) && (source!.isUserDefinedId == true)) ? edge.id : null, edge.label, edge.start, edge.end, (source == null) ? (<String>[]) : source!.classes));
			}
		}
		return AnimationScope.graph("agentflow diagram", elements, children, null, false, null, null, null, null);
	}
}
