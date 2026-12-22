// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class ArrowMarker {
	late String arrowType;
	late String markerType;
	bool fill = false;

	ArrowMarker.ofStringStringBool(String ArrowType, String MarkerType, bool Fill) {
		this.arrowType = ArrowType;
		this.markerType = MarkerType;
		this.fill = Fill;
	}

	ArrowMarker();

	ArrowMarker._copy(ArrowMarker other) {
		this.arrowType = other.arrowType;
		this.markerType = other.markerType;
		this.fill = other.fill;
	}

	ArrowMarker copy() {
		return ArrowMarker._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ArrowMarker && this.arrowType == other.arrowType && this.markerType == other.markerType && this.fill == other.fill;
	}

	@override
	int get hashCode => Object.hash(this.arrowType, this.markerType, this.fill);
}
