// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlLayout extends DiagramLayout {
	late List<CssRule> _elementRules;
	double contentX = 0.0;
	double contentY = 0.0;
	String? title = null;
	List<ZenUmlParticipantGeometry> participants = <ZenUmlParticipantGeometry>[];
	List<ZenUmlLifelineGeometry> lifelines = <ZenUmlLifelineGeometry>[];
	List<ZenUmlMessageGeometry> messages = <ZenUmlMessageGeometry>[];
	List<ZenUmlSelfCallGeometry> selfCalls = <ZenUmlSelfCallGeometry>[];
	List<ZenUmlOccurrenceGeometry> occurrences = <ZenUmlOccurrenceGeometry>[];
	List<ZenUmlCreationGeometry> creations = <ZenUmlCreationGeometry>[];
	List<ZenUmlReturnGeometry> returns = <ZenUmlReturnGeometry>[];
	List<ZenUmlFragmentGeometry> fragments = <ZenUmlFragmentGeometry>[];
	List<ZenUmlDividerGeometry> dividers = <ZenUmlDividerGeometry>[];
	List<ZenUmlCommentGeometry> comments = <ZenUmlCommentGeometry>[];
	List<ZenUmlGroupGeometry> groups = <ZenUmlGroupGeometry>[];
	List<ZenUmlSent> sent = <ZenUmlSent>[];
	List<ZenUmlBox> boxes = <ZenUmlBox>[];

	ZenUmlLayout(double width, double? height, SvgViewBox viewBox, List<CssRule> elementRules) : super(width, height) {
		this.viewBox = viewBox;
		this._elementRules = elementRules;
	}

	@override
	List<CssRule> get elementRules {
		return this._elementRules;
	}
}
