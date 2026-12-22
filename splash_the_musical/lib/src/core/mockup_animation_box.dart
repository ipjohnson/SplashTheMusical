// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupAnimationBox {
	late final MockupElement element;
	int parent = 0;
	late final String id;
	late String label;
	String? caption = null;
	final List<int> children = <int>[];

	MockupAnimationBox(MockupElement element, int parent, String id, String label) {
		this.element = element;
		this.parent = parent;
		this.id = id;
		this.label = label;
	}
}
