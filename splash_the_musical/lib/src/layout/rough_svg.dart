// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class RoughSvg {

	static List<RoughSvgPath> draw(RoughDrawable drawable) {
		RoughOptions o = drawable.options;
		List<RoughSvgPath> paths = <RoughSvgPath>[];
		List<RoughOpSet> t1406_l = drawable.sets;
		int t1407_n = t1406_l.length;
		for (int t1408_i = 0; t1408_i < t1407_n; t1408_i++) {
			RoughOpSet drawing = t1406_l[t1408_i];
			{
				RoughPathPaint paint = RoughSvg.paint(drawable, drawing);
				List<double>? dash = null;
				paths.add(RoughSvgPath(RoughSvg.opsToPath(drawing, o.check, o.budget), paint.stroke, JsNumber.toString_(paint.strokeWidth), paint.fill, paint.fillRule, ((dash = paint.dashArray) != null) ? RoughSvg.dashArray(dash!) : null, paint.hasDashOffset ? JsNumber.toString_(paint.dashOffset) : null));
			}
		}
		return paths;
	}

	static RoughPathPaint paint(RoughDrawable drawable, RoughOpSet drawing) {
		RoughOptions o = drawable.options;
		int t1410_s;
		String t1411_p;
		return ((t1410_s = drawing.type) == 0) ? (RoughPathPaint.ofStringDoubleStringStringIReadOnlyListDouble(o.stroke, o.strokeWidth, "none", null, o.strokeLineDash, o.strokeLineDashOffset)) : ((t1410_s == 1) ? (RoughPathPaint.ofStringDoubleStringStringIReadOnlyListDouble("none", 0.0, o.fill ?? "", (((t1411_p = drawable.shape) == "curve") || (t1411_p == "polygon")) ? "evenodd" : null, null, 0.0)) : (RoughPathPaint.ofStringDoubleStringStringIReadOnlyListDouble(o.fill ?? "", RoughSvg.fillWeight(o), "none", null, o.fillLineDash, o.fillLineDashOffset)));
	}

	static String drawnPath(RoughDrawable drawable, RoughOpSet drawing) {
		return drawable.options.light ? RoughLightPath.format(drawing, RoughLightPath.straight(drawable, drawing)) : RoughSvg.opsToPath(drawing, null, null);
	}

	static String opsToPath(RoughOpSet drawing, LayoutCheck? check, RoughStrokeBudget? budget) {
		check = check ?? LayoutCheck.none;
		budget = budget ?? RoughStrokeBudget.none;
		int t1412_b = drawing.ops.length * 64;
		StringBuffer path = StringBuffer();
		List<RoughOp> t1413_l = drawing.ops;
		int t1414_n = t1413_l.length;
		for (int t1415_i = 0; t1415_i < t1414_n; t1415_i++) {
			RoughOp item = t1413_l[t1415_i];
			{
				check!.tick();
				budget!.path(path.length);
				int t1416_s = item.kind;
				if (t1416_s == 0) {
					(RoughSvg.number((path..writeCharCode(77)), item.x)..writeCharCode(32));
					(RoughSvg.number(path, item.y)..writeCharCode(32));
				} else if (t1416_s == 1) {
					(RoughSvg.number((path..writeCharCode(67)), item.x1)..writeCharCode(32));
					(RoughSvg.number(path, item.y1)..write(", " ?? ""));
					(RoughSvg.number(path, item.x2)..writeCharCode(32));
					(RoughSvg.number(path, item.y2)..write(", " ?? ""));
					(RoughSvg.number(path, item.x)..writeCharCode(32));
					(RoughSvg.number(path, item.y)..writeCharCode(32));
				} else if (t1416_s == 2) {
					(RoughSvg.number((path..writeCharCode(76)), item.x)..writeCharCode(32));
					(RoughSvg.number(path, item.y)..writeCharCode(32));
				}
			}
		}
		if (path.length > 0) {
			StringBuilderMembers.setLength(path, path.length - 1);
		}
		return path.toString();
	}

	static double fillWeight(RoughOptions o) {
		return (o.fillWeight < 0.0) ? (o.strokeWidth / 2.0) : o.fillWeight;
	}

	static String dashArray(List<double> dash) {
		List<String?> parts = List<String?>.filled(dash.length, null);
		for (int i = 0; i < dash.length; i++) {
			parts[i] = JsNumber.toString_(dash[i]);
		}
		return StringTrim.trimString(StringJoin.joinCharStringArray(32, parts));
	}

	static StringBuffer number(StringBuffer path, double value) {
		int text_n = 32;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			int t1417_s = JsNumber.format(value, text_a, text_o, text_n);
			return (path..write((String.fromCharCodes(text_a, text_o, text_o + t1417_s)) ?? ""));
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}
}
