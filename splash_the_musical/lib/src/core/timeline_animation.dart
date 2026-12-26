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
		List<TimelinePeriod> t15903_l = TimelineAnimation.drawnPeriods(document);
		int t15904_n = t15903_l.length;
		for (int t15905_i = 0; t15905_i < t15904_n; t15905_i++) {
			TimelinePeriod period = t15903_l[t15905_i];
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
		List<ScopeElement> t15906_l = scope.elements;
		int t15907_n = t15906_l.length;
		for (int t15908_i = 0; t15908_i < t15907_n; t15908_i++) {
			ScopeElement element = t15906_l[t15908_i];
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
		List<TimelinePart> t15910_l = layout.parts;
		int t15911_n = t15910_l.length;
		for (int t15912_i = 0; t15912_i < t15911_n; t15912_i++) {
			TimelinePart part_ = t15910_l[t15912_i];
			{
				if (part_.owner != element.id) {
					continue;
				}
				TimelineNode? node = null;
				TimelineLine? line = null;
				TimelinePart t15913_s = part_;
				if ((node = t15913_s is TimelineNode ? t15913_s as TimelineNode : null) != null) {
					ShapeBounds bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(node!.x, node!.y, node!.x + node!.width, node!.y + node!.height);
					box = box.union(bounds);
					if (node!.kind != 2) {
						anchor = anchor.union(bounds);
					}
				} else if ((line = t15913_s is TimelineLine ? t15913_s as TimelineLine : null) != null) {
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
		List<TimelineSection> t15914_l = document.sections;
		int t15915_n = t15914_l.length;
		for (int t15916_i = 0; t15916_i < t15915_n; t15916_i++) {
			TimelineSection section = t15914_l[t15916_i];
			{
				listAddRange(periods, section.periods);
			}
		}
		return periods;
	}

	static ScopeElement? firstWithId(List<ScopeElement> elements, String id) {
		List<ScopeElement> t15917_l = elements;
		int t15918_n = t15917_l.length;
		for (int t15919_i = 0; t15919_i < t15918_n; t15919_i++) {
			ScopeElement element = t15917_l[t15919_i];
			{
				if (element.element.id == id) {
					return element;
				}
			}
		}
		return null;
	}
}
