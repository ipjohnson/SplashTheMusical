// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartLayoutStepPlot {
	late XyChartDbPlot data;
	late String color;

	XyChartLayoutStepPlot(XyChartDbPlot Data, String Color) {
		this.data = Data;
		this.color = Color;
	}

	XyChartLayoutStepPlot._copy(XyChartLayoutStepPlot other) {
		this.data = other.data;
		this.color = other.color;
	}

	XyChartLayoutStepPlot copy() {
		return XyChartLayoutStepPlot._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartLayoutStepPlot && this.data == other.data && this.color == other.color;
	}

	@override
	int get hashCode => Object.hash(this.data, this.color);

	int get kind {
		return this.data.kind;
	}
}
