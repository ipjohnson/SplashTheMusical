// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneLabelAnchoringPlacement {
	late String laneId;
	late SwimlaneLabelAnchoringAnchor anchor;
	late SwimlaneRect rect;

	SwimlaneLabelAnchoringPlacement(String LaneId, SwimlaneLabelAnchoringAnchor Anchor, SwimlaneRect Rect) {
		this.laneId = LaneId;
		this.anchor = Anchor;
		this.rect = Rect;
	}

	SwimlaneLabelAnchoringPlacement._copy(SwimlaneLabelAnchoringPlacement other) {
		this.laneId = other.laneId;
		this.anchor = other.anchor;
		this.rect = other.rect;
	}

	SwimlaneLabelAnchoringPlacement copy() {
		return SwimlaneLabelAnchoringPlacement._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneLabelAnchoringPlacement && this.laneId == other.laneId && this.anchor == other.anchor && this.rect == other.rect;
	}

	@override
	int get hashCode => Object.hash(this.laneId, this.anchor, this.rect);
}
