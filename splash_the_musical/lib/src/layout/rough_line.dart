// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class RoughLine {
	late RoughPoint start;
	late RoughPoint end;

	RoughLine.ofRoughPointRoughPoint(RoughPoint Start, RoughPoint End) {
		this.start = Start;
		this.end = End;
	}

	RoughLine();

	RoughLine._copy(RoughLine other) {
		this.start = other.start;
		this.end = other.end;
	}

	RoughLine copy() {
		return RoughLine._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoughLine && this.start == other.start && this.end == other.end;
	}

	@override
	int get hashCode => Object.hash(this.start, this.end);

	double get length {
		return math.sqrt(JsMath.pow(this.start.x - this.end.x, 2.0) + JsMath.pow(this.start.y - this.end.y, 2.0));
	}
}
