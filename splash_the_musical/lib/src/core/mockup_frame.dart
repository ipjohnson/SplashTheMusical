// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupFrame {
	late MockupNode root;
	late MockupTexts texts;
	MockupState? state = null;
	double x = 0.0;
	String prefix = "";

	MockupFrame(MockupNode Root, MockupTexts Texts, MockupState? State, double X) {
		this.root = Root;
		this.texts = Texts;
		this.state = State;
		this.x = X;
	}

	MockupFrame._copy(MockupFrame other) {
		this.root = other.root;
		this.texts = other.texts;
		this.state = other.state;
		this.x = other.x;
		this.prefix = other.prefix;
	}

	MockupFrame copy() {
		return MockupFrame._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupFrame && this.root == other.root && this.texts == other.texts && this.state == other.state && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && this.prefix == other.prefix;
	}

	@override
	int get hashCode => Object.hash(this.root, this.texts, this.state, this.x, this.prefix);
}
