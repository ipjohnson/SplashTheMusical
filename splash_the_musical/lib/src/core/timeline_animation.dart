// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TimelineAnimation {
	static const String PeriodPrefix = "period:";
	static const String SectionPrefix = "section:";

	static String periodId(int index) {
		return "period:${(index + 1).toString()}";
	}

	static String sectionId(int index) {
		return "section:${(index + 1).toString()}";
	}

	static AnimationScope scope(TimelineDocument document) {
		List<(String, ScopeElement)> elements = <(String, ScopeElement)>[];
		List<TimelinePeriod> t15734_l = TimelineAnimation.drawnPeriods(document);
		int t15735_n = t15734_l.length;
		for (int t15736_i = 0; t15736_i < t15735_n; t15736_i++) {
			TimelinePeriod period = t15734_l[t15736_i];
			{
				elements.add(("period:", ScopeElement(AnimationElement.ofStringAnimationElementKind(TimelineAnimation.periodId(elements.length), 0), null, StringTrim.trimString(period.text), null, null, <String>[])));
			}
		}
		for (int i = 0; i < document.sections.length; i++) {
			elements.add(("section:", ScopeElement(AnimationElement.ofStringAnimationElementKind(TimelineAnimation.sectionId(i), 1), null, StringTrim.trimString(document.sections[i].text), null, null, <String>[])));
		}
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("timeline", "period", "write a period's text, period:<n>, period:<first>..period:<last>, a section's text, section:<n> or nodes", elements, (!(document.direction != null)) || (document.direction! != 1), null, null, null, null, null, true, null);
	}

	static AnimationOrder order(TimelineDocument document, AnimationScope scope) {
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<ScopeElement> t15737_l = scope.elements;
		int t15738_n = t15737_l.length;
		for (int t15739_i = 0; t15739_i < t15738_n; t15739_i++) {
			ScopeElement element = t15737_l[t15739_i];
			{
				if (element.element.kind == 0) {
					positions.add(<ScopeElement>[element]);
				}
			}
		}
		int next = 0;
		for (int i = 0; i < document.sections.length; i++) {
			ScopeElement? section = null;
			if (((section = TimelineAnimation.firstWithId(scope.elements, TimelineAnimation.sectionId(i))) != null) && (positions.length > 0)) {
				positions[math.min(next, positions.length - 1)].add(section!);
			}
			next += document.sections[i].periods.length;
		}
		return AnimationOrder(<List<ScopeElement>>[...positions], <ScopeElement>[]);
	}

	static AttentionPlace? place(TimelineLayout layout, AnimationElement element) {
		ShapeBounds box = ShapeBounds.none;
		ShapeBounds anchor = ShapeBounds.none;
		List<TimelinePart> t15741_l = layout.parts;
		int t15742_n = t15741_l.length;
		for (int t15743_i = 0; t15743_i < t15742_n; t15743_i++) {
			TimelinePart part_ = t15741_l[t15743_i];
			{
				if (part_.owner != element.id) {
					continue;
				}
				TimelineNode? node = null;
				TimelineLine? line = null;
				TimelinePart t15744_s = part_;
				if ((node = t15744_s is TimelineNode ? t15744_s as TimelineNode : null) != null) {
					ShapeBounds bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(node!.x, node!.y, node!.x + node!.width, node!.y + node!.height);
					box = box.union(bounds);
					if (node!.kind != 2) {
						anchor = anchor.union(bounds);
					}
				} else if ((line = t15744_s is TimelineLine ? t15744_s as TimelineLine : null) != null) {
					box = box.union(ShapeBounds.ofDoubleDoubleDoubleDouble(math.min(line!.x1, line!.x2), math.min(line!.y1, line!.y2), math.max(line!.x1, line!.x2), math.max(line!.y1, line!.y2)));
				}
			}
		}
		return box.isEmpty ? null : (AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, anchor.isEmpty ? box : anchor, null));
	}

	static int undrawn(TimelineDocument document) {
		return (document.sections.length > 0) ? document.periods.length : 0;
	}

	static List<TimelinePeriod> drawnPeriods(TimelineDocument document) {
		if (document.sections.length == 0) {
			return document.periods;
		}
		List<TimelinePeriod> periods = <TimelinePeriod>[];
		List<TimelineSection> t15745_l = document.sections;
		int t15746_n = t15745_l.length;
		for (int t15747_i = 0; t15747_i < t15746_n; t15747_i++) {
			TimelineSection section = t15745_l[t15747_i];
			{
				listAddRange(periods, section.periods);
			}
		}
		return periods;
	}

	static ScopeElement? firstWithId(List<ScopeElement> elements, String id) {
		List<ScopeElement> t15748_l = elements;
		int t15749_n = t15748_l.length;
		for (int t15750_i = 0; t15750_i < t15749_n; t15750_i++) {
			ScopeElement element = t15748_l[t15750_i];
			{
				if (element.element.id == id) {
					return element;
				}
			}
		}
		return null;
	}
}
