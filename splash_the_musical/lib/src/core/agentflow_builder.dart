// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AgentflowBuilder {
	final AgentflowDocument _document = AgentflowDocument();
	final Map<String, int> _edgeCounts = <String, int>{};

	AgentflowBuilder direction(String direction) {
		this._document.direction = direction;
		return this;
	}

	AgentflowBuilder node(String id, String label, String? shape) {
		AgentflowNode node = AgentflowNode(id);
		node.label = label;
		node.labelType = 1;
		node.shape = "square";
		if (shape != null) {
			node.shape = AgentflowShapes.resolve(shape!);
			Map<String, MermaidValue> t6047_new = <String, MermaidValue>{};
			t6047_new["shape"] = MermaidValue.fromString(shape!);
			node.metadata = MermaidValue.fromEntries(t6047_new);
		}
		this._document.nodes.add(node);
		return this;
	}

	AgentflowBuilder connector(String id, String? title) {
		AgentflowNode t6048_new = AgentflowNode(id);
		t6048_new.isConnector = true;
		t6048_new.label = title ?? id;
		this._document.nodes.add(t6048_new);
		return this;
	}

	AgentflowBuilder edge(String start, String end, int kind, String? label) {
		String key = "${start}\u0000${end}";
		int count = dictionaryGetValueOrDefault<String, int>(this._edgeCounts, key, 0);
		this._edgeCounts[key] = count + 1;
		int counter = (count == 0) ? 0 : (count + 1);
		AgentflowEdge edge = AgentflowEdge(start, end, "L_${start}_${end}_${counter}");
		edge.kind = kind;
		if (label != null) {
			edge.label = label!;
			edge.labelType = 1;
		}
		this._document.edges.add(edge);
		return this;
	}

	AgentflowBuilder flow(String id, String title, List<String?> members) {
		AgentflowFlow flow = AgentflowFlow(id);
		flow.title = title;
		flow.labelType = 1;
		listAddRange(flow.nodes, members.cast<String>());
		this._document.flows.add(flow);
		return this;
	}

	AgentflowDocument build() {
		return this._document;
	}
}
