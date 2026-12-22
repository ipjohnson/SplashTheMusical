// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RoughLightPathData implements ISvgValue {
	late RoughOpSet drawing;
	bool straight = false;
	late LayoutCheck check;
	late RoughStrokeBudget budget;

	RoughLightPathData.ofRoughOpSetBoolLayoutCheckRoughStrokeBudget(RoughOpSet drawing, bool straight, LayoutCheck check, RoughStrokeBudget budget) {
		this.drawing = drawing;
		this.straight = straight;
		this.check = check;
		this.budget = budget;
	}

	RoughLightPathData();

	RoughLightPathData._copy(RoughLightPathData other) {
		this.drawing = other.drawing;
		this.straight = other.straight;
		this.check = other.check;
		this.budget = other.budget;
	}

	RoughLightPathData copy() {
		return RoughLightPathData._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoughLightPathData && this.drawing == other.drawing && this.straight == other.straight && this.check == other.check && this.budget == other.budget;
	}

	@override
	int get hashCode => Object.hash(this.drawing, this.straight, this.check, this.budget);

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		return RoughLightPath.tryFormat(this.drawing, this.straight, destination_a, destination_o, destination_n, this.check, this.budget, written);
	}
}
