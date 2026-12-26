// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class Khroma {
	static final SearchValues HexDigits = SearchValues(chars("0123456789abcdefABCDEF"), 0, 22);
	static final List<(String, double Function(double))?> HueUnits = Khroma.buildHueUnits();
	static final Map<String, String> Keywords = Khroma.makeKeywords();

	static String adjust(String color, KhromaChannels channels) {
		void add(Khroma_Channels current, List<(int, double)?> changes_a, int changes_o, int changes_n, Int32List count, int channel, double amount) {
			if ((amount != 0.0) && (!amount.isNaN)) {
				changes_a[changes_o + (count[0]++)] = (channel, current.get(channel) + amount);
			}
		}
		Khroma_Channels current = Khroma.parse(color);
		List<(int, double)?> t22714_a = List<(int, double)?>.filled(7, null);
		List<(int, double)?> changes_a = t22714_a;
		int changes_o = 0;
		int changes_n = t22714_a.length;
		Int32List count = Int32List(1);
		count[0] = 0;
		add(current, changes_a, changes_o, changes_n, count, 3, channels.h);
		add(current, changes_a, changes_o, changes_n, count, 4, channels.s);
		add(current, changes_a, changes_o, changes_n, count, 5, channels.l);
		add(current, changes_a, changes_o, changes_n, count, 0, channels.r);
		add(current, changes_a, changes_o, changes_n, count, 1, channels.g);
		add(current, changes_a, changes_o, changes_n, count, 2, channels.b);
		add(current, changes_a, changes_o, changes_n, count, 6, channels.a);
		Khroma_Channels changed = Khroma.parse(color);
		List<(int, double)?> t22715_a = changes_a;
		int t22716_o = changes_o;
		int t22717_n = count[0];
		for (int t22718_i = 0; t22718_i < t22717_n; t22718_i++) {
			(int, double) t22719_e = t22715_a[t22716_o + t22718_i]!;
			int change_1 = t22719_e.$1;
			double change_2 = t22719_e.$2;
			{
				changed.set(change_1, Khroma.clamp(change_1, change_2));
			}
		}
		return changed.stringify();
	}

	static String darken(String color, double amount) {
		return Khroma.adjustChannel(color, 5, -amount);
	}

	static String lighten(String color, double amount) {
		return Khroma.adjustChannel(color, 5, amount);
	}

	static String transparentize(String color, double amount) {
		return Khroma.adjustChannel(color, 6, -amount);
	}

	static String invert(String color) {
		Khroma_Channels inverse = Khroma.parse(color);
		inverse.set(0, 255.0 - inverse.get(0));
		inverse.set(1, 255.0 - inverse.get(1));
		inverse.set(2, 255.0 - inverse.get(2));
		return Khroma.mix(inverse, color, 100.0);
	}

	static bool isDark(String color) {
		return !(Khroma.luminance(color) >= 0.5);
	}

	static bool tryRgba(String color, Float64List r, Float64List g, Float64List b, Float64List a) {
		List<Khroma_Channels> channels = List<Khroma_Channels>.generate(1, (_) => Khroma_Channels(), growable: false);
		if (!((((Khroma.hex(color, channels) || Khroma.rgb(color, channels)) || Khroma.hsl(color, channels)) || Khroma.keyword(color, channels)) || (StringIgnoreCase.equalsIgnoreCase(color, "cyan") && Khroma.hex("#00ffff", channels)))) {
			r[0] = g[0] = b[0] = a[0] = 0.0;
			return false;
		}
		r[0] = channels[0].get(0);
		g[0] = channels[0].get(1);
		b[0] = channels[0].get(2);
		a[0] = channels[0].get(6);
		return true;
	}

	static String rgbaStringDouble(String color, double alpha) {
		Khroma_Channels channels = Khroma.parse(color);
		channels.set(6, Khroma.clamp(6, alpha));
		return channels.stringify();
	}

	static String rgbaDoubleDoubleDoubleDouble(double r, double g, double b, double a) {
		Khroma_Channels channels = Khroma_Channels.fromRgb(Khroma.clamp(0, r), Khroma.clamp(1, g), Khroma.clamp(2, b), Khroma.clamp(6, a), null);
		return channels.stringify();
	}

	static String fade(String color, double alpha) {
		Khroma_Channels channels = Khroma.parse(color);
		return Khroma.rgbaDoubleDoubleDoubleDouble(channels.get(0), channels.get(1), channels.get(2), alpha);
	}

	static String mkBorder(String color, bool darkMode) {
		return Khroma.adjust(color, darkMode ? (KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, -40.0, 10.0, 0.0, 0.0, 0.0, 0.0)) : (KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(0.0, -40.0, -10.0, 0.0, 0.0, 0.0, 0.0)));
	}

	static String adjustChannel(String color, int channel, double amount) {
		Khroma_Channels channels = Khroma.parse(color);
		double current = channels.get(channel);
		double next = Khroma.clamp(channel, current + amount);
		if (current != next) {
			channels.set(channel, next);
		}
		return channels.stringify();
	}

	static String mix(Khroma_Channels color1, String color2, double weight) {
		double r1 = color1.get(0);
		double g1 = color1.get(1);
		double b1 = color1.get(2);
		double a1 = color1.get(6);
		Khroma_Channels second = Khroma.parse(color2);
		double r2 = second.get(0);
		double g2 = second.get(1);
		double b2 = second.get(2);
		double a2 = second.get(6);
		double weightScale = weight / 100.0;
		double weightNormalized = (weightScale * 2.0) - 1.0;
		double alphaDelta = a1 - a2;
		double weight1Combined = ((weightNormalized * alphaDelta) == (-1.0)) ? weightNormalized : ((weightNormalized + alphaDelta) / (1.0 + (weightNormalized * alphaDelta)));
		double weight1 = (weight1Combined + 1.0) / 2.0;
		double weight2 = 1.0 - weight1;
		double r = (r1 * weight1) + (r2 * weight2);
		double g = (g1 * weight1) + (g2 * weight2);
		double b = (b1 * weight1) + (b2 * weight2);
		double a = (a1 * weightScale) + (a2 * (1.0 - weightScale));
		return Khroma.rgbaDoubleDoubleDoubleDouble(r, g, b, a);
	}

	static double luminance(String color) {
		Khroma_Channels channels = Khroma.parse(color);
		double r = channels.get(0);
		double g = channels.get(1);
		double b = channels.get(2);
		return Khroma.round(((0.2126 * Khroma.toLinear(r)) + (0.7152 * Khroma.toLinear(g))) + (0.0722 * Khroma.toLinear(b)));
	}

	static double toLinear(double c) {
		double n = c / 255.0;
		return (c > 0.03928) ? JsMath.pow((n + 0.055) / 1.055, 2.4) : (n / 12.92);
	}

	static double clamp(int channel, double value) {
		return (((channel == 0) || (channel == 1)) || (channel == 2)) ? ((value >= 255.0) ? 255.0 : ((value < 0.0) ? 0.0 : value)) : ((channel == 3) ? (value.remainder(360.0)) : (((channel == 4) || (channel == 5)) ? ((value >= 100.0) ? 100.0 : ((value < 0.0) ? 0.0 : value)) : ((value >= 1.0) ? 1.0 : ((value < 0.0) ? 0.0 : value))));
	}

	static double round(double number) {
		return Khroma.jsRound(number * (10000000000.toDouble())) / (10000000000.toDouble());
	}

	static double jsRound(double value) {
		double floor = value.floorToDouble();
		return ((value - floor) >= 0.5) ? (floor + 1.0) : floor;
	}

	static String format(double value) {
		return JsNumber.toString_(Khroma.round(value));
	}

	static Khroma_Channels parse(String color) {
		List<Khroma_Channels> channels = List<Khroma_Channels>.generate(1, (_) => Khroma_Channels(), growable: false);
		if (((Khroma.hex(color, channels) || Khroma.rgb(color, channels)) || Khroma.hsl(color, channels)) || Khroma.keyword(color, channels)) {
			return channels[0];
		}
		throw MermaidFormatException("Unsupported color format: \"${color}\"");
	}

	static bool hex(String color, List<Khroma_Channels> channels) {
		channels[0] = Khroma_Channels();
		int length = color.length - 1;
		if ((((color.length == 0) || (color.codeUnitAt(0) != 35)) || (!((((length == 3) || (length == 4)) || (length == 6)) || (length == 8)))) || SearchValues.containsAnyExcept(chars(color), 1, color.length - 1, Khroma.HexDigits)) {
			return false;
		}
		int dec = IntParse.parseUIntCharSpanInt(chars(color), 1, color.length - 1, 512);
		bool hasAlpha = (length.remainder(4)) == 0;
		bool isFullLength = length > 4;
		int multiplier = isFullLength ? 1 : 17;
		int bits = isFullLength ? 8 : 4;
		int bitsOffset = hasAlpha ? 0 : (-1);
		int mask = isFullLength ? 255 : 15;
		channels[0] = Khroma_Channels.fromRgb((((dec >> ((bits * (bitsOffset + 3)) & 31)) & mask) * multiplier).toDouble(), (((dec >> ((bits * (bitsOffset + 2)) & 31)) & mask) * multiplier).toDouble(), (((dec >> ((bits * (bitsOffset + 1)) & 31)) & mask) * multiplier).toDouble(), hasAlpha ? ((((dec & mask) * multiplier).toDouble()) / 255.0) : 1.0, color);
		return true;
	}

	static bool rgb(String color, List<Khroma_Channels> channels) {
		channels[0] = Khroma_Channels();
		Uint16List text_a = chars(color);
		int text_o = 0;
		int text_n = text_a.length;
		Int32List at = Int32List(1);
		at[0] = 0;
		Float64List r = Float64List(1);
		List<bool> rPercent = List<bool>.filled(1, false);
		Float64List g = Float64List(1);
		List<bool> gPercent = List<bool>.filled(1, false);
		Float64List b = Float64List(1);
		List<bool> bPercent = List<bool>.filled(1, false);
		Float64List a = Float64List(1);
		if ((((((((((!Khroma.name(text_a, text_o, text_n, at, "rgb")) || (!Khroma.number(text_a, text_o, text_n, at, false, r))) || (!Khroma.percent(text_a, text_o, text_n, at, rPercent))) || (!Khroma.separator(text_a, text_o, text_n, at))) || (!Khroma.number(text_a, text_o, text_n, at, false, g))) || (!Khroma.percent(text_a, text_o, text_n, at, gPercent))) || (!Khroma.separator(text_a, text_o, text_n, at))) || (!Khroma.number(text_a, text_o, text_n, at, false, b))) || (!Khroma.percent(text_a, text_o, text_n, at, bPercent))) || (!Khroma.alpha(text_a, text_o, text_n, at, false, a))) {
			return false;
		}
		channels[0] = Khroma_Channels.fromRgb(Khroma.clamp(0, rPercent[0] ? (r[0] * 2.55) : r[0]), Khroma.clamp(1, gPercent[0] ? (g[0] * 2.55) : g[0]), Khroma.clamp(2, bPercent[0] ? (b[0] * 2.55) : b[0]), a[0], color);
		return true;
	}

	static bool hsl(String color, List<Khroma_Channels> channels) {
		channels[0] = Khroma_Channels();
		Uint16List text_a = chars(color);
		int text_o = 0;
		int text_n = text_a.length;
		Int32List at = Int32List(1);
		at[0] = 0;
		Float64List h = Float64List(1);
		if ((!Khroma.name(text_a, text_o, text_n, at, "hsl")) || (!Khroma.number(text_a, text_o, text_n, at, true, h))) {
			return false;
		}
		Uint16List unit_a = text_a;
		int unit_o = text_o + at[0];
		int unit_n = text_n - at[0];
		List<(String, double Function(double))?> t22720_l = Khroma.HueUnits;
		int t22721_n = t22720_l.length;
		for (int t22722_i = 0; t22722_i < t22721_n; t22722_i++) {
			(String, double Function(double)) t22723_e = t22720_l[t22722_i]!;
			String name = t22723_e.$1;
			double Function(double) factor = t22723_e.$2;
			{
				if (CharSpan.startsWithIgnoreCase(unit_a, unit_o, unit_n, chars(name!), 0, name!.length)) {
					if (CharSpan.startsWithCharSpanCharSpan(unit_a, unit_o, unit_n, chars(name!), 0, name!.length)) {
						h[0] = factor!(h[0]);
					}
					at[0] += name!.length;
					break;
				}
			}
		}
		Float64List s = Float64List(1);
		List<bool> sPercent = List<bool>.filled(1, false);
		Float64List l = Float64List(1);
		List<bool> lPercent = List<bool>.filled(1, false);
		Float64List a = Float64List(1);
		if (((((((((!Khroma.separator(text_a, text_o, text_n, at)) || (!Khroma.number(text_a, text_o, text_n, at, true, s))) || (!Khroma.percent(text_a, text_o, text_n, at, sPercent))) || (!sPercent[0])) || (!Khroma.separator(text_a, text_o, text_n, at))) || (!Khroma.number(text_a, text_o, text_n, at, true, l))) || (!Khroma.percent(text_a, text_o, text_n, at, lPercent))) || (!lPercent[0])) || (!Khroma.alpha(text_a, text_o, text_n, at, true, a))) {
			return false;
		}
		channels[0] = Khroma_Channels.fromHsl(Khroma.clamp(3, h[0]), Khroma.clamp(4, s[0]), Khroma.clamp(5, l[0]), a[0], color);
		return true;
	}

	static List<(String, double Function(double))?> buildHueUnits() {
		return <(String, double Function(double))?>[("deg", (double h) => h), ("grad", (double h) => h * 0.9), ("rad", (double h) => (h * 180.0) / 3.141592653589793), ("turn", (double h) => h * 360.0)];
	}

	static bool name(Uint16List text_a, int text_o, int text_n, Int32List at, String name) {
		if (!CharSpan.startsWithIgnoreCase(text_a, text_o, text_n, chars(name), 0, name.length)) {
			return false;
		}
		at[0] = name.length;
		if ((at[0] < text_n) && ((text_a[text_o + at[0]] == 97) || (text_a[text_o + at[0]] == 65))) {
			at[0]++;
		}
		if ((at[0] >= text_n) || (text_a[text_o + at[0]] != 40)) {
			return false;
		}
		at[0]++;
		Khroma.skipSpaces(text_a, text_o, text_n, at);
		return true;
	}

	static bool number(Uint16List text_a, int text_o, int text_n, Int32List at, bool negativeExponent, Float64List value) {
		value[0] = 0.0;
		int start = at[0];
		int i = at[0];
		if ((i < text_n) && (text_a[text_o + i] == 45)) {
			i++;
		}
		int integer = Khroma.digits(text_a, text_o, text_n, i);
		i += integer;
		if ((((i + 1) < text_n) && (text_a[text_o + i] == 46)) && CharIsAscii.isAsciiDigit(text_a[text_o + (i + 1)])) {
			i += 1 + Khroma.digits(text_a, text_o, text_n, i + 1);
		} else if (integer == 0) {
			return false;
		}
		if ((i < text_n) && ((text_a[text_o + i] == 101) || (text_a[text_o + i] == 69))) {
			int e = i + 1;
			if ((negativeExponent && (e < text_n)) && (text_a[text_o + e] == 45)) {
				e++;
			}
			int exponent = Khroma.digits(text_a, text_o, text_n, e);
			if (exponent > 0) {
				i = e + exponent;
			}
		}
		value[0] = doubleParseSpan(text_a, text_o + start, i - start, 167);
		at[0] = i;
		return true;
	}

	static int digits(Uint16List text_a, int text_o, int text_n, int at) {
		int i = at;
		while ((i < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + i])) {
			i++;
		}
		return i - at;
	}

	static bool percent(Uint16List text_a, int text_o, int text_n, Int32List at, List<bool> percent) {
		percent[0] = (at[0] < text_n) && (text_a[text_o + at[0]] == 37);
		if (percent[0]) {
			at[0]++;
		}
		return true;
	}

	static bool separator(Uint16List text_a, int text_o, int text_n, Int32List at) {
		int start = at[0];
		Khroma.skipSpaces(text_a, text_o, text_n, at);
		if ((at[0] < text_n) && (text_a[text_o + at[0]] == 44)) {
			at[0]++;
			Khroma.skipSpaces(text_a, text_o, text_n, at);
			return true;
		}
		return at[0] > start;
	}

	static bool alpha(Uint16List text_a, int text_o, int text_n, Int32List at, bool negativeExponent, Float64List alpha) {
		alpha[0] = 1.0;
		Khroma.skipSpaces(text_a, text_o, text_n, at);
		if ((at[0] < text_n) && ((text_a[text_o + at[0]] == 44) || (text_a[text_o + at[0]] == 47))) {
			at[0]++;
			Khroma.skipSpaces(text_a, text_o, text_n, at);
			if ((at[0] < text_n) && (text_a[text_o + at[0]] == 43)) {
				at[0]++;
			}
			List<bool> percent = List<bool>.filled(1, false);
			if ((!Khroma.number(text_a, text_o, text_n, at, negativeExponent, alpha)) || (!Khroma.percent(text_a, text_o, text_n, at, percent))) {
				return false;
			}
			alpha[0] = Khroma.clamp(6, percent[0] ? (alpha[0] / 100.0) : alpha[0]);
			Khroma.skipSpaces(text_a, text_o, text_n, at);
		}
		return (at[0] == (text_n - 1)) && (text_a[text_o + at[0]] == 41);
	}

	static void skipSpaces(Uint16List text_a, int text_o, int text_n, Int32List at) {
		while ((at[0] < text_n) && Khroma.isJsSpace(text_a[text_o + at[0]])) {
			at[0]++;
		}
	}

	static bool isJsSpace(int c) {
		return (c == 65279) || ((c != 133) && CharIsWhiteSpace.isWhiteSpace(c));
	}

	static bool keyword(String color, List<Khroma_Channels> channels) {
		channels[0] = Khroma_Channels();
		int lower_n = 24;
		int lower_o = stack.allocU16(lower_n);
		Uint16List lower_a = stack.u16;
		final lower_ma = lower_a;
		final lower_mo = lower_o;
		try {
			if (color.length > lower_n) {
				return false;
			}
			for (int i = 0; i < color.length; i++) {
				int c = color.codeUnitAt(i);
				if (c == 8490) {
					c = 107;
				} else if (c > 127) {
					return false;
				}
				lower_a[lower_o + i] = InvariantCase.toLowerInvariantChar(c);
			}
			List<String?> hex = List<String?>.filled(1, null);
			return (dictionaryTryGetValue<String, String>(Khroma.Keywords, String.fromCharCodes(lower_a, lower_o, lower_o + color.length), hex, null)) && Khroma.hex(hex[0]!, channels);
		} finally {
			stack.freeU16(lower_ma, lower_mo);
		}
	}

	static Map<String, String> makeKeywords() {
		Map<String, String> t22724_new = <String, String>{};
		t22724_new["aliceblue"] = "#f0f8ff";
		t22724_new["antiquewhite"] = "#faebd7";
		t22724_new["aqua"] = "#00ffff";
		t22724_new["aquamarine"] = "#7fffd4";
		t22724_new["azure"] = "#f0ffff";
		t22724_new["beige"] = "#f5f5dc";
		t22724_new["bisque"] = "#ffe4c4";
		t22724_new["black"] = "#000000";
		t22724_new["blanchedalmond"] = "#ffebcd";
		t22724_new["blue"] = "#0000ff";
		t22724_new["blueviolet"] = "#8a2be2";
		t22724_new["brown"] = "#a52a2a";
		t22724_new["burlywood"] = "#deb887";
		t22724_new["cadetblue"] = "#5f9ea0";
		t22724_new["chartreuse"] = "#7fff00";
		t22724_new["chocolate"] = "#d2691e";
		t22724_new["coral"] = "#ff7f50";
		t22724_new["cornflowerblue"] = "#6495ed";
		t22724_new["cornsilk"] = "#fff8dc";
		t22724_new["crimson"] = "#dc143c";
		t22724_new["cyanaqua"] = "#00ffff";
		t22724_new["darkblue"] = "#00008b";
		t22724_new["darkcyan"] = "#008b8b";
		t22724_new["darkgoldenrod"] = "#b8860b";
		t22724_new["darkgray"] = "#a9a9a9";
		t22724_new["darkgreen"] = "#006400";
		t22724_new["darkgrey"] = "#a9a9a9";
		t22724_new["darkkhaki"] = "#bdb76b";
		t22724_new["darkmagenta"] = "#8b008b";
		t22724_new["darkolivegreen"] = "#556b2f";
		t22724_new["darkorange"] = "#ff8c00";
		t22724_new["darkorchid"] = "#9932cc";
		t22724_new["darkred"] = "#8b0000";
		t22724_new["darksalmon"] = "#e9967a";
		t22724_new["darkseagreen"] = "#8fbc8f";
		t22724_new["darkslateblue"] = "#483d8b";
		t22724_new["darkslategray"] = "#2f4f4f";
		t22724_new["darkslategrey"] = "#2f4f4f";
		t22724_new["darkturquoise"] = "#00ced1";
		t22724_new["darkviolet"] = "#9400d3";
		t22724_new["deeppink"] = "#ff1493";
		t22724_new["deepskyblue"] = "#00bfff";
		t22724_new["dimgray"] = "#696969";
		t22724_new["dimgrey"] = "#696969";
		t22724_new["dodgerblue"] = "#1e90ff";
		t22724_new["firebrick"] = "#b22222";
		t22724_new["floralwhite"] = "#fffaf0";
		t22724_new["forestgreen"] = "#228b22";
		t22724_new["fuchsia"] = "#ff00ff";
		t22724_new["gainsboro"] = "#dcdcdc";
		t22724_new["ghostwhite"] = "#f8f8ff";
		t22724_new["gold"] = "#ffd700";
		t22724_new["goldenrod"] = "#daa520";
		t22724_new["gray"] = "#808080";
		t22724_new["green"] = "#008000";
		t22724_new["greenyellow"] = "#adff2f";
		t22724_new["grey"] = "#808080";
		t22724_new["honeydew"] = "#f0fff0";
		t22724_new["hotpink"] = "#ff69b4";
		t22724_new["indianred"] = "#cd5c5c";
		t22724_new["indigo"] = "#4b0082";
		t22724_new["ivory"] = "#fffff0";
		t22724_new["khaki"] = "#f0e68c";
		t22724_new["lavender"] = "#e6e6fa";
		t22724_new["lavenderblush"] = "#fff0f5";
		t22724_new["lawngreen"] = "#7cfc00";
		t22724_new["lemonchiffon"] = "#fffacd";
		t22724_new["lightblue"] = "#add8e6";
		t22724_new["lightcoral"] = "#f08080";
		t22724_new["lightcyan"] = "#e0ffff";
		t22724_new["lightgoldenrodyellow"] = "#fafad2";
		t22724_new["lightgray"] = "#d3d3d3";
		t22724_new["lightgreen"] = "#90ee90";
		t22724_new["lightgrey"] = "#d3d3d3";
		t22724_new["lightpink"] = "#ffb6c1";
		t22724_new["lightsalmon"] = "#ffa07a";
		t22724_new["lightseagreen"] = "#20b2aa";
		t22724_new["lightskyblue"] = "#87cefa";
		t22724_new["lightslategray"] = "#778899";
		t22724_new["lightslategrey"] = "#778899";
		t22724_new["lightsteelblue"] = "#b0c4de";
		t22724_new["lightyellow"] = "#ffffe0";
		t22724_new["lime"] = "#00ff00";
		t22724_new["limegreen"] = "#32cd32";
		t22724_new["linen"] = "#faf0e6";
		t22724_new["magenta"] = "#ff00ff";
		t22724_new["maroon"] = "#800000";
		t22724_new["mediumaquamarine"] = "#66cdaa";
		t22724_new["mediumblue"] = "#0000cd";
		t22724_new["mediumorchid"] = "#ba55d3";
		t22724_new["mediumpurple"] = "#9370db";
		t22724_new["mediumseagreen"] = "#3cb371";
		t22724_new["mediumslateblue"] = "#7b68ee";
		t22724_new["mediumspringgreen"] = "#00fa9a";
		t22724_new["mediumturquoise"] = "#48d1cc";
		t22724_new["mediumvioletred"] = "#c71585";
		t22724_new["midnightblue"] = "#191970";
		t22724_new["mintcream"] = "#f5fffa";
		t22724_new["mistyrose"] = "#ffe4e1";
		t22724_new["moccasin"] = "#ffe4b5";
		t22724_new["navajowhite"] = "#ffdead";
		t22724_new["navy"] = "#000080";
		t22724_new["oldlace"] = "#fdf5e6";
		t22724_new["olive"] = "#808000";
		t22724_new["olivedrab"] = "#6b8e23";
		t22724_new["orange"] = "#ffa500";
		t22724_new["orangered"] = "#ff4500";
		t22724_new["orchid"] = "#da70d6";
		t22724_new["palegoldenrod"] = "#eee8aa";
		t22724_new["palegreen"] = "#98fb98";
		t22724_new["paleturquoise"] = "#afeeee";
		t22724_new["palevioletred"] = "#db7093";
		t22724_new["papayawhip"] = "#ffefd5";
		t22724_new["peachpuff"] = "#ffdab9";
		t22724_new["peru"] = "#cd853f";
		t22724_new["pink"] = "#ffc0cb";
		t22724_new["plum"] = "#dda0dd";
		t22724_new["powderblue"] = "#b0e0e6";
		t22724_new["purple"] = "#800080";
		t22724_new["rebeccapurple"] = "#663399";
		t22724_new["red"] = "#ff0000";
		t22724_new["rosybrown"] = "#bc8f8f";
		t22724_new["royalblue"] = "#4169e1";
		t22724_new["saddlebrown"] = "#8b4513";
		t22724_new["salmon"] = "#fa8072";
		t22724_new["sandybrown"] = "#f4a460";
		t22724_new["seagreen"] = "#2e8b57";
		t22724_new["seashell"] = "#fff5ee";
		t22724_new["sienna"] = "#a0522d";
		t22724_new["silver"] = "#c0c0c0";
		t22724_new["skyblue"] = "#87ceeb";
		t22724_new["slateblue"] = "#6a5acd";
		t22724_new["slategray"] = "#708090";
		t22724_new["slategrey"] = "#708090";
		t22724_new["snow"] = "#fffafa";
		t22724_new["springgreen"] = "#00ff7f";
		t22724_new["tan"] = "#d2b48c";
		t22724_new["teal"] = "#008080";
		t22724_new["thistle"] = "#d8bfd8";
		t22724_new["transparent"] = "#00000000";
		t22724_new["turquoise"] = "#40e0d0";
		t22724_new["violet"] = "#ee82ee";
		t22724_new["wheat"] = "#f5deb3";
		t22724_new["white"] = "#ffffff";
		t22724_new["whitesmoke"] = "#f5f5f5";
		t22724_new["yellow"] = "#ffff00";
		t22724_new["yellowgreen"] = "#9acd32";
		return Map<String, String>.of(t22724_new);
	}
}
