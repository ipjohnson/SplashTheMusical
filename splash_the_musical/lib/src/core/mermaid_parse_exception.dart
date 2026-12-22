// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

base class MermaidParseException implements Exception {
	final String message;
	late final List<MermaidDiagnostic> diagnostics;

	MermaidParseException.ofIReadOnlyList(List<MermaidDiagnostic> diagnostics) : message = MermaidParseException.messageForIReadOnlyList(diagnostics) {
		this.diagnostics = diagnostics;
	}

	MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic diagnostic) : this.ofIReadOnlyList(<MermaidDiagnostic>[diagnostic]);

	static String messageForIReadOnlyList(List<MermaidDiagnostic> diagnostics) {
		if (diagnostics == null) {
			throw ArgumentError("ArgumentNullException: diagnostics");
		}
		List<MermaidDiagnostic> t19110_l = diagnostics;
		int t19111_n = t19110_l.length;
		for (int t19112_i = 0; t19112_i < t19111_n; t19112_i++) {
			MermaidDiagnostic diagnostic = t19110_l[t19112_i];
			{
				if (diagnostic.severity == 0) {
					return diagnostic.toString();
				}
			}
		}
		return (diagnostics.length > 0) ? diagnostics[0].toString() : "The source could not be parsed.";
	}
}
