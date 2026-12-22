// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SankeyLink {
	int index = 0;
	late final SankeyNode source;
	late final SankeyNode target;
	double value = 0.0;
	double width = double.nan;
	double y0 = double.nan;
	double y1 = double.nan;

	SankeyLink(int index, SankeyNode source, SankeyNode target, double value) {
		this.index = index;
		this.source = source;
		this.target = target;
		this.value = value;
	}
}
