// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<SankeyToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late SankeyDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	PooledStringTable _names = PooledStringTable();
	PooledList<SankeyLink> _links = PooledList<SankeyLink>();
	PooledChars _scratch = PooledChars();

	SankeyParser.ofCharSpanSankeyTokenSpanDiagramParseContextSankeyDocument(Uint16List text_a, int text_o, int text_n, List<SankeyToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, SankeyDocument document) {
		int t14468_o = text_o;
		int t14469_n = text_n;
		this.text_a = text_a;
		this._text_o = t14468_o;
		this._text_n = t14469_n;
		int t14470_o = tokens_o;
		int t14471_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t14470_o;
		this._tokens_n = t14471_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	SankeyParser();

	SankeyParser._copy(SankeyParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.tokens_a = other.tokens_a;
		this._tokens_o = other._tokens_o;
		this._tokens_n = other._tokens_n;
		this._document = other._document;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._at = other._at;
		this._expected = other._expected;
		this._errorAt = other._errorAt;
		this._names = other._names.copy();
		this._links = other._links.copy();
		this._scratch = other._scratch.copy();
	}

	SankeyParser copy() {
		return SankeyParser._copy(this);
	}

	static SankeyDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars prepared = PooledChars.ofInt(body_n + 16);
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<SankeyToken> tokens = PooledList<SankeyToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, prepared, false, false);
			int t14476_p = prepared.asSpan();
			Uint16List t14473_a = prepared._items ?? emptyU16;
			int t14474_o = t14476_p ~/ 67108864;
			int t14475_n = t14476_p % 67108864;
			SankeyParser.prepareForParsing(t14473_a, t14474_o, t14475_n, text);
			int t14480_p = text.asSpan();
			Uint16List t14477_a = text._items ?? emptyU16;
			int t14478_o = t14480_p ~/ 67108864;
			int t14479_n = t14480_p % 67108864;
			SankeyLexer.lex(t14477_a, t14478_o, t14479_n, tokens);
			SankeyDocument document = SankeyDocument();
			int t14484_p = text.asSpan();
			Uint16List t14481_a = text._items ?? emptyU16;
			int t14482_o = t14484_p ~/ 67108864;
			int t14483_n = t14484_p % 67108864;
			int t14488_p = tokens.asSpan();
			List<SankeyToken?> t14485_a = tokens._items ?? (const <SankeyToken?>[]);
			int t14486_o = t14488_p ~/ 67108864;
			int t14487_n = t14488_p % 67108864;
			SankeyParser parser = SankeyParser.ofCharSpanSankeyTokenSpanDiagramParseContextSankeyDocument(t14481_a, t14482_o, t14483_n, t14485_a, t14486_o, t14487_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				List<SankeyLink> t14490_l = document.links;
				int t14494_p = parser._links.asSpan();
				List<SankeyLink?> t14491_a = parser._links._items ?? (const <SankeyLink?>[]);
				int t14492_o = t14494_p ~/ 67108864;
				int t14493_n = t14494_p % 67108864;
				for (int t14495_i = 0; t14495_i < t14493_n; t14495_i++) {
					t14490_l.add(t14491_a[t14492_o + t14495_i]!);
				}
				return document;
			} finally {
				parser.dispose();
			}
		} finally {
			prepared.dispose();
			text.dispose();
			tokens.dispose();
		}
	}

	static void prepareForParsing(Uint16List text_a, int text_o, int text_n, PooledChars output) {
		int start = 0;
		while ((start < text_n) && PreambleParser.isSpace(text_a[text_o + start])) {
			start++;
		}
		int end = text_n;
		while ((end > start) && PreambleParser.isSpace(text_a[text_o + (end - 1)])) {
			end--;
		}
		int t14496_o = text_o + start;
		int t14497_n = end - start;
		text_a = text_a;
		text_o = t14496_o;
		text_n = t14497_n;
		int at;
		while ((at = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o, text_n, 10, 13)) >= 0) {
			output.addRange(text_a, text_o, at);
			output.add(10);
			int next = at + 1;
			int t14498_p;
			while ((next < text_n) && (((t14498_p = text_a[text_o + next]) == 10) || (t14498_p == 13))) {
				next++;
			}
			int t14499_o = text_o + next;
			int t14500_n = text_n - next;
			text_a = text_a;
			text_o = t14499_o;
			text_n = t14500_n;
		}
		output.addRange(text_a, text_o, text_n);
	}

	void dispose() {
		this._names.dispose();
		this._links.dispose();
		this._scratch.dispose();
	}

	SankeyToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	SankeyToken take() {
		SankeyToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		if (this.peek != 2) {
			return this.fail("'SANKEY'");
		}
		this._document.beta = this.take().length == "sankey-beta".length;
		if (this.peek != 4) {
			return this.fail("'NEWLINE'");
		}
		this.take();
		while (true) {
			if (!this.parseRecord()) {
				return false;
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
			this._guard.elements(this._links.count, this._cursor);
			if (this.peek != 4) {
				break;
			}
			this.take();
		}
		if (this.peek == 3) {
			this.take();
		}
		return (this.peek == 0) || this.fail("'NEWLINE', 'EOF', '\$end'");
	}

	bool parseRecord() {
		List<SankeyToken?> source = List<SankeyToken?>.filled(1, null);
		List<SankeyToken?> target = List<SankeyToken?>.filled(1, null);
		List<SankeyToken?> value = List<SankeyToken?>.filled(1, null);
		if (((((!this.parseField(source)) || (!this.parseComma())) || (!this.parseField(target))) || (!this.parseComma())) || (!this.parseField(value))) {
			return false;
		}
		String sourceName = this.name(source[0]!);
		String targetName = this.name(target[0]!);
		int t14504_p = this.trimmed(value[0]!);
		Uint16List t14501_a = this.text_a;
		int t14502_o = t14504_p ~/ 67108864;
		int t14503_n = t14504_p % 67108864;
		this._links.add(SankeyLink.ofStringStringDouble(sourceName, targetName, SankeyNumber.parseFloat(t14501_a, t14502_o, t14503_n)));
		return true;
	}

	bool parseComma() {
		if (this.peek != 5) {
			return this.fail("'COMMA'");
		}
		this.take();
		return true;
	}

	bool parseField(List<SankeyToken?> text) {
		text[0] = SankeyToken();
		if (this.peek == 8) {
			text[0] = this.take();
			return true;
		}
		if (this.peek != 6) {
			return this.fail("'DQUOTE', 'NON_ESCAPED_TEXT'");
		}
		this.take();
		if (this.peek != 7) {
			return this.fail("'ESCAPED_TEXT'");
		}
		text[0] = this.take();
		if (this.peek != 6) {
			return this.fail("'DQUOTE'");
		}
		this.take();
		return true;
	}

	int trimmed(SankeyToken token) {
		int text_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		int start = 0;
		while ((start < text_n) && PreambleParser.isSpace(text_a[text_o + start])) {
			start++;
		}
		int end = text_n;
		while ((end > start) && PreambleParser.isSpace(text_a[text_o + (end - 1)])) {
			end--;
		}
		return (text_o + start) * 67108864 + (end - start);
	}

	(Uint16List, int, int) field(SankeyToken token) {
		int text_p = this.trimmed(token);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		if (!CharSpan.containsCharSpanCharSpan(text_a, text_o, text_n, chars("\"\""), 0, 2)) {
			return (text_a, text_o, text_n);
		}
		this._scratch.truncate(0);
		int at;
		while ((at = CharSpan.indexOf(text_a, text_o, text_n, chars("\"\""), 0, 2)) >= 0) {
			this._scratch.addRange(text_a, text_o, at + 1);
			int t14505_o = text_o + (at + 2);
			int t14506_n = text_n - (at + 2);
			text_a = text_a;
			text_o = t14505_o;
			text_n = t14506_n;
		}
		this._scratch.addRange(text_a, text_o, text_n);
		int t14510_p = this._scratch.asSpan();
		Uint16List t14507_a = this._scratch._items ?? emptyU16;
		int t14508_o = t14510_p ~/ 67108864;
		int t14509_n = t14510_p % 67108864;
		return (t14507_a, t14508_o, t14509_n);
	}

	String name(SankeyToken token) {
		(Uint16List, int, int) t14514_r = this.field(token);
		Uint16List t14511_a = t14514_r.$1;
		int t14512_o = t14514_r.$2;
		int t14513_n = t14514_r.$3;
		return this._names.getItem(this._names.getOrAddCharSpan(t14511_a, t14512_o, t14513_n));
	}

	bool fail(String expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		SankeyToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t14515_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t14515_t.$1;
		int column = t14515_t.$2;
		(int, int) t14516_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t14516_t.$1;
		String message = "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got '${SankeyParser.terminal(token.kind)}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	static String terminal(int kind) {
		return (kind == 0) ? "\$end" : ((kind == 1) ? "NON_ESCAPED_TEXT" : ((kind == 2) ? "SANKEY" : ((kind == 3) ? "EOF" : ((kind == 4) ? "NEWLINE" : ((kind == 5) ? "COMMA" : ((kind == 6) ? "DQUOTE" : ((kind == 7) ? "ESCAPED_TEXT" : "NON_ESCAPED_TEXT")))))));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t14517_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t14517_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
