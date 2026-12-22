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
		List<EventModelingLane> t9103_l = lanes;
		int t9104_n = t9103_l.length;
		for (int t9105_i = 0; t9105_i < t9104_n; t9105_i++) {
			EventModelingLane lane = t9103_l[t9105_i];
			{
				ids.add(EventModelingAnimation.laneId(taken, lane.label));
			}
		}
		return ids;
	}

	static List<String> drawingLaneIds(List<EventModelingLaneDrawing> lanes) {
		Set<String> taken = <String>{};
		List<String> ids = <String>[];
		List<EventModelingLaneDrawing> t9106_l = lanes;
		int t9107_n = t9106_l.length;
		for (int t9108_i = 0; t9108_i < t9107_n; t9108_i++) {
			EventModelingLaneDrawing lane = t9106_l[t9108_i];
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
		List<EventModelingFrame> t9109_l = frames;
		int t9110_n = t9109_l.length;
		for (int t9111_i = 0; t9111_i < t9110_n; t9111_i++) {
			EventModelingFrame frame = t9109_l[t9111_i];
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
		List<ScopeElement> t9112_l = EventModelingAnimation.ofKind(scope, 1);
		int t9113_n = t9112_l.length;
		for (int t9114_i = 0; t9114_i < t9113_n; t9114_i++) {
			ScopeElement lane = t9112_l[t9114_i];
			{
				List<String> t9115_l = (scope.children[lane.element.id]) ?? (<String>[]);
				int t9116_n = t9115_l.length;
				for (int t9117_i = 0; t9117_i < t9116_n; t9117_i++) {
					String member = t9115_l[t9117_i];
					{
						laneOf[member] = lane;
					}
				}
			}
		}
		Set<String> shown = <String>{};
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<ScopeElement> t9118_l = EventModelingAnimation.ofKind(scope, 0);
		int t9119_n = t9118_l.length;
		for (int t9120_i = 0; t9120_i < t9119_n; t9120_i++) {
			ScopeElement frame = t9118_l[t9120_i];
			{
				List<ScopeElement> position = <ScopeElement>[frame];
				List<ScopeElement?> lane = List<ScopeElement?>.filled(1, null);
				if ((dictionaryTryGetValue<String, ScopeElement>(laneOf, frame.element.id, lane, null)) && shown.add(lane[0]!.element.id)) {
					position.add(lane[0]!);
				}
				List<ScopeElement> t9121_l = edges;
				int t9122_n = t9121_l.length;
				for (int t9123_i = 0; t9123_i < t9122_n; t9123_i++) {
					ScopeElement edge = t9121_l[t9123_i];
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
		List<ScopeElement> t9124_l = scope.elements;
		int t9125_n = t9124_l.length;
		for (int t9126_i = 0; t9126_i < t9125_n; t9126_i++) {
			ScopeElement element = t9124_l[t9126_i];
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
		int t9127_s = element.kind;
		EventModelingRelationDrawing? t9128_p;
		if ((t9127_s == 2) && ((t9128_p = EventModelingAnimation.relation(layout, element.id)) != null)) {
			return AnimationTarget.ofStringStringStringDouble(null, layout.relationStroke, EventModelingAnimation.pathData(t9128_p!), 1.0);
		} else if ((t9127_s == 0) && ((box = EventModelingAnimation.box(layout, element.id)) != null)) {
			return AnimationTarget.ofStringStringStringDouble(box!.fill, box!.stroke, null, 1.0);
		} else if (t9127_s == 1) {
			return AnimationTarget.ofStringStringStringDouble(layout.laneFill, layout.laneStroke, null, 1.0);
		} else {
			return AnimationTarget();
		}
	}

	static AttentionPlace? place(EventModelingLayout layout, AnimationElement element) {
		EventModelingBoxDrawing? box = null;
		int t9130_s = element.kind;
		EventModelingRelationDrawing? t9131_p;
		if ((t9130_s == 2) && ((t9131_p = EventModelingAnimation.relation(layout, element.id)) != null)) {
			double x = (t9131_p!.x1 + t9131_p!.x2) / 2.0;
			double y = (t9131_p!.y1 + t9131_p!.y2) / 2.0;
			ShapeBounds line = ShapeBounds.ofDoubleDoubleDoubleDouble(math.min(t9131_p!.x1, t9131_p!.x2), math.min(t9131_p!.y1, t9131_p!.y2), math.max(t9131_p!.x1, t9131_p!.x2), math.max(t9131_p!.y1, t9131_p!.y2));
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(line, ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x, y), null);
		} else if ((t9130_s == 0) && ((box = EventModelingAnimation.box(layout, element.id)) != null)) {
			ShapeBounds bounds = EventModelingAnimation.bounds(box!);
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(bounds, bounds, null);
		} else if (t9130_s == 1) {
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
		List<EventModelingBoxDrawing> t9133_l = layout.boxes;
		int t9134_n = t9133_l.length;
		for (int t9135_i = 0; t9135_i < t9134_n; t9135_i++) {
			EventModelingBoxDrawing box = t9133_l[t9135_i];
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
