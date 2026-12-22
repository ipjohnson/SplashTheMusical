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
		int t16361_o = text_o;
		int t16362_n = text_n;
		this.text_a = text_a;
		this._text_o = t16361_o;
		this._text_n = t16362_n;
		int t16363_o = tokens_o;
		int t16364_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t16363_o;
		this._tokens_n = t16364_n;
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
			int t16369_p = text.asSpan();
			Uint16List t16366_a = text._items ?? emptyU16;
			int t16367_o = t16369_p ~/ 67108864;
			int t16368_n = t16369_p % 67108864;
			String? lexerError = TreemapLexer.lex(t16366_a, t16367_o, t16368_n, tokens);
			TreemapDocument document = TreemapDocument();
			int t16373_p = text.asSpan();
			Uint16List t16370_a = text._items ?? emptyU16;
			int t16371_o = t16373_p ~/ 67108864;
			int t16372_n = t16373_p % 67108864;
			int t16377_p = tokens.asSpan();
			List<TreemapToken?> t16374_a = tokens._items ?? (const <TreemapToken?>[]);
			int t16375_o = t16377_p ~/ 67108864;
			int t16376_n = t16377_p % 67108864;
			TreemapParser parser = TreemapParser.ofCharSpanTreemapTokenSpanDiagramParseContextTreemapDocument(t16370_a, t16371_o, t16372_n, t16374_a, t16375_o, t16376_n, context, document);
			try {
				if ((!parser.parseTreemap()) || (lexerError != null)) {
					parser.report(source_a, source_o, source_n, context, lexerError);
					return null;
				}
				parser.closeSections(0);
				List<TreemapNode> t16379_l = document.nodes;
				int t16383_p = parser._pending.asSpan();
				List<TreemapNode?> t16380_a = parser._pending._items ?? (const <TreemapNode?>[]);
				int t16381_o = t16383_p ~/ 67108864;
				int t16382_n = t16383_p % 67108864;
				for (int t16384_i = 0; t16384_i < t16382_n; t16384_i++) {
					t16379_l.add(t16380_a[t16381_o + t16384_i]!);
				}
				List<TreemapClassDef> t16385_l = document.classDefs;
				int t16389_p = parser._classDefs.asSpan();
				List<TreemapClassDef?> t16386_a = parser._classDefs._items ?? (const <TreemapClassDef?>[]);
				int t16387_o = t16389_p ~/ 67108864;
				int t16388_n = t16389_p % 67108864;
				for (int t16390_i = 0; t16390_i < t16388_n; t16390_i++) {
					t16385_l.add(t16386_a[t16387_o + t16390_i]!);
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
			int t16391_s = this.peek;
			if (((t16391_s == 0) || (t16391_s == 1)) || (t16391_s == 2)) {
				this.parseTitleOrAccessibility();
			} else if (((t16391_s == 8) || (t16391_s == 11)) || (t16391_s == 4)) {
				if (!this.parseRow()) {
					return false;
				}
			} else if (t16391_s == 12) {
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
		int t16392_s = token.kind;
		if (t16392_s == 0) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityDescription = this.store();
		} else if (t16392_s == 1) {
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
		int t16393_p;
		int t16394_p = 0;
		bool isLeaf = (((t16393_p = this.peek) == 6) || (t16393_p == 7)) || ((this.peek == 8) && (((t16394_p = this.peekAt(1)) == 6) || (t16394_p == 7)));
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
		TreemapToken? t16395_p;
		double? value = ((t16395_p = number) != null) ? this.parseFloat(this.text_a, this._text_o + t16395_p!.start, t16395_p!.length) : null;
		this._value.truncate(0);
		this._value.addRange(this.text_a, this._text_o + (nameToken.start + 1), nameToken.length - 2);
		TreemapNode node = TreemapNode(this.store(), value);
		TreemapToken? t16396_p;
		if ((t16396_p = classToken) != null) {
			this._value.truncate(0);
			this._value.addRange(this.text_a, this._text_o + t16396_p!.start, t16396_p!.length);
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
			List<TreemapNode> t16397_l = section.node.children;
			int t16401_p = this._pending.asSpan();
			List<TreemapNode?> t16398_a = this._pending._items ?? (const <TreemapNode?>[]);
			int t16399_o = t16401_p ~/ 67108864;
			int t16400_n = t16401_p % 67108864;
			int t16402_o = t16399_o + section.start;
			int t16403_n = t16400_n - section.start;
			for (int t16404_i = 0; t16404_i < t16403_n; t16404_i++) {
				t16397_l.add(t16398_a[t16402_o + t16404_i]!);
			}
			this._pending.truncate(section.start);
		}
	}

	double parseFloat(Uint16List token_a, int token_o, int token_n) {
		this._value.truncate(0);
		bool digits = false;
		bool dot = false;
		Uint16List t16405_a = token_a;
		int t16406_o = token_o;
		int t16407_n = token_n;
		for (int t16408_i = 0; t16408_i < t16407_n; t16408_i++) {
			int c = t16405_a[t16406_o + t16408_i];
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
		double t16413_c;
		if (digits) {
			int t16412_p = this._value.asSpan();
			Uint16List t16409_a = this._value._items ?? emptyU16;
			int t16410_o = t16412_p ~/ 67108864;
			int t16411_n = t16412_p % 67108864;
			t16413_c = doubleParseSpan(t16409_a, t16410_o, t16411_n, 32);
		} else {
			t16413_c = double.nan;
		}
		return t16413_c;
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
		int t16417_p = this._restored.asSpan();
		Uint16List t16414_a = this._restored._items ?? emptyU16;
		int t16415_o = t16417_p ~/ 67108864;
		int t16416_n = t16417_p % 67108864;
		return String.fromCharCodes(t16414_a, t16415_o, t16415_o + t16416_n);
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
			(int, int) t16418_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
			int line = t16418_t.$1;
			int column = t16418_t.$2;
			String image = (token.kind == 12) ? "EOF" : (String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length));
			parserError = "Parse error on line ${line}, column ${column}: ${this._error!} `${image}`.";
		}
		TreemapToken refused = (this._error == null) ? (TreemapToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}
}
