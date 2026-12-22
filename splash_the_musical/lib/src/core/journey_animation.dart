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
		List<JourneyStatement> t12666_l = document.statements;
		int t12667_n = t12666_l.length;
		for (int t12668_i = 0; t12668_i < t12667_n; t12668_i++) {
			JourneyStatement statement = t12666_l[t12668_i];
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
			List<(ScopeElement, double)> t12669_l = scores;
			int t12670_n = t12669_l.length;
			for (int t12671_i = 0; t12671_i < t12670_n; t12671_i++) {
				(ScopeElement, double) t12672_e = t12669_l[t12671_i];
				ScopeElement task = t12672_e.$1;
				double value = t12672_e.$2;
				{
					if ((score != null) && (value == score!)) {
						scored.add(task!);
					}
				}
			}
			return scored;
		}
		List<JourneyStatement> t12673_l = document.statements;
		int t12674_n = t12673_l.length;
		for (int t12675_i = 0; t12675_i < t12674_n; t12675_i++) {
			JourneyStatement statement = t12673_l[t12675_i];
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
		List<String> t12676_l = sections;
		int t12677_n = t12676_l.length;
		for (int t12678_i = 0; t12678_i < t12677_n; t12678_i++) {
			String name = t12676_l[t12678_i];
			{
				elements.add(("section:", ScopeElement(AnimationElement.ofStringAnimationElementKind(JourneyAnimation.sectionId(sections, name)!, 1), null, StringTrim.trimString(name), null, null, <String>[])));
			}
		}
		double? lowest = null;
		double? highest = null;
		List<(ScopeElement, double)> t12679_l = scores;
		int t12680_n = t12679_l.length;
		for (int t12681_i = 0; t12681_i < t12680_n; t12681_i++) {
			(ScopeElement, double) t12682_e = t12679_l[t12681_i];
			double value = t12682_e.$2;
			{
				double? t12683_p;
				lowest = (((t12683_p = lowest) != null) && (t12683_p! <= value)) ? t12683_p! : value;
				double? t12684_p;
				highest = (((t12684_p = highest) != null) && (t12684_p! >= value)) ? t12684_p! : value;
			}
		}
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("user journey", "task", "write a task's text, task:<n>, task:<first>..task:<last>, a section's name, section:<n>, nodes, or the highlight lowest or biggest", elements, true, null, scoredFn(lowest), scoredFn(highest), null, null, true, null);
	}

	static AnimationOrder order(JourneyDocument document, AnimationScope scope) {
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<String> sections = JourneyAnimation.sections(document);
		String? section = null;
		Set<String> placed = <String>{};
		List<JourneyStatement> t12685_l = document.statements;
		int t12686_n = t12685_l.length;
		for (int t12687_i = 0; t12687_i < t12686_n; t12687_i++) {
			JourneyStatement statement = t12685_l[t12687_i];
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
		List<ScopeElement> t12690_l = scope.elements;
		int t12691_n = t12690_l.length;
		for (int t12692_i = 0; t12692_i < t12691_n; t12692_i++) {
			ScopeElement element = t12690_l[t12692_i];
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
		List<IJourneyPart> t12693_l = layout.drawing.parts;
		int t12694_n = t12693_l.length;
		for (int t12695_i = 0; t12695_i < t12694_n; t12695_i++) {
			IJourneyPart part_ = t12693_l[t12695_i];
			{
				JourneyTaskPart? task = null;
				JourneySectionPart? section = null;
				IJourneyPart t12696_s = part_;
				if (((task = t12696_s is JourneyTaskPart ? t12696_s as JourneyTaskPart : null) != null) && (JourneyAnimation.taskId(tasks++) == element.id)) {
					ShapeBounds card = JourneyAnimation.box(task!.rect);
					ShapeBounds face = JourneyAnimation.face(task!.face);
					return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(card.union(face).union(ShapeBounds.ofDoubleDoubleDoubleDouble(task!.center, task!.lineTop, task!.center, task!.lineBottom)), card, null);
				} else if (((section = t12696_s is JourneySectionPart ? t12696_s as JourneySectionPart : null) != null) && (JourneyAnimation.sectionId(sections, section!.name) == element.id)) {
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
