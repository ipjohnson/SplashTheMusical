// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseLayoutHandledConstraints {
	List<List<String>>? vertical = null;
	List<List<String>>? horizontal = null;
	List<FcoseRelativeConstraint?>? relative = null;
	final Map<String, CoseNode> idToNode = <String, CoseNode>{};
	final Map<String, List<String>> dummyToNodeVertical = <String, List<String>>{};
	final Map<String, List<String>> dummyToNodeHorizontal = <String, List<String>>{};
	final List<String> nodesInRelativeHorizontal = <String>[];
	final List<String> nodesInRelativeVertical = <String>[];
	final Map<String, List<(bool, String, double)>> relativeHorizontal = <String, List<(bool, String, double)>>{};
	final Map<String, List<(bool, String, double)>> relativeVertical = <String, List<(bool, String, double)>>{};
	final Map<String, double> tempPositionHorizontal = <String, double>{};
	final Map<String, double> tempPositionVertical = <String, double>{};

	FcoseLayoutHandledConstraints(FcoseConstraints constraints, FcoseLayout layout) {
		this.vertical = (constraints.vertical.length > 0) ? constraints.vertical : null;
		this.horizontal = (constraints.horizontal.length > 0) ? constraints.horizontal : null;
		this.relative = (constraints.relative.length > 0) ? (List<FcoseRelativeConstraint?>.of(<FcoseRelativeConstraint?>[...constraints.relative], growable: false)) : null;
		for (int i = 0; i < layout._graph.count; i++) {
			this.idToNode[layout._graph.nodes[i].id] = layout._nodes[i]!;
		}
	}
}
