// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidThemes implements IThemeProvider {
	static final List<String?> Names = MermaidThemes.buildNames();
	static final MermaidThemes default_ = MermaidThemes();

	MermaidThemes() {
	}

	static List<String?> buildNames() {
		return <String?>["base", "dark", "default", "forest", "neo", "neo-dark", "neutral", "redux", "redux-color", "redux-dark", "redux-dark-color"];
	}

	bool hasTheme(String name) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		return ArrayBinarySearch.binarySearchStringArrayString(MermaidThemes.Names, name) >= 0;
	}

	MermaidValue getThemeVariables(String name, MermaidValue? overrides) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		return Theme.variables(name, overrides) ?? (throw ArgumentError("ArgumentException"));
	}
}
