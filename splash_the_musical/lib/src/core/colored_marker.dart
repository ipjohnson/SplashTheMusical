// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ColoredMarker {
	late String baseId;
	late String id;
	late String color;
	bool fill = false;

	ColoredMarker(String BaseId, String Id, String Color, bool Fill) {
		this.baseId = BaseId;
		this.id = Id;
		this.color = Color;
		this.fill = Fill;
	}

	ColoredMarker._copy(ColoredMarker other) {
		this.baseId = other.baseId;
		this.id = other.id;
		this.color = other.color;
		this.fill = other.fill;
	}

	ColoredMarker copy() {
		return ColoredMarker._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ColoredMarker && this.baseId == other.baseId && this.id == other.id && this.color == other.color && this.fill == other.fill;
	}

	@override
	int get hashCode => Object.hash(this.baseId, this.id, this.color, this.fill);
}
