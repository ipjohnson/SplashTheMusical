// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

abstract final class CollapseTransition {
	static const double Duration = 0.3;
	static const double LateBegin = 0.09;
	static const double EarlyEnd = 0.15;
	static const double NodeBegin = 0.18;
	static const double Still = 0.5;

	static CollapsePlan plan(List<CollapsePart> before, List<CollapsePart> after, String? anchor) {
		Map<String, CollapsePart> old = <String, CollapsePart>{};
		for (int i = 0; i < before.length; i++) {
			if (!old.containsKey(before[i].id)) {
				old[before[i].id] = before[i];
			}
		}
		Map<String, CollapsePart> next = <String, CollapsePart>{};
		for (int i = 0; i < after.length; i++) {
			if (!next.containsKey(after[i].id)) {
				next[after[i].id] = after[i];
			}
		}
		CollapsePart? was = null;
		CollapsePart? now = null;
		List<CollapsePart?> a = List<CollapsePart?>.filled(1, null);
		List<CollapsePart?> b = List<CollapsePart?>.filled(1, null);
		if (((anchor != null) && (dictionaryTryGetValue<String, CollapsePart>(old, anchor!, a, null))) && (dictionaryTryGetValue<String, CollapsePart>(next, anchor!, b, null))) {
			was = a[0]!;
			now = b[0]!;
		}
		ViewerPoint heldFrom = (was == null) ? (ViewerPoint(0.0, 0.0)) : CollapseTransition.held(was!);
		ViewerPoint heldTo = (now == null) ? (ViewerPoint(0.0, 0.0)) : CollapseTransition.held(now!);
		double dx = heldTo.x - heldFrom.x;
		double dy = heldTo.y - heldFrom.y;
		bool opened = (((was != null) && (now != null)) && (!was!.isGroup)) && now!.isGroup;
		bool closed = (((was != null) && (now != null)) && was!.isGroup) && (!now!.isGroup);
		List<CollapseMotion> motions = <CollapseMotion>[];
		Set<String> seen = <String>{};
		for (int i = 0; i < after.length; i++) {
			CollapsePart part_ = after[i];
			if (!seen.add(part_.id)) {
				continue;
			}
			List<CollapsePart?> earlier = List<CollapsePart?>.filled(1, null);
			bool same = (dictionaryTryGetValue<String, CollapsePart>(old, part_.id, earlier, null)) && (earlier[0]!.isGroup == part_.isGroup);
			if ((identical(part_, now)) && opened) {
				motions.add(CollapseMotion(part_.id, 1, CollapseTransition.shift(was!.bounds, dx, dy), part_.bounds, 0.0, 0.3));
			} else if ((identical(part_, now)) && closed) {
				motions.add(CollapseMotion(part_.id, 2, part_.bounds, part_.bounds, 0.18, 0.3));
			} else if (same) {
				ViewerRect from = CollapseTransition.shift(earlier[0]!.bounds, dx, dy);
				if (CollapseTransition.moved(from, part_.bounds)) {
					motions.add(CollapseMotion(part_.id, 0, from, part_.bounds, 0.0, 0.3));
				}
			} else {
				motions.add(CollapseMotion(part_.id, 2, part_.bounds, part_.bounds, opened ? 0.09 : 0.0, 0.3));
			}
		}
		seen.clear();
		for (int i = 0; i < before.length; i++) {
			CollapsePart part_ = before[i];
			List<CollapsePart?> later = List<CollapsePart?>.filled(1, null);
			if ((!seen.add(part_.id)) || ((dictionaryTryGetValue<String, CollapsePart>(next, part_.id, later, null)) && (later[0]!.isGroup == part_.isGroup))) {
				continue;
			}
			ViewerRect from = CollapseTransition.shift(part_.bounds, dx, dy);
			if ((identical(part_, was)) && closed) {
				motions.add(CollapseMotion(part_.id, 4, from, now!.bounds, 0.0, 0.3));
			} else if (!((identical(part_, was)) && opened)) {
				motions.add(CollapseMotion(part_.id, 3, from, from, 0.0, closed ? 0.15 : 0.3));
			}
		}
		return CollapsePlan(motions, heldFrom, heldTo, opened ? now!.bounds : null);
	}

	static ViewerPoint held(CollapsePart part_) {
		return part_.title ?? (ViewerPoint(part_.bounds.x + (math.max(part_.bounds.width, 0.0) / 2.0), part_.bounds.y + (math.max(part_.bounds.height, 0.0) / 2.0)));
	}

	static ViewerRect shift(ViewerRect box, double dx, double dy) {
		return ViewerRect(box.x + dx, box.y + dy, box.width, box.height);
	}

	static bool moved(ViewerRect from, ViewerRect to) {
		return ((((from.x - to.x).abs() >= 0.5) || ((from.y - to.y).abs() >= 0.5)) || ((from.width - to.width).abs() >= 0.5)) || ((from.height - to.height).abs() >= 0.5);
	}
}
