// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DagreNodeInput {
	late String id;
	String? parent = null;
	double width = 0.0;
	double height = 0.0;

	DagreNodeInput(String Id, String? Parent, double Width, double Height) {
		this.id = Id;
		this.parent = Parent;
		this.width = Width;
		this.height = Height;
	}

	DagreNodeInput._copy(DagreNodeInput other) {
		this.id = other.id;
		this.parent = other.parent;
		this.width = other.width;
		this.height = other.height;
	}

	DagreNodeInput copy() {
		return DagreNodeInput._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DagreNodeInput && this.id == other.id && this.parent == other.parent && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.id, this.parent, this.width, this.height);
}
