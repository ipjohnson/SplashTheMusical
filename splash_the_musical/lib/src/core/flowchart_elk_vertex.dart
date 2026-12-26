// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartElkVertex {
	late ElkGraphNode elk;
	bool hasOffset = false;
	bool placed = false;
	double posX = 0.0;
	double posY = 0.0;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	(double, double)? elkOrigin = null;

	FlowNode get node {
		return this.elk.node!;
	}

	bool get isGroup {
		return this.node.isGroup;
	}

	String get id {
		return this.elk.id;
	}
}
