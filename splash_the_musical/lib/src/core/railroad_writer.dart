// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RailroadWriter {

	static void write(RailroadDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		int notation = document.notation;
		StringBuffer body = StringBuffer();
		(((body..write(RailroadLexer.header(notation) ?? "")))..writeCharCode(10));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			(((body..write(RailroadWriter.titleLine(title!, notation) ?? "")))..writeCharCode(10));
		}
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			RailroadWriter.checkLine("accTitle: ${accTitle!}", accTitle!, 30);
		}
		String? accDescr = null;
		if ((accDescr = document.accessibilityDescription) != null) {
			RailroadWriter.checkLine((CharSpan.indexOfAnyCharSpanCharChar(chars(accDescr!), 0, accDescr!.length, 13, 10) < 0) ? "accDescr: ${accDescr!}" : "accDescr {\n${accDescr!}\n}", accDescr!, 31);
		}
		PreambleWriter.writeAccessibility(body, document, "");
		List<RailroadRule> t14131_l = document.rules;
		int t14132_n = t14131_l.length;
		for (int t14133_i = 0; t14133_i < t14132_n; t14133_i++) {
			RailroadRule rule = t14131_l[t14133_i];
			{
				if (rule == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				RailroadExpression t14134_b = rule.definition;
				if (t14134_b == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				RailroadWriter.checkName(rule.name, notation);
				(((body..write(rule.name ?? "")))..write(((notation == 3) ? " <- " : " = ") ?? ""));
				if (notation == 1) {
					RailroadWriter.writeChoice(body, rule.definition);
				} else if (notation == 2) {
					RailroadWriter.writeAlternation(body, rule.definition);
				} else if (notation == 3) {
					RailroadWriter.writeOrderedChoice(body, rule.definition);
				} else {
					RailroadWriter.writeCall(body, rule.definition);
				}
				(body..write(" ;\n" ?? ""));
			}
		}
		String written = body.toString();
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!PieWriter.survives(written))) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(written ?? ""));
	}

	static void writeCall(StringBuffer body, RailroadExpression expression) {
		RailroadTerminal? terminal = null;
		RailroadNonterminal? nonterminal = null;
		RailroadSpecial? special = null;
		RailroadSequence? sequence = null;
		RailroadChoice? choice = null;
		RailroadOptional? optional = null;
		RailroadRepetition? repetition = null;
		RailroadExpression t14135_s = expression;
		if ((terminal = t14135_s is RailroadTerminal ? t14135_s as RailroadTerminal : null) != null) {
			(RailroadWriter.writeString((body..write("terminal(" ?? "")), terminal!.value)..writeCharCode(41));
		} else if ((nonterminal = t14135_s is RailroadNonterminal ? t14135_s as RailroadNonterminal : null) != null) {
			(RailroadWriter.writeString((body..write("nonterminal(" ?? "")), nonterminal!.name)..writeCharCode(41));
		} else if ((special = t14135_s is RailroadSpecial ? t14135_s as RailroadSpecial : null) != null) {
			(RailroadWriter.writeString((body..write("special(" ?? "")), special!.text)..writeCharCode(41));
		} else if ((sequence = t14135_s is RailroadSequence ? t14135_s as RailroadSequence : null) != null) {
			RailroadWriter.writeCalls((body..write("sequence(" ?? "")), sequence!.elements);
		} else if ((choice = t14135_s is RailroadChoice ? t14135_s as RailroadChoice : null) != null) {
			RailroadWriter.writeCalls((body..write("choice(" ?? "")), choice!.alternatives);
		} else if ((optional = t14135_s is RailroadOptional ? t14135_s as RailroadOptional : null) != null) {
			RailroadWriter.writeCall((body..write("optional(" ?? "")), RailroadWriter.element(optional!.element));
			(body..writeCharCode(41));
		} else if ((repetition = t14135_s is RailroadRepetition ? t14135_s as RailroadRepetition : null) != null) {
			RailroadWriter.writeCall((body..write(((RailroadWriter.checkMin(repetition!) == 0) ? "zeroOrMore(" : "oneOrMore(") ?? "")), RailroadWriter.element(repetition!.element));
			(body..writeCharCode(41));
		} else {
			throw RailroadWriter.unwritable(expression, 0);
		}
	}

	static void writeCalls(StringBuffer body, List<RailroadExpression> items) {
		RailroadWriter.checkCount(items);
		for (int i = 0; i < items.length; i++) {
			if (i > 0) {
				(body..write(", " ?? ""));
			}
			RailroadWriter.writeCall(body, RailroadWriter.element(items[i]));
		}
		(body..writeCharCode(41));
	}

	static void writeChoice(StringBuffer body, RailroadExpression expression) {
		RailroadChoice? choice = null;
		if ((choice = expression is RailroadChoice ? expression as RailroadChoice : null) == null) {
			RailroadWriter.writeSequence(body, expression);
			return;
		}
		RailroadWriter.checkCount(choice!.alternatives);
		for (int i = 0; i < choice!.alternatives.length; i++) {
			if (i > 0) {
				(body..write(" | " ?? ""));
			}
			RailroadExpression alternative = RailroadWriter.element(choice!.alternatives[i]);
			if (alternative is RailroadChoice) {
				RailroadWriter.writeGroup(body, alternative);
			} else {
				RailroadWriter.writeSequence(body, alternative);
			}
		}
	}

	static void writeSequence(StringBuffer body, RailroadExpression expression) {
		RailroadSequence? sequence = null;
		if ((sequence = expression is RailroadSequence ? expression as RailroadSequence : null) == null) {
			RailroadWriter.writeTerm(body, expression);
			return;
		}
		RailroadWriter.checkCount(sequence!.elements);
		for (int i = 0; i < sequence!.elements.length; i++) {
			if (i > 0) {
				(body..write(", " ?? ""));
			}
			RailroadWriter.writeTerm(body, RailroadWriter.element(sequence!.elements[i]));
		}
	}

	static void writeTerm(StringBuffer body, RailroadExpression expression) {
		RailroadRepetition? repetition = null;
		RailroadExclusion? exclusion = null;
		RailroadExpression t14136_s = expression;
		if (((repetition = t14136_s is RailroadRepetition ? t14136_s as RailroadRepetition : null) != null) && (RailroadWriter.checkMin(repetition!) == 1)) {
			RailroadWriter.writeTerm(body, RailroadWriter.element(repetition!.element));
			(body..writeCharCode(43));
		} else if ((exclusion = t14136_s is RailroadExclusion ? t14136_s as RailroadExclusion : null) != null) {
			RailroadWriter.writeTerm(body, RailroadWriter.element(exclusion!.element));
			(body..write(" - " ?? ""));
			RailroadWriter.writePrimary(body, RailroadWriter.element(exclusion!.except));
		} else {
			RailroadWriter.writePrimary(body, expression);
		}
	}

	static void writePrimary(StringBuffer body, RailroadExpression expression) {
		RailroadTerminal? terminal = null;
		RailroadNonterminal? nonterminal = null;
		RailroadSpecial? special = null;
		RailroadOptional? optional = null;
		RailroadRepetition? repetition = null;
		RailroadExpression t14137_s = expression;
		if ((terminal = t14137_s is RailroadTerminal ? t14137_s as RailroadTerminal : null) != null) {
			RailroadWriter.writeString(body, terminal!.value);
		} else if ((nonterminal = t14137_s is RailroadNonterminal ? t14137_s as RailroadNonterminal : null) != null) {
			RailroadWriter.checkName(nonterminal!.name, 1);
			(body..write(nonterminal!.name ?? ""));
		} else if ((special = t14137_s is RailroadSpecial ? t14137_s as RailroadSpecial : null) != null) {
			RailroadWriter.checkSpecial(special!.text);
			(((((body..write("? " ?? "")))..write(special!.text ?? "")))..write(" ?" ?? ""));
		} else if ((optional = t14137_s is RailroadOptional ? t14137_s as RailroadOptional : null) != null) {
			(body..write("[ " ?? ""));
			RailroadWriter.writeChoice(body, RailroadWriter.element(optional!.element));
			(body..write(" ]" ?? ""));
		} else if (((repetition = t14137_s is RailroadRepetition ? t14137_s as RailroadRepetition : null) != null) && (RailroadWriter.checkMin(repetition!) == 0)) {
			(body..write("{ " ?? ""));
			RailroadWriter.writeChoice(body, RailroadWriter.element(repetition!.element));
			(body..write(" }" ?? ""));
		} else if ((((t14137_s is RailroadSequence) || (t14137_s is RailroadChoice)) || (t14137_s is RailroadRepetition)) || (t14137_s is RailroadExclusion)) {
			RailroadWriter.writeGroup(body, expression);
		} else {
			throw RailroadWriter.unwritable(expression, 1);
		}
	}

	static void writeGroup(StringBuffer body, RailroadExpression expression) {
		(body..write("( " ?? ""));
		RailroadWriter.writeChoice(body, expression);
		(body..write(" )" ?? ""));
	}

	static void writeAlternation(StringBuffer body, RailroadExpression expression) {
		RailroadChoice? choice = null;
		if ((choice = expression is RailroadChoice ? expression as RailroadChoice : null) == null) {
			RailroadWriter.writeConcatenation(body, expression);
			return;
		}
		RailroadWriter.checkCount(choice!.alternatives);
		for (int i = 0; i < choice!.alternatives.length; i++) {
			if (i > 0) {
				(body..write(" / " ?? ""));
			}
			RailroadExpression alternative = RailroadWriter.element(choice!.alternatives[i]);
			if (alternative is RailroadChoice) {
				RailroadWriter.writeAbnfPrimary(body, alternative);
			} else {
				RailroadWriter.writeConcatenation(body, alternative);
			}
		}
	}

	static void writeConcatenation(StringBuffer body, RailroadExpression expression) {
		RailroadSequence? sequence = null;
		if ((sequence = expression is RailroadSequence ? expression as RailroadSequence : null) == null) {
			RailroadWriter.writeAbnfElement(body, expression);
			return;
		}
		RailroadWriter.checkCount(sequence!.elements);
		for (int i = 0; i < sequence!.elements.length; i++) {
			if (i > 0) {
				(body..writeCharCode(32));
			}
			RailroadWriter.writeAbnfElement(body, RailroadWriter.element(sequence!.elements[i]));
		}
	}

	static void writeAbnfElement(StringBuffer body, RailroadExpression expression) {
		RailroadRepetition? repetition = null;
		if ((repetition = expression is RailroadRepetition ? expression as RailroadRepetition : null) == null) {
			RailroadWriter.writeAbnfPrimary(body, expression);
			return;
		}
		int min = repetition!.min;
		int? max = repetition!.max;
		if (((min < 0) || ((max != null) && (max! < 0))) || ((min == 0) && ((max != null) && (max! == 1)))) {
			throw ArgumentError("ArgumentException");
		}
		if ((max != null) && (max! == min)) {
			(body..write("${min}" ?? ""));
		} else {
			if (min > 0) {
				(body..write("${min}" ?? ""));
			}
			(body..writeCharCode(42));
			if (max != null) {
				(body..write("${max!}" ?? ""));
			}
		}
		RailroadWriter.writeAbnfPrimary(body, RailroadWriter.element(repetition!.element));
	}

	static void writeAbnfPrimary(StringBuffer body, RailroadExpression expression) {
		RailroadTerminal? terminal = null;
		RailroadNonterminal? nonterminal = null;
		RailroadOptional? optional = null;
		RailroadExpression t14138_s = expression;
		if ((terminal = t14138_s is RailroadTerminal ? t14138_s as RailroadTerminal : null) != null) {
			String t14139_b = terminal!.value;
			if (t14139_b == null) {
				throw ArgumentError("ArgumentNullException: expression");
			}
			if (terminal!.value.contains(String.fromCharCode(34))) {
				throw ArgumentError("ArgumentException");
			}
			((((body..writeCharCode(34))..write(terminal!.value ?? "")))..writeCharCode(34));
		} else if ((nonterminal = t14138_s is RailroadNonterminal ? t14138_s as RailroadNonterminal : null) != null) {
			RailroadWriter.checkName(nonterminal!.name, 2);
			(body..write(nonterminal!.name ?? ""));
		} else if ((optional = t14138_s is RailroadOptional ? t14138_s as RailroadOptional : null) != null) {
			(body..write("[ " ?? ""));
			RailroadWriter.writeAlternation(body, RailroadWriter.element(optional!.element));
			(body..write(" ]" ?? ""));
		} else if (((t14138_s is RailroadSequence) || (t14138_s is RailroadChoice)) || (t14138_s is RailroadRepetition)) {
			(body..write("( " ?? ""));
			RailroadWriter.writeAlternation(body, expression);
			(body..write(" )" ?? ""));
		} else {
			throw RailroadWriter.unwritable(expression, 2);
		}
	}

	static void writeOrderedChoice(StringBuffer body, RailroadExpression expression) {
		RailroadChoice? choice = null;
		if ((choice = expression is RailroadChoice ? expression as RailroadChoice : null) == null) {
			RailroadWriter.writePegSequence(body, expression);
			return;
		}
		RailroadWriter.checkCount(choice!.alternatives);
		for (int i = 0; i < choice!.alternatives.length; i++) {
			if (i > 0) {
				(body..write(" / " ?? ""));
			}
			RailroadExpression alternative = RailroadWriter.element(choice!.alternatives[i]);
			if (alternative is RailroadChoice) {
				RailroadWriter.writePegPrimary(body, alternative);
			} else {
				RailroadWriter.writePegSequence(body, alternative);
			}
		}
	}

	static void writePegSequence(StringBuffer body, RailroadExpression expression) {
		RailroadSequence? sequence = null;
		if ((sequence = expression is RailroadSequence ? expression as RailroadSequence : null) == null) {
			RailroadWriter.writePrefix(body, expression);
			return;
		}
		RailroadWriter.checkCount(sequence!.elements);
		for (int i = 0; i < sequence!.elements.length; i++) {
			if (i > 0) {
				(body..writeCharCode(32));
			}
			RailroadWriter.writePrefix(body, RailroadWriter.element(sequence!.elements[i]));
		}
	}

	static void writePrefix(StringBuffer body, RailroadExpression expression) {
		RailroadLookahead? lookahead = null;
		RailroadExpression t14140_p;
		if ((lookahead = ((t14140_p = expression) is RailroadLookahead) ? (t14140_p as RailroadLookahead?) : null) != null) {
			(body..writeCharCode(lookahead!.negative ? 33 : 38));
			expression = RailroadWriter.element(lookahead!.element);
		}
		RailroadWriter.writeSuffix(body, expression);
	}

	static void writeSuffix(StringBuffer body, RailroadExpression expression) {
		RailroadOptional? optional = null;
		RailroadRepetition? repetition = null;
		RailroadExpression t14141_s = expression;
		if ((optional = t14141_s is RailroadOptional ? t14141_s as RailroadOptional : null) != null) {
			RailroadWriter.writePegPrimary(body, RailroadWriter.element(optional!.element));
			(body..writeCharCode(63));
		} else if ((repetition = t14141_s is RailroadRepetition ? t14141_s as RailroadRepetition : null) != null) {
			int min = RailroadWriter.checkMin(repetition!);
			RailroadWriter.writePegPrimary(body, RailroadWriter.element(repetition!.element));
			(body..writeCharCode((min == 0) ? 42 : 43));
		} else {
			RailroadWriter.writePegPrimary(body, expression);
		}
	}

	static void writePegPrimary(StringBuffer body, RailroadExpression expression) {
		RailroadTerminal? terminal = null;
		RailroadNonterminal? nonterminal = null;
		RailroadExpression t14142_s = expression;
		if ((terminal = t14142_s is RailroadTerminal ? t14142_s as RailroadTerminal : null) != null) {
			RailroadWriter.writeString(body, terminal!.value);
		} else if ((nonterminal = t14142_s is RailroadNonterminal ? t14142_s as RailroadNonterminal : null) != null) {
			RailroadWriter.checkName(nonterminal!.name, 3);
			(body..write(nonterminal!.name ?? ""));
		} else if ((t14142_s is RailroadSpecial) && ((t14142_s as RailroadSpecial).text == ".")) {
			(body..writeCharCode(46));
		} else if (((((t14142_s is RailroadSequence) || (t14142_s is RailroadChoice)) || (t14142_s is RailroadOptional)) || (t14142_s is RailroadRepetition)) || (t14142_s is RailroadLookahead)) {
			(body..write("( " ?? ""));
			RailroadWriter.writeOrderedChoice(body, expression);
			(body..write(" )" ?? ""));
		} else {
			throw RailroadWriter.unwritable(expression, 3);
		}
	}

	static ArgumentError unwritable(RailroadExpression expression, int notation) {
		RailroadSpecial? special = null;
		return (expression is RailroadExclusion) ? ArgumentError("ArgumentException") : ((expression is RailroadLookahead) ? ArgumentError("ArgumentException") : (((special = expression is RailroadSpecial ? expression as RailroadSpecial : null) != null) ? ArgumentError("ArgumentException") : ArgumentError("ArgumentException")));
	}

	static StringBuffer writeString(StringBuffer body, String value) {
		return RailroadWriter.quote(body, value, false);
	}

	static StringBuffer quote(StringBuffer body, String value, bool title) {
		if (value == null) {
			throw ArgumentError("ArgumentNullException: value");
		}
		(body..writeCharCode(34));
		for (int i = 0; i < value.length; i++) {
			int c = value.codeUnitAt(i);
			if (c == 34) {
				(body..write("\\\"" ?? ""));
			} else if (c == 92) {
				(body..write("\\\\" ?? ""));
			} else if (c == 10) {
				(body..write("\\n" ?? ""));
			} else if (c == 13) {
				(body..write("\\r" ?? ""));
			} else if ((c == 9) && title) {
				(body..write("\\t" ?? ""));
			} else if ((c == 32) && ((title && (i > 0)) && (value.codeUnitAt(i - 1) == 32))) {
				(body..write("\\ " ?? ""));
			} else if ((c == 37) && ((i > 0) && (value.codeUnitAt(i - 1) == 37))) {
				(body..write("\\%" ?? ""));
			} else if ((c == 115) && CharSpan.startsWithCharSpanCharSpan(chars(value), i, value.length - i, chars("style"), 0, 5)) {
				(body..write("st\\yle" ?? ""));
				i += "style".length - 1;
			} else if ((c == 99) && CharSpan.startsWithCharSpanCharSpan(chars(value), i, value.length - i, chars("classDef"), 0, 8)) {
				(body..write("cl\\assDef" ?? ""));
				i += "classDef".length - 1;
			} else {
				(body..writeCharCode(c));
			}
		}
		return (body..writeCharCode(34));
	}

	static String titleLine(String title, int notation) {
		String line = (title.length > 0) ? "title ${title}" : "title";
		if (RailroadWriter.readsAsTitle(line, title, notation) && PieWriter.survives(line)) {
			return line;
		}
		line = (notation == 2) ? "title \"${title}\"" : RailroadWriter.quote(StringBuffer("title " ?? ""), title, true).toString();
		return RailroadWriter.readsAsTitle(line, title, notation) ? line : (throw ArgumentError("ArgumentException"));
	}

	static bool readsAsTitle(String line, String title, int notation) {
		if (CommonTerminals.title(chars(line), 0, line.length) != line.length) {
			return false;
		}
		PooledChars value = PooledChars.ofInt(line.length);
		PooledChars read = PooledChars.ofInt(line.length);
		try {
			CommonTerminals.titleValue(chars(line), 0, line.length, value);
			int t14148_p = value.asSpan();
			Uint16List t14145_a = value._items ?? emptyU16;
			int t14146_o = t14148_p ~/ 67108864;
			int t14147_n = t14148_p % 67108864;
			if (!RailroadText.isQuoted(t14145_a, t14146_o, t14147_n)) {
				int t14152_p = value.asSpan();
				Uint16List t14149_a = value._items ?? emptyU16;
				int t14150_o = t14152_p ~/ 67108864;
				int t14151_n = t14152_p % 67108864;
				return CharSpan.sequenceEqual(t14149_a, t14150_o, t14151_n, chars(title), 0, title.length);
			}
			int t14156_p = value.asSpan();
			Uint16List t14153_a = value._items ?? emptyU16;
			int t14154_o = t14156_p ~/ 67108864;
			int t14155_n = t14156_p % 67108864;
			RailroadText.unquote(t14153_a, t14154_o, t14155_n, notation, read);
			int t14160_p = read.asSpan();
			Uint16List t14157_a = read._items ?? emptyU16;
			int t14158_o = t14160_p ~/ 67108864;
			int t14159_n = t14160_p % 67108864;
			return CharSpan.sequenceEqual(t14157_a, t14158_o, t14159_n, chars(title), 0, title.length);
		} finally {
			value.dispose();
			read.dispose();
		}
	}

	static void checkLine(String statement, String value, int kind) {
		PooledChars read = PooledChars.ofInt(statement.length);
		try {
			int length = (kind == 30) ? CommonTerminals.accTitle(chars(statement), 0, statement.length) : CommonTerminals.accDescr(chars(statement), 0, statement.length);
			if (length == statement.length) {
				if (kind == 30) {
					CommonTerminals.accTitleValue(chars(statement), 0, statement.length, read);
				} else {
					CommonTerminals.accDescrValue(chars(statement), 0, statement.length, read);
				}
			}
			bool t14166_b = length != statement.length;
			if (!t14166_b) {
				int t14165_p = read.asSpan();
				Uint16List t14162_a = read._items ?? emptyU16;
				int t14163_o = t14165_p ~/ 67108864;
				int t14164_n = t14165_p % 67108864;
				t14166_b = !CharSpan.sequenceEqual(t14162_a, t14163_o, t14164_n, chars(value), 0, value.length);
			}
			if (t14166_b) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			read.dispose();
		}
	}

	static void checkName(String name, int notation) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if ((((RailroadLexer.idLength(chars(name), 0, name.length, notation) != name.length) || name.startsWith("title")) || (name == RailroadLexer.header(notation))) || ((notation == 0) && (RailroadLexer.keyword(chars(name), 0, name.length) != null))) {
			throw ArgumentError("ArgumentException");
		}
	}

	static void checkSpecial(String text) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		String written = "? ${text} ?";
		PooledChars prepared = PooledChars.ofInt(written.length + 1);
		try {
			FlowchartText.prepare(chars(written), 0, written.length, prepared, false, false);
			int t14171_p = prepared.asSpan();
			Uint16List t14168_a = prepared._items ?? emptyU16;
			int t14169_o = t14171_p ~/ 67108864;
			int t14170_n = t14171_p % 67108864;
			Uint16List span_a = t14168_a;
			int span_o = t14169_o;
			int span_n = t14170_n - 1;
			if ((((text.length == 0) || PreambleParser.isSpace(text.codeUnitAt(0))) || PreambleParser.isSpace(text.codeUnitAt(text.length - 1))) || (RailroadLexer.specialSequence(span_a, span_o, span_n) != span_n)) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			prepared.dispose();
		}
	}

	static int checkMin(RailroadRepetition repetition) {
		int t14172_p;
		return ((((t14172_p = repetition.min) == 0) || (t14172_p == 1)) && (repetition.max == null)) ? repetition.min : (throw ArgumentError("ArgumentException"));
	}

	static void checkCount(List<RailroadExpression> items) {
		if (items == null) {
			throw ArgumentError("ArgumentNullException: items");
		}
		if (items.length < 2) {
			throw ArgumentError("ArgumentException: A sequence or choice of fewer than two expressions reads back as its expression or not at all.");
		}
	}

	static RailroadExpression element(RailroadExpression? expression) {
		return expression ?? (throw ArgumentError("ArgumentException: A railroad expression holds a null expression."));
	}
}
