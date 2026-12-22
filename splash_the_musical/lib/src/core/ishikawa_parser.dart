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
		int t12590_o = text_o;
		int t12591_n = text_n;
		this.text_a = text_a;
		this._text_o = t12590_o;
		this._text_n = t12591_n;
		int t12592_o = tokens_o;
		int t12593_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t12592_o;
		this._tokens_n = t12593_n;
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
			int t12598_p = text.asSpan();
			Uint16List t12595_a = text._items ?? emptyU16;
			int t12596_o = t12598_p ~/ 67108864;
			int t12597_n = t12598_p % 67108864;
			IshikawaLexer.lex(t12595_a, t12596_o, t12597_n, tokens);
			int t12602_p = text.asSpan();
			Uint16List t12599_a = text._items ?? emptyU16;
			int t12600_o = t12602_p ~/ 67108864;
			int t12601_n = t12602_p % 67108864;
			int t12606_p = tokens.asSpan();
			List<IshikawaToken?> t12603_a = tokens._items ?? (const <IshikawaToken?>[]);
			int t12604_o = t12606_p ~/ 67108864;
			int t12605_n = t12606_p % 67108864;
			IshikawaParser parser = IshikawaParser.ofCharSpanIshikawaTokenSpanDiagramParseContext(t12599_a, t12600_o, t12601_n, t12603_a, t12604_o, t12605_n, context);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				IshikawaDocument t12608_new = IshikawaDocument();
				t12608_new.root = parser._root;
				return t12608_new;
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
			int t12609_p;
			while (((t12609_p = this.peek) == 3) || (t12609_p == 4)) {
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
		int t12610_p;
		if (!((((t12610_p = this.peek) == 3) || (t12610_p == 5)) || (t12610_p == 6))) {
			return this.fail(first);
		}
		while (true) {
			if (!this.parseStatement()) {
				return false;
			}
			int t12611_p;
			if (!((((t12611_p = this.peek) == 4) || (t12611_p == 1)) || (t12611_p == 3))) {
				return this.fail("'SPACELINE', 'NL', 'EOF'");
			}
			this.take();
			int t12612_p;
			while (((t12612_p = this.peek) == 4) || (t12612_p == 1)) {
				this.take();
			}
			this._cursor.advance(math.min(this.tokens_a[this._tokens_o + this._at]!.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
			int t12613_s = this.peek;
			if (t12613_s == 0) {
				return true;
			} else if (((t12613_s == 3) || (t12613_s == 5)) || (t12613_s == 6)) {
				continue;
			} else {
				return this.fail("'SPACELINE', 'NL', 'EOF', 'SPACELIST', 'TEXT'");
			}
		}
	}

	bool parseStatement() {
		IshikawaToken token = this.take();
		int t12614_s = token.kind;
		if (t12614_s == 5) {
			if (this.peek == 6) {
				this.addNode(token.length, this.take());
				return true;
			}
			int t12615_p;
			return ((((t12615_p = this.peek) == 4) || (t12615_p == 1)) || (t12615_p == 3)) || this.fail("'SPACELINE', 'NL', 'EOF', 'TEXT'");
		} else if (t12614_s == 6) {
			this.addNode(0, token);
			return true;
		} else {
			return true;
		}
	}

	void addNode(int rawLevel, IshikawaToken token) {
		int t12619_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t12616_a = this.text_a;
		int t12617_o = t12619_p ~/ 67108864;
		int t12618_n = t12619_p % 67108864;
		int t12623_p = IshikawaParser.trim(t12616_a, t12617_o, t12618_n);
		Uint16List t12620_a = t12616_a;
		int t12621_o = t12623_p ~/ 67108864;
		int t12622_n = t12623_p % 67108864;
		IshikawaNode node = IshikawaNode(this.plain(t12620_a, t12621_o, t12622_n));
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
		int t12627_p = this._scratch.asSpan();
		Uint16List t12624_a = this._scratch._items ?? emptyU16;
		int t12625_o = t12627_p ~/ 67108864;
		int t12626_n = t12627_p % 67108864;
		return String.fromCharCodes(t12624_a, t12625_o, t12625_o + t12626_n);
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
		(int, int) t12628_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t12628_t.$1;
		int column = t12628_t.$2;
		(int, int) t12629_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t12629_t.$1;
		String message = "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got '${IshikawaParser.name(token.kind)}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	static String name(int kind) {
		return (kind == 0) ? "1" : ((kind == 1) ? "EOF" : ((kind == 2) ? "ISHIKAWA" : ((kind == 3) ? "SPACELINE" : ((kind == 4) ? "NL" : ((kind == 5) ? "SPACELIST" : "TEXT")))));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t12630_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t12630_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
