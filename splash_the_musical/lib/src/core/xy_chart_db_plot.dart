// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartDbPlot {
	int kind = 0;
	late String title;
	late List<(String, double?)> data;
	List<String>? pointLabels = null;

	XyChartDbPlot(int Kind, String Title, List<(String, double?)> Data, List<String>? PointLabels) {
		this.kind = Kind;
		this.title = Title;
		this.data = Data;
		this.pointLabels = PointLabels;
	}

	XyChartDbPlot._copy(XyChartDbPlot other) {
		this.kind = other.kind;
		this.title = other.title;
		this.data = other.data;
		this.pointLabels = other.pointLabels;
	}

	XyChartDbPlot copy() {
		return XyChartDbPlot._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartDbPlot && this.kind == other.kind && this.title == other.title && this.data == other.data && this.pointLabels == other.pointLabels;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.title, this.data, this.pointLabels);
}
