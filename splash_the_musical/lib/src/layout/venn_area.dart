// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class VennArea {
	late List<String> sets;
	double size = 0.0;

	VennArea(List<String> Sets, double Size) {
		this.sets = Sets;
		this.size = Size;
	}

	VennArea._copy(VennArea other) {
		this.sets = other.sets;
		this.size = other.size;
	}

	VennArea copy() {
		return VennArea._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennArea && this.sets == other.sets && (this.size == other.size || (this.size.isNaN && other.size.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.sets, this.size);
}
