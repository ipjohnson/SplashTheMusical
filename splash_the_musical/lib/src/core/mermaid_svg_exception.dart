// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidSvgException implements Exception {
	final String message;
	late final List<SvgViolation> violations;

	MermaidSvgException(List<SvgViolation> violations) : message = MermaidSvgException.createMessage(violations) {
		if (violations.length == 0) {
			throw ArgumentError("ArgumentException: At least one SVG violation is required.");
		}
		List<SvgViolation?> copy = List<SvgViolation?>.of(<SvgViolation?>[...violations], growable: false);
		this.violations = copy.cast<SvgViolation>();
	}

	static String createMessage(List<SvgViolation> violations) {
		if (violations == null) {
			throw ArgumentError("ArgumentNullException: violations");
		}
		if (violations.length == 0) {
			return "SVG sanitization was rejected.";
		}
		SvgViolation first = violations[0];
		return ((first.kind == "document") && (first.name == "malformed-xml")) ? "SVG sanitization failed: input is not well-formed SVG/XML." : "SVG sanitization failed: disallowed ${first.toString()}.";
	}
}
