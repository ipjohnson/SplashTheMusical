// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadStyleOptions {
	double padding = 10.0;
	double verticalSeparation = 8.0;
	double horizontalSeparation = 10.0;
	double arcRadius = 10.0;
	double fontSize = 14.0;
	String fontFamily = "monospace";
	String terminalFill = "#FFFFC0";
	String terminalStroke = "#000000";
	String terminalTextColor = "#000000";
	String nonTerminalFill = "#FFFFFF";
	String nonTerminalStroke = "#000000";
	String nonTerminalTextColor = "#000000";
	String lineColor = "#000000";
	double strokeWidth = 2.0;
	String markerFill = "#000000";
	String specialFill = "#F0E0FF";
	String specialStroke = "#8800CC";
	String ruleNameColor = "#000066";
	double markerRadius = 5.0;

	RailroadStyleOptions();

	RailroadStyleOptions._copy(RailroadStyleOptions other) {
		this.padding = other.padding;
		this.verticalSeparation = other.verticalSeparation;
		this.horizontalSeparation = other.horizontalSeparation;
		this.arcRadius = other.arcRadius;
		this.fontSize = other.fontSize;
		this.fontFamily = other.fontFamily;
		this.terminalFill = other.terminalFill;
		this.terminalStroke = other.terminalStroke;
		this.terminalTextColor = other.terminalTextColor;
		this.nonTerminalFill = other.nonTerminalFill;
		this.nonTerminalStroke = other.nonTerminalStroke;
		this.nonTerminalTextColor = other.nonTerminalTextColor;
		this.lineColor = other.lineColor;
		this.strokeWidth = other.strokeWidth;
		this.markerFill = other.markerFill;
		this.specialFill = other.specialFill;
		this.specialStroke = other.specialStroke;
		this.ruleNameColor = other.ruleNameColor;
		this.markerRadius = other.markerRadius;
	}

	RailroadStyleOptions copy() {
		return RailroadStyleOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RailroadStyleOptions && (this.padding == other.padding || (this.padding.isNaN && other.padding.isNaN)) && (this.verticalSeparation == other.verticalSeparation || (this.verticalSeparation.isNaN && other.verticalSeparation.isNaN)) && (this.horizontalSeparation == other.horizontalSeparation || (this.horizontalSeparation.isNaN && other.horizontalSeparation.isNaN)) && (this.arcRadius == other.arcRadius || (this.arcRadius.isNaN && other.arcRadius.isNaN)) && (this.fontSize == other.fontSize || (this.fontSize.isNaN && other.fontSize.isNaN)) && this.fontFamily == other.fontFamily && this.terminalFill == other.terminalFill && this.terminalStroke == other.terminalStroke && this.terminalTextColor == other.terminalTextColor && this.nonTerminalFill == other.nonTerminalFill && this.nonTerminalStroke == other.nonTerminalStroke && this.nonTerminalTextColor == other.nonTerminalTextColor && this.lineColor == other.lineColor && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN)) && this.markerFill == other.markerFill && this.specialFill == other.specialFill && this.specialStroke == other.specialStroke && this.ruleNameColor == other.ruleNameColor && (this.markerRadius == other.markerRadius || (this.markerRadius.isNaN && other.markerRadius.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.padding, this.verticalSeparation, this.horizontalSeparation, this.arcRadius, this.fontSize, this.fontFamily, this.terminalFill, this.terminalStroke, this.terminalTextColor, this.nonTerminalFill, this.nonTerminalStroke, this.nonTerminalTextColor, this.lineColor, this.strokeWidth, this.markerFill, this.specialFill, this.specialStroke, this.ruleNameColor, this.markerRadius);

	static MermaidValue? get defaultTheme {
		return MermaidValue.defaultThemeVariables;
	}

	static RailroadStyleOptions from(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? variables = null;
		MermaidValue? themeVariables = (((variables = config.themeVariables) != null) && (variables!.kind == 5)) ? variables! : null;
		MermaidValue? themeFn(String name) {
			MermaidValue? value = null;
			return (((value = (themeVariables == null) ? null : themeVariables!.getItem(name)) != null) && (!(value!.kind == 0))) ? value! : ((RailroadStyleOptions.defaultTheme == null) ? null : RailroadStyleOptions.defaultTheme!.getItem(name));
		}
		MermaidValue? either(String first, String second) => themeFn(first) ?? themeFn(second);
		RailroadStyleOptions fallback = RailroadStyleOptions();
		RailroadStyleOptions theme = RailroadStyleOptions();
		theme.fontFamily = RailroadStyleOptions.fontFamilyOfMermaidValueString(themeFn("fontFamily"), fallback.fontFamily);
		theme.fontSize = RailroadStyleOptions.themeFontSize(themeFn("fontSize")) ?? fallback.fontSize;
		theme.terminalFill = RailroadStyleOptions.colorOfMermaidValueString(either("secondBkg", "secondaryColor"), fallback.terminalFill);
		theme.terminalStroke = RailroadStyleOptions.colorOfMermaidValueString(either("secondaryBorderColor", "lineColor"), fallback.terminalStroke);
		theme.terminalTextColor = RailroadStyleOptions.colorOfMermaidValueString(either("secondaryTextColor", "textColor"), fallback.terminalTextColor);
		theme.nonTerminalFill = RailroadStyleOptions.colorOfMermaidValueString(either("mainBkg", "background"), fallback.nonTerminalFill);
		theme.nonTerminalStroke = RailroadStyleOptions.colorOfMermaidValueString(either("primaryBorderColor", "lineColor"), fallback.nonTerminalStroke);
		theme.nonTerminalTextColor = RailroadStyleOptions.colorOfMermaidValueString(either("primaryTextColor", "textColor"), fallback.nonTerminalTextColor);
		theme.lineColor = RailroadStyleOptions.colorOfMermaidValueString(themeFn("lineColor"), fallback.lineColor);
		theme.markerFill = RailroadStyleOptions.colorOfMermaidValueString(themeFn("lineColor"), fallback.markerFill);
		theme.specialFill = RailroadStyleOptions.colorOfMermaidValueString(either("tertiaryColor", "secondaryColor"), fallback.specialFill);
		theme.specialStroke = RailroadStyleOptions.colorOfMermaidValueString(either("tertiaryBorderColor", "secondaryBorderColor"), fallback.specialStroke);
		theme.ruleNameColor = RailroadStyleOptions.colorOfMermaidValueString(either("titleColor", "textColor"), fallback.ruleNameColor);
		RailroadDiagramConfig railroad = config.railroad;
		RailroadStyleOptions t14103_new = RailroadStyleOptions();
		t14103_new.padding = RailroadStyleOptions.numberOf(railroad.padding, theme.padding);
		t14103_new.verticalSeparation = RailroadStyleOptions.numberOf(railroad.verticalSeparation, theme.verticalSeparation);
		t14103_new.horizontalSeparation = RailroadStyleOptions.numberOf(railroad.horizontalSeparation, theme.horizontalSeparation);
		t14103_new.arcRadius = RailroadStyleOptions.numberOf(railroad.arcRadius, theme.arcRadius);
		t14103_new.fontSize = RailroadStyleOptions.numberOf(railroad.fontSize, theme.fontSize);
		t14103_new.fontFamily = RailroadStyleOptions.fontFamilyOfStringString(railroad.fontFamily, theme.fontFamily);
		t14103_new.terminalFill = RailroadStyleOptions.colorOfStringString(railroad.terminalFill, theme.terminalFill);
		t14103_new.terminalStroke = RailroadStyleOptions.colorOfStringString(railroad.terminalStroke, theme.terminalStroke);
		t14103_new.terminalTextColor = RailroadStyleOptions.colorOfStringString(railroad.terminalTextColor, theme.terminalTextColor);
		t14103_new.nonTerminalFill = RailroadStyleOptions.colorOfStringString(railroad.nonTerminalFill, theme.nonTerminalFill);
		t14103_new.nonTerminalStroke = RailroadStyleOptions.colorOfStringString(railroad.nonTerminalStroke, theme.nonTerminalStroke);
		t14103_new.nonTerminalTextColor = RailroadStyleOptions.colorOfStringString(railroad.nonTerminalTextColor, theme.nonTerminalTextColor);
		t14103_new.lineColor = RailroadStyleOptions.colorOfStringString(railroad.lineColor, theme.lineColor);
		t14103_new.strokeWidth = RailroadStyleOptions.numberOf(railroad.strokeWidth, theme.strokeWidth);
		t14103_new.markerFill = RailroadStyleOptions.colorOfStringString(railroad.markerFill, theme.markerFill);
		t14103_new.specialFill = RailroadStyleOptions.colorOfStringString(railroad.specialFill, theme.specialFill);
		t14103_new.specialStroke = RailroadStyleOptions.colorOfStringString(railroad.specialStroke, theme.specialStroke);
		t14103_new.ruleNameColor = RailroadStyleOptions.colorOfStringString(railroad.ruleNameColor, theme.ruleNameColor);
		t14103_new.markerRadius = RailroadStyleOptions.numberOf(railroad.markerRadius, theme.markerRadius);
		return t14103_new;
	}

	static double numberOf(double? value, double fallback) {
		return (((value != null) && value!.isFinite) && (value! >= 0.0)) ? value! : fallback;
	}

	static double? themeFontSize(MermaidValue? value) {
		double number = ((value != null) && (value!.kind == 2)) ? value!.number : (((value != null) && (value!.kind == 3)) ? RailroadStyleOptions.parseFloat(value!.string) : double.nan);
		return (number.isFinite && (number > 0.0)) ? number : null;
	}

	static double parseFloat(String text) {
		Uint16List t14106_a = chars(text);
		int t14107_p = CharSpan.trimStartCharSpan(t14106_a, 0, text.length);
		int t14108_o = t14107_p ~/ 67108864;
		int t14109_n = t14107_p % 67108864;
		Uint16List span_a = t14106_a;
		int span_o = t14108_o;
		int span_n = t14109_n;
		int end = 0;
		int t14110_p = 0;
		if ((end < span_n) && (((t14110_p = span_a[span_o + end]) == 43) || (t14110_p == 45))) {
			end++;
		}
		int digits = 0;
		while ((end < span_n) && CharIsAscii.isAsciiDigit(span_a[span_o + end])) {
			end++;
			digits++;
		}
		if ((end < span_n) && (span_a[span_o + end] == 46)) {
			end++;
			while ((end < span_n) && CharIsAscii.isAsciiDigit(span_a[span_o + end])) {
				end++;
				digits++;
			}
		}
		if (digits == 0) {
			return double.nan;
		}
		int t14111_p = 0;
		if ((end < span_n) && (((t14111_p = span_a[span_o + end]) == 101) || (t14111_p == 69))) {
			int exponent = end + 1;
			int t14112_p = 0;
			if ((exponent < span_n) && (((t14112_p = span_a[span_o + exponent]) == 43) || (t14112_p == 45))) {
				exponent++;
			}
			if ((exponent < span_n) && CharIsAscii.isAsciiDigit(span_a[span_o + exponent])) {
				end = exponent;
				while ((end < span_n) && CharIsAscii.isAsciiDigit(span_a[span_o + end])) {
					end++;
				}
			}
		}
		return doubleParseSpan(span_a, span_o, end, 167);
	}

	static String fontFamilyOfMermaidValueString(MermaidValue? value, String fallback) {
		return ((value != null) && (value!.kind == 3)) ? RailroadStyleOptions.fontFamilyOfStringString(value!.string, fallback) : fallback;
	}

	static String fontFamilyOfStringString(String? value, String fallback) {
		if (value == null) {
			return fallback;
		}
		String trimmed = StringTrim.trimString(value!);
		if (trimmed.length == 0) {
			return fallback;
		}
		String t14114_l = trimmed;
		int t14115_n = t14114_l.length;
		for (int t14116_i = 0; t14116_i < t14115_n; t14116_i++) {
			int c = t14114_l.codeUnitAt(t14116_i);
			{
				if (!(CharIsAscii.isAsciiLetterOrDigit(c) || (((((((c == 95) || (c == 32)) || (c == 34)) || (c == 39)) || (c == 44)) || (c == 46)) || (c == 45)))) {
					return fallback;
				}
			}
		}
		return trimmed;
	}

	static String colorOfMermaidValueString(MermaidValue? value, String fallback) {
		return ((value != null) && (value!.kind == 3)) ? RailroadStyleOptions.colorOfStringString(value!.string, fallback) : fallback;
	}

	static String colorOfStringString(String? value, String fallback) {
		if (value == null) {
			return fallback;
		}
		String trimmed = StringTrim.trimString(value!);
		return RailroadStyleOptions.isColor(trimmed) ? trimmed : fallback;
	}

	static bool isColor(String text) {
		if ((text.length > 1) && (text.codeUnitAt(0) == 35)) {
			Uint16List hex_a = chars(text);
			int hex_o = 1;
			int hex_n = text.length - 1;
			int t14118_p;
			return (((((t14118_p = hex_n) == 3) || (t14118_p == 4)) || (t14118_p == 6)) || (t14118_p == 8)) && (!CharSpan.containsAnyExceptCharSpanCharSpan(hex_a, hex_o, hex_n, chars("0123456789abcdefABCDEF"), 0, 22));
		}
		int open = text.indexOf(String.fromCharCode(40));
		if (open > 0) {
			if ((text.codeUnitAt(text.length - 1) != 41) || ((open + 2) > (text.length - 1))) {
				return false;
			}
			Uint16List name_a = chars(text);
			int name_o = 0;
			int name_n = open;
			if (!((((((((CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("rgb"), 0, 3) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("rgba"), 0, 4)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("hsl"), 0, 3)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("hsla"), 0, 4)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("hwb"), 0, 3)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("lab"), 0, 3)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("lch"), 0, 3)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("oklab"), 0, 5)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("oklch"), 0, 5))) {
				return false;
			}
			Uint16List t14119_a = chars(text);
			int t14120_o = open + 1;
			int t14121_n = (text.length - open) - 2;
			for (int t14122_i = 0; t14122_i < t14121_n; t14122_i++) {
				int c = t14119_a[t14120_o + t14122_i];
				{
					if (!((CharIsAscii.isAsciiDigit(c) || PreambleParser.isSpace(c)) || ((((((c == 37) || (c == 43)) || (c == 44)) || (c == 46)) || (c == 47)) || (c == 45)))) {
						return false;
					}
				}
			}
			return true;
		}
		return (text.length > 0) && RailroadStyleOptions.isLetters(text);
	}

	static bool isLetters(String text) {
		String t14123_l = text;
		int t14124_n = t14123_l.length;
		for (int t14125_i = 0; t14125_i < t14124_n; t14125_i++) {
			int c = t14123_l.codeUnitAt(t14125_i);
			{
				if (!CharIsAscii.isAsciiLetter(c)) {
					return false;
				}
			}
		}
		return true;
	}
}
