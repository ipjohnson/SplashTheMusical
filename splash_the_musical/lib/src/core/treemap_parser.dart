// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<TreemapToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late TreemapDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _error = null;
	int _errorAt = 0;
	int _nodeCount = 0;
	PooledList<TreemapClassDef> _classDefs = PooledList<TreemapClassDef>();
	PooledList<TreemapNode> _pending = PooledList<TreemapNode>();
	PooledList<TreemapParserOpenSection> _open = PooledList<TreemapParserOpenSection>();
	PooledChars _value = PooledChars();
	PooledChars _restored = PooledChars();

	TreemapParser.ofCharSpanTreemapTokenSpanDiagramParseContextTreemapDocument(Uint16List text_a, int text_o, int text_n, List<TreemapToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, TreemapDocument document) {
		int t16530_o = text_o;
		int t16531_n = text_n;
		this.text_a = text_a;
		this._text_o = t16530_o;
		this._text_n = t16531_n;
		int t16532_o = tokens_o;
		int t16533_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t16532_o;
		this._tokens_n = t16533_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanResourceLimits(text_a, text_o, text_n, context.limits);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	TreemapParser();

	TreemapParser._copy(TreemapParser other) {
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
		this._error = other._error;
		this._errorAt = other._errorAt;
		this._nodeCount = other._nodeCount;
		this._classDefs = other._classDefs.copy();
		this._pending = other._pending.copy();
		this._open = other._open.copy();
		this._value = other._value.copy();
		this._restored = other._restored.copy();
	}

	TreemapParser copy() {
		return TreemapParser._copy(this);
	}

	static TreemapDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<TreemapToken> tokens = PooledList<TreemapToken>.ofInt(32);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t16538_p = text.asSpan();
			Uint16List t16535_a = text._items ?? emptyU16;
			int t16536_o = t16538_p ~/ 67108864;
			int t16537_n = t16538_p % 67108864;
			String? lexerError = TreemapLexer.lex(t16535_a, t16536_o, t16537_n, tokens);
			TreemapDocument document = TreemapDocument();
			int t16542_p = text.asSpan();
			Uint16List t16539_a = text._items ?? emptyU16;
			int t16540_o = t16542_p ~/ 67108864;
			int t16541_n = t16542_p % 67108864;
			int t16546_p = tokens.asSpan();
			List<TreemapToken?> t16543_a = tokens._items ?? (const <TreemapToken?>[]);
			int t16544_o = t16546_p ~/ 67108864;
			int t16545_n = t16546_p % 67108864;
			TreemapParser parser = TreemapParser.ofCharSpanTreemapTokenSpanDiagramParseContextTreemapDocument(t16539_a, t16540_o, t16541_n, t16543_a, t16544_o, t16545_n, context, document);
			try {
				if ((!parser.parseTreemap()) || (lexerError != null)) {
					parser.report(source_a, source_o, source_n, context, lexerError);
					return null;
				}
				parser.closeSections(0);
				List<TreemapNode> t16548_l = document.nodes;
				int t16552_p = parser._pending.asSpan();
				List<TreemapNode?> t16549_a = parser._pending._items ?? (const <TreemapNode?>[]);
				int t16550_o = t16552_p ~/ 67108864;
				int t16551_n = t16552_p % 67108864;
				for (int t16553_i = 0; t16553_i < t16551_n; t16553_i++) {
					t16548_l.add(t16549_a[t16550_o + t16553_i]!);
				}
				List<TreemapClassDef> t16554_l = document.classDefs;
				int t16558_p = parser._classDefs.asSpan();
				List<TreemapClassDef?> t16555_a = parser._classDefs._items ?? (const <TreemapClassDef?>[]);
				int t16556_o = t16558_p ~/ 67108864;
				int t16557_n = t16558_p % 67108864;
				for (int t16559_i = 0; t16559_i < t16557_n; t16559_i++) {
					t16554_l.add(t16555_a[t16556_o + t16559_i]!);
				}
				return document;
			} finally {
				parser.dispose();
			}
		} finally {
			text.dispose();
			tokens.dispose();
		}
	}

	void dispose() {
		this._classDefs.dispose();
		this._pending.dispose();
		this._open.dispose();
		this._value.dispose();
		this._restored.dispose();
	}

	TreemapToken get current {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	int peekAt(int offset) {
		return this.tokens_a[this._tokens_o + math.min(this._at + offset, this._tokens_n - 1)]!.kind;
	}

	TreemapToken take() {
		TreemapToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseTreemap() {
		if (this.peek != 3) {
			return this.fail("Expecting token of type 'TREEMAP_KEYWORD' but found");
		}
		TreemapToken keyword = this.take();
		this._document.beta = keyword.length > "treemap".length;
		while (true) {
			int t16560_s = this.peek;
			if (((t16560_s == 0) || (t16560_s == 1)) || (t16560_s == 2)) {
				this.parseTitleOrAccessibility();
			} else if (((t16560_s == 8) || (t16560_s == 11)) || (t16560_s == 4)) {
				if (!this.parseRow()) {
					return false;
				}
			} else if (t16560_s == 12) {
				return true;
			} else {
				return this.fail("Expecting token of type 'EOF' but found");
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	void parseTitleOrAccessibility() {
		TreemapToken token = this.take();
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		this._value.truncate(0);
		int t16561_s = token.kind;
		if (t16561_s == 0) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityDescription = this.store();
		} else if (t16561_s == 1) {
			CommonTerminals.accTitleValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityTitle = this.store();
		} else {
			CommonTerminals.titleValue(text_a, text_o, text_n, this._value);
			this._document.diagramTitle = this.store();
		}
	}

	bool parseRow() {
		int level = (this.peek == 8) ? this.take().length : 0;
		if (this.peek == 4) {
			TreemapToken token = this.take();
			Uint16List text_a = this.text_a;
			int text_o = this._text_o + token.start;
			int text_n = token.length;
			List<Range?> name = List<Range?>.filled(1, null);
			List<Range?> styles = List<Range?>.filled(1, null);
			TreemapLexer.classDef(text_a, text_o, text_n, name, styles);
			this._value.truncate(0);
			this._value.addRange(text_a, text_o + name[0]!.offsetIn(text_n), name[0]!.lengthIn(text_n));
			String className = this.store();
			this._value.truncate(0);
			this._value.addRange(text_a, text_o + styles[0]!.offsetIn(text_n), styles[0]!.lengthIn(text_n));
			this._classDefs.add(TreemapClassDef(className, this.store()));
			return true;
		}
		if (this.peek != 11) {
			return this.fail("Expecting: one of these possible Token sequences: STRING2, CLASS_DEF but found");
		}
		TreemapToken nameToken = this.take();
		int t16562_p;
		int t16563_p = 0;
		bool isLeaf = (((t16562_p = this.peek) == 6) || (t16562_p == 7)) || ((this.peek == 8) && (((t16563_p = this.peekAt(1)) == 6) || (t16563_p == 7)));
		TreemapToken? number = null;
		if (isLeaf) {
			if (this.peek == 8) {
				this.take();
			}
			this.take();
			if (this.peek == 8) {
				this.take();
			}
			if (this.peek != 10) {
				return this.fail("Expecting token of type 'NUMBER2' but found");
			}
			number = this.take();
		}
		TreemapToken? classToken = null;
		if (this.peek == 5) {
			this.take();
			if (this.peek != 9) {
				return this.fail("Expecting token of type 'ID2' but found");
			}
			classToken = this.take();
		}
		TreemapToken? t16564_p;
		double? value = ((t16564_p = number) != null) ? this.parseFloat(this.text_a, this._text_o + t16564_p!.start, t16564_p!.length) : null;
		this._value.truncate(0);
		this._value.addRange(this.text_a, this._text_o + (nameToken.start + 1), nameToken.length - 2);
		TreemapNode node = TreemapNode(this.store(), value);
		TreemapToken? t16565_p;
		if ((t16565_p = classToken) != null) {
			this._value.truncate(0);
			this._value.addRange(this.text_a, this._text_o + t16565_p!.start, t16565_p!.length);
			node.className = this.store();
		}
		this.add(node, level);
		return true;
	}

	void add(TreemapNode node, int level) {
		this.closeSections(level);
		this._pending.add(node);
		this._guard.elements(++this._nodeCount, this._cursor);
		if (node.value == null) {
			this._open.add(TreemapParserOpenSection.ofTreemapNodeIntInt(node, level, this._pending.count));
			this._guard.depth(this._open.count, this._cursor);
		}
	}

	void closeSections(int level) {
		while ((this._open.count > 0) && (this._open.getItem(this._open.count - 1).level >= level)) {
			TreemapParserOpenSection section = this._open.getItem(this._open.count - 1);
			this._open.truncate(this._open.count - 1);
			List<TreemapNode> t16566_l = section.node.children;
			int t16570_p = this._pending.asSpan();
			List<TreemapNode?> t16567_a = this._pending._items ?? (const <TreemapNode?>[]);
			int t16568_o = t16570_p ~/ 67108864;
			int t16569_n = t16570_p % 67108864;
			int t16571_o = t16568_o + section.start;
			int t16572_n = t16569_n - section.start;
			for (int t16573_i = 0; t16573_i < t16572_n; t16573_i++) {
				t16566_l.add(t16567_a[t16571_o + t16573_i]!);
			}
			this._pending.truncate(section.start);
		}
	}

	double parseFloat(Uint16List token_a, int token_o, int token_n) {
		this._value.truncate(0);
		bool digits = false;
		bool dot = false;
		Uint16List t16574_a = token_a;
		int t16575_o = token_o;
		int t16576_n = token_n;
		for (int t16577_i = 0; t16577_i < t16576_n; t16577_i++) {
			int c = t16574_a[t16575_o + t16577_i];
			{
				if (c == 44) {
					continue;
				}
				if (CharIsAscii.isAsciiDigit(c)) {
					digits = true;
				} else if ((c != 46) || dot) {
					break;
				} else {
					dot = true;
				}
				this._value.add(c);
			}
		}
		double t16582_c;
		if (digits) {
			int t16581_p = this._value.asSpan();
			Uint16List t16578_a = this._value._items ?? emptyU16;
			int t16579_o = t16581_p ~/ 67108864;
			int t16580_n = t16581_p % 67108864;
			t16582_c = doubleParseSpan(t16578_a, t16579_o, t16580_n, 32);
		} else {
			t16582_c = double.nan;
		}
		return t16582_c;
	}

	String store() {
		int value_p = this._value.asSpan();
		Uint16List value_a = this._value._items ?? emptyU16;
		int value_o = value_p ~/ 67108864;
		int value_n = value_p % 67108864;
		if (!FlowchartText.hasPlaceholder(value_a, value_o, value_n)) {
			return String.fromCharCodes(value_a, value_o, value_o + value_n);
		}
		this._restored.truncate(0);
		FlowchartText.restore(value_a, value_o, value_n, this._restored);
		int t16586_p = this._restored.asSpan();
		Uint16List t16583_a = this._restored._items ?? emptyU16;
		int t16584_o = t16586_p ~/ 67108864;
		int t16585_n = t16586_p % 67108864;
		return String.fromCharCodes(t16583_a, t16584_o, t16584_o + t16585_n);
	}

	bool fail(String message) {
		if (this._error == null) {
			this._error = message;
			this._errorAt = this._at;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context, String? lexerError) {
		String? parserError = null;
		if (this._error != null) {
			TreemapToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
			(int, int) t16587_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
			int line = t16587_t.$1;
			int column = t16587_t.$2;
			String image = (token.kind == 12) ? "EOF" : (String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length));
			parserError = "Parse error on line ${line}, column ${column}: ${this._error!} `${image}`.";
		}
		TreemapToken refused = (this._error == null) ? (TreemapToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}
}
