// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupTextsEntry {
	late final String text;
	late final List<MockupSegment?> segments;
	FontSpec font = FontSpec();
	double lineHeight = 0.0;
	double strutAbove = 0.0;
	bool noWrap = false;
	bool keepsSpaces = false;
	double letterSpacing = 0.0;
	List<MockupLine>? lines = null;
	double linesWidth = 0.0;

	MockupTextsEntry(String text, List<MockupSegment?> segments, FontSpec font, double lineHeight, double strutAbove, bool noWrap, bool keepsSpaces, double letterSpacing) {
		this.text = text;
		this.segments = segments;
		this.font = font;
		this.lineHeight = lineHeight;
		this.strutAbove = strutAbove;
		this.noWrap = noWrap;
		this.keepsSpaces = keepsSpaces;
		this.letterSpacing = letterSpacing;
	}
}
