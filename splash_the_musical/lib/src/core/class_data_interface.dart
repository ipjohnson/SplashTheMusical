// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassDataInterface {
	late String id;
	late String label;
	late String classId;

	ClassDataInterface(String Id, String Label, String ClassId) {
		this.id = Id;
		this.label = Label;
		this.classId = ClassId;
	}

	ClassDataInterface._copy(ClassDataInterface other) {
		this.id = other.id;
		this.label = other.label;
		this.classId = other.classId;
	}

	ClassDataInterface copy() {
		return ClassDataInterface._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ClassDataInterface && this.id == other.id && this.label == other.label && this.classId == other.classId;
	}

	@override
	int get hashCode => Object.hash(this.id, this.label, this.classId);
}
