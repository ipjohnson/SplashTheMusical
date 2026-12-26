// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupNode {
	MockupElement? element = null;
	MockupNode? parent = null;
	List<String> classes = <String>[];
	int depth = 0;
	List<MockupNode> scopes = <MockupNode>[];
	int index = 0;
	int siblings = 0;
	late MockupStyle style;
	final List<MockupNode> children = <MockupNode>[];
	final PwtBox box = PwtBox();
	int run = -1;
	int shown = -1;
	bool isRun = false;
	final List<MockupNode> inlines = <MockupNode>[];
	int marker = -1;

	String? get tag {
		return (this.element == null) ? null : this.element!.tag;
	}

	String? get id {
		return (this.element == null) ? null : this.element!.id;
	}
}
