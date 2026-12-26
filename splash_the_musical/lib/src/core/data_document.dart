// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DataDocument extends MermaidDocument {
	int format = 0;
	String text = "";
	DataTree? tree = null;

	@override
	String get diagramType {
		return "data";
	}

	static String keyword(int format) {
		return (format == 0) ? "json" : ((format == 1) ? "yaml" : "toml");
	}
}
