// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class EventModelingAnimation {

	static ScopeWords get words {
		return ScopeWords("frame", "relation", "frame, lane or relation");
	}

	static String relationId(int number) {
		return "relation-${number.toString()}";
	}

	static List<String> laneIds(List<EventModelingLane> lanes) {
		Set<String> taken = <String>{};
		List<String> ids = <String>[];
		List<EventModelingLane> t8969_l = lanes;
		int t8970_n = t8969_l.length;
		for (int t8971_i = 0; t8971_i < t8970_n; t8971_i++) {
			EventModelingLane lane = t8969_l[t8971_i];
			{
				ids.add(EventModelingAnimation.laneId(taken, lane.label));
			}
		}
		return ids;
	}

	static List<String> drawingLaneIds(List<EventModelingLaneDrawing> lanes) {
		Set<String> taken = <String>{};
		List<String> ids = <String>[];
		List<EventModelingLaneDrawing> t8972_l = lanes;
		int t8973_n = t8972_l.length;
		for (int t8974_i = 0; t8974_i < t8973_n; t8974_i++) {
			EventModelingLaneDrawing lane = t8972_l[t8974_i];
			{
				ids.add(EventModelingAnimation.laneId(taken, lane.label));
			}
		}
		return ids;
	}

	static String laneId(Set<String> taken, String label) {
		String id = label;
		for (int n = 2; !taken.add(id); n++) {
			id = "${label} (${n})";
		}
		return id;
	}

	static AnimationScope scope(EventModelingDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		EventModelingState state = EventModelingState.of(document);
		List<EventModelingFrame> frames = document.frames;
		List<ScopeElement> elements = <ScopeElement>[];
		List<EventModelingFrame> t8975_l = frames;
		int t8976_n = t8975_l.length;
		for (int t8977_i = 0; t8977_i < t8976_n; t8977_i++) {
			EventModelingFrame frame = t8975_l[t8977_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(frame.name, 0), frame.name, frame.entityIdentifier, null, null, <String>[]));
			}
		}
		List<String> laneIds = EventModelingAnimation.laneIds(state.lanes);
		Map<String, List<String>> children = <String, List<String>>{};
		for (int i = 0; i < state.lanes.length; i++) {
			EventModelingLane lane = state.lanes[i];
			String id = laneIds[i];
			elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 1), id, lane.label, null, null, <String>[]));
			List<String> members = <String>[];
			for (int f = 0; f < frames.length; f++) {
				if (state.boxLanes[f] == lane.index) {
					members.add(frames[f].name);
				}
			}
			children[id] = members;
		}
		for (int i = 0; i < state.relations.length; i++) {
			EventModelingRelation relation = state.relations[i];
			elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(EventModelingAnimation.relationId(i + 1), 2), null, "", frames[relation.source].name, frames[relation.target].name, <String>[]));
		}
		return AnimationScope.graph("event modeling diagram", elements, children, EventModelingAnimation.words, false, null, null, null, null);
	}

	static AnimationOrder order(AnimationScope scope) {
		List<ScopeElement> edges = EventModelingAnimation.ofKind(scope, 2);
		Map<String, ScopeElement> laneOf = <String, ScopeElement>{};
		List<ScopeElement> t8978_l = EventModelingAnimation.ofKind(scope, 1);
		int t8979_n = t8978_l.length;
		for (int t8980_i = 0; t8980_i < t8979_n; t8980_i++) {
			ScopeElement lane = t8978_l[t8980_i];
			{
				List<String> t8981_l = (scope.children[lane.element.id]) ?? (<String>[]);
				int t8982_n = t8981_l.length;
				for (int t8983_i = 0; t8983_i < t8982_n; t8983_i++) {
					String member = t8981_l[t8983_i];
					{
						laneOf[member] = lane;
					}
				}
			}
		}
		Set<String> shown = <String>{};
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<ScopeElement> t8984_l = EventModelingAnimation.ofKind(scope, 0);
		int t8985_n = t8984_l.length;
		for (int t8986_i = 0; t8986_i < t8985_n; t8986_i++) {
			ScopeElement frame = t8984_l[t8986_i];
			{
				List<ScopeElement> position = <ScopeElement>[frame];
				List<ScopeElement?> lane = List<ScopeElement?>.filled(1, null);
				if ((dictionaryTryGetValue<String, ScopeElement>(laneOf, frame.element.id, lane, null)) && shown.add(lane[0]!.element.id)) {
					position.add(lane[0]!);
				}
				List<ScopeElement> t8987_l = edges;
				int t8988_n = t8987_l.length;
				for (int t8989_i = 0; t8989_i < t8988_n; t8989_i++) {
					ScopeElement edge = t8987_l[t8989_i];
					{
						if (edge.to == frame.element.id) {
							position.add(edge);
						}
					}
				}
				positions.add(position);
			}
		}
		return AnimationOrder(positions, edges);
	}

	static List<ScopeElement> ofKind(AnimationScope scope, int kind) {
		List<ScopeElement> found = <ScopeElement>[];
		List<ScopeElement> t8990_l = scope.elements;
		int t8991_n = t8990_l.length;
		for (int t8992_i = 0; t8992_i < t8991_n; t8992_i++) {
			ScopeElement element = t8990_l[t8992_i];
			{
				if (element.element.kind == kind) {
					found.add(element);
				}
			}
		}
		return found;
	}

	static AnimationTarget target(EventModelingLayout layout, AnimationElement element) {
		EventModelingBoxDrawing? box = null;
		int t8993_s = element.kind;
		EventModelingRelationDrawing? t8994_p;
		if ((t8993_s == 2) && ((t8994_p = EventModelingAnimation.relation(layout, element.id)) != null)) {
			return AnimationTarget.ofStringStringStringDouble(null, layout.relationStroke, EventModelingAnimation.pathData(t8994_p!), 1.0);
		} else if ((t8993_s == 0) && ((box = EventModelingAnimation.box(layout, element.id)) != null)) {
			return AnimationTarget.ofStringStringStringDouble(box!.fill, box!.stroke, null, 1.0);
		} else if (t8993_s == 1) {
			return AnimationTarget.ofStringStringStringDouble(layout.laneFill, layout.laneStroke, null, 1.0);
		} else {
			return AnimationTarget();
		}
	}

	static AttentionPlace? place(EventModelingLayout layout, AnimationElement element) {
		EventModelingBoxDrawing? box = null;
		int t8996_s = element.kind;
		EventModelingRelationDrawing? t8997_p;
		if ((t8996_s == 2) && ((t8997_p = EventModelingAnimation.relation(layout, element.id)) != null)) {
			double x = (t8997_p!.x1 + t8997_p!.x2) / 2.0;
			double y = (t8997_p!.y1 + t8997_p!.y2) / 2.0;
			ShapeBounds line = ShapeBounds.ofDoubleDoubleDoubleDouble(math.min(t8997_p!.x1, t8997_p!.x2), math.min(t8997_p!.y1, t8997_p!.y2), math.max(t8997_p!.x1, t8997_p!.x2), math.max(t8997_p!.y1, t8997_p!.y2));
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(line, ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x, y), null);
		} else if ((t8996_s == 0) && ((box = EventModelingAnimation.box(layout, element.id)) != null)) {
			ShapeBounds bounds = EventModelingAnimation.bounds(box!);
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(bounds, bounds, null);
		} else if (t8996_s == 1) {
			List<String> ids = EventModelingAnimation.drawingLaneIds(layout.lanes);
			int index = ids.indexOf(element.id);
			if (index < 0) {
				return null;
			}
			EventModelingLaneDrawing lane = layout.lanes[index];
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, lane.y, layout.laneWidth, lane.y + lane.height), ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, lane.y, layout.laneWidth, lane.y + 40.0), null);
		} else {
			return null;
		}
	}

	static String pathData(EventModelingRelationDrawing relation) {
		return "M ${EventModelingAnimation.n(relation.x1)} ${EventModelingAnimation.n(relation.y1)} L ${EventModelingAnimation.n(relation.x2)} ${EventModelingAnimation.n(relation.y2)}";
	}

	static ShapeBounds bounds(EventModelingBoxDrawing box) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(box.x, box.y, box.x + box.width, box.y + box.height);
	}

	static EventModelingRelationDrawing? relation(EventModelingLayout layout, String id) {
		for (int i = 0; i < layout.relations.length; i++) {
			if (EventModelingAnimation.relationId(i + 1) == id) {
				return layout.relations[i];
			}
		}
		return null;
	}

	static EventModelingBoxDrawing? box(EventModelingLayout layout, String name) {
		List<EventModelingBoxDrawing> t8999_l = layout.boxes;
		int t9000_n = t8999_l.length;
		for (int t9001_i = 0; t9001_i < t9000_n; t9001_i++) {
			EventModelingBoxDrawing box = t8999_l[t9001_i];
			{
				if (box.name == name) {
					return box;
				}
			}
		}
		return null;
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
