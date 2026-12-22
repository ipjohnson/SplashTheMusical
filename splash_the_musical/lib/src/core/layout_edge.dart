// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LayoutEdge {
	late String id;
	int source = -1;
	int target = -1;
	int sourceGroup = -1;
	int targetGroup = -1;
	double minLength = 1.0;
	bool invisible = false;
	int line = 0;
	int declared = -1;
	double sourceMarker = 0.0;
	double targetMarker = 0.0;
	List<LayoutLabel> labels = <LayoutLabel>[];
	List<LayoutPoint> points = <LayoutPoint>[];
}
