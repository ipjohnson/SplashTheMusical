// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RequirementStrict {

	static RequirementDocument strip(RequirementDocument document, StrictStyler styler) {
		RequirementDocument copy = document.copyPreambleTo<RequirementDocument>(RequirementDocument());
		List<RequirementStatement> t14375_l = document.statements;
		int t14376_n = t14375_l.length;
		for (int t14377_i = 0; t14377_i < t14376_n; t14377_i++) {
			RequirementStatement statement = t14375_l[t14377_i];
			{
				RequirementClassDefinition? definition = null;
				RequirementStyle? style = null;
				RequirementClassAssignment? assignment = null;
				RequirementDefinition? requirement = null;
				RequirementElement? element = null;
				RequirementStatement t14378_s = statement;
				if ((definition = t14378_s is RequirementClassDefinition ? t14378_s as RequirementClassDefinition : null) != null) {
					styler.drop("classDef ${StringJoin.joinCharIEnumerable(44, definition!.names)}");
				} else if ((style = t14378_s is RequirementStyle ? t14378_s as RequirementStyle : null) != null) {
					styler.drop("style on ${StringJoin.joinCharIEnumerable(44, style!.ids)}");
				} else if ((assignment = t14378_s is RequirementClassAssignment ? t14378_s as RequirementClassAssignment : null) != null) {
					List<String> classes = styler.classes(assignment!.classes, StringJoin.joinCharIEnumerable(44, assignment!.ids))!;
					if (classes.length > 0) {
						copy.statements.add((identical(classes, assignment!.classes)) ? assignment! : (RequirementClassAssignment(assignment!.ids, classes)));
					}
				} else if ((requirement = t14378_s is RequirementDefinition ? t14378_s as RequirementDefinition : null) != null) {
					List<String>? requirementClasses = styler.classes(requirement!.classes, requirement!.name);
					if (identical(requirementClasses, requirement!.classes)) {
						copy.statements.add(requirement!);
					} else {
						RequirementDefinition styledRequirement = RequirementDefinition(requirement!.name, requirement!.kind);
						styledRequirement.id = requirement!.id;
						styledRequirement.text = requirement!.text;
						styledRequirement.risk = requirement!.risk;
						styledRequirement.verifyMethod = requirement!.verifyMethod;
						styledRequirement.classes = requirementClasses;
						copy.statements.add(styledRequirement);
					}
				} else if ((element = t14378_s is RequirementElement ? t14378_s as RequirementElement : null) != null) {
					List<String>? elementClasses = styler.classes(element!.classes, element!.name);
					if (identical(elementClasses, element!.classes)) {
						copy.statements.add(element!);
					} else {
						RequirementElement styledElement = RequirementElement(element!.name);
						styledElement.type = element!.type;
						styledElement.docRef = element!.docRef;
						styledElement.classes = elementClasses;
						copy.statements.add(styledElement);
					}
				} else {
					copy.statements.add(statement);
				}
			}
		}
		return copy;
	}
}
