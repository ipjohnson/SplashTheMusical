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
		List<UsecaseDbActor> t16677_l = db!.actors;
		int t16678_n = t16677_l.length;
		for (int t16679_i = 0; t16679_i < t16678_n; t16679_i++) {
			UsecaseDbActor actor = t16677_l[t16679_i];
			{
				elements.add(UsecaseAnimation.element(actor.id, 0, actor.label.text, actor.classes));
			}
		}
		List<UsecaseDbUseCase> t16680_l = db!.useCases;
		int t16681_n = t16680_l.length;
		for (int t16682_i = 0; t16682_i < t16681_n; t16682_i++) {
			UsecaseDbUseCase useCase = t16680_l[t16682_i];
			{
				elements.add(UsecaseAnimation.element(useCase.id, 0, useCase.label.text, useCase.classes));
			}
		}
		List<UsecaseDbJson> t16683_l = db!.jsonNodes;
		int t16684_n = t16683_l.length;
		for (int t16685_i = 0; t16685_i < t16684_n; t16685_i++) {
			UsecaseDbJson json = t16683_l[t16685_i];
			{
				elements.add(UsecaseAnimation.element(json.id, 0, json.id, json.classes));
			}
		}
		List<UsecaseDbBoundary> t16686_l = db!.boundaries;
		int t16687_n = t16686_l.length;
		for (int t16688_i = 0; t16688_i < t16687_n; t16688_i++) {
			UsecaseDbBoundary boundary = t16686_l[t16688_i];
			{
				elements.add(UsecaseAnimation.element(boundary.id, 1, boundary.label.text, boundary.classes));
				dictionaryTryAdd(children, boundary.id, boundary.members);
			}
		}
		List<UsecaseDbRelationship> t16689_l = db!.relationships;
		int t16690_n = t16689_l.length;
		for (int t16691_i = 0; t16691_i < t16690_n; t16691_i++) {
			UsecaseDbRelationship relationship = t16689_l[t16691_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(relationship.id, 2), relationship.explicitId ? relationship.id : null, (relationship.label == null) ? "" : relationship.label!.text, relationship.source, relationship.target, relationship.classes));
			}
		}
		return AnimationScope.graph("use case diagram", elements, children, null, false, null, null, null, null);
	}

	static AnimationTarget target(UsecaseLayout layout, MermaidConfig config, AnimationElement element) {
		bool hasClass(String classes, String name) {
			Uint16List t16692_a = chars(classes);
			int t16693_o = 0;
			int t16694_n = classes.length;
			int t16695_c = 32;
			int t16696_s = 0;
			int t16697_e = CharSpan.splitEnd(t16692_a, t16693_o, t16694_n, t16696_s, t16695_c);
			for (; t16696_s <= t16694_n; t16696_s = t16697_e + 1, t16697_e = CharSpan.splitEnd(t16692_a, t16693_o, t16694_n, t16696_s, t16695_c)) {
				{
					if (CharSpan.sequenceEqual(chars(classes), t16696_s, t16697_e - t16696_s, chars(name), 0, name.length)) {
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
			AnimationTarget t16702_new = target.copy();
			t16702_new.stroke = stroke!;
			return t16702_new;
		}
		return target;
	}

	static ScopeElement element(String id, int kind, String label, List<String> classes) {
		return ScopeElement(AnimationElement.ofStringAnimationElementKind(id, kind), id, label, null, null, classes);
	}
}
