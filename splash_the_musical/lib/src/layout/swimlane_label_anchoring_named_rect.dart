// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneLabelAnchoringNamedRect {
	late String id;
	late SwimlaneRect rect;

	SwimlaneLabelAnchoringNamedRect(String Id, SwimlaneRect Rect) {
		this.id = Id;
		this.rect = Rect;
	}

	SwimlaneLabelAnchoringNamedRect._copy(SwimlaneLabelAnchoringNamedRect other) {
		this.id = other.id;
		this.rect = other.rect;
	}

	SwimlaneLabelAnchoringNamedRect copy() {
		return SwimlaneLabelAnchoringNamedRect._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneLabelAnchoringNamedRect && this.id == other.id && this.rect == other.rect;
	}

	@override
	int get hashCode => Object.hash(this.id, this.rect);
}
