// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceStyling {
	late List<CssRule> elementRules;
	late String theme;
	String? rectFill = null;
	String? actorBorder = null;
	String? actorBackground = null;

	SequenceStyling(List<CssRule> ElementRules, String Theme, String? RectFill, String? ActorBorder, String? ActorBackground) {
		this.elementRules = ElementRules;
		this.theme = Theme;
		this.rectFill = RectFill;
		this.actorBorder = ActorBorder;
		this.actorBackground = ActorBackground;
	}

	SequenceStyling._copy(SequenceStyling other) {
		this.elementRules = other.elementRules;
		this.theme = other.theme;
		this.rectFill = other.rectFill;
		this.actorBorder = other.actorBorder;
		this.actorBackground = other.actorBackground;
	}

	SequenceStyling copy() {
		return SequenceStyling._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceStyling && this.elementRules == other.elementRules && this.theme == other.theme && this.rectFill == other.rectFill && this.actorBorder == other.actorBorder && this.actorBackground == other.actorBackground;
	}

	@override
	int get hashCode => Object.hash(this.elementRules, this.theme, this.rectFill, this.actorBorder, this.actorBackground);
}
