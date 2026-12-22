// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartElkOutput {
	late final ElkGraph graph;
	late final ElkResult result;
	final Map<String, FlowchartElkVertex> vertices = <String, FlowchartElkVertex>{};
	final Map<String, FlowNode> nodeById = <String, FlowNode>{};
	final Map<String, FlowEdge> edgeById = <String, FlowEdge>{};

	FlowchartElkOutput(ElkGraph graph, ElkResult result) {
		this.graph = graph;
		this.result = result;
		for (final MapEntry(key: id, value: node) in graph.nodes.entries) {
			{
				FlowchartElkVertex vertex = FlowchartElkVertex();
				vertex.elk = node;
				this.vertices[id] = vertex;
			}
		}
		List<FlowNode> t10134_l = graph.layoutNodes;
		int t10135_n = t10134_l.length;
		for (int t10136_i = 0; t10136_i < t10135_n; t10136_i++) {
			FlowNode node = t10134_l[t10136_i];
			{
				this.nodeById[node.id] = node;
			}
		}
		List<FlowEdge> t10137_l = graph.layoutEdges;
		int t10138_n = t10137_l.length;
		for (int t10139_i = 0; t10139_i < t10138_n; t10139_i++) {
			FlowEdge edge = t10137_l[t10139_i];
			{
				this.edgeById[edge.id] = edge;
			}
		}
	}
}
