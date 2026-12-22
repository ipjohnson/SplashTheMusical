// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartLayoutStepTheme {
	MermaidValue? applied = null;

	XyChartLayoutStepTheme.ofMermaidValue(MermaidValue? applied) {
		this.applied = applied;
	}

	XyChartLayoutStepTheme();

	XyChartLayoutStepTheme._copy(XyChartLayoutStepTheme other) {
		this.applied = other.applied;
	}

	XyChartLayoutStepTheme copy() {
		return XyChartLayoutStepTheme._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartLayoutStepTheme && this.applied == other.applied;
	}

	@override
	int get hashCode => this.applied.hashCode;

	String? get(String name) {
		return XyChartLayoutStepTheme.text((this.applied == null) ? null : this.applied!.getItem(name)) ?? XyChartLayoutStepTheme.text((XyChartLayoutStep.defaultTheme == null) ? null : XyChartLayoutStep.defaultTheme!.getItem(name));
	}

	static String? text(MermaidValue? value) {
		if (value == null) {
			return null;
		}
		int t17846_s;
		return ((t17846_s = value!.kind) == 3) ? value!.string : ((t17846_s == 2) ? JsNumber.toString_(value!.number) : null);
	}
}
