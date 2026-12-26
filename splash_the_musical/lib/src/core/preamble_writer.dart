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
		List<MermaidDirective> t22778_l = document.directives;
		int t22779_n = t22778_l.length;
		for (int t22780_i = 0; t22780_i < t22779_n; t22780_i++) {
			MermaidDirective directive = t22778_l[t22780_i];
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
				List<MermaidValue> t22781_l = value.items;
				int t22782_n = t22781_l.length;
				for (int t22783_i = 0; t22783_i < t22782_n; t22783_i++) {
					MermaidValue item = t22781_l[t22783_i];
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
					List<MermaidValue> t22785_l = value.items;
					int t22786_n = t22785_l.length;
					for (int t22787_i = 0; t22787_i < t22786_n; t22787_i++) {
						MermaidValue item = t22785_l[t22787_i];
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
		int t22789_s = value.kind;
		if ((t22789_s == 5) && (value.entries.length > 0)) {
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
		} else if ((t22789_s == 4) && (value.items.length > 0)) {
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
		String t22793_l = text;
		int t22794_n = t22793_l.length;
		for (int t22795_i = 0; t22795_i < t22794_n; t22795_i++) {
			int c = t22793_l.codeUnitAt(t22795_i);
			{
				if ((!CharIsAscii.isAsciiLetterOrDigit(c)) && (c != 95)) {
					return false;
				}
			}
		}
		return true;
	}

	static void writeJson(StringBuffer builder, MermaidValue value) {
		int t22796_s = value.kind;
		if (t22796_s == 0) {
			(builder..write("null" ?? ""));
		} else if (t22796_s == 1) {
			(builder..write((value.boolean_ ? "true" : "false") ?? ""));
		} else if (t22796_s == 2) {
			(builder..write((value.number.isFinite ? JsNumber.toString_(value.number) : "null") ?? ""));
		} else if (t22796_s == 3) {
			PreambleWriter.writeQuoted(builder, value.string, true);
		} else if (t22796_s == 4) {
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
		int t22798_s = value.kind;
		if ((t22798_s == 5) && (value.entries.length > 0)) {
			(builder..writeCharCode(10));
			PreambleWriter.writeMapping(builder, value, indent, indent);
		} else if ((t22798_s == 4) && (value.items.length > 0)) {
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
		List<MermaidValue> t22800_l = sequence.items;
		int t22801_n = t22800_l.length;
		for (int t22802_i = 0; t22802_i < t22801_n; t22802_i++) {
			MermaidValue item = t22800_l[t22802_i];
			{
				(((builder..write(indent ?? "")))..write("- " ?? ""));
				int t22803_s = item.kind;
				if ((t22803_s == 5) && (item.entries.length > 0)) {
					PreambleWriter.writeMapping(builder, item, "", "${indent}  ");
				} else if ((t22803_s == 4) && (item.items.length > 0)) {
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
		int t22804_s = value.kind;
		if (t22804_s == 0) {
			(builder..write("null" ?? ""));
		} else if (t22804_s == 1) {
			(builder..write((value.boolean_ ? "true" : "false") ?? ""));
		} else if (t22804_s == 2) {
			double number = value.number;
			(builder..write((number.isNaN ? ".nan" : ((number == double.infinity) ? ".inf" : ((number == double.negativeInfinity) ? "-.inf" : JsNumber.toString_(number)))) ?? ""));
		} else if (t22804_s == 3) {
			PreambleWriter.writeString(builder, value.string);
		} else if (t22804_s == 4) {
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
		String t22805_l = text;
		int t22806_n = t22805_l.length;
		for (int t22807_i = 0; t22807_i < t22806_n; t22807_i++) {
			int c = t22805_l.codeUnitAt(t22807_i);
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
