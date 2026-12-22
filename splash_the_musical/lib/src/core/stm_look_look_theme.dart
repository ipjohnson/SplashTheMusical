// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StmLookLookTheme implements IThemeProvider {
	late String name;
	late Map<String, MermaidValue> variables;

	StmLookLookTheme(String name, Map<String, MermaidValue> variables) {
		this.name = name;
		this.variables = variables;
	}

	bool hasTheme(String theme) {
		return theme == this.name;
	}

	MermaidValue getThemeVariables(String theme, MermaidValue? overrides) {
		if (theme != this.name) {
			throw ArgumentError("ArgumentException");
		}
		Map<String, MermaidValue> merged = Map<String, MermaidValue>.of(this.variables);
		if ((overrides != null) && (overrides!.kind == 5)) {
			for (final MapEntry(key: key, value: value) in overrides!.entries.entries) {
				{
					merged[key] = value;
				}
			}
		}
		return MermaidThemes.default_.getThemeVariables("base", MermaidValue.fromEntries(merged));
	}
}
