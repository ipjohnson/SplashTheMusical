// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class IshikawaLayoutStep {
	static const double FontSizeDefault = 14.0;
	static const double SpineBaseLength = 250.0;
	static const double BoneStub = 30.0;
	static const double BoneBase = 60.0;
	static const double BonePerChild = 5.0;
	static const double HeadFontSize = 14.0;
	static const int HeadFontWeight = 600;
	static const double EmptyWidth = 784.0;
	static const double EmptyHeight = 150.0;
	static const double Angle = 1.43116998663535;
	static final double CosA = JsMath.cos(IshikawaLayoutStep.Angle);
	static final double SinA = JsMath.sin(IshikawaLayoutStep.Angle);

	static IshikawaLayout run(IshikawaDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		IshikawaNode? root = null;
		return ((root = document.root) != null) ? (IshikawaLayoutStepStep(context)).run(root!) : (IshikawaLayout(784.0, 150.0));
	}

	static IshikawaBox box(IshikawaText text, ITextMeasurer measurer, double scale) {
		FontSpec font = text.font;
		TextMetrics metrics = measurer.measure(chars("x"), 0, 1, font);
		double ascent = ((metrics.ascent * scale) + 0.5).floorToDouble() / scale;
		double descent = ((metrics.descent * scale) + 0.5).floorToDouble() / scale;
		String? t12526_s;
		double shift = ((t12526_s = text.baseline) == "middle") ? (((metrics.xHeight > 0.0) ? metrics.xHeight : (font.size / 2.0)) / 2.0) : ((t12526_s == "hanging") ? (0.8 * ascent) : 0.0);
		IshikawaBox? box = null;
		for (int i = 0; i < text.measured.length; i++) {
			String line = IshikawaLayoutStep.collapsed(text.measured[i], i == 0, i == (text.measured.length - 1));
			if (line.length == 0) {
				continue;
			}
			double width = measurer.measure(chars(line), 0, line.length, font).width;
			String t12527_s;
			double left = ((t12527_s = text.boxAnchor) == "middle") ? (text.x - (width / 2.0)) : ((t12527_s == "end") ? (text.x - width) : text.x);
			IshikawaBox lineBox = IshikawaBox.ofDoubleDoubleDoubleDouble(left, ((text.y + ((i.toDouble()) * text.lineHeight)) + shift) - ascent, width, ascent + descent);
			IshikawaBox? t12528_p;
			box = ((t12528_p = box) != null) ? t12528_p!.union(lineBox) : lineBox;
		}
		return box ?? (IshikawaBox.ofDoubleDoubleDoubleDouble(text.x, text.y, 0.0, 0.0));
	}

	static String collapsed(String line, bool first, bool last) {
		if (!CharSpan.containsAnyCharSpanCharSpan(chars(line), 0, line.length, chars(" \t\n\r"), 0, 4)) {
			return line;
		}
		int t12529_b = line.length;
		StringBuffer output = StringBuffer();
		String t12530_l = line;
		int t12531_n = t12530_l.length;
		for (int t12532_i = 0; t12532_i < t12531_n; t12532_i++) {
			int c = t12530_l.codeUnitAt(t12532_i);
			{
				bool space = (((c == 32) || (c == 9)) || (c == 10)) || (c == 13);
				if (!space) {
					(output..writeCharCode(c));
				} else if (((output.length > 0) || (!first)) && ((output.length == 0) || (output.toString().codeUnitAt(output.length - 1) != 32))) {
					(output..writeCharCode(32));
				}
			}
		}
		if ((last && (output.length > 0)) && (output.toString().codeUnitAt(output.length - 1) == 32)) {
			StringBuilderMembers.setLength(output, output.length - 1);
		}
		return output.toString();
	}

	static (int, int) sideStats(List<IshikawaNode> causes, int first) {
		int total = 0;
		int max = 0;
		for (int i = first; i < causes.length; i += 2) {
			int descendants = IshikawaLayoutStep.descendants(causes[i]);
			total += descendants;
			max = math.max(max, descendants);
		}
		return (total, max);
	}

	static int descendants(IshikawaNode node) {
		int count = 0;
		Stack<IshikawaNode> stack_ = Stack<IshikawaNode>();
		stack_.push(node);
		List<IshikawaNode?> next = List<IshikawaNode?>.filled(1, null);
		while (stack_.tryPop(next, null)) {
			List<IshikawaNode> t12533_l = next[0]!.children;
			int t12534_n = t12533_l.length;
			for (int t12535_i = 0; t12535_i < t12534_n; t12535_i++) {
				IshikawaNode child = t12533_l[t12535_i];
				{
					count++;
					stack_.push(child);
				}
			}
		}
		return count;
	}

	static double lerp(double a, double b, double t) {
		return a + ((b - a) * t);
	}

	static String dbText(String text) {
		if (!text.contains(String.fromCharCode(35))) {
			return FlowchartLabels.sanitizedString(text);
		}
		int t12536_b = text.length + 8;
		StringBuffer output = StringBuffer();
		int i = 0;
		while (i < text.length) {
			int end = i + 1;
			if (text.codeUnitAt(i) == 35) {
				while ((end < text.length) && FlowchartText.isWordChar(text.codeUnitAt(end))) {
					end++;
				}
			}
			if ((((text.codeUnitAt(i) == 35) && (end > (i + 1))) && (end < text.length)) && (text.codeUnitAt(end) == 59)) {
				Uint16List inner_a = chars(text);
				int inner_o = i + 1;
				int inner_n = (end - i) - 1;
				(((((output..write((CharSpan.containsAnyExceptInRange(inner_a, inner_o, inner_n, 48, 57) ? "\ufb02\u00b0" : "\ufb02\u00b0\u00b0") ?? "")))..write((String.fromCharCodes(inner_a, inner_o, inner_o + inner_n)) ?? "")))..write("\u00b6\u00df" ?? ""));
				i = end + 1;
			} else {
				(output..writeCharCode(text.codeUnitAt(i)));
				i++;
			}
		}
		return FlowchartLabels.sanitizedString(output.toString());
	}

	static String shown(String text) {
		int at = text.indexOf(String.fromCharCode(64258));
		if (at < 0) {
			return text;
		}
		int t12537_b = text.length;
		StringBuffer output = StringBuffer();
		int i = 0;
		while (at >= 0) {
			int start = at + 1;
			int end = text.indexOf("\u00b6\u00df", start);
			if (((start < text.length) && (text.codeUnitAt(start) == 176)) && (end > start)) {
				Uint16List t12538_a = chars(text);
				int t12539_p = CharSpan.trimStartCharSpanChar(t12538_a, start, end - start, 176);
				int t12540_o = t12539_p ~/ 67108864;
				int t12541_n = t12539_p % 67108864;
				Uint16List inner_a = t12538_a;
				int inner_o = t12540_o;
				int inner_n = t12541_n;
				StringBuilderMembers.append(output, text, i, at - i);
				Uint16List t12542_a = chars("#${String.fromCharCodes(inner_a, inner_o, inner_o + inner_n)};");
				(output..write(EntityCodes.decodeCharSpan(t12542_a, 0, t12542_a.length) ?? ""));
				i = end + 2;
			}
			at = text.indexOf(String.fromCharCode(64258), math.max(i, at + 1));
		}
		return StringBuilderMembers.append(output, text, i, text.length - i).toString();
	}

	static String wrap(String text, double maxChars) {
		if ((text.length.toDouble()) <= maxChars) {
			return text;
		}
		List<StringBuffer> lines = <StringBuffer>[];
		List<String> t12543_l = IshikawaLayoutStep.jsSpaceSplit(text);
		int t12544_n = t12543_l.length;
		for (int t12545_i = 0; t12545_i < t12544_n; t12545_i++) {
			String word = t12543_l[t12545_i];
			{
				if ((lines.length > 0) && ((((lines[lines.length - 1].length + 1) + word.length).toDouble()) <= maxChars)) {
					((lines[lines.length - 1]..writeCharCode(32))..write(word ?? ""));
				} else {
					lines.add(StringBuffer(word ?? ""));
				}
			}
		}
		return StringJoin.joinBuilders(10, lines);
	}

	static List<String> jsSpaceSplit(String text) {
		List<String> words = <String>[];
		int start = 0;
		int i = 0;
		while (i < text.length) {
			if (!IshikawaLayoutStep.isJsSpace(text.codeUnitAt(i))) {
				i++;
				continue;
			}
			words.add(text.substring(start, i));
			while ((i < text.length) && IshikawaLayoutStep.isJsSpace(text.codeUnitAt(i))) {
				i++;
			}
			start = i;
		}
		words.add(text.substring(start, text.length));
		return words;
	}

	static bool isJsSpace(int c) {
		return (c == 65279) || ((c != 133) && CharIsWhiteSpace.isWhiteSpace(c));
	}

	static List<String> splitLines(String text) {
		List<String> lines = <String>[];
		int start = 0;
		int i = 0;
		while (i < text.length) {
			int end = (text.codeUnitAt(i) == 10) ? (i + 1) : IshikawaLayoutStep.breakEnd(text, i);
			if (end < 0) {
				i++;
				continue;
			}
			lines.add(text.substring(start, i));
			start = i = end;
		}
		lines.add(text.substring(start, text.length));
		return lines;
	}

	static int breakEnd(String text, int at) {
		if (!CharSpan.startsWithCharSpanCharSpan(chars(text), at, text.length - at, chars("<br"), 0, 3)) {
			return -1;
		}
		int i = at + 3;
		while ((i < text.length) && IshikawaLayoutStep.isJsSpace(text.codeUnitAt(i))) {
			i++;
		}
		if ((i < text.length) && (text.codeUnitAt(i) == 47)) {
			i++;
		}
		return ((i < text.length) && (text.codeUnitAt(i) == 62)) ? (i + 1) : (-1);
	}

	static String fontFamily(MermaidConfig config) {
		return StringTrim.trimEndStringChar(IshikawaLayoutStep.themeString(config, "fontFamily") ?? (config.fontFamily ?? ""), 59);
	}

	static double labelFontSize(MermaidConfig config) {
		Uint16List t12546_a = chars(IshikawaLayoutStep.themeString(config, "fontSize") ?? "");
		int t12547_p = CharSpan.trimCharSpan(t12546_a, 0, t12546_a.length);
		int t12548_o = t12547_p ~/ 67108864;
		int t12549_n = t12547_p % 67108864;
		Uint16List text_a = t12546_a;
		int text_o = t12548_o;
		int text_n = t12549_n;
		Float64List pixels = Float64List(1);
		return (CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("px"), 0, 2) && (doubleTryParseSpan(text_a, text_o, text_n - 2, 32, pixels))) ? pixels[0] : 16.0;
	}

	static String? themeString(MermaidConfig config, String name) {
		MermaidValue? variables = null;
		MermaidValue? value = null;
		return ((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (((value = variables!.getItem(name)) != null) && (value!.kind == 3))) ? value!.string : null;
	}
}
