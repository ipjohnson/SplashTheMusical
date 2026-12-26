// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupComponentInfo {
	late String name;
	late String library_;
	late List<MockupPropInfo> props;
	late List<String> slots;

	MockupComponentInfo(String Name, String Library, List<MockupPropInfo> Props, List<String> Slots) {
		this.name = Name;
		this.library_ = Library;
		this.props = Props;
		this.slots = Slots;
	}

	MockupComponentInfo._copy(MockupComponentInfo other) {
		this.name = other.name;
		this.library_ = other.library_;
		this.props = other.props;
		this.slots = other.slots;
	}

	MockupComponentInfo copy() {
		return MockupComponentInfo._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupComponentInfo && this.name == other.name && this.library_ == other.library_ && this.props == other.props && this.slots == other.slots;
	}

	@override
	int get hashCode => Object.hash(this.name, this.library_, this.props, this.slots);
}
