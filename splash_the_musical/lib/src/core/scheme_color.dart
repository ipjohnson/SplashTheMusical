// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SchemeColor {
	int r = 0;
	int g = 0;
	int b = 0;
	static final SchemeColor black = SchemeColor.ofByteByteByte(0, 0, 0);
	static final SchemeColor white = SchemeColor.ofByteByteByte(255, 255, 255);

	SchemeColor.ofByteByteByte(int R, int G, int B) {
		this.r = R;
		this.g = G;
		this.b = B;
	}

	SchemeColor();

	SchemeColor._copy(SchemeColor other) {
		this.r = other.r;
		this.g = other.g;
		this.b = other.b;
	}

	SchemeColor copy() {
		return SchemeColor._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SchemeColor && this.r == other.r && this.g == other.g && this.b == other.b;
	}

	@override
	int get hashCode => Object.hash(this.r, this.g, this.b);

	static SchemeColor parse(String color, String parameter) {
		if (color == null) {
			throw ArgumentError("ArgumentNullException");
		}
		Float64List r = Float64List(1);
		Float64List g = Float64List(1);
		Float64List b = Float64List(1);
		Float64List a = Float64List(1);
		if ((CssDeclaration.fromThemeStringStringBool("fill", color, false) == null) || (!Khroma.tryRgba(StringTrim.trimString(color), r, g, b, a))) {
			throw ArgumentError("ArgumentException");
		}
		if (a[0] < 1.0) {
			throw ArgumentError("ArgumentException");
		}
		return SchemeColor.from(r[0], g[0], b[0]);
	}

	static SchemeColor fromRgb(double r, double g, double b) {
		return SchemeColor.from(r, g, b);
	}

	static SchemeColor fromKhroma(String color) {
		Float64List r = Float64List(1);
		Float64List g = Float64List(1);
		Float64List b = Float64List(1);
		return Khroma.tryRgba(color, r, g, b, Float64List(1)) ? SchemeColor.from(r[0], g[0], b[0]) : (throw MermaidFormatException("Unsupported color format: \"${color}\""));
	}

	static SchemeColor mix(SchemeColor color, SchemeColor other, double weight) {
		return SchemeColor.from(((color.r.toDouble()) * weight) + ((other.r.toDouble()) * (1.0 - weight)), ((color.g.toDouble()) * weight) + ((other.g.toDouble()) * (1.0 - weight)), ((color.b.toDouble()) * weight) + ((other.b.toDouble()) * (1.0 - weight)));
	}

	double get luminance {
		return ((0.2126 * SchemeColor.linear(this.r)) + (0.7152 * SchemeColor.linear(this.g))) + (0.0722 * SchemeColor.linear(this.b));
	}

	static double contrast(SchemeColor a, SchemeColor b) {
		(double, double) t18947_t = (a.luminance >= b.luminance) ? (a.luminance, b.luminance) : (b.luminance, a.luminance);
		double light = t18947_t.$1;
		double dark = t18947_t.$2;
		return (light + 0.05) / (dark + 0.05);
	}

	static SchemeColor readable(SchemeColor text, List<SchemeColor?> fills_a, int fills_o, int fills_n, double ratio) {
		if (SchemeColor.minContrast(text, fills_a, fills_o, fills_n) >= ratio) {
			return text;
		}
		SchemeColor target = (SchemeColor.minContrast(SchemeColor.black, fills_a, fills_o, fills_n) >= SchemeColor.minContrast(SchemeColor.white, fills_a, fills_o, fills_n)) ? SchemeColor.black : SchemeColor.white;
		for (int step = 1; step < 50; step++) {
			SchemeColor moved = SchemeColor.mix(target, text, (step.toDouble()) / 50.0);
			if (SchemeColor.minContrast(moved, fills_a, fills_o, fills_n) >= ratio) {
				return moved;
			}
		}
		return target;
	}

	String get hex {
		return "#${NumberFormat.toHex(this.r, 2, false)}${NumberFormat.toHex(this.g, 2, false)}${NumberFormat.toHex(this.b, 2, false)}";
	}

	static double minContrast(SchemeColor text, List<SchemeColor?> fills_a, int fills_o, int fills_n) {
		double min = double.infinity;
		List<SchemeColor?> t18948_a = fills_a;
		int t18949_o = fills_o;
		int t18950_n = fills_n;
		for (int t18951_i = 0; t18951_i < t18950_n; t18951_i++) {
			SchemeColor fill = t18948_a[t18949_o + t18951_i]!;
			{
				min = math.min(min, SchemeColor.contrast(text, fill));
			}
		}
		return min;
	}

	static SchemeColor from(double r, double g, double b) {
		return SchemeColor.ofByteByteByte(SchemeColor.channel(r), SchemeColor.channel(g), SchemeColor.channel(b));
	}

	static int channel(double value) {
		return MathClamp.clampDoubleDoubleDouble(MathRound.roundIn(value, 0, 1), 0.0, 255.0).toInt();
	}

	static double linear(int channel) {
		double c = (channel.toDouble()) / 255.0;
		return (c <= 0.04045) ? (c / 12.92) : JsMath.pow((c + 0.055) / 1.055, 2.4);
	}
}
