// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyDataNode {
	late final String id;
	late String label;
	double x = 0.0;
	double y = 0.0;
	String className = "";
	double? labelOffsetX = null;
	double? labelOffsetY = null;
	bool? inertia = null;
	int? sourceStrategy = null;
	bool inPipeline = false;
	bool isPipelineParent = false;

	WardleyDataNode(String id, String label) {
		this.id = id;
		this.label = label;
	}
}
