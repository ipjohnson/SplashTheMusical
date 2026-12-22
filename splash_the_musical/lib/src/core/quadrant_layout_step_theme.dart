// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantLayoutStepTheme {
	late MermaidConfig config;

	QuadrantLayoutStepTheme.ofMermaidConfig(MermaidConfig config) {
		this.config = config;
	}

	QuadrantLayoutStepTheme();

	QuadrantLayoutStepTheme._copy(QuadrantLayoutStepTheme other) {
		this.config = other.config;
	}

	QuadrantLayoutStepTheme copy() {
		return QuadrantLayoutStepTheme._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is QuadrantLayoutStepTheme && this.config == other.config;
	}

	@override
	int get hashCode => this.config.hashCode;

	String? get(String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		int t13547_s = 0;
		return ((((variables = this.config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) ? (((t13547_s = value[0]!.kind) == 3) ? value[0]!.string : ((t13547_s == 2) ? JsNumber.toString_(value[0]!.number) : null)) : null;
	}
}
