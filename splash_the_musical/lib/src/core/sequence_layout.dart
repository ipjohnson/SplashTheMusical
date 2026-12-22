// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceLayout extends DiagramLayout {
	late List<CssRule> _elementRules;
	SequenceTitlePlace? title = null;
	late SequenceConf conf;
	double? cornerRadius = null;
	LookShadow? shadow = null;
	LookSheen? sheen = null;
	late final String theme;
	String? rectFill = null;
	String? actorBorder = null;
	String? actorBackground = null;
	late final List<SequenceNotePlace> notes;
	late final List<SequenceBlockPlace> blocks;
	late final List<SequenceBackgroundPlace> backgrounds;
	late final List<SequenceActivationPlace> activations;
	late final String look;
	late final List<SequenceActorPlace> actors;
	late final List<SequenceBoxPlace> boxes;
	late final List<SequenceMessagePlace> messages;

	SequenceLayout(double width, double height, SvgViewBox viewBox, String look, List<SequenceActorPlace> actors, List<SequenceBoxPlace> boxes, List<SequenceMessagePlace> messages, SequenceLayoutParts parts, SequenceStyling styling) : super(width, height) {
		this.viewBox = viewBox;
		this.look = look;
		this.actors = actors;
		this.boxes = boxes;
		this.messages = messages;
		this.notes = parts.notes;
		this.blocks = parts.blocks;
		this.backgrounds = parts.backgrounds;
		this.activations = parts.activations;
		this.title = parts.title;
		this._elementRules = styling.elementRules;
		this.theme = styling.theme;
		this.rectFill = styling.rectFill;
		this.actorBorder = styling.actorBorder;
		this.actorBackground = styling.actorBackground;
	}

	@override
	List<CssRule> get elementRules {
		return this._elementRules;
	}
}
