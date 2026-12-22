// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PwtLayout {

	static void run(PwtBox root, double width, double height, bool hasHeight, IPwtContent content) {
		root.x = 0.0;
		root.y = 0.0;
		PwtFlex.place(root, width, height, hasHeight, content);
		PwtPositioned.run(root, content);
	}
}
