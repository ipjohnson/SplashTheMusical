// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupWalkLayer {
	late String id;
	int kind = 0;
	late String text;

	MockupWalkLayer.ofStringMockupWalkKindString(String Id, int Kind, String Text) {
		this.id = Id;
		this.kind = Kind;
		this.text = Text;
	}

	MockupWalkLayer();

	MockupWalkLayer._copy(MockupWalkLayer other) {
		this.id = other.id;
		this.kind = other.kind;
		this.text = other.text;
	}

	MockupWalkLayer copy() {
		return MockupWalkLayer._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupWalkLayer && this.id == other.id && this.kind == other.kind && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.id, this.kind, this.text);
}
