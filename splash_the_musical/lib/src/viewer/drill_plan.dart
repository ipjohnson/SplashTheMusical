// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class DrillPlan {
	late ViewerRect bar;
	late ViewerRect body;
	late List<DrillSlide> slides;

	DrillPlan(ViewerRect Bar, ViewerRect Body, List<DrillSlide> Slides) {
		this.bar = Bar;
		this.body = Body;
		this.slides = Slides;
	}

	DrillPlan._copy(DrillPlan other) {
		this.bar = other.bar;
		this.body = other.body;
		this.slides = other.slides;
	}

	DrillPlan copy() {
		return DrillPlan._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DrillPlan && this.bar == other.bar && this.body == other.body && this.slides == other.slides;
	}

	@override
	int get hashCode => Object.hash(this.bar, this.body, this.slides);
}
