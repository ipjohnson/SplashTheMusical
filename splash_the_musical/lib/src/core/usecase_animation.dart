// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class UsecaseAnimation {

	static AnimationScope scope(UsecaseDocument document) {
		List<ScopeElement> elements = <ScopeElement>[];
		Map<String, List<String>> children = <String, List<String>>{};
		UsecaseDb? db = null;
		if ((db = UsecaseModelBuilder.build(document)) == null) {
			return AnimationScope.graph("use case diagram", elements, children, null, false, null, null, null, null);
		}
		List<UsecaseDbActor> t16508_l = db!.actors;
		int t16509_n = t16508_l.length;
		for (int t16510_i = 0; t16510_i < t16509_n; t16510_i++) {
			UsecaseDbActor actor = t16508_l[t16510_i];
			{
				elements.add(UsecaseAnimation.element(actor.id, 0, actor.label.text, actor.classes));
			}
		}
		List<UsecaseDbUseCase> t16511_l = db!.useCases;
		int t16512_n = t16511_l.length;
		for (int t16513_i = 0; t16513_i < t16512_n; t16513_i++) {
			UsecaseDbUseCase useCase = t16511_l[t16513_i];
			{
				elements.add(UsecaseAnimation.element(useCase.id, 0, useCase.label.text, useCase.classes));
			}
		}
		List<UsecaseDbJson> t16514_l = db!.jsonNodes;
		int t16515_n = t16514_l.length;
		for (int t16516_i = 0; t16516_i < t16515_n; t16516_i++) {
			UsecaseDbJson json = t16514_l[t16516_i];
			{
				elements.add(UsecaseAnimation.element(json.id, 0, json.id, json.classes));
			}
		}
		List<UsecaseDbBoundary> t16517_l = db!.boundaries;
		int t16518_n = t16517_l.length;
		for (int t16519_i = 0; t16519_i < t16518_n; t16519_i++) {
			UsecaseDbBoundary boundary = t16517_l[t16519_i];
			{
				elements.add(UsecaseAnimation.element(boundary.id, 1, boundary.label.text, boundary.classes));
				dictionaryTryAdd(children, boundary.id, boundary.members);
			}
		}
		List<UsecaseDbRelationship> t16520_l = db!.relationships;
		int t16521_n = t16520_l.length;
		for (int t16522_i = 0; t16522_i < t16521_n; t16522_i++) {
			UsecaseDbRelationship relationship = t16520_l[t16522_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(relationship.id, 2), relationship.explicitId ? relationship.id : null, (relationship.label == null) ? "" : relationship.label!.text, relationship.source, relationship.target, relationship.classes));
			}
		}
		return AnimationScope.graph("use case diagram", elements, children, null, false, null, null, null, null);
	}

	static AnimationTarget target(UsecaseLayout layout, MermaidConfig config, AnimationElement element) {
		bool hasClass(String classes, String name) {
			Uint16List t16523_a = chars(classes);
			int t16524_o = 0;
			int t16525_n = classes.length;
			int t16526_c = 32;
			int t16527_s = 0;
			int t16528_e = CharSpan.splitEnd(t16523_a, t16524_o, t16525_n, t16527_s, t16526_c);
			for (; t16527_s <= t16525_n; t16527_s = t16528_e + 1, t16528_e = CharSpan.splitEnd(t16523_a, t16524_o, t16525_n, t16527_s, t16526_c)) {
				{
					if (CharSpan.sequenceEqual(chars(classes), t16527_s, t16528_e - t16527_s, chars(name), 0, name.length)) {
						return true;
					}
				}
			}
			return false;
		}
		String? theme(MermaidConfig config, String name) {
			List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
			MermaidValue? variables = null;
			return ((((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) && (value[0]!.kind == 3)) && SvgValues.isAllowedPaint(chars(value[0]!.string), 0, value[0]!.string.length)) ? value[0]!.string : null;
		}
		AnimationTarget target = FlowchartRenderer.targetOf(layout.root, layout.style, element);
		FlowchartEdgeDrawing? edge = null;
		if (((element.kind != 2) || ((edge = FlowchartRenderer.edgeOf(layout.root, element.id)) == null)) || (!CharIsWhiteSpace.isNullOrWhiteSpace(FlowchartStyles.strokeColor(edge!.pathStyle)))) {
			return target;
		}
		String? variable = hasClass(edge!.classes, "relationship-include") ? "usecaseIncludeLine" : (hasClass(edge!.classes, "relationship-extend") ? "usecaseExtendLine" : null);
		String? stroke = null;
		if ((variable != null) && ((stroke = theme(config, variable!)) != null)) {
			AnimationTarget t16533_new = target.copy();
			t16533_new.stroke = stroke!;
			return t16533_new;
		}
		return target;
	}

	static ScopeElement element(String id, int kind, String label, List<String> classes) {
		return ScopeElement(AnimationElement.ofStringAnimationElementKind(id, kind), id, label, null, null, classes);
	}
}
