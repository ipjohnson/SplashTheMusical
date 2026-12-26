// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class JourneyAnimation {
	static const String TaskPrefix = "task:";
	static const String SectionPrefix = "section:";

	static String taskId(int index) {
		return "task:${(index + 1).toString()}";
	}

	static List<String> sections(JourneyDocument document) {
		Set<String> seen = <String>{};
		List<String> sections = <String>[];
		List<JourneyStatement> t12558_l = document.statements;
		int t12559_n = t12558_l.length;
		for (int t12560_i = 0; t12560_i < t12559_n; t12560_i++) {
			JourneyStatement statement = t12558_l[t12560_i];
			{
				JourneySection? section = null;
				if (((section = statement is JourneySection ? statement as JourneySection : null) != null) && seen.add(section!.name)) {
					sections.add(section!.name);
				}
			}
		}
		return sections;
	}

	static String? sectionId(List<String> sections, String name) {
		for (int i = 0; i < sections.length; i++) {
			if (sections[i] == name) {
				return "section:${(i + 1).toString()}";
			}
		}
		return null;
	}

	static AnimationScope scope(JourneyDocument document) {
		List<(String, ScopeElement)> elements = <(String, ScopeElement)>[];
		List<(ScopeElement, double)> scores = <(ScopeElement, double)>[];
		List<ScopeElement> scoredFn(double? score) {
			List<ScopeElement> scored = <ScopeElement>[];
			List<(ScopeElement, double)> t12561_l = scores;
			int t12562_n = t12561_l.length;
			for (int t12563_i = 0; t12563_i < t12562_n; t12563_i++) {
				(ScopeElement, double) t12564_e = t12561_l[t12563_i];
				ScopeElement task = t12564_e.$1;
				double value = t12564_e.$2;
				{
					if ((score != null) && (value == score!)) {
						scored.add(task!);
					}
				}
			}
			return scored;
		}
		List<JourneyStatement> t12565_l = document.statements;
		int t12566_n = t12565_l.length;
		for (int t12567_i = 0; t12567_i < t12566_n; t12567_i++) {
			JourneyStatement statement = t12565_l[t12567_i];
			{
				JourneyTask? task = null;
				if ((task = statement is JourneyTask ? statement as JourneyTask : null) == null) {
					continue;
				}
				ScopeElement element = ScopeElement(AnimationElement.ofStringAnimationElementKind(JourneyAnimation.taskId(elements.length), 0), null, StringTrim.trimString(task!.name), null, null, <String>[]);
				elements.add(("task:", element));
				Float64List score = Float64List(1);
				if ((doubleTryParse(task!.score, 167, score)) && score[0].isFinite) {
					scores.add((element, score[0]));
				}
			}
		}
		List<String> sections = JourneyAnimation.sections(document);
		List<String> t12568_l = sections;
		int t12569_n = t12568_l.length;
		for (int t12570_i = 0; t12570_i < t12569_n; t12570_i++) {
			String name = t12568_l[t12570_i];
			{
				elements.add(("section:", ScopeElement(AnimationElement.ofStringAnimationElementKind(JourneyAnimation.sectionId(sections, name)!, 1), null, StringTrim.trimString(name), null, null, <String>[])));
			}
		}
		double? lowest = null;
		double? highest = null;
		List<(ScopeElement, double)> t12571_l = scores;
		int t12572_n = t12571_l.length;
		for (int t12573_i = 0; t12573_i < t12572_n; t12573_i++) {
			(ScopeElement, double) t12574_e = t12571_l[t12573_i];
			double value = t12574_e.$2;
			{
				double? t12575_p;
				lowest = (((t12575_p = lowest) != null) && (t12575_p! <= value)) ? t12575_p! : value;
				double? t12576_p;
				highest = (((t12576_p = highest) != null) && (t12576_p! >= value)) ? t12576_p! : value;
			}
		}
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("user journey", "task", "write a task's text, task:<n>, task:<first>..task:<last>, a section's name, section:<n>, nodes, or the highlight lowest or biggest", elements, true, null, scoredFn(lowest), scoredFn(highest), null, null, true, null);
	}

	static AnimationOrder order(JourneyDocument document, AnimationScope scope) {
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<String> sections = JourneyAnimation.sections(document);
		String? section = null;
		Set<String> placed = <String>{};
		List<JourneyStatement> t12577_l = document.statements;
		int t12578_n = t12577_l.length;
		for (int t12579_i = 0; t12579_i < t12578_n; t12579_i++) {
			JourneyStatement statement = t12577_l[t12579_i];
			{
				JourneySection? named = null;
				if ((named = statement is JourneySection ? statement as JourneySection : null) != null) {
					section = JourneyAnimation.sectionId(sections, named!.name);
					continue;
				}
				ScopeElement? task = null;
				if ((statement is JourneyTask) && ((task = JourneyAnimation.element(scope, JourneyAnimation.taskId(positions.length))) != null)) {
					List<ScopeElement> position = <ScopeElement>[task!];
					ScopeElement? group = null;
					if (((section != null) && placed.add(section!)) && ((group = JourneyAnimation.element(scope, section!)) != null)) {
						position.add(group!);
					}
					positions.add(position);
				}
			}
		}
		return AnimationOrder(<List<ScopeElement>>[...positions], <ScopeElement>[]);
	}

	static ScopeElement? element(AnimationScope scope, String id) {
		List<ScopeElement> t12582_l = scope.elements;
		int t12583_n = t12582_l.length;
		for (int t12584_i = 0; t12584_i < t12583_n; t12584_i++) {
			ScopeElement element = t12582_l[t12584_i];
			{
				if (element.element.id == id) {
					return element;
				}
			}
		}
		return null;
	}

	static AttentionPlace? place(JourneyLayout layout, List<String> sections, AnimationElement element) {
		int tasks = 0;
		List<IJourneyPart> t12585_l = layout.drawing.parts;
		int t12586_n = t12585_l.length;
		for (int t12587_i = 0; t12587_i < t12586_n; t12587_i++) {
			IJourneyPart part_ = t12585_l[t12587_i];
			{
				JourneyTaskPart? task = null;
				JourneySectionPart? section = null;
				IJourneyPart t12588_s = part_;
				if (((task = t12588_s is JourneyTaskPart ? t12588_s as JourneyTaskPart : null) != null) && (JourneyAnimation.taskId(tasks++) == element.id)) {
					ShapeBounds card = JourneyAnimation.box(task!.rect);
					ShapeBounds face = JourneyAnimation.face(task!.face);
					return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(card.union(face).union(ShapeBounds.ofDoubleDoubleDoubleDouble(task!.center, task!.lineTop, task!.center, task!.lineBottom)), card, null);
				} else if (((section = t12588_s is JourneySectionPart ? t12588_s as JourneySectionPart : null) != null) && (JourneyAnimation.sectionId(sections, section!.name) == element.id)) {
					ShapeBounds header = JourneyAnimation.box(section!.rect);
					return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(header, header, null);
				}
			}
		}
		return null;
	}

	static ShapeBounds face(JourneyFace face) {
		double cx = JourneyFace.drawn(face.cx);
		double cy = JourneyFace.drawn(face.cy);
		return ShapeBounds.ofDoubleDoubleDoubleDouble(cx - 15.0, cy - 15.0, cx + 15.0, cy + 15.0);
	}

	static ShapeBounds box(JourneyRect rect) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(rect.x, rect.y, rect.x + rect.width, rect.y + rect.height);
	}
}
