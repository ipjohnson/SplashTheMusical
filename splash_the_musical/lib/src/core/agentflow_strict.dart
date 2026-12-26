// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AgentflowStrict {

	static AgentflowDocument strip(AgentflowDocument document, StrictStyler styler) {
		AgentflowDocument t6565_new = AgentflowDocument();
		t6565_new.direction = document.direction;
		AgentflowDocument copy = document.copyPreambleTo<AgentflowDocument>(t6565_new);
		List<AgentflowClass> t6566_l = document.classes;
		int t6567_n = t6566_l.length;
		for (int t6568_i = 0; t6568_i < t6567_n; t6568_i++) {
			AgentflowClass definition = t6566_l[t6568_i];
			{
				styler.drop("classDef ${definition.id}");
			}
		}
		if ((document.defaultEdgeStyles != null) || (document.defaultInterpolate != null)) {
			styler.drop("linkStyle default");
		}
		listAddRange(copy.globalNodes, document.globalNodes);
		List<AgentflowNode> t6569_l = document.nodes;
		int t6570_n = t6569_l.length;
		for (int t6571_i = 0; t6571_i < t6570_n; t6571_i++) {
			AgentflowNode node = t6569_l[t6571_i];
			{
				copy.nodes.add(AgentflowStrict.node(node, styler));
			}
		}
		for (int i = 0; i < document.edges.length; i++) {
			copy.edges.add(AgentflowStrict.edge(document.edges[i], i, styler));
		}
		List<AgentflowFlow> t6572_l = document.flows;
		int t6573_n = t6572_l.length;
		for (int t6574_i = 0; t6574_i < t6573_n; t6574_i++) {
			AgentflowFlow flow = t6572_l[t6574_i];
			{
				List<String> classes = styler.classes(flow.classes, flow.id)!;
				if (identical(classes, flow.classes)) {
					copy.flows.add(flow);
					continue;
				}
				AgentflowFlow styled = AgentflowFlow(flow.id);
				styled.title = flow.title;
				styled.labelType = flow.labelType;
				styled.nodes = flow.nodes;
				styled.direction = flow.direction;
				styled.metadata = flow.metadata;
				styled.classes = classes;
				copy.flows.add(styled);
			}
		}
		return copy;
	}

	static AgentflowNode node(AgentflowNode node, StrictStyler styler) {
		if (node.styles.length > 0) {
			styler.drop("style on ${node.id}");
		}
		List<String> classes = styler.classes(node.classes, node.id)!;
		if ((node.styles.length == 0) && (identical(classes, node.classes))) {
			return node;
		}
		AgentflowNode t6575_new = AgentflowNode(node.id);
		t6575_new.label = node.label;
		t6575_new.labelType = node.labelType;
		t6575_new.shape = node.shape;
		t6575_new.isConnector = node.isConnector;
		t6575_new.metadata = node.metadata;
		t6575_new.classes = classes;
		t6575_new.link = node.link;
		t6575_new.linkTarget = node.linkTarget;
		t6575_new.tooltip = node.tooltip;
		return t6575_new;
	}

	static AgentflowEdge edge(AgentflowEdge edge, int index, StrictStyler styler) {
		if (edge.styles != null) {
			styler.drop("linkStyle ${index.toString()}");
		}
		List<String> classes = styler.classes(edge.classes, edge.id)!;
		if ((edge.styles == null) && (identical(classes, edge.classes))) {
			return edge;
		}
		AgentflowEdge t6576_new = AgentflowEdge(edge.start, edge.end, edge.id);
		t6576_new.isUserDefinedId = edge.isUserDefinedId;
		t6576_new.kind = edge.kind;
		t6576_new.length = edge.length;
		t6576_new.label = edge.label;
		t6576_new.labelType = edge.labelType;
		t6576_new.metadata = edge.metadata;
		t6576_new.classes = classes;
		t6576_new.interpolate = edge.interpolate;
		return t6576_new;
	}
}
