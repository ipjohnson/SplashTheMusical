// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidResourceLimitException extends MermaidParseException {
	late final String limitName;
	int observedValue = 0;
	int limitValue = 0;

	MermaidResourceLimitException(String limitName, int observedValue, int limitValue, int line, int column) : super.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, MermaidResourceLimitException.messageForStringLongLong(limitName, observedValue, limitValue), line, column)) {
		this.limitName = limitName;
		this.observedValue = observedValue;
		this.limitValue = limitValue;
	}

	static String messageForStringLongLong(String limitName, int observed, int limit) {
		return "Resource limit exceeded. ${limitName}: ${NumberFormat.toGrouped(observed)} > ${NumberFormat.toGrouped(limit)}. Raise the limit, or use ResourceLimits.Unlimited for trusted input.";
	}
}
