// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupPropInfo {
	late String name;
	String? default_ = null;

	MockupPropInfo(String Name, String? Default) {
		this.name = Name;
		this.default_ = Default;
	}

	MockupPropInfo._copy(MockupPropInfo other) {
		this.name = other.name;
		this.default_ = other.default_;
	}

	MockupPropInfo copy() {
		return MockupPropInfo._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupPropInfo && this.name == other.name && this.default_ == other.default_;
	}

	@override
	int get hashCode => Object.hash(this.name, this.default_);
}
