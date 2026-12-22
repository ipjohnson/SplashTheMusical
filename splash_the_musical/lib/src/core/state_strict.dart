// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class StateStrict {

	static StateDocument strip(StateDocument document, StrictStyler styler) {
		StateDocument t15614_new = StateDocument();
		t15614_new.keyword = document.keyword;
		StateDocument copy = document.copyPreambleTo<StateDocument>(t15614_new);
		StateStrict.statements(document.statements, copy.statements, styler);
		return copy;
	}

	static void statements(List<StateStatement> statements, List<StateStatement> kept, StrictStyler styler) {
		List<StateStatement> t15615_l = statements;
		int t15616_n = t15615_l.length;
		for (int t15617_i = 0; t15617_i < t15616_n; t15617_i++) {
			StateStatement statement = t15615_l[t15617_i];
			{
				StateClassDefinition? definition = null;
				StateStyle? style = null;
				StateClassAssignment? assignment = null;
				StateDeclaration? declaration = null;
				StateTransition? transition = null;
				StateClick? click = null;
				StateBlock? block = null;
				StateStatement t15618_s = statement;
				if ((definition = t15618_s is StateClassDefinition ? t15618_s as StateClassDefinition : null) != null) {
					styler.drop("classDef ${definition!.name}");
				} else if ((style = t15618_s is StateStyle ? t15618_s as StateStyle : null) != null) {
					styler.drop("style on ${style!.ids}");
				} else if ((assignment = t15618_s is StateClassAssignment ? t15618_s as StateClassAssignment : null) != null) {
					if (styler.class_(assignment!.className, assignment!.ids) != null) {
						kept.add(assignment!);
					}
				} else if ((declaration = t15618_s is StateDeclaration ? t15618_s as StateDeclaration : null) != null) {
					StateRef state = StateStrict.ref(declaration!.state, styler);
					if (identical(state, declaration!.state)) {
						kept.add(declaration!);
					} else {
						StateDeclaration styledDeclaration = StateDeclaration(state);
						styledDeclaration.description = declaration!.description;
						kept.add(styledDeclaration);
					}
				} else if ((transition = t15618_s is StateTransition ? t15618_s as StateTransition : null) != null) {
					StateRef from = StateStrict.ref(transition!.from, styler);
					StateRef to = StateStrict.ref(transition!.to, styler);
					if ((identical(from, transition!.from)) && (identical(to, transition!.to))) {
						kept.add(transition!);
					} else {
						StateTransition styledTransition = StateTransition(from, to);
						styledTransition.label = transition!.label;
						kept.add(styledTransition);
					}
				} else if ((click = t15618_s is StateClick ? t15618_s as StateClick : null) != null) {
					StateRef clicked = StateStrict.ref(click!.state, styler);
					if (identical(clicked, click!.state)) {
						kept.add(click!);
					} else {
						StateClick styledClick = StateClick(clicked, click!.url);
						styledClick.tooltip = click!.tooltip;
						kept.add(styledClick);
					}
				} else if (((block = t15618_s is StateBlock ? t15618_s as StateBlock : null) != null) && (block!.statements != null)) {
					List<StateStatement> blockStatements = <StateStatement>[];
					StateStrict.statements(block!.statements!, blockStatements, styler);
					StateBlock t15620_new = StateBlock(block!.id);
					t15620_new.kind = block!.kind;
					t15620_new.description = block!.description;
					t15620_new.statements = blockStatements;
					kept.add(t15620_new);
				} else {
					kept.add(statement);
				}
			}
		}
	}

	static StateRef ref(StateRef state, StrictStyler styler) {
		String? className = null;
		return (((className = state.className) != null) && (styler.class_(className!, state.id) == null)) ? (StateRef(state.id)) : state;
	}
}
