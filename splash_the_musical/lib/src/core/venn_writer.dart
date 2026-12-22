// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class VennWriter {

	static void write(VennDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		if ((document.accessibilityTitle != null) || (document.accessibilityDescription != null)) {
			throw ArgumentError("ArgumentException: venn.jison has no accTitle or accDescr statement.");
		}
		StringBuffer body = StringBuffer();
		(body..write("venn-beta\n" ?? ""));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			(((((((body..write("    " ?? "")))..write("title " ?? "")))..write(title! ?? "")))..writeCharCode(10));
		}
		int next = 0;
		List<VennSubset> t17360_l = document.subsets;
		int t17361_n = t17360_l.length;
		for (int t17362_i = 0; t17362_i < t17361_n; t17362_i++) {
			VennSubset subset = t17360_l[t17362_i];
			{
				(((body..write("    " ?? "")))..write(((subset.sets.length == 1) ? "set " : "union ") ?? ""));
				VennWriter.writeIds(body, subset.sets);
				VennWriter.writeLabel(body, subset.label);
				double? t17363_p;
				if ((t17363_p = subset.size) != null) {
					(body..writeCharCode(58));
					VennWriter.writeNumber(body, t17363_p!);
				}
				(body..writeCharCode(10));
				while ((next < document.texts.length) && VennWriter.sameIds(document.texts[next].sets, subset.sets)) {
					VennText text = document.texts[next++];
					(((((body..write("    " ?? "")))..write("    " ?? "")))..write("text " ?? ""));
					VennWriter.writeTextTail(body, text);
				}
			}
		}
		for (; next < document.texts.length; next++) {
			VennText text = document.texts[next];
			(body..write("text " ?? ""));
			VennWriter.writeIds(body, text.sets);
			(body..writeCharCode(32));
			VennWriter.writeTextTail(body, text);
		}
		List<VennStyle> t17364_l = document.styles;
		int t17365_n = t17364_l.length;
		for (int t17366_i = 0; t17366_i < t17365_n; t17366_i++) {
			VennStyle style = t17364_l[t17366_i];
			{
				(((body..write("    " ?? "")))..write("style " ?? ""));
				VennWriter.writeIds(body, style.targets);
				for (int i = 0; i < style.properties.length; i++) {
					VennStyleProperty property = style.properties[i];
					(((((body..write(((i == 0) ? " " : ", ") ?? "")))..write(property.name ?? "")))..writeCharCode(58));
					VennWriter.writeValue(body, property.value);
				}
				(body..writeCharCode(10));
			}
		}
		String written = body.toString();
		VennWriter.check(document, written);
		(output..write(written ?? ""));
	}

	static void writeTextTail(StringBuffer output, VennText text) {
		VennWriter.writeWord(output, text.id);
		VennWriter.writeLabel(output, text.label);
		(output..writeCharCode(10));
	}

	static void writeIds(StringBuffer output, List<String> ids) {
		for (int i = 0; i < ids.length; i++) {
			if (i > 0) {
				(output..write(", " ?? ""));
			}
			VennWriter.writeWord(output, ids[i]);
		}
	}

	static void writeWord(StringBuffer output, String word) {
		if (VennWriter.isToken(word, true)) {
			(output..write(word ?? ""));
		} else {
			((((output..writeCharCode(34))..write(word ?? "")))..writeCharCode(34));
		}
	}

	static void writeLabel(StringBuffer output, String? label) {
		if (label != null) {
			(((((output..write("[\"" ?? "")))..write(((label!.length == 0) ? " " : label!) ?? "")))..write("\"]" ?? ""));
		}
	}

	static void writeValue(StringBuffer output, String value) {
		bool words = (value.length > 0) && (VennWriter.isToken(value, false) || VennWriter.eachWordIsToken(value));
		if (words) {
			(output..write(value ?? ""));
		} else {
			((((output..writeCharCode(34))..write(value ?? "")))..writeCharCode(34));
		}
	}

	static bool eachWordIsToken(String value) {
		List<String?> t17367_a = value.split(String.fromCharCode(32));
		int t17368_o = 0;
		int t17369_n = t17367_a.length;
		for (int t17370_i = 0; t17370_i < t17369_n; t17370_i++) {
			String word = t17367_a[t17368_o + t17370_i]!;
			{
				if (!VennWriter.isToken(word, false)) {
					return false;
				}
			}
		}
		return true;
	}

	static bool isToken(String word, bool identifierOnly) {
		if (((word.length == 0) || (VennLexer.keyword(chars(word), 0, word.length, "title") > 0)) || CharSpan.startsWithCharSpanCharSpan(chars(word), 1, word.length - 1, chars("%%"), 0, 2)) {
			return false;
		}
		(int, int) t17371_t = VennLexer.match(chars(word), 0, word.length);
		int kind = t17371_t.$1;
		int length = t17371_t.$2;
		VennToken token = VennToken.ofVennTokenKindIntInt(kind, 0, length);
		return (length == word.length) && (identifierOnly ? (kind == 15) : token.isValueToken);
	}

	static void writeNumber(StringBuffer output, double value) {
		if (value.isNaN) {
			throw ArgumentError("ArgumentException: A venn subset's size is NaN, which no number reads as.");
		}
		if (DoubleTests.isNegative(value)) {
			(output..writeCharCode(45));
			value = -value;
		}
		PieWriter.writeNumber(output, value);
	}

	static void check(VennDocument document, String text) {
		DiagramParseContext context = DiagramParseContext.ofStringIntResourceLimitsListCancellationToken("venn", 0, ResourceLimits.unlimited, <MermaidDiagnostic>[], CancellationToken());
		VennDocument? read = VennParser.parse(chars(text), 0, text.length, context);
		if (read == null) {
			String error = (context.diagnostics.length > 0) ? context.diagnostics[0].message : "";
			throw ArgumentError("ArgumentException");
		}
		String? difference = null;
		if ((difference = VennWriter.difference(document, read!)) != null) {
			throw ArgumentError("ArgumentException");
		}
	}

	static String? difference(VennDocument document, VennDocument read) {
		if (!VennWriter.same(document.diagramTitle, read.diagramTitle)) {
			return "the title ${document.diagramTitle ?? ""} reads as ${read.diagramTitle ?? ""}";
		}
		if (((document.subsets.length != read.subsets.length) || (document.texts.length != read.texts.length)) || (document.styles.length != read.styles.length)) {
			return "a statement reads as another number of statements";
		}
		for (int i = 0; i < document.subsets.length; i++) {
			VennSubset? a = document.subsets[i];
			VennSubset? b = read.subsets[i];
			double? t17373_p = null;
			if ((((!VennWriter.sameIds(a!.sets, b!.sets)) || (!VennWriter.same(a!.label, b!.label))) || ((a!.size != null) != (b!.size != null))) || (((t17373_p = a!.size) != null) && (doubleToInt64Bits(t17373_p!) != doubleToInt64Bits(b!.size!)))) {
				return "subset ${i + 1} reads as another";
			}
		}
		for (int i = 0; i < document.texts.length; i++) {
			VennText? a = document.texts[i];
			VennText? b = read.texts[i];
			if (((!VennWriter.sameIds(a!.sets, b!.sets)) || (!VennWriter.same(a!.id, b!.id))) || (!VennWriter.same(a!.label, b!.label))) {
				return "text ${i + 1} reads as another";
			}
		}
		for (int i = 0; i < document.styles.length; i++) {
			VennStyle? a = document.styles[i];
			VennStyle? b = read.styles[i];
			if ((!VennWriter.sameIds(a!.targets, b!.targets)) || (!VennWriter.sameProperties(a!.properties, b!.properties))) {
				return "style ${i + 1} reads as another";
			}
		}
		return null;
	}

	static bool sameProperties(List<VennStyleProperty> a, List<VennStyleProperty> b) {
		if (a.length != b.length) {
			return false;
		}
		for (int i = 0; i < a.length; i++) {
			if ((!VennWriter.same(a[i].name, b[i].name)) || (!VennWriter.same(a[i].value, b[i].value))) {
				return false;
			}
		}
		return true;
	}

	static bool sameIds(List<String> a, List<String> b) {
		if (a.length != b.length) {
			return false;
		}
		for (int i = 0; i < a.length; i++) {
			if (!VennWriter.same(a[i], b[i])) {
				return false;
			}
		}
		return true;
	}

	static bool same(String? a, String? b) {
		return a == b;
	}
}
