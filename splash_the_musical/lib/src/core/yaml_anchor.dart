// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class YamlAnchor extends YamlMark {
	late final String name;
	int document = 0;
	MermaidValue? node = null;
	int size = 0;
	int height = 0;

	YamlAnchor(String name, int document, YamlSpan span) : super(span) {
		this.name = name;
		this.document = document;
	}
}
