// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class StateStrict {

	static StateDocument strip(StateDocument document, StrictStyler styler) {
		StateDocument t15783_new = StateDocument();
		t15783_new.keyword = document.keyword;
		StateDocument copy = document.copyPreambleTo<StateDocument>(t15783_new);
		StateStrict.statements(document.statements, copy.statements, styler);
		return copy;
	}

	static void statements(List<StateStatement> statements, List<StateStatement> kept, StrictStyler styler) {
		List<StateStatement> t15784_l = statements;
		int t15785_n = t15784_l.length;
		for (int t15786_i = 0; t15786_i < t15785_n; t15786_i++) {
			StateStatement statement = t15784_l[t15786_i];
			{
				StateClassDefinition? definition = null;
				StateStyle? style = null;
				StateClassAssignment? assignment = null;
				StateDeclaration? declaration = null;
				StateTransition? transition = null;
				StateClick? click = null;
				StateBlock? block = null;
				StateStatement t15787_s = statement;
				if ((definition = t15787_s is StateClassDefinition ? t15787_s as StateClassDefinition : null) != null) {
					styler.drop("classDef ${definition!.name}");
				} else if ((style = t15787_s is StateStyle ? t15787_s as StateStyle : null) != null) {
					styler.drop("style on ${style!.ids}");
				} else if ((assignment = t15787_s is StateClassAssignment ? t15787_s as StateClassAssignment : null) != null) {
					if (styler.class_(assignment!.className, assignment!.ids) != null) {
						kept.add(assignment!);
					}
				} else if ((declaration = t15787_s is StateDeclaration ? t15787_s as StateDeclaration : null) != null) {
					StateRef state = StateStrict.ref(declaration!.state, styler);
					if (identical(state, declaration!.state)) {
						kept.add(declaration!);
					} else {
						StateDeclaration styledDeclaration = StateDeclaration(state);
						styledDeclaration.description = declaration!.description;
						kept.add(styledDeclaration);
					}
				} else if ((transition = t15787_s is StateTransition ? t15787_s as StateTransition : null) != null) {
					StateRef from = StateStrict.ref(transition!.from, styler);
					StateRef to = StateStrict.ref(transition!.to, styler);
					if ((identical(from, transition!.from)) && (identical(to, transition!.to))) {
						kept.add(transition!);
					} else {
						StateTransition styledTransition = StateTransition(from, to);
						styledTransition.label = transition!.label;
						kept.add(styledTransition);
					}
				} else if ((click = t15787_s is StateClick ? t15787_s as StateClick : null) != null) {
					StateRef clicked = StateStrict.ref(click!.state, styler);
					if (identical(clicked, click!.state)) {
						kept.add(click!);
					} else {
						StateClick styledClick = StateClick(clicked, click!.url);
						styledClick.tooltip = click!.tooltip;
						kept.add(styledClick);
					}
				} else if (((block = t15787_s is StateBlock ? t15787_s as StateBlock : null) != null) && (block!.statements != null)) {
					List<StateStatement> blockStatements = <StateStatement>[];
					StateStrict.statements(block!.statements!, blockStatements, styler);
					StateBlock t15789_new = StateBlock(block!.id);
					t15789_new.kind = block!.kind;
					t15789_new.description = block!.description;
					t15789_new.statements = blockStatements;
					kept.add(t15789_new);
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
