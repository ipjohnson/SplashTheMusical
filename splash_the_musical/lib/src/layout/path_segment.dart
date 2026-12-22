// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PathSegment {
	int key = 0;
	late Float64List data;

	PathSegment.ofCharDoubleArray(int Key, Float64List Data) {
		this.key = Key;
		this.data = Data;
	}

	PathSegment();

	PathSegment._copy(PathSegment other) {
		this.key = other.key;
		this.data = other.data;
	}

	PathSegment copy() {
		return PathSegment._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PathSegment && this.key == other.key && this.data == other.data;
	}

	@override
	int get hashCode => Object.hash(this.key, this.data);
}
