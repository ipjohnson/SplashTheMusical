// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyActor {
	double cx = 0.0;
	double cy = 0.0;
	int position = 0;
	String? fill = null;
	String? title = null;

	JourneyActor(double Cx, double Cy, int Position, String? Fill, String? Title) {
		this.cx = Cx;
		this.cy = Cy;
		this.position = Position;
		this.fill = Fill;
		this.title = Title;
	}

	JourneyActor._copy(JourneyActor other) {
		this.cx = other.cx;
		this.cy = other.cy;
		this.position = other.position;
		this.fill = other.fill;
		this.title = other.title;
	}

	JourneyActor copy() {
		return JourneyActor._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JourneyActor && (this.cx == other.cx || (this.cx.isNaN && other.cx.isNaN)) && (this.cy == other.cy || (this.cy.isNaN && other.cy.isNaN)) && this.position == other.position && this.fill == other.fill && this.title == other.title;
	}

	@override
	int get hashCode => Object.hash(this.cx, this.cy, this.position, this.fill, this.title);
}
