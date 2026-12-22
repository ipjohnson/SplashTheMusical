// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ElkResultRoute {
	late String container;
	late List<ElkPoint> points;
	late List<ElkResultBox> labels;

	ElkResultRoute(String Container, List<ElkPoint> Points, List<ElkResultBox> Labels) {
		this.container = Container;
		this.points = Points;
		this.labels = Labels;
	}

	ElkResultRoute._copy(ElkResultRoute other) {
		this.container = other.container;
		this.points = other.points;
		this.labels = other.labels;
	}

	ElkResultRoute copy() {
		return ElkResultRoute._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ElkResultRoute && this.container == other.container && this.points == other.points && this.labels == other.labels;
	}

	@override
	int get hashCode => Object.hash(this.container, this.points, this.labels);
}
