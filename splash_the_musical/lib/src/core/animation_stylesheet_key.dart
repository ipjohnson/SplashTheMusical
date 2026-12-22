// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationStylesheetKey {
	late TimeSpan at;
	late List<CssDeclaration?> declarations;
	late String timing;

	AnimationStylesheetKey.ofTimeSpanCssDeclarationArrayString(TimeSpan At, List<CssDeclaration?> Declarations, String Timing) {
		this.at = At;
		this.declarations = Declarations;
		this.timing = Timing;
	}

	AnimationStylesheetKey();

	AnimationStylesheetKey._copy(AnimationStylesheetKey other) {
		this.at = other.at;
		this.declarations = other.declarations;
		this.timing = other.timing;
	}

	AnimationStylesheetKey copy() {
		return AnimationStylesheetKey._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationStylesheetKey && this.at == other.at && this.declarations == other.declarations && this.timing == other.timing;
	}

	@override
	int get hashCode => Object.hash(this.at, this.declarations, this.timing);
}
