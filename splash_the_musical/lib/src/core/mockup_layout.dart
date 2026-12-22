// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupLayout extends DiagramLayout {
	late final List<MockupFrame> frames;
	String? title = null;
	double canvasWidth = 0.0;
	double canvasHeight = 0.0;
	bool stacked = false;
	MockupFrame? final_ = null;
	Map<String, ShapeBounds>? places = null;

	MockupLayout(List<MockupFrame> frames, double canvasWidth, double canvasHeight, double width, double height) : super(width, height) {
		this.frames = frames;
		this.canvasWidth = canvasWidth;
		this.canvasHeight = canvasHeight;
	}

	MockupNode get root {
		return this.frames[0].root;
	}

	MockupTexts get texts {
		return this.frames[0].texts;
	}
}
