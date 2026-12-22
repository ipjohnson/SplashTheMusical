// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ElkGraph {
	late ElkGraphNode root;
	List<ElkGraphEdge> edges = <ElkGraphEdge>[];
	final Map<String, ElkGraphNode> nodes = <String, ElkGraphNode>{};
	Map<ElkGraphNode, String>? madeEngineIds = null;
	final Map<String, String> parentById = <String, String>{};
	List<FlowNode> layoutNodes = <FlowNode>[];
	List<FlowEdge> layoutEdges = <FlowEdge>[];

	String engineId(ElkGraphNode node) {
		List<String?> id = List<String?>.filled(1, null);
		Map<ElkGraphNode, String>? made = null;
		return (((made = this.madeEngineIds) != null) && (dictionaryTryGetValue<ElkGraphNode, String>(made!, node, id, null))) ? id[0]! : node.id;
	}
}
