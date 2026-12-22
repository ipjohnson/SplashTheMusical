// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartAxisTheme {
	String? titleColor = null;
	String? labelColor = null;
	String? tickColor = null;
	String? axisLineColor = null;

	XyChartAxisTheme(String? TitleColor, String? LabelColor, String? TickColor, String? AxisLineColor) {
		this.titleColor = TitleColor;
		this.labelColor = LabelColor;
		this.tickColor = TickColor;
		this.axisLineColor = AxisLineColor;
	}

	XyChartAxisTheme._copy(XyChartAxisTheme other) {
		this.titleColor = other.titleColor;
		this.labelColor = other.labelColor;
		this.tickColor = other.tickColor;
		this.axisLineColor = other.axisLineColor;
	}

	XyChartAxisTheme copy() {
		return XyChartAxisTheme._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartAxisTheme && this.titleColor == other.titleColor && this.labelColor == other.labelColor && this.tickColor == other.tickColor && this.axisLineColor == other.axisLineColor;
	}

	@override
	int get hashCode => Object.hash(this.titleColor, this.labelColor, this.tickColor, this.axisLineColor);
}
