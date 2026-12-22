// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PreambleWriter {

	static void write(StringBuffer builder, MermaidDocument document) {
		if ((((document.title != null) || (document.displayMode != null)) || (document.frontMatterConfig != null)) || (document.frontMatterAnimation != null)) {
			(builder..write("---\n" ?? ""));
			if (document.title != null) {
				(builder..write("title: " ?? ""));
				PreambleWriter.writeString(builder, document.title!);
				(builder..writeCharCode(10));
			}
			if (document.displayMode != null) {
				(builder..write("displayMode: " ?? ""));
				PreambleWriter.writeString(builder, document.displayMode!);
				(builder..writeCharCode(10));
			}
			MermaidValue? config = null;
			if ((config = document.frontMatterConfig) != null) {
				(builder..write("config:" ?? ""));
				PreambleWriter.writeAfterKey(builder, config!, "  ");
			}
			MermaidValue? animation = null;
			if ((animation = document.frontMatterAnimation) != null) {
				(builder..write("animation:" ?? ""));
				PreambleWriter.writeAfterKey(builder, animation!, "  ");
			}
			(builder..write("---\n" ?? ""));
		}
		List<MermaidDirective> t21832_l = document.directives;
		int t21833_n = t21832_l.length;
		for (int t21834_i = 0; t21834_i < t21833_n; t21834_i++) {
			MermaidDirective directive = t21832_l[t21834_i];
			{
				PreambleWriter.writeDirective(builder, directive);
			}
		}
	}

	static void writeEntry(StringBuffer builder, String key, MermaidValue value) {
		PreambleWriter.writeKey(builder, key);
		(builder..writeCharCode(58));
		PreambleWriter.writeAfterKey(builder, value, "  ");
	}

	static void writeAnimation(StringBuffer builder, MermaidValue block) {
		(builder..write("animation:" ?? ""));
		if ((block.kind != 5) || (block.entries.length == 0)) {
			(builder..writeCharCode(32));
			PreambleWriter.writeFlow(builder, block);
			(builder..writeCharCode(10));
			return;
		}
		(builder..writeCharCode(10));
		for (final MapEntry(key: key, value: value) in block.entries.entries) {
			{
				(builder..write("  " ?? ""));
				PreambleWriter.writeKey(builder, key);
				(builder..writeCharCode(58));
				if ((value.kind != 4) || (value.items.length == 0)) {
					(builder..writeCharCode(32));
					PreambleWriter.writeFlow(builder, value);
					(builder..writeCharCode(10));
					continue;
				}
				(builder..writeCharCode(10));
				List<MermaidValue> t21835_l = value.items;
				int t21836_n = t21835_l.length;
				for (int t21837_i = 0; t21837_i < t21836_n; t21837_i++) {
					MermaidValue item = t21835_l[t21837_i];
					{
						(((((builder..write("  " ?? "")))..write("  " ?? "")))..write("- " ?? ""));
						if (((key == "tracks") && (item.kind == 5)) && (item.entries.length > 0)) {
							PreambleWriter.writeTrack(builder, item, "      ");
						} else {
							PreambleWriter.writeFlow(builder, item);
							(builder..writeCharCode(10));
						}
					}
				}
			}
		}
	}

	static void writeTrack(StringBuffer builder, MermaidValue track, String indent) {
		bool first = true;
		for (final MapEntry(key: key, value: value) in track.entries.entries) {
			{
				(builder..write((first ? "" : indent) ?? ""));
				first = false;
				PreambleWriter.writeKey(builder, key);
				(builder..writeCharCode(58));
				if ((value.kind == 4) && (value.items.length > 0)) {
					(builder..writeCharCode(10));
					List<MermaidValue> t21839_l = value.items;
					int t21840_n = t21839_l.length;
					for (int t21841_i = 0; t21841_i < t21840_n; t21841_i++) {
						MermaidValue item = t21839_l[t21841_i];
						{
							(((((builder..write(indent ?? "")))..write("  " ?? "")))..write("- " ?? ""));
							PreambleWriter.writeFlow(builder, item);
							(builder..writeCharCode(10));
						}
					}
				} else {
					(builder..writeCharCode(32));
					PreambleWriter.writeFlow(builder, value);
					(builder..writeCharCode(10));
				}
			}
		}
	}

	static void writeFlow(StringBuffer builder, MermaidValue value) {
		int t21843_s = value.kind;
		if ((t21843_s == 5) && (value.entries.length > 0)) {
			(builder..write("{ " ?? ""));
			bool first = true;
			for (final MapEntry(key: key, value: item) in value.entries.entries) {
				{
					(builder..write((first ? "" : ", ") ?? ""));
					first = false;
					PreambleWriter.writeKey(builder, key);
					(builder..write(": " ?? ""));
					PreambleWriter.writeFlow(builder, item);
				}
			}
			(builder..write(" }" ?? ""));
		} else if ((t21843_s == 4) && (value.items.length > 0)) {
			(builder..writeCharCode(91));
			for (int i = 0; i < value.items.length; i++) {
				(builder..write(((i > 0) ? ", " : "") ?? ""));
				PreambleWriter.writeFlow(builder, value.items[i]);
			}
			(builder..writeCharCode(93));
		} else {
			PreambleWriter.writeScalar(builder, value);
		}
	}

	static void writeAccessibility(StringBuffer builder, MermaidDocument document, String indent) {
		if (document.accessibilityTitle != null) {
			(((((((builder..write(indent ?? "")))..write("accTitle: " ?? "")))..write(document.accessibilityTitle! ?? "")))..writeCharCode(10));
		}
		String? description = null;
		if ((description = document.accessibilityDescription) != null) {
			if (CharSpan.indexOfAnyCharSpanCharChar(chars(description!), 0, description!.length, 13, 10) < 0) {
				(((((((builder..write(indent ?? "")))..write("accDescr: " ?? "")))..write(description! ?? "")))..writeCharCode(10));
			} else {
				((((((((((builder..write(indent ?? "")))..write("accDescr {\n" ?? "")))..write(description! ?? "")))..writeCharCode(10))..write(indent ?? "")))..write("}\n" ?? ""));
			}
		}
	}

	static void writeDirective(StringBuffer builder, MermaidDirective directive) {
		(((builder..write("%%{" ?? "")))..write(directive.type ?? ""));
		if (directive.invalidArguments != null) {
			(((builder..write(": " ?? "")))..write(directive.invalidArguments! ?? ""));
		} else {
			MermaidValue? arguments_ = null;
			if ((arguments_ = directive.arguments_) != null) {
				(builder..write(": " ?? ""));
				if ((arguments_!.kind == 3) && PreambleWriter.isWord(arguments_!.string)) {
					(builder..write(arguments_!.string ?? ""));
				} else {
					PreambleWriter.writeJson(builder, arguments_!);
				}
			}
		}
		(builder..write("}%%\n" ?? ""));
	}

	static bool isWord(String text) {
		if (text.length == 0) {
			return false;
		}
		String t21847_l = text;
		int t21848_n = t21847_l.length;
		for (int t21849_i = 0; t21849_i < t21848_n; t21849_i++) {
			int c = t21847_l.codeUnitAt(t21849_i);
			{
				if ((!CharIsAscii.isAsciiLetterOrDigit(c)) && (c != 95)) {
					return false;
				}
			}
		}
		return true;
	}

	static void writeJson(StringBuffer builder, MermaidValue value) {
		int t21850_s = value.kind;
		if (t21850_s == 0) {
			(builder..write("null" ?? ""));
		} else if (t21850_s == 1) {
			(builder..write((value.boolean_ ? "true" : "false") ?? ""));
		} else if (t21850_s == 2) {
			(builder..write((value.number.isFinite ? JsNumber.toString_(value.number) : "null") ?? ""));
		} else if (t21850_s == 3) {
			PreambleWriter.writeQuoted(builder, value.string, true);
		} else if (t21850_s == 4) {
			(builder..writeCharCode(91));
			for (int i = 0; i < value.items.length; i++) {
				(builder..write(((i > 0) ? ", " : "") ?? ""));
				PreambleWriter.writeJson(builder, value.items[i]);
			}
			(builder..writeCharCode(93));
		} else {
			(builder..writeCharCode(123));
			bool first = true;
			for (final MapEntry(key: key, value: item) in value.entries.entries) {
				{
					(builder..write((first ? "" : ", ") ?? ""));
					first = false;
					PreambleWriter.writeQuoted(builder, key, true);
					(builder..write(": " ?? ""));
					PreambleWriter.writeJson(builder, item);
				}
			}
			(builder..writeCharCode(125));
		}
	}

	static void writeAfterKey(StringBuffer builder, MermaidValue value, String indent) {
		int t21852_s = value.kind;
		if ((t21852_s == 5) && (value.entries.length > 0)) {
			(builder..writeCharCode(10));
			PreambleWriter.writeMapping(builder, value, indent, indent);
		} else if ((t21852_s == 4) && (value.items.length > 0)) {
			(builder..writeCharCode(10));
			PreambleWriter.writeSequence(builder, value, indent);
		} else {
			(builder..writeCharCode(32));
			PreambleWriter.writeScalar(builder, value);
			(builder..writeCharCode(10));
		}
	}

	static void writeMapping(StringBuffer builder, MermaidValue mapping, String firstIndent, String indent) {
		bool first = true;
		for (final MapEntry(key: key, value: value) in mapping.entries.entries) {
			{
				(builder..write((first ? firstIndent : indent) ?? ""));
				first = false;
				PreambleWriter.writeKey(builder, key);
				(builder..writeCharCode(58));
				PreambleWriter.writeAfterKey(builder, value, "${indent}  ");
			}
		}
	}

	static void writeSequence(StringBuffer builder, MermaidValue sequence, String indent) {
		List<MermaidValue> t21854_l = sequence.items;
		int t21855_n = t21854_l.length;
		for (int t21856_i = 0; t21856_i < t21855_n; t21856_i++) {
			MermaidValue item = t21854_l[t21856_i];
			{
				(((builder..write(indent ?? "")))..write("- " ?? ""));
				int t21857_s = item.kind;
				if ((t21857_s == 5) && (item.entries.length > 0)) {
					PreambleWriter.writeMapping(builder, item, "", "${indent}  ");
				} else if ((t21857_s == 4) && (item.items.length > 0)) {
					PreambleWriter.writeJson(builder, item);
					(builder..writeCharCode(10));
				} else {
					PreambleWriter.writeScalar(builder, item);
					(builder..writeCharCode(10));
				}
			}
		}
	}

	static void writeScalar(StringBuffer builder, MermaidValue value) {
		int t21858_s = value.kind;
		if (t21858_s == 0) {
			(builder..write("null" ?? ""));
		} else if (t21858_s == 1) {
			(builder..write((value.boolean_ ? "true" : "false") ?? ""));
		} else if (t21858_s == 2) {
			double number = value.number;
			(builder..write((number.isNaN ? ".nan" : ((number == double.infinity) ? ".inf" : ((number == double.negativeInfinity) ? "-.inf" : JsNumber.toString_(number)))) ?? ""));
		} else if (t21858_s == 3) {
			PreambleWriter.writeString(builder, value.string);
		} else if (t21858_s == 4) {
			(builder..write("[]" ?? ""));
		} else {
			(builder..write("{}" ?? ""));
		}
	}

	static void writeKey(StringBuffer builder, String key) {
		if (PreambleWriter.isPlainSafe(key)) {
			(builder..write(key ?? ""));
		} else {
			PreambleWriter.writeQuoted(builder, key, false);
		}
	}

	static void writeString(StringBuffer builder, String text) {
		if (PreambleWriter.isPlainSafe(text) && (YamlReader.resolvePlain(chars(text), 0, text.length).kind == 3)) {
			(builder..write(text ?? ""));
		} else {
			PreambleWriter.writeQuoted(builder, text, false);
		}
	}

	static bool isPlainSafe(String text) {
		if (((text.length == 0) || (text.codeUnitAt(text.length - 1) == 32)) || (!(CharCategory.isLetterOrDigit(text.codeUnitAt(0)) || (text.codeUnitAt(0) == 95)))) {
			return false;
		}
		String t21859_l = text;
		int t21860_n = t21859_l.length;
		for (int t21861_i = 0; t21861_i < t21860_n; t21861_i++) {
			int c = t21859_l.codeUnitAt(t21861_i);
			{
				if ((!CharCategory.isLetterOrDigit(c)) && (!(((((((((c == 32) || (c == 95)) || (c == 46)) || (c == 45)) || (c == 47)) || (c == 40)) || (c == 41)) || (c == 43)) || (c == 61)))) {
					return false;
				}
			}
		}
		return true;
	}

	static void writeQuoted(StringBuffer builder, String text, bool escapeDirectiveCharacters) {
		(builder..writeCharCode(34));
		for (int i = 0; i < text.length; i++) {
			int c = text.codeUnitAt(i);
			if (c == 34) {
				(builder..write("\\\"" ?? ""));
			} else if (c == 92) {
				(builder..write("\\\\" ?? ""));
			} else if (c == 10) {
				(builder..write("\\n" ?? ""));
			} else if (c == 13) {
				(builder..write("\\r" ?? ""));
			} else if (c == 9) {
				(builder..write("\\t" ?? ""));
			} else if ((c == 123) && (((i >= 2) && (text.codeUnitAt(i - 1) == 37)) && (text.codeUnitAt(i - 2) == 37))) {
				(builder..write("\\u007B" ?? ""));
			} else {
				if (PreambleWriter.needsEscape(c, escapeDirectiveCharacters)) {
					(((builder..write("\\u" ?? "")))..write(NumberFormat.toHex(c, 4, true) ?? ""));
				} else {
					(builder..writeCharCode(c));
				}
			}
		}
		(builder..writeCharCode(34));
	}

	static bool needsEscape(int c, bool escapeDirectiveCharacters) {
		int code = c;
		return (((code < 32) || ((code >= 127) && (code <= 159))) || (((code == 8232) || (code == 8233)) || (code == 65279))) || (escapeDirectiveCharacters && (((c == 39) || (c == 37)) || CharSurrogate.isSurrogate(c)));
	}
}
