// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennPath implements ISvgValue {
	late List<VennArc> arcs;

	VennPath.ofIReadOnlyList(List<VennArc> arcs) {
		this.arcs = arcs;
	}

	VennPath();

	VennPath._copy(VennPath other) {
		this.arcs = other.arcs;
	}

	VennPath copy() {
		return VennPath._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennPath && this.arcs == other.arcs;
	}

	@override
	int get hashCode => this.arcs.hashCode;

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		SvgText text = SvgText.ofCharSpan(destination_a, destination_o, destination_n);
		if (this.arcs.length == 0) {
			text.appendCharSpan(chars("M 0 0"), 0, 5);
		} else if (this.arcs.length == 1) {
			VennCircleState circle = this.arcs[0].circle;
			double x = circle.X;
			double y = circle.Y;
			double r = circle.Radius;
			text.appendCharSpan(chars("M "), 0, 2);
			VennPath.pointSvgTextDoubleDouble(text, x - r, y);
			VennPath.quarterArc(text, r, x, y + r);
			VennPath.quarterArc(text, r, x + r, y);
			VennPath.quarterArc(text, r, x, y - r);
			VennPath.quarterArc(text, r, x - r, y);
		} else {
			text.appendCharSpan(chars("M "), 0, 2);
			text.appendDouble(this.arcs[0].p2X);
			text.appendCharSpan(chars(" "), 0, 1);
			text.appendDouble(this.arcs[0].p2Y);
			List<VennArc> t17104_l = this.arcs;
			int t17105_n = t17104_l.length;
			for (int t17106_i = 0; t17106_i < t17105_n; t17106_i++) {
				VennArc arc = t17104_l[t17106_i];
				{
					text.appendCharSpan(chars(" A "), 0, 3);
					VennPath.radii(text, arc.circle.Radius);
					Uint16List t17107_a = chars(arc.large ? " 0 1 " : " 0 0 ");
					text.appendCharSpan(t17107_a, 0, t17107_a.length);
					Uint16List t17108_a = chars(arc.sweep ? "1 " : "0 ");
					text.appendCharSpan(t17108_a, 0, t17108_a.length);
					text.appendDouble(arc.p1X);
					text.appendCharSpan(chars(" "), 0, 1);
					text.appendDouble(arc.p1Y);
				}
			}
		}
		written[0] = text.length;
		return !text.overflowed;
	}

	static void quarterArc(SvgText text, double r, double x, double y) {
		text.appendCharSpan(chars(" A "), 0, 3);
		VennPath.radii(text, r);
		text.appendCharSpan(chars(" 0 0 0 "), 0, 7);
		VennPath.pointSvgTextDoubleDouble(text, x, y);
	}

	static void pointSvgTextDoubleDouble(SvgText text, double x, double y) {
		text.appendDouble(x);
		text.appendCharSpan(chars(" "), 0, 1);
		text.appendDouble(y);
	}

	static void radii(SvgText text, double r) {
		text.appendDouble(r);
		text.appendCharSpan(chars(" "), 0, 1);
		text.appendDouble(r);
	}
}
