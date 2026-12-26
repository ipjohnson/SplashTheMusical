// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelRendererPen {
	late ITextMeasurer measurer;
	late final SvgWriter svg;
	late final LevelStyle style;

	LevelRendererPen(SvgWriter svg, LevelStyle style, ITextMeasurer measurer) {
		this.measurer = measurer;
		this.svg = svg;
		this.style = style;
	}

	double width(String text, double size, int weight) {
		return this.measurer.measure(chars(text), 0, text.length, this.font(size, weight)).width;
	}

	String fit(String text, double size, int weight, double room) {
		if (this.width(text, size, weight) <= room) {
			return text;
		}
		int low = 0;
		int high = text.length - 1;
		while (low < high) {
			int mid = ((low + high) + 1) ~/ 2;
			if (this.width("${text.substring(0, 0 + mid)}\u2026", size, weight) <= room) {
				low = mid;
			} else {
				high = mid - 1;
			}
		}
		if ((low > 0) && CharSurrogate.isHighSurrogate(text.codeUnitAt(low - 1))) {
			low--;
		}
		String t19123_c;
		if (low == 0) {
			t19123_c = "\u2026";
		} else {
			Uint16List t19119_a = chars(text);
			int t19120_p = CharSpan.trimEndCharSpan(t19119_a, 0, low);
			int t19121_o = t19120_p ~/ 67108864;
			int t19122_n = t19120_p % 67108864;
			t19123_c = "${String.fromCharCodes(t19119_a, t19121_o, t19121_o + t19122_n)}\u2026";
		}
		return t19123_c;
	}

	double text(double x, double middle, String text, double size, int weight, String fill, String? className, bool anchorEnd, bool anchorMiddle, String? decoration) {
		TextMetrics metrics = this.measurer.measure(chars(text), 0, text.length, this.font(size, weight));
		this.svg.startElementString("text");
		if (className != null) {
			this.svg.writeAttributeStringString("class", className!);
		}
		this.svg.writeAttributeStringDouble("x", LevelRendererPen.round(x));
		this.svg.writeAttributeStringDouble("y", LevelRendererPen.round(middle + ((metrics.ascent - metrics.descent) / 2.0)));
		if (anchorEnd || anchorMiddle) {
			this.svg.writeAttributeStringString("text-anchor", anchorEnd ? "end" : "middle");
		}
		this.svg.writeAttributeStringString("font-family", this.style.fontFamily);
		this.svg.writeAttributeStringDouble("font-size", size);
		if (weight != 400) {
			this.svg.writeAttributeStringDouble("font-weight", weight.toDouble());
		}
		if (decoration != null) {
			this.svg.writeAttributeStringString("text-decoration", decoration!);
		}
		this.svg.writeAttributeStringString("fill", fill);
		this.svg.writeText(chars(text), 0, text.length);
		this.svg.endElement();
		return (anchorEnd || anchorMiddle) ? x : (x + metrics.width);
	}

	void box(double x, double y, double width, double height, double radius, String fill, String? stroke, String? className) {
		this.svg.startElementString("rect");
		if (className != null) {
			this.svg.writeAttributeStringString("class", className!);
		}
		this.svg.writeAttributeStringDouble("x", LevelRendererPen.round(x));
		this.svg.writeAttributeStringDouble("y", LevelRendererPen.round(y));
		this.svg.writeAttributeStringDouble("width", LevelRendererPen.round(width));
		this.svg.writeAttributeStringDouble("height", LevelRendererPen.round(height));
		if (radius > 0.0) {
			this.svg.writeAttributeStringDouble("rx", LevelRendererPen.round(radius));
			this.svg.writeAttributeStringDouble("ry", LevelRendererPen.round(radius));
		}
		this.svg.writeAttributeStringString("fill", fill);
		if (stroke != null) {
			this.svg.writeAttributeStringString("stroke", stroke!);
			this.svg.writeAttributeStringDouble("stroke-width", 1.0);
		}
		this.svg.endElement();
	}

	void line(String className, double x1, double y1, double x2, double y2, String stroke, double width) {
		this.svg.startElementString("line");
		this.svg.writeAttributeStringString("class", className);
		this.svg.writeAttributeStringDouble("x1", LevelRendererPen.round(x1));
		this.svg.writeAttributeStringDouble("y1", LevelRendererPen.round(y1));
		this.svg.writeAttributeStringDouble("x2", LevelRendererPen.round(x2));
		this.svg.writeAttributeStringDouble("y2", LevelRendererPen.round(y2));
		this.svg.writeAttributeStringString("stroke", stroke);
		this.svg.writeAttributeStringDouble("stroke-width", width);
		this.svg.endElement();
	}

	double markWidth(String text) {
		return this.width(text, 11.0, 600) + 12.0;
	}

	double mark(double x, double middle, LevelMark mark, int shape) {
		LevelInk ink = (shape == 2) ? this.style.pill : this.style.tone(mark.tone);
		double width = this.markWidth(mark.text);
		this.svg.startElementString("g");
		this.svg.writeAttributeStringString("class", (shape == 0) ? "stm-level-chip" : ((shape == 1) ? "stm-level-badge" : "stm-level-pill"));
		this.box(x, middle - 9.0, width, 18.0, (shape == 1) ? 3.0 : 9.0, ink.fill, ink.stroke, null);
		this.text(x + 6.0, middle, mark.text, 11.0, 600, ink.text, null, false, false, null);
		this.svg.endElement();
		return x + width;
	}

	void flag(double x, double middle, String flag) {
		this.svg.startElementString("g");
		this.svg.writeAttributeStringString("class", "stm-level-flag");
		this.box(x, middle - 7.0, 14.0, 14.0, 2.0, this.style.background, this.style.muted, null);
		this.text(x + 7.0, middle, flag, 10.0, 700, this.style.muted, null, false, true, null);
		this.svg.endElement();
	}

	FontSpec font(double size, int weight) {
		return FontSpec.ofStringDoubleIntFontStyle(this.style.fontFamily, size, weight, 0);
	}

	static double round(double value) {
		return MathRound.roundDoubleInt(value, 2);
	}
}
