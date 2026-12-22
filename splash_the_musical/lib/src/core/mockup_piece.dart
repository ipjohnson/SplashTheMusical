// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupPiece {
	late String text;
	late MockupStyle style;
	MockupNode? owner = null;
	bool break_ = false;

	MockupPiece.ofStringMockupStyleMockupNodeBool(String Text, MockupStyle Style, MockupNode? Owner, bool Break) {
		this.text = Text;
		this.style = Style;
		this.owner = Owner;
		this.break_ = Break;
	}

	MockupPiece();

	MockupPiece._copy(MockupPiece other) {
		this.text = other.text;
		this.style = other.style;
		this.owner = other.owner;
		this.break_ = other.break_;
	}

	MockupPiece copy() {
		return MockupPiece._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupPiece && this.text == other.text && this.style == other.style && this.owner == other.owner && this.break_ == other.break_;
	}

	@override
	int get hashCode => Object.hash(this.text, this.style, this.owner, this.break_);
}
