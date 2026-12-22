// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class Khroma_Channels {
	double _r = 0.0;
	double _g = 0.0;
	double _b = 0.0;
	double _h = 0.0;
	double _s = 0.0;
	double _l = 0.0;
	double _a = 0.0;
	bool _hasR = false;
	bool _hasG = false;
	bool _hasB = false;
	bool _hasH = false;
	bool _hasS = false;
	bool _hasL = false;
	int _type = 0;
	bool _changed = false;
	String? _color = null;

	Khroma_Channels.ofDoubleString(double a, String? color) {
		this._r = double.nan;
		this._g = double.nan;
		this._b = double.nan;
		this._h = double.nan;
		this._s = double.nan;
		this._l = double.nan;
		this._a = a;
		this._color = color;
	}

	Khroma_Channels();

	Khroma_Channels._copy(Khroma_Channels other) {
		this._r = other._r;
		this._g = other._g;
		this._b = other._b;
		this._h = other._h;
		this._s = other._s;
		this._l = other._l;
		this._a = other._a;
		this._hasR = other._hasR;
		this._hasG = other._hasG;
		this._hasB = other._hasB;
		this._hasH = other._hasH;
		this._hasS = other._hasS;
		this._hasL = other._hasL;
		this._type = other._type;
		this._changed = other._changed;
		this._color = other._color;
	}

	Khroma_Channels copy() {
		return Khroma_Channels._copy(this);
	}

	static Khroma_Channels fromRgb(double r, double g, double b, double a, String? color) {
		Khroma_Channels t21779_new = Khroma_Channels.ofDoubleString(a, color);
		t21779_new._r = r;
		t21779_new._g = g;
		t21779_new._b = b;
		t21779_new._hasR = true;
		t21779_new._hasG = true;
		t21779_new._hasB = true;
		return t21779_new;
	}

	static Khroma_Channels fromHsl(double h, double s, double l, double a, String color) {
		Khroma_Channels t21780_new = Khroma_Channels.ofDoubleString(a, color);
		t21780_new._h = h;
		t21780_new._s = s;
		t21780_new._l = l;
		t21780_new._hasH = true;
		t21780_new._hasS = true;
		t21780_new._hasL = true;
		return t21780_new;
	}

	double get(int channel) {
		if (((channel == 0) || (channel == 1)) || (channel == 2)) {
			if ((this._type != 2) && this.has(channel)) {
				return this.value(channel);
			}
			this.ensureHsl();
			return this.hslToRgb(channel);
		} else if (((channel == 3) || (channel == 4)) || (channel == 5)) {
			if ((this._type != 1) && this.has(channel)) {
				return this.value(channel);
			}
			this.ensureRgb();
			return this.rgbToHsl(channel);
		} else {
			return this._a;
		}
	}

	void set(int channel, double value) {
		if (channel != 6) {
			int type = (((channel == 0) || (channel == 1)) || (channel == 2)) ? 1 : 2;
			if ((this._type != 0) && (this._type != type)) {
				throw StateError("Cannot change both RGB and HSL channels at the same time");
			}
			this._type = type;
		}
		this._changed = true;
		this.store(channel, value);
	}

	String stringify() {
		if ((!this._changed) && (!((this._color ?? "").isEmpty))) {
			return this._color!;
		}
		if ((this._type == 2) || (!this._hasR)) {
			double h = this.get(3);
			double s = this.get(4);
			double l = this.get(5);
			return (this._a < 1.0) ? "hsla(${Khroma.format(h)}, ${Khroma.format(s)}%, ${Khroma.format(l)}%, ${JsNumber.toString_(this._a)})" : "hsl(${Khroma.format(h)}, ${Khroma.format(s)}%, ${Khroma.format(l)}%)";
		}
		if ((((this._a < 1.0) || (!DoubleTests.isInteger(this.get(0)))) || (!DoubleTests.isInteger(this.get(1)))) || (!DoubleTests.isInteger(this.get(2)))) {
			double r = this.get(0);
			double g = this.get(1);
			double b = this.get(2);
			return (this._a < 1.0) ? "rgba(${Khroma.format(r)}, ${Khroma.format(g)}, ${Khroma.format(b)}, ${Khroma.format(this._a)})" : "rgb(${Khroma.format(r)}, ${Khroma.format(g)}, ${Khroma.format(b)})";
		}
		return "#${Khroma_Channels.hexByte(this.get(0))}${Khroma_Channels.hexByte(this.get(1))}${Khroma_Channels.hexByte(this.get(2))}";
	}

	static String hexByte(double value) {
		double rounded = Khroma.jsRound(value);
		return ((rounded >= 0.0) && (rounded <= 255.0)) ? NumberFormat.toHex(rounded.toInt(), 2, false) : "undefined";
	}

	bool has(int channel) {
		return (channel == 0) ? this._hasR : ((channel == 1) ? this._hasG : ((channel == 2) ? this._hasB : ((channel == 3) ? this._hasH : ((channel == 4) ? this._hasS : this._hasL))));
	}

	double value(int channel) {
		return (channel == 0) ? this._r : ((channel == 1) ? this._g : ((channel == 2) ? this._b : ((channel == 3) ? this._h : ((channel == 4) ? this._s : ((channel == 5) ? this._l : this._a)))));
	}

	void store(int channel, double value) {
		if (channel == 0) {
			this._r = value;
			this._hasR = true;
		} else if (channel == 1) {
			this._g = value;
			this._hasG = true;
		} else if (channel == 2) {
			this._b = value;
			this._hasB = true;
		} else if (channel == 3) {
			this._h = value;
			this._hasH = true;
		} else if (channel == 4) {
			this._s = value;
			this._hasS = true;
		} else if (channel == 5) {
			this._l = value;
			this._hasL = true;
		} else {
			this._a = value;
		}
	}

	void ensureHsl() {
		Int32List t21781_a = Int32List.fromList([3, 4, 5]);
		int t21782_o = 0;
		int t21783_n = 3;
		for (int t21784_i = 0; t21784_i < t21783_n; t21784_i++) {
			int channel = t21781_a[t21782_o + t21784_i];
			{
				if (!this.has(channel)) {
					this.store(channel, this.rgbToHsl(channel));
				}
			}
		}
	}

	void ensureRgb() {
		Int32List t21785_a = Int32List.fromList([0, 1, 2]);
		int t21786_o = 0;
		int t21787_n = 3;
		for (int t21788_i = 0; t21788_i < t21787_n; t21788_i++) {
			int channel = t21785_a[t21786_o + t21788_i];
			{
				if (!this.has(channel)) {
					this.store(channel, this.hslToRgb(channel));
				}
			}
		}
	}

	double hslToRgb(int channel) {
		if ((this._s == 0.0) || this._s.isNaN) {
			return this._l * 2.55;
		}
		double h = this._h / 360.0;
		double s = this._s / 100.0;
		double l = this._l / 100.0;
		double q = (l < 0.5) ? (l * (1.0 + s)) : ((l + s) - (l * s));
		double p = (2.0 * l) - q;
		return (channel == 0) ? (Khroma_Channels.hueToRgb(p, q, h + 0.3333333333333333) * 255.0) : ((channel == 1) ? (Khroma_Channels.hueToRgb(p, q, h) * 255.0) : (Khroma_Channels.hueToRgb(p, q, h - 0.3333333333333333) * 255.0));
	}

	static double hueToRgb(double p, double q, double t) {
		if (t < 0.0) {
			t += 1.0;
		}
		if (t > 1.0) {
			t -= 1.0;
		}
		if (t < 0.16666666666666666) {
			return p + (((q - p) * 6.0) * t);
		}
		if (t < 0.5) {
			return q;
		}
		if (t < 0.6666666666666666) {
			return p + (((q - p) * (0.6666666666666666 - t)) * 6.0);
		}
		return p;
	}

	double rgbToHsl(int channel) {
		double r = this._r / 255.0;
		double g = this._g / 255.0;
		double b = this._b / 255.0;
		double max = math.max(r, math.max(g, b));
		double min = math.min(r, math.min(g, b));
		double l = (max + min) / 2.0;
		if (channel == 5) {
			return l * 100.0;
		}
		if (max == min) {
			return 0.0;
		}
		double d = max - min;
		double s = (l > 0.5) ? (d / ((2.0 - max) - min)) : (d / (max + min));
		if (channel == 4) {
			return s * 100.0;
		}
		if (max == r) {
			return (((g - b) / d) + (((g < b) ? 6 : 0).toDouble())) * 60.0;
		}
		if (max == g) {
			return (((b - r) / d) + 2.0) * 60.0;
		}
		return (max == b) ? ((((r - g) / d) + 4.0) * 60.0) : (-1.0);
	}
}
