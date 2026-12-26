// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupFile {
	late final String name;
	late final String text;
	int kind = 0;
	List<MockupRule> rules = <MockupRule>[];
	List<MockupComponent> components = <MockupComponent>[];
	List<MockupNamed> uses = <MockupNamed>[];
	String palette = "wireframe";

	MockupFile(String name, String text, int kind) {
		this.name = name;
		this.text = text;
		this.kind = kind;
	}
}
