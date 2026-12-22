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
		List<RailroadRule> t13869_l = document.rules;
		int t13870_n = t13869_l.length;
		for (int t13871_i = 0; t13871_i < t13870_n; t13871_i++) {
			RailroadRule rule = t13869_l[t13871_i];
			{
				String name = RailroadLayoutStep.shown(rule.name);
				String id = take(name);
				texts.clear();
				RailroadAnimation.texts(rule.definition, texts);
				List<(String, String)> boxes = <(String, String)>[];
				List<String> t13872_l = texts;
				int t13873_n = t13872_l.length;
				for (int t13874_i = 0; t13874_i < t13873_n; t13874_i++) {
					String text = t13872_l[t13874_i];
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
		RailroadExpression t13875_s = expression;
		if ((terminal = t13875_s is RailroadTerminal ? t13875_s as RailroadTerminal : null) != null) {
			texts.add(RailroadLayoutStep.shown(terminal!.value));
		} else if ((nonterminal = t13875_s is RailroadNonterminal ? t13875_s as RailroadNonterminal : null) != null) {
			texts.add(RailroadLayoutStep.shown(nonterminal!.name));
		} else if ((special = t13875_s is RailroadSpecial ? t13875_s as RailroadSpecial : null) != null) {
			texts.add("? ${RailroadLayoutStep.shown(special!.text)} ?");
		} else if ((sequence = t13875_s is RailroadSequence ? t13875_s as RailroadSequence : null) != null) {
			ListMembers.forEach<RailroadExpression>(sequence!.elements, (RailroadExpression e) => RailroadAnimation.texts(e, texts));
		} else if ((choice = t13875_s is RailroadChoice ? t13875_s as RailroadChoice : null) != null) {
			ListMembers.forEach<RailroadExpression>(choice!.alternatives, (RailroadExpression e) => RailroadAnimation.texts(e, texts));
		} else if ((optional = t13875_s is RailroadOptional ? t13875_s as RailroadOptional : null) != null) {
			RailroadAnimation.texts(optional!.element, texts);
		} else if ((repetition = t13875_s is RailroadRepetition ? t13875_s as RailroadRepetition : null) != null) {
			RailroadAnimation.texts(repetition!.element, texts);
		} else if ((exclusion = t13875_s is RailroadExclusion ? t13875_s as RailroadExclusion : null) != null) {
			RailroadAnimation.texts(exclusion!.element, texts);
			texts.add("-");
			RailroadAnimation.texts(exclusion!.except, texts);
		} else if ((lookahead = t13875_s is RailroadLookahead ? t13875_s as RailroadLookahead : null) != null) {
			texts.add("? ${RailroadLayoutStep.shown(RailroadText.lookaheadText(lookahead!))} ?");
		}
	}

	static AnimationScope scope(RailroadDocument document) {
		List<ScopeElement> elements = <ScopeElement>[];
		Map<String, List<ScopeBranch>> branches = <String, List<ScopeBranch>>{};
		List<RailroadAnimationRuleIds> t13876_l = RailroadAnimation.ids(document);
		int t13877_n = t13876_l.length;
		for (int t13878_i = 0; t13878_i < t13877_n; t13878_i++) {
			RailroadAnimationRuleIds rule = t13876_l[t13878_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(rule.id, 0), rule.id, rule.name, null, null, <String>[]));
				List<ScopeBranch> boxes = <ScopeBranch>[];
				List<(String, String)> t13879_l = rule.boxes;
				int t13880_n = t13879_l.length;
				for (int t13881_i = 0; t13881_i < t13880_n; t13881_i++) {
					(String, String) t13882_e = t13879_l[t13881_i];
					String id = t13882_e.$1;
					String text = t13882_e.$2;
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
		List<ScopeElement> t13883_l = scope.elements;
		int t13884_n = t13883_l.length;
		for (int t13885_i = 0; t13885_i < t13884_n; t13885_i++) {
			ScopeElement rule = t13883_l[t13885_i];
			{
				List<List<ScopeBranch>?> boxes = List<List<ScopeBranch>?>.filled(1, null);
				if (dictionaryTryGetValue<String, List<ScopeBranch>>(scope.branches, rule.element.id, boxes, null)) {
					List<ScopeElement> position = <ScopeElement>[rule];
					List<ScopeBranch> t13886_l = boxes[0]!;
					int t13887_n = t13886_l.length;
					for (int t13888_i = 0; t13888_i < t13887_n; t13888_i++) {
						ScopeBranch box = t13886_l[t13888_i];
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
		List<RailroadRuleDrawing> t13889_l = layout.rules;
		int t13890_n = t13889_l.length;
		for (int t13891_i = 0; t13891_i < t13890_n; t13891_i++) {
			RailroadRuleDrawing rule = t13889_l[t13891_i];
			{
				if (rule.owner == element.id) {
					return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(RailroadAnimation.extent(rule, layout.font.size), RailroadAnimation.nameBox(rule, layout.font.size), null);
				}
			}
		}
		List<(String, ShapeBounds)> t13892_l = RailroadAnimation.boxes(layout);
		int t13893_n = t13892_l.length;
		for (int t13894_i = 0; t13894_i < t13893_n; t13894_i++) {
			(String, ShapeBounds) t13895_e = t13892_l[t13894_i];
			String box_1 = t13895_e.$1;
			ShapeBounds box_2 = t13895_e.$2;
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
		List<RailroadRuleDrawing> t13896_l = layout.rules;
		int t13897_n = t13896_l.length;
		for (int t13898_i = 0; t13898_i < t13897_n; t13898_i++) {
			RailroadRuleDrawing rule = t13896_l[t13898_i];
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
		List<RailroadItem> t13899_l = item.children;
		int t13900_n = t13899_l.length;
		for (int t13901_i = 0; t13901_i < t13900_n; t13901_i++) {
			RailroadItem child = t13899_l[t13901_i];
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
