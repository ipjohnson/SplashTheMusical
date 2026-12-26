// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RoughElements {

	static SvgName get strokeWidth {
		return SvgName.StrokeWidth;
	}

	static SvgName get fillRule {
		return SvgName.FillRule;
	}

	static SvgName get strokeDashArray {
		return SvgName.StrokeDashArray;
	}

	static SvgName get strokeDashOffset {
		return SvgName.StrokeDashOffset;
	}

	static void writePaths(SvgWriter svg, RoughDrawable drawable) {
		RoughOptions o = drawable.options;
		List<RoughOpSet> t22063_l = drawable.sets;
		int t22064_n = t22063_l.length;
		for (int t22065_i = 0; t22065_i < t22064_n; t22065_i++) {
			RoughOpSet drawing = t22063_l[t22065_i];
			{
				svg.startElementSvgName(SvgName.Path);
				if (o.light) {
					RoughLightPathData data = RoughLightPathData.ofRoughOpSetBoolLayoutCheckRoughStrokeBudget(drawing, RoughLightPath.straight(drawable, drawing), o.check, o.budget);
					svg.writeAttributeSvgNameTInt<RoughLightPathData>(SvgName.D, data, drawing.ops.length * 40);
				} else {
					svg.writeAttributeSvgNameTInt<RoughPathData>(SvgName.D, RoughPathData.ofRoughOpSetLayoutCheckRoughStrokeBudget(drawing, o.check, o.budget), drawing.ops.length * 64);
				}
				RoughPathPaint paint = RoughSvg.paint(drawable, drawing);
				RoughElements.checked(svg, SvgName.Stroke, chars(paint.stroke), 0, paint.stroke.length);
				RoughElements.number(svg, RoughElements.strokeWidth, paint.strokeWidth);
				RoughElements.checked(svg, SvgName.Fill, chars(paint.fill), 0, paint.fill.length);
				String? rule = null;
				if ((rule = paint.fillRule) != null) {
					RoughElements.checked(svg, RoughElements.fillRule, chars(rule!), 0, rule!.length);
				}
				List<double>? dash = null;
				if ((dash = paint.dashArray) != null) {
					RoughElements.dashArray(svg, dash!);
				}
				if (paint.hasDashOffset) {
					RoughElements.number(svg, RoughElements.strokeDashOffset, paint.dashOffset);
				}
				svg.endElement();
			}
		}
	}

	static void number(SvgWriter svg, SvgName name, double value) {
		int text_n = 32;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			int t22068_s = JsNumber.format(value, text_a, text_o, text_n);
			RoughElements.checked(svg, name, text_a, text_o, t22068_s);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	static void dashArray(SvgWriter svg, List<double> dash) {
		Uint16List t22071_a;
		int t22072_o;
		int t22073_n;
		if (dash.length <= 8) {
			Uint16List t22069_a = Uint16List(264);
			t22071_a = t22069_a;
			t22072_o = 0;
			t22073_n = t22069_a.length;
		} else {
			Uint16List t22070_a = Uint16List(dash.length * 33);
			t22071_a = t22070_a;
			t22072_o = 0;
			t22073_n = t22070_a.length;
		}
		Uint16List text_a = t22071_a;
		int text_o = t22072_o;
		int text_n = t22073_n;
		int length = 0;
		for (int i = 0; i < dash.length; i++) {
			if (i > 0) {
				text_a[text_o + (length++)] = 32;
			}
			length += JsNumber.format(dash[i], text_a, text_o + length, text_n - length);
		}
		int t22074_p = CharSpan.trimCharSpan(text_a, text_o, length);
		int t22075_o = t22074_p ~/ 67108864;
		int t22076_n = t22074_p % 67108864;
		RoughElements.checked(svg, RoughElements.strokeDashArray, text_a, t22075_o, t22076_n);
	}

	static void checked(SvgWriter svg, SvgName name, Uint16List value_a, int value_o, int value_n) {
		if (name.isWriterAttribute && SvgValues.isAllowedValueSvgValueGrammarCharSpan(name.grammar, value_a, value_o, value_n)) {
			svg.writeAttributeSvgNameCharSpan(name, value_a, value_o, value_n);
		}
	}
}
