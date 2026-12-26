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
		List<FlowNode> t10003_l = graph.layoutNodes;
		int t10004_n = t10003_l.length;
		for (int t10005_i = 0; t10005_i < t10004_n; t10005_i++) {
			FlowNode node = t10003_l[t10005_i];
			{
				this.nodeById[node.id] = node;
			}
		}
		List<FlowEdge> t10006_l = graph.layoutEdges;
		int t10007_n = t10006_l.length;
		for (int t10008_i = 0; t10008_i < t10007_n; t10008_i++) {
			FlowEdge edge = t10006_l[t10008_i];
			{
				this.edgeById[edge.id] = edge;
			}
		}
	}
}
