// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SankeyNode {
	int index = 0;
	final List<SankeyLink> sourceLinks = <SankeyLink>[];
	final List<SankeyLink> targetLinks = <SankeyLink>[];
	double value = 0.0;
	int depth = 0;
	int height = 0;
	int layer = 0;
	double x0 = double.nan;
	double x1 = double.nan;
	double y0 = double.nan;
	double y1 = double.nan;

	SankeyNode(int index) {
		this.index = index;
	}
}
