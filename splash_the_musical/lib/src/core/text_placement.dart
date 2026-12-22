// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TextPlacement {
	late ITextMeasurer measurer;
	late String fontFamily;
	double _y = 0.0;
	double? _pendingY = null;
	double? _pendingDy = null;
	bool _placed = false;
	double _written = 0.0;
	bool _moved = false;

	TextPlacement(ITextMeasurer measurer, String fontFamily) {
		this.measurer = measurer;
		this.fontFamily = fontFamily;
	}

	void place(CssElement element, ResolvedAttributes output, bool holdsText, Affine toRoot) {
		bool isText = element.name == "text";
		if (isText) {
			this._y = 0.0;
			this._pendingY = null;
			this._pendingDy = null;
			this._placed = false;
			this._written = 0.0;
			this._moved = false;
		}
		double size = element.style!.fontSize;
		double? ownY = TextPlacement.coordinate(element, "y", size);
		double? ownDy = TextPlacement.coordinate(element, "dy", size);
		if (this._placed && ((ownY != null) || (ownDy != null))) {
			this._pendingY = null;
			this._pendingDy = null;
			this._placed = false;
		}
		this._pendingY = ownY ?? this._pendingY;
		this._pendingDy = ownDy ?? this._pendingDy;
		output.remove("y", "dy", "font-family");
		double position = this._placed ? this._y : ((this._pendingY ?? this._y) + (this._pendingDy ?? 0.0));
		double shift = this.shift(element);
		double y = (((!isText) && (shift != 0.0)) ? (position + 0.5).floorToDouble() : position) + shift;
		if (holdsText) {
			double t21573_d = position;
			this._y = t21573_d;
			this._pendingY = null;
			this._pendingDy = null;
			this._placed = true;
		}
		bool hasX = element.hasAttribute("x");
		bool aligned = (((toRoot.b == 0.0) && (toRoot.c == 0.0)) && (toRoot.a > 0.0)) && (toRoot.d > 0.0);
		if ((((isText || (ownY != null)) || (ownDy != null)) || hasX) || (y != this._written)) {
			if ((hasX && aligned) && ((toRoot.a != 1.0) || (toRoot.d != 1.0))) {
				output.addNumber("dy", MathRound.roundDoubleInt(MathRound.roundDoubleInt(y, 4) - MathRound.roundDoubleInt(this._written, 4), 4));
				this._moved = false;
			} else {
				output.addNumber("y", MathRound.roundDoubleInt(y, 4));
				this._moved = hasX && aligned;
			}
			this._written = y;
		} else if ((((((this._moved && (!hasX)) && (toRoot.a == 1.0)) && (toRoot.d == 1.0)) && (toRoot.b == 0.0)) && (toRoot.c == 0.0)) && ((toRoot.e != 0.0) || (toRoot.f != 0.0))) {
			output.addTranslate(-toRoot.e, -toRoot.f);
		}
		if (isText) {
			output.addStringCharSpan("font-family", chars(this.fontFamily), 0, this.fontFamily.length);
		}
	}

	double shift(CssElement element) {
		List<Uint16List?> baseline_a = List<Uint16List?>.filled(1, null);
		Int32List baseline_o = Int32List(1);
		Int32List baseline_n = Int32List(1);
		if ((!(element.tryAttribute("alignment-baseline", baseline_a, baseline_o, baseline_n) && (!TextPlacement.isAuto(baseline_a[0]!, baseline_o[0], baseline_n[0])))) && (!TextPlacement.dominant(element, baseline_a, baseline_o, baseline_n))) {
			return 0.0;
		}
		ComputedStyle style = element.style!;
		TextMetrics metrics = this.measurer.measure(chars("x"), 0, 1, FontSpec.ofStringDoubleIntFontStyle(this.fontFamily, style.fontSize, MathRound.roundDouble(style.fontWeight).toInt(), 0));
		double ascent = (metrics.ascent + 0.5).floorToDouble();
		double descent = (metrics.descent + 0.5).floorToDouble();
		double xHeight = (metrics.xHeight > 0.0) ? metrics.xHeight : (style.fontSize / 2.0);
		Uint16List t21574_a = baseline_a[0]!;
		int t21575_p = CharSpan.trimCharSpan(t21574_a, baseline_o[0], baseline_n[0]);
		int t21576_o = t21575_p ~/ 67108864;
		int t21577_n = t21575_p % 67108864;
		Uint16List name_a = t21574_a;
		int name_o = t21576_o;
		int name_n = t21577_n;
		return (TextPlacement.is_(name_a, name_o, name_n, "text-before-edge") || TextPlacement.is_(name_a, name_o, name_n, "before-edge")) ? ascent : (TextPlacement.is_(name_a, name_o, name_n, "hanging") ? (0.8 * ascent) : (TextPlacement.is_(name_a, name_o, name_n, "central") ? ((ascent - descent) / 2.0) : (TextPlacement.is_(name_a, name_o, name_n, "mathematical") ? (ascent / 2.0) : (TextPlacement.is_(name_a, name_o, name_n, "middle") ? (xHeight / 2.0) : (((TextPlacement.is_(name_a, name_o, name_n, "ideographic") || TextPlacement.is_(name_a, name_o, name_n, "text-after-edge")) || TextPlacement.is_(name_a, name_o, name_n, "after-edge")) ? (-descent) : 0.0)))));
	}

	static bool dominant(CssElement element, List<Uint16List?> baseline_a, Int32List baseline_o, Int32List baseline_n) {
		for (CssElement? e = element; e != null; e = e!.parent) {
			List<Uint16List?> value_a = List<Uint16List?>.filled(1, null);
			Int32List value_o = Int32List(1);
			Int32List value_n = Int32List(1);
			bool t21582_b = e!.tryAttribute("dominant-baseline", value_a, value_o, value_n);
			if (t21582_b) {
				Uint16List t21578_a = value_a[0]!;
				int t21579_p = CharSpan.trimCharSpan(t21578_a, value_o[0], value_n[0]);
				int t21580_o = t21579_p ~/ 67108864;
				int t21581_n = t21579_p % 67108864;
				t21582_b = !CharSpan.sequenceEqualIgnoreCase(t21578_a, t21580_o, t21581_n, chars("inherit"), 0, 7);
			}
			if (t21582_b) {
				int t21583_o = value_o[0];
				int t21584_n = value_n[0];
				baseline_a[0] = value_a[0]!;
				baseline_o[0] = t21583_o;
				baseline_n[0] = t21584_n;
				return true;
			}
		}
		int t21585_o = 0;
		int t21586_n = 0;
		baseline_a[0] = emptyU16;
		baseline_o[0] = t21585_o;
		baseline_n[0] = t21586_n;
		return false;
	}

	static bool isAuto(Uint16List value_a, int value_o, int value_n) {
		int t21587_p = CharSpan.trimCharSpan(value_a, value_o, value_n);
		int t21588_o = t21587_p ~/ 67108864;
		int t21589_n = t21587_p % 67108864;
		Uint16List name_a = value_a;
		int name_o = t21588_o;
		int name_n = t21589_n;
		return (((name_n == 0) || TextPlacement.is_(name_a, name_o, name_n, "auto")) || TextPlacement.is_(name_a, name_o, name_n, "baseline")) || TextPlacement.is_(name_a, name_o, name_n, "inherit");
	}

	static bool is_(Uint16List value_a, int value_o, int value_n, String name) {
		return CharSpan.sequenceEqualIgnoreCase(value_a, value_o, value_n, chars(name), 0, name.length);
	}

	static double? coordinate(CssElement element, String name, double fontSize) {
		List<Uint16List?> text_a = List<Uint16List?>.filled(1, null);
		Int32List text_o = Int32List(1);
		Int32List text_n = Int32List(1);
		if (!element.tryAttribute(name, text_a, text_o, text_n)) {
			return null;
		}
		Uint16List t21590_a = text_a[0]!;
		int t21591_p = CharSpan.trimCharSpan(t21590_a, text_o[0], text_n[0]);
		int t21592_o = t21591_p ~/ 67108864;
		int t21593_n = t21591_p % 67108864;
		if (CharSpan.containsAnyCharSpanCharSpan(t21590_a, t21592_o, t21593_n, chars(" ,\t\n\r"), 0, 5)) {
			throw StateError("The attribute output places text by one ${name}, not the list '${String.fromCharCodes(text_a[0]!, text_o[0], text_o[0] + text_n[0])}'.");
		}
		double? t21594_p;
		return (((t21594_p = AttributeStyles.length(text_a[0]!, text_o[0], text_n[0], fontSize)) != null) && t21594_p!.isFinite) ? t21594_p! : (throw StateError("The attribute output cannot place text at the ${name} '${String.fromCharCodes(text_a[0]!, text_o[0], text_o[0] + text_n[0])}'."));
	}
}
