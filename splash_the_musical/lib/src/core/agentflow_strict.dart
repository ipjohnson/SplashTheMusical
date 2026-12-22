// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AgentflowStrict {

	static AgentflowDocument strip(AgentflowDocument document, StrictStyler styler) {
		AgentflowDocument t6513_new = AgentflowDocument();
		t6513_new.direction = document.direction;
		AgentflowDocument copy = document.copyPreambleTo<AgentflowDocument>(t6513_new);
		List<AgentflowClass> t6514_l = document.classes;
		int t6515_n = t6514_l.length;
		for (int t6516_i = 0; t6516_i < t6515_n; t6516_i++) {
			AgentflowClass definition = t6514_l[t6516_i];
			{
				styler.drop("classDef ${definition.id}");
			}
		}
		if ((document.defaultEdgeStyles != null) || (document.defaultInterpolate != null)) {
			styler.drop("linkStyle default");
		}
		listAddRange(copy.globalNodes, document.globalNodes);
		List<AgentflowNode> t6517_l = document.nodes;
		int t6518_n = t6517_l.length;
		for (int t6519_i = 0; t6519_i < t6518_n; t6519_i++) {
			AgentflowNode node = t6517_l[t6519_i];
			{
				copy.nodes.add(AgentflowStrict.node(node, styler));
			}
		}
		for (int i = 0; i < document.edges.length; i++) {
			copy.edges.add(AgentflowStrict.edge(document.edges[i], i, styler));
		}
		List<AgentflowFlow> t6520_l = document.flows;
		int t6521_n = t6520_l.length;
		for (int t6522_i = 0; t6522_i < t6521_n; t6522_i++) {
			AgentflowFlow flow = t6520_l[t6522_i];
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
		AgentflowNode t6523_new = AgentflowNode(node.id);
		t6523_new.label = node.label;
		t6523_new.labelType = node.labelType;
		t6523_new.shape = node.shape;
		t6523_new.isConnector = node.isConnector;
		t6523_new.metadata = node.metadata;
		t6523_new.classes = classes;
		t6523_new.link = node.link;
		t6523_new.linkTarget = node.linkTarget;
		t6523_new.tooltip = node.tooltip;
		return t6523_new;
	}

	static AgentflowEdge edge(AgentflowEdge edge, int index, StrictStyler styler) {
		if (edge.styles != null) {
			styler.drop("linkStyle ${index.toString()}");
		}
		List<String> classes = styler.classes(edge.classes, edge.id)!;
		if ((edge.styles == null) && (identical(classes, edge.classes))) {
			return edge;
		}
		AgentflowEdge t6524_new = AgentflowEdge(edge.start, edge.end, edge.id);
		t6524_new.isUserDefinedId = edge.isUserDefinedId;
		t6524_new.kind = edge.kind;
		t6524_new.length = edge.length;
		t6524_new.label = edge.label;
		t6524_new.labelType = edge.labelType;
		t6524_new.metadata = edge.metadata;
		t6524_new.classes = classes;
		t6524_new.interpolate = edge.interpolate;
		return t6524_new;
	}
}
