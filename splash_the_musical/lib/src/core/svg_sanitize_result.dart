// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgSanitizeResult {
	late String svg;
	bool hasViolations = false;
	late List<SvgViolation> violations;

	SvgSanitizeResult();

	SvgSanitizeResult._copy(SvgSanitizeResult other) {
		this.svg = other.svg;
		this.hasViolations = other.hasViolations;
		this.violations = other.violations;
	}

	SvgSanitizeResult copy() {
		return SvgSanitizeResult._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SvgSanitizeResult && this.svg == other.svg && this.hasViolations == other.hasViolations && this.violations == other.violations;
	}

	@override
	int get hashCode => Object.hash(this.svg, this.hasViolations, this.violations);
}
