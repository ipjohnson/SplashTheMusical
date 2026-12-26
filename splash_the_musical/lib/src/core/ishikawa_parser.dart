// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<IshikawaToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	IshikawaNode? _root = null;
	PooledList<IshikawaParserOpenNode> _open = PooledList<IshikawaParserOpenNode>();
	PooledChars _scratch = PooledChars();
	int? _baseLevel = null;
	int _nodeCount = 0;

	IshikawaParser.ofCharSpanIshikawaTokenSpanDiagramParseContext(Uint16List text_a, int text_o, int text_n, List<IshikawaToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context) {
		int t12482_o = text_o;
		int t12483_n = text_n;
		this.text_a = text_a;
		this._text_o = t12482_o;
		this._text_n = t12483_n;
		int t12484_o = tokens_o;
		int t12485_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t12484_o;
		this._tokens_n = t12485_n;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	IshikawaParser();

	IshikawaParser._copy(IshikawaParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.tokens_a = other.tokens_a;
		this._tokens_o = other._tokens_o;
		this._tokens_n = other._tokens_n;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._at = other._at;
		this._expected = other._expected;
		this._errorAt = other._errorAt;
		this._root = other._root;
		this._open = other._open.copy();
		this._scratch = other._scratch.copy();
		this._baseLevel = other._baseLevel;
		this._nodeCount = other._nodeCount;
	}

	IshikawaParser copy() {
		return IshikawaParser._copy(this);
	}

	static IshikawaDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<IshikawaToken> tokens = PooledList<IshikawaToken>.ofInt(32);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t12490_p = text.asSpan();
			Uint16List t12487_a = text._items ?? emptyU16;
			int t12488_o = t12490_p ~/ 67108864;
			int t12489_n = t12490_p % 67108864;
			IshikawaLexer.lex(t12487_a, t12488_o, t12489_n, tokens);
			int t12494_p = text.asSpan();
			Uint16List t12491_a = text._items ?? emptyU16;
			int t12492_o = t12494_p ~/ 67108864;
			int t12493_n = t12494_p % 67108864;
			int t12498_p = tokens.asSpan();
			List<IshikawaToken?> t12495_a = tokens._items ?? (const <IshikawaToken?>[]);
			int t12496_o = t12498_p ~/ 67108864;
			int t12497_n = t12498_p % 67108864;
			IshikawaParser parser = IshikawaParser.ofCharSpanIshikawaTokenSpanDiagramParseContext(t12491_a, t12492_o, t12493_n, t12495_a, t12496_o, t12497_n, context);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				IshikawaDocument t12500_new = IshikawaDocument();
				t12500_new.root = parser._root;
				return t12500_new;
			} finally {
				parser.dispose();
			}
		} finally {
			text.dispose();
			tokens.dispose();
		}
	}

	void dispose() {
		this._open.dispose();
		this._scratch.dispose();
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	IshikawaToken take() {
		IshikawaToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		bool afterSpaceLines = false;
		if (this.peek == 3) {
			afterSpaceLines = true;
			int t12501_p;
			while (((t12501_p = this.peek) == 3) || (t12501_p == 4)) {
				this.take();
			}
		}
		if (this.peek != 2) {
			return this.fail(afterSpaceLines ? "'SPACELINE', 'NL', 'ISHIKAWA'" : "'SPACELINE', 'ISHIKAWA'");
		}
		this.take();
		String first = "'SPACELINE', 'NL', 'SPACELIST', 'TEXT'";
		if (this.peek == 4) {
			this.take();
			first = "'SPACELINE', 'SPACELIST', 'TEXT'";
		}
		int t12502_p;
		if (!((((t12502_p = this.peek) == 3) || (t12502_p == 5)) || (t12502_p == 6))) {
			return this.fail(first);
		}
		while (true) {
			if (!this.parseStatement()) {
				return false;
			}
			int t12503_p;
			if (!((((t12503_p = this.peek) == 4) || (t12503_p == 1)) || (t12503_p == 3))) {
				return this.fail("'SPACELINE', 'NL', 'EOF'");
			}
			this.take();
			int t12504_p;
			while (((t12504_p = this.peek) == 4) || (t12504_p == 1)) {
				this.take();
			}
			this._cursor.advance(math.min(this.tokens_a[this._tokens_o + this._at]!.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
			int t12505_s = this.peek;
			if (t12505_s == 0) {
				return true;
			} else if (((t12505_s == 3) || (t12505_s == 5)) || (t12505_s == 6)) {
				continue;
			} else {
				return this.fail("'SPACELINE', 'NL', 'EOF', 'SPACELIST', 'TEXT'");
			}
		}
	}

	bool parseStatement() {
		IshikawaToken token = this.take();
		int t12506_s = token.kind;
		if (t12506_s == 5) {
			if (this.peek == 6) {
				this.addNode(token.length, this.take());
				return true;
			}
			int t12507_p;
			return ((((t12507_p = this.peek) == 4) || (t12507_p == 1)) || (t12507_p == 3)) || this.fail("'SPACELINE', 'NL', 'EOF', 'TEXT'");
		} else if (t12506_s == 6) {
			this.addNode(0, token);
			return true;
		} else {
			return true;
		}
	}

	void addNode(int rawLevel, IshikawaToken token) {
		int t12511_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t12508_a = this.text_a;
		int t12509_o = t12511_p ~/ 67108864;
		int t12510_n = t12511_p % 67108864;
		int t12515_p = IshikawaParser.trim(t12508_a, t12509_o, t12510_n);
		Uint16List t12512_a = t12508_a;
		int t12513_o = t12515_p ~/ 67108864;
		int t12514_n = t12515_p % 67108864;
		IshikawaNode node = IshikawaNode(this.plain(t12512_a, t12513_o, t12514_n));
		if (this._root == null) {
			this._root = node;
			this._open.add(IshikawaParserOpenNode.ofIshikawaNodeInt(node, 0));
			this._guard.elements(++this._nodeCount, this._cursor);
			return;
		}
		this._baseLevel = this._baseLevel ?? rawLevel;
		int level = math.max((rawLevel - this._baseLevel!) + 1, 1);
		while ((this._open.count > 1) && (this._open.getItem(this._open.count - 1).level >= level)) {
			this._open.truncate(this._open.count - 1);
		}
		this._open.getItem(this._open.count - 1).node.children.add(node);
		this._open.add(IshikawaParserOpenNode.ofIshikawaNodeInt(node, level));
		this._guard.elements(++this._nodeCount, this._cursor);
		this._guard.depth(this._open.count, this._cursor);
	}

	static int trim(Uint16List text_a, int text_o, int text_n) {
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

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t12519_p = this._scratch.asSpan();
		Uint16List t12516_a = this._scratch._items ?? emptyU16;
		int t12517_o = t12519_p ~/ 67108864;
		int t12518_n = t12519_p % 67108864;
		return String.fromCharCodes(t12516_a, t12517_o, t12517_o + t12518_n);
	}

	bool fail(String expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		IshikawaToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t12520_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t12520_t.$1;
		int column = t12520_t.$2;
		(int, int) t12521_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t12521_t.$1;
		String message = "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got '${IshikawaParser.name(token.kind)}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	static String name(int kind) {
		return (kind == 0) ? "1" : ((kind == 1) ? "EOF" : ((kind == 2) ? "ISHIKAWA" : ((kind == 3) ? "SPACELINE" : ((kind == 4) ? "NL" : ((kind == 5) ? "SPACELIST" : "TEXT")))));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t12522_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t12522_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
