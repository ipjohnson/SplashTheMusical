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
		int t22735_p = 0;
		if ((overrides == null) || (!((((t22735_p = overrides!.kind) == 5) || (t22735_p == 4)) || (t22735_p == 0)))) {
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
		List<(String, MermaidValue)> t22736_l = entries;
		int t22737_n = t22736_l.length;
		for (int t22738_i = 0; t22738_i < t22737_n; t22738_i++) {
			(String, MermaidValue) entry = t22736_l[t22738_i];
			{
				this.set(entry.$1, entry.$2);
			}
		}
		this.updateColors();
		List<(String, MermaidValue)> t22739_l = entries;
		int t22740_n = t22739_l.length;
		for (int t22741_i = 0; t22741_i < t22740_n; t22741_i++) {
			(String, MermaidValue) entry = t22739_l[t22741_i];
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
		List<(String, MermaidValue?)?> t22745_a = properties_a;
		int t22746_o = properties_o;
		int t22747_n = properties_n;
		for (int t22748_i = 0; t22748_i < t22747_n; t22748_i++) {
			(String, MermaidValue?) t22749_e = t22745_a[t22746_o + t22748_i]!;
			String property_1 = t22749_e.$1;
			MermaidValue? property_2 = t22749_e.$2;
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
		int t22750_s;
		return ((t22750_s = value!.kind) == 0) ? false : ((t22750_s == 1) ? value!.boolean_ : ((t22750_s == 2) ? ((value!.number != 0.0) && (!value!.number.isNaN)) : ((t22750_s == 3) ? (value!.string.length > 0) : true)));
	}

	static bool strictEquals(MermaidValue? left, MermaidValue? right) {
		if ((left == null) || (right == null)) {
			return (left == null) && (right == null);
		}
		int t22751_p;
		return (((t22751_p = left!.kind) == 5) || (t22751_p == 4)) ? (identical(left!, right!)) : left!.equalsMermaidValue(right!);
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
		Uint16List t22768_a = chars(text);
		int t22769_p = CharSpan.trimCharSpan(t22768_a, 0, text.length);
		int t22770_o = t22769_p ~/ 67108864;
		int t22771_n = t22769_p % 67108864;
		Uint16List trimmed_a = t22768_a;
		int trimmed_o = t22770_o;
		int trimmed_n = t22771_n;
		if (trimmed_n == 0) {
			return 0.0;
		}
		if (CharSpan.isText(trimmed_a, trimmed_o, trimmed_n, "Infinity") || CharSpan.isText(trimmed_a, trimmed_o, trimmed_n, "+Infinity")) {
			return double.infinity;
		}
		if (CharSpan.isText(trimmed_a, trimmed_o, trimmed_n, "-Infinity")) {
			return double.negativeInfinity;
		}
		Uint16List t22772_a = trimmed_a;
		int t22773_o = trimmed_o;
		int t22774_n = trimmed_n;
		for (int t22775_i = 0; t22775_i < t22774_n; t22775_i++) {
			int c = t22772_a[t22773_o + t22775_i];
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
