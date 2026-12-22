// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GitLayoutStep {
	static const double LayoutOffset = 10.0;
	static const double CommitStep = 40.0;
	static const double Px = 4.0;
	static const double Py = 2.0;
	static const int ThemeColorLimit = 8;
	static const double ReduxBranchLabelPaddingY = 12.0;
	static const double DefaultPos = 30.0;
	static const String DefaultFamily = "\"trebuchet ms\", verdana, arial, sans-serif";
	static final Uint16List JsSpaces = Uint16List.fromList([32, 9, 10, 11, 12, 13, 160, 5760, 8192, 8193, 8194, 8195, 8196, 8197, 8198, 8199, 8200, 8201, 8202, 8232, 8233, 8239, 8287, 12288, 65279]);

	static GitLayout run(GitDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return (GitLayoutStepStep(document, context)).run();
	}

	static bool isRedux(String? theme) {
		return (((theme == "redux") || (theme == "redux-dark")) || (theme == "redux-color")) || (theme == "redux-dark-color");
	}

	static bool isColorTheme(String? theme) {
		return (theme == "redux-color") || (theme == "redux-dark-color");
	}

	static bool isDark(String? theme) {
		return (((theme == "dark") || (theme == "redux-dark")) || (theme == "redux-dark-color")) || (theme == "neo-dark");
	}

	static double colorIndex(double raw, double limit, bool avoidDefault) {
		return (avoidDefault && (raw > 0.0)) ? (((raw - 1.0).remainder(limit - 1.0)) + 1.0) : (raw.remainder(limit));
	}

	static double themeNumber(MermaidValue? value) {
		Float64List parsed = Float64List(1);
		MermaidValue? number = null;
		MermaidValue? text = null;
		MermaidValue? text_2 = null;
		MermaidValue? flag = null;
		return (((number = value) != null) && (number!.kind == 2)) ? number!.number : (((((text = value) != null) && (text!.kind == 3)) && (StringTrim.trimString(text!.string).length == 0)) ? 0.0 : (((((text_2 = value) != null) && (text_2!.kind == 3)) && (doubleTryParse(StringTrim.trimString(text_2!.string), 167, parsed))) ? parsed[0] : ((((flag = value) != null) && (flag!.kind == 1)) ? ((flag!.boolean_ ? 1 : 0).toDouble()) : (((value != null) && (value!.kind == 0)) ? 0.0 : double.nan))));
	}

	static MermaidValue? themeValue(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return ((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) ? value[0]! : null;
	}

	static String? themeString(MermaidConfig config, String name) {
		MermaidValue? themed = GitLayoutStep.themeValue(config, name);
		MermaidValue? value = null;
		MermaidValue? value_2 = null;
		return (((value = themed) != null) && (value!.kind == 3)) ? value!.string : ((((value_2 = themed) != null) && (value_2!.kind == 2)) ? JsNumber.toString_(value_2!.number) : null);
	}

	static bool neoColors(String? theme) {
		return GitLayoutStep.isRedux(theme) || ((theme == "neo") || (theme == "neo-dark"));
	}

	static List<String> rows(String text) {
		List<String> rows = <String>[];
		int start = 0;
		int i = 0;
		while (i < text.length) {
			int length = GitLayoutStep.breakAt(text, i);
			if (length == 0) {
				i++;
				continue;
			}
			rows.add(StringTrim.trimStringCharArray(text.substring(start, i), GitLayoutStep.JsSpaces));
			start = i += length;
		}
		rows.add(StringTrim.trimStringCharArray(text.substring(start, text.length), GitLayoutStep.JsSpaces));
		return rows;
	}

	static int breakAt(String text, int i) {
		if (text.codeUnitAt(i) == 10) {
			return 1;
		}
		if (((text.codeUnitAt(i) == 92) && ((i + 1) < text.length)) && (text.codeUnitAt(i + 1) == 110)) {
			return 2;
		}
		if (((text.codeUnitAt(i) != 60) || ((i + 3) >= text.length)) || (!CharSpan.sequenceEqualIgnoreCase(chars(text), i + 1, 2, chars("br"), 0, 2))) {
			return 0;
		}
		int j = i + 3;
		while ((j < text.length) && (ArrayIndexOf.indexOfCharArrayChar(GitLayoutStep.JsSpaces, text.codeUnitAt(j)) >= 0)) {
			j++;
		}
		if ((j < text.length) && (text.codeUnitAt(j) == 47)) {
			j++;
		}
		return ((j < text.length) && (text.codeUnitAt(j) == 62)) ? ((j + 1) - i) : 0;
	}

	static String collapsed(String text) {
		if (CharSpan.indexOfAnyCharSpanCharSpan(chars(text), 0, text.length, chars(" \t\n\r"), 0, 4) < 0) {
			return text;
		}
		return StringJoin.joinCharStringArray(32, StringSplit.splitStringCharArrayBoolBool(text, Uint16List.fromList([32, 9, 10, 13]), true, false));
	}

	static String shownString(String text) {
		return (text.length == 0) ? text : EntityCodes.decodeCharSpan(chars(text), 0, text.length);
	}

	static List<String?> shownList(List<String> rows) {
		List<String?> shown = List<String?>.filled(rows.length, null);
		for (int i = 0; i < shown.length; i++) {
			shown[i] = GitLayoutStep.shownString(rows[i]);
		}
		return shown;
	}

	static double? cssPixels(String? text) {
		if (text == null) {
			return null;
		}
		Uint16List t12204_a = chars(text!);
		int t12205_p = CharSpan.trimCharSpan(t12204_a, 0, text!.length);
		int t12206_o = t12205_p ~/ 67108864;
		int t12207_n = t12205_p % 67108864;
		Uint16List span_a = t12204_a;
		int span_o = t12206_o;
		int span_n = t12207_n;
		if (CharSpan.endsWithCharSpanCharSpan(span_a, span_o, span_n, chars("px"), 0, 2)) {
			int t12208_o = span_o;
			int t12209_n = span_n - 2;
			span_a = span_a;
			span_o = t12208_o;
			span_n = t12209_n;
		}
		Float64List value = Float64List(1);
		return (doubleTryParseSpan(span_a, span_o, span_n, 32, value)) ? value[0] : null;
	}

	static int fontWeight(MermaidValue? value) {
		Int32List weight = Int32List(1);
		MermaidValue? number = null;
		MermaidValue? text = null;
		MermaidValue? text_2 = null;
		double t12211_p;
		int t12214_p;
		return ((((number = value) != null) && (number!.kind == 2)) && (((t12211_p = number!.number) >= 1.0) && (t12211_p <= 1000.0))) ? (number!.number.toInt()) : (((((text = value) != null) && (text!.kind == 3)) && (StringTrim.trimString(text!.string) == "bold")) ? 700 : (((((text_2 = value) != null) && (text_2!.kind == 3)) && (IntParse.tryParseStringIntOutInt(StringTrim.trimString(text_2!.string), 0, weight) && (((t12214_p = weight[0]) >= 1) && (t12214_p <= 1000)))) ? weight[0] : 400));
	}
}
