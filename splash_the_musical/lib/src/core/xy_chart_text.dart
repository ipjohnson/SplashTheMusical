// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartText {
	late String text;
	double x = 0.0;
	double y = 0.0;
	String? fill = null;
	double fontSize = 0.0;
	double rotation = 0.0;
	late String verticalPos;
	late String horizontalPos;

	XyChartText(String Text, double X, double Y, String? Fill, double FontSize, double Rotation, String VerticalPos, String HorizontalPos) {
		this.text = Text;
		this.x = X;
		this.y = Y;
		this.fill = Fill;
		this.fontSize = FontSize;
		this.rotation = Rotation;
		this.verticalPos = VerticalPos;
		this.horizontalPos = HorizontalPos;
	}

	XyChartText._copy(XyChartText other) {
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
		this.fill = other.fill;
		this.fontSize = other.fontSize;
		this.rotation = other.rotation;
		this.verticalPos = other.verticalPos;
		this.horizontalPos = other.horizontalPos;
	}

	XyChartText copy() {
		return XyChartText._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartText && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.fill == other.fill && (this.fontSize == other.fontSize || (this.fontSize.isNaN && other.fontSize.isNaN)) && (this.rotation == other.rotation || (this.rotation.isNaN && other.rotation.isNaN)) && this.verticalPos == other.verticalPos && this.horizontalPos == other.horizontalPos;
	}

	@override
	int get hashCode => Object.hash(this.text, this.x, this.y, this.fill, this.fontSize, this.rotation, this.verticalPos, this.horizontalPos);

	String get shown {
		return XyChartText.shownOf(this.text);
	}

	static String shownOf(String text) {
		String t17796_c;
		if (text.length == 0) {
			t17796_c = text;
		} else {
			Uint16List t17795_a = chars(FlowchartLabels.sanitizedString(text));
			t17796_c = EntityCodes.decodeCharSpan(t17795_a, 0, t17795_a.length);
		}
		return t17796_c;
	}
}
