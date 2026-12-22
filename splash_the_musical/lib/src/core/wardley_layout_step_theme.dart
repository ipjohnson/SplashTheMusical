// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyLayoutStepTheme {
	MermaidValue? variables = null;
	MermaidValue? _wardley = null;

	WardleyLayoutStepTheme(MermaidValue? variables) {
		this.variables = variables;
		this._wardley = WardleyLayoutStepTheme.member(variables, "wardley");
	}

	String? get backgroundColor {
		return this.get("backgroundColor") ?? (WardleyLayoutStepTheme.text(WardleyLayoutStepTheme.member(this.variables, "background")) ?? "#fff");
	}

	String? get axisColor {
		return this.get("axisColor") ?? "#000";
	}

	String? get axisTextColor {
		return this.get("axisTextColor") ?? (WardleyLayoutStepTheme.text(WardleyLayoutStepTheme.member(this.variables, "primaryTextColor")) ?? "#222");
	}

	String? get gridColor {
		return this.get("gridColor") ?? "rgba(100, 100, 100, 0.2)";
	}

	String? get componentFill {
		return this.get("componentFill") ?? "#fff";
	}

	String? get componentStroke {
		return this.get("componentStroke") ?? "#000";
	}

	String? get componentLabelColor {
		return this.get("componentLabelColor") ?? (WardleyLayoutStepTheme.text(WardleyLayoutStepTheme.member(this.variables, "primaryTextColor")) ?? "#222");
	}

	String? get linkStroke {
		return this.get("linkStroke") ?? "#000";
	}

	String? get evolutionStroke {
		return this.get("evolutionStroke") ?? "#dc3545";
	}

	String? get(String name) {
		return WardleyLayoutStepTheme.text(WardleyLayoutStepTheme.member(this._wardley, name));
	}

	static MermaidValue? member(MermaidValue? value, String name) {
		return ((value != null) && (value!.kind == 5)) ? value!.getItem(name) : null;
	}

	static String? text(MermaidValue? value) {
		int t17538_s = 0;
		return (value == null) ? null : (((t17538_s = value!.kind) == 3) ? value!.string : ((t17538_s == 2) ? JsNumber.toString_(value!.number) : null));
	}
}
