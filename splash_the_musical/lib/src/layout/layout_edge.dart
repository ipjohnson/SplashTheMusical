// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class LayoutEdge {
	double minLen = 1.0;
	double weight = 1.0;
	double width = 0.0;
	double height = 0.0;
	double labelOffset = 10.0;
	String labelPos = "r";
	bool reversed = false;
	String? forwardName = null;
	bool nestingEdge = false;
	double labelRank = double.nan;
	List<PathPoint>? points = null;
	bool hasPosition = false;
	double x = double.nan;
	double y = double.nan;
}
