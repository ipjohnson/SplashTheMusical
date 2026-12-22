// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract base class Theme {
	final Map<String, MermaidValue?> _variables = <String, MermaidValue?>{};

	String get name;

	static MermaidValue? variables(String name, MermaidValue? overrides) {
		Theme? theme = (name == "base") ? (BaseTheme()) : ((name == "dark") ? (DarkTheme()) : ((name == "default") ? (DefaultTheme()) : ((name == "forest") ? (ForestTheme()) : ((name == "neutral") ? (NeutralTheme()) : ((name == "neo") ? (NeoTheme()) : ((name == "neo-dark") ? (NeoDarkTheme()) : ((name == "redux") ? (ReduxTheme()) : ((name == "redux-dark") ? (ReduxDarkTheme()) : ((name == "redux-color") ? (ReduxColorTheme()) : ((name == "redux-dark-color") ? (ReduxDarkColorTheme()) : null))))))))));
		if (theme == null) {
			return null;
		}
		theme!.construct();
		theme!.calculate(overrides);
		return theme!.toValue();
	}

	void construct();

	void updateColors();

	void beforeCalculate() {
	}

	void afterCalculate(MermaidValue overrides) {
	}

	void calculate(MermaidValue? overrides) {
		this.beforeCalculate();
		int t21789_p = 0;
		if ((overrides == null) || (!((((t21789_p = overrides!.kind) == 5) || (t21789_p == 4)) || (t21789_p == 0)))) {
			this.updateColors();
			return;
		}
		if (overrides!.kind == 0) {
			throw StateError("Cannot convert undefined or null to object");
		}
		List<(String, MermaidValue)> entries;
		if (overrides!.kind == 5) {
			entries = <(String, MermaidValue)>[...(dictionaryPairs<String, MermaidValue>(overrides!.entries))];
		} else {
			entries = <(String, MermaidValue)>[];
			for (int i = 0; i < overrides!.items.length; i++) {
				entries.add((i.toString(), overrides!.items[i]));
			}
		}
		List<(String, MermaidValue)> t21790_l = entries;
		int t21791_n = t21790_l.length;
		for (int t21792_i = 0; t21792_i < t21791_n; t21792_i++) {
			(String, MermaidValue) entry = t21790_l[t21792_i];
			{
				this.set(entry.$1, entry.$2);
			}
		}
		this.updateColors();
		List<(String, MermaidValue)> t21793_l = entries;
		int t21794_n = t21793_l.length;
		for (int t21795_i = 0; t21795_i < t21794_n; t21795_i++) {
			(String, MermaidValue) entry = t21793_l[t21795_i];
			{
				this.set(entry.$1, Theme.applyOverride(this.get(entry.$1), entry.$2));
			}
		}
		this.afterCalculate(overrides!);
	}

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		for (final MapEntry(key: key, value: value) in this._variables.entries) {
			{
				if (value != null) {
					entries[key] = value!;
				}
			}
		}
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue applyOverride(MermaidValue? generated, MermaidValue value) {
		if ((!((generated != null) && (generated!.kind == 5))) || (value.kind != 5)) {
			return value;
		}
		Map<String, MermaidValue> merged = Map<String, MermaidValue>.of(generated!.entries);
		for (final MapEntry(key: key, value: item) in value.entries.entries) {
			{
				merged[key] = item;
			}
		}
		return MermaidValue.fromEntries(merged);
	}

	List<String> get names {
		return List.of(<String>[...(this._variables.keys)]);
	}

	MermaidValue? get(String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		return (dictionaryTryGetValue<String, MermaidValue?>(this._variables, name, value, null)) ? value[0] : null;
	}

	void set(String name, MermaidValue? value) {
		this._variables[name] = value;
	}

	static String key(String prefix, int i) {
		return "${prefix}${i.toString()}";
	}

	static MermaidValue str(String value) {
		return MermaidValue.fromString(value);
	}

	static MermaidValue num_(double value) {
		return MermaidValue.fromNumber(value);
	}

	static MermaidValue bool_(bool value) {
		return MermaidValue.fromBoolean(value);
	}

	static MermaidValue obj(List<(String, MermaidValue?)?> properties_a, int properties_o, int properties_n) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		List<(String, MermaidValue?)?> t21799_a = properties_a;
		int t21800_o = properties_o;
		int t21801_n = properties_n;
		for (int t21802_i = 0; t21802_i < t21801_n; t21802_i++) {
			(String, MermaidValue?) t21803_e = t21799_a[t21800_o + t21802_i]!;
			String property_1 = t21803_e.$1;
			MermaidValue? property_2 = t21803_e.$2;
			{
				MermaidValue? value = property_2;
				if (value != null) {
					entries[property_1] = value!;
				}
			}
		}
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue arr(List<MermaidValue?> items_a, int items_o, int items_n) {
		return MermaidValue.fromItems(<MermaidValue>[...items_a.sublist(items_o, items_o + items_n).cast<MermaidValue>()]);
	}

	static MermaidValue? or(MermaidValue? value) {
		return Theme.truthy(value) ? value : null;
	}

	static MermaidValue? nullish(MermaidValue? value) {
		return ((value == null) || (value!.kind == 0)) ? null : value!;
	}

	static bool truthy(MermaidValue? value) {
		if (value == null) {
			return false;
		}
		int t21804_s;
		return ((t21804_s = value!.kind) == 0) ? false : ((t21804_s == 1) ? value!.boolean_ : ((t21804_s == 2) ? ((value!.number != 0.0) && (!value!.number.isNaN)) : ((t21804_s == 3) ? (value!.string.length > 0) : true)));
	}

	static bool strictEquals(MermaidValue? left, MermaidValue? right) {
		if ((left == null) || (right == null)) {
			return (left == null) && (right == null);
		}
		int t21805_p;
		return (((t21805_p = left!.kind) == 5) || (t21805_p == 4)) ? (identical(left!, right!)) : left!.equalsMermaidValue(right!);
	}

	static MermaidValue? member(MermaidValue? value, String key) {
		return ((value != null) && (value!.kind == 5)) ? value!.getItem(key) : null;
	}

	static MermaidValue? index(MermaidValue? value, double index) {
		if (((((value != null) && (value!.kind == 4)) && (index >= 0.0)) && (index < (value!.items.length.toDouble()))) && (index == index.floorToDouble())) {
			return value!.items[index.toInt()];
		}
		return ((value != null) && (value!.kind == 5)) ? value!.getItem(JsNumber.toString_(index)) : null;
	}

	static double length(MermaidValue? value) {
		return (value == null) ? (throw StateError("Cannot read properties of undefined (reading 'length')")) : (((value != null) && (value!.kind == 0)) ? (throw StateError("Cannot read properties of null (reading 'length')")) : (((value != null) && (value!.kind == 4)) ? (value!.items.length.toDouble()) : (((value != null) && (value!.kind == 3)) ? (value!.string.length.toDouble()) : double.nan)));
	}

	static double toNumber(MermaidValue? value) {
		return (value == null) ? double.nan : (((value != null) && (value!.kind == 0)) ? 0.0 : (((value != null) && (value!.kind == 1)) ? ((value!.boolean_ ? 1 : 0).toDouble()) : (((value != null) && (value!.kind == 2)) ? value!.number : (((value != null) && (value!.kind == 3)) ? Theme.stringToNumber(value!.string) : ((((value != null) && (value!.kind == 4)) && (value!.items.length == 0)) ? 0.0 : ((((value != null) && (value!.kind == 4)) && (value!.items.length == 1)) ? Theme.toNumber(value!.items[0]) : double.nan))))));
	}

	static MermaidValue adjust(MermaidValue? color, KhromaChannels channels) {
		return Theme.str(Khroma.adjust(Theme.color(color), channels));
	}

	static MermaidValue darken(MermaidValue? color, double amount) {
		return Theme.str(Khroma.darken(Theme.color(color), amount));
	}

	static MermaidValue lighten(MermaidValue? color, double amount) {
		return Theme.str(Khroma.lighten(Theme.color(color), amount));
	}

	static MermaidValue invert(MermaidValue? color) {
		return Theme.str(Khroma.invert(Theme.color(color)));
	}

	static bool isDark(MermaidValue? color) {
		return Khroma.isDark(Theme.color(color));
	}

	static MermaidValue mkBorder(MermaidValue? color, bool darkMode) {
		return Theme.str(Khroma.mkBorder(Theme.color(color), darkMode));
	}

	static MermaidValue rgbaMermaidValueDouble(MermaidValue? color, double alpha) {
		return Theme.str(Khroma.rgbaStringDouble(Theme.color(color), alpha));
	}

	static MermaidValue rgbaDoubleDoubleDoubleDouble(double r, double g, double b, double a) {
		return Theme.str(Khroma.rgbaDoubleDoubleDoubleDouble(r, g, b, a));
	}

	static String color(MermaidValue? color) {
		return ((color != null) && (color!.kind == 3)) ? color!.string : (throw MermaidFormatException("Unsupported color format: \"${Theme.describe(color)}\""));
	}

	static String describe(MermaidValue? value) {
		return (value == null) ? "undefined" : (((value != null) && (value!.kind == 0)) ? "null" : (((value != null) && (value!.kind == 1)) ? (value!.boolean_ ? "true" : "false") : (((value != null) && (value!.kind == 2)) ? JsNumber.toString_(value!.number) : "[object Object]")));
	}

	static double stringToNumber(String text) {
		Uint16List t21822_a = chars(text);
		int t21823_p = CharSpan.trimCharSpan(t21822_a, 0, text.length);
		int t21824_o = t21823_p ~/ 67108864;
		int t21825_n = t21823_p % 67108864;
		Uint16List trimmed_a = t21822_a;
		int trimmed_o = t21824_o;
		int trimmed_n = t21825_n;
		if (trimmed_n == 0) {
			return 0.0;
		}
		if (CharSpan.isText(trimmed_a, trimmed_o, trimmed_n, "Infinity") || CharSpan.isText(trimmed_a, trimmed_o, trimmed_n, "+Infinity")) {
			return double.infinity;
		}
		if (CharSpan.isText(trimmed_a, trimmed_o, trimmed_n, "-Infinity")) {
			return double.negativeInfinity;
		}
		Uint16List t21826_a = trimmed_a;
		int t21827_o = trimmed_o;
		int t21828_n = trimmed_n;
		for (int t21829_i = 0; t21829_i < t21828_n; t21829_i++) {
			int c = t21826_a[t21827_o + t21829_i];
			{
				if (!(CharIsAscii.isAsciiDigit(c) || (((((c == 46) || (c == 101)) || (c == 69)) || (c == 43)) || (c == 45)))) {
					return double.nan;
				}
			}
		}
		Float64List number = Float64List(1);
		return (doubleTryParseSpan(trimmed_a, trimmed_o, trimmed_n, 167, number)) ? number[0] : double.nan;
	}
}
