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
		List<MermaidDiagnostic> t19334_l = diagnostics;
		int t19335_n = t19334_l.length;
		for (int t19336_i = 0; t19336_i < t19335_n; t19336_i++) {
			MermaidDiagnostic diagnostic = t19334_l[t19336_i];
			{
				if (diagnostic.severity == 0) {
					return diagnostic.toString();
				}
			}
		}
		return (diagnostics.length > 0) ? diagnostics[0].toString() : "The source could not be parsed.";
	}
}
