// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EventModelingState {
	late final List<EventModelingLane> lanes;
	late final Int32List boxLanes;
	late final List<EventModelingRelation> relations;

	EventModelingState(List<EventModelingLane> lanes, Int32List boxLanes, List<EventModelingRelation> relations) {
		this.lanes = lanes;
		this.boxLanes = boxLanes;
		this.relations = relations;
	}

	static EventModelingState of(EventModelingDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		List<EventModelingFrame> frames = document.frames;
		SortedDictionary<int, EventModelingLane> lanes = SortedDictionary<int, EventModelingLane>((int t9324_a, int t9325_b) => (t9324_a < t9325_b) ? (-1) : ((t9324_a > t9325_b) ? 1 : 0));
		Int32List boxLanes = Int32List(frames.length);
		List<EventModelingRelation> relations = <EventModelingRelation>[];
		for (int i = 0; i < frames.length; i++) {
			EventModelingFrame frame = frames[i];
			(int, String) t9326_t = EventModelingState.laneOf(frame, lanes);
			int index = t9326_t.$1;
			String? label = t9326_t.$2;
			lanes.tryAdd(index, EventModelingLane(index, label!));
			boxLanes[i] = index;
			if (frame.sourceFrames.length > 0) {
				for (int source = 0; source <= i; source++) {
					if (frame.sourceFrames.contains(frames[source].name)) {
						relations.add(EventModelingRelation.ofIntInt(source, i));
					}
				}
			} else if ((i > 0) && (frame.kind == 0)) {
				for (int source = i - 1; source >= 0; source--) {
					if (boxLanes[source] != index) {
						relations.add(EventModelingRelation.ofIntInt(source, i));
						break;
					}
				}
			}
		}
		return EventModelingState(<EventModelingLane>[...lanes.valueItems], boxLanes, relations);
	}

	static (int, String) laneOf(EventModelingFrame frame, SortedDictionary<int, EventModelingLane> lanes) {
		String? namespaceName = EventModelingState.namespace(frame.entityIdentifier);
		int t9327_s;
		(int, String, String) t9328_t = ((((t9327_s = frame.entityType) == 2) || (t9327_s == 7)) || (t9327_s == 8)) ? (0, "UI/Automation", "UI/A: ") : (((((t9327_s == 0) || (t9327_s == 1)) || (t9327_s == 3)) || (t9327_s == 4)) ? (100, "Command/Read Model", "C/RM: ") : (200, "Events", "Stream: "));
		int start = t9328_t.$1;
		String? label = t9328_t.$2;
		String? prefix = t9328_t.$3;
		if (namespaceName == null) {
			return (start, label!);
		}
		int next = start;
		SortedDictionary<int, EventModelingLane> t9329_d = lanes;
		int t9330_n = t9329_d.count;
		for (int t9331_i = 0; t9331_i < t9330_n; t9331_i++) {
			int index = t9329_d.keyAt(t9331_i);
			{
				if ((index > start) && (index < (start + 100))) {
					next = math.max(next, index);
				}
			}
		}
		return (next + 1, "${prefix!}${namespaceName!}");
	}

	static String? namespace(String identifier) {
		int dot = identifier.indexOf(String.fromCharCode(46));
		return ((dot >= 0) && (identifier.indexOf(String.fromCharCode(46), dot + 1) < 0)) ? identifier.substring(0, dot) : null;
	}
}
