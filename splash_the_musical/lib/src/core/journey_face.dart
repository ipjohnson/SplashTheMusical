// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyFace {
	double cx = 0.0;
	double cy = 0.0;
	int mood = 0;

	JourneyFace(double Cx, double Cy, int Mood) {
		this.cx = Cx;
		this.cy = Cy;
		this.mood = Mood;
	}

	JourneyFace._copy(JourneyFace other) {
		this.cx = other.cx;
		this.cy = other.cy;
		this.mood = other.mood;
	}

	JourneyFace copy() {
		return JourneyFace._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JourneyFace && (this.cx == other.cx || (this.cx.isNaN && other.cx.isNaN)) && (this.cy == other.cy || (this.cy.isNaN && other.cy.isNaN)) && this.mood == other.mood;
	}

	@override
	int get hashCode => Object.hash(this.cx, this.cy, this.mood);

	static double drawn(double value) {
		return value.isFinite ? value : 0.0;
	}
}
