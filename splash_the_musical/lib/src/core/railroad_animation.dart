// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RailroadAnimation {

	static ScopeWords get words {
		return ScopeWords("box", "link", "rule or box");
	}

	static List<RailroadAnimationRuleIds> ids(RailroadDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		Set<String> taken = <String>{};
		String take(String path) {
			String id = path;
			for (int n = 2; !taken.add(id); n++) {
				id = "${path} (${n})";
			}
			return id;
		}
		List<RailroadAnimationRuleIds> rules = <RailroadAnimationRuleIds>[];
		List<String> texts = <String>[];
		List<RailroadRule> t14038_l = document.rules;
		int t14039_n = t14038_l.length;
		for (int t14040_i = 0; t14040_i < t14039_n; t14040_i++) {
			RailroadRule rule = t14038_l[t14040_i];
			{
				String name = RailroadLayoutStep.shown(rule.name);
				String id = take(name);
				texts.clear();
				RailroadAnimation.texts(rule.definition, texts);
				List<(String, String)> boxes = <(String, String)>[];
				List<String> t14041_l = texts;
				int t14042_n = t14041_l.length;
				for (int t14043_i = 0; t14043_i < t14042_n; t14043_i++) {
					String text = t14041_l[t14043_i];
					{
						boxes.add((take("${id}/${text}"), text));
					}
				}
				rules.add(RailroadAnimationRuleIds(id, name, boxes));
			}
		}
		return rules;
	}

	static void texts(RailroadExpression expression, List<String> texts) {
		RailroadTerminal? terminal = null;
		RailroadNonterminal? nonterminal = null;
		RailroadSpecial? special = null;
		RailroadSequence? sequence = null;
		RailroadChoice? choice = null;
		RailroadOptional? optional = null;
		RailroadRepetition? repetition = null;
		RailroadExclusion? exclusion = null;
		RailroadLookahead? lookahead = null;
		RailroadExpression t14044_s = expression;
		if ((terminal = t14044_s is RailroadTerminal ? t14044_s as RailroadTerminal : null) != null) {
			texts.add(RailroadLayoutStep.shown(terminal!.value));
		} else if ((nonterminal = t14044_s is RailroadNonterminal ? t14044_s as RailroadNonterminal : null) != null) {
			texts.add(RailroadLayoutStep.shown(nonterminal!.name));
		} else if ((special = t14044_s is RailroadSpecial ? t14044_s as RailroadSpecial : null) != null) {
			texts.add("? ${RailroadLayoutStep.shown(special!.text)} ?");
		} else if ((sequence = t14044_s is RailroadSequence ? t14044_s as RailroadSequence : null) != null) {
			ListMembers.forEach<RailroadExpression>(sequence!.elements, (RailroadExpression e) => RailroadAnimation.texts(e, texts));
		} else if ((choice = t14044_s is RailroadChoice ? t14044_s as RailroadChoice : null) != null) {
			ListMembers.forEach<RailroadExpression>(choice!.alternatives, (RailroadExpression e) => RailroadAnimation.texts(e, texts));
		} else if ((optional = t14044_s is RailroadOptional ? t14044_s as RailroadOptional : null) != null) {
			RailroadAnimation.texts(optional!.element, texts);
		} else if ((repetition = t14044_s is RailroadRepetition ? t14044_s as RailroadRepetition : null) != null) {
			RailroadAnimation.texts(repetition!.element, texts);
		} else if ((exclusion = t14044_s is RailroadExclusion ? t14044_s as RailroadExclusion : null) != null) {
			RailroadAnimation.texts(exclusion!.element, texts);
			texts.add("-");
			RailroadAnimation.texts(exclusion!.except, texts);
		} else if ((lookahead = t14044_s is RailroadLookahead ? t14044_s as RailroadLookahead : null) != null) {
			texts.add("? ${RailroadLayoutStep.shown(RailroadText.lookaheadText(lookahead!))} ?");
		}
	}

	static AnimationScope scope(RailroadDocument document) {
		List<ScopeElement> elements = <ScopeElement>[];
		Map<String, List<ScopeBranch>> branches = <String, List<ScopeBranch>>{};
		List<RailroadAnimationRuleIds> t14045_l = RailroadAnimation.ids(document);
		int t14046_n = t14045_l.length;
		for (int t14047_i = 0; t14047_i < t14046_n; t14047_i++) {
			RailroadAnimationRuleIds rule = t14045_l[t14047_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(rule.id, 0), rule.id, rule.name, null, null, <String>[]));
				List<ScopeBranch> boxes = <ScopeBranch>[];
				List<(String, String)> t14048_l = rule.boxes;
				int t14049_n = t14048_l.length;
				for (int t14050_i = 0; t14050_i < t14049_n; t14050_i++) {
					(String, String) t14051_e = t14048_l[t14050_i];
					String id = t14051_e.$1;
					String text = t14051_e.$2;
					{
						ScopeElement box = ScopeElement(AnimationElement.ofStringAnimationElementKind(id!, 0), id!, text!, null, null, <String>[]);
						elements.add(box);
						boxes.add(ScopeBranch(null, box));
					}
				}
				branches[rule.id] = boxes;
			}
		}
		return AnimationScope.graph("railroad diagram", elements, <String, List<String>>{}, RailroadAnimation.words, false, branches, null, null, null);
	}

	static AnimationOrder order(AnimationScope scope) {
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<ScopeElement> t14052_l = scope.elements;
		int t14053_n = t14052_l.length;
		for (int t14054_i = 0; t14054_i < t14053_n; t14054_i++) {
			ScopeElement rule = t14052_l[t14054_i];
			{
				List<List<ScopeBranch>?> boxes = List<List<ScopeBranch>?>.filled(1, null);
				if (dictionaryTryGetValue<String, List<ScopeBranch>>(scope.branches, rule.element.id, boxes, null)) {
					List<ScopeElement> position = <ScopeElement>[rule];
					List<ScopeBranch> t14055_l = boxes[0]!;
					int t14056_n = t14055_l.length;
					for (int t14057_i = 0; t14057_i < t14056_n; t14057_i++) {
						ScopeBranch box = t14055_l[t14057_i];
						{
							position.add(box.child);
						}
					}
					positions.add(position);
				}
			}
		}
		return AnimationOrder(positions, <ScopeElement>[]);
	}

	static AttentionPlace? place(RailroadLayout layout, AnimationElement element) {
		List<RailroadRuleDrawing> t14058_l = layout.rules;
		int t14059_n = t14058_l.length;
		for (int t14060_i = 0; t14060_i < t14059_n; t14060_i++) {
			RailroadRuleDrawing rule = t14058_l[t14060_i];
			{
				if (rule.owner == element.id) {
					return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(RailroadAnimation.extent(rule, layout.font.size), RailroadAnimation.nameBox(rule, layout.font.size), null);
				}
			}
		}
		List<(String, ShapeBounds)> t14061_l = RailroadAnimation.boxes(layout);
		int t14062_n = t14061_l.length;
		for (int t14063_i = 0; t14063_i < t14062_n; t14063_i++) {
			(String, ShapeBounds) t14064_e = t14061_l[t14063_i];
			String box_1 = t14064_e.$1;
			ShapeBounds box_2 = t14064_e.$2;
			{
				if (box_1 == element.id) {
					return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box_2, box_2, null);
				}
			}
		}
		return null;
	}

	static List<(String, ShapeBounds)> boxes(RailroadLayout layout) {
		List<(String, ShapeBounds)> boxes = <(String, ShapeBounds)>[];
		List<RailroadRuleDrawing> t14065_l = layout.rules;
		int t14066_n = t14065_l.length;
		for (int t14067_i = 0; t14067_i < t14066_n; t14067_i++) {
			RailroadRuleDrawing rule = t14065_l[t14067_i];
			{
				RailroadAnimation.addBoxes(boxes, rule.definition, rule.definitionX, rule.y + rule.definitionY);
			}
		}
		return boxes;
	}

	static void addBoxes(List<(String, ShapeBounds)> boxes, RailroadItem item, double x, double y) {
		if (item.placed) {
			x += item.x;
			y += item.y;
		}
		if (item.children.length == 0) {
			boxes.add((item.owner, ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x + item.width, y + item.height)));
			return;
		}
		List<RailroadItem> t14068_l = item.children;
		int t14069_n = t14068_l.length;
		for (int t14070_i = 0; t14070_i < t14069_n; t14070_i++) {
			RailroadItem child = t14068_l[t14070_i];
			{
				RailroadAnimation.addBoxes(boxes, child, x, y);
			}
		}
	}

	static ShapeBounds extent(RailroadRuleDrawing rule, double fontSize) {
		double top = math.min(rule.definitionY, rule.baselineY - math.max(fontSize, rule.markerRadius));
		double bottom = math.max(rule.definitionY + rule.definition.height, rule.baselineY + math.max(fontSize / 2.0, rule.markerRadius));
		return ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, rule.y + top, rule.endX + rule.markerRadius, rule.y + bottom);
	}

	static ShapeBounds nameBox(RailroadRuleDrawing rule, double fontSize) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, (rule.y + rule.baselineY) - fontSize, math.max(0.0, rule.startX - 20.0), (rule.y + rule.baselineY) + (fontSize / 2.0));
	}
}
