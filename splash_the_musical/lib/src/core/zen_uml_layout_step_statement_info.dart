// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlLayoutStepStatementInfo {
	late ZenUmlStatement statement;
	late ZenUmlDataStatement drawn;
	String from = "";
	String to = "";
	bool isSelf = false;
	bool hasBlock = false;
	int senderDepth = 0;
	bool targetHasOccurrence = false;
	int? targetDepth = null;
	late String number;
	int depth = 0;
	String? parentBlockKind = null;
	bool sectionReset = false;
	ZenUmlLayoutStepScope scope = ZenUmlLayoutStepScope();

	int get kind {
		return this.drawn.kind;
	}
}
