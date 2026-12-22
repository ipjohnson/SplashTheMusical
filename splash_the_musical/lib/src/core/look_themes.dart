// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LookThemes implements IThemeProvider {
	late IThemeProvider look;
	late IThemeProvider themes;

	LookThemes(IThemeProvider look, IThemeProvider themes) {
		this.look = look;
		this.themes = themes;
	}

	bool hasTheme(String name) {
		return this.look.hasTheme(name) || this.themes.hasTheme(name);
	}

	MermaidValue getThemeVariables(String name, MermaidValue? overrides) {
		return this.look.hasTheme(name) ? this.look.getThemeVariables(name, overrides) : this.themes.getThemeVariables(name, overrides);
	}
}
