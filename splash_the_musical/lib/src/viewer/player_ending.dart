// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class PlayerEnding {
	late String name;
	double begin = 0.0;

	PlayerEnding(String Name, double Begin) {
		this.name = Name;
		this.begin = Begin;
	}

	PlayerEnding._copy(PlayerEnding other) {
		this.name = other.name;
		this.begin = other.begin;
	}

	PlayerEnding copy() {
		return PlayerEnding._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PlayerEnding && this.name == other.name && (this.begin == other.begin || (this.begin.isNaN && other.begin.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.name, this.begin);
}
