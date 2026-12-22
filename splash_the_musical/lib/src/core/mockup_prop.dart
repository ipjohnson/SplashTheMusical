// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupProp {
	late String name;
	String? default_ = null;

	MockupProp(String Name, String? Default) {
		this.name = Name;
		this.default_ = Default;
	}

	MockupProp._copy(MockupProp other) {
		this.name = other.name;
		this.default_ = other.default_;
	}

	MockupProp copy() {
		return MockupProp._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupProp && this.name == other.name && this.default_ == other.default_;
	}

	@override
	int get hashCode => Object.hash(this.name, this.default_);
}
