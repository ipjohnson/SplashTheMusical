// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class JourneyLayoutStep {
	static const double LineBottom = 450.0;
	static const double FaceRadius = 15.0;

	static JourneyLayout run(JourneyDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		JourneyLayout layout = (JourneyLayoutStepStep(document, context)).run();
		layout.sections = JourneyAnimation.sections(document);
		return layout;
	}

	static FontSpec rootFont(MermaidConfig config) {
		MermaidValue? variables = config.themeVariables;
		MermaidValue? f = null;
		String family = (((f = (variables == null) ? null : variables!.getItem("fontFamily")) != null) && (f!.kind == 3)) ? f!.string : "sans-serif";
		MermaidValue? fontSize = (variables == null) ? null : variables!.getItem("fontSize");
		MermaidValue? n = null;
		MermaidValue? s = null;
		double? size = (((n = fontSize) != null) && (n!.kind == 2)) ? n!.number : ((((s = fontSize) != null) && (s!.kind == 3)) ? AttributeStyles.length(chars(s!.string), 0, s!.string.length, 16.0) : null);
		return FontSpec.ofStringDoubleIntFontStyle(family, (((size != null) && (size! > 0.0)) && (size! < double.infinity)) ? size! : 16.0, 400, 0);
	}

	static int placement(String? value) {
		return (value == "fo") ? 0 : ((value == "old") ? 2 : 1);
	}

	static String shown(String text) {
		if (!text.contains(String.fromCharCode(64258))) {
			return EntityCodes.decodeCharSpan(chars(text), 0, text.length);
		}
		Uint16List t12701_a = chars(StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(text, "\ufb02\u00b0\u00b0", "#"), "\ufb02\u00b0", "#"), "\u00b6\u00df", ";"));
		return EntityCodes.decodeCharSpan(t12701_a, 0, t12701_a.length);
	}

	static String? paint(String value) {
		return ((value.length > 0) && SvgValues.isAllowedValueStringCharSpan("fill", chars(value), 0, value.length)) ? value : null;
	}

	static String withoutLastUnit(String text) {
		String cut = text.substring(0, text.length - 1);
		return ((cut.length > 0) && CharSurrogate.isHighSurrogate(cut.codeUnitAt(cut.length - 1))) ? "${cut.substring(0, cut.length - 1)}\ufffd" : cut;
	}

	static String breaksAsSpaces(String text) {
		return StringJoin.joinCharIEnumerable(32, JourneyLayoutStep.splitBreaks(text));
	}

	static List<String> splitBreaks(String text) {
		List<String> lines = <String>[];
		int start = 0;
		int at = 0;
		while (at < text.length) {
			int length = JourneyLayoutStep.breakLength(text, at);
			if (length > 0) {
				lines.add(text.substring(start, at));
				at += length;
				start = at;
			} else {
				at++;
			}
		}
		lines.add(text.substring(start, text.length));
		return lines;
	}

	static int breakLength(String text, int at) {
		if (((((at + 3) > text.length) || (text.codeUnitAt(at) != 60)) || (InvariantCase.toLowerInvariantChar(text.codeUnitAt(at + 1)) != 98)) || (InvariantCase.toLowerInvariantChar(text.codeUnitAt(at + 2)) != 114)) {
			return 0;
		}
		int end = at + 3;
		while ((end < text.length) && PreambleParser.isSpace(text.codeUnitAt(end))) {
			end++;
		}
		if ((end < text.length) && (text.codeUnitAt(end) == 47)) {
			end++;
		}
		return ((end < text.length) && (text.codeUnitAt(end) == 62)) ? ((end + 1) - at) : 0;
	}

	static String collapse(String text) {
		int t12702_b = text.length;
		StringBuffer builder = StringBuffer();
		bool space = false;
		String t12703_l = text;
		int t12704_n = t12703_l.length;
		for (int t12705_i = 0; t12705_i < t12704_n; t12705_i++) {
			int c = t12703_l.codeUnitAt(t12705_i);
			{
				if ((((c == 32) || (c == 9)) || (c == 10)) || (c == 13)) {
					space = builder.length > 0;
					continue;
				}
				if (space) {
					(builder..writeCharCode(32));
					space = false;
				}
				(builder..writeCharCode(c));
			}
		}
		return builder.toString();
	}
}
