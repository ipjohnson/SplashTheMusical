// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TimelineLayoutStep {
	static const String TaskObjectText = "[object Object]";
	static const String DefaultFamily = "\"trebuchet ms\", verdana, arial, sans-serif";

	static TimelineLayout run(TimelineDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return (TimelineLayoutStepStep(document, context)).run();
	}

	static int fontWeight(MermaidValue? value) {
		Int32List weight = Int32List(1);
		MermaidValue? number = null;
		MermaidValue? text = null;
		MermaidValue? text_2 = null;
		double t15756_p;
		int t15759_p;
		return ((((number = value) != null) && (number!.kind == 2)) && (((t15756_p = number!.number) >= 1.0) && (t15756_p <= 1000.0))) ? (number!.number.toInt()) : (((((text = value) != null) && (text!.kind == 3)) && (StringTrim.trimString(text!.string) == "bold")) ? 700 : (((((text_2 = value) != null) && (text_2!.kind == 3)) && (IntParse.tryParseStringIntOutInt(StringTrim.trimString(text_2!.string), 0, weight) && (((t15759_p = weight[0]) >= 1) && (t15759_p <= 1000)))) ? weight[0] : 400));
	}

	static MermaidValue? themeValue(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return ((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) ? value[0]! : null;
	}

	static String? themeString(MermaidConfig config, String name) {
		MermaidValue? themed = TimelineLayoutStep.themeValue(config, name);
		MermaidValue? value = null;
		MermaidValue? value_2 = null;
		return (((value = themed) != null) && (value!.kind == 3)) ? value!.string : ((((value_2 = themed) != null) && (value_2!.kind == 2)) ? JsNumber.toString_(value_2!.number) : null);
	}

	static double? parseFontSize(String? text) {
		if (text == null) {
			return null;
		}
		Uint16List t15764_a = chars(text!);
		int t15765_p = CharSpan.trimCharSpan(t15764_a, 0, text!.length);
		int t15766_o = t15765_p ~/ 67108864;
		int t15767_n = t15765_p % 67108864;
		Uint16List span_a = t15764_a;
		int span_o = t15766_o;
		int span_n = t15767_n;
		int end = 0;
		while ((end < span_n) && (CharIsAscii.isAsciiDigit(span_a[span_o + end]) || (span_a[span_o + end] == 46))) {
			end++;
		}
		Float64List value = Float64List(1);
		return ((end > 0) && (doubleTryParseSpan(span_a, span_o, end, 167, value))) ? value[0] : null;
	}
}
